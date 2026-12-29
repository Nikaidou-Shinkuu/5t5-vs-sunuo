// Crisp 1024x1024 anime-console cel-shaded face texture generator for all 15 human/cursed-vessel characters
// in the standalone Shinjuku Showdown 3D cast overhaul.
using System.Collections.Generic;
using UnityEngine;

namespace WarGod.Runtime
{
    public static class ShinjukuFaceTextures
    {
        public static bool AllowPrebakedLoad = true;
        private static readonly Dictionary<string, Texture2D> _cache = new Dictionary<string, Texture2D>();

        public static void ClearCache()
        {
            _cache.Clear();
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

        private static Texture2D BuildFace(
            string key,
            Color skinBase,
            Color skinShade,
            Color irisOuter,
            Color irisInner,
            Color lashColor,
            Color browColor,
            Color mouthColor,
            float eyeY = 0.54f,
            float eyeRx = 0.088f,
            float eyeRy = 0.046f,
            float browTilt = -0.10f,
            bool smile = false,
            bool stern = true,
            bool darkCircles = false,
            bool stubble = false,
            bool sukunaFourEyes = false,
            bool yujoStitches = false,
            bool yujiScars = false,
            bool makiBurn = false,
            bool chosoNoseBar = false,
            bool todoLeftScar = false,
            bool kashimoMarks = false,
            bool leftEyepatch = false)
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

            const int sz = 1024;
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, true);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            tex.anisoLevel = 4;
            Color32[] px = new Color32[sz * sz];

            Color sclera = new Color(0.98f, 0.99f, 1.0f);
            Color scleraShade = new Color(0.84f, 0.87f, 0.94f);
            Color ink = new Color(0.06f, 0.05f, 0.09f);
            Color scarCol = new Color(0.56f, 0.22f, 0.21f);
            Color burnCol = new Color(0.66f, 0.34f, 0.28f);
            Color chosoCrimson = new Color(0.76f, 0.09f, 0.15f);
            Color underEye = Color.Lerp(skinShade, new Color(0.28f, 0.21f, 0.32f), 0.46f);
            Color blushCol = Color.Lerp(skinBase, new Color(0.96f, 0.58f, 0.58f), 0.22f);
            Color lipShine = Color.Lerp(skinBase, Color.white, 0.36f);

            float invSz = 1f / (sz - 1);

