#if VALIDATION
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Night
{
    // The editable pack is a snapshot of the same meshes and joint transforms
    // used on screen. This exporter is omitted from the shipping player.
    sealed class ModelWriter : IDisposable
    {
        public static ModelWriter Current;
        readonly BinaryWriter file;
        readonly Dictionary<Part, string> tags = new Dictionary<Part, string>();
        readonly Dictionary<Part, int> copies = new Dictionary<Part, int>();
        public ModelWriter(string path)
        {
            file = new BinaryWriter(File.Create(path));
            file.Write(0x3147464e);
            file.Write(Suit.All.Length);
            Current = this;
        }
        public void Begin(Role id)
        {
            copies.Clear();
            tags.Clear();
            WriteName(Suit.All[(int)id].Name);
        }
        public void End()
        {
            file.Write(0);
        }
        public void Tag(Part part, string name)
        {
            if (part != null)
                tags[part] = name;
        }
        void WriteName(string label)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(label);
            file.Write(bytes.Length);
            file.Write(bytes);
        }
        public void Geometry(Part part, Mesh mesh, M m)
        {
            int number;
            copies.TryGetValue(part, out number);
            copies[part] = number + 1;
            WriteName(tags[part] + "." + number);
            foreach (float value in new[] { m.a, m.b, m.c, m.x, m.d, m.e, m.f, m.y, m.g, m.h, m.i, m.z })
                file.Write(value);
            int n = mesh.verticesCount;
            file.Write(n);
            byte[] xyz = new byte[n * 12], rgba = new byte[n * 4];
            Marshal.Copy(mesh.positions, xyz, 0, xyz.Length);
            Marshal.Copy(mesh.colors, rgba, 0, rgba.Length);
            file.Write(xyz);
            file.Write(rgba);
        }
        public void Dispose()
        {
            Current = null;
            file.Dispose();
        }
    }

    sealed partial class Fighter
    {
        public void Export(ModelWriter writer, Stage stage)
        {
            writer.Begin(role);
            writer.Tag(body, "Torso");
            writer.Tag(hip, "Waist");
            writer.Tag(head, "Mask");
            writer.Tag(arm, "Arm");
            writer.Tag(glove, "Forearm");
            writer.Tag(thigh, "Thigh");
            writer.Tag(boot, "Shin");
            writer.Tag(flap, "Tasset");
            writer.Tag(scarf, "Ribbon");
            writer.Tag(tail, "Tail");
            writer.Tag(shoulder, "Pauldron");
            writer.Tag(blade, "Weapon");
            writer.Tag(gear, "Gear");
            writer.Tag(crest, "Crest");
            Draw(stage, new Motion(), 0);
            writer.End();
        }
    }
}
#endif
