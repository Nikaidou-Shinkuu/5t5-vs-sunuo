// Index-only reduction for the distant LOD. Also exercised outside Unity against
// the Blender audit data. Preserve open boundaries, split UVs and hard normals.
using System;
using System.Collections.Generic;

namespace Shinjuku.Editor
{
    public static class ReduceGeometry
    {
        public struct V
        {
            public float x, y, z;

            public V(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
            public static V operator -(V a, V b) { return new V(a.x - b.x, a.y - b.y, a.z - b.z); }
            public static V Cross(V a, V b) { return new V(a.y * b.z - a.z * b.y, a.z * b.x - a.x * b.z, a.x * b.y - a.y * b.x); }
            public static float Dot(V a, V b) { return a.x * b.x + a.y * b.y + a.z * b.z; }
            public float Length2 { get { return Dot(this, this); } }
        }

        private struct Edge : IComparable<Edge>
        {
            public int a, b;
            public float cost;
            public int CompareTo(Edge e)
            {
                int cmp = cost.CompareTo(e.cost);
                if (cmp != 0) return cmp;
                return a == e.a ? b.CompareTo(e.b) : a.CompareTo(e.a);
            }
        }

        public static int[] Distant(V[] pos, V[] normal, int[] tris, float distance)
        {
            if (tris.Length < 600 || normal.Length != pos.Length) return tris;
            int n = pos.Length;
            var counts = new Dictionary<long, int>();
            var incident = new List<int>[n];
            var locked = new bool[n];
            var parent = new int[n];
            for (int i = 0; i < n; ++i)
            {
                parent[i] = i;
                incident[i] = new List<int>(6);
            }
            for (int i = 0; i < tris.Length; i += 3)
            {
                for (int j = 0; j < 3; ++j)
                {
                    int a = tris[i + j], b = tris[i + (j + 1) % 3];
                    incident[a].Add(i);
                    long key = ((long)Math.Min(a, b) << 32) | (uint)Math.Max(a, b);
                    int count;
                    counts.TryGetValue(key, out count);
                    counts[key] = count + 1;
                }
            }
            var edges = new List<Edge>();
            foreach (var item in counts)
            {
                int a = (int)(item.Key >> 32), b = (int)(item.Key & 0xffffffffL);
                if (item.Value != 2) { locked[a] = locked[b] = true; continue; }
                float gap = (pos[a] - pos[b]).Length2;
                float cosine = V.Dot(normal[a], normal[b]);
                if (gap > 1e-13f && gap <= distance * distance && cosine > 0.86f)
                    edges.Add(new Edge { a = a, b = b, cost = gap * (2 - cosine) });
            }
            edges.Sort();
            int removed = 0;
            var left = new HashSet<int>();
            var shared = new HashSet<int>();
            foreach (Edge edge in edges)
            {
                int a = edge.a, b = edge.b;
                if (locked[a] || locked[b]) continue;
                left.Clear();
                shared.Clear();
                foreach (int f in incident[a])
                    for (int j = 0; j < 3; j++) left.Add(parent[tris[f + j]]);
                // A valid manifold collapse has exactly two opposite vertices.
                bool valid = true;
                foreach (int f in incident[b])
                {
                    int i = parent[tris[f]], j = parent[tris[f + 1]], k = parent[tris[f + 2]];
                    if (i == j || j == k || k == i) continue;
                    if (i != a && i != b && left.Contains(i)) shared.Add(i);
                    if (j != a && j != b && left.Contains(j)) shared.Add(j);
                    if (k != a && k != b && left.Contains(k)) shared.Add(k);
                    if (i == a || j == a || k == a) continue;
                    V before = V.Cross(pos[j] - pos[i], pos[k] - pos[i]);
                    if (i == b) i = a;
                    if (j == b) j = a;
                    if (k == b) k = a;
                    V after = V.Cross(pos[j] - pos[i], pos[k] - pos[i]);
                    float dot = V.Dot(before, after);
                    if (after.Length2 < before.Length2 * 0.01f || dot <= 0 ||
                        dot * dot < 0.75f * before.Length2 * after.Length2)
                    {
                        valid = false;
                        break;
                    }
                }
                if (!valid || shared.Count != 2) continue;
                parent[b] = a;
                locked[a] = locked[b] = true;  // one bounded move per source vertex
                removed += 2;
                if (removed * 3 >= tris.Length * 0.42f) break;
            }
            if (removed * 3 < tris.Length / 12) return tris;
            var result = new List<int>(tris.Length);
            for (int f = 0; f < tris.Length; f += 3)
            {
                int a = parent[tris[f]], b = parent[tris[f + 1]], c = parent[tris[f + 2]];
                if (a == b || b == c || a == c) continue;
                result.Add(a); result.Add(b); result.Add(c);
            }
            return result.ToArray();
        }
    }
}
