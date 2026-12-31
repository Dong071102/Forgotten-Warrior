#nullable disable
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using CoreAnimation;
using CoreGraphics;
using Foundation;
using UIKit;

namespace ForgottenWarriorPC;

public class GameViewController : UIViewController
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
    private readonly ConcurrentQueue<InputEvent> _inputQueue = new ConcurrentQueue<InputEvent>();

    private GameCanvasView _canvasView;
    private VirtualJoystickView _joystick;
    private RoundActionButton _btnAttack;
    private RoundActionButton _btnJump;
    private RoundActionButton _btnSkill;
    private RoundActionButton _btnHp;
    private RoundActionButton _btnMp;
    private PillButton _btnPause;
    private PillButton _btnOptions;
    private PillButton _btnMute;
    private PillButton _btnSpeed;

    private CADisplayLink _displayLink;
    private readonly Random _shakeRng = new Random();
    private int _shakeFrames = 0;
    private volatile bool _frameDirty = true;
    private volatile bool _interpActive = false;

    // Joystick state (written on UI thread, read on GameScreenLoop thread)
    private volatile int _joyHorizDir = 0; // -3 Left, -4 Right, 0 Neutral
    private volatile int _joyVertDir = 0;  // -1 Up, -2 Down, 0 Neutral
    private int _prevMenuDir = 0;
    private long _nextMenuRepeatTicks = 0;

    // Gameplay input buffers (GameScreenLoop thread only)
    private int _bufferedJumpKey = 0;
    private long _bufferedJumpExpireTicks = 0;
    private long _bufferedAttackExpireTicks = 0;
    private int _pendingTapDir = 0;

    private static readonly double[] SpeedSteps = { 0.8, 1.0, 1.2, 1.4 };
    private int _speedIdx = 1;

    public GameViewController()
    {
        _midlet = new DefaultMidlet();
        _display = new JDisplay();
        _game = new GameScreen();
        _midlet.gs = _game;

        _game.SpriteClassifier = ClassifySprite;
        _game.ContextKeyProvider = GetInterpolationContextKey;
        _game.OnFrameReady += () => _frameDirty = true;

        JThread.OnBeforeTick += ProcessTickInput;
        JVibration.OnVibrate += (ms) =>
        {
            _shakeFrames = Math.Clamp(ms / 18, 4, 24);
        };
    }

    public override bool PrefersStatusBarHidden() => true;
    public override bool PrefersHomeIndicatorAutoHidden => true;
    public override UIInterfaceOrientationMask GetSupportedInterfaceOrientations() => UIInterfaceOrientationMask.Landscape;

    public override void ViewDidLoad()
    {
        base.ViewDidLoad();

        View.BackgroundColor = UIColor.FromRGB(12, 14, 20);
        View.MultipleTouchEnabled = true;

        _canvasView = new GameCanvasView(_game, GetShakeOffset, OnCanvasTouch, active => _interpActive = active)
        {
            BackgroundColor = UIColor.Black
        };
        View.AddSubview(_canvasView);

        _joystick = new VirtualJoystickView();
        _joystick.OnDirectionChanged += HandleJoystickChanged;
        View.AddSubview(_joystick);

        // Combat & action buttons (right side)
        _btnAttack = new RoundActionButton(
            "ĐÁNH",
            UIColor.FromRGBA((byte)230, (byte)118, (byte)34, (byte)215),
            UIColor.FromRGBA((byte)255, (byte)196, (byte)112, (byte)245),
            16f);
        _btnAttack.OnPressed += () => EnqueueInput(true, -5);
        _btnAttack.OnReleased += () => EnqueueInput(false, -5);
        View.AddSubview(_btnAttack);

        _btnJump = new RoundActionButton(
            "NHẢY",
            UIColor.FromRGBA((byte)30, (byte)168, (byte)128, (byte)215),
            UIColor.FromRGBA((byte)130, (byte)245, (byte)205, (byte)245),
            15f);
        _btnJump.OnPressed += () => EnqueueInput(true, IsInActiveGameplay ? KeySpaceJumpSentinel : -5);
        _btnJump.OnReleased += () => EnqueueInput(false, KeySpaceJumpSentinel);
        View.AddSubview(_btnJump);

        _btnSkill = new RoundActionButton(
            "SKILL",
            UIColor.FromRGBA((byte)132, (byte)68, (byte)214, (byte)215),
            UIColor.FromRGBA((byte)205, (byte)160, (byte)255, (byte)245),
            13.5f);
        _btnSkill.OnPressed += () => EnqueueInput(true, IsInActiveGameplay ? 48 : -7);
        _btnSkill.OnReleased += () => EnqueueInput(false, IsInActiveGameplay ? 48 : -7);
        View.AddSubview(_btnSkill);

        // 2 Potion buttons: HP & MP
        _btnHp = new RoundActionButton(
            "+HP",
            UIColor.FromRGBA((byte)204, (byte)42, (byte)62, (byte)215),
            UIColor.FromRGBA((byte)255, (byte)148, (byte)160, (byte)245),
            13f);
        _btnHp.OnPressed += () => EnqueueInput(true, 55);
        _btnHp.OnReleased += () => EnqueueInput(false, 55);
        View.AddSubview(_btnHp);

        _btnMp = new RoundActionButton(
            "+MP",
            UIColor.FromRGBA((byte)38, (byte)112, (byte)224, (byte)215),
            UIColor.FromRGBA((byte)146, (byte)198, (byte)255, (byte)245),
            13f);
        _btnMp.OnPressed += () => EnqueueInput(true, 57);
        _btnMp.OnReleased += () => EnqueueInput(false, 57);
        View.AddSubview(_btnMp);

        // Top utility pills
        _btnPause = new PillButton("DỪNG");
        _btnPause.TouchUpInside += (s, e) =>
        {
            EnqueueInput(true, -6);
            EnqueueInput(false, -6);
        };
        View.AddSubview(_btnPause);

        _btnMute = new PillButton("ÂM: BẬT");
        _btnMute.TouchUpInside += (s, e) =>
        {
            JAudioClip.Muted = !JAudioClip.Muted;
            if (JAudioClip.Muted) JAudioClip.StopAll();
            _btnMute.SetTitle(JAudioClip.Muted ? "ÂM: TẮT" : "ÂM: BẬT", UIControlState.Normal);
        };
        View.AddSubview(_btnMute);

        _btnOptions = new PillButton("TÙY CHỌN");
        _btnOptions.TouchUpInside += (s, e) =>
        {
            EnqueueInput(true, -7);
            EnqueueInput(false, -7);
        };
        View.AddSubview(_btnOptions);

        _btnSpeed = new PillButton("1.0x");
        _btnSpeed.TouchUpInside += (s, e) =>
        {
            _speedIdx = (_speedIdx + 1) % SpeedSteps.Length;
            JThread.SpeedMultiplier = SpeedSteps[_speedIdx];
            JThread.ResetPacing();
            _btnSpeed.SetTitle($"{JThread.SpeedMultiplier:0.0}x", UIControlState.Normal);
        };
        View.AddSubview(_btnSpeed);

        _game._init(_midlet, _display);
        _display.setCurrent(_game);

        _displayLink = CADisplayLink.Create(OnDisplayLinkTick);
        _displayLink.AddToRunLoop(NSRunLoop.Main, NSRunLoopMode.Common);
    }

    public override void ViewDidLayoutSubviews()
    {
        base.ViewDidLayoutSubviews();

        var safe = View.SafeAreaInsets;
        double left = (double)safe.Left + 8.0;
        double right = (double)safe.Right + 8.0;
        double top = (double)safe.Top + 6.0;
        double bottom = (double)safe.Bottom + 6.0;

        double w = (double)View.Bounds.Width;
        double h = (double)View.Bounds.Height;
        double availH = Math.Max(100.0, h - top - bottom);

        // Center 3:4 game screen (240x320)
        double gameH = availH;
        double gameW = gameH * JCanvas.ScreenWidth / JCanvas.ScreenHeight;
        double maxCenterW = w - left - right - 260.0;
        if (maxCenterW > 180.0 && gameW > maxCenterW)
        {
            gameW = maxCenterW;
            gameH = gameW * JCanvas.ScreenHeight / JCanvas.ScreenWidth;
        }
        double gameX = (w - gameW) * 0.5;
        double gameY = top + (availH - gameH) * 0.5;
        _canvasView.Frame = new CGRect(gameX, gameY, gameW, gameH);

        // Left zone: circular joystick + top utility pills
        double leftZoneW = Math.Max(110.0, gameX - left - 8.0);
        double joySize = Math.Clamp(Math.Min(leftZoneW * 0.88, availH * 0.50), 116.0, 168.0);
        double joyX = left + (leftZoneW - joySize) * 0.5;
        double joyY = h - bottom - joySize - 12.0;
        _joystick.Frame = new CGRect(joyX, joyY, joySize, joySize);

        double pillH = 30.0;
        double pillW = Math.Min(82.0, (leftZoneW - 6.0) * 0.5);
        _btnPause.Frame = new CGRect(left, top + 2.0, pillW, pillH);
        _btnMute.Frame = new CGRect(left + pillW + 6.0, top + 2.0, pillW, pillH);

        // Right zone: top utility pills + 2 potion buttons (HP/MP) + Attack/Jump/Skill cluster
        double rightZoneX = gameX + gameW + 8.0;
        double rightZoneW = Math.Max(120.0, w - right - rightZoneX);

        double rPillW = Math.Min(82.0, (rightZoneW - 6.0) * 0.5);
        _btnOptions.Frame = new CGRect(w - right - rPillW, top + 2.0, rPillW, pillH);
        _btnSpeed.Frame = new CGRect(w - right - rPillW * 2.0 - 6.0, top + 2.0, rPillW, pillH);

        // Scale buttons cleanly across iPhone SE -> iPhone Pro Max -> iPad
        double unit = Math.Clamp(Math.Min(rightZoneW / 2.7, availH / 5.1), 50.0, 76.0);
        double atkSize = unit * 1.12;
        double jmpSize = unit * 1.04;
        double sklSize = unit * 0.88;
        double potSize = unit * 0.78;

        // Bottom-right anchor for ergonomic thumb arc
        double anchorRight = w - right - 6.0;
        double anchorBottom = h - bottom - 10.0;

        // Attack (lower-right, primary)
        double atkX = anchorRight - atkSize;
        double atkY = anchorBottom - atkSize;
        _btnAttack.Frame = new CGRect(atkX, atkY, atkSize, atkSize);

        // Jump (left of Attack, slightly higher)
        double jmpX = atkX - jmpSize - 10.0;
        double jmpY = anchorBottom - jmpSize - 14.0;
        _btnJump.Frame = new CGRect(jmpX, jmpY, jmpSize, jmpSize);

        // Skill (above Attack, shifted slightly left)
        double sklX = anchorRight - sklSize - 8.0;
        double sklY = atkY - sklSize - 12.0;
        _btnSkill.Frame = new CGRect(sklX, sklY, sklSize, sklSize);

        // 2 Potion buttons (HP & MP) neatly aligned above Jump/Skill
        double potY = Math.Max(top + pillH + 14.0, sklY - potSize - 14.0);
        double mpX = anchorRight - potSize - 4.0;
        double hpX = mpX - potSize - 12.0;
        _btnHp.Frame = new CGRect(hpX, potY, potSize, potSize);
        _btnMp.Frame = new CGRect(mpX, potY, potSize, potSize);
    }

    private void OnDisplayLinkTick()
    {
        if (_shakeFrames > 0)
        {
            _shakeFrames--;
            _frameDirty = true;
        }
        if (_frameDirty || _interpActive)
        {
            _frameDirty = false;
            _canvasView.SetNeedsDisplay();
        }
    }

    private CGPoint GetShakeOffset()
    {
        if (_shakeFrames <= 0) return CGPoint.Empty;
        return new CGPoint(_shakeRng.Next(-3, 4), _shakeRng.Next(-3, 4));
    }

    private void OnCanvasTouch(bool isDown, float gx, float gy)
    {
        int key;
        if (gy >= 296)
        {
            key = gx < 80 ? -6 : (gx > 160 ? -7 : -5);
        }
        else
        {
            key = -5;
        }
        EnqueueInput(isDown, key);
    }

    private void HandleJoystickChanged(float nx, float ny, bool isActive)
    {
        if (!isActive)
        {
            int prevH = _joyHorizDir;
            int prevV = _joyVertDir;
            _joyHorizDir = 0;
            _joyVertDir = 0;
            _prevMenuDir = 0;
            if (prevH != 0) EnqueueInput(false, prevH);
            if (prevV != 0) EnqueueInput(false, prevV);
            return;
        }

        int newH = nx < -0.22f ? -3 : (nx > 0.22f ? -4 : 0);
        int newV = ny < -0.52f ? -1 : (ny > 0.52f ? -2 : 0);

        // In menus/dialogues, treat dominant axis as discrete navigation
        if (!IsInActiveGameplay)
        {
            int menuDir = 0;
            if (Math.Abs(ny) >= Math.Abs(nx) && Math.Abs(ny) > 0.35f)
                menuDir = ny < 0 ? -1 : -2;
            else if (Math.Abs(nx) > 0.35f)
                menuDir = nx < 0 ? -3 : -4;

            long now = Stopwatch.GetTimestamp();
            if (menuDir != _prevMenuDir)
            {
                if (_prevMenuDir != 0) EnqueueInput(false, _prevMenuDir);
                _prevMenuDir = menuDir;
                if (menuDir != 0)
                {
                    EnqueueInput(true, menuDir);
                    _nextMenuRepeatTicks = now + Stopwatch.Frequency * 260 / 1000;
                }
            }
            else if (menuDir != 0 && now >= _nextMenuRepeatTicks)
            {
                EnqueueInput(true, menuDir);
                _nextMenuRepeatTicks = now + Stopwatch.Frequency * 150 / 1000;
            }

            _joyHorizDir = newH;
            _joyVertDir = newV;
            return;
        }

        // Active gameplay: update horizontal & vertical joystick axes smoothly
        if (newH != _joyHorizDir)
        {
            int oldH = _joyHorizDir;
            _joyHorizDir = newH;
            if (newH != 0)
                EnqueueInput(true, newH);
            else if (oldH != 0)
                EnqueueInput(false, oldH);
        }

        if (newV != _joyVertDir)
        {
            int oldV = _joyVertDir;
            _joyVertDir = newV;
            if (newV != 0)
                EnqueueInput(true, newV);
            else if (oldV != 0)
                EnqueueInput(false, oldV);
        }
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

    private void EnqueueInput(bool isPress, int jKey)
    {
        _inputQueue.Enqueue(new InputEvent(isPress, jKey));
        JThread.WakeIfIdle();
    }

    private int ResolveJumpKey(int rawKey)
    {
        if (rawKey != KeySpaceJumpSentinel) return rawKey;
        int hDir = _joyHorizDir;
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

                if (isHoriz && onLadder && _joyVertDir != 0)
                    continue;
                if (isVert && !onLadder && _joyHorizDir != 0)
                    continue;
                if (isHoriz && _pendingTapDir == key)
                    continue;

                _game.keyReleased(key);
            }
        }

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
        if (!IsInActiveGameplay || _game.auto_move != 0 || _game.h_dem == 99)
        {
            _pendingTapDir = 0;
            return;
        }

        int dirKey = _joyHorizDir;
        bool upDown = _joyVertDir == -1;
        bool downDown = _joyVertDir == -2;

        // Ladder climbing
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

        // Auto-grab ladder while holding Up/Down on ground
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

        int effectiveDir = dirKey;
        if (effectiveDir == 0 && _pendingTapDir != 0)
            effectiveDir = _pendingTapDir;
        _pendingTapDir = 0;

        if (effectiveDir == 0)
        {
            _game.tmp_move = 0;
            if (_game.h_dir == 2 || _game.h_dir == 4)
                _game.h_dir = 0;
            return;
        }

        if (_game.h_mo >= 6 && _game.h_mo <= 14 && _game.h_mo != 10 && _game.h_mo != 12)
        {
            _game.tmp_move = (effectiveDir == -3) ? -1 : 1;
            return;
        }

        if (_game.h_mo == 4 || _game.h_mo == 5 || _game.h_mo == 12 || _game.w_dir != 0)
            return;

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

    private sealed class GameCanvasView : UIView
    {
        private readonly GameScreen _game;
        private readonly Func<CGPoint> _shakeProvider;
        private readonly Action<bool, float, float> _onTouch;
        private readonly Action<bool> _onInterpChanged;

        public GameCanvasView(GameScreen game, Func<CGPoint> shakeProvider, Action<bool, float, float> onTouch, Action<bool> onInterpChanged)
        {
            _game = game;
            _shakeProvider = shakeProvider;
            _onTouch = onTouch;
            _onInterpChanged = onInterpChanged;
            Opaque = true;
            MultipleTouchEnabled = true;
            Layer.BorderColor = UIColor.FromRGBA((byte)255, (byte)255, (byte)255, (byte)45).CGColor;
            Layer.BorderWidth = 1f;
            Layer.CornerRadius = 6f;
            ClipsToBounds = true;
        }

        public override void Draw(CGRect rect)
        {
            var ctx = UIGraphics.GetCurrentContext();
            if (ctx == null) return;

            ctx.SetFillColor(0f, 0f, 0f, 1f);
            ctx.FillRect(Bounds);

            var shake = _shakeProvider();
            var dest = new CGRect(shake.X, shake.Y, Bounds.Width, Bounds.Height);
            bool active = _game.RenderInterpolated(ctx, dest, Stopwatch.GetTimestamp());
            _onInterpChanged?.Invoke(active);
        }

        public override void TouchesBegan(NSSet touches, UIEvent evt)
        {
            if (touches.AnyObject is UITouch t && Bounds.Width > 0 && Bounds.Height > 0)
            {
                var p = t.LocationInView(this);
                float gx = (float)(p.X * JCanvas.ScreenWidth / Bounds.Width);
                float gy = (float)(p.Y * JCanvas.ScreenHeight / Bounds.Height);
                _onTouch?.Invoke(true, gx, gy);
            }
        }

        public override void TouchesEnded(NSSet touches, UIEvent evt)
        {
            if (touches.AnyObject is UITouch t && Bounds.Width > 0 && Bounds.Height > 0)
            {
                var p = t.LocationInView(this);
                float gx = (float)(p.X * JCanvas.ScreenWidth / Bounds.Width);
                float gy = (float)(p.Y * JCanvas.ScreenHeight / Bounds.Height);
                _onTouch?.Invoke(false, gx, gy);
            }
        }

        public override void TouchesCancelled(NSSet touches, UIEvent evt)
        {
            TouchesEnded(touches, evt);
        }
    }
}

