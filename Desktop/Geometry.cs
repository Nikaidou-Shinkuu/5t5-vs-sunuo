using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.IO;
using System.Reflection;

namespace Night
{
    // A mesh is uploaded once and can be posed many times without copying its vertices.
    sealed class Part : IDisposable
    {
        Mesh data;
        public int Triangles
        {
            get
            {
                return data.trianglesCount;
            }
        }
        static IntPtr Alloc(float[] values)
        {
            IntPtr p = R.MemAlloc((uint)(values.Length * 4));
            Marshal.Copy(values, 0, p, values.Length);
            return p;
        }
        public Part(List<float> xyz, List<float> normals, List<byte> colors)
        {
            int count = xyz.Count / 3;
            if (count == 0 || count % 3 != 0)
                throw new InvalidDataException("Invalid mesh size.");
            data.verticesCount = count;
            data.trianglesCount = count / 3;
            data.positions = Alloc(xyz.ToArray());
            data.normals = Alloc(normals.ToArray());
            data.uv = Alloc(new float[count * 2]);
            data.colors = R.MemAlloc((uint)colors.Count);
            Marshal.Copy(colors.ToArray(), 0, data.colors, colors.Count);
            R.UploadMesh(ref data, 0);
            if (data.vao == 0)
                throw new ApplicationException("显卡未能上传模型，请检查 OpenGL 驱动。");
        }
        public void Draw(Mat mat, M transform)
        {
#if VALIDATION
            if (ModelWriter.Current != null)
            {
                ModelWriter.Current.Geometry(this, data, transform);
                return;
            }
#endif
            R.DrawMesh(data, mat, transform);
        }
        public void Dispose()
        {
            if (data.vao != 0)
            {
                R.UnloadMesh(data);
                data = new Mesh();
            }
        }
    }

    // Cross-section of a garment or an armour plate, measured in metres.
    struct Band
    {
        public float y, w, d, x, z;
        public Band(float y, float w, float d, float z = 0, float x = 0)
        {
            this.y = y;
            this.w = w;
            this.d = d;
            this.z = z;
            this.x = x;
        }
        public V Point(float a)
        {
            return new V(x + w * F.Sin(a), y, z + d * F.Cos(a));
        }
    }

    sealed class Shape
    {
        readonly List<float> xyz = new List<float>(), normals = new List<float>();
        readonly List<byte> rgb = new List<byte>();
        public M frame = M.Id;
        public int Vertices
        {
            get
            {
                return xyz.Count / 3;
            }
        }
        public Part Build()
        {
            return new Part(xyz, normals, rgb);
        }

