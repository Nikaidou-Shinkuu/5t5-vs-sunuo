// Procedural 1024x1024 cel-shaded face/mask textures & 512x512 diner floor for the Marvel Crossover Easter Egg.
using System.Collections.Generic;
using UnityEngine;

namespace WarGod.Runtime
{
    public static class MarvelTextures
    {
        public static bool AllowPrebakedLoad = true;
        private static readonly Dictionary<string, Texture2D> _cache = new Dictionary<string, Texture2D>();

        public static void ClearCache()
        {
            _cache.Clear();
        }

        private static Texture2D TryGetCachedOrBaked(string key)
        {
            if (_cache.TryGetValue(key, out Texture2D cached) && cached != null) return cached;
            if (AllowPrebakedLoad)
            {
                Texture2D baked = Resources.Load<Texture2D>("Textures/BakedFaces/" + key);
                if (baked != null)
                {
                    _cache[key] = baked;
                    return baked;
                }
            }
            return null;
        }

        private static float Smoothstep(float a, float b, float x)
        {
            float t = Mathf.Clamp01((x - a) / (b - a));
            return t * t * (3f - 2f * t);
        }

        private static Color Blend(Color dst, Color src, float alpha)
        {
            return Color.Lerp(dst, src, Mathf.Clamp01(alpha));
        }

        private static Color32 ToC32(Color c)
        {
            return new Color32(
                (byte)Mathf.Clamp(Mathf.RoundToInt(c.r * 255f), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt(c.g * 255f), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt(c.b * 255f), 0, 255),
                255);
        }

        public static Texture2D FatSpideyMask()
        {
            const string key = "marvel_spidey_mask";
            Texture2D pre = TryGetCachedOrBaked(key);
            if (pre != null) return pre;

            const int sz = 1024;
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, true);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            tex.anisoLevel = 4;
            Color32[] px = new Color32[sz * sz];

            Color red = new Color(0.86f, 0.11f, 0.15f);
            Color darkRed = new Color(0.56f, 0.05f, 0.08f);
            Color hexHi = new Color(0.95f, 0.22f, 0.24f);
            Color web = new Color(0.06f, 0.06f, 0.09f);
            Color webRim = new Color(0.24f, 0.22f, 0.26f);
            Color lensWhite = new Color(0.98f, 0.99f, 1.0f);
            Color lensShade = new Color(0.82f, 0.89f, 0.96f);