public class VirtualJoystickView : UIView
{
    public event Action<float, float, bool> OnDirectionChanged;

    private UITouch _trackingTouch;
    private CGPoint _knobOffset = CGPoint.Empty;
    private bool _active = false;

    public VirtualJoystickView()
    {
        BackgroundColor = UIColor.Clear;
        MultipleTouchEnabled = true;
        Opaque = false;
    }

    public override void Draw(CGRect rect)
    {
        var ctx = UIGraphics.GetCurrentContext();
        if (ctx == null) return;

        double size = Math.Min((double)Bounds.Width, (double)Bounds.Height);
        double radius = size * 0.46;
        var center = new CGPoint(Bounds.GetMidX(), Bounds.GetMidY());

        // Outer translucent ring
        var outerRect = new CGRect((double)center.X - radius, (double)center.Y - radius, radius * 2.0, radius * 2.0);
        ctx.SetFillColor(1f, 1f, 1f, _active ? 0.14f : 0.08f);
        ctx.FillEllipseInRect(outerRect);
        ctx.SetStrokeColor(1f, 1f, 1f, _active ? 0.45f : 0.25f);
        ctx.SetLineWidth(2f);
        ctx.StrokeEllipseInRect(outerRect);

        // Subtle directional ticks (Up/Down/Left/Right)
        ctx.SetFillColor(1f, 1f, 1f, 0.32f);
        double dotR = 3.0;
        double tickDist = radius * 0.72;
        ctx.FillEllipseInRect(new CGRect((double)center.X - tickDist - dotR, (double)center.Y - dotR, dotR * 2.0, dotR * 2.0));
        ctx.FillEllipseInRect(new CGRect((double)center.X + tickDist - dotR, (double)center.Y - dotR, dotR * 2.0, dotR * 2.0));
        ctx.FillEllipseInRect(new CGRect((double)center.X - dotR, (double)center.Y - tickDist - dotR, dotR * 2.0, dotR * 2.0));
        ctx.FillEllipseInRect(new CGRect((double)center.X - dotR, (double)center.Y + tickDist - dotR, dotR * 2.0, dotR * 2.0));

        // Inner circular thumb knob
        double knobR = radius * 0.42;
        double knobCx = (double)center.X + (double)_knobOffset.X;
        double knobCy = (double)center.Y + (double)_knobOffset.Y;
        var knobRect = new CGRect(knobCx - knobR, knobCy - knobR, knobR * 2.0, knobR * 2.0);

        ctx.SetFillColor(0.95f, 0.97f, 1f, _active ? 0.48f : 0.28f);
        ctx.FillEllipseInRect(knobRect);
        ctx.SetStrokeColor(1f, 1f, 1f, _active ? 0.85f : 0.50f);
        ctx.SetLineWidth(2f);
        ctx.StrokeEllipseInRect(knobRect);
    }

