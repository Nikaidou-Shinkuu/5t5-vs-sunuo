using System;
using System.Runtime.InteropServices;

namespace Night
{
    static class F
    {
        public const float Pi = 3.141592654f, Tau = 6.283185307f, Rad = 0.01745329252f;
        public static float Sin(float x)
        {
            return (float)Math.Sin(x);
        }
        public static float Cos(float x)
        {
            return (float)Math.Cos(x);
        }
        public static float Atan(float x, float z)
        {
            return (float)Math.Atan2(x, z);
        }
        public static float Sqrt(float v)
        {
            return (float)Math.Sqrt(v);
        }
        public static float Sat(float v)
        {
            return v < 0 ? 0 : v > 1 ? 1 : v;
        }
        public static float Clamp(float x, float min, float max)
        {
            return x < min ? min : x > max ? max : x;
        }
        public static float Smooth(float x)
        {
            x = Sat(x);
            return x * x * (3 - 2 * x);
        }
        public static float Mix(float a, float b, float u)
        {
            return a + (b - a) * u;
        }
        public static float Damp(float dt, float k)
        {
            return 1f - (float)Math.Exp(-dt * k);
        }
        public static int Blend(int a, int b, float u)
        {
            u = Sat(u);
            return (int)Mix(a >> 16, b >> 16, u) << 16 | (int)Mix((a >> 8) & 255, (b >> 8) & 255, u) << 8 | (int)Mix(a & 255, b & 255, u);
        }
        public static float Random(this Random r, float a, float b)
        {
            return a + (b - a) * (float)r.NextDouble();
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    struct V
    {
        public float x, y, z;
        public V(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }
        public static readonly V Zero = new V(), Up = new V(0, 1, 0), Right = new V(1, 0, 0), Front = new V(0, 0, 1);
        public static V operator +(V a, V b)
        {
            return new V(a.x + b.x, a.y + b.y, a.z + b.z);
        }
        public static V operator -(V a, V b)
        {
            return new V(a.x - b.x, a.y - b.y, a.z - b.z);
        }
        public static V operator -(V a)
        {
            return new V(-a.x, -a.y, -a.z);
        }
        public static V operator *(V a, float s)
        {
            return new V(a.x * s, a.y * s, a.z * s);
        }
        public static V operator /(V a, float s)
        {
            return a * (1 / s);
        }
        public static V Cross(V a, V b)
        {
            return new V(a.y * b.z - a.z * b.y, a.z * b.x - a.x * b.z, a.x * b.y - a.y * b.x);
        }
        public static float Dot(V a, V b)
        {
            return a.x * b.x + a.y * b.y + a.z * b.z;
        }
        public static V Mix(V a, V b, float t)
        {
            return a + (b - a) * t;
        }
        public static V Heading(float angle)
        {
            return new V(F.Sin(angle), 0, F.Cos(angle));
        }
        public float Length()
        {
            return F.Sqrt(x * x + y * y + z * z);
        }
        public V Unit()
        {
            float k = Length();
            return k > 1e-6f ? this / k : Up;
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    struct M
    {
        // Row storage, column vectors. Basis vectors are columns.
        public float a, b, c, x, d, e, f, y, g, h, i, z, p, q, r, w;
        public M(V right, V up, V forward, V pos)
        {
            a = right.x;
            b = up.x;
            c = forward.x;
            x = pos.x;
            d = right.y;
            e = up.y;
            f = forward.y;
            y = pos.y;
            g = right.z;
            h = up.z;
            i = forward.z;
            z = pos.z;
            p = q = r = 0;
            w = 1;
        }
        public static readonly M Id = new M(V.Right, V.Up, V.Front, V.Zero);
        public V Pos
        {
            get
            {
                return new V(x, y, z);
            }
        }
        public V Dir(V v)
        {
            return new V(a * v.x + b * v.y + c * v.z, d * v.x + e * v.y + f * v.z, g * v.x + h * v.y + i * v.z);
        }
        public static V operator *(M m, V v)
        {
            return m.Dir(v) + m.Pos;
        }
        public static M operator *(M m, M n)
        {
            return new M(m.Dir(new V(n.a, n.d, n.g)), m.Dir(new V(n.b, n.e, n.h)), m.Dir(new V(n.c, n.f, n.i)), m * n.Pos);
        }
        public static M At(V v)
        {
            return new M(V.Right, V.Up, V.Front, v);
        }
        public static M At(float x, float y, float z)
        {
            return At(new V(x, y, z));
        }
        public static M Scale(float x, float y, float z)
        {
            return new M(V.Right * x, V.Up * y, V.Front * z, V.Zero);
        }
        public static M Scale(float k)
        {
            return Scale(k, k, k);
        }
        public static M X(float a)
        {
            float c = F.Cos(a), s = F.Sin(a);
            return new M(V.Right, new V(0, c, s), new V(0, -s, c), V.Zero);
        }
        public static M Y(float a)
        {
            float c = F.Cos(a), s = F.Sin(a);
            return new M(new V(c, 0, -s), V.Up, new V(s, 0, c), V.Zero);
        }
        public static M Z(float a)
        {
            float c = F.Cos(a), s = F.Sin(a);
            return new M(new V(c, s, 0), new V(-s, c, 0), V.Front, V.Zero);
        }
        public static M Between(V start, V end, float radius)
        {
            V y = (end - start).Unit();
            V x = V.Cross(y, Math.Abs(y.z) < 0.97f ? V.Front : V.Right).Unit();
            return new M(x * radius, end - start, V.Cross(x, y) * radius, start);
        }
    }
}
