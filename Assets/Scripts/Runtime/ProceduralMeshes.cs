// Cached smooth procedural mesh library for high-detail sculpted 3D characters,
// clothing skirts, armor collars, beveled greatsword blades, and curved horns/tails.
using System.Collections.Generic;
using UnityEngine;

namespace WarGod.Runtime
{
    public static class ProceduralMeshes
    {
        public const string LodMarker = "_DistantMesh";
        private static readonly Dictionary<string, Mesh> _cache = new Dictionary<string, Mesh>();
        private static readonly Dictionary<string, Mesh> _fbxCache = new Dictionary<string, Mesh>();

        public static Mesh LoadModelMesh(string modelName)
        {
            if (_fbxCache.TryGetValue(modelName, out Mesh cached)) return cached;
            GameObject prefab = Resources.Load<GameObject>("Models/" + modelName);
            Mesh found = null;
            if (prefab != null)
            {
                MeshFilter mf = prefab.GetComponentInChildren<MeshFilter>(true);
                if (mf != null) found = mf.sharedMesh;
            }
            _fbxCache[modelName] = found;
            return found;
        }

        public static GameObject AttachModel(Transform parent, string name, string modelName, Vector3 pos, Vector3 scale, Material mat, Vector3 rot = default, bool castShadow = true, Mesh fallback = null)
        {
            Mesh m = LoadModelMesh(modelName);
            if (m == null) m = fallback;
            if (m == null) return null;
            return AttachMesh(parent, name, m, pos, scale, mat, rot, castShadow);
        }

        private static readonly Dictionary<string, GameObject> _prefabCache = new Dictionary<string, GameObject>();

        public static bool AttachCharParts(
            Transform body, Transform head, Transform armL, Transform armR, Transform legL, Transform legR,
            string modelName, Dictionary<string, Material> matMap,
            Transform armL2 = null, Transform armR2 = null, Transform leftHandGroup = null, Material fallbackMat = null)
        {
            if (!_prefabCache.TryGetValue(modelName, out GameObject prefab))
            {
                prefab = Resources.Load<GameObject>("Models/" + modelName);
                _prefabCache[modelName] = prefab;
            }
            if (prefab == null) return false;

            MeshFilter[] filters = prefab.GetComponentsInChildren<MeshFilter>(true);
            var near = new List<Renderer>();
            var far = new List<Renderer>();
            int attached = 0;
            for (int i = 0; i < filters.Length; i++)
            {
                MeshFilter mf = filters[i];
                if (mf == null || mf.sharedMesh == null || mf.name == LodMarker) continue;
                string rawName = mf.gameObject.name;
                int dotIdx = rawName.IndexOf('.');
                if (dotIdx > 0) rawName = rawName.Substring(0, dotIdx);

                int sep = rawName.IndexOf("__");
                string slot = sep > 0 ? rawName.Substring(0, sep) : "Body";
                string matKey = sep > 0 ? rawName.Substring(sep + 2) : "default";

                Transform parent = body;
                switch (slot)
                {
                    case "Body": parent = body; break;
                    case "Head": parent = head; break;
                    case "ArmL": parent = armL; break;
                    case "ArmR": parent = armR; break;
                    case "ArmL2": parent = armL2 != null ? armL2 : armL; break;
                    case "ArmR2": parent = armR2 != null ? armR2 : armR; break;
                    case "ArmLHand": parent = leftHandGroup != null ? leftHandGroup : armL; break;
                    case "LegL": parent = legL; break;
                    case "LegR": parent = legR; break;
                    default: parent = body; break;
                }
                if (parent == null) continue;

                Material mat = null;
                if (matMap != null) matMap.TryGetValue(matKey, out mat);
                if (mat == null) mat = fallbackMat;
                if (mat == null) continue;

                bool castShadow = matKey != "face" && matKey != "glow" && matKey != "heart" && matKey != "eye" && matKey != "emissive";
                GameObject high = AttachMesh(parent, rawName, mf.sharedMesh, Vector3.zero, Vector3.one, mat, Vector3.zero, castShadow);
                var lod = mf.transform.Find(LodMarker);
                if (lod != null && lod.TryGetComponent<MeshFilter>(out var low) && low.sharedMesh != null)
                {
                    var distant = AttachMesh(parent, rawName + "_far", low.sharedMesh, Vector3.zero, Vector3.one, mat, Vector3.zero, castShadow);
                    near.Add(high.GetComponent<Renderer>());
                    far.Add(distant.GetComponent<Renderer>());
                }
                attached++;
            }
            // One LOD group switches all reduced body parts together. Unchanged
            // parts (especially the face, eyes and emissive details) stay visible.
            if (far.Count > 0)
            {
                Transform origin = body != null ? body : legL != null ? legL.parent : near[0].transform.parent;
                var group = origin.gameObject.AddComponent<LODGroup>();
                group.SetLODs(new[] { new LOD(0.145f, near.ToArray()), new LOD(0f, far.ToArray()) });
                group.localReferencePoint = Vector3.up * 0.95f;
                group.size = 2.1f;
            }
            return attached > 0;
        }

