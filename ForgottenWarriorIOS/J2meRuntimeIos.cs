#nullable disable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using AVFoundation;
using CoreGraphics;
using Foundation;
using UIKit;

namespace ForgottenWarriorPC;

public struct JVal
{
    public int i;
    public long l;
    public object o;

    public static JVal I(int v) => new JVal { i = v };
    public static JVal L(long v) => new JVal { l = v };
    public static JVal O(object v) => new JVal { o = v };
}

public interface JRunnable
{
    void run();
}

public static class JRuntimeHelpers
{
    public static string AssetsDir { get; set; } =
        Path.Combine(NSBundle.MainBundle.ResourcePath ?? AppContext.BaseDirectory, "assets");

    public static string SaveDir { get; set; } =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "save");

    public static string ResolveAssetPath(string resourcePath)
    {
        string clean = resourcePath.TrimStart('/', '\\');
        return Path.Combine(AssetsDir, clean);
    }

    public static string BytesToString(sbyte[] bytes)
    {
        if (bytes == null) return "";
        int len = bytes.Length;
        while (len > 0 && bytes[len - 1] == 0) len--;
        byte[] raw = new byte[len];
        Buffer.BlockCopy(bytes, 0, raw, 0, len);
        return Encoding.UTF8.GetString(raw);
    }

    public static void Gc()
    {
        // Managed automatically by .NET GC
    }
}

public class JClass
{
    public static readonly JClass Instance = new JClass();

    public JInputStream getResourceAsStream(string name)
    {
        string path = JRuntimeHelpers.ResolveAssetPath(name);
        if (!File.Exists(path))
            return null;
        return new JInputStream(File.ReadAllBytes(path));
    }
}

public class JRuntime
{
    private static readonly JRuntime _inst = new JRuntime();
    public static JRuntime getRuntime() => _inst;
}

public class JStringBuffer
{
    private readonly StringBuilder _sb = new StringBuilder();
    public void _init() => _sb.Clear();
    public JStringBuffer append(string s) { _sb.Append(s ?? "null"); return this; }
    public JStringBuffer append(int v) { _sb.Append(v); return this; }
    public JStringBuffer append(object o) { _sb.Append(o?.ToString() ?? "null"); return this; }
    public string toString() => _sb.ToString();
    public override string ToString() => _sb.ToString();
}

public class JRandom
{
    private Random _rng = new Random();
    public void _init() => _rng = new Random();
    public int nextInt() => unchecked((int)(_rng.Next() ^ (_rng.Next(2) << 31)));
}

public class JThread
{
    private JRunnable _target;
    private Thread _thread;

    private static readonly ManualResetEventSlim _wakeEvent = new ManualResetEventSlim(false);
    private static long _nextDeadlineTicks = 0;

    public static double SpeedMultiplier { get; set; } = 1.0;
    public static double LastTickDurationMs { get; private set; } = 65.0;
    public static event Action OnBeforeTick;

    public void _init(JRunnable target)
    {
        _target = target;
    }

    public void start()
    {
        _thread = new Thread(() =>
        {
            try
            {
                _target?.run();
            }
            catch (ThreadInterruptedException) { }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Game thread error: {ex}");
            }
        })
        {
            IsBackground = true,
            Name = "GameScreenLoop"
        };
        _thread.Start();
    }

    public static void WakeIfIdle()
    {
        _wakeEvent.Set();
    }

    public static void ResetPacing()
    {
        _nextDeadlineTicks = 0;
    }

    public static void sleep(long ms)
    {
        if (ms <= 0)
        {
            OnBeforeTick?.Invoke();
            return;
        }

        bool isGameplayTick = (ms >= 15 && ms <= 95);
        double targetMs = isGameplayTick
            ? (ms + 42.0) / Math.Clamp(SpeedMultiplier, 0.5, 2.5)
            : ms;

        if (isGameplayTick)
        {
            LastTickDurationMs = Math.Clamp(targetMs, 16.0, 250.0);
            long freq = Stopwatch.Frequency;
            long targetTicks = (long)Math.Round(targetMs * freq / 1000.0);
            long now = Stopwatch.GetTimestamp();

            if (_nextDeadlineTicks == 0 || now - _nextDeadlineTicks > targetTicks * 2 || _nextDeadlineTicks - now > targetTicks * 3)
            {
                _nextDeadlineTicks = now + targetTicks;
            }
            else
            {
                _nextDeadlineTicks += targetTicks;
            }

            while (true)
            {
                long remTicks = _nextDeadlineTicks - Stopwatch.GetTimestamp();
                if (remTicks <= 0) break;
                double remMs = remTicks * 1000.0 / freq;
                if (remMs > 2.5)
                {
                    Thread.Sleep((int)(remMs - 1.5));
                }
                else
                {
                    Thread.SpinWait(64);
                }
            }
        }
        else
        {
            _nextDeadlineTicks = 0;
            int waitMs = (int)Math.Clamp(Math.Round(targetMs), 1, int.MaxValue);
            if (ms >= 100)
            {
                _wakeEvent.Reset();
                _wakeEvent.Wait(waitMs);
            }
            else
            {
                Thread.Sleep(waitMs);
            }
        }

        OnBeforeTick?.Invoke();
    }
}

