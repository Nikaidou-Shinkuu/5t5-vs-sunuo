// High-detail procedural PBR material & linear tangent-space normal map cache,
// plus loader for all 15 CC0 Poly Haven 1K textures from Resources/Textures.
using System.Collections.Generic;
using UnityEngine;

namespace WarGod.Runtime
{
    public static class ProceduralMaterials
    {
        private static readonly Dictionary<string, Material> _cache = new Dictionary<string, Material>();
        private static readonly Dictionary<string, Texture2D> _texCache = new Dictionary<string, Texture2D>();
        private static readonly Dictionary<string, Shader> _shaderCache = new Dictionary<string, Shader>();
        private static readonly Dictionary<string, Shader> _resShaderCache = new Dictionary<string, Shader>();
        private static Shader _standardShader;
        private static Shader _animeToonShader;
        private static Texture2D _clothWeaveNormal;

        public static Shader GetShader(string shaderName)
        {
            if (string.IsNullOrEmpty(shaderName)) return null;
            if (_shaderCache.TryGetValue(shaderName, out Shader cached) && cached != null) return cached;
            Shader found = Shader.Find(shaderName);
            if (found != null) _shaderCache[shaderName] = found;
            return found;
        }

        public static Shader GetResourceShader(string resourcePath)
        {
            if (string.IsNullOrEmpty(resourcePath)) return null;
            if (_resShaderCache.TryGetValue(resourcePath, out Shader cached) && cached != null) return cached;
            Shader found = Resources.Load<Shader>(resourcePath);
            if (found != null) _resShaderCache[resourcePath] = found;
            return found;
        }

        private static Shader StdShader
        {
            get
            {
                if (_standardShader == null) _standardShader = GetShader("Standard");
                return _standardShader;
            }
        }

        public static Shader ToonShader
        {
            get
            {
                if (_animeToonShader == null)
                {
                    _animeToonShader = GetShader("WarGod/AnimeToon");
                    if (_animeToonShader == null) _animeToonShader = GetResourceShader("Shaders/WarGodAnimeToon");
                    if (_animeToonShader == null) _animeToonShader = StdShader;
                }
                return _animeToonShader;
            }
        }

        public static Texture2D GetClothWeaveNormal()
        {
            if (_clothWeaveNormal != null) return _clothWeaveNormal;
            const int sz = 128;
            Texture2D heightTex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            heightTex.wrapMode = TextureWrapMode.Repeat;
            Color32[] px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                float wy = Mathf.Sin(y * Mathf.PI * 0.5f);
                for (int x = 0; x < sz; x++)
                {
                    float wx = Mathf.Sin(x * Mathf.PI * 0.5f);
                    float diag = Mathf.Sin((x + y) * Mathf.PI * 0.25f) * 0.35f;
                    float h = 0.5f + 0.22f * (wx * wy) + 0.14f * diag;
                    byte b = (byte)Mathf.Clamp(Mathf.RoundToInt(h * 255f), 0, 255);
                    px[y * sz + x] = new Color32(b, b, b, 255);
                }
            }
            heightTex.SetPixels32(px);
            heightTex.Apply(false, false);
            _clothWeaveNormal = CreateNormalFromTexture("anime_cloth_weave", heightTex, 1.35f);
            Object.Destroy(heightTex);
            return _clothWeaveNormal;
        }

        public static Material ToonChar(
            int hex,
            float roughness = 0.86f,
            float metallic = 0.06f,
            int emissiveHex = -1,
            float emissivePower = 0f,
            bool isSkin = false,
            bool isHair = false,
            float outlineWidth = 1.65f,
            bool doubleSided = false)
        {
            string key = $"toon|{hex}|{roughness:F2}|{metallic:F2}|{emissiveHex}|{emissivePower:F2}|{isSkin}|{isHair}|{outlineWidth:F2}|{doubleSided}";
            if (_cache.TryGetValue(key, out Material m) && m != null) return m;

            Shader sh = ToonShader;
            if (sh == StdShader)
                return Solid(hex, roughness, metallic, emissiveHex, emissivePower, doubleSided);

            m = new Material(sh);
            Color c = HexColor(hex);
            m.SetColor("_Color", c);

            float lum = c.grayscale;
            Color shadowTint;
            Color outlineCol;
            Color rimCol;
            if (isSkin)
            {
                shadowTint = new Color(0.76f, 0.56f, 0.52f, 1f);
                outlineCol = new Color(0.18f, 0.08f, 0.08f, 1f);
                rimCol = new Color(1.0f, 0.88f, 0.80f, 0.22f);
            }
            else if (lum > 0.72f)
            {
                shadowTint = new Color(0.60f, 0.64f, 0.78f, 1f);
                outlineCol = new Color(0.08f, 0.08f, 0.14f, 1f);
                rimCol = new Color(0.90f, 0.95f, 1.0f, 0.24f);
            }
            else if (lum < 0.22f)
            {
                shadowTint = new Color(0.46f, 0.48f, 0.64f, 1f);
                outlineCol = new Color(0.02f, 0.02f, 0.05f, 1f);
                rimCol = new Color(0.72f, 0.86f, 1.0f, 0.54f);
            }
            else
            {
                shadowTint = new Color(0.60f, 0.55f, 0.72f, 1f);
                outlineCol = new Color(0.05f, 0.04f, 0.09f, 1f);
                rimCol = new Color(0.86f, 0.92f, 1.0f, 0.30f);
            }

            // Gently tone down near-white base albedos so anime highlights stay saturated under Bloom
            if (lum > 0.84f && !isSkin)
                m.SetColor("_Color", new Color(c.r * 0.90f, c.g * 0.90f, c.b * 0.92f, 1f));
            else if (isSkin)
                m.SetColor("_Color", new Color(c.r * 0.94f, c.g * 0.93f, c.b * 0.92f, 1f));

            m.SetColor("_ShadowColor", shadowTint);
            m.SetFloat("_ShadowThreshold", isSkin ? 0.18f : 0.28f);
            m.SetFloat("_ShadowFeather", isSkin ? 0.045f : 0.024f);
            m.SetFloat("_VertexAO", isSkin ? 0.74f : 0.90f);
            m.SetFloat("_FaceMode", 0f);
            m.SetColor("_RimColor", rimCol);
            m.SetFloat("_RimPower", lum < 0.22f ? 3.5f : 4.4f);
            m.SetColor("_OutlineColor", outlineCol);
            m.SetFloat("_OutlineWidth", outlineWidth * 1.12f);
            m.SetFloat("_Cull", doubleSided ? 0f : 2f);

            if (isHair || metallic >= 0.45f)
            {
                float specAlpha = metallic >= 0.45f ? 0.55f : 0.30f;
                Color specCol = metallic >= 0.45f ? Color.Lerp(Color.white, c, 0.35f) : Color.white;
                specCol.a = specAlpha;
                m.SetColor("_SpecColorToon", specCol);
                m.SetFloat("_SpecSize", metallic >= 0.45f ? 0.095f : 0.052f);
                m.SetFloat("_BumpScale", 0f);
            }
            else if (!isSkin && roughness > 0.60f)
            {
                Texture2D weave = GetClothWeaveNormal();
                if (weave != null)
                {
                    m.SetTexture("_BumpMap", weave);
                    m.SetTextureScale("_BumpMap", new Vector2(6f, 6f));
                    m.SetFloat("_BumpScale", 0.28f);
                }
                m.SetColor("_SpecColorToon", new Color(1f, 1f, 1f, 0f));
            }
            else
            {
                m.SetColor("_SpecColorToon", new Color(1f, 1f, 1f, roughness < 0.5f ? 0.32f : 0f));
                m.SetFloat("_SpecSize", 0.055f);
                m.SetFloat("_BumpScale", 0f);
            }

            if (emissiveHex >= 0 && emissivePower > 0f)
                m.SetColor("_EmissionColor", HexColor(emissiveHex) * emissivePower);
            else
                m.SetColor("_EmissionColor", Color.black);

            m.enableInstancing = true;
            _cache[key] = m;
            return m;
        }

