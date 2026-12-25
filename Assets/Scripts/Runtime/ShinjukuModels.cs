// Procedural textures, Mahoraga Wheel UI sprite, 3D articulated rigs (两面宿傩, 五条悟, 魔虚罗, 嵌合兽·颚吐, 伏魔御厨子),
// and Shinjuku night skyscraper rooftop (with animated traffic) + ruined battlefield environments.
using System.Collections.Generic;
using UnityEngine;
using WarGod.Core;

namespace WarGod.Runtime
{
    public class ShinjukuCharRig
    {
        public GameObject root;
        public Transform body, head, armL, armR, armL2, armR2, legL, legR;
        public Transform wheelPivot, infinitySphere, swordPivot, bowPivot, fistGlowL, fistGlowR, auraRing, handsignGlow, mbaMorphRoot;
        public Transform normalHeadRoot, peashooterHeadRoot, peashooterMuzzle;
        public Transform leftHandGroup, kamutokeProp;
        public Transform gavelRoot, execSwordRoot;
        public Renderer infinityRen;
        public Material mbaMat;
        public float wheelTargetAngle, wheelCurrentAngle;
        public readonly List<Material> dynamicMats = new List<Material>();

        public void Dispose()
        {
            for (int i = 0; i < dynamicMats.Count; i++)
                if (dynamicMats[i] != null) Object.Destroy(dynamicMats[i]);
            dynamicMats.Clear();
            if (root != null) Object.Destroy(root);
        }
    }

    public class ShinjukuTrafficCar
    {
        public Transform tf;
        public bool alongX;
        public float dir;
        public float laneCoord;
        public float pos;
        public float speed;
        public float limit;
    }

    public class ShinjukuRooftopView
    {
        public GameObject root;
        public GameObject purpleBeaconOrb;
        public GameObject purpleBeaconHalo;
        public Light purpleBeaconLight;
        public Material purpleBeaconMat;
        public readonly List<ShinjukuTrafficCar> cars = new List<ShinjukuTrafficCar>();
        public readonly List<Material> dynamicMats = new List<Material>();

        public void Dispose()
        {
            for (int i = 0; i < dynamicMats.Count; i++)
                if (dynamicMats[i] != null) Object.Destroy(dynamicMats[i]);
            dynamicMats.Clear();
            if (root != null) Object.Destroy(root);
        }
    }

    public static class ShinjukuModels
    {
        private static Sprite _wheelSprite;
        private static Texture2D _sukunaFaceTex, _gojoFaceTex, _kashimoFaceTex;
        private static readonly Texture2D[] _buildingTex = new Texture2D[4];

