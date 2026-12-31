#nullable disable
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ForgottenWarriorPC;

public class MainForm : Form
{
    private const int KeySpaceJumpSentinel = 9999;

    private readonly struct InputEvent
    {
        public readonly bool IsPress;
        public readonly int Key;
        public InputEvent(bool isPress, int key)
        {
            IsPress = isPress;
            Key = key;
        }
    }

    private readonly DefaultMidlet _midlet;
    private readonly JDisplay _display;
    private readonly GameScreen _game;
    private readonly object _inputLock = new object();
    private readonly Dictionary<Keys, int> _activeKeys = new Dictionary<Keys, int>();
    private readonly List<int> _heldMoveDirs = new List<int>(); // tracks order of held -3 (Left) / -4 (Right)
    private readonly ConcurrentQueue<InputEvent> _inputQueue = new ConcurrentQueue<InputEvent>();

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);

    private static bool IsPhysicallyDown(Keys k) => (GetAsyncKeyState((int)k) & 0x8000) != 0;

    private volatile bool _isWindowActive = true;
    private volatile bool _frameDirty = true;
    private volatile bool _interpActive = false;

    // Gameplay input buffers (accessed on GameScreenLoop thread inside ProcessTickInput)
    private int _bufferedJumpKey = 0;
    private long _bufferedJumpExpireTicks = 0;
    private long _bufferedAttackExpireTicks = 0;
    private int _pendingTapDir = 0; // ensures quick <65ms A/D taps still move 1 step

    private bool _isFullscreen = false;
    private bool _showHelpOverlay = false;
    private FormBorderStyle _prevBorder;
    private FormWindowState _prevWindowState;
    private Rectangle _prevBounds;

    private int _shakeFrames = 0;
    private readonly Random _shakeRng = new Random();
    private readonly System.Windows.Forms.Timer _renderTimer;
    private Rectangle _lastDrawRect;
    private int _mouseHeldKey = 0;

    private const int StatusBarHeight = 24;

    public MainForm()
    {
        Text = "Forgotten Warrior - Bản PC Việt Hóa";
        BackColor = Color.Black;
        DoubleBuffered = true;
        KeyPreview = true;
        ImeMode = ImeMode.Disable;
        StartPosition = FormStartPosition.CenterScreen;

        // Pick a comfortable default integer scale based on screen height
        var workArea = Screen.PrimaryScreen.WorkingArea;
        int scale = workArea.Height >= 1020 ? 3 : 2;
        ClientSize = new Size(JCanvas.ScreenWidth * scale, JCanvas.ScreenHeight * scale + StatusBarHeight);
        MinimumSize = new Size(JCanvas.ScreenWidth + 16, JCanvas.ScreenHeight + StatusBarHeight + 39);

        // Try loading game icon if available
        try
        {
            string iconPath = JRuntimeHelpers.ResolveAssetPath("/m.png");
            if (System.IO.File.Exists(iconPath))
            {
                using var bmp = new Bitmap(iconPath);
                Icon = Icon.FromHandle(bmp.GetHicon());
            }
        }
        catch { }

        _midlet = new DefaultMidlet();
        _midlet.OnExitRequested += () =>
        {
            if (IsHandleCreated)
                BeginInvoke(new Action(Close));
        };

        _display = new JDisplay();
        _game = new GameScreen();
        _midlet.gs = _game;

        _game.SpriteClassifier = ClassifySprite;
        _game.ContextKeyProvider = GetInterpolationContextKey;
        _game.OnFrameReady += () =>
        {
            _frameDirty = true;
        };

        JThread.OnBeforeTick += ProcessTickInput;

        JVibration.OnVibrate += (ms) =>
        {
            // Scale shake duration for 60 FPS render loop
            _shakeFrames = Math.Clamp(ms / 18, 4, 24);
        };

        // 60 FPS presentation timer (15ms with timeBeginPeriod(1) gives smooth ~60-64 Hz updates)
        _renderTimer = new System.Windows.Forms.Timer { Interval = 15 };
        _renderTimer.Tick += (s, e) =>
        {
            if (_shakeFrames > 0)
            {
                _shakeFrames--;
                _frameDirty = true;
            }
            if (_frameDirty || _interpActive)
            {
                _frameDirty = false;
                Invalidate();
            }
        };
        _renderTimer.Start();

        _game._init(_midlet, _display);
        _display.setCurrent(_game);
    }

    private bool IsInActiveGameplay => _game.screen == 10 && _game.state == 1 && _game.p_mode == 2;

    private int GetInterpolationContextKey()
    {
        if (!IsInActiveGameplay) return 0;
        return ((_game.chap & 0xFF) << 16) | ((_game.stage & 0xFFF) << 4) | 1;
    }

    private int ClassifySprite(JImage img)
    {
        if (img == null) return 0;
        if (ReferenceEquals(img, _game.imgBuf)) return 0;

        var hero = _game.imgHero;
        if (hero != null)
        {
            for (int i = 0; i < hero.Length; i++)
                if (ReferenceEquals(img, hero[i])) return 1;
        }

        var enemy = _game.imgEnemy;
        if (enemy != null)
        {
            for (int i = 0; i < enemy.Length; i++)
                if (ReferenceEquals(img, enemy[i])) return 2;
        }

        if (ReferenceEquals(img, _game.imgE_box)) return 3;
        var alert = _game.imgE;
        if (alert != null)
        {
            for (int i = 0; i < alert.Length; i++)
                if (ReferenceEquals(img, alert[i])) return 3;
        }

        if (ReferenceEquals(img, _game.imgBim) ||
            ReferenceEquals(img, _game.imgRing) ||
            ReferenceEquals(img, _game.imgPil) ||
            ReferenceEquals(img, _game.imgFF) ||
            ReferenceEquals(img, _game.imgPilll) ||
            ReferenceEquals(img, _game.imgEff))
            return 4;

        var eAtt = _game.imgE_att;
        if (eAtt != null)
        {
            for (int i = 0; i < eAtt.Length; i++)
                if (ReferenceEquals(img, eAtt[i])) return 4;
        }

        return 0;
    }

    private int GetHeldHorizontalDir()
    {
        bool leftDown = IsPhysicallyDown(Keys.A) || IsPhysicallyDown(Keys.Left) || IsPhysicallyDown(Keys.NumPad4);
        bool rightDown = IsPhysicallyDown(Keys.D) || IsPhysicallyDown(Keys.Right) || IsPhysicallyDown(Keys.NumPad6);

        if (leftDown && !rightDown) return -3;
        if (rightDown && !leftDown) return -4;
        if (leftDown && rightDown)
        {
            lock (_inputLock)
            {
                if (_heldMoveDirs.Count > 0)
                    return _heldMoveDirs[_heldMoveDirs.Count - 1];
            }
        }
        return 0;
    }

    private int ResolveJumpKey(int rawKey)
    {
        if (rawKey != KeySpaceJumpSentinel) return rawKey;
        int hDir = GetHeldHorizontalDir();
        if (hDir == -3) return 49; // Jump Left
        if (hDir == -4) return 51; // Jump Right
        return -1;                 // Jump Up / Climb
    }

    private void ProcessTickInput()
    {
        long now = Stopwatch.GetTimestamp();
        long jumpBufTicks = Stopwatch.Frequency * 140 / 1000;
        long atkBufTicks = Stopwatch.Frequency * 120 / 1000;

        if (!IsInActiveGameplay)
        {
            _bufferedJumpKey = 0;
            _bufferedAttackExpireTicks = 0;
            _pendingTapDir = 0;

            while (_inputQueue.TryDequeue(out var ev))
            {
                int key = ev.Key == KeySpaceJumpSentinel ? -5 : ev.Key;
                if (ev.IsPress)
                    _game.keyPressed(key);
                else
                    _game.keyReleased(key);
            }
            return;
        }

        // Active gameplay: process discrete queued inputs first
        while (_inputQueue.TryDequeue(out var ev))
        {
            if (ev.IsPress)
            {
                if (ev.Key == KeySpaceJumpSentinel || ev.Key == 49 || ev.Key == 51)
                {
                    bool onLadder = _game.h_mo == 10 || _game.h_dir == 6 || _game.h_dir == 8;
                    if (ev.Key == KeySpaceJumpSentinel && onLadder)
                    {
                        _game.keyPressed(-1);
                    }
                    else if (_game.h_mo < 3 && _game.y_gap == 0 && !onLadder && _game.auto_move == 0 && _game.h_dem != 99)
                    {
                        _game.keyPressed(ResolveJumpKey(ev.Key));
                        _bufferedJumpKey = 0;
                    }
                    else
                    {
                        // Buffer jump so pressing slightly before landing feels instant
                        _bufferedJumpKey = ev.Key;
                        _bufferedJumpExpireTicks = now + jumpBufTicks;
                    }
                }
                else if (ev.Key == -5)
                {
                    bool onLadder = _game.h_dir == 6 || _game.h_dir == 8;
                    if (_game.h_mo == 12)
                    {
                        _game.keyPressed(-5);
                    }
                    else if (_game.att_d == 0 && _game.w_dir == 0 && !onLadder && _game.h_mo != 4 && _game.h_mo != 5 && _game.auto_move == 0 && _game.h_dem != 99)
                    {
                        _game.keyPressed(-5);
                        _bufferedAttackExpireTicks = 0;
                    }
                    else
                    {
                        _bufferedAttackExpireTicks = now + atkBufTicks;
                    }
                }
                else if (ev.Key == -3 || ev.Key == -4)
                {
                    _pendingTapDir = ev.Key;
                    _game.key_pp = false;
                    if (_game.h_mo < 4 && _game.w_dir == 0)
                    {
                        _game.keyPressed(ev.Key);
                    }
                }
                else
                {
                    _game.keyPressed(ev.Key);
                }
            }
            else
            {
                int key = ev.Key == KeySpaceJumpSentinel ? -1 : ev.Key;
                bool onLadder = _game.h_mo == 10 || _game.h_dir == 6 || _game.h_dir == 8;
                bool isHoriz = key == -3 || key == -4;
                bool isVert = key == -1 || key == -2;

                if (isHoriz && onLadder && (IsPhysicallyDown(Keys.W) || IsPhysicallyDown(Keys.Up) || IsPhysicallyDown(Keys.S) || IsPhysicallyDown(Keys.Down)))
                    continue;
                if (isVert && !onLadder && GetHeldHorizontalDir() != 0)
                    continue;
                if (isHoriz && _pendingTapDir == key)
                    continue; // let the quick tap execute 1 step on this tick

                _game.keyReleased(key);
            }
        }

        // Fire buffered jump on the exact first grounded frame
        if (_bufferedJumpKey != 0)
        {
            if (now > _bufferedJumpExpireTicks)
            {
                _bufferedJumpKey = 0;
            }
            else if (_game.h_mo < 3 && _game.y_gap == 0 && _game.h_dir != 6 && _game.h_dir != 8 && _game.auto_move == 0 && _game.h_dem != 99)
            {
                int resolved = ResolveJumpKey(_bufferedJumpKey);
                _bufferedJumpKey = 0;
                _game.keyPressed(resolved);
            }
        }

        // Fire buffered attack on the exact first ready frame
        if (_bufferedAttackExpireTicks != 0)
        {
            if (now > _bufferedAttackExpireTicks)
            {
                _bufferedAttackExpireTicks = 0;
            }
            else if (_game.att_d == 0 && _game.w_dir == 0 && _game.h_dir != 6 && _game.h_dir != 8 && _game.h_mo != 4 && _game.h_mo != 5 && _game.auto_move == 0 && _game.h_dem != 99)
            {
                _bufferedAttackExpireTicks = 0;
                _game.keyPressed(-5);
            }
        }

        SyncHeldMovement();
    }

    private void SyncHeldMovement()
    {
        if (!_isWindowActive || !IsInActiveGameplay || _game.auto_move != 0 || _game.h_dem == 99)
        {
            _pendingTapDir = 0;
            return;
        }

        int dirKey = GetHeldHorizontalDir();
        bool upDown = IsPhysicallyDown(Keys.W) || IsPhysicallyDown(Keys.Up) || IsPhysicallyDown(Keys.NumPad8);
        bool downDown = IsPhysicallyDown(Keys.S) || IsPhysicallyDown(Keys.Down) || IsPhysicallyDown(Keys.NumPad2);

        // On a ladder (h_mo == 10 or h_dir == 6/8): sync vertical climbing directly with W/S (Up/Down)
        if (_game.h_mo == 10 || _game.h_dir == 6 || _game.h_dir == 8)
        {
            _pendingTapDir = 0;
            if (upDown && !downDown)
            {
                if (_game.h_dir != 6)
                    _game.keyPressed(-1);
                else
                    _game.sadari = 1;
                return;
            }
            if (downDown && !upDown)
            {
                if (_game.h_dir != 8)
                    _game.keyPressed(-2);
                else
                    _game.sadari = 2;
                return;
            }

            // At floor level (y_gap == 0) on a ladder + pressing Left/Right: step off smoothly
            if (_game.y_gap == 0 && dirKey != 0)
            {
                _game.sadari = 0;
                _game.ing_ss = false;
                _game.h_mo = (dirKey == -4) ? 0 : 2;
                _game.h_dir = (dirKey == -4) ? 4 : 2;
                _game.key_pp = false;
                return;
            }

            _game.sadari = 0;
            return;
        }

        // If holding W/S while walking across a ladder tile on ground (not attacking), grab it automatically
        if (_game.h_mo < 4 && _game.w_dir == 0)
        {
            if (upDown && !downDown && (_game.h_x % 3 != 0) && _game.check_map(_game.h_x, _game.h_y - 1, 1) == 52)
            {
                _pendingTapDir = 0;
                _game.keyPressed(-1);
                return;
            }
            if (downDown && !upDown && (_game.h_x % 3 != 0) && _game.h_y != 5 && _game.check_map(_game.h_x, _game.h_y, 8) == 52)
            {
                _pendingTapDir = 0;
                _game.keyPressed(-2);
                return;
            }
        }

        // Consume quick-tap direction if player released A/D before this tick ran
        int effectiveDir = dirKey;
        if (effectiveDir == 0 && _pendingTapDir != 0)
        {
            effectiveDir = _pendingTapDir;
        }
        _pendingTapDir = 0;

        // Neither Left nor Right is active: ensure character stops crisply
        if (effectiveDir == 0)
        {
            _game.tmp_move = 0;
            if (_game.h_dir == 2 || _game.h_dir == 4)
            {
                _game.h_dir = 0;
            }
            return;
        }

        // Mid-air / jumping / falling (h_mo 6..9, 13, 14): set tmp_move so landing transitions seamlessly
        if (_game.h_mo >= 6 && _game.h_mo <= 14 && _game.h_mo != 10 && _game.h_mo != 12)
        {
            _game.tmp_move = (effectiveDir == -3) ? -1 : 1;
            return;
        }

        // Never interrupt an active ground attack (h_mo == 4/5 or w_dir != 0) or door/shop (h_mo == 12)
        if (_game.h_mo == 4 || _game.h_mo == 5 || _game.h_mo == 12 || _game.w_dir != 0)
        {
            return;
        }

        // On ground idle/walking (h_mo < 4): walk in the exact held direction
        if (_game.h_mo < 4)
        {
            int wantDir = (effectiveDir == -3) ? 2 : 4;
            int wantMo = (effectiveDir == -3) ? 2 : 0;
            if (_game.h_dir == 0 || _game.h_dir == 2 || _game.h_dir == 4)
            {
                _game.h_dir = wantDir;
                _game.h_mo = wantMo;
                _game.key_pp = false;
            }
        }
    }

    private bool IsMoveKeyHeld()
    {
        foreach (var v in _activeKeys.Values)
        {
            if (v == -1 || v == -2 || v == -3 || v == -4)
                return true;
        }
        return false;
    }

    private int MapKeyToJ2me(Keys key)
    {
        // Smart Spacebar: Jump (resolved on tick using held direction) in gameplay, OK/Select in menus
        if (key == Keys.Space)
        {
            return IsInActiveGameplay ? KeySpaceJumpSentinel : -5;
        }

        // Smart Escape: Pause in gameplay, Back/Resume/Skip everywhere else
        if (key == Keys.Escape)
        {
            return IsInActiveGameplay ? -6 : -7;
        }

        return key switch
        {
            // Movement (WASD / Arrows)
            Keys.Up or Keys.W => -1,
            Keys.Down or Keys.S => -2,
            Keys.Left or Keys.A => -3,
            Keys.Right or Keys.D => -4,

            // Diagonal Jump Left / Right
            Keys.Q => 49,
            Keys.E => 51,

            // Attack / Confirm / OK
            Keys.J or Keys.Z or Keys.Enter => -5,

            // Special Skill
            Keys.K or Keys.X or Keys.R or Keys.ShiftKey or Keys.LShiftKey or Keys.RShiftKey => 48,

            // Potions (HP / MP)
            Keys.D1 or Keys.F or Keys.H => 55,
            Keys.D2 or Keys.G or Keys.V => 57,

            // Softkeys (Pause/Play & Options/Back/Skip)
            // Note: Do NOT map Keys.Back (Backspace) here because Vietnamese IMEs (UniKey/EVKey)
            // send synthetic Backspace on Telex pairs like 'dd', 'aw', 'as', etc.
            Keys.P => -6,
            Keys.Tab => -7,

            // Numpad fallback
            Keys.NumPad8 => -1,
            Keys.NumPad2 => -2,
            Keys.NumPad4 => -3,
            Keys.NumPad6 => -4,
            Keys.NumPad5 => -5,
            Keys.NumPad7 => 49,
            Keys.NumPad9 => 51,
            Keys.NumPad0 => 48,

            _ => 0
        };
    }

    private void EnqueueInput(bool isPress, int jKey)
    {
        _inputQueue.Enqueue(new InputEvent(isPress, jKey));
        JThread.WakeIfIdle();
    }

    protected override bool IsInputKey(Keys keyData) => true;

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (e.KeyCode == Keys.F11)
        {
            ToggleFullscreen();
            e.Handled = true;
            return;
        }
        if (e.KeyCode == Keys.F2)
        {
            JAudioClip.Muted = !JAudioClip.Muted;
            if (JAudioClip.Muted) JAudioClip.StopAll();
            _frameDirty = true;
            Invalidate();
            e.Handled = true;
            return;
        }
        if (e.KeyCode == Keys.F1 || e.KeyCode == Keys.F3)
        {
            _showHelpOverlay = !_showHelpOverlay;
            _frameDirty = true;
            Invalidate();
            e.Handled = true;
            return;
        }
        if (e.KeyCode == Keys.F4)
        {
            JThread.SpeedMultiplier = Math.Max(0.5, Math.Round(JThread.SpeedMultiplier - 0.1, 1));
            JThread.ResetPacing();
            _frameDirty = true;
            Invalidate();
            e.Handled = true;
            return;
        }
        if (e.KeyCode == Keys.F5)
        {
            JThread.SpeedMultiplier = Math.Min(2.0, Math.Round(JThread.SpeedMultiplier + 0.1, 1));
            JThread.ResetPacing();
            _frameDirty = true;
            Invalidate();
            e.Handled = true;
            return;
        }

        int jKey;
        lock (_inputLock)
        {
            if (_activeKeys.ContainsKey(e.KeyCode))
            {
                e.Handled = true;
                return;
            }
            jKey = MapKeyToJ2me(e.KeyCode);
            if (jKey != 0)
            {
                _activeKeys[e.KeyCode] = jKey;
                if (jKey == -3 || jKey == -4)
                {
                    _heldMoveDirs.Remove(jKey);
                    _heldMoveDirs.Add(jKey);
                }
            }
        }
        if (jKey != 0)
        {
            EnqueueInput(true, jKey);
            e.Handled = true;
        }
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        base.OnKeyUp(e);
        int jKey = 0;
        int resumeDir = 0;
        bool stillMoving = false;
        lock (_inputLock)
        {
            if (!_activeKeys.TryGetValue(e.KeyCode, out jKey))
                return;
            _activeKeys.Remove(e.KeyCode);
            if (jKey == -3 || jKey == -4)
            {
                _heldMoveDirs.Remove(jKey);
                if (_heldMoveDirs.Count > 0)
                    resumeDir = _heldMoveDirs[_heldMoveDirs.Count - 1];
            }
            stillMoving = IsMoveKeyHeld();
        }

        if (resumeDir != 0 && IsInActiveGameplay)
        {
            EnqueueInput(true, resumeDir);
            e.Handled = true;
            return;
        }

        bool isMove = jKey == -1 || jKey == -2 || jKey == -3 || jKey == -4;
        if (isMove || !stillMoving)
        {
            EnqueueInput(false, jKey);
        }
        e.Handled = true;
    }

    protected override void OnActivated(EventArgs e)
    {
        base.OnActivated(e);
        _isWindowActive = true;
        JThread.ResetPacing();
    }

    protected override void OnDeactivate(EventArgs e)
    {
        base.OnDeactivate(e);
        _isWindowActive = false;
        bool hadKeys;
        lock (_inputLock)
        {
            hadKeys = _activeKeys.Count > 0;
            _activeKeys.Clear();
            _heldMoveDirs.Clear();
        }
        if (hadKeys)
        {
            EnqueueInput(false, 0);
        }
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (_lastDrawRect.Width <= 0 || _lastDrawRect.Height <= 0) return;

        float gx = (e.X - _lastDrawRect.X) * (float)JCanvas.ScreenWidth / _lastDrawRect.Width;
        float gy = (e.Y - _lastDrawRect.Y) * (float)JCanvas.ScreenHeight / _lastDrawRect.Height;
        if (gx < 0 || gx >= JCanvas.ScreenWidth || gy < 0 || gy >= JCanvas.ScreenHeight) return;

        int key = 0;

        if (e.Button == MouseButtons.Left)
        {
            // Bottom softkey bar (PLAY / PAUSE / OK / OPTIONS / SKIP at y >= 296)
            if (gy >= 296)
            {
                key = gx < 80 ? -6 : (gx > 160 ? -7 : -5);
            }
            else
            {
                // Left Click anywhere on game screen: Attack (in gameplay) / Confirm (in menus/dialogue)
                key = -5;
            }
        }
        else if (e.Button == MouseButtons.Right)
        {
            // Right Click: Special Skill in gameplay, Back/Skip in menus & dialogues
            key = IsInActiveGameplay ? 48 : -7;
        }
        else if (e.Button == MouseButtons.Middle)
        {
            // Middle Click: Quick HP Potion
            key = 55;
        }

        if (key != 0)
        {
            _mouseHeldKey = key;
            EnqueueInput(true, key);
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (_mouseHeldKey != 0)
        {
            int key = _mouseHeldKey;
            _mouseHeldKey = 0;
            bool moveHeld;
            lock (_inputLock) moveHeld = IsMoveKeyHeld();
            if (!moveHeld)
            {
                EnqueueInput(false, key);
            }
        }
    }

    private void ToggleFullscreen()
    {
        if (!_isFullscreen)
        {
            _prevBorder = FormBorderStyle;
            _prevWindowState = WindowState;
            _prevBounds = Bounds;
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            _isFullscreen = true;
        }
        else
        {
            FormBorderStyle = _prevBorder;
            WindowState = _prevWindowState;
            Bounds = _prevBounds;
            _isFullscreen = false;
        }
        _frameDirty = true;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Color.Black);

        int availW = ClientSize.Width;
        int availH = _isFullscreen ? ClientSize.Height : Math.Max(1, ClientSize.Height - StatusBarHeight);

        float scale = Math.Min((float)availW / JCanvas.ScreenWidth, (float)availH / JCanvas.ScreenHeight);
        int drawW = Math.Max(1, (int)(JCanvas.ScreenWidth * scale));
        int drawH = Math.Max(1, (int)(JCanvas.ScreenHeight * scale));
        int offsetX = (availW - drawW) / 2;
        int offsetY = (availH - drawH) / 2;

        if (_shakeFrames > 0)
        {
            offsetX += _shakeRng.Next(-3, 4);
            offsetY += _shakeRng.Next(-3, 4);
        }

        _lastDrawRect = new Rectangle(offsetX, offsetY, drawW, drawH);
        _interpActive = _game.RenderInterpolated(g, _lastDrawRect, Stopwatch.GetTimestamp());

        if (_showHelpOverlay)
        {
            DrawHelpOverlay(g, offsetX, offsetY, drawW, drawH);
        }

        if (!_isFullscreen)
        {
            using var barBrush = new SolidBrush(Color.FromArgb(24, 24, 28));
            g.FillRectangle(barBrush, 0, ClientSize.Height - StatusBarHeight, ClientSize.Width, StatusBarHeight);
            using var font = new Font("Segoe UI", 8.5f);
            using var textBrush = new SolidBrush(Color.FromArgb(210, 210, 220));
            string muteText = JAudioClip.Muted ? "Tắt tiếng" : "Âm thanh";
            string status = $"WASD: Di chuyển | Chuột trái: Đánh | Chuột phải: Skill | Space: Nhảy | 1/2: HP/MP | F1: Phím | F2: {muteText} | F4/F5: Tốc độ {JThread.SpeedMultiplier:0.0}x | F11: Toàn màn hình";
            g.DrawString(status, font, textBrush, 6, ClientSize.Height - StatusBarHeight + 4);
        }
    }

    private static void DrawHelpOverlay(Graphics g, int x, int y, int w, int h)
    {
        using var bg = new SolidBrush(Color.FromArgb(220, 12, 14, 20));
        int pad = Math.Max(12, w / 16);
        var rect = new Rectangle(x + pad, y + pad, w - pad * 2, h - pad * 2);
        g.FillRectangle(bg, rect);
        using var pen = new Pen(Color.Gold, 2f);
        g.DrawRectangle(pen, rect);

        using var bodyFont = new Font("Segoe UI", 9.5f);
        string help =
            "FORGOTTEN WARRIOR - HƯỚNG DẪN PHÍM PC\n\n" +
            "WASD / Phím mũi tên  : Di chuyển / Leo thang / Vào cửa\n" +
            "Chuột trái / J / Z   : Đánh thường / Xác nhận (OK)\n" +
            "Chuột phải / K / Shift: Dùng Skill đặc biệt (Quay lại ở Menu)\n" +
            "Space (hoặc Q / E)   : Nhảy (A/D + Space = Nhảy trái/phải)\n" +
            "1 / F / Chuột giữa   : Uống bình máu (HP)\n" +
            "2 / G                : Uống bình mana (MP)\n" +
            "Esc / P              : Tạm dừng / Quay lại / Bỏ qua\n" +
            "Tab                  : Tùy chọn\n" +
            "Click thanh nút dưới : CHƠI / DỪNG / OK / TÙY CHỌN\n\n" +
            "F1 / F3              : Bật / tắt bảng hướng dẫn này\n" +
            "F2                   : Tắt / bật nhạc MIDI\n" +
            "F4 / F5              : Giảm / tăng tốc độ game\n" +
            "F11                  : Toàn màn hình";

        g.DrawString(help, bodyFont, Brushes.WhiteSmoke, new RectangleF(rect.X + 14, rect.Y + 14, rect.Width - 28, rect.Height - 28));
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        JThread.OnBeforeTick -= ProcessTickInput;
        _renderTimer.Stop();
        JAudioClip.StopAll();
        base.OnFormClosing(e);
    }
}