public class JInputStream
{
    protected byte[] _data;
    protected int _pos;

    public JInputStream() { }
    public JInputStream(byte[] data) { _data = data; _pos = 0; }

    public int read(sbyte[] buf)
    {
        if (_data == null || _pos >= _data.Length) return -1;
        int n = Math.Min(buf.Length, _data.Length - _pos);
        for (int i = 0; i < n; i++)
            buf[i] = unchecked((sbyte)_data[_pos + i]);
        _pos += n;
        return n;
    }

    public int readByte()
    {
        if (_data == null || _pos >= _data.Length) return -1;
        return _data[_pos++];
    }
}

public class JByteArrayInputStream : JInputStream
{
    public void _init(sbyte[] buf)
    {
        _data = new byte[buf.Length];
        Buffer.BlockCopy(buf, 0, _data, 0, buf.Length);
        _pos = 0;
    }
}

public class JByteArrayOutputStream
{
    private MemoryStream _ms = new MemoryStream();
    public void _init() => _ms = new MemoryStream();
    public void WriteByte(byte b) => _ms.WriteByte(b);

    public sbyte[] toByteArray()
    {
        byte[] raw = _ms.ToArray();
        sbyte[] res = new sbyte[raw.Length];
        Buffer.BlockCopy(raw, 0, res, 0, raw.Length);
        return res;
    }
}

public class JDataInputStream
{
    private JInputStream _in;
    public void _init(JInputStream input) => _in = input;

    public int readInt()
    {
        int b1 = _in.readByte();
        int b2 = _in.readByte();
        int b3 = _in.readByte();
        int b4 = _in.readByte();
        if ((b1 | b2 | b3 | b4) < 0) throw new EndOfStreamException();
        return (b1 << 24) | (b2 << 16) | (b3 << 8) | b4;
    }
}

public class JDataOutputStream
{
    private JByteArrayOutputStream _out;
    public void _init(JByteArrayOutputStream output) => _out = output;

    public void writeInt(int v)
    {
        _out.WriteByte((byte)((v >> 24) & 0xFF));
        _out.WriteByte((byte)((v >> 16) & 0xFF));
        _out.WriteByte((byte)((v >> 8) & 0xFF));
        _out.WriteByte((byte)(v & 0xFF));
    }
}

public class JImage
{
    private readonly object _imgLock = new object();
    private CGBitmapContext _bitmapCtx;
    private CGImage _cachedImage;
    private bool _dirty;

    public int Width { get; }
    public int Height { get; }

    private JImage(CGImage img)
    {
        _cachedImage = img;
        Width = (int)img.Width;
        Height = (int)img.Height;
    }

    private JImage(CGBitmapContext ctx, int width, int height)
    {
        _bitmapCtx = ctx;
        Width = width;
        Height = height;
        _dirty = true;
    }

    internal CGBitmapContext BitmapContext => _bitmapCtx;
    internal object SyncRoot => _imgLock;

    internal void MarkDirty()
    {
        _dirty = true;
    }

    public CGImage GetCGImage()
    {
        if (_bitmapCtx == null) return _cachedImage;
        lock (_imgLock)
        {
            if (_dirty || _cachedImage == null)
            {
                _cachedImage?.Dispose();
                _cachedImage = _bitmapCtx.ToImage();
                _dirty = false;
            }
            return _cachedImage;
        }
    }

