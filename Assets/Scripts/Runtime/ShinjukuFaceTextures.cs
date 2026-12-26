// Crisp 512x512 cel-shaded anime face texture generator for all 13 human/cursed-vessel characters
// in the standalone Shinjuku Showdown 3D cast overhaul.
using System.Collections.Generic;
using UnityEngine;

namespace WarGod.Runtime
{
    public static class ShinjukuFaceTextures
    {
        private static readonly Dictionary<string, Texture2D> _cache = new Dictionary<string, Texture2D>();

        // Warm a single texture per frame instead of rasterising all 15 during one scene load.
        public static readonly System.Func<Texture2D>[] Warmup =
        {
            Sukuna, Gojo, Yujo, Kashimo, Yuji, Higuruma, Yuta, Maki, Kusakabe, Choso, Todo, Miguel, Larue, Angel, Nobara
        };

        private static float Smoothstep(float a, float b, float x)
        {
            float t = Mathf.Clamp01((x - a) / (b - a));
            return t * t * (3f - 2f * t);
        }

        private static Color Blend(Color dst, Color src, float alpha)
        {
            return Color.Lerp(dst, src, Mathf.Clamp01(alpha));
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

            const int sz = 512;
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, true);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Trilinear;
            Color32[] px = new Color32[sz * sz];

            Color sclera = new Color(0.97f, 0.98f, 1.0f);
            Color ink = new Color(0.08f, 0.07f, 0.11f);
            Color scarCol = new Color(0.56f, 0.24f, 0.22f);
            Color burnCol = new Color(0.68f, 0.36f, 0.30f);
            Color chosoCrimson = new Color(0.76f, 0.10f, 0.16f);
            Color underEye = Color.Lerp(skinShade, new Color(0.28f, 0.22f, 0.30f), 0.42f);

