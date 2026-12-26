using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using Shinjuku.Editor;
using V = Shinjuku.Editor.ReduceGeometry.V;

public static class CheckGeometry
{
    private static void AddEdge(Dictionary<long, int> edges, int a, int b)
    {
        long id = ((long)Math.Min(a,b) << 32) + Math.Max(a,b);
        int count;
        edges.TryGetValue(id, out count);
        edges[id] = count + 1;
    }

    static HashSet<long> Boundary(int[] tris, V[] p, string name, out int nonManifold)
    {
        var edges = new Dictionary<long, int>();
        for (int i = 0; i < tris.Length; i += 3)
        {
            int a = tris[i], b = tris[i+1], c = tris[i+2];
            if (a == b || b == c || c == a || V.Cross(p[b]-p[a], p[c]-p[a]).Length2 < 1e-24)
                throw new Exception("Degenerate face in " + name);
            AddEdge(edges,a,b);
            AddEdge(edges,b,c);
            AddEdge(edges,c,a);
        }
        var boundary = new HashSet<long>();
        nonManifold = 0;
        foreach (var pair in edges)
        {
            if (pair.Value == 1) boundary.Add(pair.Key);
            if (pair.Value > 2) ++nonManifold;
        }
        return boundary;
    }

    public static void Main(string[] args)
    {
        int total = 0, reduced = 0, changed = 0, count = 0;
        using (var file = new BinaryReader(File.OpenRead(args[0])))
        {
            while (file.BaseStream.Position < file.BaseStream.Length)
            {
                int size = file.ReadInt32(), n = file.ReadInt32(), len = file.ReadInt32();
                string name = Encoding.UTF8.GetString(file.ReadBytes(size));
                var pos = new V[n];
                var normal = new V[n];
                var indices = new int[len];
                V min = new V(100,100,100), max = new V(-100,-100,-100);
                for (int i = 0; i < n; ++i)
                {
                    V p = pos[i] = new V(file.ReadSingle(),file.ReadSingle(),file.ReadSingle());
                    normal[i] = new V(file.ReadSingle(),file.ReadSingle(),file.ReadSingle());
                    min.x = Math.Min(p.x,min.x); min.y = Math.Min(p.y,min.y); min.z = Math.Min(p.z,min.z);
                    max.x = Math.Max(p.x,max.x); max.y = Math.Max(p.y,max.y); max.z = Math.Max(p.z,max.z);
                }
                for (int i = 0; i < indices.Length; ++i) indices[i] = file.ReadInt32();
                float limit = Math.Min(0.032f, (float)Math.Sqrt((max-min).Length2) * 0.055f);
                int[] low = name.Contains("__face") || name.Contains("__eye") || name.Contains("__glow")
                    ? indices : ReduceGeometry.Distant(pos, normal, indices, limit);
                int highErrors, lowErrors;
                var border = Boundary(indices, pos, name, out highErrors);
                if (!border.SetEquals(Boundary(low,pos,name,out lowErrors)) || lowErrors > highErrors)
                    throw new Exception("Broken topology: " + name);
                total += len / 3;
                reduced += low.Length / 3;
                count++;
                if (low.Length != len) changed++;
                Console.WriteLine("{0},{1},{2},{3}", name, len / 3, low.Length / 3, border.Count);
            }
        }
        if (total == 0 || changed == 0) throw new Exception("No geometry processed");
        Console.WriteLine("PASS {0}/{1} reduced, triangles {2} -> {3} ({4:F2}% saved), boundaries unchanged", changed, count, total, reduced, 100.0*(total-reduced)/total);
    }
}