    public static JImage createImage(int width, int height)
    {
        int w = Math.Max(1, width);
        int h = Math.Max(1, height);
        using var cs = CGColorSpace.CreateDeviceRGB();
        var ctx = new CGBitmapContext(
            IntPtr.Zero,
            w,
            h,
            8,
            w * 4,
            cs,
            CGBitmapFlags.PremultipliedLast | CGBitmapFlags.ByteOrder32Big);

        // Flip to top-left origin to match J2ME / UIKit coordinates
        ctx.TranslateCTM(0, h);
        ctx.ScaleCTM(1, -1);
        ctx.InterpolationQuality = CGInterpolationQuality.None;
        ctx.SetShouldAntialias(false);

        ctx.SetFillColor(1f, 1f, 1f, 1f);
        ctx.FillRect(new CGRect(0, 0, w, h));

        return new JImage(ctx, w, h);
    }

    public static JImage createImage(string path)
    {
        string full = JRuntimeHelpers.ResolveAssetPath(path);
        if (!File.Exists(full))
            throw new FileNotFoundException($"Image not found: {path}", full);

        using var uiImg = UIImage.FromFile(full);
        if (uiImg?.CGImage == null)
            throw new InvalidOperationException($"Failed to decode image: {path}");

        // Copy into a standalone CGImage so UIImage can be disposed safely
        var cg = uiImg.CGImage;
        int w = (int)cg.Width;
        int h = (int)cg.Height;
        using var cs = CGColorSpace.CreateDeviceRGB();
        using var ctx = new CGBitmapContext(
            IntPtr.Zero,
            w,
            h,
            8,
            w * 4,
            cs,
            CGBitmapFlags.PremultipliedLast | CGBitmapFlags.ByteOrder32Big);
        ctx.DrawImage(new CGRect(0, 0, w, h), cg);
        return new JImage(ctx.ToImage());
    }

    public JGraphics getGraphics()
    {
        return new JGraphics(this);
    }
}

public enum DrawCmdKind : byte
{
    FillRect,
    DrawRect,
    DrawImage,
    DrawString
}

public struct DrawCmd
{
    public DrawCmdKind Kind;
    public int X;
    public int Y;
    public int W;
    public int H;
    public int ColorRgb;
    public JImage Image;
    public string Text;
    public int SpriteGroup;
    public bool HasPrev;
    public int PrevX;
    public int PrevY;
}

public class JGraphics
{
    public const int HCENTER = 1;
    public const int VCENTER = 2;
    public const int LEFT = 4;
    public const int RIGHT = 8;
    public const int TOP = 16;
    public const int BOTTOM = 32;
    public const int BASELINE = 64;

    private readonly JImage _targetImage;
    private List<DrawCmd> _recordList;
    private Func<JImage, int> _spriteClassifier;
    private int _currentRgb;

    private static readonly UIFont DefaultFont = UIFont.SystemFontOfSize(9.5f, UIFontWeight.Regular);

    public JGraphics(JImage targetImage)
    {
        _targetImage = targetImage;
    }

    public JGraphics(List<DrawCmd> recordList)
    {
        _recordList = recordList;
    }

    public void SetRecordTarget(List<DrawCmd> recordList, Func<JImage, int> classifier)
    {
        _recordList = recordList;
        _spriteClassifier = classifier;
        _currentRgb = 0;
    }

    public void setColor(int rgb)
    {
        _currentRgb = rgb;
    }

    private static void ApplyColor(CGContext ctx, int rgb)
    {
        nfloat r = ((rgb >> 16) & 0xFF) / 255f;
        nfloat g = ((rgb >> 8) & 0xFF) / 255f;
        nfloat b = (rgb & 0xFF) / 255f;
        ctx.SetFillColor(r, g, b, 1f);
        ctx.SetStrokeColor(r, g, b, 1f);
    }

    private static UIColor ToUIColor(int rgb)
    {
        return UIColor.FromRGB((rgb >> 16) & 0xFF, (rgb >> 8) & 0xFF, rgb & 0xFF);
    }