            for (int y = 0; y < sz; y++)
            {
                float v = y * invSz;
                int rowOff = y * sz;
                for (int x = 0; x < sz; x++)
                {
                    float u = x * invSz - 0.5f;
                    Color c = skinBase;

                    // Cel-shaded anime jaw / temple / brow subtle contours
                    float edgeShade = Smoothstep(0.25f, 0.49f, Mathf.Abs(u));
                    float chinShade = 1f - Smoothstep(0.04f, 0.24f, v);
                    float browShadow = Smoothstep(eyeY + 0.01f, eyeY + 0.075f, v) * (1f - Smoothstep(eyeY + 0.075f, eyeY + 0.17f, v));
                    c = Blend(c, skinShade, Mathf.Clamp01(edgeShade * 0.44f + chinShade * 0.26f + browShadow * 0.15f));

                    // Subtle cheek warm blush
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float bu = (u - s * 0.20f) / 0.10f;
                        float bv = (v - 0.43f) / 0.055f;
                        float bd = bu * bu + bv * bv;
                        if (bd < 1f) c = Blend(c, blushCol, (1f - bd) * 0.22f);
                    }

                    // Crisp anime nose triangle side shadow + subtle highlight dot
                    if (v > 0.34f && v < 0.50f)
                    {
                        float noseTri = Mathf.Abs(u - (0.008f + (0.49f - v) * 0.045f)) / (0.007f + (0.50f - v) * 0.08f);
                        c = Blend(c, skinShade, (1f - Smoothstep(0.4f, 1.0f, noseTri)) * 0.42f);
                        float noseHi = Mathf.Sqrt(((u + 0.004f) / 0.010f) * ((u + 0.004f) / 0.010f) + ((v - 0.42f) / 0.032f) * ((v - 0.42f) / 0.032f));
                        if (noseHi < 1f) c = Blend(c, lipShine, (1f - noseHi) * 0.24f);
                    }
                    float nostril = Mathf.Sqrt((u / 0.024f) * (u / 0.024f) + ((v - 0.365f) / 0.009f) * ((v - 0.365f) / 0.009f));
                    c = Blend(c, skinShade, (1f - Smoothstep(0.55f, 1.0f, nostril)) * 0.62f);

                    // Facial stubble (Kusakabe)
                    if (stubble && v > 0.12f && v < 0.33f && Mathf.Abs(u) < 0.22f)
                    {
                        float hash = Mathf.Repeat(Mathf.Sin((x >> 1) * 12.9898f + (y >> 1) * 78.233f) * 43758.5453f, 1f);
                        if (hash > 0.72f) c = Blend(c, new Color(0.24f, 0.22f, 0.25f), 0.30f);
                    }

                    // Maki burn scars across left cheek/brow
                    if (makiBurn)
                    {
                        float b1 = Mathf.Sqrt(((u + 0.18f) / 0.16f) * ((u + 0.18f) / 0.16f) + ((v - 0.52f) / 0.11f) * ((v - 0.52f) / 0.11f));
                        float b2 = Mathf.Sqrt(((u - 0.19f) / 0.10f) * ((u - 0.19f) / 0.10f) + ((v - 0.42f) / 0.08f) * ((v - 0.42f) / 0.08f));
                        c = Blend(c, burnCol, (1f - Smoothstep(0.50f, 1.0f, b1)) * 0.55f);
                        c = Blend(c, burnCol, (1f - Smoothstep(0.50f, 1.0f, b2)) * 0.44f);
                    }

                    // Choso horizontal crimson blood bar across nose bridge
                    if (chosoNoseBar)
                    {
                        float dBar = Mathf.Abs(v - 0.43f);
                        if (Mathf.Abs(u) < 0.26f)
                        {
                            float taper = 1f - Smoothstep(0.21f, 0.26f, Mathf.Abs(u));
                            c = Blend(c, chosoCrimson, (1f - Smoothstep(0.017f, 0.025f, dBar)) * taper);
                        }
                    }

                    // Kashimo jagged lightning cheek marks
                    if (kashimoMarks)
                    {
                        for (int s = -1; s <= 1; s += 2)
                        {
                            float du = u - s * 0.245f;
                            float jag = Mathf.Sin(du * 48f) * 0.008f;
                            if (Mathf.Abs(du) < 0.078f)
                                c = Blend(c, ink, 1f - Smoothstep(0.006f, 0.012f, Mathf.Abs(v - (0.448f + jag))));
                        }
                    }

                    // Sukuna razor-sharp curved forehead, bridge & cheek black curse tattoos
                    if (sukunaFourEyes)
                    {
                        float curve = Mathf.Cos(u * 6.5f) * 0.056f;
                        if (Mathf.Abs(u) < 0.27f)
                        {
                            float endTaper = 1f - Smoothstep(0.22f, 0.27f, Mathf.Abs(u));
                            c = Blend(c, ink, (1f - Smoothstep(0.009f, 0.016f, Mathf.Abs(v - (0.76f + curve)))) * endTaper);
                            if (Mathf.Abs(u) < 0.21f)
                            {
                                float endTaper2 = 1f - Smoothstep(0.16f, 0.21f, Mathf.Abs(u));
                                c = Blend(c, ink, (1f - Smoothstep(0.007f, 0.013f, Mathf.Abs(v - (0.685f + curve * 0.85f)))) * endTaper2);
                            }
                        }
                        if (Mathf.Abs(u) < 0.15f)
                        {
                            float nbTaper = 1f - Smoothstep(0.11f, 0.15f, Mathf.Abs(u));
                            c = Blend(c, ink, (1f - Smoothstep(0.008f, 0.014f, Mathf.Abs(v - 0.428f))) * nbTaper);
                        }
                        for (int s = -1; s <= 1; s += 2)
                        {
                            float du = u - s * 0.255f;
                            if (Mathf.Abs(du) < 0.145f)
                            {
                                float arc = Mathf.Sin(du * 12.5f * s) * 0.034f;
                                float cTaper = 1f - Smoothstep(0.10f, 0.145f, Mathf.Abs(du));
                                c = Blend(c, ink, (1f - Smoothstep(0.009f, 0.015f, Mathf.Abs(v - (0.358f + arc)))) * cTaper);
                            }
                        }
                    }

                    // Dark tired under-eye shadows (Higuruma / Yuta / Choso)
                    if (darkCircles)
                    {
                        for (int s = -1; s <= 1; s += 2)
                        {
                            float du = (u - s * 0.155f) / (eyeRx * 1.06f);
                            float dv = (v - (eyeY - eyeRy * 0.96f)) / 0.024f;
                            float d = Mathf.Sqrt(du * du + dv * dv);
                            c = Blend(c, underEye, (1f - Smoothstep(0.42f, 1.0f, d)) * 0.68f);
                        }
                    }

                    // Main Anime Eyes (shaded sclera + striated multi-layer iris + pupil + dual star catchlights + calligraphy lash + eyelid fold)
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float ex = s * 0.155f;
                        float eu = (u - ex) / eyeRx;
                        float ev = (v - eyeY) / eyeRy;
                        float ed = Mathf.Sqrt(eu * eu + ev * ev);

                        // Eye sclera with crisp top lash shadow band
                        float scleraMask = 1f - Smoothstep(0.94f, 1.03f, ed);
                        if (scleraMask > 0.01f)
                        {
                            float topShadow = Smoothstep(0.32f, 0.85f, ev);
                            Color sc = Color.Lerp(sclera, scleraShade, topShadow * 0.72f);
                            c = Blend(c, sc, scleraMask);

                            // Multi-layer striated anime iris
                            float iru = (u - ex * 0.98f) / (eyeRx * 0.56f);
                            float irv = (v - (eyeY - 0.002f)) / (eyeRy * 0.90f);
                            float id = Mathf.Sqrt(iru * iru + irv * irv);
                            if (id < 1.06f)
                            {
                                float ang = Mathf.Atan2(irv, iru);
                                float fiber = 0.5f + 0.5f * Mathf.Sin(ang * 20f + id * 6f);
                                float rim = Smoothstep(0.76f, 0.96f, id);
                                Color iris = Color.Lerp(irisInner, irisOuter, Smoothstep(0.18f, 0.82f, id));
                                // Bright lower crescent bounce inside anime iris
                                float lowerGlow = Smoothstep(-0.15f, -0.78f, irv) * (1f - Smoothstep(0.75f, 0.95f, id));
                                iris = Color.Lerp(iris, Color.Lerp(irisInner, Color.white, 0.45f), lowerGlow * 0.58f + fiber * 0.14f);
                                // Dark upper lid shadow over top third of iris
                                iris = Color.Lerp(iris, irisOuter * 0.42f, Smoothstep(0.28f, 0.82f, irv) * 0.65f);
                                // Crisp limbal dark ring
                                iris = Color.Lerp(iris, ink, rim * 0.78f);
                                c = Blend(c, iris, (1f - Smoothstep(0.93f, 1.04f, id)) * scleraMask);
                            }

                            // Crisp anime pupil
                            float pd = Mathf.Sqrt((iru / 0.39f) * (iru / 0.39f) + (irv / 0.42f) * (irv / 0.42f));
                            c = Blend(c, ink, (1f - Smoothstep(0.78f, 1.0f, pd)) * scleraMask * 0.95f);

                            // Primary upper-left & secondary lower-right crisp anime catchlights
                            float h1 = Mathf.Sqrt(((iru + 0.31f) / 0.23f) * ((iru + 0.31f) / 0.23f) + ((irv - 0.33f) / 0.23f) * ((irv - 0.33f) / 0.23f));
                            float h2 = Mathf.Sqrt(((iru - 0.28f) / 0.13f) * ((iru - 0.28f) / 0.13f) + ((irv + 0.30f) / 0.13f) * ((irv + 0.30f) / 0.13f));
                            c = Blend(c, Color.white, (1f - Smoothstep(0.55f, 0.95f, h1)) * scleraMask);
                            c = Blend(c, Color.white, (1f - Smoothstep(0.55f, 0.95f, h2)) * scleraMask * 0.88f);
                        }

                        // Variable-thickness calligraphy upper eyelash with crisp outer wing flick
                        float clampedEu = Mathf.Clamp(eu, -1.05f, 1.05f);
                        float wingLift = (eu * s > 0.72f) ? ((eu * s - 0.72f) * 0.016f) : 0f;
                        float topArch = eyeY + eyeRy * Mathf.Cos(Mathf.Clamp(eu, -1f, 1f) * 1.14f) * 0.88f + wingLift;
                        float lashThick = 0.012f + (1f - Mathf.Abs(clampedEu) * 0.45f) * 0.005f;
                        if (Mathf.Abs(eu) < 1.18f)
                            c = Blend(c, lashColor, 1f - Smoothstep(lashThick * 0.52f, lashThick, Mathf.Abs(v - topArch)));

                        // Subtle anime double-eyelid crease line above upper lash
                        float creaseArch = topArch + 0.022f;
                        if (Mathf.Abs(eu) < 0.86f)
                            c = Blend(c, skinShade, (1f - Smoothstep(0.0025f, 0.0055f, Mathf.Abs(v - creaseArch))) * 0.75f);

                        // Delicate lower lash rim
                        float botArch = eyeY - eyeRy * Mathf.Cos(Mathf.Clamp(eu, -1f, 1f) * 1.05f) * 0.84f;
                        if (Mathf.Abs(eu) < 0.86f)
                            c = Blend(c, lashColor, (1f - Smoothstep(0.003f, 0.007f, Mathf.Abs(v - botArch))) * 0.78f);

                        // Expressive tapered eyebrows
                        float bu = (u - ex) / (eyeRx * 1.22f);
                        if (Mathf.Abs(bu) < 1.0f)
                        {
                            float bLine = eyeY + eyeRy * 1.88f + (bu * s) * browTilt * 0.056f - (bu * bu) * 0.008f;
                            float bThick = 0.012f * (1f - Mathf.Abs(bu) * 0.45f);
                            c = Blend(c, browColor, 1f - Smoothstep(bThick * 0.5f, bThick, Mathf.Abs(v - bLine)));
                        }

                        // Lower smaller Sukuna eyes with crisp crimson iris + specular dot!
                        if (sukunaFourEyes)
                        {
                            float lu = (u - s * 0.165f) / 0.060f;
                            float lv = (v - 0.452f) / 0.024f;
                            float ld = Mathf.Sqrt(lu * lu + lv * lv);
                            c = Blend(c, ink, 1f - Smoothstep(0.86f, 1.04f, ld));
                            float lid = Mathf.Sqrt((lu / 0.48f) * (lu / 0.48f) + (lv / 0.66f) * (lv / 0.66f));
                            c = Blend(c, irisOuter, 1f - Smoothstep(0.68f, 0.98f, lid));
                            float lhi = Mathf.Sqrt(((lu + 0.16f) / 0.16f) * ((lu + 0.16f) / 0.16f) + ((lv - 0.18f) / 0.22f) * ((lv - 0.18f) / 0.22f));
                            c = Blend(c, Color.white, (1f - Smoothstep(0.5f, 1.0f, lhi)) * 0.9f);
                        }
                    }