    private void UpdateFromPoint(CGPoint p)
    {
        var center = new CGPoint(Bounds.GetMidX(), Bounds.GetMidY());
        double maxDist = Math.Min((double)Bounds.Width, (double)Bounds.Height) * 0.36;
        if (maxDist <= 1.0) return;

        double dx = (double)p.X - (double)center.X;
        double dy = (double)p.Y - (double)center.Y;
        double dist = Math.Sqrt(dx * dx + dy * dy);
        if (dist > maxDist)
        {
            double scale = maxDist / dist;
            dx *= scale;
            dy *= scale;
        }

        _knobOffset = new CGPoint(dx, dy);
        SetNeedsDisplay();

        float nx = (float)(dx / maxDist);
        float ny = (float)(dy / maxDist);
        OnDirectionChanged?.Invoke(nx, ny, true);
    }

    public override void TouchesBegan(NSSet touches, UIEvent evt)
    {
        if (_trackingTouch != null) return;
        foreach (NSObject obj in touches)
        {
            if (obj is UITouch t)
            {
                _trackingTouch = t;
                _active = true;
                UpdateFromPoint(t.LocationInView(this));
                break;
            }
        }
    }

    public override void TouchesMoved(NSSet touches, UIEvent evt)
    {
        if (_trackingTouch != null && touches.Contains(_trackingTouch))
        {
            UpdateFromPoint(_trackingTouch.LocationInView(this));
        }
    }

