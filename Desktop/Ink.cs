using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Reflection;

namespace Night
{
    // A growing, on-demand glyph atlas. Changing health, cooldowns and stats
    // only draws cached quads. No per-frame bitmap/texture allocation.
    sealed class Ink : IDisposable
    {
        const int Size = 2048, Padding = 3;
        sealed class Typeface : IDisposable
        {
            readonly PrivateFontCollection fonts = new PrivateFontCollection();
            readonly Dictionary<int, Font> sizes = new Dictionary<int, Font>();
            IntPtr memory;
            public Typeface(string file)
            {
                using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(file))
                using (var reader = new BinaryReader(stream))
                {
                    byte[] bytes = reader.ReadBytes((int)stream.Length);
                    memory = Marshal.AllocHGlobal(bytes.Length);
                    Marshal.Copy(bytes, 0, memory, bytes.Length);
                    fonts.AddMemoryFont(memory, bytes.Length);
                }
                if (fonts.Families.Length == 0)
                    throw new InvalidDataException(file);
            }
            public Font At(int px)
            {
                Font f;
                if (!sizes.TryGetValue(px, out f))
                    sizes[px] = f = new Font(fonts.Families[0], px, FontStyle.Regular, GraphicsUnit.Pixel);
                return f;
            }
            public void Dispose()
            {
                foreach (var f in sizes.Values)
                    f.Dispose();
                fonts.Dispose();
                Marshal.FreeHGlobal(memory);
            }
        }
        struct Letter
        {
            public Tex tex; public Rect src; public float advance;
        }
        readonly Typeface body = new Typeface("ui.ttf"), brush = new Typeface("brush.ttf");
        readonly List<Tex> pages = new List<Tex>();
        readonly Dictionary<int, Letter> glyphs = new Dictionary<int, Letter>();
        readonly StringFormat fmt = (StringFormat)StringFormat.GenericTypographic.Clone();
        readonly Bitmap tile = new Bitmap(512, 512, PixelFormat.Format32bppArgb);
        readonly Graphics g;
        readonly byte[] pixels = new byte[512 * 512 * 4];
        readonly GCHandle pixelPin;
        int nextX, nextY, line;
        public float scale, ox, oy, mx, my;
        public int width, height;
        public Ink()
        {
            fmt.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces | StringFormatFlags.NoWrap | StringFormatFlags.NoClip;
            pixelPin = GCHandle.Alloc(pixels, GCHandleType.Pinned);
            g = Graphics.FromImage(tile);
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            g.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceCopy;
            Begin();
        }
        public void Begin()
        {
            width = R.GetScreenWidth();
            height = R.GetScreenHeight();
            scale = Math.Max(.1f, Math.Min(width / 1280f, height / 720f));
            ox = (width - 1280 * scale) * .5f;
            oy = (height - 720 * scale) * .5f;
            Vec mouse = Entry.Headless ? Controls.point : R.GetMousePosition();
            mx = (mouse.x - ox) / scale;
            my = (mouse.y - oy) / scale;
        }
        Tex NewPage()
        {
            // Raylib's texture allocation takes a CPU buffer. Initialise it to
            // transparent black so that the margins are safe for linear sampling.
            byte[] empty = new byte[Size * Size * 4];
            var pin = GCHandle.Alloc(empty, GCHandleType.Pinned);
            try
            {
                Tex tex = R.LoadTextureFromImage(new Img(pin.AddrOfPinnedObject(), Size, Size));
                R.SetTextureFilter(tex, 1);
                pages.Add(tex);
                nextX = nextY = line = 0;
                return tex;
            }
            finally { pin.Free(); }
        }
        Letter Get(char ch, int px, bool logo)
        {
            int key = (ch << 12) | (logo ? 2048 : 0) | px;
            Letter letter;
            if (glyphs.TryGetValue(key, out letter))
                return letter;
            Font font = (logo ? brush : body).At(px);
            g.Clear(Color.Transparent);
            string str = ch.ToString();
            float advance = ch == ' ' ? px * .32f : g.MeasureString(str, font, 1024, fmt).Width;
            if (advance < 1)
                advance = px;
            int w = Math.Min(512, (int)Math.Ceiling(advance) + 2 * Padding), h = Math.Min(512, (int)Math.Ceiling(font.GetHeight(g)) + 2 * Padding);
            if (nextX + w >= Size)
            {
                nextX = 0;
                nextY += line + 1;
                line = 0;
            }
            if (pages.Count == 0 || nextY + h >= Size)
                NewPage();
            g.DrawString(str, font, Brushes.White, new PointF(Padding, Padding), fmt);
            BitmapData d = tile.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            try
            {
                for (int row = 0; row < h; row++)
                    Marshal.Copy(IntPtr.Add(d.Scan0, d.Stride * row), pixels, row * w * 4, w * 4);
            }
            finally { tile.UnlockBits(d); }
            for (int i = 0; i < w * h * 4; i += 4)
                pixels[i] = pixels[i + 1] = pixels[i + 2] = 255;
            letter.tex = pages[pages.Count - 1];
            letter.advance = advance;
            letter.src = new Rect(nextX, nextY, w, h);
            R.UpdateTextureRec(letter.tex, letter.src, pixelPin.AddrOfPinnedObject());
            nextX += w + 1;
            line = Math.Max(line, h);
            glyphs.Add(key, letter);
            return letter;
        }
        int Pixels(float size)
        {
            int px = Math.Max(8, (int)(size * scale + .5f));
            if (px > 47)
                px = (px + 3) / 4 * 4;
            return Math.Min(286, px);
        }
        public float Width(string str, float size, float track = 0, bool logo = false)
        {
            if (string.IsNullOrEmpty(str))
                return 0;
            int px = Pixels(size);
            float a = 0;
            foreach (char ch in str)
                a += Get(ch, px, logo).advance;
            return a / scale + (str.Length - 1) * track;
        }
        public void Text(float x, float y, string str, float size, Col color, int align = 0, float track = 0, bool logo = false)
        {
            if (string.IsNullOrEmpty(str))
                return;
            if (align != 0)
                x -= Width(str, size, track, logo) * (align == 1 ? .5f : 1f);
            int px = Pixels(size);
            float cursor = ox + x * scale;
            foreach (char ch in str)
            {
                Letter l = Get(ch, px, logo);
                if (ch != ' ')
                {
                    Rect dst = new Rect((float)Math.Round(cursor) - Padding, (float)Math.Round(oy + y * scale - l.src.h * .5f), l.src.w, l.src.h);
                    R.DrawTexturePro(l.tex, l.src, dst, new Vec(), 0, color);
                }
                cursor += l.advance + track * scale;
            }
        }
        public void Fit(float x, float y, string str, float size, float limit, Col c, int align = 0)
        {
            float w = Width(str, size);
            if (w > limit)
                size *= limit / w * .96f;
            Text(x, y, str, size, c, align);
        }
        public void Rect(float x, float y, float w, float h, Col c)
        {
            if (w > 0 && h > 0)
                R.DrawRectangleRec(new Rect(ox + x * scale, oy + y * scale, w * scale, h * scale), c);
        }
        public void Veil(Col c)
        {
            R.DrawRectangleRec(new Rect(0, 0, width, height), c);
        }
        public void Fade(float x, float y, float w, float h, Col a, Col b, bool vertical = false)
        {
            var rc = new Rect(ox + x * scale, oy + y * scale, w * scale, h * scale);
            if (vertical)
                R.DrawRectangleGradientEx(rc, a, b, b, a);
            else
                R.DrawRectangleGradientEx(rc, a, a, b, b);
        }
        public void Line(float x, float y, float x2, float y2, float w, Col c)
        {
            R.DrawLineEx(P(x, y), P(x2, y2), w * scale, c);
        }
        public void Disc(float x, float y, float r, Col c)
        {
            R.DrawCircleV(P(x, y), r * scale, c);
        }
        public void Arc(float x, float y, float r, float w, float a, float b, Col c)
        {
            R.DrawRing(P(x, y), Math.Max(0, (r - w) * scale), r * scale, a, b, Math.Max(10, (int)((b - a) / 6)), c);
        }
        public void Tri(float x1, float y1, float x2, float y2, float x3, float y3, Col c)
        {
            Vec a = P(x1, y1), b = P(x2, y2), d = P(x3, y3);
            if ((x2 - x1) * (y3 - y1) > (y2 - y1) * (x3 - x1))
                R.DrawTriangle(a, d, b, c);
            else
                R.DrawTriangle(a, b, d, c);
        }
        public void Diamond(float x, float y, float d, Col c)
        {
            Tri(x, y - d, x - d, y, x + d, y, c);
            Tri(x, y + d, x - d, y, x + d, y, c);
        }
        public void SlashBox(float x, float y, float w, float h, float slant, Col color)
        {
            if (w <= 0 || h <= 0)
                return;
            float a = Math.Min(w * .35f, slant);
            Rect(x + a, y, w - 2 * a, h, color);
            Tri(x, y + h, x + a, y + h, x + a, y, color);
            Tri(x + w - a, y, x + w, y, x + w - a, y + h, color);
        }
        public bool Over(float x, float y, float w, float h)
        {
            return mx >= x && my >= y && mx < x + w && my < y + h;
        }
        Vec P(float x, float y)
        {
            return new Vec(ox + x * scale, oy + y * scale);
        }
        public void Dispose()
        {
            foreach (Tex t in pages)
                R.UnloadTexture(t);
            g.Dispose();
            tile.Dispose();
            fmt.Dispose();
            pixelPin.Free();
            body.Dispose();
            brush.Dispose();
        }
    }
}