            for (int y = 0; y < sz; y++)
            {
                float v = y / (float)(sz - 1);
                for (int x = 0; x < sz; x++)
                {
                    float u = x / (float)(sz - 1) - 0.5f;
                    Color c = skinBase;

                    // Soft cel-shaded jaw/temple/nose-bridge gradient for 3D anime depth
                    float edgeShade = Smoothstep(0.24f, 0.49f, Mathf.Abs(u));
                    float chinShade = 1f - Smoothstep(0.05f, 0.26f, v);
                    float browShadow = Smoothstep(eyeY + 0.01f, eyeY + 0.08f, v) * (1f - Smoothstep(eyeY + 0.08f, eyeY + 0.18f, v));
                    c = Blend(c, skinShade, Mathf.Clamp01(edgeShade * 0.45f + chinShade * 0.28f + browShadow * 0.16f));

                    // Subtle nose bridge highlight & side shadow
                    float noseLine = Mathf.Abs(u - 0.008f) / 0.022f;
                    if (v > 0.35f && v < 0.50f)
                        c = Blend(c, skinShade, (1f - Smoothstep(0f, 1f, noseLine)) * 0.35f);
                    float nostril = Mathf.Sqrt((u / 0.028f) * (u / 0.028f) + ((v - 0.37f) / 0.012f) * ((v - 0.37f) / 0.012f));
                    c = Blend(c, skinShade, (1f - Smoothstep(0.6f, 1.0f, nostril)) * 0.55f);

                    // Subtle facial stubble (Kusakabe)
                    if (stubble && v > 0.12f && v < 0.33f && Mathf.Abs(u) < 0.22f)
                    {
                        float hash = Mathf.Repeat(Mathf.Sin(x * 12.9898f + y * 78.233f) * 43758.5453f, 1f);
                        if (hash > 0.72f) c = Blend(c, new Color(0.26f, 0.24f, 0.26f), 0.28f);
                    }

                    // Maki burn scars across left cheek/brow
                    if (makiBurn)
                    {
                        float b1 = Mathf.Sqrt(((u + 0.18f) / 0.16f) * ((u + 0.18f) / 0.16f) + ((v - 0.52f) / 0.11f) * ((v - 0.52f) / 0.11f));
                        float b2 = Mathf.Sqrt(((u - 0.19f) / 0.10f) * ((u - 0.19f) / 0.10f) + ((v - 0.42f) / 0.08f) * ((v - 0.42f) / 0.08f));
                        c = Blend(c, burnCol, (1f - Smoothstep(0.55f, 1.0f, b1)) * 0.52f);
                        c = Blend(c, burnCol, (1f - Smoothstep(0.55f, 1.0f, b2)) * 0.42f);
                    }

                    // Choso horizontal crimson blood bar across nose bridge
                    if (chosoNoseBar)
                    {
                        float dBar = Mathf.Abs(v - 0.43f);
                        if (Mathf.Abs(u) < 0.26f)
                            c = Blend(c, chosoCrimson, 1f - Smoothstep(0.018f, 0.028f, dBar));
                    }

                    // Kashimo cheek lightning marks
                    if (kashimoMarks)
                    {
                        for (int s = -1; s <= 1; s += 2)
                        {
                            float cu = Mathf.Abs(u - s * 0.25f);
                            float cv = Mathf.Abs(v - 0.45f);
                            if (cu < 0.075f && cv < 0.012f)
                                c = Blend(c, ink, 1f - Smoothstep(0.006f, 0.012f, cv));
                        }
                    }

                    // Sukuna curved forehead & cheek black tattoos
                    if (sukunaFourEyes)
                    {
                        float curve = Mathf.Cos(u * 6.5f) * 0.055f;
                        if (Mathf.Abs(u) < 0.26f)
                        {
                            c = Blend(c, ink, 1f - Smoothstep(0.010f, 0.018f, Mathf.Abs(v - (0.76f + curve))));
                            if (Mathf.Abs(u) < 0.20f)
                                c = Blend(c, ink, 1f - Smoothstep(0.008f, 0.015f, Mathf.Abs(v - (0.68f + curve * 0.85f))));
                        }
                        if (Mathf.Abs(u) < 0.14f)
                            c = Blend(c, ink, 1f - Smoothstep(0.009f, 0.016f, Mathf.Abs(v - 0.43f)));
                        for (int s = -1; s <= 1; s += 2)
                        {
                            float du = u - s * 0.25f;
                            if (Mathf.Abs(du) < 0.14f)
                            {
                                float arc = Mathf.Sin(du * 12f * s) * 0.032f;
                                c = Blend(c, ink, 1f - Smoothstep(0.010f, 0.017f, Mathf.Abs(v - (0.36f + arc))));
                            }
                        }
                    }

                    // Dark tired under-eye shadows (Higuruma / Yuta)
                    if (darkCircles)
                    {
                        for (int s = -1; s <= 1; s += 2)
                        {
                            float du = (u - s * 0.155f) / (eyeRx * 1.05f);
                            float dv = (v - (eyeY - eyeRy * 0.95f)) / 0.025f;
                            float d = Mathf.Sqrt(du * du + dv * dv);
                            c = Blend(c, underEye, (1f - Smoothstep(0.45f, 1.0f, d)) * 0.65f);
                        }
                    }

                    // Main Eyes (sclera + anti-aliased gradient iris + pupil + dual crisp anime highlights + eyelashes)
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float ex = s * 0.155f;
                        float eu = (u - ex) / eyeRx;
                        float ev = (v - eyeY) / eyeRy;
                        float ed = Mathf.Sqrt(eu * eu + ev * ev);

                        // Eye sclera
                        float scleraMask = 1f - Smoothstep(0.92f, 1.04f, ed);
                        c = Blend(c, sclera, scleraMask);

                        // Iris with outer ring & bright inner gradient
                        float iru = (u - ex * 0.98f) / (eyeRx * 0.56f);
                        float irv = (v - (eyeY - 0.002f)) / (eyeRy * 0.88f);
                        float id = Mathf.Sqrt(iru * iru + irv * irv);
                        if (id < 1.08f && scleraMask > 0.05f)
                        {
                            float rim = Smoothstep(0.72f, 0.95f, id);
                            Color iris = Color.Lerp(irisInner, irisOuter, Smoothstep(0.15f, 0.85f, id));
                            iris = Color.Lerp(iris, ink, rim * 0.65f);
                            c = Blend(c, iris, (1f - Smoothstep(0.92f, 1.05f, id)) * scleraMask);
                        }

                        // Pupil
                        float pd = Mathf.Sqrt((iru / 0.42f) * (iru / 0.42f) + (irv / 0.44f) * (irv / 0.44f));
                        c = Blend(c, ink, (1f - Smoothstep(0.75f, 1.0f, pd)) * scleraMask * 0.92f);

                        // Crisp anime upper & lower specular highlights
                        float h1 = Mathf.Sqrt(((iru + 0.30f) / 0.24f) * ((iru + 0.30f) / 0.24f) + ((irv - 0.32f) / 0.24f) * ((irv - 0.32f) / 0.24f));
                        float h2 = Mathf.Sqrt(((iru - 0.28f) / 0.14f) * ((iru - 0.28f) / 0.14f) + ((irv + 0.28f) / 0.14f) * ((irv + 0.28f) / 0.14f));
                        c = Blend(c, Color.white, (1f - Smoothstep(0.6f, 1.0f, h1)) * scleraMask);
                        c = Blend(c, Color.white, (1f - Smoothstep(0.6f, 1.0f, h2)) * scleraMask * 0.82f);

                        // Upper & lower curved eyelashes
                        float topArch = eyeY + eyeRy * Mathf.Cos(Mathf.Clamp(eu, -1f, 1f) * 1.15f) * 0.88f;
                        if (Mathf.Abs(eu) < 1.12f)
                            c = Blend(c, lashColor, 1f - Smoothstep(0.008f, 0.017f, Mathf.Abs(v - topArch)));
                        float botArch = eyeY - eyeRy * Mathf.Cos(Mathf.Clamp(eu, -1f, 1f) * 1.05f) * 0.82f;
                        if (Mathf.Abs(eu) < 0.85f)
                            c = Blend(c, lashColor, (1f - Smoothstep(0.004f, 0.009f, Mathf.Abs(v - botArch))) * 0.72f);

                        // Expressive angled eyebrows
                        float bu = (u - ex) / (eyeRx * 1.18f);
                        if (Mathf.Abs(bu) < 1.0f)
                        {
                            float bLine = eyeY + eyeRy * 1.85f + (bu * s) * browTilt * 0.055f;
                            c = Blend(c, browColor, 1f - Smoothstep(0.009f, 0.016f, Mathf.Abs(v - bLine)));
                        }

                        // Lower smaller Sukuna eyes!
                        if (sukunaFourEyes)
                        {
                            float lu = (u - s * 0.165f) / 0.058f;
                            float lv = (v - 0.455f) / 0.024f;
                            float ld = Mathf.Sqrt(lu * lu + lv * lv);
                            c = Blend(c, ink, 1f - Smoothstep(0.85f, 1.05f, ld));
                            float lid = Mathf.Sqrt((lu / 0.46f) * (lu / 0.46f) + (lv / 0.65f) * (lv / 0.65f));
                            c = Blend(c, irisOuter, 1f - Smoothstep(0.7f, 1.0f, lid));
                        }
                    }

                    // Yuji Shinjuku face scars
                    if (yujiScars)
                    {
                        float dS1 = Mathf.Abs((v - 0.56f) - (u + 0.15f) * 0.9f);
                        if (u > -0.22f && u < -0.09f)
                            c = Blend(c, scarCol, 1f - Smoothstep(0.005f, 0.011f, dS1));
                        if (Mathf.Abs(u - 0.02f) < 0.09f)
                            c = Blend(c, scarCol, 1f - Smoothstep(0.004f, 0.010f, Mathf.Abs(v - 0.34f)));
                    }

                    // Todo iconic diagonal scar across left side of face
                    if (todoLeftScar)
                    {
                        float dT = Mathf.Abs((v - 0.53f) + (u + 0.17f) * 1.45f);
                        if (u > -0.28f && u < -0.06f)
                            c = Blend(c, scarCol, 1f - Smoothstep(0.008f, 0.016f, dT));
                    }

                    // Yujo Kenjaku forehead suture stitches (mirrors 3D stitches cleanly)
                    if (yujoStitches)
                    {
                        float sv = 0.78f + Mathf.Cos(u * 5.0f) * 0.014f;
                        if (Mathf.Abs(u) < 0.38f)
                            c = Blend(c, ink, 1f - Smoothstep(0.008f, 0.016f, Mathf.Abs(v - sv)));
                        if (Mathf.Abs(u) < 0.35f && Mathf.Abs(v - sv) < 0.048f)
                        {
                            float tick = Mathf.Repeat((u + 0.5f) * 14f, 1f);
                            if (tick < 0.16f) c = Blend(c, ink, 0.95f);
                        }
                    }

                    // Expressive Mouth
                    if (Mathf.Abs(u) < 0.135f)
                    {
                        float mCurve = smile ? (0.27f + u * u * 1.35f) : (stern ? (0.275f - u * u * 0.55f) : 0.27f);
                        float mW = smile ? 0.013f : 0.009f;
                        c = Blend(c, mouthColor, 1f - Smoothstep(mW * 0.55f, mW, Mathf.Abs(v - mCurve)));
                    }

                    // Nobara Ch. 267 LEFT eye black eyepatch (Blender +X -> u_centered > 0!)
                    if (leftEyepatch)
                    {
                        float epu = (u - 0.165f) / 0.125f;
                        float epv = (v - eyeY) / 0.088f;
                        float epd = Mathf.Sqrt(epu * epu + epv * epv);
                        c = Blend(c, new Color(0.06f, 0.06f, 0.08f), 1f - Smoothstep(0.88f, 1.02f, epd));
                        // Diagonal strap crossing forehead
                        float strapD = Mathf.Abs((v - eyeY) + (u - 0.165f) * 0.85f);
                        if (u > -0.08f)
                            c = Blend(c, new Color(0.06f, 0.06f, 0.08f), (1f - Smoothstep(0.014f, 0.022f, strapD)) * 0.92f);
                    }

                    px[y * sz + x] = c;
                }
            }