                    // Yuji Shinjuku face scars
                    if (yujiScars)
                    {
                        float dS1 = Mathf.Abs((v - 0.56f) - (u + 0.15f) * 0.9f);
                        if (u > -0.22f && u < -0.09f)
                            c = Blend(c, scarCol, 1f - Smoothstep(0.0045f, 0.0095f, dS1));
                        if (Mathf.Abs(u - 0.02f) < 0.09f)
                            c = Blend(c, scarCol, 1f - Smoothstep(0.0038f, 0.0085f, Mathf.Abs(v - 0.34f)));
                    }

                    // Todo iconic diagonal scar across left side of face
                    if (todoLeftScar)
                    {
                        float dT = Mathf.Abs((v - 0.53f) + (u + 0.17f) * 1.45f);
                        if (u > -0.28f && u < -0.06f)
                            c = Blend(c, scarCol, 1f - Smoothstep(0.007f, 0.014f, dT));
                    }

                    // Yujo Kenjaku forehead suture stitches (mirrors 3D stitches cleanly)
                    if (yujoStitches)
                    {
                        float sv = 0.78f + Mathf.Cos(u * 5.0f) * 0.014f;
                        if (Mathf.Abs(u) < 0.38f)
                            c = Blend(c, ink, 1f - Smoothstep(0.007f, 0.014f, Mathf.Abs(v - sv)));
                        if (Mathf.Abs(u) < 0.35f && Mathf.Abs(v - sv) < 0.048f)
                        {
                            float tick = Mathf.Repeat((u + 0.5f) * 14f, 1f);
                            if (tick < 0.15f) c = Blend(c, ink, 0.96f);
                        }
                    }

