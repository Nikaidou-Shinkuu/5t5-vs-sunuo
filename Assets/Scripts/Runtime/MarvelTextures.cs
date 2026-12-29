// Procedural 512x512 cel-shaded face/mask textures & 256x256 diner floor for the Marvel Crossover Easter Egg.
using System.Collections.Generic;
using UnityEngine;

namespace WarGod.Runtime
{
    public static class MarvelTextures
    {
        private static readonly Dictionary<string, Texture2D> _cache = new Dictionary<string, Texture2D>();

        private static float Smoothstep(float a, float b, float x)
        {
            float t = Mathf.Clamp01((x - a) / (b - a));
            return t * t * (3f - 2f * t);
        }

        private static Color Blend(Color dst, Color src, float alpha)
        {
            return Color.Lerp(dst, src, Mathf.Clamp01(alpha));
        }

        public static Texture2D FatSpideyMask()
        {
            const string key = "marvel_spidey_mask";
            if (_cache.TryGetValue(key, out Texture2D cached) && cached != null) return cached;

            const int sz = 512;
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            Color[] px = new Color[sz * sz];

            Color red = new Color(0.84f, 0.11f, 0.14f);
            Color darkRed = new Color(0.58f, 0.06f, 0.08f);
            Color web = new Color(0.08f, 0.08f, 0.10f);
            Color lensWhite = new Color(0.98f, 0.99f, 1.0f);

            for (int y = 0; y < sz; y++)
            {
                float v = y / (float)(sz - 1);
                for (int x = 0; x < sz; x++)
                {
                    float u = x / (float)(sz - 1) - 0.5f;
                    float r = Mathf.Sqrt(u * u + (v - 0.44f) * (v - 0.44f));
                    Color c = Blend(red, darkRed, Smoothstep(0.28f, 0.52f, Mathf.Abs(u)) * 0.5f);

                    // Radial Spider-Man web lines
                    float ang = Mathf.Atan2(v - 0.44f, u);
                    float spoke = Mathf.Abs(Mathf.Sin(ang * 6f));
                    if (spoke < 0.055f) c = Blend(c, web, 1f - Smoothstep(0.02f, 0.055f, spoke));
                    float ring = Mathf.Abs(Mathf.Sin(r * 46f));
                    if (ring < 0.11f && r > 0.04f) c = Blend(c, web, 1f - Smoothstep(0.04f, 0.11f, ring));

                    // Iconic slanted large white Spider-Man eye lenses with thick black frame
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float du = (u - s * 0.175f) * s;
                        float dv = v - 0.56f;
                        // Tilted upward outward
                        float rx = du * 0.94f + dv * 0.34f;
                        float ry = -du * 0.34f + dv * 0.94f;
                        float ed = Mathf.Sqrt((rx / 0.13f) * (rx / 0.13f) + (ry / 0.088f) * (ry / 0.088f));
                        if (ed < 1.18f)
                        {
                            c = Blend(c, web, 1f - Smoothstep(1.06f, 1.18f, ed));
                            if (ed < 0.86f)
                                c = Blend(c, lensWhite, 1f - Smoothstep(0.76f, 0.86f, ed));
                        }
                    }

                    px[y * sz + x] = c;
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            _cache[key] = tex;
            return tex;
        }

        public static Texture2D ClownFace()
        {
            const string key = "marvel_clown_face";
            if (_cache.TryGetValue(key, out Texture2D cached) && cached != null) return cached;

            const int sz = 512;
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            Color[] px = new Color[sz * sz];

            Color paintWhite = new Color(0.97f, 0.96f, 0.94f);
            Color shade = new Color(0.84f, 0.82f, 0.86f);
            Color blue = new Color(0.14f, 0.36f, 0.88f);
            Color red = new Color(0.92f, 0.12f, 0.18f);
            Color ink = new Color(0.08f, 0.07f, 0.10f);

            for (int y = 0; y < sz; y++)
            {
                float v = y / (float)(sz - 1);
                for (int x = 0; x < sz; x++)
                {
                    float u = x / (float)(sz - 1) - 0.5f;
                    Color c = Blend(paintWhite, shade, Smoothstep(0.28f, 0.50f, Mathf.Abs(u)) * 0.45f);

                    // Classic painted blue eye diamonds/triangles + comical eyebrows
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float ex = s * 0.165f;
                        float du = u - ex;
                        if (Mathf.Abs(du) < 0.09f && v > 0.44f && v < 0.72f)
                        {
                            float w = (1f - Mathf.Abs(v - 0.58f) / 0.14f) * 0.068f;
                            if (Mathf.Abs(du) < w) c = Blend(c, blue, 0.92f);
                        }
                        float ed = Mathf.Sqrt((du / 0.060f) * (du / 0.060f) + ((v - 0.56f) / 0.048f) * ((v - 0.56f) / 0.048f));
                        c = Blend(c, ink, 1f - Smoothstep(0.75f, 0.98f, ed));
                        // Rosy pink clown cheeks
                        float cd = Mathf.Sqrt(((u - s * 0.25f) / 0.085f) * ((u - s * 0.25f) / 0.085f) + ((v - 0.40f) / 0.075f) * ((v - 0.40f) / 0.075f));
                        c = Blend(c, new Color(1f, 0.42f, 0.48f), (1f - Smoothstep(0.3f, 1.0f, cd)) * 0.70f);
                        // High arched happy brows
                        float browY = 0.74f - Mathf.Abs(du) * 1.1f;
                        if (Mathf.Abs(du) < 0.08f)
                            c = Blend(c, ink, 1f - Smoothstep(0.012f, 0.022f, Mathf.Abs(v - browY)));
                    }

                    // Big exaggerated red clown grin
                    float smileY = 0.26f + (u * u) * 1.45f;
                    float mouthDist = Mathf.Abs(v - smileY);
                    if (Mathf.Abs(u) < 0.26f)
                        c = Blend(c, red, 1f - Smoothstep(0.042f, 0.056f, mouthDist));
                    if (Mathf.Abs(u) < 0.21f && Mathf.Abs(v - smileY) < 0.018f)
                        c = Blend(c, Color.white, 0.92f);

                    px[y * sz + x] = c;
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            _cache[key] = tex;
            return tex;
        }

        public static Texture2D DogGuardFace()
        {
            const string key = "marvel_dog_face";
            if (_cache.TryGetValue(key, out Texture2D cached) && cached != null) return cached;

            const int sz = 512;
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            Color[] px = new Color[sz * sz];

            Color fur = new Color(0.76f, 0.56f, 0.34f);
            Color cream = new Color(0.92f, 0.84f, 0.68f);
            Color ink = new Color(0.10f, 0.08f, 0.08f);

            for (int y = 0; y < sz; y++)
            {
                float v = y / (float)(sz - 1);
                for (int x = 0; x < sz; x++)
                {
                    float u = x / (float)(sz - 1) - 0.5f;
                    Color c = Blend(fur, cream, (1f - Smoothstep(0.12f, 0.42f, Mathf.Abs(u))) * (1f - Smoothstep(0.45f, 0.72f, v)));
                    // Determined guard eyes
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float du = u - s * 0.16f;
                        float ed = Mathf.Sqrt((du / 0.070f) * (du / 0.070f) + ((v - 0.56f) / 0.052f) * ((v - 0.56f) / 0.052f));
                        if (ed < 1.15f)
                        {
                            c = Blend(c, Color.white, 1f - Smoothstep(0.95f, 1.15f, ed));
                            if (ed < 0.58f) c = Blend(c, ink, 1f - Smoothstep(0.48f, 0.58f, ed));
                        }
                        // Stern guard eyebrows
                        float by = 0.66f + du * s * -0.35f;
                        if (Mathf.Abs(du) < 0.085f)
                            c = Blend(c, ink, 1f - Smoothstep(0.015f, 0.025f, Mathf.Abs(v - by)));
                    }
                    px[y * sz + x] = c;
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            _cache[key] = tex;
            return tex;
        }

        public static Texture2D NarratorFace()
        {
            const string key = "marvel_narrator_face";
            if (_cache.TryGetValue(key, out Texture2D cached) && cached != null) return cached;

            const int sz = 512;
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            Color[] px = new Color[sz * sz];

            Color skin = new Color(0.92f, 0.78f, 0.68f);
            Color shade = new Color(0.76f, 0.58f, 0.48f);
            Color ink = new Color(0.08f, 0.08f, 0.10f);

            for (int y = 0; y < sz; y++)
            {
                float v = y / (float)(sz - 1);
                for (int x = 0; x < sz; x++)
                {
                    float u = x / (float)(sz - 1) - 0.5f;
                    Color c = Blend(skin, shade, Smoothstep(0.26f, 0.50f, Mathf.Abs(u)) * 0.48f);
                    // Subtle glossy bald forehead sheen highlight
                    float sheen = Mathf.Sqrt((u / 0.14f) * (u / 0.14f) + ((v - 0.80f) / 0.08f) * ((v - 0.80f) / 0.08f));
                    c = Blend(c, Color.white, (1f - Smoothstep(0.2f, 1.0f, sheen)) * 0.30f);

                    for (int s = -1; s <= 1; s += 2)
                    {
                        float du = u - s * 0.155f;
                        float ed = Mathf.Sqrt((du / 0.068f) * (du / 0.068f) + ((v - 0.54f) / 0.036f) * ((v - 0.54f) / 0.036f));
                        if (ed < 1.15f)
                        {
                            c = Blend(c, Color.white, 1f - Smoothstep(0.95f, 1.15f, ed));
                            if (ed < 0.56f) c = Blend(c, ink, 1f - Smoothstep(0.45f, 0.56f, ed));
                        }
                        // Thick serious military brows
                        float by = 0.625f + du * s * -0.25f;
                        if (Mathf.Abs(du) < 0.095f)
                            c = Blend(c, ink, 1f - Smoothstep(0.018f, 0.028f, Mathf.Abs(v - by)));
                    }
                    // Determined shout mouth
                    if (Mathf.Abs(u) < 0.10f && Mathf.Abs(v - 0.28f) < 0.024f)
                        c = Blend(c, new Color(0.42f, 0.14f, 0.16f), 0.92f);

                    px[y * sz + x] = c;
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            _cache[key] = tex;
            return tex;
        }

        public static Texture2D RaccoonFace()
        {
            const string key = "marvel_raccoon_face";
            if (_cache.TryGetValue(key, out Texture2D cached) && cached != null) return cached;

            const int sz = 256;
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            Color[] px = new Color[sz * sz];

            Color mask = new Color(0.14f, 0.12f, 0.12f);
            Color fur = new Color(0.60f, 0.56f, 0.52f);

            for (int y = 0; y < sz; y++)
            {
                float v = y / (float)(sz - 1);
                for (int x = 0; x < sz; x++)
                {
                    float u = x / (float)(sz - 1) - 0.5f;
                    Color c = (v > 0.30f && v < 0.72f) ? mask : fur;
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float d = Mathf.Sqrt(((u - s * 0.22f) / 0.13f) * ((u - s * 0.22f) / 0.13f) + ((v - 0.52f) / 0.14f) * ((v - 0.52f) / 0.14f));
                        if (d < 1f) c = Color.white;
                        if (d < 0.52f) c = Color.black;
                    }
                    px[y * sz + x] = c;
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            _cache[key] = tex;
            return tex;
        }

        public static Texture2D CheckeredDinerFloor()
        {
            const string key = "marvel_diner_floor";
            if (_cache.TryGetValue(key, out Texture2D cached) && cached != null) return cached;

            const int sz = 256;
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Bilinear;
            Color[] px = new Color[sz * sz];
            Color a = new Color(0.95f, 0.90f, 0.80f);
            Color b = new Color(0.76f, 0.18f, 0.16f);
            for (int y = 0; y < sz; y++)
            {
                int cy = (y / 32) % 2;
                for (int x = 0; x < sz; x++)
                {
                    int cx = (x / 32) % 2;
                    px[y * sz + x] = ((cx ^ cy) == 0) ? a : b;
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            _cache[key] = tex;
            return tex;
        }
    }
}