    public override void TouchesEnded(NSSet touches, UIEvent evt)
    {
        if (_trackingTouch != null && touches.Contains(_trackingTouch))
        {
            _trackingTouch = null;
            _active = false;
            _knobOffset = CGPoint.Empty;
            SetNeedsDisplay();
            OnDirectionChanged?.Invoke(0f, 0f, false);
        }
    }

    public override void TouchesCancelled(NSSet touches, UIEvent evt)
    {
        TouchesEnded(touches, evt);
    }
}

public class RoundActionButton : UIView
{
    public event Action OnPressed;
    public event Action OnReleased;

    private readonly UILabel _label;
    private UITouch _trackingTouch;

    public RoundActionButton(string title, UIColor fillColor, UIColor borderColor, float fontSize)
    {
        BackgroundColor = fillColor;
        Alpha = 0.84f;
        MultipleTouchEnabled = true;
        Layer.BorderColor = borderColor.CGColor;
        Layer.BorderWidth = 2f;
        Layer.ShadowColor = UIColor.Black.CGColor;
        Layer.ShadowOpacity = 0.45f;
        Layer.ShadowRadius = 4f;
        Layer.ShadowOffset = new CGSize(0, 2);

        _label = new UILabel
        {
            Text = title,
            TextColor = UIColor.White,
            Font = UIFont.BoldSystemFontOfSize(fontSize),
            TextAlignment = UITextAlignment.Center,
            UserInteractionEnabled = false
        };
        AddSubview(_label);
    }