                    // Expressive Anime Mouth + subtle lower lip shadow & sheen
                    if (Mathf.Abs(u) < 0.14f)
                    {
                        float mCurve = smile ? (0.27f + u * u * 1.38f) : (stern ? (0.275f - u * u * 0.55f) : 0.27f);
                        float mW = (smile ? 0.0115f : 0.0082f) * (1f - Mathf.Abs(u) * 2.2f);
                        mW = Mathf.Max(0.0035f, mW);
                        c = Blend(c, mouthColor, 1f - Smoothstep(mW * 0.50f, mW, Mathf.Abs(v - mCurve)));
                        // Subtle lower lip shade directly beneath mouth center
                        if (Mathf.Abs(u) < 0.055f)
                            c = Blend(c, skinShade, (1f - Smoothstep(0.004f, 0.011f, Mathf.Abs(v - (mCurve - 0.022f)))) * 0.52f);
                    }

                    // Nobara Ch. 267 LEFT eye black eyepatch (Blender +X -> u_centered > 0!)
                    if (leftEyepatch)
                    {
                        float epu = (u - 0.165f) / 0.126f;
                        float epv = (v - eyeY) / 0.088f;
                        float epd = Mathf.Sqrt(epu * epu + epv * epv);
                        c = Blend(c, new Color(0.06f, 0.06f, 0.09f), 1f - Smoothstep(0.90f, 1.02f, epd));
                        // Subtle highlight edge rim on eyepatch leather
                        if (epd > 0.78f && epd < 0.92f)
                            c = Blend(c, new Color(0.22f, 0.22f, 0.28f), 0.45f);
                        float strapD = Mathf.Abs((v - eyeY) + (u - 0.165f) * 0.85f);
                        if (u > -0.08f)
                            c = Blend(c, new Color(0.06f, 0.06f, 0.09f), (1f - Smoothstep(0.013f, 0.021f, strapD)) * 0.94f);
                    }