        // Creates a dedicated per-rig anime face material (never shared in _cache because ShinjukuCharRig.Dispose destroys dynamicMats!)
        public static Material ToonFace(string key, Texture2D tex, int tintHex = 0xffffff)
        {
            Shader sh = ToonShader;
            if (sh == StdShader)
                return Textured(key, tex, tintHex, 0.90f, 0f, false, 0f);

            Material m = new Material(sh);
            Color c = HexColor(tintHex);
            m.SetColor("_Color", new Color(c.r * 0.93f, c.g * 0.92f, c.b * 0.91f, 1f));
            if (tex != null) m.SetTexture("_MainTex", tex);
            m.SetColor("_ShadowColor", new Color(0.82f, 0.66f, 0.64f, 1f));
            m.SetFloat("_ShadowThreshold", 0.02f);
            m.SetFloat("_ShadowFeather", 0.08f);
            m.SetFloat("_FaceMode", 0.86f);
            m.SetFloat("_VertexAO", 0f);
            m.SetFloat("_BumpScale", 0f);
            m.SetColor("_SpecColorToon", new Color(1f, 1f, 1f, 0f));
            m.SetColor("_RimColor", new Color(1f, 1f, 1f, 0f));
            m.SetColor("_EmissionColor", Color.black);
            m.SetFloat("_OutlineWidth", 0f);
            m.SetFloat("_Cull", 2f);
            return m;
        }

        public static Color HexColor(int hex, float alpha = 1f)
        {
            float r = ((hex >> 16) & 0xff) / 255f;
            float g = ((hex >> 8) & 0xff) / 255f;
            float b = (hex & 0xff) / 255f;
            return new Color(r, g, b, alpha);
        }

        public static Color ParseHex(string hex, float alpha = 1f)
        {
            Color c;
            if (!string.IsNullOrEmpty(hex) && ColorUtility.TryParseHtmlString(hex, out c))
            {
                c.a = alpha;
                return c;
            }
            return new Color(1f, 1f, 1f, alpha);
        }

        private static float Lum(Color32 c)
        {
            return (c.r * 0.299f + c.g * 0.587f + c.b * 0.114f) / 255f;
        }

        private static Color32 ToC32(Color c)
        {
            return new Color32(
                (byte)Mathf.Clamp(Mathf.RoundToInt(c.r * 255f), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt(c.g * 255f), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt(c.b * 255f), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt(c.a * 255f), 0, 255));
        }

        // Linear tangent-space normal map via Sobel gradients.
        // Encodes RGB + A=nx so both DXT5nm (wy) and RGB normal unpacking work accurately on DX11.
        public static Texture2D CreateNormalFromTexture(string key, Texture2D src, float strength = 2.0f)
        {
            string nKey = $"nor|{key}|{strength:F1}";
            if (_texCache.TryGetValue(nKey, out Texture2D cached) && cached != null) return cached;
            if (src == null) return null;

            int w = src.width, h = src.height;
            Color32[] sp = src.GetPixels32();
            Color32[] np = new Color32[w * h];

            for (int y = 0; y < h; y++)
            {
                int ym = (y - 1 + h) % h;
                int yp = (y + 1) % h;
                for (int x = 0; x < w; x++)
                {
                    int xm = (x - 1 + w) % w;
                    int xp = (x + 1) % w;

                    float tl = Lum(sp[yp * w + xm]);
                    float tc = Lum(sp[yp * w + x]);
                    float tr = Lum(sp[yp * w + xp]);
                    float ml = Lum(sp[y * w + xm]);
                    float mr = Lum(sp[y * w + xp]);
                    float bl = Lum(sp[ym * w + xm]);
                    float bc = Lum(sp[ym * w + x]);
                    float br = Lum(sp[ym * w + xp]);

                    float dx = (tr + 2f * mr + br) - (tl + 2f * ml + bl);
                    float dy = (tl + 2f * tc + tr) - (bl + 2f * bc + br);

                    Vector3 n = new Vector3(-dx * strength, -dy * strength, 1f).normalized;
                    byte bx = (byte)Mathf.Clamp(Mathf.RoundToInt((n.x * 0.5f + 0.5f) * 255f), 0, 255);
                    byte by = (byte)Mathf.Clamp(Mathf.RoundToInt((n.y * 0.5f + 0.5f) * 255f), 0, 255);
                    byte bz = (byte)Mathf.Clamp(Mathf.RoundToInt((n.z * 0.5f + 0.5f) * 255f), 0, 255);
                    np[y * w + x] = new Color32(bx, by, bz, bx);
                }
            }

            Texture2D nt = new Texture2D(w, h, TextureFormat.RGBA32, true, true);
            nt.wrapMode = src.wrapMode;
            nt.SetPixels32(np);
            nt.Apply(true, false);
            _texCache[nKey] = nt;
            return nt;
        }

        public static Material Solid(int hex, float roughness = 0.65f, float metallic = 0.1f, int emissiveHex = -1, float emissivePower = 0f, bool doubleSided = false)
        {
            string key = $"solid|{hex}|{roughness:F2}|{metallic:F2}|{emissiveHex}|{emissivePower:F2}|{doubleSided}";
            if (_cache.TryGetValue(key, out Material m) && m != null) return m;
            m = new Material(StdShader);
            m.color = HexColor(hex);
            m.SetFloat("_Glossiness", Mathf.Clamp01(1f - roughness));
            m.SetFloat("_Metallic", Mathf.Clamp01(metallic));
            m.EnableKeyword("_EMISSION");
            if (emissiveHex >= 0 && emissivePower > 0f)
                m.SetColor("_EmissionColor", HexColor(emissiveHex) * emissivePower);
            else
                m.SetColor("_EmissionColor", Color.black);
            if (doubleSided && m.HasProperty("_Cull")) m.SetFloat("_Cull", 0f);
            m.enableInstancing = true;
            _cache[key] = m;
            return m;
        }