        // -------------------------------------------------------------------
        // 1. Crisp Golden Mahoraga Eight-Handled Wheel UI Sprite (256x256)
        // -------------------------------------------------------------------
        public static Sprite CreateMahoragaWheelSprite()
        {
            if (_wheelSprite != null) return _wheelSprite;
            int sz = 256;
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            Color32[] px = new Color32[sz * sz];
            float half = (sz - 1) * 0.5f;

            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float dx = (x - half) / half;
                    float dy = (y - half) / half;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float ang = Mathf.Atan2(dy, dx);

                    float alpha = 0f;
                    float shade = 0.5f;
                    bool outline = false;

                    // Outer golden rim (0.64..0.78)
                    if (r >= 0.61f && r <= 0.80f)
                    {
                        float dRim = Mathf.Abs(r - 0.705f);
                        if (dRim <= 0.088f)
                        {
                            alpha = 1f;
                            shade = Mathf.Clamp01(1f - (dRim / 0.088f) * 0.65f + dy * 0.25f - dx * 0.12f);
                            outline = dRim > 0.068f;
                        }
                    }

                    // Inner hub ring & solid gold medallion (r <= 0.26)
                    if (r <= 0.26f)
                    {
                        alpha = 1f;
                        float s = 1f - (r / 0.26f) * 0.45f + dy * 0.25f;
                        shade = Mathf.Max(shade, Mathf.Clamp01(s));
                        if (r > 0.22f) outline = true;
                        else if (r > 0.11f && r < 0.15f) shade *= 0.65f;
                    }

                    // 8 spokes + 8 spherical handle finials
                    for (int k = 0; k < 8; k++)
                    {
                        float ka = k * (Mathf.PI * 0.25f);
                        float kx = Mathf.Cos(ka), ky = Mathf.Sin(ka);
                        float proj = dx * kx + dy * ky;
                        float perp = Mathf.Abs(-dx * ky + dy * kx);

                        // Spoke shaft
                        if (proj >= 0.16f && proj <= 0.88f && perp <= 0.052f)
                        {
                            alpha = 1f;
                            float spShade = Mathf.Clamp01(1f - (perp / 0.052f) * 0.6f + 0.18f);
                            shade = Mathf.Max(shade, spShade);
                            if (perp > 0.038f) outline = true;
                        }

                        // Outer spherical handle bead at r = 0.90
                        float bx = dx - kx * 0.89f;
                        float by = dy - ky * 0.89f;
                        float br = Mathf.Sqrt(bx * bx + by * by);
                        if (br <= 0.098f)
                        {
                            alpha = 1f;
                            float bShade = Mathf.Clamp01(0.45f + (1f - br / 0.098f) * 0.6f + (by - bx) * 2.2f);
                            shade = Mathf.Max(shade, bShade);
                            if (br > 0.078f) outline = true;
                        }

                        // Collar knot on rim at r = 0.705
                        float cx = dx - kx * 0.705f;
                        float cy = dy - ky * 0.705f;
                        float cr = Mathf.Sqrt(cx * cx + cy * cy);
                        if (cr <= 0.10f)
                        {
                            alpha = 1f;
                            float cShade = Mathf.Clamp01(0.42f + (1f - cr / 0.10f) * 0.58f + cy * 1.5f);
                            shade = Mathf.Max(shade, cShade);
                            if (cr > 0.082f) outline = true;
                        }
                    }

                    if (alpha > 0.01f)
                    {
                        Color col;
                        if (outline)
                            col = new Color(0.28f, 0.17f, 0.04f, alpha);
                        else
                        {
                            col = Color.Lerp(new Color(0.68f, 0.44f, 0.10f), new Color(1.0f, 0.92f, 0.52f), shade);
                            col.a = alpha;
                        }
                        px[y * sz + x] = col;
                    }
                    else
                    {
                        px[y * sz + x] = new Color32(0, 0, 0, 0);
                    }
                }
            }
            tex.SetPixels32(px);
            tex.Apply();
            _wheelSprite = Sprite.Create(tex, new Rect(0, 0, sz, sz), new Vector2(0.5f, 0.5f));
            return _wheelSprite;
        }

        // -------------------------------------------------------------------
        // 2. Character Face & Shinjuku Skyscraper Window Textures
        // -------------------------------------------------------------------
        private static Texture2D GetSukunaFaceTexture()
        {
            if (_sukunaFaceTex != null) return _sukunaFaceTex;
            int w = 256, h = 256;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color skin = new Color(0.92f, 0.80f, 0.72f);
            Color ink = new Color(0.08f, 0.06f, 0.09f);
            Color crimson = new Color(0.92f, 0.12f, 0.18f);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)(w - 1) - 0.5f;
                    float v = y / (float)(h - 1);
                    Color c = skin;

                    // Double curved forehead black markings
                    float curve = Mathf.Cos(u * 6.5f) * 0.055f;
                    if (Mathf.Abs(u) < 0.24f && Mathf.Abs(v - (0.76f + curve)) < 0.016f) c = ink;
                    if (Mathf.Abs(u) < 0.19f && Mathf.Abs(v - (0.69f + curve * 0.85f)) < 0.013f) c = ink;

                    // Nose bridge stripe
                    if (Mathf.Abs(u) < 0.14f && Mathf.Abs(v - 0.45f) < 0.016f) c = ink;

                    // Curved cheek tattoo bands
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float du = (u - s * 0.24f);
                        float arc = Mathf.Sin(du * 12f * s) * 0.03f;
                        if (Mathf.Abs(du) < 0.12f && Mathf.Abs(v - (0.37f + arc)) < 0.015f) c = ink;

                        // Upper main crimson eyes
                        float eu = (u - s * 0.15f) / 0.085f;
                        float ev = (v - 0.56f) / 0.042f;
                        if (eu * eu + ev * ev < 1f) c = ink;
                        float iru = (u - s * 0.14f) / 0.038f;
                        float irv = (v - 0.56f) / 0.030f;
                        if (iru * iru + irv * irv < 1f) c = crimson;

                        // Lower smaller Sukuna eyes
                        float lu = (u - s * 0.16f) / 0.06f;
                        float lv = (v - 0.47f) / 0.025f;
                        if (lu * lu + lv * lv < 1f) c = ink;
                        float lru = (u - s * 0.155f) / 0.024f;
                        float lrv = (v - 0.47f) / 0.018f;
                        if (lru * lru + lrv * lrv < 1f) c = crimson;
                    }

                    // Smirking mouth line
                    float mouth = 0.28f + u * u * 1.4f;
                    if (Mathf.Abs(u) < 0.14f && Mathf.Abs(v - mouth) < 0.012f) c = ink;

                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            _sukunaFaceTex = tex;
            return tex;
        }

        private static Texture2D GetGojoFaceTexture()
        {
            if (_gojoFaceTex != null) return _gojoFaceTex;
            int w = 256, h = 256;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color skin = new Color(0.95f, 0.87f, 0.82f);
            Color whiteLash = new Color(0.97f, 0.98f, 1.0f);
            Color sixBlue = new Color(0.28f, 0.78f, 1.0f);
            Color brightPupil = new Color(0.86f, 0.98f, 1.0f);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)(w - 1) - 0.5f;
                    float v = y / (float)(h - 1);
                    Color c = skin;
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float eu = (u - s * 0.15f) / 0.088f;
                        float ev = (v - 0.56f) / 0.048f;
                        if (eu * eu + ev * ev < 1f) c = new Color(0.96f, 0.98f, 1f);
                        float iru = (u - s * 0.15f) / 0.046f;
                        float irv = (v - 0.56f) / 0.042f;
                        float d2 = iru * iru + irv * irv;
                        if (d2 < 1f) c = Color.Lerp(brightPupil, sixBlue, Mathf.Clamp01(d2 * 1.1f));
                        if (Mathf.Abs(u - s * 0.15f) < 0.098f && Mathf.Abs(v - 0.61f) < 0.015f) c = whiteLash;
                    }
                    if (Mathf.Abs(u) < 0.11f && Mathf.Abs(v - (0.30f + u * u * 1.2f)) < 0.010f) c = new Color(0.75f, 0.52f, 0.52f);
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            _gojoFaceTex = tex;
            return tex;
        }

        private static Texture2D GetSkyscraperWindowTexture(int variant)
        {
            variant = Mathf.Clamp(variant, 0, 3);
            if (_buildingTex[variant] != null) return _buildingTex[variant];
            int w = 128, h = 256;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Repeat;
            System.Random rng = new System.Random(1000 + variant * 97);
            Color baseGlass = variant == 0 ? new Color(0.05f, 0.06f, 0.11f)
                : (variant == 1 ? new Color(0.06f, 0.05f, 0.12f)
                : (variant == 2 ? new Color(0.04f, 0.07f, 0.10f) : new Color(0.07f, 0.07f, 0.11f)));
            Color neonCol = variant == 0 ? new Color(0.28f, 0.85f, 1.0f)
                : (variant == 1 ? new Color(1.0f, 0.30f, 0.68f)
                : (variant == 2 ? new Color(1.0f, 0.72f, 0.25f) : new Color(0.66f, 0.44f, 1.0f)));

            for (int y = 0; y < h; y++)
            {
                int fy = y / 12;
                int iy = y % 12;
                for (int x = 0; x < w; x++)
                {
                    int fx = x / 10;
                    int ix = x % 10;
                    Color c = baseGlass;
                    if (iy >= 3 && iy <= 8 && ix >= 2 && ix <= 7)
                    {
                        float hVal = Mathf.Abs(Mathf.Sin((fx * 17.3f + fy * 31.7f + variant * 13.1f) * 12.9898f) * 43758.5453f) % 1f;
                        if (hVal > 0.62f)
                        {
                            Color lit = hVal > 0.88f ? new Color(0.75f, 0.90f, 1.0f)
                                : (hVal > 0.74f ? new Color(1.0f, 0.86f, 0.56f) : neonCol * 0.85f);
                            c = Color.Lerp(baseGlass, lit, 0.65f + (hVal - 0.62f) * 0.9f);
                        }
                    }
                    // Glowing vertical neon sign strip on side of building
                    if ((x >= 6 && x <= 10 && y > 36 && y < 190 && (variant % 2 == 0)) ||
                        (x >= w - 12 && x <= w - 8 && y > 60 && y < 220 && (variant % 2 == 1)))
                    {
                        if ((y / 14) % 2 == 0) c = neonCol * 1.1f;
                    }
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            _buildingTex[variant] = tex;
            return tex;
        }

        private static GameObject Box(Transform p, string name, Vector3 pos, Vector3 scale, Material mat, Vector3 rot = default, bool shadow = true)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.Destroy(go.GetComponent<Collider>());
            go.name = name;
            go.transform.SetParent(p, false);
            go.transform.localPosition = pos;
            go.transform.localEulerAngles = rot;
            go.transform.localScale = scale;
            Renderer r = go.GetComponent<Renderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = shadow ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
            return go;
        }

        private static GameObject Sph(Transform p, string name, Vector3 pos, Vector3 scale, Material mat, bool shadow = true)
        {
            return ProceduralMeshes.AttachMesh(p, name, ProceduralMeshes.GetSmoothSphere(22, 14), pos, scale, mat, default, shadow);
        }

        private static GameObject Cap(Transform p, string name, Vector3 pos, Vector3 scale, Material mat, Vector3 rot = default, bool shadow = true)
        {
            return ProceduralMeshes.AttachMesh(p, name, ProceduralMeshes.GetSmoothCapsule(18, 6), pos, scale, mat, rot, shadow);
        }

        // -------------------------------------------------------------------
        // 3.两面宿傩 (Ten-Shadows Meguna) 3D Rig
        // -------------------------------------------------------------------
        public static ShinjukuCharRig CreateSukuna()
        {
            ShinjukuCharRig rig = new ShinjukuCharRig();
            rig.root = new GameObject("SukunaMeguna");
            Material skinM = ProceduralMaterials.Solid(0xeaccc0, 0.55f, 0.0f);
            Material whiteKimono = ProceduralMaterials.Solid(0xf2efe9, 0.72f, 0.04f);
            Material blackM = ProceduralMaterials.Solid(0x16141a, 0.65f, 0.08f);
            Material hairM = ProceduralMaterials.Solid(0x111015, 0.42f, 0.15f);
            Material crimsonM = ProceduralMaterials.Solid(0xc41c28, 0.35f, 0.1f, 0xe82030, 0.9f);
            Material faceM = ProceduralMaterials.Textured("sukuna_face", GetSukunaFaceTexture(), 0xffffff, 0.5f, 0.0f, false, 1f);
            rig.dynamicMats.Add(faceM);

            GameObject bodyGo = new GameObject("Body");
            bodyGo.transform.SetParent(rig.root.transform, false);
            rig.body = bodyGo.transform;

            // Torso: white traditional kimono top + black collar + black obi sash
            Cap(rig.body, "Chest", new Vector3(0f, 1.18f, 0f), new Vector3(0.46f, 0.32f, 0.28f), whiteKimono);
            Box(rig.body, "CollarL", new Vector3(-0.08f, 1.24f, 0.12f), new Vector3(0.08f, 0.36f, 0.04f), blackM, new Vector3(0, 0, -18f));
            Box(rig.body, "CollarR", new Vector3(0.08f, 1.24f, 0.12f), new Vector3(0.08f, 0.36f, 0.04f), blackM, new Vector3(0, 0, 18f));
            Box(rig.body, "ObiSash", new Vector3(0f, 0.92f, 0f), new Vector3(0.48f, 0.16f, 0.30f), blackM);

            // Head with 4 crimson eyes & markings + spiky swept-back Megumi black hair
            GameObject headGo = new GameObject("Head");
            headGo.transform.SetParent(rig.body, false);
            headGo.transform.localPosition = new Vector3(0f, 1.56f, 0f);
            rig.head = headGo.transform;
            Sph(rig.head, "Cranium", Vector3.zero, new Vector3(0.32f, 0.36f, 0.32f), skinM);
            Box(rig.head, "FacePlate", new Vector3(0f, 0f, 0.155f), new Vector3(0.24f, 0.25f, 0.02f), faceM, new Vector3(0f, 180f, 0f), false);
            // Swept-back spiky hair clusters
            for (int i = 0; i < 9; i++)
            {
                float a = (i / 8f - 0.5f) * 1.9f;
                Vector3 p = new Vector3(Mathf.Sin(a) * 0.16f, 0.14f + Mathf.Cos(a) * 0.05f, -0.05f - Mathf.Cos(a) * 0.10f);
                ProceduralMeshes.AttachMesh(rig.head, "Spike_" + i, ProceduralMeshes.GetCone(0.06f, 0.008f, 0.26f, 8),
                    p, Vector3.one, hairM, new Vector3(-52f, a * 42f, -a * 28f));
            }

            // Articulated Arms + wrist cuffs + Fire Bow pivot for 灶「开」
            rig.armL = new GameObject("ArmL").transform; rig.armL.SetParent(rig.body, false); rig.armL.localPosition = new Vector3(-0.30f, 1.32f, 0f);
            Cap(rig.armL, "SleeveL", new Vector3(-0.04f, -0.22f, 0f), new Vector3(0.18f, 0.24f, 0.18f), whiteKimono);
            rig.leftHandGroup = new GameObject("LeftHandGroup").transform; rig.leftHandGroup.SetParent(rig.armL, false);
            Box(rig.leftHandGroup, "CuffL", new Vector3(-0.04f, -0.44f, 0f), new Vector3(0.14f, 0.08f, 0.14f), blackM);
            Sph(rig.leftHandGroup, "HandL", new Vector3(-0.04f, -0.52f, 0f), new Vector3(0.11f, 0.11f, 0.11f), skinM);
            Material stumpM = ProceduralMaterials.Solid(0x3a0f16, 0.62f, 0.08f);
            Sph(rig.armL, "StumpCapL", new Vector3(-0.04f, -0.38f, 0f), new Vector3(0.10f, 0.08f, 0.10f), stumpM);

            rig.armR = new GameObject("ArmR").transform; rig.armR.SetParent(rig.body, false); rig.armR.localPosition = new Vector3(0.30f, 1.32f, 0f);
            Cap(rig.armR, "SleeveR", new Vector3(0.04f, -0.22f, 0f), new Vector3(0.18f, 0.24f, 0.18f), whiteKimono);
            Box(rig.armR, "CuffR", new Vector3(0.04f, -0.44f, 0f), new Vector3(0.14f, 0.08f, 0.14f), blackM);
            Sph(rig.armR, "HandR", new Vector3(0.04f, -0.52f, 0f), new Vector3(0.11f, 0.11f, 0.11f), skinM);

            // Ch.237 silver cursed tool Kamutoke (咒具·神武解) shown on wounded Meguna
            Material silverM = ProceduralMaterials.Solid(0x9ea8b8, 0.30f, 0.85f);
            rig.kamutokeProp = new GameObject("Kamutoke").transform;
            rig.kamutokeProp.SetParent(rig.armR, false);
            rig.kamutokeProp.localPosition = new Vector3(0.04f, -0.52f, 0.14f);
            Box(rig.kamutokeProp, "Shaft", new Vector3(0f, 0f, 0.14f), new Vector3(0.055f, 0.055f, 0.64f), blackM);
            Box(rig.kamutokeProp, "CrossGuard", new Vector3(0f, 0f, -0.10f), new Vector3(0.28f, 0.05f, 0.05f), silverM);
            Box(rig.kamutokeProp, "CrossBar", new Vector3(0f, 0f, -0.18f), new Vector3(0.05f, 0.22f, 0.05f), silverM);
            Sph(rig.kamutokeProp, "RattleCore", new Vector3(0f, 0f, 0.48f), Vector3.one * 0.16f, silverM);
            Box(rig.kamutokeProp, "CageA", new Vector3(0f, 0f, 0.48f), new Vector3(0.26f, 0.26f, 0.03f), silverM);
            Box(rig.kamutokeProp, "CageB", new Vector3(0f, 0f, 0.48f), new Vector3(0.03f, 0.26f, 0.26f), silverM);
            rig.kamutokeProp.gameObject.SetActive(false);

            // Fuga Fire Bow (visible while charging E)
            rig.bowPivot = new GameObject("FugaBow").transform;
            rig.bowPivot.SetParent(rig.body, false);
            rig.bowPivot.localPosition = new Vector3(0f, 1.25f, 0.72f);
            Material fireM = ProceduralMaterials.Unlit(0xff6b18, 2.8f);
            Material coreM = ProceduralMaterials.Unlit(0xfff088, 3.2f);
            Box(rig.bowPivot, "BowUpper", new Vector3(0f, 0.48f, -0.08f), new Vector3(0.07f, 0.92f, 0.07f), fireM, new Vector3(-22f, 0f, 0f), false);
            Box(rig.bowPivot, "BowLower", new Vector3(0f, -0.48f, -0.08f), new Vector3(0.07f, 0.92f, 0.07f), fireM, new Vector3(22f, 0f, 0f), false);
            Box(rig.bowPivot, "FireArrow", new Vector3(0f, 0f, 0.42f), new Vector3(0.09f, 0.09f, 1.85f), coreM, default, false);
            rig.bowPivot.gameObject.SetActive(false);

            // Crimson handsign glow orb (visible while Malevolent Shrine is active!)
            rig.handsignGlow = Sph(rig.body, "HandsignGlow", new Vector3(0f, 1.24f, 0.34f), Vector3.one * 0.24f, crimsonM, false).transform;
            rig.handsignGlow.gameObject.SetActive(false);

            // Wide black pleated hakama legs
            rig.legL = new GameObject("LegL").transform; rig.legL.SetParent(rig.body, false); rig.legL.localPosition = new Vector3(-0.14f, 0.84f, 0f);
            ProceduralMeshes.AttachMesh(rig.legL, "HakamaL", ProceduralMeshes.GetCone(0.22f, 0.14f, 0.72f, 12), new Vector3(0f, -0.36f, 0f), Vector3.one, blackM);
            Box(rig.legL, "BootL", new Vector3(0f, -0.78f, 0.04f), new Vector3(0.14f, 0.12f, 0.24f), blackM);

            rig.legR = new GameObject("LegR").transform; rig.legR.SetParent(rig.body, false); rig.legR.localPosition = new Vector3(0.14f, 0.84f, 0f);
            ProceduralMeshes.AttachMesh(rig.legR, "HakamaR", ProceduralMeshes.GetCone(0.22f, 0.14f, 0.72f, 12), new Vector3(0f, -0.36f, 0f), Vector3.one, blackM);
            Box(rig.legR, "BootR", new Vector3(0f, -0.78f, 0.04f), new Vector3(0.14f, 0.12f, 0.24f), blackM);

            // Ground subtle crimson cursed energy ring
            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(ring.GetComponent<Collider>());
            ring.transform.SetParent(rig.root.transform, false);
            ring.transform.localPosition = new Vector3(0f, 0.05f, 0f);
            ring.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            ring.transform.localScale = Vector3.one * 2.1f;
            Material rm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
            rm.SetColor("_Color", new Color(0.9f, 0.15f, 0.2f));
            rm.SetColor("_InnerColor", new Color(1f, 0.55f, 0.2f));
            ring.GetComponent<Renderer>().sharedMaterial = rm;
            ring.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            rig.auraRing = ring.transform;
            rig.dynamicMats.Add(rm);

            // Contact shadow
            GameObject sh = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(sh.GetComponent<Collider>());
            sh.transform.SetParent(rig.root.transform, false);
            sh.transform.localPosition = new Vector3(0f, 0.02f, 0f);
            sh.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            sh.transform.localScale = Vector3.one * 1.6f;
            sh.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.GetBlobShadowMaterial();
            sh.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            return rig;
        }

        public static GameObject CreateSukunaFirstPersonHands(Transform camParent)
        {
            GameObject root = new GameObject("SukunaFpHands");
            root.transform.SetParent(camParent, false);
            Material skinM = ProceduralMaterials.Solid(0xeaccc0, 0.52f, 0f);
            Material cuffM = ProceduralMaterials.Solid(0x141218, 0.6f, 0.1f);
            Material redAura = ProceduralMaterials.Unlit(0xff2c38, 1.8f);
            for (int s = -1; s <= 1; s += 2)
            {
                Transform arm = new GameObject(s < 0 ? "FpL" : "FpR").transform;
                arm.SetParent(root.transform, false);
                arm.localPosition = new Vector3(s * 0.34f, -0.32f, 0.56f);
                arm.localEulerAngles = new Vector3(24f, s * -22f, s * 16f);
                Cap(arm, "Forearm", new Vector3(0f, 0f, -0.06f), new Vector3(0.11f, 0.22f, 0.11f), cuffM, new Vector3(90f, 0f, 0f), false);
                Sph(arm, "Hand", new Vector3(0f, 0.02f, 0.16f), new Vector3(0.11f, 0.09f, 0.13f), skinM, false);
                Box(arm, "Mark", new Vector3(0f, 0.065f, 0.16f), new Vector3(0.08f, 0.01f, 0.04f), redAura, default, false);
            }
            root.SetActive(false);
            return root;
        }

        // -------------------------------------------------------------------
        // 4. 五条悟 (Shinjuku Battle Satoru Gojo) 3D Rig
        // -------------------------------------------------------------------
        public static ShinjukuCharRig CreateGojo()
        {
            ShinjukuCharRig rig = new ShinjukuCharRig();
            rig.root = new GameObject("GojoSatoru");
            Material skinM = ProceduralMaterials.Solid(0xf2dfd6, 0.50f, 0.0f);
            Material blackTop = ProceduralMaterials.Solid(0x141418, 0.58f, 0.12f);
            Material whitePants = ProceduralMaterials.Solid(0xf4f6fa, 0.72f, 0.05f);
            Material whiteHair = ProceduralMaterials.Solid(0xeef3ff, 0.45f, 0.08f);
            Material faceM = ProceduralMaterials.Textured("gojo_face", GetGojoFaceTexture(), 0xffffff, 0.4f, 0.0f, false, 1f);
            rig.dynamicMats.Add(faceM);

            rig.body = new GameObject("Body").transform;
            rig.body.SetParent(rig.root.transform, false);

            // Sleek black compression top + white baggy pants + white belt
            Cap(rig.body, "Chest", new Vector3(0f, 1.24f, 0f), new Vector3(0.46f, 0.34f, 0.27f), blackTop);
            Box(rig.body, "Belt", new Vector3(0f, 0.94f, 0f), new Vector3(0.46f, 0.10f, 0.29f), whitePants);

            // Head with radiant Six Eyes & fluffy spiky snowy white hair
            rig.head = new GameObject("Head").transform;
            rig.head.SetParent(rig.body, false);
            rig.head.localPosition = new Vector3(0f, 1.62f, 0f);
            Sph(rig.head, "Cranium", Vector3.zero, new Vector3(0.32f, 0.36f, 0.32f), skinM);
            Box(rig.head, "FacePlate", new Vector3(0f, 0f, 0.155f), new Vector3(0.24f, 0.25f, 0.02f), faceM, new Vector3(0f, 180f, 0f), false);
            for (int i = 0; i < 11; i++)
            {
                float a = (i / 10f - 0.5f) * 2.4f;
                ProceduralMeshes.AttachMesh(rig.head, "Hair_" + i, ProceduralMeshes.GetCone(0.068f, 0.012f, 0.28f, 8),
                    new Vector3(Mathf.Sin(a) * 0.15f, 0.17f, -0.02f - Mathf.Abs(a) * 0.06f), Vector3.one, whiteHair,
                    new Vector3(-18f + (i % 3) * 14f, a * 20f, -a * 28f));
            }

            // Arms + blue Cursed Energy melee aura spheres
            Material blueGlow = ProceduralMaterials.Unlit(0x38b6ff, 2.8f);
            rig.armL = new GameObject("ArmL").transform; rig.armL.SetParent(rig.body, false); rig.armL.localPosition = new Vector3(-0.30f, 1.38f, 0f);
            Cap(rig.armL, "SleeveL", new Vector3(-0.04f, -0.24f, 0f), new Vector3(0.14f, 0.26f, 0.14f), blackTop);
            Sph(rig.armL, "HandL", new Vector3(-0.04f, -0.52f, 0f), new Vector3(0.11f, 0.11f, 0.11f), skinM);
            rig.fistGlowL = Sph(rig.armL, "BlueAuraL", new Vector3(-0.04f, -0.52f, 0f), Vector3.one * 0.34f, blueGlow, false).transform;
            rig.fistGlowL.gameObject.SetActive(false);

            rig.armR = new GameObject("ArmR").transform; rig.armR.SetParent(rig.body, false); rig.armR.localPosition = new Vector3(0.30f, 1.38f, 0f);
            Cap(rig.armR, "SleeveR", new Vector3(0.04f, -0.24f, 0f), new Vector3(0.14f, 0.26f, 0.14f), blackTop);
            Sph(rig.armR, "HandR", new Vector3(0.04f, -0.52f, 0f), new Vector3(0.11f, 0.11f, 0.11f), skinM);
            rig.fistGlowR = Sph(rig.armR, "BlueAuraR", new Vector3(0.04f, -0.52f, 0f), Vector3.one * 0.34f, blueGlow, false).transform;
            rig.fistGlowR.gameObject.SetActive(false);

            // Baggy white trousers & black shoes
            rig.legL = new GameObject("LegL").transform; rig.legL.SetParent(rig.body, false); rig.legL.localPosition = new Vector3(-0.14f, 0.88f, 0f);
            ProceduralMeshes.AttachMesh(rig.legL, "PantL", ProceduralMeshes.GetCone(0.21f, 0.15f, 0.78f, 12), new Vector3(0f, -0.39f, 0f), Vector3.one, whitePants);
            Box(rig.legL, "ShoeL", new Vector3(0f, -0.82f, 0.04f), new Vector3(0.13f, 0.11f, 0.25f), blackTop);

            rig.legR = new GameObject("LegR").transform; rig.legR.SetParent(rig.body, false); rig.legR.localPosition = new Vector3(0.14f, 0.88f, 0f);
            ProceduralMeshes.AttachMesh(rig.legR, "PantR", ProceduralMeshes.GetCone(0.21f, 0.15f, 0.78f, 12), new Vector3(0f, -0.39f, 0f), Vector3.one, whitePants);
            Box(rig.legR, "ShoeR", new Vector3(0f, -0.82f, 0.04f), new Vector3(0.13f, 0.11f, 0.25f), blackTop);

            // Translucent cyan Infinity Barrier Sphere!
            Shader trSh = Shader.Find("Standard");
            Material infMat = new Material(trSh);
            infMat.SetFloat("_Mode", 3f);
            infMat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            infMat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            infMat.SetInt("_ZWrite", 0);
            infMat.EnableKeyword("_ALPHABLEND_ON");
            infMat.EnableKeyword("_EMISSION");
            infMat.renderQueue = 3050;
            infMat.color = new Color(0.45f, 0.85f, 1.0f, 0.22f);
            infMat.SetColor("_EmissionColor", new Color(0.28f, 0.72f, 1.0f) * 1.15f);
            GameObject infGo = Sph(rig.root.transform, "InfinityBarrier", new Vector3(0f, 1.15f, 0f), Vector3.one * 2.55f, infMat, false);
            rig.infinitySphere = infGo.transform;
            rig.infinityRen = infGo.GetComponent<Renderer>();
            rig.dynamicMats.Add(infMat);

            // Swirling cyan-white Falling Blossom Emotion (落花之情) aura ring
            GameObject fbRing = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(fbRing.GetComponent<Collider>());
            fbRing.name = "FallingBlossomAura";
            fbRing.transform.SetParent(rig.root.transform, false);
            fbRing.transform.localPosition = new Vector3(0f, 0.14f, 0f);
            fbRing.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            fbRing.transform.localScale = Vector3.one * 4.2f;
            Material fbMat = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
            fbMat.SetColor("_Color", new Color(0.35f, 0.92f, 1.0f));
            fbMat.SetColor("_InnerColor", new Color(1.0f, 1.0f, 1.0f));
            fbRing.GetComponent<Renderer>().sharedMaterial = fbMat;
            fbRing.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            fbRing.SetActive(false);
            rig.auraRing = fbRing.transform;
            rig.dynamicMats.Add(fbMat);

            // Contact shadow
            GameObject sh = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(sh.GetComponent<Collider>());
            sh.transform.SetParent(rig.root.transform, false);
            sh.transform.localPosition = new Vector3(0f, 0.02f, 0f);
            sh.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            sh.transform.localScale = Vector3.one * 1.65f;
            sh.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.GetBlobShadowMaterial();
            sh.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            return rig;
        }

        // -------------------------------------------------------------------
        // 5. 八握剑异戒神将·魔虚罗 (Mahoraga) 3.3m Tall Rig + Blender FBX Head & Wheel
        // -------------------------------------------------------------------
        public static ShinjukuCharRig CreateMahoraga()
        {
            ShinjukuCharRig rig = new ShinjukuCharRig();
            rig.root = new GameObject("Mahoraga");
            Material paleM = ProceduralMaterials.Solid(0xeef2fa, 0.42f, 0.08f);
            Material darkCloth = ProceduralMaterials.Solid(0x1e1d26, 0.78f, 0.04f);
            Material goldM = ProceduralMaterials.Solid(0xe8b838, 0.25f, 0.88f, 0xffc840, 0.42f);
            Material posSwordM = ProceduralMaterials.Unlit(0xfff4c2, 2.2f);

            rig.body = new GameObject("Body").transform;
            rig.body.SetParent(rig.root.transform, false);

            // Towering muscular torso
            Cap(rig.body, "Chest", new Vector3(0f, 2.05f, 0f), new Vector3(1.18f, 0.68f, 0.68f), paleM);
            Cap(rig.body, "Waist", new Vector3(0f, 1.48f, 0f), new Vector3(0.76f, 0.42f, 0.50f), paleM);
            Box(rig.body, "Loincloth", new Vector3(0f, 1.15f, 0f), new Vector3(0.84f, 0.62f, 0.56f), darkCloth);

            // Blender high-poly elongated eyeless winged head!
            rig.head = new GameObject("Head").transform;
            rig.head.SetParent(rig.body, false);
            rig.head.localPosition = new Vector3(0f, 2.66f, 0.04f);
            ProceduralMeshes.AttachModel(rig.head, "MahoHeadFbx", "jjk_mahoraga_head", Vector3.zero, Vector3.one * 0.92f, paleM,
                default, true, ProceduralMeshes.GetSmoothSphere(18, 12));

            // Floating rotatable golden Eight-Handled Dharma Wheel!
            rig.wheelPivot = new GameObject("WheelPivot").transform;
            rig.wheelPivot.SetParent(rig.root.transform, false);
            rig.wheelPivot.localPosition = new Vector3(0f, 3.65f, -0.05f);
            ProceduralMeshes.AttachModel(rig.wheelPivot, "MahoWheelFbx", "jjk_mahoraga_wheel", Vector3.zero, Vector3.one * 0.95f, goldM,
                default, true, ProceduralMeshes.GetSmoothSphere(16, 10));

            // Massive arms + Right-arm Sword of Extermination
            rig.armL = new GameObject("ArmL").transform; rig.armL.SetParent(rig.body, false); rig.armL.localPosition = new Vector3(-0.78f, 2.38f, 0f);
            Cap(rig.armL, "ArmLM", new Vector3(-0.08f, -0.45f, 0f), new Vector3(0.32f, 0.56f, 0.32f), paleM);

            rig.armR = new GameObject("ArmR").transform; rig.armR.SetParent(rig.body, false); rig.armR.localPosition = new Vector3(0.78f, 2.38f, 0f);
            Cap(rig.armR, "ArmRM", new Vector3(0.08f, -0.45f, 0f), new Vector3(0.32f, 0.56f, 0.32f), paleM);
            rig.swordPivot = new GameObject("SwordOfExtermination").transform;
            rig.swordPivot.SetParent(rig.armR, false);
            rig.swordPivot.localPosition = new Vector3(0.18f, -0.78f, 0.58f);
            Box(rig.swordPivot, "Wrap", new Vector3(0f, 0f, -0.2f), new Vector3(0.24f, 0.14f, 0.45f), darkCloth);
            Box(rig.swordPivot, "Blade", new Vector3(0f, 0f, 0.85f), new Vector3(0.18f, 0.08f, 1.95f), posSwordM, default, false);

            // Muscular legs
            rig.legL = new GameObject("LegL").transform; rig.legL.SetParent(rig.body, false); rig.legL.localPosition = new Vector3(-0.32f, 1.18f, 0f);
            Cap(rig.legL, "LegLM", new Vector3(0f, -0.56f, 0f), new Vector3(0.34f, 0.62f, 0.34f), paleM);
            rig.legR = new GameObject("LegR").transform; rig.legR.SetParent(rig.body, false); rig.legR.localPosition = new Vector3(0.32f, 1.18f, 0f);
            Cap(rig.legR, "LegRM", new Vector3(0f, -0.56f, 0f), new Vector3(0.34f, 0.62f, 0.34f), paleM);

            return rig;
        }

        // -------------------------------------------------------------------
        // 6. 嵌合兽·颚吐 (Merged Beast Agito) 3.1m Tall Rig + Blender FBX Body
        // -------------------------------------------------------------------
        public static ShinjukuCharRig CreateAgito()
        {
            ShinjukuCharRig rig = new ShinjukuCharRig();
            rig.root = new GameObject("MergedBeastAgito");
            Material chimeraM = ProceduralMaterials.Solid(0x282034, 0.52f, 0.25f, 0x3b285c, 0.22f);
            Material elecM = ProceduralMaterials.Unlit(0x5ae8ff, 2.2f);

            rig.body = new GameObject("Body").transform;
            rig.body.SetParent(rig.root.transform, false);
            rig.body.localPosition = new Vector3(0f, 1.05f, 0f);

            // Blender high-poly winged horned chimera upper body & serpentine tail!
            ProceduralMeshes.AttachModel(rig.body, "AgitoBodyFbx", "jjk_agito_body", Vector3.zero, Vector3.one * 0.96f, chimeraM,
                default, true, ProceduralMeshes.GetSmoothCapsule(16, 6));

            // Glowing electric eyes / Nue lightning nodes
            Sph(rig.body, "EyeGlowL", new Vector3(-0.14f, 1.85f, 0.52f), Vector3.one * 0.11f, elecM, false);
            Sph(rig.body, "EyeGlowR", new Vector3(0.14f, 1.85f, 0.52f), Vector3.one * 0.11f, elecM, false);

            rig.legL = new GameObject("LegL").transform; rig.legL.SetParent(rig.root.transform, false); rig.legL.localPosition = new Vector3(-0.30f, 1.15f, 0f);
            Cap(rig.legL, "LegLM", new Vector3(0f, -0.55f, 0f), new Vector3(0.24f, 0.56f, 0.26f), chimeraM);
            rig.legR = new GameObject("LegR").transform; rig.legR.SetParent(rig.root.transform, false); rig.legR.localPosition = new Vector3(0.30f, 1.15f, 0f);
            Cap(rig.legR, "LegRM", new Vector3(0f, -0.55f, 0f), new Vector3(0.24f, 0.56f, 0.26f), chimeraM);

            // Emerald RCT healing halo beneath Agito
            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(ring.GetComponent<Collider>());
            ring.transform.SetParent(rig.root.transform, false);
            ring.transform.localPosition = new Vector3(0f, 0.08f, 0f);
            ring.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            ring.transform.localScale = Vector3.one * 2.8f;
            Material rm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
            rm.SetColor("_Color", new Color(0.25f, 0.96f, 0.62f));
            rm.SetColor("_InnerColor", new Color(0.45f, 0.92f, 1.0f));
            ring.GetComponent<Renderer>().sharedMaterial = rm;
            ring.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            rig.auraRing = ring.transform;
            rig.dynamicMats.Add(rm);

            return rig;
        }

        // -------------------------------------------------------------------
        // 7. 伏魔御厨子 (Malevolent Shrine) Blender FBX + Blood Rune Floor
        // -------------------------------------------------------------------
        public static GameObject CreateMalevolentShrine(out Material runeMat)
        {
            GameObject go = new GameObject("MalevolentShrineRoot");
            Material shrineM = ProceduralMaterials.Pbr("wood_plank", 0x3a181c, 2f, 2f, 0.42f, 0.16f);
            shrineM.EnableKeyword("_EMISSION");
            shrineM.SetColor("_EmissionColor", new Color(0.38f, 0.04f, 0.06f));
            ProceduralMeshes.AttachModel(go.transform, "ShrineFbx", "jjk_malevolent_shrine", Vector3.zero, Vector3.one * 1.15f, shrineM,
                default, true, ProceduralMeshes.GetCone(4.5f, 0.4f, 9f, 8));

            GameObject lg = new GameObject("ShrineAltarLight");
            lg.transform.SetParent(go.transform, false);
            lg.transform.localPosition = new Vector3(0f, 4.2f, 0f);
            Light l = lg.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = new Color(1.0f, 0.18f, 0.22f);
            l.intensity = 7.5f;
            l.range = 38f;

            GameObject rune = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(rune.GetComponent<Collider>());
            rune.transform.SetParent(go.transform, false);
            rune.transform.localPosition = new Vector3(0f, 0.08f, 0f);
            rune.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            rune.transform.localScale = Vector3.one * 58f;
            runeMat = ProceduralMaterials.FromShader("Shaders/WarGodEnemyRune");
            if (runeMat.HasProperty("_Color")) runeMat.SetColor("_Color", new Color(0.95f, 0.10f, 0.16f));
            if (runeMat.HasProperty("_Progress")) runeMat.SetFloat("_Progress", 1f);
            if (runeMat.HasProperty("_Alpha")) runeMat.SetFloat("_Alpha", 0.55f);
            rune.GetComponent<Renderer>().sharedMaterial = runeMat;
            rune.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            return go;
        }

        // -------------------------------------------------------------------
        // 8. Shinjuku Skyscraper Rooftop Night City + Bustling Traffic Streets
        // -------------------------------------------------------------------
        public static ShinjukuRooftopView BuildShinjukuRooftop()
        {
            ShinjukuRooftopView view = new ShinjukuRooftopView();
            view.root = new GameObject("ShinjukuRooftopEnv");

            Material concreteM = ProceduralMaterials.Pbr("stone_wall", 0x5c5e6a, 4f, 4f, 0.28f, 0.08f);
            Material ironM = ProceduralMaterials.Pbr("rust_iron", 0x3b3e48, 2f, 2f, 0.45f, 0.72f);
            Material redBeacon = ProceduralMaterials.Unlit(0xff2828, 3.0f);
            Material roadM = ProceduralMaterials.Solid(0x161820, 0.75f, 0.05f);

            // Player rooftop slab (y = 0) & building tower shaft going down to street level (-50m)
            Box(view.root.transform, "HeroRoofSlab", new Vector3(0f, -0.5f, 0f), new Vector3(24f, 1.0f, 24f), concreteM);
            Material heroTowerM = ProceduralMaterials.Textured("bldg_hero", GetSkyscraperWindowTexture(0), 0xffffff, 0.35f, 0.2f, true, 1f);
            view.dynamicMats.Add(heroTowerM);
            Box(view.root.transform, "HeroTowerShaft", new Vector3(0f, -26f, 0f), new Vector3(23f, 50f, 23f), heroTowerM, default, false);

            // Rooftop parapet railings, HVAC units, vents, water tank & red aircraft warning lights
            Box(view.root.transform, "ParapetN", new Vector3(0f, 0.55f, -11.7f), new Vector3(24f, 1.1f, 0.6f), ironM);
            Box(view.root.transform, "ParapetS", new Vector3(0f, 0.55f, 11.7f), new Vector3(24f, 1.1f, 0.6f), ironM);
            Box(view.root.transform, "ParapetW", new Vector3(-11.7f, 0.55f, 0f), new Vector3(0.6f, 1.1f, 24f), ironM);
            Box(view.root.transform, "ParapetE", new Vector3(11.7f, 0.55f, 0f), new Vector3(0.6f, 1.1f, 24f), ironM);
            Box(view.root.transform, "HvacA", new Vector3(-7.2f, 0.9f, 6.2f), new Vector3(3.4f, 1.8f, 2.2f), ironM);
            Box(view.root.transform, "HvacB", new Vector3(7.6f, 1.1f, 5.4f), new Vector3(2.8f, 2.2f, 3.6f), concreteM);
            Box(view.root.transform, "WaterTank", new Vector3(-7.8f, 2.2f, -6.8f), new Vector3(2.8f, 2.4f, 2.8f), concreteM);
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    Sph(view.root.transform, "WarnBeacon", new Vector3(sx * 11.5f, 1.45f, sz * 11.5f), Vector3.one * 0.45f, redBeacon, false);

            // Opposite skyscraper (z = -78m) at matching rooftop height (y = 0) with glowing Purple Orb!
            Material oppTowerM = ProceduralMaterials.Textured("bldg_opp", GetSkyscraperWindowTexture(1), 0xffffff, 0.3f, 0.25f, true, 1f);
            view.dynamicMats.Add(oppTowerM);
            Box(view.root.transform, "OppRoofSlab", new Vector3(0f, -0.5f, -78f), new Vector3(26f, 1.0f, 24f), concreteM);
            Box(view.root.transform, "OppTowerShaft", new Vector3(0f, -26f, -78f), new Vector3(25f, 50f, 23f), oppTowerM, default, false);
            Box(view.root.transform, "OppAntenna", new Vector3(0f, 4.5f, -86f), new Vector3(0.4f, 9f, 0.4f), ironM);

            view.purpleBeaconMat = new Material(Shader.Find("Unlit/Color"));
            view.purpleBeaconMat.color = new Color(0.76f, 0.28f, 1.0f);
            view.dynamicMats.Add(view.purpleBeaconMat);
            view.purpleBeaconOrb = Sph(view.root.transform, "OppPurpleOrb", new Vector3(0f, 2.4f, -76.5f), Vector3.one * 3.2f, view.purpleBeaconMat, false);

            Material haloMat = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
            haloMat.SetColor("_Color", new Color(0.78f, 0.22f, 1.0f));
            haloMat.SetColor("_InnerColor", new Color(1.0f, 0.80f, 1.0f));
            view.dynamicMats.Add(haloMat);
            view.purpleBeaconHalo = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(view.purpleBeaconHalo.GetComponent<Collider>());
            view.purpleBeaconHalo.transform.SetParent(view.root.transform, false);
            view.purpleBeaconHalo.transform.localPosition = new Vector3(0f, 2.4f, -75.0f);
            view.purpleBeaconHalo.transform.localScale = Vector3.one * 10.5f;
            view.purpleBeaconHalo.GetComponent<Renderer>().sharedMaterial = haloMat;
            view.purpleBeaconHalo.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            GameObject pLightGo = new GameObject("OppPurpleLight");
            pLightGo.transform.SetParent(view.root.transform, false);
            pLightGo.transform.localPosition = new Vector3(0f, 3.2f, -74.5f);
            view.purpleBeaconLight = pLightGo.AddComponent<Light>();
            view.purpleBeaconLight.type = LightType.Point;
            view.purpleBeaconLight.color = new Color(0.80f, 0.30f, 1.0f);
            view.purpleBeaconLight.intensity = 4.2f;
            view.purpleBeaconLight.range = 65f;

            // Ground city avenues (y = -48m)
            Box(view.root.transform, "CityGround", new Vector3(0f, -49f, 0f), new Vector3(520f, 2f, 520f), roadM, default, false);
            Material laneGlow = ProceduralMaterials.Unlit(0xffe09a, 1.3f);
            for (int l = -2; l <= 2; l++)
            {
                if (l == 0) continue;
                Box(view.root.transform, "AveZ_" + l, new Vector3(l * 46f, -47.9f, 0f), new Vector3(0.5f, 0.1f, 380f), laneGlow, default, false);
                Box(view.root.transform, "AveX_" + l, new Vector3(0f, -47.9f, l * 46f), new Vector3(380f, 0.1f, 0.5f), laneGlow, default, false);
            }

            // 58 densely packed Shinjuku skyscrapers with neon billboards encircling the horizon
            System.Random rng = new System.Random(20241224);
            Material[] winMats = new Material[4];
            for (int v = 0; v < 4; v++)
            {
                winMats[v] = ProceduralMaterials.Textured("bldg_v" + v, GetSkyscraperWindowTexture(v), 0xffffff, 0.32f, 0.25f, true, 1f);
                view.dynamicMats.Add(winMats[v]);
            }
            int[] neonHex = new int[] { 0x3ad6ff, 0xff42a6, 0xffbe38, 0xa864ff, 0xff3b4a };

            for (int i = 0; i < 58; i++)
            {
                float ang = (i / 58f) * Mathf.PI * 2f + ((float)rng.NextDouble() - 0.5f) * 0.08f;
                float dist = 56f + (float)rng.NextDouble() * 110f;
                float bx = Mathf.Cos(ang) * dist;
                float bz = Mathf.Sin(ang) * dist;
                // Keep clear corridor directly between Sukuna rooftop (0,0,0) and Gojo rooftop (0,0,-78)
                if (Mathf.Abs(bx) < 22f && bz < 18f && bz > -98f) continue;

                float bw = 12f + (float)rng.NextDouble() * 16f;
                float bd = 12f + (float)rng.NextDouble() * 16f;
                float bh = 42f + (float)rng.NextDouble() * 68f;
                Box(view.root.transform, "SkyTower_" + i, new Vector3(bx, -48f + bh * 0.5f, bz), new Vector3(bw, bh, bd), winMats[i % 4], default, false);
                Sph(view.root.transform, "TowerBeacon_" + i, new Vector3(bx, -48f + bh + 1.1f, bz), Vector3.one * 0.65f, redBeacon, false);

                if (i % 3 == 0)
                {
                    Material signM = ProceduralMaterials.Unlit(neonHex[i % neonHex.Length], 1.8f);
                    Box(view.root.transform, "NeonSign_" + i, new Vector3(bx, -48f + bh * 0.68f, bz + bd * 0.52f), new Vector3(bw * 0.62f, 3.8f, 0.45f), signM, default, false);
                }
            }

            // 64 animated bustling traffic light streaks (white headlights + red taillights) below!
            Material headM = ProceduralMaterials.Unlit(0xfff4c8, 2.4f);
            Material tailM = ProceduralMaterials.Unlit(0xff2a36, 2.4f);
            for (int c = 0; c < 64; c++)
            {
                bool alongX = (c % 2 == 0);
                float dir = (c % 4 < 2) ? 1f : -1f;
                float laneIdx = ((c / 4) % 4) - 1.5f;
                float laneCoord = laneIdx * 42f + dir * 3.5f;
                float pos = ((float)rng.NextDouble() * 2f - 1f) * 160f;
                float spd = 18f + (float)rng.NextDouble() * 16f;

                GameObject carGo = Box(view.root.transform, "TrafficCar_" + c,
                    alongX ? new Vector3(pos, -47.2f, laneCoord) : new Vector3(laneCoord, -47.2f, pos),
                    alongX ? new Vector3(4.2f, 0.65f, 1.4f) : new Vector3(1.4f, 0.65f, 4.2f),
                    dir > 0 ? headM : tailM, default, false);

                view.cars.Add(new ShinjukuTrafficCar
                {
                    tf = carGo.transform,
                    alongX = alongX,
                    dir = dir,
                    laneCoord = laneCoord,
                    pos = pos,
                    speed = spd,
                    limit = 165f
                });
            }

            return view;
        }

        // -------------------------------------------------------------------
        // 9. Shinjuku Ruined Battlefield (matching ShinjukuEngine obstacles!)
        // -------------------------------------------------------------------
        public static GameObject BuildShinjukuRuins(List<ShinjukuRuinPillar> pillars)
        {
            GameObject root = new GameObject("ShinjukuRuinsEnv");
            Material groundM = ProceduralMaterials.Pbr("cobble", 0x46424a, 14f, 14f, 0.24f, 0.10f);
            Material concM = ProceduralMaterials.Pbr("stone_wall", 0x625e68, 2f, 2f, 0.22f, 0.10f);
            Material steelM = ProceduralMaterials.Pbr("rust_iron", 0x4a464e, 2f, 2f, 0.42f, 0.72f);

            // Cracked scorched asphalt ground
            GameObject fl = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Object.Destroy(fl.GetComponent<Collider>());
            fl.transform.SetParent(root.transform, false);
            fl.transform.localPosition = new Vector3(0f, -0.25f, 0f);
            fl.transform.localScale = new Vector3(68f, 0.5f, 68f);
            fl.GetComponent<Renderer>().sharedMaterial = groundM;

            // Exact obstacle ruin chunks matching ShinjukuEngine.pillars!
            if (pillars != null)
            {
                for (int i = 0; i < pillars.Count; i++)
                {
                    ShinjukuRuinPillar pl = pillars[i];
                    GameObject go = new GameObject("RuinPillar_" + i);
                    go.transform.SetParent(root.transform, false);
                    go.transform.localPosition = new Vector3(pl.x, 0f, pl.z);
                    go.transform.localEulerAngles = new Vector3(0f, i * 47f, 0f);
                    ProceduralMeshes.AttachModel(go.transform, "Chunk", "jjk_shinjuku_ruin_chunk", Vector3.zero,
                        Vector3.one * (pl.r / 1.9f), concM, default, true, ProceduralMeshes.GetCone(1.8f, 1.0f, 3.8f, 7));
                }
            }

            // Perimeter broken skyscraper husks & distant Shinjuku night silhouettes
            System.Random rng = new System.Random(12242);
            Material winM = ProceduralMaterials.Textured("ruin_sky", GetSkyscraperWindowTexture(3), 0x808090, 0.35f, 0.2f, true, 1f);
            for (int i = 0; i < 24; i++)
            {
                float a = (i / 24f) * Mathf.PI * 2f;
                float r = 40f + (float)rng.NextDouble() * 34f;
                float h = 16f + (float)rng.NextDouble() * 38f;
                Box(root.transform, "BrokenTower_" + i, new Vector3(Mathf.Cos(a) * r, h * 0.45f - 2f, Mathf.Sin(a) * r),
                    new Vector3(9f + (i % 3) * 3f, h, 8f + (i % 4) * 2f), (i % 2 == 0) ? concM : winM,
                    new Vector3(((float)rng.NextDouble() - 0.5f) * 8f, -a * Mathf.Rad2Deg, ((float)rng.NextDouble() - 0.5f) * 8f), false);
            }
            for (int i = 0; i < 16; i++)
            {
                float a = (i / 16f) * Mathf.PI * 2f + 0.14f;
                float r = 24f + (float)rng.NextDouble() * 6f;
                Box(root.transform, "Debris_" + i, new Vector3(Mathf.Cos(a) * r, 0.38f, Mathf.Sin(a) * r),
                    new Vector3(2.2f, 0.85f, 1.6f), steelM, new Vector3(12f, i * 63f, -8f), true);
            }

            return root;
        }

        // -------------------------------------------------------------------
        // 10. Five-Gojo Bisected Two-Piece Corpse (五条悟腰斩两节尸体)
        // -------------------------------------------------------------------
        public static GameObject CreateGojoBisectedCorpse()
        {
            GameObject root = new GameObject("GojoBisectedCorpse");
            Material skinM = ProceduralMaterials.Solid(0xeed8cf, 0.55f, 0f);
            Material blackTop = ProceduralMaterials.Solid(0x141418, 0.60f, 0.10f);
            Material whitePants = ProceduralMaterials.Solid(0xebeef4, 0.74f, 0.05f);
            Material whiteHair = ProceduralMaterials.Solid(0xeef3ff, 0.48f, 0.08f);
            Material goreM = ProceduralMaterials.Solid(0x4a0810, 0.42f, 0.08f);
            Material bloodPoolM = ProceduralMaterials.Solid(0x3a050b, 0.25f, 0.18f);
            Material cutScarM = ProceduralMaterials.Unlit(0xffd2d8, 1.4f);

            // Dark crimson ground blood pool beneath the bisection
            GameObject pool = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Object.Destroy(pool.GetComponent<Collider>());
            pool.transform.SetParent(root.transform, false);
            pool.transform.localPosition = new Vector3(0.18f, 0.02f, 0.05f);
            pool.transform.localScale = new Vector3(3.6f, 0.02f, 3.2f);
            pool.GetComponent<Renderer>().sharedMaterial = bloodPoolM;
            pool.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            // Lingering World-Cutting Slash line etched on the asphalt between the two halves
            Box(root.transform, "SpatialCutScar", new Vector3(0.15f, 0.03f, 0.02f), new Vector3(4.8f, 0.02f, 0.09f), cutScarM, new Vector3(0f, -14f, 0f), false);

            // Upper Half (head + black top + sprawled arms) fallen forward/angled
            GameObject upper = new GameObject("GojoUpperHalf");
            upper.transform.SetParent(root.transform, false);
            upper.transform.localPosition = new Vector3(-0.08f, 0.24f, 1.15f);
            upper.transform.localEulerAngles = new Vector3(-86f, 18f, 0f);
            Cap(upper.transform, "Chest", new Vector3(0f, 0.34f, 0f), new Vector3(0.46f, 0.32f, 0.27f), blackTop);
            GameObject cutU = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Object.Destroy(cutU.GetComponent<Collider>());
            cutU.transform.SetParent(upper.transform, false);
            cutU.transform.localPosition = new Vector3(0f, 0.02f, 0f);
            cutU.transform.localScale = new Vector3(0.42f, 0.04f, 0.26f);
            cutU.GetComponent<Renderer>().sharedMaterial = goreM;
            // Head + white hair
            Transform h = new GameObject("Head").transform; h.SetParent(upper.transform, false); h.localPosition = new Vector3(0f, 0.72f, 0f);
            Sph(h, "Cranium", Vector3.zero, new Vector3(0.32f, 0.35f, 0.31f), skinM);
            for (int i = 0; i < 9; i++)
            {
                float a = (i / 8f - 0.5f) * 2.3f;
                ProceduralMeshes.AttachMesh(h, "Hair_" + i, ProceduralMeshes.GetCone(0.065f, 0.012f, 0.26f, 7),
                    new Vector3(Mathf.Sin(a) * 0.14f, 0.16f, -0.02f - Mathf.Abs(a) * 0.05f), Vector3.one, whiteHair,
                    new Vector3(-18f + (i % 2) * 14f, a * 20f, -a * 28f));
            }
            // Sprawled arms
            Cap(upper.transform, "ArmL", new Vector3(-0.38f, 0.42f, 0.02f), new Vector3(0.14f, 0.34f, 0.14f), blackTop, new Vector3(0f, 0f, -48f));
            Cap(upper.transform, "ArmR", new Vector3(0.40f, 0.40f, 0.02f), new Vector3(0.14f, 0.34f, 0.14f), blackTop, new Vector3(0f, 0f, 54f));

            // Lower Half (white belt + baggy white trousers + black shoes) separated ~1.8m away
            GameObject lower = new GameObject("GojoLowerHalf");
            lower.transform.SetParent(root.transform, false);
            lower.transform.localPosition = new Vector3(0.48f, 0.22f, -0.95f);
            lower.transform.localEulerAngles = new Vector3(88f, -22f, 12f);
            Box(lower.transform, "Belt", new Vector3(0f, 0.02f, 0f), new Vector3(0.46f, 0.10f, 0.29f), whitePants);
            GameObject cutL = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Object.Destroy(cutL.GetComponent<Collider>());
            cutL.transform.SetParent(lower.transform, false);
            cutL.transform.localPosition = new Vector3(0f, 0.08f, 0f);
            cutL.transform.localScale = new Vector3(0.42f, 0.04f, 0.26f);
            cutL.GetComponent<Renderer>().sharedMaterial = goreM;
            ProceduralMeshes.AttachMesh(lower.transform, "PantL", ProceduralMeshes.GetCone(0.21f, 0.15f, 0.78f, 10), new Vector3(-0.14f, -0.38f, 0f), Vector3.one, whitePants);
            ProceduralMeshes.AttachMesh(lower.transform, "PantR", ProceduralMeshes.GetCone(0.21f, 0.15f, 0.78f, 10), new Vector3(0.14f, -0.38f, 0f), Vector3.one, whitePants);
            Box(lower.transform, "ShoeL", new Vector3(-0.14f, -0.80f, 0.04f), new Vector3(0.13f, 0.11f, 0.25f), blackTop);
            Box(lower.transform, "ShoeR", new Vector3(0.14f, -0.80f, 0.04f), new Vector3(0.13f, 0.11f, 0.25f), blackTop);

            root.SetActive(false);
            return root;
        }

        // -------------------------------------------------------------------
        // 11. 雷神 · 鹿紫云一 (Hajime Kashimo) 3D Rig — JJK Ch. 237 Dive Style
        // -------------------------------------------------------------------
        private static Texture2D GetKashimoFaceTexture()
        {
            if (_kashimoFaceTex != null) return _kashimoFaceTex;
            int w = 256, h = 256;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color skin = new Color(0.95f, 0.85f, 0.78f);
            Color ink = new Color(0.10f, 0.12f, 0.16f);
            Color cyanEye = new Color(0.32f, 0.92f, 1.0f);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)(w - 1) - 0.5f;
                    float v = y / (float)(h - 1);
                    Color c = skin;
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float eu = (u - s * 0.15f) / 0.085f;
                        float ev = (v - 0.56f) / 0.040f;
                        if (eu * eu + ev * ev < 1f) c = ink;
                        float iru = (u - s * 0.15f) / 0.038f;
                        float irv = (v - 0.56f) / 0.028f;
                        if (iru * iru + irv * irv < 1f) c = cyanEye;
                        // Signature dark jagged lightning cheek marks
                        if (Mathf.Abs(u - s * 0.22f) < 0.035f && v > 0.40f && v < 0.50f) c = ink;
                    }
                    // Wild confident grin
                    float grin = 0.28f + u * u * 2.2f;
                    if (Mathf.Abs(u) < 0.17f && Mathf.Abs(v - grin) < 0.015f) c = ink;
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            _kashimoFaceTex = tex;
            return tex;
        }

        public static ShinjukuCharRig CreateKashimo()
        {
            ShinjukuCharRig rig = new ShinjukuCharRig();
            rig.root = new GameObject("HajimeKashimo");
            Material skinM = ProceduralMaterials.Solid(0xf2d9cc, 0.50f, 0f);
            Material whiteHaori = ProceduralMaterials.Solid(0xe4e2f2, 0.72f, 0.04f); // 冷紫灰白道服
            Material navyWrap = ProceduralMaterials.Solid(0x38364a, 0.65f, 0.12f);   // 深灰紫腰带/领口
            Material bandageWhite = ProceduralMaterials.Solid(0xf0f2f8, 0.78f, 0.02f);
            Material tabiDark = ProceduralMaterials.Solid(0x242838, 0.60f, 0.12f);
            Material cyanHair = ProceduralMaterials.Solid(0x7ce6c6, 0.38f, 0.10f, 0x4ceeff, 0.28f); // 薄荷青双髻发
            Material staffM = ProceduralMaterials.Solid(0x9c1824, 0.32f, 0.42f);     // 深沉朱红如意棒
            Material staffBandM = ProceduralMaterials.Solid(0x242028, 0.35f, 0.72f);
            Material staffGoldM = ProceduralMaterials.Solid(0xdba840, 0.28f, 0.85f);
            Material elecM = ProceduralMaterials.Unlit(0x78f6ff, 3.0f);
            Material faceM = ProceduralMaterials.Textured("kashimo_face", GetKashimoFaceTexture(), 0xffffff, 0.45f, 0f, false, 1f);
            rig.dynamicMats.Add(faceM);

            rig.body = new GameObject("Body").transform;
            rig.body.SetParent(rig.root.transform, false);

            // White-lavender kimono haori top + deep slate collar & obi sash
            Cap(rig.body, "Chest", new Vector3(0f, 1.22f, 0f), new Vector3(0.48f, 0.34f, 0.29f), whiteHaori);
            Box(rig.body, "CollarL", new Vector3(-0.08f, 1.26f, 0.13f), new Vector3(0.08f, 0.34f, 0.04f), navyWrap, new Vector3(0f, 0f, -18f));
            Box(rig.body, "CollarR", new Vector3(0.08f, 1.26f, 0.13f), new Vector3(0.08f, 0.34f, 0.04f), navyWrap, new Vector3(0f, 0f, 18f));
            Box(rig.body, "ObiSash", new Vector3(0f, 0.94f, 0f), new Vector3(0.48f, 0.16f, 0.30f), navyWrap);

            // Head container with swap between normal twin-bun head and MBA Peashooter cannon head!
            rig.head = new GameObject("Head").transform;
            rig.head.SetParent(rig.body, false);
            rig.head.localPosition = new Vector3(0f, 1.60f, 0f);

            rig.normalHeadRoot = new GameObject("NormalHeadRoot").transform;
            rig.normalHeadRoot.SetParent(rig.head, false);
            Sph(rig.normalHeadRoot, "Cranium", Vector3.zero, new Vector3(0.32f, 0.35f, 0.31f), skinM);
            Box(rig.normalHeadRoot, "FacePlate", new Vector3(0f, 0f, 0.155f), new Vector3(0.24f, 0.24f, 0.02f), faceM, new Vector3(0f, 180f, 0f), false);
            ProceduralMeshes.AttachModel(rig.normalHeadRoot, "KashimoHairFbx", "jjk_kashimo_hair", Vector3.zero, Vector3.one * 0.98f, cyanHair,
                default, true, ProceduralMeshes.GetSmoothSphere(14, 10));

            // Mythical Beast Amber (幻兽琥珀) Peashooter (豌豆射手) Cannon Head!
            Material peaM = new Material(Shader.Find("Standard"));
            peaM.color = new Color(0.56f, 0.97f, 1.0f);
            peaM.EnableKeyword("_EMISSION");
            peaM.SetColor("_EmissionColor", new Color(0.40f, 0.95f, 1.0f) * 2.1f);
            peaM.SetFloat("_Glossiness", 0.78f);
            peaM.SetFloat("_Metallic", 0.20f);
            rig.dynamicMats.Add(peaM);

            rig.peashooterHeadRoot = new GameObject("PeashooterHeadRoot").transform;
            rig.peashooterHeadRoot.SetParent(rig.head, false);
            ProceduralMeshes.AttachModel(rig.peashooterHeadRoot, "PeashooterFbx", "jjk_kashimo_peashooter", Vector3.zero, Vector3.one * 1.08f, peaM,
                default, true, ProceduralMeshes.GetSmoothSphere(14, 10));
            // Dark recessed bore + glowing cyan plasma core inside the tubular muzzle
            Material boreM = ProceduralMaterials.Solid(0x0a1628, 0.30f, 0.20f);
            GameObject bore = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Object.Destroy(bore.GetComponent<Collider>());
            bore.name = "MuzzleBore";
            bore.transform.SetParent(rig.peashooterHeadRoot, false);
            bore.transform.localPosition = new Vector3(0f, -0.02f, 0.56f);
            bore.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            bore.transform.localScale = new Vector3(0.24f, 0.04f, 0.24f);
            bore.GetComponent<Renderer>().sharedMaterial = boreM;
            bore.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            Material muzzleCoreM = ProceduralMaterials.Unlit(0xe6ffff, 3.6f);
            rig.peashooterMuzzle = Sph(rig.peashooterHeadRoot, "MuzzleCore", new Vector3(0f, -0.02f, 0.58f), Vector3.one * 0.16f, muzzleCoreM, false).transform;
            Box(rig.peashooterHeadRoot, "PeaEyeL", new Vector3(-0.10f, 0.16f, 0.22f), new Vector3(0.08f, 0.032f, 0.03f), muzzleCoreM, new Vector3(0f, 0f, 16f), false);
            Box(rig.peashooterHeadRoot, "PeaEyeR", new Vector3(0.10f, 0.16f, 0.22f), new Vector3(0.08f, 0.032f, 0.03f), muzzleCoreM, new Vector3(0f, 0f, -16f), false);
            rig.peashooterHeadRoot.gameObject.SetActive(false);

            // Mythical Beast Amber (幻兽琥珀) progressive morphing crest & dorsal lightning spines!
            Material mbaM = new Material(Shader.Find("Standard"));
            mbaM.color = new Color(0.45f, 0.95f, 1.0f);
            mbaM.EnableKeyword("_EMISSION");
            mbaM.SetColor("_EmissionColor", new Color(0.35f, 0.92f, 1.0f) * 2.2f);
            mbaM.SetFloat("_Glossiness", 0.72f);
            mbaM.SetFloat("_Metallic", 0.25f);
            rig.mbaMat = mbaM;
            rig.dynamicMats.Add(mbaM);
            rig.mbaMorphRoot = new GameObject("MbaMorphRoot").transform;
            rig.mbaMorphRoot.SetParent(rig.body, false);
            rig.mbaMorphRoot.localPosition = new Vector3(0f, 1.24f, 0f);
            rig.mbaMorphRoot.localScale = Vector3.one * 0.01f;
            ProceduralMeshes.AttachModel(rig.mbaMorphRoot, "MbaCrestFbx", "jjk_mba_crest", Vector3.zero, Vector3.one * 1.15f, mbaM,
                default, true, ProceduralMeshes.GetSmoothSphere(12, 8));
            rig.mbaMorphRoot.gameObject.SetActive(false);

            // Arms with billowing lavender-white sleeves & white bandage forearm wraps
            rig.armL = new GameObject("ArmL").transform; rig.armL.SetParent(rig.body, false); rig.armL.localPosition = new Vector3(-0.31f, 1.34f, 0f);
            Cap(rig.armL, "SleeveL", new Vector3(-0.04f, -0.18f, 0f), new Vector3(0.20f, 0.20f, 0.20f), whiteHaori);
            Box(rig.armL, "WrapL", new Vector3(-0.04f, -0.38f, 0f), new Vector3(0.13f, 0.22f, 0.13f), bandageWhite);
            Sph(rig.armL, "HandL", new Vector3(-0.04f, -0.52f, 0f), Vector3.one * 0.11f, skinM);

            rig.armR = new GameObject("ArmR").transform; rig.armR.SetParent(rig.body, false); rig.armR.localPosition = new Vector3(0.31f, 1.34f, 0f);
            Cap(rig.armR, "SleeveR", new Vector3(0.04f, -0.18f, 0f), new Vector3(0.20f, 0.20f, 0.20f), whiteHaori);
            Box(rig.armR, "WrapR", new Vector3(0.04f, -0.38f, 0f), new Vector3(0.13f, 0.22f, 0.13f), bandageWhite);
            Sph(rig.armR, "HandR", new Vector3(0.04f, -0.52f, 0f), Vector3.one * 0.11f, skinM);

            // Deep crimson Nyoi lightning staff with ornate bronze bands & gold spherical finials
            rig.swordPivot = new GameObject("KashimoStaff").transform;
            rig.swordPivot.SetParent(rig.armR, false);
            rig.swordPivot.localPosition = new Vector3(0.06f, -0.50f, 0.08f);
            rig.swordPivot.localEulerAngles = new Vector3(12f, 0f, 0f);
            Box(rig.swordPivot, "Shaft", Vector3.zero, new Vector3(0.075f, 0.075f, 3.1f), staffM);
            Box(rig.swordPivot, "BandF", new Vector3(0f, 0f, 1.24f), new Vector3(0.10f, 0.10f, 0.24f), staffBandM);
            Box(rig.swordPivot, "BandB", new Vector3(0f, 0f, -1.24f), new Vector3(0.10f, 0.10f, 0.24f), staffBandM);
            Sph(rig.swordPivot, "TipF", new Vector3(0f, 0f, 1.56f), Vector3.one * 0.20f, staffGoldM);
            Sph(rig.swordPivot, "TipB", new Vector3(0f, 0f, -1.56f), Vector3.one * 0.18f, staffGoldM);
            Sph(rig.swordPivot, "SparkF", new Vector3(0f, 0f, 1.66f), Vector3.one * 0.11f, elecM, false);

            // Baggy lavender-white hakama legs + white shin wraps + dark tabi boots
            rig.legL = new GameObject("LegL").transform; rig.legL.SetParent(rig.body, false); rig.legL.localPosition = new Vector3(-0.15f, 0.86f, 0f);
            ProceduralMeshes.AttachMesh(rig.legL, "HakamaL", ProceduralMeshes.GetCone(0.22f, 0.15f, 0.56f, 12), new Vector3(0f, -0.26f, 0f), Vector3.one, whiteHaori);
            Box(rig.legL, "ShinL", new Vector3(0f, -0.62f, 0f), new Vector3(0.14f, 0.26f, 0.14f), bandageWhite);
            Box(rig.legL, "BootL", new Vector3(0f, -0.80f, 0.05f), new Vector3(0.14f, 0.12f, 0.26f), tabiDark);

            rig.legR = new GameObject("LegR").transform; rig.legR.SetParent(rig.body, false); rig.legR.localPosition = new Vector3(0.15f, 0.86f, 0f);
            ProceduralMeshes.AttachMesh(rig.legR, "HakamaR", ProceduralMeshes.GetCone(0.22f, 0.15f, 0.56f, 12), new Vector3(0f, -0.26f, 0f), Vector3.one, whiteHaori);
            Box(rig.legR, "ShinR", new Vector3(0f, -0.62f, 0f), new Vector3(0.14f, 0.26f, 0.14f), bandageWhite);
            Box(rig.legR, "BootR", new Vector3(0f, -0.80f, 0.05f), new Vector3(0.14f, 0.12f, 0.26f), tabiDark);

            // Swirling cyan lightning aura ring
            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(ring.GetComponent<Collider>());
            ring.transform.SetParent(rig.root.transform, false);
            ring.transform.localPosition = new Vector3(0f, 0.12f, 0f);
            ring.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            ring.transform.localScale = Vector3.one * 3.1f;
            Material rm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
            rm.SetColor("_Color", new Color(0.25f, 0.90f, 1.0f));
            rm.SetColor("_InnerColor", new Color(0.95f, 1.0f, 1.0f));
            ring.GetComponent<Renderer>().sharedMaterial = rm;
            ring.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            rig.auraRing = ring.transform;
            rig.dynamicMats.Add(rm);

            // Contact shadow
            GameObject sh = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(sh.GetComponent<Collider>());
            sh.transform.SetParent(rig.root.transform, false);
            sh.transform.localPosition = new Vector3(0f, 0.02f, 0f);
            sh.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            sh.transform.localScale = Vector3.one * 1.6f;
            sh.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.GetBlobShadowMaterial();
            sh.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            rig.root.SetActive(false);
            return rig;
        }

        // -------------------------------------------------------------------
        // 12. True-Form Heian Sukuna (两面四手原身宿傩) ~2.25m towering rig
        // -------------------------------------------------------------------
        public static ShinjukuCharRig CreateHeianSukuna()
        {
            ShinjukuCharRig rig = new ShinjukuCharRig();
            rig.root = new GameObject("HeianSukuna");
            Material skinM = ProceduralMaterials.Solid(0xeaccc0, 0.52f, 0f);
            Material markM = ProceduralMaterials.Solid(0x141016, 0.62f, 0.08f);
            Material whiteKimono = ProceduralMaterials.Solid(0xf2efe9, 0.72f, 0.04f);
            Material blackM = ProceduralMaterials.Solid(0x141218, 0.66f, 0.10f);
            Material crimsonM = ProceduralMaterials.Solid(0xc41c28, 0.35f, 0.1f, 0xe82030, 1.0f);
            Material hairM = ProceduralMaterials.Solid(0xd96c7b, 0.45f, 0.08f);
            Material mawM = ProceduralMaterials.Solid(0x3a060e, 0.45f, 0.1f);
            Material teethM = ProceduralMaterials.Solid(0xf8f4ec, 0.35f, 0.1f);
            Material faceM = ProceduralMaterials.Textured("heian_sukuna_face", GetSukunaFaceTexture(), 0xffffff, 0.48f, 0f, false, 1f);
            rig.dynamicMats.Add(faceM);

            rig.body = new GameObject("Body").transform;
            rig.body.SetParent(rig.root.transform, false);

            // Broad muscular torso + abdomen second mouth (腹口!) + black curse tattoos
            Cap(rig.body, "Chest", new Vector3(0f, 1.46f, 0f), new Vector3(0.72f, 0.44f, 0.40f), skinM);
            Box(rig.body, "TattooL", new Vector3(-0.22f, 1.56f, 0.18f), new Vector3(0.20f, 0.06f, 0.05f), markM);
            Box(rig.body, "TattooR", new Vector3(0.22f, 1.56f, 0.18f), new Vector3(0.20f, 0.06f, 0.05f), markM);
            Box(rig.body, "AbMaw", new Vector3(0f, 1.24f, 0.20f), new Vector3(0.38f, 0.11f, 0.06f), mawM);
            for (int t = -2; t <= 2; t++)
                Box(rig.body, "Fang_" + t, new Vector3(t * 0.07f, 1.28f, 0.22f), new Vector3(0.035f, 0.04f, 0.03f), teethM, default, false);
            Box(rig.body, "ObiSash", new Vector3(0f, 1.04f, 0f), new Vector3(0.66f, 0.20f, 0.38f), blackM);
            Box(rig.body, "RobeDrape", new Vector3(0f, 1.40f, -0.14f), new Vector3(0.70f, 0.68f, 0.22f), whiteKimono);

            // Head with asymmetric grotesque right-side bone mask (jjk_heian_mask Blender FBX!)
            rig.head = new GameObject("Head").transform;
            rig.head.SetParent(rig.body, false);
            rig.head.localPosition = new Vector3(0f, 1.98f, 0f);
            Sph(rig.head, "Cranium", Vector3.zero, new Vector3(0.36f, 0.40f, 0.36f), skinM);
            Box(rig.head, "FacePlate", new Vector3(0f, 0f, 0.17f), new Vector3(0.28f, 0.28f, 0.02f), faceM, new Vector3(0f, 180f, 0f), false);
            ProceduralMeshes.AttachModel(rig.head, "HeianMaskFbx", "jjk_heian_mask", Vector3.zero, Vector3.one * 1.15f, hairM,
                default, true, ProceduralMeshes.GetSmoothSphere(14, 10));

            // UPPER PAIR OF ARMS (armL, armR)
            rig.armL = new GameObject("ArmL").transform; rig.armL.SetParent(rig.body, false); rig.armL.localPosition = new Vector3(-0.46f, 1.66f, 0f);
            Cap(rig.armL, "U_L", new Vector3(-0.08f, -0.28f, 0f), new Vector3(0.22f, 0.30f, 0.22f), skinM);
            Box(rig.armL, "BandL", new Vector3(-0.08f, -0.52f, 0f), new Vector3(0.18f, 0.09f, 0.18f), markM);
            Sph(rig.armL, "HandL", new Vector3(-0.08f, -0.62f, 0f), Vector3.one * 0.14f, skinM);

            rig.armR = new GameObject("ArmR").transform; rig.armR.SetParent(rig.body, false); rig.armR.localPosition = new Vector3(0.46f, 1.66f, 0f);
            Cap(rig.armR, "U_R", new Vector3(0.08f, -0.28f, 0f), new Vector3(0.22f, 0.30f, 0.22f), skinM);
            Box(rig.armR, "BandR", new Vector3(0.08f, -0.52f, 0f), new Vector3(0.18f, 0.09f, 0.18f), markM);
            Sph(rig.armR, "HandR", new Vector3(0.08f, -0.62f, 0f), Vector3.one * 0.14f, skinM);

            // LOWER PAIR OF ARMS (armL2, armR2) — iconic 4-armed Heian silhouette!
            rig.armL2 = new GameObject("ArmL2").transform; rig.armL2.SetParent(rig.body, false); rig.armL2.localPosition = new Vector3(-0.40f, 1.32f, 0.06f);
            Cap(rig.armL2, "L_L", new Vector3(-0.06f, -0.26f, 0f), new Vector3(0.19f, 0.28f, 0.19f), skinM);
            Box(rig.armL2, "BandL2", new Vector3(-0.06f, -0.48f, 0f), new Vector3(0.16f, 0.08f, 0.16f), markM);
            Sph(rig.armL2, "HandL2", new Vector3(-0.06f, -0.58f, 0f), Vector3.one * 0.13f, skinM);

            rig.armR2 = new GameObject("ArmR2").transform; rig.armR2.SetParent(rig.body, false); rig.armR2.localPosition = new Vector3(0.40f, 1.32f, 0.06f);
            Cap(rig.armR2, "L_R", new Vector3(0.06f, -0.26f, 0f), new Vector3(0.19f, 0.28f, 0.19f), skinM);
            Box(rig.armR2, "BandR2", new Vector3(0.06f, -0.48f, 0f), new Vector3(0.16f, 0.08f, 0.16f), markM);
            Sph(rig.armR2, "HandR2", new Vector3(0.06f, -0.58f, 0f), Vector3.one * 0.13f, skinM);

            // Fuga Fire Bow pivot & World Slash chant crimson glow orb
            rig.bowPivot = new GameObject("FugaBow").transform;
            rig.bowPivot.SetParent(rig.body, false);
            rig.bowPivot.localPosition = new Vector3(0f, 1.56f, 0.86f);
            Material fireM = ProceduralMaterials.Unlit(0xff6b18, 3.0f);
            Material coreM = ProceduralMaterials.Unlit(0xfff088, 3.4f);
            Box(rig.bowPivot, "BowU", new Vector3(0f, 0.56f, -0.08f), new Vector3(0.08f, 1.1f, 0.08f), fireM, new Vector3(-22f, 0f, 0f), false);
            Box(rig.bowPivot, "BowD", new Vector3(0f, -0.56f, -0.08f), new Vector3(0.08f, 1.1f, 0.08f), fireM, new Vector3(22f, 0f, 0f), false);
            Box(rig.bowPivot, "Arrow", new Vector3(0f, 0f, 0.48f), new Vector3(0.10f, 0.10f, 2.2f), coreM, default, false);
            rig.bowPivot.gameObject.SetActive(false);

            rig.handsignGlow = Sph(rig.body, "ChantGlow", new Vector3(0f, 1.48f, 0.52f), Vector3.one * 0.42f, crimsonM, false).transform;
            rig.handsignGlow.gameObject.SetActive(false);

            // Wide black hakama legs
            rig.legL = new GameObject("LegL").transform; rig.legL.SetParent(rig.body, false); rig.legL.localPosition = new Vector3(-0.20f, 0.96f, 0f);
            ProceduralMeshes.AttachMesh(rig.legL, "HakamaL", ProceduralMeshes.GetCone(0.27f, 0.18f, 0.84f, 12), new Vector3(0f, -0.42f, 0f), Vector3.one, blackM);
            Box(rig.legL, "BootL", new Vector3(0f, -0.88f, 0.05f), new Vector3(0.17f, 0.14f, 0.28f), blackM);

            rig.legR = new GameObject("LegR").transform; rig.legR.SetParent(rig.body, false); rig.legR.localPosition = new Vector3(0.20f, 0.96f, 0f);
            ProceduralMeshes.AttachMesh(rig.legR, "HakamaR", ProceduralMeshes.GetCone(0.27f, 0.18f, 0.84f, 12), new Vector3(0f, -0.42f, 0f), Vector3.one, blackM);
            Box(rig.legR, "BootR", new Vector3(0f, -0.88f, 0.05f), new Vector3(0.17f, 0.14f, 0.28f), blackM);

            // Intense crimson true-form aura ring
            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(ring.GetComponent<Collider>());
            ring.transform.SetParent(rig.root.transform, false);
            ring.transform.localPosition = new Vector3(0f, 0.10f, 0f);
            ring.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            ring.transform.localScale = Vector3.one * 3.8f;
            Material rm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
            rm.SetColor("_Color", new Color(1f, 0.14f, 0.22f));
            rm.SetColor("_InnerColor", new Color(1f, 0.78f, 0.35f));
            ring.GetComponent<Renderer>().sharedMaterial = rm;
            ring.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            rig.auraRing = ring.transform;
            rig.dynamicMats.Add(rm);

            rig.root.SetActive(false);
            return rig;
        }

        // -------------------------------------------------------------------
        // 13. Massive 3D 10x10 Waffle-Grid Spatial Slash (网格形空间斩)
        // -------------------------------------------------------------------
        public static GameObject CreateWaffleSlashGrid()
        {
            GameObject root = new GameObject("WaffleSlashGrid");
            Material whiteM = ProceduralMaterials.Unlit(0xffffff, 4.2f);
            Material redM = ProceduralMaterials.Unlit(0xff2234, 3.6f);
            int count = 10;
            float w = 22f, h = 18f;
            for (int i = 0; i < count; i++)
            {
                float u = (i / (float)(count - 1)) - 0.5f;
                Material m = (i % 2 == 0) ? whiteM : redM;
                // Horizontal spatial slash beam
                Box(root.transform, "H_" + i, new Vector3(0f, u * h, 0f), new Vector3(w, 0.22f, 0.42f), m, default, false);
                // Vertical spatial slash beam
                Box(root.transform, "V_" + i, new Vector3(u * w, 0f, 0f), new Vector3(0.22f, h, 0.42f), m, default, false);
            }
            root.SetActive(false);
            return root;
        }

        // -------------------------------------------------------------------
        // 14. 虎杖悠仁 (Yuji Itadori, Ch. 238 Death Painting Gauntlets) 3D Rig
        // -------------------------------------------------------------------
        private static Texture2D _yujiFaceTex, _higuFaceTex;

        private static Texture2D GetYujiFaceTexture()
        {
            if (_yujiFaceTex != null) return _yujiFaceTex;
            int w = 256, h = 256;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color skin = new Color(0.95f, 0.83f, 0.74f);
            Color ink = new Color(0.10f, 0.08f, 0.12f);
            Color amber = new Color(0.76f, 0.42f, 0.22f);
            Color scar = new Color(0.70f, 0.44f, 0.40f);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)(w - 1) - 0.5f;
                    float v = y / (float)(h - 1);
                    Color c = skin;
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float eu = (u - s * 0.15f) / 0.082f, ev = (v - 0.55f) / 0.045f;
                        if (eu * eu + ev * ev < 1f) c = ink;
                        float iru = (u - s * 0.15f) / 0.042f, irv = (v - 0.55f) / 0.032f;
                        if (iru * iru + irv * irv < 1f) c = amber;
                        if (Mathf.Abs(u - s * 0.15f) < 0.085f && Mathf.Abs(v - 0.64f) < 0.014f) c = ink;
                    }
                    // Iconic cheek & brow scars
                    if (Mathf.Abs(u - 0.14f) < 0.012f && v > 0.34f && v < 0.48f) c = scar;
                    if (Mathf.Abs(u + 0.14f) < 0.075f && Mathf.Abs(v - 0.41f) < 0.010f) c = scar;
                    // Determined mouth
                    if (Mathf.Abs(u) < 0.12f && Mathf.Abs(v - 0.28f) < 0.014f) c = ink;
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            _yujiFaceTex = tex;
            return tex;
        }

        private static Texture2D GetHigurumaFaceTexture()
        {
            if (_higuFaceTex != null) return _higuFaceTex;
            int w = 256, h = 256;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color skin = new Color(0.92f, 0.82f, 0.76f);
            Color ink = new Color(0.08f, 0.08f, 0.12f);
            Color shadow = new Color(0.68f, 0.56f, 0.58f);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)(w - 1) - 0.5f;
                    float v = y / (float)(h - 1);
                    Color c = skin;
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float eu = (u - s * 0.15f) / 0.078f, ev = (v - 0.55f) / 0.030f;
                        if (eu * eu + ev * ev < 1f) c = ink;
                        if (Mathf.Abs(u - s * 0.15f) < 0.085f && Mathf.Abs(v - 0.50f) < 0.014f) c = shadow; // Tired prosecutor eye bags
                        if (Mathf.Abs(u - s * 0.15f) < 0.088f && Mathf.Abs(v - 0.63f) < 0.012f) c = ink;
                    }
                    if (Mathf.Abs(u) < 0.11f && Mathf.Abs(v - 0.28f) < 0.012f) c = ink;
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            _higuFaceTex = tex;
            return tex;
        }

        public static ShinjukuCharRig CreateYuji()
        {
            ShinjukuCharRig rig = new ShinjukuCharRig();
            rig.root = new GameObject("YujiItadori");
            Material skinM = ProceduralMaterials.Solid(0xf2d4c2, 0.52f, 0f);
            Material navyUniform = ProceduralMaterials.Solid(0x182038, 0.68f, 0.08f);
            Material redHood = ProceduralMaterials.Solid(0xb8222c, 0.66f, 0.06f);
            Material pinkHair = ProceduralMaterials.Solid(0xf09aa6, 0.48f, 0.06f);
            Material darkUndercut = ProceduralMaterials.Solid(0x16141a, 0.55f, 0.08f);
            Material gauntletM = ProceduralMaterials.Solid(0x9e1824, 0.28f, 0.48f, 0xff2838, 0.35f);
            Material faceM = ProceduralMaterials.Textured("yuji_face", GetYujiFaceTexture(), 0xffffff, 0.45f, 0f, false, 1f);
            rig.dynamicMats.Add(faceM);

            rig.body = new GameObject("Body").transform;
            rig.body.SetParent(rig.root.transform, false);

            Cap(rig.body, "Chest", new Vector3(0f, 1.18f, 0f), new Vector3(0.45f, 0.33f, 0.27f), navyUniform);
            Box(rig.body, "HoodCollar", new Vector3(0f, 1.40f, -0.02f), new Vector3(0.40f, 0.16f, 0.32f), redHood);
            Box(rig.body, "HoodBack", new Vector3(0f, 1.32f, -0.18f), new Vector3(0.34f, 0.24f, 0.12f), redHood, new Vector3(18f, 0f, 0f));

            rig.head = new GameObject("Head").transform;
            rig.head.SetParent(rig.body, false);
            rig.head.localPosition = new Vector3(0f, 1.56f, 0f);
            Sph(rig.head, "Cranium", Vector3.zero, new Vector3(0.31f, 0.34f, 0.31f), skinM);
            Box(rig.head, "FacePlate", new Vector3(0f, 0f, 0.15f), new Vector3(0.24f, 0.24f, 0.02f), faceM, new Vector3(0f, 180f, 0f), false);
            Box(rig.head, "Undercut", new Vector3(0f, -0.04f, -0.09f), new Vector3(0.26f, 0.16f, 0.16f), darkUndercut);
            for (int i = 0; i < 9; i++)
            {
                float a = (i / 8f - 0.5f) * 2.2f;
                ProceduralMeshes.AttachMesh(rig.head, "Hair_" + i, ProceduralMeshes.GetCone(0.068f, 0.012f, 0.24f, 7),
                    new Vector3(Mathf.Sin(a) * 0.14f, 0.16f, -0.02f - Mathf.Abs(a) * 0.05f), Vector3.one, pinkHair,
                    new Vector3(-24f + (i % 2) * 14f, a * 24f, -a * 28f));
            }

            // Articulated arms equipped with Ch. 238 Blender crimson clawed gauntlets!
            rig.armL = new GameObject("ArmL").transform; rig.armL.SetParent(rig.body, false); rig.armL.localPosition = new Vector3(-0.30f, 1.30f, 0f);
            Cap(rig.armL, "SleeveL", new Vector3(-0.03f, -0.14f, 0f), new Vector3(0.15f, 0.18f, 0.15f), navyUniform);
            ProceduralMeshes.AttachModel(rig.armL, "GauntletL", "jjk_yuji_gauntlets", new Vector3(-0.04f, -0.22f, 0.02f), Vector3.one * 0.92f, gauntletM,
                default, true, ProceduralMeshes.GetSmoothCapsule(8, 6));

            rig.armR = new GameObject("ArmR").transform; rig.armR.SetParent(rig.body, false); rig.armR.localPosition = new Vector3(0.30f, 1.30f, 0f);
            Cap(rig.armR, "SleeveR", new Vector3(0.03f, -0.14f, 0f), new Vector3(0.15f, 0.18f, 0.15f), navyUniform);
            ProceduralMeshes.AttachModel(rig.armR, "GauntletR", "jjk_yuji_gauntlets", new Vector3(0.04f, -0.22f, 0.02f), Vector3.one * 0.92f, gauntletM,
                default, true, ProceduralMeshes.GetSmoothCapsule(8, 6));

            // Legs + red sneakers
            rig.legL = new GameObject("LegL").transform; rig.legL.SetParent(rig.body, false); rig.legL.localPosition = new Vector3(-0.13f, 0.84f, 0f);
            Cap(rig.legL, "PantL", new Vector3(0f, -0.38f, 0f), new Vector3(0.17f, 0.42f, 0.17f), navyUniform);
            Box(rig.legL, "ShoeL", new Vector3(0f, -0.78f, 0.05f), new Vector3(0.14f, 0.12f, 0.26f), redHood);

            rig.legR = new GameObject("LegR").transform; rig.legR.SetParent(rig.body, false); rig.legR.localPosition = new Vector3(0.13f, 0.84f, 0f);
            Cap(rig.legR, "PantR", new Vector3(0f, -0.38f, 0f), new Vector3(0.17f, 0.42f, 0.17f), navyUniform);
            Box(rig.legR, "ShoeR", new Vector3(0f, -0.78f, 0.05f), new Vector3(0.14f, 0.12f, 0.26f), redHood);

            // Cursed Energy Phase 2 crimson aura ring
            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(ring.GetComponent<Collider>());
            ring.transform.SetParent(rig.root.transform, false);
            ring.transform.localPosition = new Vector3(0f, 0.10f, 0f);
            ring.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            ring.transform.localScale = Vector3.one * 2.6f;
            Material rm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
            rm.SetColor("_Color", new Color(1.0f, 0.16f, 0.24f));
            rm.SetColor("_InnerColor", new Color(0.28f, 0.85f, 1.0f));
            ring.GetComponent<Renderer>().sharedMaterial = rm;
            ring.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            ring.SetActive(false);
            rig.auraRing = ring.transform;
            rig.dynamicMats.Add(rm);

            GameObject sh = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(sh.GetComponent<Collider>());
            sh.transform.SetParent(rig.root.transform, false);
            sh.transform.localPosition = new Vector3(0f, 0.02f, 0f);
            sh.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            sh.transform.localScale = Vector3.one * 1.55f;
            sh.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.GetBlobShadowMaterial();
            sh.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            rig.root.SetActive(false);
            return rig;
        }

        // -------------------------------------------------------------------
        // 15. 日车宽见 (Hiromi Higuruma — Suit, Gavel, Executioner's Sword & Domain Amp)
        // -------------------------------------------------------------------
        public static ShinjukuCharRig CreateHiguruma()
        {
            ShinjukuCharRig rig = new ShinjukuCharRig();
            rig.root = new GameObject("HiromiHiguruma");
            Material skinM = ProceduralMaterials.Solid(0xebd4c6, 0.52f, 0f);
            Material suitM = ProceduralMaterials.Solid(0x181820, 0.64f, 0.08f);
            Material shirtM = ProceduralMaterials.Solid(0xf2f2f6, 0.72f, 0.04f);
            Material hairM = ProceduralMaterials.Solid(0x141418, 0.48f, 0.10f);
            Material goldM = ProceduralMaterials.Solid(0xf0c248, 0.24f, 0.88f, 0xffd24c, 0.6f);
            Material gavelM = ProceduralMaterials.Solid(0x5a3420, 0.46f, 0.22f);
            Material execGlowM = ProceduralMaterials.Unlit(0xffe066, 3.8f);
            Material execCoreM = ProceduralMaterials.Unlit(0xffffff, 4.2f);
            Material faceM = ProceduralMaterials.Textured("higu_face", GetHigurumaFaceTexture(), 0xffffff, 0.45f, 0f, false, 1f);
            rig.dynamicMats.Add(faceM);

            rig.body = new GameObject("Body").transform;
            rig.body.SetParent(rig.root.transform, false);

            // Black prosecutor suit jacket + white shirt + tie + golden lawyer lapel badge
            Cap(rig.body, "Chest", new Vector3(0f, 1.22f, 0f), new Vector3(0.46f, 0.35f, 0.26f), suitM);
            Box(rig.body, "ShirtV", new Vector3(0f, 1.28f, 0.13f), new Vector3(0.14f, 0.28f, 0.03f), shirtM);
            Box(rig.body, "Tie", new Vector3(0f, 1.24f, 0.145f), new Vector3(0.045f, 0.24f, 0.02f), suitM);
            Sph(rig.body, "LawyerBadge", new Vector3(-0.11f, 1.32f, 0.14f), Vector3.one * 0.06f, goldM, false);

            rig.head = new GameObject("Head").transform;
            rig.head.SetParent(rig.body, false);
            rig.head.localPosition = new Vector3(0f, 1.60f, 0f);
            Sph(rig.head, "Cranium", Vector3.zero, new Vector3(0.31f, 0.35f, 0.30f), skinM);
            Box(rig.head, "FacePlate", new Vector3(0f, 0f, 0.15f), new Vector3(0.24f, 0.24f, 0.02f), faceM, new Vector3(0f, 180f, 0f), false);
            for (int i = 0; i < 8; i++)
            {
                float a = (i / 7f - 0.5f) * 2.1f;
                ProceduralMeshes.AttachMesh(rig.head, "Hair_" + i, ProceduralMeshes.GetCone(0.072f, 0.015f, 0.28f, 7),
                    new Vector3(Mathf.Sin(a) * 0.14f, 0.16f, -0.04f - Mathf.Abs(a) * 0.05f), Vector3.one, hairM,
                    new Vector3(-55f, a * 18f, -a * 22f));
            }

            rig.armL = new GameObject("ArmL").transform; rig.armL.SetParent(rig.body, false); rig.armL.localPosition = new Vector3(-0.30f, 1.34f, 0f);
            Cap(rig.armL, "SleeveL", new Vector3(-0.03f, -0.24f, 0f), new Vector3(0.14f, 0.26f, 0.14f), suitM);
            Sph(rig.armL, "HandL", new Vector3(-0.03f, -0.52f, 0f), Vector3.one * 0.10f, skinM);

            rig.armR = new GameObject("ArmR").transform; rig.armR.SetParent(rig.body, false); rig.armR.localPosition = new Vector3(0.30f, 1.34f, 0f);
            Cap(rig.armR, "SleeveR", new Vector3(0.03f, -0.24f, 0f), new Vector3(0.14f, 0.26f, 0.14f), suitM);
            Sph(rig.armR, "HandR", new Vector3(0.03f, -0.52f, 0f), Vector3.one * 0.10f, skinM);

            // Judge's Gavel (Blender FBX, scalable during giant gavel slam!)
            rig.gavelRoot = new GameObject("GavelRoot").transform;
            rig.gavelRoot.SetParent(rig.armR, false);
            rig.gavelRoot.localPosition = new Vector3(0.04f, -0.50f, 0.06f);
            ProceduralMeshes.AttachModel(rig.gavelRoot, "GavelFbx", "jjk_higuruma_gavel", Vector3.zero, Vector3.one * 1.45f, gavelM,
                default, true, ProceduralMeshes.GetSmoothSphere(10, 6));

            // Glowing Golden Cross-Blade Executioner's Sword (处刑人之剑)
            rig.execSwordRoot = new GameObject("ExecutionerSword").transform;
            rig.execSwordRoot.SetParent(rig.armR, false);
            rig.execSwordRoot.localPosition = new Vector3(0.04f, -0.50f, 0.08f);
            Box(rig.execSwordRoot, "Hilt", new Vector3(0f, 0f, -0.10f), new Vector3(0.08f, 0.08f, 0.42f), execGlowM, default, false);
            Box(rig.execSwordRoot, "CrossGuard", new Vector3(0f, 0f, 0.18f), new Vector3(0.68f, 0.12f, 0.14f), execGlowM, default, false);
            Box(rig.execSwordRoot, "BladeOuter", new Vector3(0f, 0f, 1.18f), new Vector3(0.20f, 0.09f, 2.02f), execGlowM, default, false);
            Box(rig.execSwordRoot, "BladeCore", new Vector3(0f, 0f, 1.18f), new Vector3(0.09f, 0.12f, 1.94f), execCoreM, default, false);
            rig.execSwordRoot.gameObject.SetActive(false);

            rig.legL = new GameObject("LegL").transform; rig.legL.SetParent(rig.body, false); rig.legL.localPosition = new Vector3(-0.13f, 0.86f, 0f);
            Cap(rig.legL, "PantL", new Vector3(0f, -0.39f, 0f), new Vector3(0.15f, 0.42f, 0.15f), suitM);
            Box(rig.legL, "ShoeL", new Vector3(0f, -0.80f, 0.05f), new Vector3(0.13f, 0.11f, 0.25f), hairM);

            rig.legR = new GameObject("LegR").transform; rig.legR.SetParent(rig.body, false); rig.legR.localPosition = new Vector3(0.13f, 0.86f, 0f);
            Cap(rig.legR, "PantR", new Vector3(0f, -0.39f, 0f), new Vector3(0.15f, 0.42f, 0.15f), suitM);
            Box(rig.legR, "ShoeR", new Vector3(0f, -0.80f, 0.05f), new Vector3(0.13f, 0.11f, 0.25f), hairM);

            // Domain Amplification translucent blue-gold barrier sphere
            Material daMat = new Material(Shader.Find("Standard"));
            daMat.SetFloat("_Mode", 3f);
            daMat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            daMat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            daMat.SetInt("_ZWrite", 0);
            daMat.EnableKeyword("_ALPHABLEND_ON");
            daMat.EnableKeyword("_EMISSION");
            daMat.renderQueue = 3055;
            daMat.color = new Color(0.95f, 0.82f, 0.34f, 0.28f);
            daMat.SetColor("_EmissionColor", new Color(0.96f, 0.78f, 0.28f) * 1.4f);
            GameObject daGo = Sph(rig.root.transform, "DomainAmpSphere", new Vector3(0f, 1.15f, 0f), Vector3.one * 2.5f, daMat, false);
            daGo.SetActive(false);
            rig.infinitySphere = daGo.transform;
            rig.dynamicMats.Add(daMat);

            GameObject sh = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(sh.GetComponent<Collider>());
            sh.transform.SetParent(rig.root.transform, false);
            sh.transform.localPosition = new Vector3(0f, 0.02f, 0f);
            sh.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            sh.transform.localScale = Vector3.one * 1.55f;
            sh.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.GetBlobShadowMaterial();
            sh.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            rig.root.SetActive(false);
            return rig;
        }

        // -------------------------------------------------------------------
        // 16. Deadly Sentencing Courtroom (诛伏赐死 · 审判法庭 + 审判官)
        // -------------------------------------------------------------------
        public static GameObject CreateCourtroomScene()
        {
            GameObject root = new GameObject("DeadlySentencingCourtroom");
            Material woodM = ProceduralMaterials.Solid(0x3a2418, 0.56f, 0.10f);
            Material floorM = ProceduralMaterials.Solid(0x1f1612, 0.48f, 0.12f);
            Material jmM = ProceduralMaterials.Solid(0x1a1820, 0.42f, 0.32f, 0x3b2c1a, 0.24f);
            Material goldTrimM = ProceduralMaterials.Unlit(0xffd24c, 1.8f);

            // Polished dark wooden courtroom floor disk
            GameObject fl = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Object.Destroy(fl.GetComponent<Collider>());
            fl.transform.SetParent(root.transform, false);
            fl.transform.localPosition = new Vector3(0f, 0.02f, -4f);
            fl.transform.localScale = new Vector3(38f, 0.05f, 38f);
            fl.GetComponent<Renderer>().sharedMaterial = floorM;

            // Blender Courtroom High Podium
            ProceduralMeshes.AttachModel(root.transform, "CourtPodiumFbx", "jjk_courtroom_podium", new Vector3(0f, 0f, -11.5f),
                Vector3.one * 1.25f, woodM, default, true, ProceduralMeshes.GetSmoothCapsule(8, 4));

            // Towering Judgeman Shikigami looming behind the high bench!
            ProceduralMeshes.AttachModel(root.transform, "JudgemanFbx", "jjk_judgeman", new Vector3(0f, 0.6f, -15.5f),
                Vector3.one * 1.45f, jmM, default, true, ProceduralMeshes.GetSmoothCapsule(12, 6));

            // Subtle golden courtroom barrier pillars ringing the arena
            for (int i = 0; i < 8; i++)
            {
                float a = (i / 8f) * Mathf.PI * 2f + 0.39f;
                Box(root.transform, "BarrierPillar_" + i, new Vector3(Mathf.Cos(a) * 18.5f, 4.5f, -4f + Mathf.Sin(a) * 18.5f),
                    new Vector3(0.45f, 9f, 0.45f), woodM);
                Box(root.transform, "GoldBand_" + i, new Vector3(Mathf.Cos(a) * 18.5f, 8.8f, -4f + Mathf.Sin(a) * 18.5f),
                    new Vector3(0.65f, 0.25f, 0.65f), goldTrimM, default, false);
            }

            // Dramatic warm golden judicial spotlight overhead
            GameObject lg = new GameObject("CourtSpotLight");
            lg.transform.SetParent(root.transform, false);
            lg.transform.localPosition = new Vector3(0f, 14f, -10f);
            Light l = lg.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = new Color(1.0f, 0.84f, 0.46f);
            l.intensity = 6.5f;
            l.range = 42f;

            root.SetActive(false);
            return root;
        }

        // -------------------------------------------------------------------
        // 17. Floating Golden Lock-On Reticle & Ground Waffle Slash Scars
        // -------------------------------------------------------------------
        public static GameObject CreateLockReticle()
        {
            GameObject root = new GameObject("R3LockReticle");
            Material goldM = ProceduralMaterials.Unlit(0xffd848, 3.2f);
            GameObject d = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.Destroy(d.GetComponent<Collider>());
            d.transform.SetParent(root.transform, false);
            d.transform.localEulerAngles = new Vector3(45f, 45f, 0f);
            d.transform.localScale = Vector3.one * 0.34f;
            d.GetComponent<Renderer>().sharedMaterial = goldM;
            d.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            root.SetActive(false);
            return root;
        }

        public static GameObject CreateWaffleFloorScars()
        {
            GameObject root = new GameObject("WaffleFloorScars");
            Material scarM = ProceduralMaterials.Unlit(0x521018, 1.4f);
            for (int i = -3; i <= 3; i++)
            {
                Box(root.transform, "SX_" + i, new Vector3(0f, 0.04f, i * 2.6f), new Vector3(19f, 0.02f, 0.08f), scarM, new Vector3(0f, 18f, 0f), false);
                Box(root.transform, "SZ_" + i, new Vector3(i * 2.6f, 0.04f, 0f), new Vector3(0.08f, 0.02f, 19f), scarM, new Vector3(0f, 18f, 0f), false);
            }
            root.SetActive(false);
            return root;
        }
    }
}
