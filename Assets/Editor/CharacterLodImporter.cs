#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using V = Shinjuku.Editor.ReduceGeometry.V;

namespace Shinjuku.Editor
{
    // Build the low meshes inside the model import, leaving the authoring FBX intact.
    public sealed class CharacterLodImporter : AssetPostprocessor
    {
        public override uint GetVersion() { return 1; }

        private bool Matches()
        {
            return assetPath.StartsWith("Assets/Resources/Models/jjk_char_", StringComparison.Ordinal)
                && assetPath.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase);
        }

        private void OnPreprocessModel()
        {
            if (!Matches()) return;
            var importer = (ModelImporter)assetImporter;
            // These FBXs consist of rigid parts animated by the runtime.
            importer.importAnimation = false;
            importer.importLights = false;
            importer.importCameras = false;
            importer.importBlendShapes = false;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
        }

        private void OnPostprocessModel(GameObject root)
        {
            if (!Matches()) return;
            int source = 0, distant = 0;
            foreach (var mf in root.GetComponentsInChildren<MeshFilter>(true))
            {
                Mesh original = mf.sharedMesh;
                if (original == null || original.subMeshCount != 1 || original.GetTopology(0) != MeshTopology.Triangles) continue;
                source += (int)original.GetIndexCount(0) / 3;
                Mesh reduced = Reduce(original, mf.name);
                if (reduced == null) { distant += (int)original.GetIndexCount(0) / 3; continue; }
                distant += (int)reduced.GetIndexCount(0) / 3;
                context.AddObjectToAsset(reduced.name, reduced);
                var child = new GameObject(WarGod.Runtime.ProceduralMeshes.LodMarker);
                child.transform.SetParent(mf.transform, false);
                child.AddComponent<MeshFilter>().sharedMesh = reduced;
            }
            if (source > 0) Debug.Log("[LOD] " + root.name + " " + source + " -> " + distant);
        }

        private static Mesh Reduce(Mesh original, string part)
        {
            if (part.Contains("__face") || part.Contains("__eye") || part.Contains("__glow")) return null;
            var xyz = original.vertices;
            var n = original.normals;
            var uv = original.uv;
            var tangents = original.tangents;
            if (uv.Length != xyz.Length || xyz.Length != n.Length) return null;
            var pos = Array.ConvertAll(xyz, p => new V(p.x, p.y, p.z));
            var normals = Array.ConvertAll(n, p => new V(p.x, p.y, p.z));
            var originalIndices = original.triangles;
            float tolerance = Mathf.Min(0.032f, original.bounds.size.magnitude * 0.055f);
            var indices = ReduceGeometry.Distant(pos, normals, originalIndices, tolerance);
            if (indices.Length >= originalIndices.Length) return null;

            var remap = new Dictionary<int, int>();
            var vertices = new List<Vector3>();
            var norms = new List<Vector3>();
            var coords = new List<Vector2>();
            var tans = new List<Vector4>();
            for (int i = 0; i < indices.Length; ++i)
            {
                int id = indices[i];
                if (!remap.TryGetValue(id, out int packed))
                {
                    packed = vertices.Count;
                    remap.Add(id, packed);
                    vertices.Add(xyz[id]);
                    norms.Add(n[id]);
                    coords.Add(uv[id]);
                    if (tangents.Length == xyz.Length) tans.Add(tangents[id]);
                }
                indices[i] = packed;
            }
            var result = new Mesh { name = "Distant_" + part, indexFormat = original.indexFormat };
            result.SetVertices(vertices);
            result.SetNormals(norms);
            result.SetUVs(0, coords);
            if (tans.Count > 0) result.SetTangents(tans);
            result.SetTriangles(indices, 0, true);
            result.bounds = original.bounds;
            return result;
        }
    }
}
#endif