    public override void LayoutSubviews()
    {
        base.LayoutSubviews();
        Layer.CornerRadius = (nfloat)(Math.Min((double)Bounds.Width, (double)Bounds.Height) * 0.5);
        _label.Frame = Bounds;
    }

    private void SetPressedVisual(bool pressed)
    {
        Alpha = pressed ? 0.98f : 0.84f;
        Transform = pressed ? CGAffineTransform.MakeScale(0.92f, 0.92f) : CGAffineTransform.MakeIdentity();
    }

    public override void TouchesBegan(NSSet touches, UIEvent evt)
    {
        if (_trackingTouch != null) return;
        foreach (NSObject obj in touches)
        {
            if (obj is UITouch t)
            {
                _trackingTouch = t;
                SetPressedVisual(true);
                try
                {
                    using var gen = new UIImpactFeedbackGenerator(UIImpactFeedbackStyle.Light);
                    gen.ImpactOccurred();
                }
                catch { }
                OnPressed?.Invoke();
                break;
            }
        }
    }

    public override void TouchesEnded(NSSet touches, UIEvent evt)
    {
        if (_trackingTouch != null && touches.Contains(_trackingTouch))
        {
            _trackingTouch = null;
            SetPressedVisual(false);
            OnReleased?.Invoke();
        }
    }

    public override void TouchesCancelled(NSSet touches, UIEvent evt)
    {
        TouchesEnded(touches, evt);
    }
}

public class PillButton : UIButton
{
    public PillButton(string title) : base(UIButtonType.System)
    {
        SetTitle(title, UIControlState.Normal);
        SetTitleColor(UIColor.White, UIControlState.Normal);
        TitleLabel.Font = UIFont.BoldSystemFontOfSize(11f);
        BackgroundColor = UIColor.FromRGBA((byte)255, (byte)255, (byte)255, (byte)32);
        Layer.CornerRadius = 12f;
        Layer.BorderWidth = 1f;
        Layer.BorderColor = UIColor.FromRGBA((byte)255, (byte)255, (byte)255, (byte)80).CGColor;
    }
}