        public static Material Textured(string key, Texture2D tex, int tintHex = 0xffffff, float roughness = 0.65f, float metallic = 0.1f, bool doubleSided = false, float bumpStrength = 1.6f, Texture2D customNormal = null)
        {
            string fullKey = $"tex|{key}|{tintHex}|{roughness:F2}|{metallic:F2}|{doubleSided}|{bumpStrength:F1}|{(customNormal != null ? customNormal.name : "")}";
            if (_cache.TryGetValue(fullKey, out Material m) && m != null) return m;
            m = new Material(StdShader);
            m.color = HexColor(tintHex);
            if (tex != null) m.SetTexture("_MainTex", tex);
            m.SetFloat("_Glossiness", Mathf.Clamp01(1f - roughness));
            m.SetFloat("_Metallic", Mathf.Clamp01(metallic));
            Texture2D nor = customNormal != null ? customNormal : (bumpStrength > 0f && tex != null ? CreateNormalFromTexture(key, tex, bumpStrength) : null);
            if (nor != null)
            {
                m.EnableKeyword("_NORMALMAP");
                m.SetTexture("_BumpMap", nor);
                m.SetFloat("_BumpScale", 0.85f);
            }
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", Color.black);
            if (doubleSided && m.HasProperty("_Cull")) m.SetFloat("_Cull", 0f);
            m.enableInstancing = true;
            _cache[fullKey] = m;
            return m;
        }

        public static Material Unlit(int hex, float intensity = 1f, bool additive = false)
        {
            string key = $"unlit|{hex}|{intensity:F2}|{additive}";
            if (_cache.TryGetValue(key, out Material m) && m != null) return m;
            Shader sh;
            if (additive)
            {
                sh = GetShader("Particles/Additive");
            }
            else
            {
                sh = GetShader("WarGod/InstancedUnlit");
                if (sh == null) sh = GetResourceShader("Shaders/WarGodInstancedUnlit");
                if (sh == null) sh = GetShader("Unlit/Color");
            }
            if (sh == null) sh = StdShader;
            m = new Material(sh);
            Color c = HexColor(hex) * intensity;
            if (m.HasProperty("_Color")) m.SetColor("_Color", c);
            if (m.HasProperty("_TintColor")) m.SetColor("_TintColor", c);
            if (!additive) m.enableInstancing = true;
            _cache[key] = m;
            return m;
        }