    private static void DrawCGImageUpright(CGContext ctx, CGImage cg, nfloat x, nfloat y, nfloat w, nfloat h)
    {
        ctx.SaveState();
        ctx.TranslateCTM(x, y + h);
        ctx.ScaleCTM(1, -1);
        ctx.DrawImage(new CGRect(0, 0, w, h), cg);
        ctx.RestoreState();
    }

    public void fillRect(int x, int y, int width, int height)
    {
        if (width <= 0 || height <= 0) return;
        if (_recordList != null)
        {
            _recordList.Add(new DrawCmd
            {
                Kind = DrawCmdKind.FillRect,
                X = x,
                Y = y,
                W = width,
                H = height,
                ColorRgb = _currentRgb
            });
            return;
        }
        if (_targetImage?.BitmapContext == null) return;
        lock (_targetImage.SyncRoot)
        {
            var ctx = _targetImage.BitmapContext;
            ApplyColor(ctx, _currentRgb);
            ctx.FillRect(new CGRect(x, y, width, height));
            _targetImage.MarkDirty();
        }
    }

    public void drawRect(int x, int y, int width, int height)
    {
        if (width < 0 || height < 0) return;
        if (_recordList != null)
        {
            _recordList.Add(new DrawCmd
            {
                Kind = DrawCmdKind.DrawRect,
                X = x,
                Y = y,
                W = width,
                H = height,
                ColorRgb = _currentRgb
            });
            return;
        }
        if (_targetImage?.BitmapContext == null) return;
        lock (_targetImage.SyncRoot)
        {
            var ctx = _targetImage.BitmapContext;
            ApplyColor(ctx, _currentRgb);
            ctx.SetLineWidth(1f);
            ctx.StrokeRect(new CGRect(x + 0.5f, y + 0.5f, width, height));
            _targetImage.MarkDirty();
        }
    }

    public void drawImage(JImage img, int x, int y, int anchor)
    {
        if (img == null) return;
        if (anchor == 0) anchor = TOP | LEFT;

        if (_recordList != null)
        {
            int group = _spriteClassifier != null ? _spriteClassifier(img) : 0;
            _recordList.Add(new DrawCmd
            {
                Kind = DrawCmdKind.DrawImage,
                X = x,
                Y = y,
                W = anchor,
                Image = img,
                SpriteGroup = group
            });
            return;
        }

        if (_targetImage?.BitmapContext == null) return;
        var cg = img.GetCGImage();
        if (cg == null) return;

        int dx = x;
        int dy = y;
        if ((anchor & HCENTER) != 0) dx -= img.Width / 2;
        else if ((anchor & RIGHT) != 0) dx -= img.Width;

        if ((anchor & VCENTER) != 0) dy -= img.Height / 2;
        else if ((anchor & BOTTOM) != 0) dy -= img.Height;

        lock (_targetImage.SyncRoot)
        {
            DrawCGImageUpright(_targetImage.BitmapContext, cg, dx, dy, img.Width, img.Height);
            _targetImage.MarkDirty();
        }
    }

    public void drawString(string str, int x, int y, int anchor)
    {
        if (string.IsNullOrEmpty(str)) return;
        if (anchor == 0) anchor = TOP | LEFT;

        if (_recordList != null)
        {
            _recordList.Add(new DrawCmd
            {
                Kind = DrawCmdKind.DrawString,
                X = x,
                Y = y,
                W = anchor,
                ColorRgb = _currentRgb,
                Text = str
            });
            return;
        }

        if (_targetImage?.BitmapContext == null) return;
        lock (_targetImage.SyncRoot)
        {
            var ctx = _targetImage.BitmapContext;
            UIGraphics.PushContext(ctx);
            try
            {
                DrawStringInCurrentContext(str, x, y, anchor, _currentRgb);
            }
            finally
            {
                UIGraphics.PopContext();
            }
            _targetImage.MarkDirty();
        }
    }