        public static Mesh GetSmoothSphere(int lon = 28, int lat = 18)
        {
            string key = $"ssphere|{lon}|{lat}";
            if (_cache.TryGetValue(key, out Mesh m) && m != null) return m;
            m = new Mesh { name = key };
            List<Vector3> verts = new List<Vector3>((lat + 1) * (lon + 1));
            List<Vector3> norms = new List<Vector3>((lat + 1) * (lon + 1));
            List<Vector2> uvs = new List<Vector2>((lat + 1) * (lon + 1));
            List<int> tris = new List<int>(lat * lon * 6);
            for (int y = 0; y <= lat; y++)
            {
                float v = y / (float)lat;
                float phi = v * Mathf.PI;
                float sp = Mathf.Sin(phi), cp = Mathf.Cos(phi);
                for (int x = 0; x <= lon; x++)
                {
                    float u = x / (float)lon;
                    float theta = u * Mathf.PI * 2f;
                    Vector3 n = new Vector3(sp * Mathf.Cos(theta), cp, sp * Mathf.Sin(theta));
                    verts.Add(n * 0.5f);
                    norms.Add(n);
                    uvs.Add(new Vector2(u, 1f - v));
                }
            }
            int stride = lon + 1;
            for (int y = 0; y < lat; y++)
            {
                for (int x = 0; x < lon; x++)
                {
                    int a = y * stride + x;
                    int b = a + stride;
                    int c = b + 1;
                    int d = a + 1;
                    tris.Add(a); tris.Add(b); tris.Add(d);
                    tris.Add(b); tris.Add(c); tris.Add(d);
                }
            }
            m.SetVertices(verts); m.SetNormals(norms); m.SetUVs(0, uvs); m.SetTriangles(tris, 0);
            m.RecalculateBounds();
            _cache[key] = m;
            return m;
        }

        public static Mesh GetSmoothCapsule(int lon = 24, int hemiRings = 8)
        {
            string key = $"scapsule|{lon}|{hemiRings}";
            if (_cache.TryGetValue(key, out Mesh m) && m != null) return m;
            // Matches Unity PrimitiveType.Capsule dimensions: radius = 0.5, total height = 2.0 (cyl height = 1.0)
            List<Vector2> prof = new List<Vector2>();
            for (int i = 0; i <= hemiRings; i++)
            {
                float a = -Mathf.PI * 0.5f + (i / (float)hemiRings) * (Mathf.PI * 0.5f);
                prof.Add(new Vector2(Mathf.Cos(a) * 0.5f, -0.5f + Mathf.Sin(a) * 0.5f));
            }
            for (int i = 0; i <= hemiRings; i++)
            {
                float a = (i / (float)hemiRings) * (Mathf.PI * 0.5f);
                prof.Add(new Vector2(Mathf.Cos(a) * 0.5f, 0.5f + Mathf.Sin(a) * 0.5f));
            }
            m = GetLathe(key, prof.ToArray(), lon);
            _cache[key] = m;
            return m;
        }

        public static GameObject AttachMesh(Transform parent, string name, Mesh mesh, Vector3 pos, Vector3 scale, Material mat, Vector3 rot = default, bool castShadow = true)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localEulerAngles = rot;
            go.transform.localScale = scale;
            MeshFilter mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = mesh;
            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = castShadow
                ? UnityEngine.Rendering.ShadowCastingMode.On
                : UnityEngine.Rendering.ShadowCastingMode.Off;
            return go;
        }