        public static Material Transparent(int hex, float alpha = 0.55f, bool additive = false)
        {
            string key = $"trans|{hex}|{alpha:F2}|{additive}";
            if (_cache.TryGetValue(key, out Material m) && m != null) return m;
            m = new Material(StdShader);
            m.color = HexColor(hex, alpha);
            m.SetFloat("_Mode", 3f);
            m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetInt("_DstBlend", (int)(additive ? UnityEngine.Rendering.BlendMode.One : UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha));
            m.SetInt("_ZWrite", 0);
            m.DisableKeyword("_ALPHATEST_ON");
            m.DisableKeyword("_ALPHABLEND_ON");
            m.EnableKeyword("_ALPHAPREMULTIPLY_ON");
            m.renderQueue = 3000;
            if (additive)
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", HexColor(hex) * 1.4f);
            }
            _cache[key] = m;
            return m;
        }

        public static Material Pbr(string texBaseName, int tintHex, float tileX, float tileY, float smoothness = 0.3f, float metallic = 0.12f, bool useRoughMap = false)
        {
            string key = $"pbr|{texBaseName}|{tintHex}|{tileX:F1}|{tileY:F1}|{smoothness:F2}|{metallic:F2}|{useRoughMap}";
            if (_cache.TryGetValue(key, out Material m) && m != null) return m;

            m = new Material(StdShader);
            m.color = HexColor(tintHex);
            m.SetFloat("_Glossiness", smoothness);
            m.SetFloat("_Metallic", metallic);
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", Color.black);

            Texture2D diff = Resources.Load<Texture2D>($"Textures/{texBaseName}_diff");
            Texture2D nor = Resources.Load<Texture2D>($"Textures/{texBaseName}_nor");
            if (diff != null)
            {
                diff.wrapMode = TextureWrapMode.Repeat;
                m.SetTexture("_MainTex", diff);
                m.SetTextureScale("_MainTex", new Vector2(tileX, tileY));
            }
            if (nor != null)
            {
                nor.wrapMode = TextureWrapMode.Repeat;
                m.EnableKeyword("_NORMALMAP");
                m.SetTexture("_BumpMap", nor);
                m.SetFloat("_BumpScale", 0.95f);
                m.SetTextureScale("_BumpMap", new Vector2(tileX, tileY));
            }
            if (useRoughMap)
            {
                Texture2D rough = Resources.Load<Texture2D>($"Textures/{texBaseName}_rough");
                if (rough != null)
                {
                    rough.wrapMode = TextureWrapMode.Repeat;
                    m.SetFloat("_Glossiness", Mathf.Clamp01(smoothness + 0.12f));
                }
            }
            m.enableInstancing = true;
            _cache[key] = m;
            return m;
        }

        public static Texture2D GetResourceNormal(string texBaseName)
        {
            return Resources.Load<Texture2D>($"Textures/{texBaseName}_nor");
        }

        public static Texture2D GetRoseWindowTexture()
        {
            string key = "rose_window";
            if (_texCache.TryGetValue(key, out Texture2D t) && t != null) return t;
            int sz = 512;
            t = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            Color32[] px = new Color32[sz * sz];
            float cx = sz * 0.5f, cy = sz * 0.5f;
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float dx = x - cx, dy = y - cy;
                    float r = Mathf.Sqrt(dx * dx + dy * dy) / (sz * 0.5f);
                    float ang = Mathf.Atan2(dy, dx);
                    Color col;
                    if (r < 0.25f) col = Color.Lerp(new Color(1f, 0.95f, 0.72f), new Color(1f, 0.5f, 0.22f), r / 0.25f);
                    else if (r < 0.65f) col = Color.Lerp(new Color(1f, 0.5f, 0.22f), new Color(0.78f, 0.09f, 0.18f), (r - 0.25f) / 0.4f);
                    else if (r < 0.95f) col = Color.Lerp(new Color(0.78f, 0.09f, 0.18f), new Color(0.22f, 0.04f, 0.10f), (r - 0.65f) / 0.3f);
                    else col = new Color(0.08f, 0.03f, 0.06f);

                    if (Mathf.Abs(r - 0.25f) < 0.025f || Mathf.Abs(r - 0.54f) < 0.025f || Mathf.Abs(r - 0.80f) < 0.025f || Mathf.Abs(r - 0.94f) < 0.03f)
                        col = new Color(0.08f, 0.04f, 0.06f);
                    float spoke = Mathf.Abs(Mathf.Sin(ang * 6f));
                    if (spoke < 0.07f && r > 0.1f && r < 0.95f) col = new Color(0.08f, 0.04f, 0.06f);
                    if (r < 0.6f && Mathf.Abs(Mathf.Sin(ang - 0.95f)) < 0.045f && dx > 0 && dy > 0) col = new Color(1f, 0.85f, 0.45f);
                    if (r < 0.72f && Mathf.Abs(Mathf.Sin(ang - 2.85f)) < 0.035f && dx < 0) col = new Color(1f, 0.85f, 0.45f);
                    px[y * sz + x] = ToC32(col);
                }
            }
            t.SetPixels32(px); t.Apply();
            _texCache[key] = t;
            return t;
        }

        // High-detail 1024x1024 carved Gothic coliseum stone floor with radial flagstones, mortar & arcane engravings
        public static Texture2D GetColiseumTexture(string hexA, string hexB)
        {
            string key = $"coliseum_1k|{hexA}|{hexB}";
            if (_texCache.TryGetValue(key, out Texture2D t) && t != null) return t;
            Color ca = ParseHex(hexA), cb = ParseHex(hexB);
            int sz = 1024;
            t = new Texture2D(sz, sz, TextureFormat.RGBA32, true);
            t.wrapMode = TextureWrapMode.Clamp;
            Color32[] px = new Color32[sz * sz];
            float cx = sz * 0.5f, cy = sz * 0.5f;
            Color mortar = new Color(0.10f, 0.08f, 0.12f);
            Color gold = new Color(0.92f, 0.72f, 0.30f);
            Color crimson = new Color(0.86f, 0.22f, 0.24f);

            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float dx = (x - cx) / cx, dy = (y - cy) / cy;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float ang = Mathf.Atan2(dy, dx);
                    float noise = Mathf.PerlinNoise(x * 0.024f, y * 0.024f) * 0.65f + Mathf.PerlinNoise(x * 0.08f + 5f, y * 0.08f + 3f) * 0.35f;

                    Color col = Color.Lerp(ca, cb, Mathf.Clamp01(r)) * (0.82f + noise * 0.36f);

                    // Radial flagstone joints & weathered stone blocks
                    float ring = r * 14f;
                    int ringIdx = Mathf.FloorToInt(ring);
                    float ringFrac = ring - ringIdx;
                    float spokeCount = Mathf.Max(8f, (ringIdx + 1) * 4f);
                    float spoke = ((ang + Mathf.PI) / (Mathf.PI * 2f)) * spokeCount + (ringIdx % 2) * 0.5f;
                    float spokeFrac = spoke - Mathf.Floor(spoke);

                    float blockHash = Mathf.PerlinNoise(ringIdx * 3.7f, Mathf.Floor(spoke) * 5.3f);
                    col *= (0.86f + blockHash * 0.28f);

                    if (ringFrac < 0.055f || ringFrac > 0.945f || spokeFrac < 0.045f || spokeFrac > 0.955f)
                        col = Color.Lerp(col, mortar, 0.78f);

                    // Subtle battle scratches / weathering
                    float scuff = Mathf.PerlinNoise(x * 0.14f + 12f, y * 0.03f);
                    if (scuff > 0.78f && r < 0.85f) col *= 1.18f;

                    // Carved golden concentric rings & arcane star compass
                    if (Mathf.Abs(r - 0.34f) < 0.014f || Mathf.Abs(r - 0.74f) < 0.016f || Mathf.Abs(r - 0.92f) < 0.012f)
                        col = Color.Lerp(col, gold, 0.82f);
                    if (Mathf.Abs(r - 0.32f) < 0.005f || Mathf.Abs(r - 0.72f) < 0.005f)
                        col = Color.Lerp(col, mortar, 0.65f);

                    float star = Mathf.Abs(Mathf.Cos(ang * 4f));
                    if (r < 0.72f && r > 0.34f && Mathf.Abs(star - 0.94f) < 0.035f)
                        col = Color.Lerp(col, gold, 0.42f);

                    float pent = Mathf.Abs(Mathf.Cos(ang * 2.5f));
                    if (r < 0.33f && r > 0.07f && Mathf.Abs(pent - r * 1.15f) < 0.03f)
                        col = Color.Lerp(col, crimson, 0.70f);

                    // Cardinal directional inlays
                    if (r < 0.92f && r > 0.12f && (Mathf.Abs(dx) < 0.009f || Mathf.Abs(dy) < 0.009f))
                        col = Color.Lerp(col, gold, 0.36f);

                    col.a = 1f;
                    px[y * sz + x] = ToC32(col);
                }
            }
            t.SetPixels32(px); t.Apply(true, false);
            _texCache[key] = t;
            return t;
        }

        public static Texture2D GetMoonTexture(bool bloodMoon)
        {
            string key = bloodMoon ? "moon_blood_512" : "moon_full_512";
            if (_texCache.TryGetValue(key, out Texture2D t) && t != null) return t;
            int sz = 512;
            t = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            t.wrapMode = TextureWrapMode.Repeat;
            Color32[] px = new Color32[sz * sz];

            float[,] craters = new float[,]
            {
                { 0.32f, 0.58f, 0.085f, 0.24f }, { 0.54f, 0.42f, 0.11f,  0.22f },
                { 0.68f, 0.66f, 0.065f, 0.20f }, { 0.25f, 0.34f, 0.055f, 0.18f },
                { 0.44f, 0.72f, 0.048f, 0.19f }, { 0.62f, 0.25f, 0.072f, 0.21f },
                { 0.18f, 0.65f, 0.040f, 0.16f }, { 0.78f, 0.48f, 0.050f, 0.17f },
                { 0.41f, 0.22f, 0.060f, 0.19f }, { 0.50f, 0.55f, 0.036f, 0.16f },
                { 0.35f, 0.45f, 0.030f, 0.14f }, { 0.70f, 0.35f, 0.034f, 0.15f }
            };

            Color bright = bloodMoon ? new Color(1.00f, 0.48f, 0.34f) : new Color(0.99f, 0.97f, 0.90f);
            Color mid = bloodMoon ? new Color(0.80f, 0.19f, 0.16f) : new Color(0.82f, 0.84f, 0.87f);
            Color maria = bloodMoon ? new Color(0.42f, 0.08f, 0.10f) : new Color(0.50f, 0.54f, 0.62f);

            for (int y = 0; y < sz; y++)
            {
                float v = y / (float)sz;
                for (int x = 0; x < sz; x++)
                {
                    float u = x / (float)sz;
                    float ang = u * Mathf.PI * 2f;
                    float nx = 10f + Mathf.Cos(ang) * 2.2f;
                    float nz = 10f + Mathf.Sin(ang) * 2.2f;
                    float ny = v * 6.5f;
                    float f = Mathf.PerlinNoise(nx, ny) * 0.52f
                            + Mathf.PerlinNoise(nx * 2.1f + nz, ny * 2.1f + 1.9f) * 0.28f
                            + Mathf.PerlinNoise(nz * 2.6f + 8.1f, ny * 4.7f + 5.7f) * 0.14f
                            + Mathf.PerlinNoise(nx * 4.3f + 2.4f, ny * 9.3f + nz) * 0.06f;

                    float sea = Mathf.SmoothStep(0.38f, 0.62f, f);
                    Color col = Color.Lerp(maria, Color.Lerp(mid, bright, sea), 0.72f + 0.28f * sea);
                    for (int c = 0; c < craters.GetLength(0); c++)
                    {
                        float du = u - craters[c, 0];
                        if (du > 0.5f) du -= 1f;
                        else if (du < -0.5f) du += 1f;
                        float dv = v - craters[c, 1];
                        float dist = Mathf.Sqrt(du * du + dv * dv) / craters[c, 2];
                        if (dist < 1.25f)
                        {
                            float dep = craters[c, 3];
                            if (dist < 0.86f) col *= (1f - dep * (1f - dist * dist * 0.5f));
                            else
                            {
                                float rim = 1f - Mathf.Abs(dist - 1.02f) / 0.23f;
                                if (rim > 0f) col = Color.Lerp(col, bright, rim * 0.34f);
                            }
                        }
                    }
                    col *= (0.88f + 0.12f * Mathf.Sin(v * Mathf.PI));
                    col.a = 1f;
                    px[y * sz + x] = ToC32(col);
                }
            }
            t.SetPixels32(px); t.Apply();
            _texCache[key] = t;
            return t;
        }

        public static Texture2D GetSkinTexture(int baseHex)
        {
            string key = $"skin|{baseHex}";
            if (_texCache.TryGetValue(key, out Texture2D t) && t != null) return t;
            int sz = 256;
            t = new Texture2D(sz, sz, TextureFormat.RGBA32, true);
            t.wrapMode = TextureWrapMode.Repeat;
            Color b = HexColor(baseHex);
            Color32[] px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float n = Mathf.PerlinNoise(x * 0.09f, y * 0.09f) * 0.6f + Mathf.PerlinNoise(x * 0.24f + 5f, y * 0.24f + 3f) * 0.4f;
                    Color col = b * (0.94f + (n - 0.5f) * 0.14f);
                    col.r *= (0.98f + n * 0.05f);
                    col.a = 1f;
                    px[y * sz + x] = ToC32(col);
                }
            }
            t.SetPixels32(px); t.Apply(true, false);
            _texCache[key] = t;
            return t;
        }

        public static Texture2D GetLeatherTexture(int baseHex)
        {
            string key = $"leather|{baseHex}";
            if (_texCache.TryGetValue(key, out Texture2D t) && t != null) return t;
            int sz = 256;
            t = new Texture2D(sz, sz, TextureFormat.RGBA32, true);
            t.wrapMode = TextureWrapMode.Repeat;
            Color b = HexColor(baseHex);
            Color stitch = new Color(0.86f, 0.72f, 0.46f);
            Color32[] px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float grain = Mathf.PerlinNoise(x * 0.16f, y * 0.16f) * 0.65f + Mathf.PerlinNoise(x * 0.42f + 3f, y * 0.42f) * 0.35f;
                    float crease = Mathf.Abs(Mathf.PerlinNoise(x * 0.04f + 8f, y * 0.09f) - 0.5f) < 0.03f ? 0.80f : 1f;
                    Color col = b * (0.80f + grain * 0.42f) * crease;
                    // Stitched seam border
                    if ((y == 14 || y == sz - 15) && (x % 16) < 9) col = Color.Lerp(col, stitch, 0.85f);
                    col.a = 1f;
                    px[y * sz + x] = ToC32(col);
                }
            }
            t.SetPixels32(px); t.Apply(true, false);
            _texCache[key] = t;
            return t;
        }

        public static Texture2D GetLinenTexture(int baseHex, int trimHex)
        {
            string key = $"linen|{baseHex}|{trimHex}";
            if (_texCache.TryGetValue(key, out Texture2D t) && t != null) return t;
            int sz = 256;
            t = new Texture2D(sz, sz, TextureFormat.RGBA32, true);
            t.wrapMode = TextureWrapMode.Repeat;
            Color b = HexColor(baseHex), tr = HexColor(trimHex);
            Color32[] px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float weave = (((x % 6) == 0) ? 0.08f : 0f) - (((y % 6) == 0) ? 0.08f : 0f);
                    float n = Mathf.PerlinNoise(x * 0.05f, y * 0.05f);
                    Color col = b * (0.90f + n * 0.22f + weave);
                    if (y < 22 && y > 10) col = Color.Lerp(col, tr, 0.88f);
                    else if (y >= 24 && y <= 28) col = Color.Lerp(col, tr, 0.55f);
                    col.a = 1f;
                    px[y * sz + x] = ToC32(col);
                }
            }
            t.SetPixels32(px); t.Apply(true, false);
            _texCache[key] = t;
            return t;
        }

        public static Texture2D GetWovenClothTexture(int baseHex, int trimHex)
        {
            string key = $"woven|{baseHex}|{trimHex}";
            if (_texCache.TryGetValue(key, out Texture2D t) && t != null) return t;
            int sz = 256;
            t = new Texture2D(sz, sz, TextureFormat.RGBA32, true);
            t.wrapMode = TextureWrapMode.Repeat;
            Color b = HexColor(baseHex), tr = HexColor(trimHex);
            Color32[] px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float pleat = 0.85f + 0.15f * Mathf.Sin(x / (float)sz * Mathf.PI * 16f);
                    float weft = ((x + y) % 6 == 0) ? 1.07f : (((x - y + 512) % 6 == 0) ? 0.94f : 1f);
                    Color col = b * pleat * weft;
                    if (y < 14 && y > 5) col = tr;
                    col.a = 1f;
                    px[y * sz + x] = ToC32(col);
                }
            }
            t.SetPixels32(px); t.Apply(true, false);
            _texCache[key] = t;
            return t;
        }

        public static Texture2D GetDiaperTexture(bool gold)
        {
            string key = gold ? "diaper_gold_512" : "diaper_cream_512";
            if (_texCache.TryGetValue(key, out Texture2D t) && t != null) return t;
            int sz = 512;
            t = new Texture2D(sz, sz, TextureFormat.RGBA32, true);
            t.wrapMode = TextureWrapMode.Repeat;
            Color bg = gold ? new Color(1.0f, 0.96f, 0.82f) : new Color(0.99f, 0.98f, 0.94f);
            Color stitch = gold ? new Color(0.84f, 0.64f, 0.22f) : new Color(0.74f, 0.82f, 0.92f);
            Color lace = gold ? new Color(0.94f, 0.74f, 0.24f) : new Color(0.90f, 0.72f, 0.30f);
            Color32[] px = new Color32[sz * sz];

            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float puff = Mathf.Sin((x % 36) / 36f * Mathf.PI) * Mathf.Sin((y % 36) / 36f * Mathf.PI);
                    Color col = bg * (0.94f + puff * 0.08f);
                    int d1 = (x + y) % 36;
                    int d2 = (x - y + 1024) % 36;
                    if (d1 <= 1 || d2 <= 1) col = Color.Lerp(col, stitch, 0.65f);
                    if (y > sz - 56 && y < sz - 36) col = lace;
                    else if (y > sz - 28 && y < sz - 20) col = lace;
                    float sc = Mathf.Abs(Mathf.Sin((x / (float)sz) * Mathf.PI * 14f));
                    if (y < 42 + sc * 22f)
                        col = Color.Lerp(gold ? new Color(0.98f, 0.86f, 0.48f) : new Color(0.88f, 0.94f, 1.0f), lace, y > 34 + sc * 22f ? 0.82f : 0f);
                    col.a = 1f;
                    px[y * sz + x] = ToC32(col);
                }
            }
            t.SetPixels32(px); t.Apply(true, false);
            _texCache[key] = t;
            return t;
        }

        public static Texture2D GetWangCoatTexture()
        {
            string key = "wang_coat_512";
            if (_texCache.TryGetValue(key, out Texture2D t) && t != null) return t;
            int sz = 512;
            t = new Texture2D(sz, sz, TextureFormat.RGBA32, true);
            t.wrapMode = TextureWrapMode.Repeat;
            Color top = new Color(0.18f, 0.36f, 0.68f);
            Color bot = new Color(0.11f, 0.22f, 0.46f);
            Color gold = new Color(0.95f, 0.78f, 0.28f);
            Color32[] px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                Color baseC = Color.Lerp(bot, top, y / (float)sz);
                for (int x = 0; x < sz; x++)
                {
                    float wool = Mathf.PerlinNoise(x * 0.14f, y * 0.14f) * 0.16f - 0.08f;
                    float twill = ((x + y) % 10 == 0) ? 1.12f : (((x + y) % 10 == 5) ? 0.92f : 1f);
                    Color col = baseC * (twill + wool);
                    if (y < 26 && y > 12) col = gold;
                    else if (y < 8) col = gold;
                    col.a = 1f;
                    px[y * sz + x] = ToC32(col);
                }
            }
            t.SetPixels32(px); t.Apply(true, false);
            _texCache[key] = t;
            return t;
        }

        public static Texture2D GetMilitarySergeTexture()
        {
            string key = "military_serge_512";
            if (_texCache.TryGetValue(key, out Texture2D t) && t != null) return t;
            int sz = 512;
            t = new Texture2D(sz, sz, TextureFormat.RGBA32, true);
            t.wrapMode = TextureWrapMode.Repeat;
            Color baseC = new Color(0.30f, 0.48f, 0.22f);
            Color darkC = new Color(0.20f, 0.34f, 0.14f);
            Color hiC = new Color(0.44f, 0.62f, 0.30f);
            Color32[] px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    int diag = (x + y) % 10;
                    Color tw = diag <= 1 ? darkC : (diag == 5 ? hiC : baseC);
                    float grain = Mathf.PerlinNoise(x * 0.10f, y * 0.10f) * 0.18f - 0.09f;
                    Color col = Color.Lerp(baseC, tw, 0.52f) * (1f + grain);
                    col.a = 1f;
                    px[y * sz + x] = ToC32(col);
                }
            }
            t.SetPixels32(px); t.Apply(true, false);
            _texCache[key] = t;
            return t;
        }

        public static Texture2D GetDogFurTexture(bool alpha)
        {
            string key = alpha ? "dog_fur_alpha_512" : "dog_fur_std_512";
            if (_texCache.TryGetValue(key, out Texture2D t) && t != null) return t;
            int sz = 512;
            t = new Texture2D(sz, sz, TextureFormat.RGBA32, true);
            t.wrapMode = TextureWrapMode.Repeat;
            Color dark = alpha ? new Color(0.84f, 0.60f, 0.16f) : new Color(0.62f, 0.38f, 0.14f);
            Color mid = alpha ? new Color(0.98f, 0.84f, 0.38f) : new Color(0.88f, 0.62f, 0.28f);
            Color light = alpha ? new Color(1.00f, 0.96f, 0.70f) : new Color(0.98f, 0.82f, 0.52f);
            Color32[] px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                float v = y / (float)sz;
                Color grad = Color.Lerp(light, dark, v);
                for (int x = 0; x < sz; x++)
                {
                    float u = x / (float)sz;
                    float fine = Mathf.PerlinNoise(u * 96f, v * 16f);
                    float tuft = Mathf.PerlinNoise(u * 28f + 4f, v * 8f);
                    Color col = Color.Lerp(grad, fine > 0.58f ? light : mid, 0.45f) * (0.88f + tuft * 0.24f);
                    col.a = 1f;
                    px[y * sz + x] = ToC32(col);
                }
            }
            t.SetPixels32(px); t.Apply(true, false);
            _texCache[key] = t;
            return t;
        }

        public static Texture2D GetBrushedArmorTexture(bool gold)
        {
            string key = gold ? "armor_gold_512" : "armor_steel_512";
            if (_texCache.TryGetValue(key, out Texture2D t) && t != null) return t;
            int sz = 512;
            t = new Texture2D(sz, sz, TextureFormat.RGBA32, true);
            t.wrapMode = TextureWrapMode.Repeat;
            Color hi = gold ? new Color(1.0f, 0.90f, 0.52f) : new Color(0.88f, 0.91f, 0.96f);
            Color lo = gold ? new Color(0.80f, 0.60f, 0.20f) : new Color(0.60f, 0.65f, 0.72f);
            Color32[] px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float brush = Mathf.PerlinNoise(x * 0.03f, y * 0.36f);
                    float wave = Mathf.Sin((x * 0.08f) + Mathf.PerlinNoise(x * 0.02f, y * 0.02f) * 6f) * 0.5f + 0.5f;
                    Color col = Color.Lerp(lo, hi, brush * 0.72f + wave * 0.28f);
                    col.a = 1f;
                    px[y * sz + x] = ToC32(col);
                }
            }
            t.SetPixels32(px); t.Apply(true, false);
            _texCache[key] = t;
            return t;
        }

        public static Texture2D GetBrocadeCarpetTexture()
        {
            string key = "carpet_brocade";
            if (_texCache.TryGetValue(key, out Texture2D t) && t != null) return t;
            int sz = 256;
            t = new Texture2D(sz, sz, TextureFormat.RGBA32, true);
            t.wrapMode = TextureWrapMode.Repeat;
            Color red = new Color(0.58f, 0.09f, 0.16f);
            Color dark = new Color(0.36f, 0.04f, 0.09f);
            Color gold = new Color(0.92f, 0.72f, 0.28f);
            Color32[] px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    int mx = Mathf.Abs((x % 64) - 32), my = Mathf.Abs((y % 64) - 32);
                    bool diamond = Mathf.Abs(mx + my - 22) <= 2;
                    Color col = ((x + y) % 8 < 4) ? red : dark;
                    if (diamond) col = Color.Lerp(col, gold, 0.78f);
                    if (x < 14 || x > sz - 15) col = gold;
                    else if ((x >= 18 && x <= 24) || (x <= sz - 19 && x >= sz - 25)) col = dark;
                    col.a = 1f;
                    px[y * sz + x] = ToC32(col);
                }
            }
            t.SetPixels32(px); t.Apply(true, false);
            _texCache[key] = t;
            return t;
        }

        public static Texture2D GetSewerSludgeTexture()
        {
            string key = "sewer_sludge";
            if (_texCache.TryGetValue(key, out Texture2D t) && t != null) return t;
            int sz = 256;
            t = new Texture2D(sz, sz, TextureFormat.RGBA32, true);
            t.wrapMode = TextureWrapMode.Repeat;
            Color deep = new Color(0.08f, 0.28f, 0.16f);
            Color toxic = new Color(0.24f, 0.68f, 0.36f);
            Color froth = new Color(0.58f, 0.92f, 0.56f);
            Color32[] px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float n = Mathf.PerlinNoise(x * 0.05f, y * 0.08f) * 0.6f + Mathf.PerlinNoise(x * 0.12f + 9f, y * 0.16f) * 0.4f;
                    Color col = n > 0.68f ? Color.Lerp(toxic, froth, (n - 0.68f) / 0.32f) : Color.Lerp(deep, toxic, n / 0.68f);
                    col.a = 1f;
                    px[y * sz + x] = ToC32(col);
                }
            }
            t.SetPixels32(px); t.Apply(true, false);
            _texCache[key] = t;
            return t;
        }

        public static Texture2D GetBoneTexture()
        {
            string key = "aged_bone";
            if (_texCache.TryGetValue(key, out Texture2D t) && t != null) return t;
            int sz = 256;
            t = new Texture2D(sz, sz, TextureFormat.RGBA32, true);
            t.wrapMode = TextureWrapMode.Repeat;
            Color ivory = new Color(0.89f, 0.84f, 0.72f);
            Color stain = new Color(0.56f, 0.48f, 0.36f);
            Color crack = new Color(0.28f, 0.22f, 0.16f);
            Color32[] px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float n = Mathf.PerlinNoise(x * 0.06f, y * 0.06f) * 0.6f + Mathf.PerlinNoise(x * 0.18f + 4f, y * 0.18f) * 0.4f;
                    Color col = Color.Lerp(stain, ivory, Mathf.Clamp01(n * 1.15f));
                    float ridge = Mathf.Abs(Mathf.PerlinNoise(x * 0.09f + 11f, y * 0.09f + 3f) - 0.5f);
                    if (ridge < 0.015f) col = Color.Lerp(col, crack, 0.75f);
                    col.a = 1f;
                    px[y * sz + x] = ToC32(col);
                }
            }
            t.SetPixels32(px); t.Apply(true, false);
            _texCache[key] = t;
            return t;
        }

        public static Texture2D GetCultistRobeTexture(int baseHex, int trimHex)
        {
            string key = $"cultist|{baseHex}|{trimHex}";
            if (_texCache.TryGetValue(key, out Texture2D t) && t != null) return t;
            int sz = 256;
            t = new Texture2D(sz, sz, TextureFormat.RGBA32, true);
            t.wrapMode = TextureWrapMode.Repeat;
            Color b = HexColor(baseHex), tr = HexColor(trimHex);
            Color32[] px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                float vg = Mathf.Lerp(0.55f, 1.12f, y / (float)sz);
                for (int x = 0; x < sz; x++)
                {
                    float pleat = 0.74f + 0.26f * Mathf.Sin(x / (float)sz * Mathf.PI * 24f);
                    float weave = Mathf.PerlinNoise(x * 0.14f, y * 0.14f) * 0.14f;
                    Color col = b * vg * (pleat + weave);
                    if ((y >= 26 && y <= 31) || (y >= 10 && y <= 14)) col = tr;
                    int mx = Mathf.Abs((x % 32) - 16), my = Mathf.Abs(y - 20);
                    if (mx + my <= 6 && mx + my >= 4) col = tr;
                    col.a = 1f;
                    px[y * sz + x] = ToC32(col);
                }
            }
            t.SetPixels32(px); t.Apply(true, false);
            _texCache[key] = t;
            return t;
        }

        public static Texture2D GetPlagueSkinTexture(int baseHex)
        {
            string key = $"plague|{baseHex}";
            if (_texCache.TryGetValue(key, out Texture2D t) && t != null) return t;
            int sz = 256;
            t = new Texture2D(sz, sz, TextureFormat.RGBA32, true);
            t.wrapMode = TextureWrapMode.Repeat;
            Color b = HexColor(baseHex);
            Color blotch = new Color(0.28f, 0.34f, 0.22f);
            Color vein = new Color(0.32f, 0.12f, 0.22f);
            Color pustule = new Color(0.76f, 0.80f, 0.36f);
            Color32[] px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float n = Mathf.PerlinNoise(x * 0.06f, y * 0.06f);
                    Color col = Color.Lerp(blotch, b * 1.15f, n);
                    float vn = Mathf.Abs(Mathf.PerlinNoise(x * 0.10f + 5f, y * 0.10f + 2f) - 0.5f);
                    if (vn < 0.025f) col = Color.Lerp(col, vein, 0.72f);
                    float ps = Mathf.PerlinNoise(x * 0.22f + 13f, y * 0.22f + 7f);
                    if (ps > 0.82f) col = Color.Lerp(col, pustule, 0.65f);
                    col.a = 1f;
                    px[y * sz + x] = ToC32(col);
                }
            }
            t.SetPixels32(px); t.Apply(true, false);
            _texCache[key] = t;
            return t;
        }

        public static Texture2D GetBatWingTexture()
        {
            string key = "bat_wing";
            if (_texCache.TryGetValue(key, out Texture2D t) && t != null) return t;
            int sz = 256;
            t = new Texture2D(sz, sz, TextureFormat.RGBA32, true);
            t.wrapMode = TextureWrapMode.Repeat;
            Color b = new Color(0.32f, 0.14f, 0.20f);
            Color vein = new Color(0.18f, 0.06f, 0.10f);
            Color32[] px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float n = Mathf.PerlinNoise(x * 0.08f, y * 0.08f);
                    float vn = Mathf.Abs(Mathf.PerlinNoise(x * 0.05f + 7f, y * 0.14f) - 0.5f);
                    Color col = b * (0.85f + n * 0.35f);
                    if (vn < 0.028f) col = Color.Lerp(col, vein, 0.75f);
                    col.a = 1f;
                    px[y * sz + x] = ToC32(col);
                }
            }
            t.SetPixels32(px); t.Apply(true, false);
            _texCache[key] = t;
            return t;
        }

        public static Texture2D GetWoodBarrelTexture()
        {
            string key = "wood_barrel";
            if (_texCache.TryGetValue(key, out Texture2D t) && t != null) return t;
            int sz = 256;
            t = new Texture2D(sz, sz, TextureFormat.RGBA32, true);
            t.wrapMode = TextureWrapMode.Repeat;
            Color woodA = new Color(0.46f, 0.30f, 0.18f);
            Color woodB = new Color(0.32f, 0.20f, 0.12f);
            Color iron = new Color(0.28f, 0.28f, 0.32f);
            Color32[] px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    int plank = x % 32;
                    float grain = Mathf.PerlinNoise(x * 0.32f, y * 0.04f);
                    Color col = Color.Lerp(woodB, woodA, grain);
                    if (plank <= 1) col *= 0.48f;
                    if ((y > 28 && y < 44) || (y > sz - 45 && y < sz - 29))
                    {
                        col = iron * (0.85f + grain * 0.3f);
                        if ((x % 32) > 13 && (x % 32) < 19 && (y == 36 || y == sz - 37)) col *= 1.38f;
                    }
                    col.a = 1f;
                    px[y * sz + x] = ToC32(col);
                }
            }
            t.SetPixels32(px); t.Apply(true, false);
            _texCache[key] = t;
            return t;
        }

        public static Texture2D GetButcherApronTexture()
        {
            string key = "butcher_apron";
            if (_texCache.TryGetValue(key, out Texture2D t) && t != null) return t;
            int sz = 256;
            t = new Texture2D(sz, sz, TextureFormat.RGBA32, true);
            t.wrapMode = TextureWrapMode.Repeat;
            Color canvas = new Color(0.80f, 0.75f, 0.68f);
            Color blood1 = new Color(0.54f, 0.06f, 0.08f);
            Color blood2 = new Color(0.32f, 0.03f, 0.05f);
            Color32[] px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                float stain = Mathf.Lerp(0.62f, 1.0f, y / (float)sz);
                for (int x = 0; x < sz; x++)
                {
                    float w = (((x % 6) == 0) ? 0.06f : 0f) + (((y % 6) == 0) ? -0.06f : 0f);
                    Color col = canvas * (stain + w);
                    float sp = Mathf.PerlinNoise(x * 0.05f + 2f, y * 0.035f + 7f);
                    if (sp > 0.56f && y < sz * 0.85f) col = Color.Lerp(col, sp > 0.72f ? blood2 : blood1, 0.82f);
                    col.a = 1f;
                    px[y * sz + x] = ToC32(col);
                }
            }
            t.SetPixels32(px); t.Apply(true, false);
            _texCache[key] = t;
            return t;
        }

        public static Texture2D GetPriestVestmentTexture()
        {
            string key = "priest_vestment";
            if (_texCache.TryGetValue(key, out Texture2D t) && t != null) return t;
            int sz = 256;
            t = new Texture2D(sz, sz, TextureFormat.RGBA32, true);
            t.wrapMode = TextureWrapMode.Repeat;
            Color ivory = new Color(0.95f, 0.91f, 0.84f);
            Color red = new Color(0.66f, 0.08f, 0.12f);
            Color gold = new Color(0.92f, 0.74f, 0.28f);
            Color32[] px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float pleat = 0.82f + 0.18f * Mathf.Sin(x / (float)sz * Mathf.PI * 20f);
                    Color col = ivory * pleat;
                    if (x > 106 && x < 150) col = red * (0.9f + pleat * 0.1f);
                    if (Mathf.Abs(x - 105) <= 2 || Mathf.Abs(x - 151) <= 2) col = gold;
                    if ((y > 16 && y < 28) || (y > 32 && y < 38)) col = gold;
                    int cy = y % 48;
                    if (x > 116 && x < 140 && (Mathf.Abs(x - 128) <= 2 || Mathf.Abs(cy - 24) <= 2) && cy > 12 && cy < 36) col = gold;
                    col.a = 1f;
                    px[y * sz + x] = ToC32(col);
                }
            }
            t.SetPixels32(px); t.Apply(true, false);
            _texCache[key] = t;
            return t;
        }

        public static Texture2D GetMotherGownTexture()
        {
            string key = "mother_gown";
            if (_texCache.TryGetValue(key, out Texture2D t) && t != null) return t;
            int sz = 256;
            t = new Texture2D(sz, sz, TextureFormat.RGBA32, true);
            t.wrapMode = TextureWrapMode.Repeat;
            Color top = new Color(0.42f, 0.08f, 0.16f);
            Color bot = new Color(0.14f, 0.03f, 0.07f);
            Color gold = new Color(0.86f, 0.66f, 0.30f);
            Color32[] px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                Color baseC = Color.Lerp(bot, top, y / (float)sz);
                for (int x = 0; x < sz; x++)
                {
                    float pleat = 0.72f + 0.28f * Mathf.Sin(x / (float)sz * Mathf.PI * 22f);
                    Color col = baseC * pleat;
                    float scallop = Mathf.Abs(Mathf.Sin(x / (float)sz * Mathf.PI * 16f));
                    if (y > 38 && y < 44) col = gold;
                    if (Mathf.Abs(y - (18f + scallop * 16f)) <= 2f) col = gold;
                    col.a = 1f;
                    px[y * sz + x] = ToC32(col);
                }
            }
            t.SetPixels32(px); t.Apply(true, false);
            _texCache[key] = t;
            return t;
        }

        public static Texture2D GetBlobShadowTexture()
        {
            string key = "blob_shadow_tex";
            if (_texCache.TryGetValue(key, out Texture2D t) && t != null) return t;
            int sz = 64;
            t = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            t.wrapMode = TextureWrapMode.Clamp;
            Color32[] px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float dx = (x / (float)(sz - 1) - 0.5f) * 2f;
                    float dy = (y / (float)(sz - 1) - 0.5f) * 2f;
                    float r = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy));
                    float a = Mathf.Pow(1f - r, 2.2f);
                    px[y * sz + x] = new Color32(0, 0, 0, (byte)Mathf.Clamp(Mathf.RoundToInt(a * 255f), 0, 255));
                }
            }
            t.SetPixels32(px); t.Apply(false, false);
            _texCache[key] = t;
            return t;
        }

        public static Material GetBlobShadowMaterial()
        {
            string key = "blob_shadow_mat";
            if (_cache.TryGetValue(key, out Material m) && m != null) return m;
            Shader sh = GetShader("Sprites/Default");
            if (sh == null) sh = GetShader("Particles/Alpha Blended");
            m = new Material(sh);
            m.mainTexture = GetBlobShadowTexture();
            m.color = new Color(0.02f, 0.01f, 0.04f, 0.58f);
            _cache[key] = m;
            return m;
        }

        public static Material FromShader(string resourcePath)
        {
            Shader sh = GetResourceShader(resourcePath);
            if (sh == null) sh = GetShader("Particles/Additive");
            return new Material(sh);
        }
    }
}