    private static void DrawStringInCurrentContext(string str, float x, float y, int anchor, int rgb)
    {
        using var ns = new NSString(str);
        var attrs = new UIStringAttributes
        {
            Font = DefaultFont,
            ForegroundColor = ToUIColor(rgb)
        };
        CGSize sz = ns.GetSizeUsingAttributes(attrs);

        nfloat dx = x;
        nfloat dy = y;
        if ((anchor & HCENTER) != 0) dx -= sz.Width * 0.5f;
        else if ((anchor & RIGHT) != 0) dx -= sz.Width;

        if ((anchor & BOTTOM) != 0) dy -= sz.Height;
        else if ((anchor & BASELINE) != 0) dy -= sz.Height * 0.8f;
        else if ((anchor & VCENTER) != 0) dy -= sz.Height * 0.5f;

        ns.DrawString(new CGPoint(dx, dy), attrs);
    }

    public static void RenderCommands(CGContext ctx, List<DrawCmd> cmds, float alpha, CGRect destRect)
    {
        ctx.SaveState();
        try
        {
            ctx.ClipToRect(destRect);
            ctx.TranslateCTM(destRect.X, destRect.Y);
            nfloat sx = destRect.Width / (nfloat)JCanvas.ScreenWidth;
            nfloat sy = destRect.Height / (nfloat)JCanvas.ScreenHeight;
            ctx.ScaleCTM(sx, sy);

            ctx.InterpolationQuality = CGInterpolationQuality.None;
            ctx.SetShouldAntialias(false);

            for (int i = 0; i < cmds.Count; i++)
            {
                var cmd = cmds[i];
                switch (cmd.Kind)
                {
                    case DrawCmdKind.FillRect:
                        ApplyColor(ctx, cmd.ColorRgb);
                        ctx.FillRect(new CGRect(cmd.X, cmd.Y, cmd.W, cmd.H));
                        break;

                    case DrawCmdKind.DrawRect:
                        ApplyColor(ctx, cmd.ColorRgb);
                        ctx.SetLineWidth(1f);
                        ctx.StrokeRect(new CGRect(cmd.X + 0.5f, cmd.Y + 0.5f, cmd.W, cmd.H));
                        break;

                    case DrawCmdKind.DrawImage:
                    {
                        var img = cmd.Image;
                        if (img == null) break;
                        var cg = img.GetCGImage();
                        if (cg == null) break;

                        float lx = cmd.HasPrev ? cmd.PrevX + (cmd.X - cmd.PrevX) * alpha : cmd.X;
                        float ly = cmd.HasPrev ? cmd.PrevY + (cmd.Y - cmd.PrevY) * alpha : cmd.Y;
                        int anchor = cmd.W;
                        if ((anchor & HCENTER) != 0) lx -= img.Width * 0.5f;
                        else if ((anchor & RIGHT) != 0) lx -= img.Width;

                        if ((anchor & VCENTER) != 0) ly -= img.Height * 0.5f;
                        else if ((anchor & BOTTOM) != 0) ly -= img.Height;

                        DrawCGImageUpright(ctx, cg, lx, ly, img.Width, img.Height);
                        break;
                    }

                    case DrawCmdKind.DrawString:
                        if (string.IsNullOrEmpty(cmd.Text)) break;
                        ctx.SetShouldAntialias(true);
                        DrawStringInCurrentContext(cmd.Text, cmd.X, cmd.Y, cmd.W, cmd.ColorRgb);
                        ctx.SetShouldAntialias(false);
                        break;
                }
            }
        }
        finally
        {
            ctx.RestoreState();
        }
    }
}

public class JRecordStore
{
    private readonly string _filePath;
    private readonly List<byte[]> _records = new List<byte[]>();

    private JRecordStore(string filePath)
    {
        _filePath = filePath;
        Load();
    }

    public static JRecordStore openRecordStore(string name, bool createIfNecessary)
    {
        Directory.CreateDirectory(JRuntimeHelpers.SaveDir);
        string safe = string.Concat(name.Split(Path.GetInvalidFileNameChars()));
        string path = Path.Combine(JRuntimeHelpers.SaveDir, safe + ".rms");
        if (!File.Exists(path) && !createIfNecessary)
            throw new IOException("RecordStore not found: " + name);
        return new JRecordStore(path);
    }

    private void Load()
    {
        _records.Clear();
        if (!File.Exists(_filePath)) return;
        using var br = new BinaryReader(File.OpenRead(_filePath));
        int count = br.ReadInt32();
        for (int i = 0; i < count; i++)
        {
            int len = br.ReadInt32();
            _records.Add(br.ReadBytes(len));
        }
    }