            tex.SetPixels32(px);
            tex.Apply(true, true);
            _cache[key] = tex;
            return tex;
        }

        public static Texture2D Sukuna() => BuildFace("sukuna",
            new Color(0.92f, 0.80f, 0.73f), new Color(0.76f, 0.60f, 0.54f),
            new Color(0.88f, 0.08f, 0.16f), new Color(1.0f, 0.36f, 0.32f),
            new Color(0.08f, 0.06f, 0.09f), new Color(0.10f, 0.08f, 0.12f), new Color(0.28f, 0.10f, 0.12f),
            eyeY: 0.56f, browTilt: 0.42f, smile: true, stern: false, sukunaFourEyes: true);

        public static Texture2D Gojo() => BuildFace("gojo",
            new Color(0.96f, 0.88f, 0.84f), new Color(0.82f, 0.71f, 0.68f),
            new Color(0.16f, 0.66f, 1.0f), new Color(0.78f, 0.96f, 1.0f),
            new Color(0.97f, 0.98f, 1.0f), new Color(0.90f, 0.93f, 0.99f), new Color(0.45f, 0.26f, 0.26f),
            eyeY: 0.55f, eyeRx: 0.092f, eyeRy: 0.052f, browTilt: -0.10f, smile: true, stern: false);

        public static Texture2D Yujo() => BuildFace("yujo",
            new Color(0.95f, 0.89f, 0.88f), new Color(0.79f, 0.70f, 0.72f),
            new Color(0.18f, 0.72f, 1.0f), new Color(0.84f, 0.98f, 1.0f),
            new Color(0.95f, 0.97f, 1.0f), new Color(0.86f, 0.90f, 0.96f), new Color(0.38f, 0.24f, 0.26f),
            eyeY: 0.55f, eyeRx: 0.090f, eyeRy: 0.050f, browTilt: 0.32f, smile: false, stern: true, yujoStitches: true);

        public static Texture2D Kashimo() => BuildFace("kashimo",
            new Color(0.94f, 0.84f, 0.79f), new Color(0.79f, 0.67f, 0.64f),
            new Color(0.18f, 0.82f, 0.96f), new Color(0.78f, 1.0f, 1.0f),
            new Color(0.10f, 0.14f, 0.18f), new Color(0.36f, 0.76f, 0.70f), new Color(0.36f, 0.18f, 0.18f),
            eyeY: 0.55f, browTilt: 0.36f, smile: true, stern: false, kashimoMarks: true);

        public static Texture2D Yuji() => BuildFace("yuji",
            new Color(0.95f, 0.83f, 0.76f), new Color(0.80f, 0.64f, 0.57f),
            new Color(0.68f, 0.36f, 0.20f), new Color(1.0f, 0.74f, 0.34f),
            new Color(0.12f, 0.09f, 0.10f), new Color(0.18f, 0.12f, 0.14f), new Color(0.34f, 0.18f, 0.18f),
            eyeY: 0.55f, eyeRy: 0.052f, browTilt: 0.35f, yujiScars: true);

        public static Texture2D Higuruma() => BuildFace("higuruma",
            new Color(0.92f, 0.83f, 0.78f), new Color(0.76f, 0.65f, 0.60f),
            new Color(0.24f, 0.20f, 0.18f), new Color(0.56f, 0.46f, 0.36f),
            new Color(0.10f, 0.09f, 0.12f), new Color(0.12f, 0.11f, 0.14f), new Color(0.32f, 0.20f, 0.20f),
            eyeY: 0.54f, eyeRy: 0.038f, browTilt: 0.18f, darkCircles: true);

        public static Texture2D Yuta() => BuildFace("yuta",
            new Color(0.96f, 0.88f, 0.83f), new Color(0.82f, 0.72f, 0.69f),
            new Color(0.16f, 0.22f, 0.40f), new Color(0.42f, 0.56f, 0.86f),
            new Color(0.08f, 0.08f, 0.12f), new Color(0.10f, 0.10f, 0.15f), new Color(0.36f, 0.22f, 0.22f),
            eyeY: 0.54f, eyeRy: 0.044f, browTilt: 0.20f, darkCircles: true);

        public static Texture2D Maki() => BuildFace("maki",
            new Color(0.92f, 0.79f, 0.71f), new Color(0.74f, 0.58f, 0.50f),
            new Color(0.58f, 0.44f, 0.16f), new Color(0.96f, 0.82f, 0.36f),
            new Color(0.10f, 0.12f, 0.10f), new Color(0.10f, 0.16f, 0.12f), new Color(0.36f, 0.20f, 0.18f),
            eyeY: 0.55f, eyeRy: 0.040f, browTilt: 0.38f, makiBurn: true);

        public static Texture2D Kusakabe() => BuildFace("kusakabe",
            new Color(0.91f, 0.80f, 0.72f), new Color(0.75f, 0.62f, 0.55f),
            new Color(0.24f, 0.24f, 0.28f), new Color(0.52f, 0.52f, 0.58f),
            new Color(0.12f, 0.11f, 0.14f), new Color(0.14f, 0.13f, 0.16f), new Color(0.34f, 0.22f, 0.20f),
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
