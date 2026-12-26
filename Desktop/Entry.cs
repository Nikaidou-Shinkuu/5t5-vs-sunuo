using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Drawing;

[assembly: AssemblyTitle("新宿决战 · 夜幕")]
[assembly: AssemblyProduct("Shinjuku Nightfall")]
[assembly: AssemblyVersion("1.1.0.0")]
[assembly: AssemblyFileVersion("1.1.0.0")]

namespace Night
{
    static class Entry
    {
        [DllImport("user32.dll")]
        static extern bool SetProcessDPIAware();
        public static string UserPath;
        public static bool Headless;
        public static void Log(string s)
        {
            try
            {
                File.AppendAllText(Path.Combine(UserPath, "player.log"), DateTime.Now.ToString("HH:mm:ss.fff") + " " + s + Environment.NewLine, Encoding.UTF8);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
        static void WindowIcon()
        {
            using (var icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath))
            {
                if (icon == null)
                    return;
                using (var bmp = icon.ToBitmap())
                {
                    byte[] pixels = new byte[bmp.Width * bmp.Height * 4];
                    for (int y = 0; y < bmp.Height; y++)
                        for (int x = 0; x < bmp.Width; x++)
                        {
                            var c = bmp.GetPixel(x, y);
                            int i = (y * bmp.Width + x) * 4;
                            pixels[i] = c.R;
                            pixels[i + 1] = c.G;
                            pixels[i + 2] = c.B;
                            pixels[i + 3] = c.A;
                        }
                    var pin = GCHandle.Alloc(pixels, GCHandleType.Pinned);
                    try
                    {
                        R.SetWindowIcon(new Img(pin.AddrOfPinnedObject(), bmp.Width, bmp.Height));
                    }
                    finally { pin.Free(); }
                }
            }
        }
        public static void Capture(string path)
        {
            int w = R.GetRenderWidth(), h = R.GetRenderHeight();
            Img image = new Img(R.rlReadScreenPixels(w, h), w, h);
            try
            {
                int length;
                IntPtr data = R.ExportImageToMemory(image, ".png", out length);
                if (data == IntPtr.Zero)
                    throw new IOException("Capture failed " + path);
                try
                {
                    byte[] bytes = new byte[length];
                    Marshal.Copy(data, bytes, 0, bytes.Length);
                    File.WriteAllBytes(path, bytes);
                }
                finally { R.MemFree(data); }
                Log("CAPTURE " + path + " " + image.w + "x" + image.h);
            }
            finally { R.UnloadImage(image); }
        }
        [STAThread]
        public static int Main(string[] args)
        {
            Headless = args.Length > 0 && args[0] == "--qa";
            UserPath = Headless ? Path.GetFullPath(args.Length > 1 ? args[1] : "qa") :
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ShinjukuNightfall");
            bool opened = false;
            try
            {
                SetProcessDPIAware();
                Directory.CreateDirectory(UserPath);
                File.WriteAllText(Path.Combine(UserPath, "player.log"), "Shinjuku Nightfall 1.1.0\n");
                R.SetTraceLogLevel(Headless ? 3 : 4);
                R.SetConfigFlags(0x04u | (Headless ? (0x80u | 0x100u) : 0x40u));
                R.InitWindow(1280, 720, R.Utf("新宿决战  /  NIGHTFALL"));
                if (!R.IsWindowReady())
                    throw new ApplicationException("无法创建 OpenGL 窗口。");
                opened = true;
                try
                {
                    WindowIcon();
                }
                catch (Exception ex) { Log("Window icon: " + ex.Message); }
                R.SetWindowMinSize(800, 450);
                R.SetExitKey(0);
                R.SetTargetFPS(Headless ? 0 : 120);
                Log("Window initialized.");
                using (var game = new Game())
                {
                    if (Headless)
                        game.Verify(args.Length > 2 ? args[2] : "all");
                    else
                        game.Run();
                }
                Log("EXIT OK");
                return 0;
            }
            catch (Exception ex)
            {
                Log(ex.ToString());
                if (!Headless)
                    MessageBox.Show("游戏未能运行。\n" + ex.Message + "\n日志位置\n" + UserPath, "新宿决战", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 1;
            }
            finally { if (opened) { R.EnableCursor(); R.CloseWindow(); } }
        }
    }
}