    private void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath));
        using var bw = new BinaryWriter(File.Create(_filePath));
        bw.Write(_records.Count);
        foreach (var rec in _records)
        {
            bw.Write(rec.Length);
            bw.Write(rec);
        }
    }

    public int getNumRecords() => _records.Count;

    public sbyte[] getRecord(int recordId)
    {
        int idx = recordId - 1;
        if (idx < 0 || idx >= _records.Count)
            throw new Exception("Invalid recordId: " + recordId);
        byte[] raw = _records[idx];
        sbyte[] res = new sbyte[raw.Length];
        Buffer.BlockCopy(raw, 0, res, 0, raw.Length);
        return res;
    }

    public int addRecord(sbyte[] data, int offset, int numBytes)
    {
        byte[] raw = new byte[numBytes];
        for (int i = 0; i < numBytes; i++)
            raw[i] = unchecked((byte)data[offset + i]);
        _records.Add(raw);
        Save();
        return _records.Count;
    }

    public void setRecord(int recordId, sbyte[] newData, int offset, int numBytes)
    {
        int idx = recordId - 1;
        if (idx < 0 || idx >= _records.Count)
            throw new Exception("Invalid recordId: " + recordId);
        byte[] raw = new byte[numBytes];
        for (int i = 0; i < numBytes; i++)
            raw[i] = unchecked((byte)newData[offset + i]);
        _records[idx] = raw;
        Save();
    }

    public void closeRecordStore()
    {
        Save();
    }
}

public class JAudioClip
{
    public static bool Muted { get; set; } = false;
    private static readonly object _audioLock = new object();
    private static AVMidiPlayer _currentPlayer;

    private string _filePath;

    public void _init(int type, string filename)
    {
        _filePath = JRuntimeHelpers.ResolveAssetPath(filename);
    }

    public void play(int loop, int volume)
    {
        if (Muted || string.IsNullOrEmpty(_filePath) || !File.Exists(_filePath)) return;
        string path = _filePath;
        ThreadPool.QueueUserWorkItem(_ =>
        {
            lock (_audioLock)
            {
                try
                {
                    StopInternal();
                    using var url = NSUrl.FromFilename(path);
                    var player = new AVMidiPlayer(url, null, out NSError err);
                    if (err == null && player != null)
                    {
                        player.PrepareToPlay();
                        player.Play(() => { });
                        _currentPlayer = player;
                    }
                }
                catch { }
            }
        });
    }

    public void stop()
    {
        ThreadPool.QueueUserWorkItem(_ =>
        {
            lock (_audioLock)
            {
                StopInternal();
            }
        });
    }

    public static void StopAll()
    {
        lock (_audioLock)
        {
            StopInternal();
        }
    }

    private static void StopInternal()
    {
        if (_currentPlayer != null)
        {
            try
            {
                _currentPlayer.Stop();
                _currentPlayer.Dispose();
            }
            catch { }
            _currentPlayer = null;
        }
    }
}

public static class JVibration
{
    public static event Action<int> OnVibrate;

    public static void start(int durationMs, int strength)
    {
        OnVibrate?.Invoke(durationMs);
        UIApplication.SharedApplication?.InvokeOnMainThread(() =>
        {
            try
            {
                using var gen = new UIImpactFeedbackGenerator(UIImpactFeedbackStyle.Medium);
                gen.Prepare();
                gen.ImpactOccurred();
            }
            catch { }
        });
    }
}

public class JDisplay
{
    public JCanvas Current { get; private set; }
    public void setCurrent(JCanvas c) => Current = c;
}

public class DefaultMidlet
{
    public GameScreen gs;
    public bool start_app = false;
    public event Action OnExitRequested;

    public void destroyApp(bool unconditional) { }
    public void notifyDestroyed()
    {
        JAudioClip.StopAll();
        OnExitRequested?.Invoke();
    }
}

public abstract class JCanvas
{
    public const int ScreenWidth = 240;
    public const int ScreenHeight = 320;

    public readonly object FrameLock = new object();
    private readonly JGraphics _recordGraphics;

    private List<DrawCmd> _recordingCmds = new List<DrawCmd>(128);
    private List<DrawCmd> _currCmds = new List<DrawCmd>(128);
    private List<DrawCmd> _prevCmds = new List<DrawCmd>(128);
    private bool[] _prevMatched = new bool[128];