        // Tapered cylinder / cone centered vertically in [-height/2, +height/2]
        public static Mesh GetCone(float rBottom, float rTop, float height, int segs = 24)
        {
            string key = $"cone|{rBottom:F3}|{rTop:F3}|{height:F3}|{segs}";
            if (_cache.TryGetValue(key, out Mesh m) && m != null) return m;

            m = new Mesh { name = key };
            float hy = height * 0.5f;
            List<Vector3> verts = new List<Vector3>();
            List<Vector2> uvs = new List<Vector2>();
            List<int> tris = new List<int>();

            // Side ring vertices
            for (int i = 0; i <= segs; i++)
            {
                float u = i / (float)segs;
                float a = u * Mathf.PI * 2f;
                float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                verts.Add(new Vector3(ca * rBottom, -hy, sa * rBottom));
                uvs.Add(new Vector2(u, 0f));
                verts.Add(new Vector3(ca * rTop, hy, sa * rTop));
                uvs.Add(new Vector2(u, 1f));
            }
            for (int i = 0; i < segs; i++)
            {
                int i0 = i * 2, i1 = i0 + 1, i2 = i0 + 2, i3 = i0 + 3;
                tris.Add(i0); tris.Add(i2); tris.Add(i1);
                tris.Add(i2); tris.Add(i3); tris.Add(i1);
            }

            // Bottom cap
            if (rBottom > 0.001f)
            {
                int cb = verts.Count;
                verts.Add(new Vector3(0f, -hy, 0f)); uvs.Add(new Vector2(0.5f, 0.5f));
                int start = verts.Count;
                for (int i = 0; i <= segs; i++)
                {
                    float a = (i / (float)segs) * Mathf.PI * 2f;
                    verts.Add(new Vector3(Mathf.Cos(a) * rBottom, -hy, Mathf.Sin(a) * rBottom));
                    uvs.Add(new Vector2(0.5f + Mathf.Cos(a) * 0.5f, 0.5f + Mathf.Sin(a) * 0.5f));
                }
                for (int i = 0; i < segs; i++)
                {
                    tris.Add(cb); tris.Add(start + i + 1); tris.Add(start + i);
                }
            }

            // Top cap
            if (rTop > 0.001f)
            {
                int ct = verts.Count;
                verts.Add(new Vector3(0f, hy, 0f)); uvs.Add(new Vector2(0.5f, 0.5f));
                int start = verts.Count;
                for (int i = 0; i <= segs; i++)
                {
                    float a = (i / (float)segs) * Mathf.PI * 2f;
                    verts.Add(new Vector3(Mathf.Cos(a) * rTop, hy, Mathf.Sin(a) * rTop));
                    uvs.Add(new Vector2(0.5f + Mathf.Cos(a) * 0.5f, 0.5f + Mathf.Sin(a) * 0.5f));
                }
                for (int i = 0; i < segs; i++)
                {
                    tris.Add(ct); tris.Add(start + i + 1); tris.Add(start + i);
                }
            }

            m.SetVertices(verts);
            m.SetUVs(0, uvs);
            m.SetTriangles(tris, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            _cache[key] = m;
            return m;
        }

        // Smooth torus lying in the XZ plane around Y axis
        public static Mesh GetTorus(float majorR, float minorR, int segMaj = 28, int segMin = 14)
        {
            string key = $"torus|{majorR:F3}|{minorR:F3}|{segMaj}|{segMin}";
            if (_cache.TryGetValue(key, out Mesh m) && m != null) return m;

            m = new Mesh { name = key };
            List<Vector3> verts = new List<Vector3>();
            List<Vector3> norms = new List<Vector3>();
            List<Vector2> uvs = new List<Vector2>();
            List<int> tris = new List<int>();

            for (int i = 0; i <= segMaj; i++)
            {
                float u = i / (float)segMaj;
                float phi = u * Mathf.PI * 2f;
                float cp = Mathf.Cos(phi), sp = Mathf.Sin(phi);
                Vector3 center = new Vector3(cp * majorR, 0f, sp * majorR);

                for (int j = 0; j <= segMin; j++)
                {
                    float v = j / (float)segMin;
                    float theta = v * Mathf.PI * 2f;
                    float ct = Mathf.Cos(theta), st = Mathf.Sin(theta);
                    Vector3 n = new Vector3(cp * ct, st, sp * ct);
                    verts.Add(center + n * minorR);
                    norms.Add(n);
                    uvs.Add(new Vector2(u, v));
                }
            }

            int stride = segMin + 1;
            for (int i = 0; i < segMaj; i++)
            {
                for (int j = 0; j < segMin; j++)
                {
                    int a = i * stride + j;
                    int b = (i + 1) * stride + j;
                    int c = (i + 1) * stride + j + 1;
                    int d = i * stride + j + 1;
                    tris.Add(a); tris.Add(b); tris.Add(d);
                    tris.Add(b); tris.Add(c); tris.Add(d);
                }
            }

            m.SetVertices(verts);
            m.SetNormals(norms);
            m.SetUVs(0, uvs);
            m.SetTriangles(tris, 0);
            m.RecalculateBounds();
            _cache[key] = m;
            return m;
        }

        // Surface of revolution around Y axis (profile.x = radius, profile.y = y)
        public static Mesh GetLathe(string key, Vector2[] profile, int segs = 28)
        {
            string fullKey = $"lathe|{key}|{segs}";
            if (_cache.TryGetValue(fullKey, out Mesh m) && m != null) return m;

            m = new Mesh { name = fullKey };
            int rows = profile.Length;
            List<Vector3> verts = new List<Vector3>(rows * (segs + 1));
            List<Vector2> uvs = new List<Vector2>(rows * (segs + 1));
            List<int> tris = new List<int>((rows - 1) * segs * 6);

            for (int r = 0; r < rows; r++)
            {
                float rad = Mathf.Max(0.002f, profile[r].x);
                float y = profile[r].y;
                float v = r / (float)(rows - 1);
                for (int s = 0; s <= segs; s++)
                {
                    float u = s / (float)segs;
                    float a = u * Mathf.PI * 2f;
                    verts.Add(new Vector3(Mathf.Cos(a) * rad, y, Mathf.Sin(a) * rad));
                    uvs.Add(new Vector2(u, v));
                }
            }

            int stride = segs + 1;
            for (int r = 0; r < rows - 1; r++)
            {
                for (int s = 0; s < segs; s++)
                {
                    int a = r * stride + s;
                    int b = (r + 1) * stride + s;
                    int c = (r + 1) * stride + s + 1;
                    int d = r * stride + s + 1;
                    tris.Add(a); tris.Add(d); tris.Add(b);
                    tris.Add(d); tris.Add(c); tris.Add(b);
                }
            }

            m.SetVertices(verts);
            m.SetUVs(0, uvs);
            m.SetTriangles(tris, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            _cache[fullKey] = m;
            return m;
        }

        // Faceted diamond cross-section double-edged sword blade from y = 0 to y = length
        public static Mesh GetBeveledBlade(float width, float length, float thickness)
        {
            string key = $"blade|{width:F3}|{length:F3}|{thickness:F3}";
            if (_cache.TryGetValue(key, out Mesh m) && m != null) return m;

            m = new Mesh { name = key };
            float hw = width * 0.5f;
            float ht = thickness * 0.5f;
            float midY = length * 0.80f;
            float midW = hw * 0.72f;
            float midT = ht * 0.68f;

            Vector3 bL = new Vector3(-hw, 0f, 0f);
            Vector3 bR = new Vector3(hw, 0f, 0f);
            Vector3 bF = new Vector3(0f, 0f, ht);
            Vector3 bB = new Vector3(0f, 0f, -ht);

            Vector3 mL = new Vector3(-midW, midY, 0f);
            Vector3 mR = new Vector3(midW, midY, 0f);
            Vector3 mF = new Vector3(0f, midY, midT);
            Vector3 mB = new Vector3(0f, midY, -midT);

            Vector3 tip = new Vector3(0f, length, 0f);

            List<Vector3> verts = new List<Vector3>();
            List<Vector2> uvs = new List<Vector2>();
            List<int> tris = new List<int>();

            System.Action<Vector3, Vector3, Vector3> AddTri = (p0, p1, p2) =>
            {
                int idx = verts.Count;
                verts.Add(p0); verts.Add(p1); verts.Add(p2);
                uvs.Add(new Vector2(0.5f + p0.x / Mathf.Max(0.01f, width), p0.y / Mathf.Max(0.01f, length)));
                uvs.Add(new Vector2(0.5f + p1.x / Mathf.Max(0.01f, width), p1.y / Mathf.Max(0.01f, length)));
                uvs.Add(new Vector2(0.5f + p2.x / Mathf.Max(0.01f, width), p2.y / Mathf.Max(0.01f, length)));
                tris.Add(idx); tris.Add(idx + 1); tris.Add(idx + 2);
            };

            // Front bevel facets (left & right slopes)
            AddTri(bL, mL, bF); AddTri(bF, mL, mF);
            AddTri(bF, mF, bR); AddTri(bR, mF, mR);
            AddTri(mL, tip, mF); AddTri(mF, tip, mR);

            // Back bevel facets
            AddTri(bR, mR, bB); AddTri(bB, mR, mB);
            AddTri(bB, mB, bL); AddTri(bL, mB, mL);
            AddTri(mR, tip, mB); AddTri(mB, tip, mL);

            // Base cap
            AddTri(bL, bF, bB); AddTri(bF, bR, bB);

            m.SetVertices(verts);
            m.SetUVs(0, uvs);
            m.SetTriangles(tris, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            _cache[key] = m;
            return m;
        }

        // Smoothly curving tapered tube along quadratic curve (horns, antlers, ahoge, dog tail, beak)
        public static Mesh GetCurvedHorn(string key, float length, float baseR, float tipR, float bendX, float bendZ, int rings = 16, int segs = 12)
        {
            string fullKey = $"horn|{key}|{length:F2}|{baseR:F3}|{tipR:F3}|{bendX:F2}|{bendZ:F2}|{rings}|{segs}";
            if (_cache.TryGetValue(fullKey, out Mesh m) && m != null) return m;

            m = new Mesh { name = fullKey };
            Vector3 p0 = Vector3.zero;
            Vector3 p1 = new Vector3(bendX * 0.45f, length * 0.55f, bendZ * 0.35f);
            Vector3 p2 = new Vector3(bendX, length, bendZ);

            List<Vector3> verts = new List<Vector3>();
            List<Vector2> uvs = new List<Vector2>();
            List<int> tris = new List<int>();

            for (int r = 0; r <= rings; r++)
            {
                float t = r / (float)rings;
                float mt = 1f - t;
                Vector3 pos = mt * mt * p0 + 2f * mt * t * p1 + t * t * p2;
                Vector3 tan = (2f * mt * (p1 - p0) + 2f * t * (p2 - p1)).normalized;
                if (tan.sqrMagnitude < 0.0001f) tan = Vector3.up;
                Vector3 upRef = Mathf.Abs(Vector3.Dot(tan, Vector3.right)) < 0.85f ? Vector3.right : Vector3.forward;
                Vector3 nrm = Vector3.Cross(tan, upRef).normalized;
                Vector3 bin = Vector3.Cross(tan, nrm).normalized;
                float rad = Mathf.Max(0.002f, Mathf.Lerp(baseR, tipR, t * 0.85f + t * t * 0.15f));

                for (int s = 0; s <= segs; s++)
                {
                    float u = s / (float)segs;
                    float a = u * Mathf.PI * 2f;
                    Vector3 offset = (nrm * Mathf.Cos(a) + bin * Mathf.Sin(a)) * rad;
                    verts.Add(pos + offset);
                    uvs.Add(new Vector2(u, t));
                }
            }

            int stride = segs + 1;
            for (int r = 0; r < rings; r++)
            {
                for (int s = 0; s < segs; s++)
                {
                    int a = r * stride + s;
                    int b = (r + 1) * stride + s;
                    int c = (r + 1) * stride + s + 1;
                    int d = r * stride + s + 1;
                    tris.Add(a); tris.Add(d); tris.Add(b);
                    tris.Add(d); tris.Add(c); tris.Add(b);
                }
            }

            m.SetVertices(verts);
            m.SetUVs(0, uvs);
            m.SetTriangles(tris, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            _cache[fullKey] = m;
            return m;
        }
    }
}