                    px[rowOff + x] = ToC32(c);
                }
            }

            tex.SetPixels32(px);
            tex.Apply(true, false);
            _cache[key] = tex;
            return tex;
        }

        public static Texture2D Sukuna() => BuildFace("sukuna",
            new Color(0.92f, 0.80f, 0.73f), new Color(0.76f, 0.60f, 0.54f),
            new Color(0.88f, 0.08f, 0.16f), new Color(1.0f, 0.36f, 0.32f),
            new Color(0.07f, 0.05f, 0.09f), new Color(0.09f, 0.07f, 0.11f), new Color(0.28f, 0.10f, 0.12f),
            eyeY: 0.56f, browTilt: 0.42f, smile: true, stern: false, sukunaFourEyes: true);

        public static Texture2D Gojo() => BuildFace("gojo",
            new Color(0.96f, 0.88f, 0.84f), new Color(0.82f, 0.71f, 0.68f),
            new Color(0.14f, 0.64f, 1.0f), new Color(0.78f, 0.97f, 1.0f),
            new Color(0.97f, 0.98f, 1.0f), new Color(0.90f, 0.93f, 0.99f), new Color(0.45f, 0.26f, 0.26f),
            eyeY: 0.55f, eyeRx: 0.092f, eyeRy: 0.052f, browTilt: -0.10f, smile: true, stern: false);

        public static Texture2D Yujo() => BuildFace("yujo",
            new Color(0.95f, 0.89f, 0.88f), new Color(0.79f, 0.70f, 0.72f),
            new Color(0.16f, 0.72f, 1.0f), new Color(0.84f, 0.98f, 1.0f),
            new Color(0.95f, 0.97f, 1.0f), new Color(0.86f, 0.90f, 0.96f), new Color(0.38f, 0.24f, 0.26f),
            eyeY: 0.55f, eyeRx: 0.090f, eyeRy: 0.050f, browTilt: 0.32f, smile: false, stern: true, yujoStitches: true);

        public static Texture2D Kashimo() => BuildFace("kashimo",
            new Color(0.94f, 0.84f, 0.79f), new Color(0.79f, 0.67f, 0.64f),
            new Color(0.16f, 0.82f, 0.96f), new Color(0.78f, 1.0f, 1.0f),
            new Color(0.09f, 0.13f, 0.17f), new Color(0.36f, 0.76f, 0.70f), new Color(0.36f, 0.18f, 0.18f),
            eyeY: 0.55f, browTilt: 0.36f, smile: true, stern: false, kashimoMarks: true);

        public static Texture2D Yuji() => BuildFace("yuji",
            new Color(0.95f, 0.83f, 0.76f), new Color(0.80f, 0.64f, 0.57f),
            new Color(0.68f, 0.36f, 0.20f), new Color(1.0f, 0.74f, 0.34f),
            new Color(0.11f, 0.08f, 0.10f), new Color(0.18f, 0.12f, 0.14f), new Color(0.34f, 0.18f, 0.18f),
            eyeY: 0.55f, eyeRy: 0.052f, browTilt: 0.35f, yujiScars: true);

        public static Texture2D Higuruma() => BuildFace("higuruma",
            new Color(0.92f, 0.83f, 0.78f), new Color(0.76f, 0.65f, 0.60f),
            new Color(0.24f, 0.20f, 0.18f), new Color(0.56f, 0.46f, 0.36f),
            new Color(0.09f, 0.08f, 0.11f), new Color(0.12f, 0.11f, 0.14f), new Color(0.32f, 0.20f, 0.20f),
            eyeY: 0.54f, eyeRy: 0.038f, browTilt: 0.18f, darkCircles: true);

        public static Texture2D Yuta() => BuildFace("yuta",
            new Color(0.96f, 0.88f, 0.83f), new Color(0.82f, 0.72f, 0.69f),
            new Color(0.16f, 0.22f, 0.42f), new Color(0.42f, 0.58f, 0.88f),
            new Color(0.08f, 0.08f, 0.12f), new Color(0.10f, 0.10f, 0.15f), new Color(0.36f, 0.22f, 0.22f),
            eyeY: 0.54f, eyeRy: 0.044f, browTilt: 0.20f, darkCircles: true);

        public static Texture2D Maki() => BuildFace("maki",
            new Color(0.92f, 0.79f, 0.71f), new Color(0.74f, 0.58f, 0.50f),
            new Color(0.58f, 0.44f, 0.16f), new Color(0.96f, 0.82f, 0.36f),
            new Color(0.09f, 0.11f, 0.10f), new Color(0.10f, 0.16f, 0.12f), new Color(0.36f, 0.20f, 0.18f),
            eyeY: 0.55f, eyeRy: 0.040f, browTilt: 0.38f, makiBurn: true);

        public static Texture2D Kusakabe() => BuildFace("kusakabe",
            new Color(0.91f, 0.80f, 0.72f), new Color(0.75f, 0.62f, 0.55f),
            new Color(0.24f, 0.24f, 0.28f), new Color(0.52f, 0.52f, 0.58f),
            new Color(0.11f, 0.10f, 0.13f), new Color(0.14f, 0.13f, 0.16f), new Color(0.34f, 0.22f, 0.20f),
            eyeY: 0.54f, eyeRy: 0.036f, browTilt: 0.14f, stubble: true);

        public static Texture2D Choso() => BuildFace("choso",
            new Color(0.95f, 0.89f, 0.86f), new Color(0.81f, 0.72f, 0.70f),
            new Color(0.36f, 0.10f, 0.14f), new Color(0.78f, 0.20f, 0.24f),
            new Color(0.08f, 0.06f, 0.10f), new Color(0.10f, 0.08f, 0.12f), new Color(0.32f, 0.18f, 0.18f),
            eyeY: 0.55f, eyeRy: 0.038f, browTilt: 0.24f, darkCircles: true, chosoNoseBar: true);

        public static Texture2D Todo() => BuildFace("todo",
            new Color(0.89f, 0.72f, 0.61f), new Color(0.72f, 0.54f, 0.44f),
            new Color(0.22f, 0.16f, 0.14f), new Color(0.52f, 0.36f, 0.26f),
            new Color(0.08f, 0.07f, 0.09f), new Color(0.08f, 0.07f, 0.09f), new Color(0.30f, 0.14f, 0.14f),
            eyeY: 0.55f, eyeRy: 0.038f, browTilt: 0.34f, smile: true, stern: false, todoLeftScar: true);

        public static Texture2D Miguel() => BuildFace("miguel",
            new Color(0.38f, 0.24f, 0.18f), new Color(0.26f, 0.16f, 0.12f),
            new Color(0.18f, 0.12f, 0.10f), new Color(0.46f, 0.30f, 0.20f),
            new Color(0.06f, 0.05f, 0.06f), new Color(0.08f, 0.06f, 0.06f), new Color(0.22f, 0.12f, 0.10f),
            eyeY: 0.55f, browTilt: 0.18f, smile: true, stern: false);

        public static Texture2D Larue() => BuildFace("larue",
            new Color(0.92f, 0.79f, 0.71f), new Color(0.76f, 0.62f, 0.55f),
            new Color(0.78f, 0.28f, 0.58f), new Color(1.0f, 0.66f, 0.86f),
            new Color(0.12f, 0.08f, 0.10f), new Color(0.76f, 0.62f, 0.24f), new Color(0.46f, 0.20f, 0.26f),
            eyeY: 0.55f, browTilt: -0.05f, smile: true, stern: false);

        public static Texture2D Angel() => BuildFace("angel",
            new Color(0.97f, 0.88f, 0.83f), new Color(0.84f, 0.72f, 0.68f),
            new Color(0.72f, 0.48f, 0.18f), new Color(1.0f, 0.84f, 0.44f),
            new Color(0.22f, 0.14f, 0.10f), new Color(0.42f, 0.28f, 0.16f), new Color(0.56f, 0.28f, 0.28f),
            eyeY: 0.55f, eyeRx: 0.092f, eyeRy: 0.056f, browTilt: -0.14f, smile: true, stern: false);

        public static Texture2D Nobara() => BuildFace("nobara",
            new Color(0.95f, 0.84f, 0.78f), new Color(0.80f, 0.66f, 0.60f),
            new Color(0.58f, 0.26f, 0.12f), new Color(0.96f, 0.56f, 0.24f),
            new Color(0.14f, 0.09f, 0.08f), new Color(0.42f, 0.20f, 0.10f), new Color(0.46f, 0.20f, 0.22f),
            eyeY: 0.55f, eyeRx: 0.088f, eyeRy: 0.048f, browTilt: 0.26f, smile: true, stern: false, leftEyepatch: true);
    }
}