            float invSz = 1f / (sz - 1);
            for (int y = 0; y < sz; y++)
            {
                float v = y * invSz;
                int rowOff = y * sz;
                for (int x = 0; x < sz; x++)
                {
                    float u = x * invSz - 0.5f;
                    float r = Mathf.Sqrt(u * u + (v - 0.44f) * (v - 0.44f));
                    Color c = Blend(red, darkRed, Smoothstep(0.28f, 0.52f, Mathf.Abs(u)) * 0.52f);

                    // Superhero fabric micro-honeycomb weave pattern
                    float hx = Mathf.Sin(u * 220f) * Mathf.Sin(v * 220f);
                    if (hx > 0.25f) c = Blend(c, hexHi, 0.14f);
                    else if (hx < -0.25f) c = Blend(c, darkRed, 0.14f);

                    // Radial Spider-Man web lines with subtle raised highlight bevel
                    float ang = Mathf.Atan2(v - 0.44f, u);
                    float spoke = Mathf.Abs(Mathf.Sin(ang * 6f));
                    if (spoke < 0.068f)
                    {
                        c = Blend(c, webRim, (1f - Smoothstep(0.048f, 0.068f, spoke)) * 0.45f);
                        if (spoke < 0.050f) c = Blend(c, web, 1f - Smoothstep(0.022f, 0.050f, spoke));
                    }
                    float ring = Mathf.Abs(Mathf.Sin(r * 46f));
                    if (ring < 0.13f && r > 0.04f)
                    {
                        c = Blend(c, webRim, (1f - Smoothstep(0.095f, 0.13f, ring)) * 0.40f);
                        if (ring < 0.10f) c = Blend(c, web, 1f - Smoothstep(0.038f, 0.10f, ring));
                    }

                    // Iconic slanted large white Spider-Man eye lenses with reflective cel shading & crisp black frame
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float du = (u - s * 0.175f) * s;
                        float dv = v - 0.56f;
                        float rx = du * 0.94f + dv * 0.34f;
                        float ry = -du * 0.34f + dv * 0.94f;
                        float ed = Mathf.Sqrt((rx / 0.132f) * (rx / 0.132f) + (ry / 0.088f) * (ry / 0.088f));
                        if (ed < 1.18f)
                        {
                            c = Blend(c, web, 1f - Smoothstep(1.08f, 1.18f, ed));
                            if (ed < 0.87f)
                            {
                                Color lc = Color.Lerp(lensWhite, lensShade, Smoothstep(-0.04f, 0.06f, ry) * 0.55f);
                                // Diagonal specular gleam across mask lens
                                if (Mathf.Abs(rx - ry * 0.8f - 0.025f) < 0.014f) lc = Color.white;
                                c = Blend(c, lc, 1f - Smoothstep(0.78f, 0.87f, ed));
                            }
                        }
                    }

                    px[rowOff + x] = ToC32(c);
                }
            }
            tex.SetPixels32(px);
            tex.Apply(true, false);
            _cache[key] = tex;
            return tex;
        }

        public static Texture2D ClownFace()
        {
            const string key = "marvel_clown_face";
            Texture2D pre = TryGetCachedOrBaked(key);
            if (pre != null) return pre;

            const int sz = 1024;
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, true);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            tex.anisoLevel = 4;
            Color32[] px = new Color32[sz * sz];

            Color paintWhite = new Color(0.97f, 0.96f, 0.94f);
            Color shade = new Color(0.84f, 0.82f, 0.87f);
            Color blue = new Color(0.14f, 0.36f, 0.90f);
            Color red = new Color(0.92f, 0.11f, 0.18f);
            Color ink = new Color(0.07f, 0.06f, 0.09f);

            float invSz = 1f / (sz - 1);
            for (int y = 0; y < sz; y++)
            {
                float v = y * invSz;
                int rowOff = y * sz;
                for (int x = 0; x < sz; x++)
                {
                    float u = x * invSz - 0.5f;
                    Color c = Blend(paintWhite, shade, Smoothstep(0.28f, 0.50f, Mathf.Abs(u)) * 0.45f);

                    for (int s = -1; s <= 1; s += 2)
                    {
                        float ex = s * 0.165f;
                        float du = u - ex;
                        if (Mathf.Abs(du) < 0.09f && v > 0.44f && v < 0.72f)
                        {
                            float w = (1f - Mathf.Abs(v - 0.58f) / 0.14f) * 0.068f;
                            if (Mathf.Abs(du) < w) c = Blend(c, blue, 0.94f);
                        }
                        float ed = Mathf.Sqrt((du / 0.060f) * (du / 0.060f) + ((v - 0.56f) / 0.048f) * ((v - 0.56f) / 0.048f));
                        c = Blend(c, ink, 1f - Smoothstep(0.76f, 0.98f, ed));
                        // Crisp anime eye catchlight
                        float hl = Mathf.Sqrt(((du + 0.018f) / 0.014f) * ((du + 0.018f) / 0.014f) + ((v - 0.576f) / 0.014f) * ((v - 0.576f) / 0.014f));
                        c = Blend(c, Color.white, 1f - Smoothstep(0.55f, 0.95f, hl));
                        float cd = Mathf.Sqrt(((u - s * 0.25f) / 0.085f) * ((u - s * 0.25f) / 0.085f) + ((v - 0.40f) / 0.075f) * ((v - 0.40f) / 0.075f));
                        c = Blend(c, new Color(1f, 0.42f, 0.48f), (1f - Smoothstep(0.3f, 1.0f, cd)) * 0.72f);
                        float browY = 0.74f - Mathf.Abs(du) * 1.1f;
                        if (Mathf.Abs(du) < 0.08f)
                            c = Blend(c, ink, 1f - Smoothstep(0.011f, 0.020f, Mathf.Abs(v - browY)));
                    }

                    float smileY = 0.26f + (u * u) * 1.45f;
                    float mouthDist = Mathf.Abs(v - smileY);
                    if (Mathf.Abs(u) < 0.26f)
                        c = Blend(c, red, 1f - Smoothstep(0.042f, 0.055f, mouthDist));
                    if (Mathf.Abs(u) < 0.21f && Mathf.Abs(v - smileY) < 0.018f)
                        c = Blend(c, Color.white, 0.94f);

                    px[rowOff + x] = ToC32(c);
                }
            }
            tex.SetPixels32(px);
            tex.Apply(true, false);
            _cache[key] = tex;
            return tex;
        }

        public static Texture2D DogGuardFace()
        {
            const string key = "marvel_dog_face";
            Texture2D pre = TryGetCachedOrBaked(key);
            if (pre != null) return pre;

            const int sz = 1024;
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, true);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            tex.anisoLevel = 4;
            Color32[] px = new Color32[sz * sz];

            Color fur = new Color(0.76f, 0.56f, 0.34f);
            Color cream = new Color(0.92f, 0.84f, 0.68f);
            Color ink = new Color(0.09f, 0.07f, 0.07f);

            float invSz = 1f / (sz - 1);
            for (int y = 0; y < sz; y++)
            {
                float v = y * invSz;
                int rowOff = y * sz;
                for (int x = 0; x < sz; x++)
                {
                    float u = x * invSz - 0.5f;
                    Color c = Blend(fur, cream, (1f - Smoothstep(0.12f, 0.42f, Mathf.Abs(u))) * (1f - Smoothstep(0.45f, 0.72f, v)));
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float du = u - s * 0.16f;
                        float ed = Mathf.Sqrt((du / 0.070f) * (du / 0.070f) + ((v - 0.56f) / 0.052f) * ((v - 0.56f) / 0.052f));
                        if (ed < 1.15f)
                        {
                            c = Blend(c, Color.white, 1f - Smoothstep(0.96f, 1.15f, ed));
                            if (ed < 0.58f) c = Blend(c, ink, 1f - Smoothstep(0.48f, 0.58f, ed));
                            float hl = Mathf.Sqrt(((du + 0.015f) / 0.012f) * ((du + 0.015f) / 0.012f) + ((v - 0.575f) / 0.012f) * ((v - 0.575f) / 0.012f));
                            c = Blend(c, Color.white, 1f - Smoothstep(0.55f, 0.95f, hl));
                        }
                        float by = 0.66f + du * s * -0.35f;
                        if (Mathf.Abs(du) < 0.085f)
                            c = Blend(c, ink, 1f - Smoothstep(0.014f, 0.023f, Mathf.Abs(v - by)));
                    }
                    px[rowOff + x] = ToC32(c);
                }
            }
            tex.SetPixels32(px);
            tex.Apply(true, false);
            _cache[key] = tex;
            return tex;
        }

        public static Texture2D NarratorFace()
        {
            const string key = "marvel_narrator_face";
            Texture2D pre = TryGetCachedOrBaked(key);
            if (pre != null) return pre;

            const int sz = 1024;
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, true);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            tex.anisoLevel = 4;
            Color32[] px = new Color32[sz * sz];

            Color skin = new Color(0.92f, 0.78f, 0.68f);
            Color shade = new Color(0.76f, 0.58f, 0.48f);
            Color ink = new Color(0.07f, 0.07f, 0.09f);

            float invSz = 1f / (sz - 1);
            for (int y = 0; y < sz; y++)
            {
                float v = y * invSz;
                int rowOff = y * sz;
                for (int x = 0; x < sz; x++)
                {
                    float u = x * invSz - 0.5f;
                    Color c = Blend(skin, shade, Smoothstep(0.26f, 0.50f, Mathf.Abs(u)) * 0.48f);
                    float sheen = Mathf.Sqrt((u / 0.14f) * (u / 0.14f) + ((v - 0.80f) / 0.08f) * ((v - 0.80f) / 0.08f));
                    c = Blend(c, Color.white, (1f - Smoothstep(0.2f, 1.0f, sheen)) * 0.34f);

                    for (int s = -1; s <= 1; s += 2)
                    {
                        float du = u - s * 0.155f;
                        float ed = Mathf.Sqrt((du / 0.068f) * (du / 0.068f) + ((v - 0.54f) / 0.036f) * ((v - 0.54f) / 0.036f));
                        if (ed < 1.15f)
                        {
                            c = Blend(c, Color.white, 1f - Smoothstep(0.96f, 1.15f, ed));
                            if (ed < 0.56f) c = Blend(c, ink, 1f - Smoothstep(0.45f, 0.56f, ed));
                        }
                        float by = 0.625f + du * s * -0.25f;
                        if (Mathf.Abs(du) < 0.095f)
                            c = Blend(c, ink, 1f - Smoothstep(0.016f, 0.026f, Mathf.Abs(v - by)));
                    }
                    if (Mathf.Abs(u) < 0.10f && Mathf.Abs(v - 0.28f) < 0.024f)
                        c = Blend(c, new Color(0.42f, 0.14f, 0.16f), 0.94f);

                    px[rowOff + x] = ToC32(c);
                }
            }
            tex.SetPixels32(px);
            tex.Apply(true, false);
            _cache[key] = tex;
            return tex;
        }

        public static Texture2D RaccoonFace()
        {
            const string key = "marvel_raccoon_face";
            Texture2D pre = TryGetCachedOrBaked(key);
            if (pre != null) return pre;

            const int sz = 512;
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, true);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            tex.anisoLevel = 4;
            Color32[] px = new Color32[sz * sz];

            Color mask = new Color(0.13f, 0.11f, 0.11f);
            Color fur = new Color(0.60f, 0.56f, 0.52f);

            float invSz = 1f / (sz - 1);
            for (int y = 0; y < sz; y++)
            {
                float v = y * invSz;
                int rowOff = y * sz;
                for (int x = 0; x < sz; x++)
                {
                    float u = x * invSz - 0.5f;
                    Color c = (v > 0.30f && v < 0.72f) ? mask : fur;
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float d = Mathf.Sqrt(((u - s * 0.22f) / 0.13f) * ((u - s * 0.22f) / 0.13f) + ((v - 0.52f) / 0.14f) * ((v - 0.52f) / 0.14f));
                        if (d < 1f) c = Color.white;
                        if (d < 0.52f) c = Color.black;
                    }
                    px[rowOff + x] = ToC32(c);
                }
            }
            tex.SetPixels32(px);
            tex.Apply(true, false);
            _cache[key] = tex;
            return tex;
        }

        public static Texture2D CheckeredDinerFloor()
        {
            const string key = "marvel_diner_floor";
            Texture2D pre = TryGetCachedOrBaked(key);
            if (pre != null) return pre;

            const int sz = 512;
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, true);
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Bilinear;
            tex.anisoLevel = 4;
            Color32[] px = new Color32[sz * sz];
            Color a = new Color(0.95f, 0.90f, 0.80f);
            Color b = new Color(0.76f, 0.18f, 0.16f);
            Color grout = new Color(0.32f, 0.26f, 0.24f);
            for (int y = 0; y < sz; y++)
            {
                int cy = (y / 64) % 2;
                int gy = y % 64;
                int rowOff = y * sz;
                for (int x = 0; x < sz; x++)
                {
                    int cx = (x / 64) % 2;
                    int gx = x % 64;
                    Color c = ((cx ^ cy) == 0) ? a : b;
                    if (gx <= 1 || gy <= 1) c = Color.Lerp(c, grout, 0.45f);
                    px[rowOff + x] = ToC32(c);
                }
            }
            tex.SetPixels32(px);
            tex.Apply(true, false);
            _cache[key] = tex;
            return tex;
        }
    }
}