    private long _frameTimestamp;
    private double _frameDurationMs = 65.0;
    private int _lastContextKey = int.MinValue;
    private bool _hasInterpolatableSprites;

    public Func<JImage, int> SpriteClassifier { get; set; }
    public Func<int> ContextKeyProvider { get; set; }

    public event Action OnFrameReady;
    public event Action OnTickSync;

    protected JCanvas()
    {
        _recordGraphics = new JGraphics(_recordingCmds);
    }

    public void setFullScreenMode(bool mode) { }

    public virtual void paint(JGraphics g) { }
    public virtual void keyPressed(int keyCode) { }
    public virtual void keyReleased(int keyCode) { }
    public virtual void showNotify() { }

    public void repaint()
    {
        OnTickSync?.Invoke();

        _recordingCmds.Clear();
        _recordGraphics.SetRecordTarget(_recordingCmds, SpriteClassifier);
        try
        {
            paint(_recordGraphics);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Paint error: {ex}");
        }

        int ctxKey = ContextKeyProvider != null ? ContextKeyProvider() : 0;
        bool canInterpolate = (ctxKey != 0 && ctxKey == _lastContextKey);
        _lastContextKey = ctxKey;

        lock (FrameLock)
        {
            var recycled = _prevCmds;
            _prevCmds = _currCmds;
            _currCmds = _recordingCmds;
            _recordingCmds = recycled;

            _hasInterpolatableSprites = false;
            if (canInterpolate && _prevCmds.Count > 0)
            {
                if (_prevMatched.Length < _prevCmds.Count)
                    _prevMatched = new bool[_prevCmds.Count * 2];
                Array.Clear(_prevMatched, 0, _prevCmds.Count);

                for (int i = 0; i < _currCmds.Count; i++)
                {
                    var cmd = _currCmds[i];
                    if (cmd.Kind != DrawCmdKind.DrawImage || cmd.SpriteGroup <= 0)
                        continue;

                    int bestIdx = -1;
                    int bestDistSq = int.MaxValue;
                    for (int j = 0; j < _prevCmds.Count; j++)
                    {
                        if (_prevMatched[j]) continue;
                        var prev = _prevCmds[j];
                        if (prev.Kind != DrawCmdKind.DrawImage || prev.SpriteGroup != cmd.SpriteGroup)
                            continue;

                        int dx = cmd.X - prev.X;
                        int dy = cmd.Y - prev.Y;
                        if (Math.Abs(dx) > 28 || Math.Abs(dy) > 36)
                            continue;

                        int distSq = dx * dx + dy * dy;
                        if (distSq < bestDistSq)
                        {
                            bestDistSq = distSq;
                            bestIdx = j;
                        }
                    }

                    if (bestIdx >= 0)
                    {
                        _prevMatched[bestIdx] = true;
                        var prev = _prevCmds[bestIdx];
                        if (prev.X != cmd.X || prev.Y != cmd.Y)
                        {
                            cmd.HasPrev = true;
                            cmd.PrevX = prev.X;
                            cmd.PrevY = prev.Y;
                            _currCmds[i] = cmd;
                            _hasInterpolatableSprites = true;
                        }
                    }
                }
            }

            _frameTimestamp = Stopwatch.GetTimestamp();
            _frameDurationMs = JThread.LastTickDurationMs;
        }

        OnFrameReady?.Invoke();
    }

    public bool RenderInterpolated(CGContext ctx, CGRect destRect, long nowTimestamp)
    {
        lock (FrameLock)
        {
            if (_currCmds.Count == 0) return false;

            float alpha = 1f;
            if (_hasInterpolatableSprites && _frameDurationMs > 1.0)
            {
                double elapsedMs = (nowTimestamp - _frameTimestamp) * 1000.0 / Stopwatch.Frequency;
                alpha = (float)Math.Clamp(elapsedMs / _frameDurationMs, 0.0, 1.0);
            }

            JGraphics.RenderCommands(ctx, _currCmds, alpha, destRect);
            return _hasInterpolatableSprites && alpha < 1f;
        }
    }

    public void serviceRepaints() { }
}