        void Push(V v, V n, int color, int light)
        {
            v = frame * v;
            n = frame.Dir(n).Unit();
            xyz.Add(v.x);
            xyz.Add(v.y);
            xyz.Add(v.z);
            normals.Add(n.x);
            normals.Add(n.y);
            normals.Add(n.z);
            rgb.Add((byte)(color >> 16));
            rgb.Add((byte)(color >> 8));
            rgb.Add((byte)color);
            rgb.Add((byte)light);
        }
        public void Tri(V a, V b, V c, int color, int light = 0)
        {
            V n = V.Cross(b - a, c - a).Unit();
            Push(a, n, color, light);
            Push(b, n, color, light);
            Push(c, n, color, light);
        }
        public void Quad(V a, V b, V c, V d, int color, int light = 0)
        {
            Tri(a, b, c, color, light);
            Tri(a, c, d, color, light);
        }
        // Closed elliptical loft. Profiles may be asymmetric and offset.
        public void Loft(int color, int steps, int glow, params Band[] profile)
        {
            for (int j = 0; j < steps; j++)
            {
                float a = F.Tau * (j - 0.5f) / steps, b = F.Tau * (j + 0.5f) / steps;
                for (int k = 1; k < profile.Length; k++)
                {
                    Band bottom = profile[k - 1], top = profile[k];
                    V bl = bottom.Point(a), br = bottom.Point(b), tl = top.Point(a), tr = top.Point(b);
                    Quad(bl, br, tr, tl, color, glow);
                    if (k == 1)
                        Tri(br, bl, new V(bottom.x, bottom.y, bottom.z), color, glow);
                    if (k == profile.Length - 1)
                        Tri(tl, tr, new V(top.x, top.y, top.z), color, glow);
                }
            }
        }
        public void Block(V center, V size, int color, int light = 0)
        {
            V x = V.Right * (size.x * 0.5f), y = V.Up * (size.y * 0.5f), z = V.Front * (size.z * 0.5f);
            V a = center - x - y - z, b = center + x - y - z, c = center + x + y - z, d = center - x + y - z;
            V e = a + z * 2, f = b + z * 2, g = c + z * 2, h = d + z * 2;
            Quad(e, f, g, h, color, light);
            Quad(b, a, d, c, color, light);
            Quad(f, b, c, g, color, light);
            Quad(a, e, h, d, color, light);
            Quad(h, g, c, d, color, light);
            Quad(a, b, f, e, color, light);
        }
        public void Box(float x, float y, float z, float w, float h, float d, int color, int light = 0)
        {
            Block(new V(x, y, z), new V(w, h, d), color, light);
        }
        public void Pipe(V a, V b, float r0, float r1, int color, int sides = 8, int light = 0)
        {
            M save = frame;
            V up = (b - a).Unit(), right = V.Cross(up, Math.Abs(up.z) < 0.95f ? V.Front : V.Right).Unit();
            frame = save * new M(right, up, V.Cross(right, up), a);
            Loft(color, sides, light, new Band(0, r0, r0), new Band((b - a).Length(), r1, r1));
            frame = save;
        }
        public void Dome(V p, float rx, float ry, float rz, int color, int n = 12, int glow = 0)
        {
            var bands = new Band[n / 2 + 1];
            for (int k = 0; k < bands.Length; k++)
            {
                float a = (float)k / (bands.Length - 1) * F.Pi;
                bands[k] = new Band(p.y - ry * F.Cos(a), rx * F.Sin(a), rz * F.Sin(a), p.z, p.x);
            }
            Loft(color, n, glow, bands);
        }
        public void Ring(V center, float radius, float tube, int color, int light = 0, int segments = 32)
        {
            for (int i = 0; i < segments; i++)
            {
                V a = V.Heading(i * F.Tau / segments), b = V.Heading((i + 1) * F.Tau / segments);
                V p = center + a * radius, q = center + b * radius;
                Quad(p + a * tube, q + b * tube, q + V.Up * tube, p + V.Up * tube, color, light);
                Quad(p + V.Up * tube, q + V.Up * tube, q - b * tube, p - a * tube, color, light);
                Quad(p - a * tube, q - b * tube, q - V.Up * tube, p - V.Up * tube, color, light);
                Quad(p - V.Up * tube, q - V.Up * tube, q + b * tube, p + a * tube, color, light);
            }
        }
    }

    sealed class ProgramFx : IDisposable
    {
        public Shader shader;
        readonly Dictionary<string, int> locations = new Dictionary<string, int>();
        public static string Source(string id)
        {
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(id))
            {
                if (stream == null)
                    throw new FileNotFoundException(id);
                using (var reader = new StreamReader(stream))
                    return reader.ReadToEnd();
            }
        }
        public ProgramFx(string vs, string fs)
        {
            shader = R.LoadShaderFromMemory(vs == null ? null : Source(vs), Source(fs));
            if (shader.id == 0 || R.GetShaderLocation(shader, "clockTime") < 0)
                throw new ApplicationException("着色器加载失败 " + fs + "。请确认显卡支持 OpenGL 3.3。");
        }
        int At(string id)
        {
            int l;
            if (!locations.TryGetValue(id, out l))
                locations.Add(id, l = R.GetShaderLocation(shader, id));
            return l;
        }
        public void Set(string name, float value)
        {
            int l = At(name);
            if (l >= 0)
                R.SetShaderValue(shader, l, ref value, 0);
        }
        public void Set(string name, V value)
        {
            int l = At(name);
            if (l >= 0)
                R.SetShaderValue(shader, l, ref value, 2);
        }
        public void Dispose()
        {
            if (shader.id != 0)
                R.UnloadShader(shader);
            shader.id = 0;
        }
    }
}
