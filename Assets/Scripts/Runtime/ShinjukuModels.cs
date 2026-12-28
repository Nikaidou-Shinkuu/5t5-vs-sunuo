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
        public Transform steelBladeRoot, energyBladeRoot;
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
            Material skinM = ProceduralMaterials.Solid(0xeaccc0, 0.88f, 0.0f);
            Material whiteKimono = ProceduralMaterials.Solid(0xf2efe9, 0.88f, 0.04f);
            Material blackM = ProceduralMaterials.Solid(0x16141a, 0.88f, 0.08f);
            Material hairM = ProceduralMaterials.Solid(0x111015, 0.88f, 0.15f);
            Material crimsonM = ProceduralMaterials.Solid(0xc41c28, 0.35f, 0.1f, 0xe82030, 0.9f);
            Material faceM = ProceduralMaterials.Textured("sukuna_face", ShinjukuFaceTextures.Sukuna(), 0xffffff, 0.90f, 0f, false, 0f);
            rig.dynamicMats.Add(faceM);

            rig.body = new GameObject("Body").transform; rig.body.SetParent(rig.root.transform, false);
            rig.head = new GameObject("Head").transform; rig.head.SetParent(rig.body, false); rig.head.localPosition = new Vector3(0f, 1.56f, 0f);
            rig.armL = new GameObject("ArmL").transform; rig.armL.SetParent(rig.body, false); rig.armL.localPosition = new Vector3(-0.23f, 1.35f, 0f);
            rig.leftHandGroup = new GameObject("LeftHandGroup").transform; rig.leftHandGroup.SetParent(rig.armL, false);
            rig.armR = new GameObject("ArmR").transform; rig.armR.SetParent(rig.body, false); rig.armR.localPosition = new Vector3(0.23f, 1.35f, 0f);
            rig.legL = new GameObject("LegL").transform; rig.legL.SetParent(rig.body, false); rig.legL.localPosition = new Vector3(-0.13f, 0.84f, 0f);
            rig.legR = new GameObject("LegR").transform; rig.legR.SetParent(rig.body, false); rig.legR.localPosition = new Vector3(0.13f, 0.84f, 0f);

            var mats = new Dictionary<string, Material> {
                { "kimono", whiteKimono }, { "black", blackM }, { "skin", skinM },
                { "face", faceM }, { "hair", hairM }, { "shoe", blackM }
            };
            ProceduralMeshes.AttachCharParts(rig.body, rig.head, rig.armL, rig.armR, rig.legL, rig.legR,
                "jjk_char_meguna", mats, leftHandGroup: rig.leftHandGroup, fallbackMat: whiteKimono);

            Material stumpM = ProceduralMaterials.Solid(0x3a0f16, 0.62f, 0.08f);
            Sph(rig.armL, "StumpCapL", new Vector3(-0.04f, -0.38f, 0f), new Vector3(0.10f, 0.08f, 0.10f), stumpM);

            // Ch.237 silver cursed tool Kamutoke (Blender FBX jjk_kamutoke!)
            Material silverM = ProceduralMaterials.Solid(0xadb8c8, 0.24f, 0.88f);
            rig.kamutokeProp = new GameObject("Kamutoke").transform;
            rig.kamutokeProp.SetParent(rig.armR, false);
            rig.kamutokeProp.localPosition = new Vector3(0.04f, -0.50f, 0.10f);
            ProceduralMeshes.AttachCharParts(rig.kamutokeProp, null, null, null, null, null, "jjk_kamutoke",
                new Dictionary<string, Material> { { "black", blackM }, { "silver", silverM } }, fallbackMat: silverM);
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

            rig.handsignGlow = Sph(rig.body, "HandsignGlow", new Vector3(0f, 1.24f, 0.34f), Vector3.one * 0.24f, crimsonM, false).transform;
            rig.handsignGlow.gameObject.SetActive(false);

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
            Material skinM = ProceduralMaterials.Solid(0xeaccc0, 0.88f, 0f);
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
            Material skinM = ProceduralMaterials.Solid(0xf2dfd6, 0.88f, 0.0f);
            Material blackTop = ProceduralMaterials.Solid(0x141418, 0.88f, 0.12f);
            Material whitePants = ProceduralMaterials.Solid(0xf4f6fa, 0.88f, 0.05f);
            Material whiteHair = ProceduralMaterials.Solid(0xeef3ff, 0.88f, 0.08f);
            Material faceM = ProceduralMaterials.Textured("gojo_face", ShinjukuFaceTextures.Gojo(), 0xffffff, 0.90f, 0f, false, 0f);
            rig.dynamicMats.Add(faceM);

            rig.body = new GameObject("Body").transform; rig.body.SetParent(rig.root.transform, false);
            rig.head = new GameObject("Head").transform; rig.head.SetParent(rig.body, false); rig.head.localPosition = new Vector3(0f, 1.62f, 0f);
            rig.armL = new GameObject("ArmL").transform; rig.armL.SetParent(rig.body, false); rig.armL.localPosition = new Vector3(-0.23f, 1.40f, 0f);
            rig.armR = new GameObject("ArmR").transform; rig.armR.SetParent(rig.body, false); rig.armR.localPosition = new Vector3(0.23f, 1.40f, 0f);
            rig.legL = new GameObject("LegL").transform; rig.legL.SetParent(rig.body, false); rig.legL.localPosition = new Vector3(-0.13f, 0.88f, 0f);
            rig.legR = new GameObject("LegR").transform; rig.legR.SetParent(rig.body, false); rig.legR.localPosition = new Vector3(0.13f, 0.88f, 0f);

            var mats = new Dictionary<string, Material> {
                { "black", blackTop }, { "white", whitePants }, { "skin", skinM },
                { "face", faceM }, { "hair", whiteHair }, { "shoe", blackTop }
            };
            ProceduralMeshes.AttachCharParts(rig.body, rig.head, rig.armL, rig.armR, rig.legL, rig.legR,
                "jjk_char_gojo", mats, fallbackMat: whitePants);

            Material blueGlow = ProceduralMaterials.Unlit(0x38b6ff, 2.8f);
            rig.fistGlowL = Sph(rig.armL, "BlueAuraL", new Vector3(-0.04f, -0.52f, 0f), Vector3.one * 0.34f, blueGlow, false).transform;
            rig.fistGlowL.gameObject.SetActive(false);
            rig.fistGlowR = Sph(rig.armR, "BlueAuraR", new Vector3(0.04f, -0.52f, 0f), Vector3.one * 0.34f, blueGlow, false).transform;
            rig.fistGlowR.gameObject.SetActive(false);

            Shader trSh = ProceduralMaterials.GetShader("Standard");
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
            Material paleM = ProceduralMaterials.Solid(0xeef2fa, 0.88f, 0.08f);
            Material darkCloth = ProceduralMaterials.Solid(0x1e1d26, 0.88f, 0.04f);
            Material goldM = ProceduralMaterials.Solid(0xe8b838, 0.25f, 0.88f, 0xffc840, 0.42f);
            Material posSwordM = ProceduralMaterials.Unlit(0xfff4c2, 2.2f);

            rig.body = new GameObject("Body").transform; rig.body.SetParent(rig.root.transform, false);
            rig.armL = new GameObject("ArmL").transform; rig.armL.SetParent(rig.body, false); rig.armL.localPosition = new Vector3(-0.68f, 2.38f, 0f);
            rig.armR = new GameObject("ArmR").transform; rig.armR.SetParent(rig.body, false); rig.armR.localPosition = new Vector3(0.68f, 2.38f, 0f);
            rig.legL = new GameObject("LegL").transform; rig.legL.SetParent(rig.body, false); rig.legL.localPosition = new Vector3(-0.28f, 1.18f, 0f);
            rig.legR = new GameObject("LegR").transform; rig.legR.SetParent(rig.body, false); rig.legR.localPosition = new Vector3(0.28f, 1.18f, 0f);

            ProceduralMeshes.AttachCharParts(rig.body, null, rig.armL, rig.armR, rig.legL, rig.legR,
                "jjk_char_mahoraga", new Dictionary<string, Material> {
                    { "pale", paleM }, { "cloth", darkCloth }, { "blade", posSwordM }
                }, fallbackMat: paleM);

            rig.head = new GameObject("Head").transform;
            rig.head.SetParent(rig.body, false);
            rig.head.localPosition = new Vector3(0f, 2.66f, 0.04f);
            ProceduralMeshes.AttachModel(rig.head, "MahoHeadFbx", "jjk_mahoraga_head", Vector3.zero, Vector3.one * 0.92f, paleM,
                default, true, ProceduralMeshes.GetSmoothSphere(18, 12));

            rig.wheelPivot = new GameObject("WheelPivot").transform;
            rig.wheelPivot.SetParent(rig.root.transform, false);
            rig.wheelPivot.localPosition = new Vector3(0f, 3.65f, -0.05f);
            ProceduralMeshes.AttachModel(rig.wheelPivot, "MahoWheelFbx", "jjk_mahoraga_wheel", Vector3.zero, Vector3.one * 0.95f, goldM,
                default, true, ProceduralMeshes.GetSmoothSphere(16, 10));

            rig.swordPivot = new GameObject("SwordOfExtermination").transform;
            rig.swordPivot.SetParent(rig.armR, false);
            rig.swordPivot.localPosition = new Vector3(0.18f, -0.78f, 0.58f);
            Box(rig.swordPivot, "Wrap", new Vector3(0f, 0f, -0.2f), new Vector3(0.24f, 0.14f, 0.45f), darkCloth);
            Box(rig.swordPivot, "Blade", new Vector3(0f, 0f, 0.85f), new Vector3(0.18f, 0.08f, 1.95f), posSwordM, default, false);

            return rig;
        }

        // -------------------------------------------------------------------
        // 6. 嵌合兽·颚吐 (Merged Beast Agito) 3.1m Tall Rig + Blender FBX Body & Legs
        // -------------------------------------------------------------------
        public static ShinjukuCharRig CreateAgito()
        {
            ShinjukuCharRig rig = new ShinjukuCharRig();
            rig.root = new GameObject("MergedBeastAgito");
            Material chimeraM = ProceduralMaterials.Solid(0x282034, 0.88f, 0.25f, 0x3b285c, 0.22f);
            Material elecM = ProceduralMaterials.Unlit(0x5ae8ff, 2.2f);

            rig.body = new GameObject("Body").transform;
            rig.body.SetParent(rig.root.transform, false);
            rig.body.localPosition = new Vector3(0f, 1.05f, 0f);
            ProceduralMeshes.AttachModel(rig.body, "AgitoBodyFbx", "jjk_agito_body", Vector3.zero, Vector3.one * 0.96f, chimeraM,
                default, true, ProceduralMeshes.GetSmoothCapsule(16, 6));
            Sph(rig.body, "EyeGlowL", new Vector3(-0.14f, 1.85f, 0.52f), Vector3.one * 0.11f, elecM, false);
            Sph(rig.body, "EyeGlowR", new Vector3(0.14f, 1.85f, 0.52f), Vector3.one * 0.11f, elecM, false);

            rig.legL = new GameObject("LegL").transform; rig.legL.SetParent(rig.root.transform, false); rig.legL.localPosition = new Vector3(-0.30f, 1.15f, 0f);
            rig.legR = new GameObject("LegR").transform; rig.legR.SetParent(rig.root.transform, false); rig.legR.localPosition = new Vector3(0.30f, 1.15f, 0f);
            ProceduralMeshes.AttachCharParts(null, null, null, null, rig.legL, rig.legR, "jjk_char_agito",
                new Dictionary<string, Material> { { "chimera", chimeraM } }, fallbackMat: chimeraM);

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

            view.purpleBeaconMat = new Material(ProceduralMaterials.GetShader("Unlit/Color"));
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
            Material skinM = ProceduralMaterials.Solid(0xeed8cf, 0.88f, 0f);
            Material blackTop = ProceduralMaterials.Solid(0x141418, 0.88f, 0.10f);
            Material whitePants = ProceduralMaterials.Solid(0xebeef4, 0.88f, 0.05f);
            Material whiteHair = ProceduralMaterials.Solid(0xeef3ff, 0.88f, 0.08f);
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
            Material skinM = ProceduralMaterials.Solid(0xf2d9cc, 0.88f, 0f);
            Material whiteHaori = ProceduralMaterials.Solid(0xe4e2f2, 0.88f, 0.04f);
            Material navyWrap = ProceduralMaterials.Solid(0x38364a, 0.88f, 0.12f);
            Material bandageWhite = ProceduralMaterials.Solid(0xf0f2f8, 0.88f, 0.02f);
            Material tabiDark = ProceduralMaterials.Solid(0x242838, 0.88f, 0.12f);
            Material cyanHair = ProceduralMaterials.Solid(0x7ce6c6, 0.88f, 0.10f, 0x4ceeff, 0.28f);
            Material staffM = ProceduralMaterials.Solid(0x9c1824, 0.32f, 0.42f);
            Material staffBandM = ProceduralMaterials.Solid(0x242028, 0.35f, 0.72f);
            Material staffGoldM = ProceduralMaterials.Solid(0xdba840, 0.28f, 0.85f);
            Material elecM = ProceduralMaterials.Unlit(0x78f6ff, 3.0f);
            Material faceM = ProceduralMaterials.Textured("kashimo_face", ShinjukuFaceTextures.Kashimo(), 0xffffff, 0.90f, 0f, false, 0f);
            rig.dynamicMats.Add(faceM);

            rig.body = new GameObject("Body").transform; rig.body.SetParent(rig.root.transform, false);
            rig.head = new GameObject("Head").transform; rig.head.SetParent(rig.body, false); rig.head.localPosition = new Vector3(0f, 1.60f, 0f);
            rig.normalHeadRoot = new GameObject("NormalHeadRoot").transform; rig.normalHeadRoot.SetParent(rig.head, false);
            rig.armL = new GameObject("ArmL").transform; rig.armL.SetParent(rig.body, false); rig.armL.localPosition = new Vector3(-0.23f, 1.38f, 0f);
            rig.armR = new GameObject("ArmR").transform; rig.armR.SetParent(rig.body, false); rig.armR.localPosition = new Vector3(0.23f, 1.38f, 0f);
            rig.legL = new GameObject("LegL").transform; rig.legL.SetParent(rig.body, false); rig.legL.localPosition = new Vector3(-0.14f, 0.86f, 0f);
            rig.legR = new GameObject("LegR").transform; rig.legR.SetParent(rig.body, false); rig.legR.localPosition = new Vector3(0.14f, 0.86f, 0f);

            // Pass rig.normalHeadRoot so MBA Peashooter head swap cleanly hides normal head!
            ProceduralMeshes.AttachCharParts(rig.body, rig.normalHeadRoot, rig.armL, rig.armR, rig.legL, rig.legR,
                "jjk_char_kashimo", new Dictionary<string, Material> {
                    { "haori", whiteHaori }, { "wrap", navyWrap }, { "skin", skinM },
                    { "face", faceM }, { "bandage", bandageWhite }, { "tabi", tabiDark }
                }, fallbackMat: whiteHaori);

            ProceduralMeshes.AttachModel(rig.normalHeadRoot, "KashimoHairFbx", "jjk_kashimo_hair", Vector3.zero, Vector3.one * 0.98f, cyanHair,
                default, true, ProceduralMeshes.GetSmoothSphere(14, 10));

            Material peaM = new Material(ProceduralMaterials.GetShader("Standard"));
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

            Material mbaM = new Material(ProceduralMaterials.GetShader("Standard"));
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

            // Sculpted crimson Nyoi lightning staff (Blender FBX jjk_kashimo_staff!)
            rig.swordPivot = new GameObject("KashimoStaff").transform;
            rig.swordPivot.SetParent(rig.armR, false);
            rig.swordPivot.localPosition = new Vector3(0.06f, -0.50f, 0.08f);
            rig.swordPivot.localEulerAngles = new Vector3(12f, 0f, 0f);
            ProceduralMeshes.AttachCharParts(rig.swordPivot, null, null, null, null, null, "jjk_kashimo_staff",
                new Dictionary<string, Material> { { "staff", staffM }, { "band", staffBandM }, { "gold", staffGoldM } }, fallbackMat: staffM);
            Sph(rig.swordPivot, "SparkF", new Vector3(0f, 0f, 1.66f), Vector3.one * 0.11f, elecM, false);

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
            Material skinM = ProceduralMaterials.Solid(0xeaccc0, 0.88f, 0f);
            Material markM = ProceduralMaterials.Solid(0x141016, 0.88f, 0.08f);
            Material whiteKimono = ProceduralMaterials.Solid(0xf2efe9, 0.88f, 0.04f);
            Material blackM = ProceduralMaterials.Solid(0x141218, 0.88f, 0.10f);
            Material crimsonM = ProceduralMaterials.Solid(0xc41c28, 0.35f, 0.1f, 0xe82030, 1.0f);
            Material hairM = ProceduralMaterials.Solid(0xd96c7b, 0.88f, 0.08f);
            Material maskM = ProceduralMaterials.Solid(0xd8ccb8, 0.88f, 0.06f);
            Material mawM = ProceduralMaterials.Solid(0x3a060e, 0.88f, 0.1f);
            Material teethM = ProceduralMaterials.Solid(0xf8f4ec, 0.88f, 0.1f);
            Material faceM = ProceduralMaterials.Textured("heian_sukuna_face", ShinjukuFaceTextures.Sukuna(), 0xffffff, 0.90f, 0f, false, 0f);
            rig.dynamicMats.Add(faceM);

            rig.body = new GameObject("Body").transform; rig.body.SetParent(rig.root.transform, false);
            rig.head = new GameObject("Head").transform; rig.head.SetParent(rig.body, false); rig.head.localPosition = new Vector3(0f, 1.98f, 0f);
            rig.armL = new GameObject("ArmL").transform; rig.armL.SetParent(rig.body, false); rig.armL.localPosition = new Vector3(-0.35f, 1.70f, 0f);
            rig.armR = new GameObject("ArmR").transform; rig.armR.SetParent(rig.body, false); rig.armR.localPosition = new Vector3(0.35f, 1.70f, 0f);
            rig.armL2 = new GameObject("ArmL2").transform; rig.armL2.SetParent(rig.body, false); rig.armL2.localPosition = new Vector3(-0.31f, 1.36f, 0.05f);
            rig.armR2 = new GameObject("ArmR2").transform; rig.armR2.SetParent(rig.body, false); rig.armR2.localPosition = new Vector3(0.31f, 1.36f, 0.05f);
            rig.legL = new GameObject("LegL").transform; rig.legL.SetParent(rig.body, false); rig.legL.localPosition = new Vector3(-0.18f, 0.96f, 0f);
            rig.legR = new GameObject("LegR").transform; rig.legR.SetParent(rig.body, false); rig.legR.localPosition = new Vector3(0.18f, 0.96f, 0f);

            ProceduralMeshes.AttachCharParts(rig.body, rig.head, rig.armL, rig.armR, rig.legL, rig.legR,
                "jjk_char_heian_sukuna", new Dictionary<string, Material> {
                    { "skin", skinM }, { "mark", markM }, { "maw", mawM }, { "teeth", teethM },
                    { "kimono", whiteKimono }, { "black", blackM }, { "face", faceM },
                    { "hair", hairM }, { "mask", maskM }, { "shoe", blackM }
                }, armL2: rig.armL2, armR2: rig.armR2, fallbackMat: skinM);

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
            Material skinM = ProceduralMaterials.Solid(0xf2d4c2, 0.88f, 0f);
            Material navyUniform = ProceduralMaterials.Solid(0x182038, 0.88f, 0.08f);
            Material redHood = ProceduralMaterials.Solid(0xb8222c, 0.88f, 0.06f);
            Material pinkHair = ProceduralMaterials.Solid(0xf09aa6, 0.88f, 0.06f);
            Material darkUndercut = ProceduralMaterials.Solid(0x16141a, 0.88f, 0.08f);
            Material goldM = ProceduralMaterials.Solid(0xe8be4c, 0.28f, 0.85f);
            Material whiteM = ProceduralMaterials.Solid(0xf2f4f8, 0.88f, 0.04f);
            Material gauntletM = ProceduralMaterials.Solid(0x9e1824, 0.28f, 0.48f, 0xff2838, 0.35f);
            Material faceM = ProceduralMaterials.Textured("yuji_face", ShinjukuFaceTextures.Yuji(), 0xffffff, 0.90f, 0f, false, 0f);
            rig.dynamicMats.Add(faceM);

            rig.body = new GameObject("Body").transform; rig.body.SetParent(rig.root.transform, false);
            rig.head = new GameObject("Head").transform; rig.head.SetParent(rig.body, false); rig.head.localPosition = new Vector3(0f, 1.56f, 0f);
            rig.armL = new GameObject("ArmL").transform; rig.armL.SetParent(rig.body, false); rig.armL.localPosition = new Vector3(-0.22f, 1.34f, 0f);
            rig.armR = new GameObject("ArmR").transform; rig.armR.SetParent(rig.body, false); rig.armR.localPosition = new Vector3(0.22f, 1.34f, 0f);
            rig.legL = new GameObject("LegL").transform; rig.legL.SetParent(rig.body, false); rig.legL.localPosition = new Vector3(-0.13f, 0.84f, 0f);
            rig.legR = new GameObject("LegR").transform; rig.legR.SetParent(rig.body, false); rig.legR.localPosition = new Vector3(0.13f, 0.84f, 0f);

            ProceduralMeshes.AttachCharParts(rig.body, rig.head, rig.armL, rig.armR, rig.legL, rig.legR,
                "jjk_char_yuji", new Dictionary<string, Material> {
                    { "navy", navyUniform }, { "red", redHood }, { "gold", goldM }, { "white", whiteM },
                    { "skin", skinM }, { "face", faceM }, { "pink", pinkHair }, { "dark", darkUndercut }
                }, fallbackMat: navyUniform);

            ProceduralMeshes.AttachModel(rig.armL, "GauntletL", "jjk_yuji_gauntlets", new Vector3(-0.04f, -0.22f, 0.02f), Vector3.one * 0.92f, gauntletM,
                default, true, ProceduralMeshes.GetSmoothCapsule(8, 6));
            ProceduralMeshes.AttachModel(rig.armR, "GauntletR", "jjk_yuji_gauntlets", new Vector3(0.04f, -0.22f, 0.02f), Vector3.one * 0.92f, gauntletM,
                default, true, ProceduralMeshes.GetSmoothCapsule(8, 6));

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
            Material skinM = ProceduralMaterials.Solid(0xebd4c6, 0.88f, 0f);
            Material suitM = ProceduralMaterials.Solid(0x181820, 0.88f, 0.08f);
            Material shirtM = ProceduralMaterials.Solid(0xf2f2f6, 0.88f, 0.04f);
            Material hairM = ProceduralMaterials.Solid(0x141418, 0.88f, 0.10f);
            Material goldM = ProceduralMaterials.Solid(0xf0c248, 0.24f, 0.88f, 0xffd24c, 0.6f);
            Material gavelM = ProceduralMaterials.Solid(0x5a3420, 0.46f, 0.22f);
            Material execGlowM = ProceduralMaterials.Unlit(0xffe066, 3.8f);
            Material execCoreM = ProceduralMaterials.Unlit(0xffffff, 4.2f);
            Material faceM = ProceduralMaterials.Textured("higu_face", ShinjukuFaceTextures.Higuruma(), 0xffffff, 0.90f, 0f, false, 0f);
            rig.dynamicMats.Add(faceM);

            rig.body = new GameObject("Body").transform; rig.body.SetParent(rig.root.transform, false);
            rig.head = new GameObject("Head").transform; rig.head.SetParent(rig.body, false); rig.head.localPosition = new Vector3(0f, 1.60f, 0f);
            rig.armL = new GameObject("ArmL").transform; rig.armL.SetParent(rig.body, false); rig.armL.localPosition = new Vector3(-0.22f, 1.38f, 0f);
            rig.armR = new GameObject("ArmR").transform; rig.armR.SetParent(rig.body, false); rig.armR.localPosition = new Vector3(0.22f, 1.38f, 0f);
            rig.legL = new GameObject("LegL").transform; rig.legL.SetParent(rig.body, false); rig.legL.localPosition = new Vector3(-0.12f, 0.86f, 0f);
            rig.legR = new GameObject("LegR").transform; rig.legR.SetParent(rig.body, false); rig.legR.localPosition = new Vector3(0.12f, 0.86f, 0f);

            ProceduralMeshes.AttachCharParts(rig.body, rig.head, rig.armL, rig.armR, rig.legL, rig.legR,
                "jjk_char_higuruma", new Dictionary<string, Material> {
                    { "suit", suitM }, { "shirt", shirtM }, { "gold", goldM },
                    { "skin", skinM }, { "face", faceM }, { "hair", hairM }, { "shoe", hairM }
                }, fallbackMat: suitM);

            rig.gavelRoot = new GameObject("GavelRoot").transform;
            rig.gavelRoot.SetParent(rig.armR, false);
            rig.gavelRoot.localPosition = new Vector3(0.04f, -0.50f, 0.06f);
            ProceduralMeshes.AttachModel(rig.gavelRoot, "GavelFbx", "jjk_higuruma_gavel", Vector3.zero, Vector3.one * 1.45f, gavelM,
                default, true, ProceduralMeshes.GetSmoothSphere(10, 6));

            rig.execSwordRoot = new GameObject("ExecutionerSword").transform;
            rig.execSwordRoot.SetParent(rig.armR, false);
            rig.execSwordRoot.localPosition = new Vector3(0.04f, -0.50f, 0.08f);
            ProceduralMeshes.AttachCharParts(rig.execSwordRoot, null, null, null, null, null, "jjk_exec_sword",
                new Dictionary<string, Material> { { "glow", execGlowM }, { "core", execCoreM } }, fallbackMat: execGlowM);
            rig.execSwordRoot.gameObject.SetActive(false);

            Material daMat = new Material(ProceduralMaterials.GetShader("Standard"));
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

        // -------------------------------------------------------------------
        // 18. 乙骨忧太 (Yuta Okkotsu — White Jacket, Katana & Pale Cyan Aura)
        // -------------------------------------------------------------------
        private static Texture2D _yutaFaceTex;

        private static Texture2D GetYutaFaceTexture()
        {
            if (_yutaFaceTex != null) return _yutaFaceTex;
            int w = 256, h = 256;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color skin = new Color(0.95f, 0.85f, 0.79f);
            Color ink = new Color(0.09f, 0.10f, 0.15f);
            Color iris = new Color(0.18f, 0.24f, 0.42f);
            Color bag = new Color(0.76f, 0.66f, 0.70f);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)(w - 1) - 0.5f;
                    float v = y / (float)(h - 1);
                    Color c = skin;
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float eu = (u - s * 0.15f) / 0.084f, ev = (v - 0.55f) / 0.042f;
                        if (eu * eu + ev * ev < 1f) c = ink;
                        float iru = (u - s * 0.15f) / 0.044f, irv = (v - 0.55f) / 0.032f;
                        if (iru * iru + irv * irv < 1f) c = iris;
                        if (Mathf.Abs(u - s * 0.15f) < 0.082f && Mathf.Abs(v - 0.49f) < 0.014f) c = bag;
                        if (Mathf.Abs(u - s * 0.15f) < 0.086f && Mathf.Abs(v - 0.64f) < 0.012f) c = ink;
                    }
                    if (Mathf.Abs(u) < 0.10f && Mathf.Abs(v - 0.28f) < 0.012f) c = ink;
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            _yutaFaceTex = tex;
            return tex;
        }

        public static ShinjukuCharRig CreateYuta()
        {
            ShinjukuCharRig rig = new ShinjukuCharRig();
            rig.root = new GameObject("YutaOkkotsu");
            Material skinM = ProceduralMaterials.Solid(0xf3dfd4, 0.88f, 0f);
            Material whiteCoat = ProceduralMaterials.Solid(0xf2f4f8, 0.88f, 0.05f);
            Material blackM = ProceduralMaterials.Solid(0x161822, 0.88f, 0.10f);
            Material hairM = ProceduralMaterials.Solid(0x141620, 0.88f, 0.10f);
            Material goldM = ProceduralMaterials.Solid(0xf0c64c, 0.25f, 0.85f, 0xffd858, 0.4f);
            Material bladeGlowM = ProceduralMaterials.Unlit(0x88f4ff, 2.8f);
            Material faceM = ProceduralMaterials.Textured("yuta_face", ShinjukuFaceTextures.Yuta(), 0xffffff, 0.90f, 0f, false, 0f);
            rig.dynamicMats.Add(faceM);

            rig.body = new GameObject("Body").transform; rig.body.SetParent(rig.root.transform, false);
            rig.head = new GameObject("Head").transform; rig.head.SetParent(rig.body, false); rig.head.localPosition = new Vector3(0f, 1.58f, 0f);
            rig.armL = new GameObject("ArmL").transform; rig.armL.SetParent(rig.body, false); rig.armL.localPosition = new Vector3(-0.22f, 1.36f, 0f);
            rig.armR = new GameObject("ArmR").transform; rig.armR.SetParent(rig.body, false); rig.armR.localPosition = new Vector3(0.22f, 1.36f, 0f);
            rig.legL = new GameObject("LegL").transform; rig.legL.SetParent(rig.body, false); rig.legL.localPosition = new Vector3(-0.12f, 0.84f, 0f);
            rig.legR = new GameObject("LegR").transform; rig.legR.SetParent(rig.body, false); rig.legR.localPosition = new Vector3(0.12f, 0.84f, 0f);

            ProceduralMeshes.AttachCharParts(rig.body, rig.head, rig.armL, rig.armR, rig.legL, rig.legR,
                "jjk_char_yuta", new Dictionary<string, Material> {
                    { "white", whiteCoat }, { "black", blackM }, { "gold", goldM },
                    { "skin", skinM }, { "face", faceM }, { "hair", hairM }, { "shoe", blackM }
                }, fallbackMat: whiteCoat);

            rig.swordPivot = new GameObject("YutaKatana").transform;
            rig.swordPivot.SetParent(rig.armR, false);
            rig.swordPivot.localPosition = new Vector3(0.04f, -0.50f, 0.08f);
            ProceduralMeshes.AttachCharParts(rig.swordPivot, null, null, null, null, null, "jjk_yuta_katana",
                new Dictionary<string, Material> { { "hilt", whiteCoat }, { "gold", goldM }, { "blade", bladeGlowM } }, fallbackMat: bladeGlowM);

            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(ring.GetComponent<Collider>());
            ring.transform.SetParent(rig.root.transform, false);
            ring.transform.localPosition = new Vector3(0f, 0.10f, 0f);
            ring.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            ring.transform.localScale = Vector3.one * 2.8f;
            Material rm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
            rm.SetColor("_Color", new Color(0.45f, 0.92f, 1.0f));
            rm.SetColor("_InnerColor", new Color(1.0f, 0.72f, 0.92f));
            ring.GetComponent<Renderer>().sharedMaterial = rm;
            ring.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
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
        // 19. 特级过咒怨灵 · 里香 (Rika Orimoto — Blender FBX ~3.6m floating rig)
        // -------------------------------------------------------------------
        public static ShinjukuCharRig CreateRika()
        {
            ShinjukuCharRig rig = new ShinjukuCharRig();
            rig.root = new GameObject("RikaOrimoto");
            Material cursedM = ProceduralMaterials.Solid(0x16121e, 0.36f, 0.32f, 0x3b1858, 0.28f);
            Material eyeM = ProceduralMaterials.Unlit(0xfff2fb, 4.0f);
            Material maskRimM = ProceduralMaterials.Solid(0xe8e4f0, 0.42f, 0.12f, 0xd8c8e8, 0.25f);

            rig.body = new GameObject("Body").transform;
            rig.body.SetParent(rig.root.transform, false);
            ProceduralMeshes.AttachModel(rig.body, "RikaFbx", "jjk_rika", Vector3.zero, Vector3.one * 1.18f, cursedM,
                default, true, ProceduralMeshes.GetSmoothCapsule(12, 8));

            // Pale armored skull-mask visor accent & glowing cyclops eye
            Sph(rig.body, "MaskAccent", new Vector3(0f, 3.52f, 0.72f), new Vector3(0.42f, 0.48f, 0.22f), maskRimM, false);
            Sph(rig.body, "CyclopsEye", new Vector3(0f, 3.52f, 0.88f), new Vector3(0.24f, 0.24f, 0.14f), eyeM, false);

            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(ring.GetComponent<Collider>());
            ring.transform.SetParent(rig.root.transform, false);
            ring.transform.localPosition = new Vector3(0f, 0.14f, 0f);
            ring.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            ring.transform.localScale = Vector3.one * 4.4f;
            Material rm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
            rm.SetColor("_Color", new Color(0.76f, 0.28f, 1.0f));
            rm.SetColor("_InnerColor", new Color(1.0f, 0.90f, 1.0f));
            ring.GetComponent<Renderer>().sharedMaterial = rm;
            ring.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            rig.auraRing = ring.transform;
            rig.dynamicMats.Add(rm);

            rig.root.SetActive(false);
            return rig;
        }

        // -------------------------------------------------------------------
        // 20. Authentic Mutual Love Domain (真赝相爱 · 刀冢 + 巨型水引结)
        // -------------------------------------------------------------------
        public static GameObject CreateYutaDomainScene()
        {
            GameObject root = new GameObject("AuthenticMutualLoveDomain");
            Material floorM = ProceduralMaterials.Solid(0x2c1c28, 0.36f, 0.28f, 0x3b1e2e, 0.16f);
            Material bladeM = ProceduralMaterials.Solid(0xe6ecf4, 0.22f, 0.72f, 0x8adfff, 0.38f);
            Material knotM = ProceduralMaterials.Solid(0xf2e4ea, 0.36f, 0.22f, 0xff7da8, 0.58f);

            // Reflective dark rose-slate domain floor disk
            GameObject fl = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Object.Destroy(fl.GetComponent<Collider>());
            fl.transform.SetParent(root.transform, false);
            fl.transform.localPosition = new Vector3(0f, 0.03f, 0f);
            fl.transform.localScale = new Vector3(66f, 0.04f, 66f);
            fl.GetComponent<Renderer>().sharedMaterial = floorM;
            fl.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            // 14 Blender planted katana clusters forming the iconic sword graveyard encircling the arena
            System.Random rng = new System.Random(249251);
            for (int i = 0; i < 14; i++)
            {
                float a = (i / 14f) * Mathf.PI * 2f;
                float r = (i % 2 == 0) ? 17.5f : 23.5f;
                float px = Mathf.Cos(a) * r;
                float pz = Mathf.Sin(a) * r;
                float sc = 1.05f + (float)rng.NextDouble() * 0.48f;
                ProceduralMeshes.AttachModel(root.transform, "KatanaCluster_" + i, "jjk_yuta_katana_cluster",
                    new Vector3(px, 0f, pz), Vector3.one * sc, bladeM,
                    new Vector3(0f, i * 37f, 0f), true, ProceduralMeshes.GetCone(0.6f, 0.2f, 1.8f, 6));
            }

            // 5 giant suspended Mizuhiki Love Knots floating high above the battlefield
            Vector3[] knotPos = new Vector3[]
            {
                new Vector3(0f, 17.5f, -14f),
                new Vector3(-16f, 15.0f, -6f),
                new Vector3(16f, 15.0f, -6f),
                new Vector3(-12f, 18.5f, 14f),
                new Vector3(12f, 18.5f, 14f)
            };
            float[] knotYaw = new float[] { 0f, 42f, -42f, 138f, -138f };
            for (int k = 0; k < knotPos.Length; k++)
            {
                ProceduralMeshes.AttachModel(root.transform, "LoveKnot_" + k, "jjk_love_knot",
                    knotPos[k], Vector3.one * 2.25f, knotM,
                    new Vector3(0f, knotYaw[k], 0f), false, ProceduralMeshes.GetSmoothSphere(10, 6));
            }

            // Soft rose-ivory cathedral lighting from above
            GameObject lg1 = new GameObject("DomainRoseLight");
            lg1.transform.SetParent(root.transform, false);
            lg1.transform.localPosition = new Vector3(0f, 16f, -6f);
            Light l1 = lg1.AddComponent<Light>();
            l1.type = LightType.Point;
            l1.color = new Color(1.0f, 0.72f, 0.84f);
            l1.intensity = 6.2f;
            l1.range = 56f;

            // Subtle translucent horizon barrier ring (open sky so camera is never blocked!)
            Shader std = ProceduralMaterials.GetShader("Standard");
            Material wallM = new Material(std);
            wallM.SetFloat("_Mode", 3f);
            wallM.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            wallM.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            wallM.SetInt("_ZWrite", 0);
            wallM.EnableKeyword("_ALPHABLEND_ON");
            wallM.EnableKeyword("_EMISSION");
            wallM.renderQueue = 3020;
            wallM.color = new Color(0.92f, 0.56f, 0.70f, 0.14f);
            wallM.SetColor("_EmissionColor", new Color(0.95f, 0.42f, 0.62f) * 0.65f);
            for (int wi = 0; wi < 12; wi++)
            {
                float wa = (wi / 12f) * Mathf.PI * 2f;
                GameObject seg = Box(root.transform, "BarrierRib_" + wi,
                    new Vector3(Mathf.Cos(wa) * 30.5f, 9f, Mathf.Sin(wa) * 30.5f),
                    new Vector3(0.42f, 18f, 0.42f), wallM, new Vector3(0f, -wa * Mathf.Rad2Deg, 0f), false);
                seg.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }

            root.SetActive(false);
            return root;
        }

        // -------------------------------------------------------------------
        // 21. Hollow Wicker Basket (弥虚葛笼) & Jacob's Ladder Beam (雅各布天梯)
        // -------------------------------------------------------------------
        public static GameObject CreateHwbSphere()
        {
            GameObject root = new GameObject("HollowWickerBasket");
            Shader std = ProceduralMaterials.GetShader("Standard");
            Material domeM = new Material(std);
            domeM.SetFloat("_Mode", 3f);
            domeM.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            domeM.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            domeM.SetInt("_ZWrite", 0);
            domeM.EnableKeyword("_ALPHABLEND_ON");
            domeM.EnableKeyword("_EMISSION");
            domeM.renderQueue = 3070;
            domeM.color = new Color(1.0f, 0.84f, 0.30f, 0.24f);
            domeM.SetColor("_EmissionColor", new Color(1.0f, 0.78f, 0.24f) * 1.9f);

            Sph(root.transform, "HwbDome", new Vector3(0f, 1.35f, 0f), Vector3.one * 3.1f, domeM, false);

            Material bandM = ProceduralMaterials.Unlit(0xffe066, 3.2f);
            for (int i = 0; i < 3; i++)
            {
                GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Quad);
                Object.Destroy(ring.GetComponent<Collider>());
                ring.transform.SetParent(root.transform, false);
                ring.transform.localPosition = new Vector3(0f, 1.35f, 0f);
                ring.transform.localEulerAngles = new Vector3(i == 0 ? 90f : (i == 1 ? 35f : -35f), i * 60f, 0f);
                ring.transform.localScale = Vector3.one * 3.3f;
                Material rm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
                rm.SetColor("_Color", new Color(1.0f, 0.82f, 0.26f));
                rm.SetColor("_InnerColor", Color.white);
                ring.GetComponent<Renderer>().sharedMaterial = rm;
                ring.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            Box(root.transform, "WickerBarH", new Vector3(0f, 1.35f, 0f), new Vector3(3.15f, 0.08f, 0.08f), bandM, default, false);
            root.SetActive(false);
            return root;
        }

        public static GameObject CreateJacobLadderPillar()
        {
            GameObject root = new GameObject("JacobLadderPillar");
            Shader std = ProceduralMaterials.GetShader("Standard");
            Material outerM = new Material(std);
            outerM.SetFloat("_Mode", 3f);
            outerM.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            outerM.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            outerM.SetInt("_ZWrite", 0);
            outerM.EnableKeyword("_ALPHABLEND_ON");
            outerM.EnableKeyword("_EMISSION");
            outerM.renderQueue = 3080;
            outerM.color = new Color(1.0f, 0.90f, 0.45f, 0.36f);
            outerM.SetColor("_EmissionColor", new Color(1.0f, 0.90f, 0.50f) * 3.2f);

            GameObject outer = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Object.Destroy(outer.GetComponent<Collider>());
            outer.transform.SetParent(root.transform, false);
            outer.transform.localPosition = new Vector3(0f, 23f, 0f);
            outer.transform.localScale = new Vector3(5.6f, 23f, 5.6f);
            outer.GetComponent<Renderer>().sharedMaterial = outerM;
            outer.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            Material coreM = ProceduralMaterials.Unlit(0xfffbe6, 4.4f);
            GameObject core = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Object.Destroy(core.GetComponent<Collider>());
            core.transform.SetParent(root.transform, false);
            core.transform.localPosition = new Vector3(0f, 23f, 0f);
            core.transform.localScale = new Vector3(2.1f, 23f, 2.1f);
            core.GetComponent<Renderer>().sharedMaterial = coreM;
            core.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            GameObject sigil = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(sigil.GetComponent<Collider>());
            sigil.transform.SetParent(root.transform, false);
            sigil.transform.localPosition = new Vector3(0f, 0.16f, 0f);
            sigil.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            sigil.transform.localScale = Vector3.one * 8.5f;
            Material sm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
            sm.SetColor("_Color", new Color(1.0f, 0.88f, 0.38f));
            sm.SetColor("_InnerColor", Color.white);
            sigil.GetComponent<Renderer>().sharedMaterial = sm;
            sigil.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            root.SetActive(false);
            return root;
        }

        // -------------------------------------------------------------------
        // 22. 禅院真希 (Maki Zenin — Zero CE Heavenly Restriction & SSK)
        // -------------------------------------------------------------------
        private static Texture2D _makiFaceTex, _kusaFaceTex;

        private static Texture2D GetMakiFaceTexture()
        {
            if (_makiFaceTex != null) return _makiFaceTex;
            int w = 256, h = 256;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color skin = new Color(0.92f, 0.80f, 0.72f);
            Color burn = new Color(0.76f, 0.56f, 0.50f);
            Color ink = new Color(0.08f, 0.08f, 0.12f);
            Color eye = new Color(0.18f, 0.16f, 0.20f);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)(w - 1) - 0.5f;
                    float v = y / (float)(h - 1);
                    Color c = (u > 0.10f && v > 0.22f && v < 0.76f) ? Color.Lerp(skin, burn, 0.45f) : skin;
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float eu = (u - s * 0.15f) / 0.084f, ev = (v - 0.56f) / 0.036f;
                        if (eu * eu + ev * ev < 1f) c = ink;
                        float iru = (u - s * 0.15f) / 0.042f, irv = (v - 0.56f) / 0.026f;
                        if (iru * iru + irv * irv < 1f) c = eye;
                        if (Mathf.Abs(u - s * 0.15f) < 0.09f && Mathf.Abs(v - 0.64f) < 0.013f) c = ink;
                    }
                    if (Mathf.Abs(u) < 0.11f && Mathf.Abs(v - 0.29f) < 0.013f) c = ink;
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            _makiFaceTex = tex;
            return tex;
        }

        private static Texture2D GetKusakabeFaceTexture()
        {
            if (_kusaFaceTex != null) return _kusaFaceTex;
            int w = 256, h = 256;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color skin = new Color(0.91f, 0.78f, 0.68f);
            Color stubble = new Color(0.56f, 0.48f, 0.42f);
            Color ink = new Color(0.09f, 0.08f, 0.10f);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)(w - 1) - 0.5f;
                    float v = y / (float)(h - 1);
                    Color c = (v < 0.34f && Mathf.Abs(u) < 0.28f) ? Color.Lerp(skin, stubble, 0.40f) : skin;
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float eu = (u - s * 0.15f) / 0.08f, ev = (v - 0.56f) / 0.028f;
                        if (eu * eu + ev * ev < 1f) c = ink;
                        if (Mathf.Abs(u - s * 0.15f) < 0.09f && Mathf.Abs(v - 0.64f) < 0.015f) c = ink;
                    }
                    if (Mathf.Abs(u) < 0.13f && Mathf.Abs(v - 0.29f) < 0.013f) c = ink;
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            _kusaFaceTex = tex;
            return tex;
        }

        public static ShinjukuCharRig CreateMaki()
        {
            ShinjukuCharRig rig = new ShinjukuCharRig();
            rig.root = new GameObject("MakiZenin");
            Material skinM = ProceduralMaterials.Solid(0xeac8b4, 0.88f, 0f);
            Material suitM = ProceduralMaterials.Solid(0x161c22, 0.88f, 0.14f);
            Material beltM = ProceduralMaterials.Solid(0x2a2420, 0.88f, 0.22f);
            Material hairM = ProceduralMaterials.Solid(0x101c16, 0.88f, 0.10f);
            Material sskM = ProceduralMaterials.Solid(0xdce6ea, 0.22f, 0.80f, 0x8cf4e0, 0.42f);
            Material faceM = ProceduralMaterials.Textured("maki_face", ShinjukuFaceTextures.Maki(), 0xffffff, 0.90f, 0f, false, 0f);
            rig.dynamicMats.Add(faceM);

            rig.body = new GameObject("Body").transform; rig.body.SetParent(rig.root.transform, false);
            rig.head = new GameObject("Head").transform; rig.head.SetParent(rig.body, false); rig.head.localPosition = new Vector3(0f, 1.54f, 0f);
            rig.armL = new GameObject("ArmL").transform; rig.armL.SetParent(rig.body, false); rig.armL.localPosition = new Vector3(-0.25f, 1.35f, 0f);
            rig.armR = new GameObject("ArmR").transform; rig.armR.SetParent(rig.body, false); rig.armR.localPosition = new Vector3(0.25f, 1.35f, 0f);
            rig.legL = new GameObject("LegL").transform; rig.legL.SetParent(rig.body, false); rig.legL.localPosition = new Vector3(-0.12f, 0.84f, 0f);
            rig.legR = new GameObject("LegR").transform; rig.legR.SetParent(rig.body, false); rig.legR.localPosition = new Vector3(0.12f, 0.84f, 0f);

            ProceduralMeshes.AttachCharParts(rig.body, rig.head, rig.armL, rig.armR, rig.legL, rig.legR,
                "jjk_char_maki", new Dictionary<string, Material> {
                    { "suit", suitM }, { "belt", beltM }, { "skin", skinM }, { "face", faceM }, { "boot", beltM }
                }, fallbackMat: suitM);
            ProceduralMeshes.AttachModel(rig.head, "MakiHairFbx", "jjk_maki_hair", Vector3.zero, Vector3.one * 0.96f, hairM,
                default, true, ProceduralMeshes.GetSmoothSphere(12, 8));

            rig.swordPivot = new GameObject("SplitSoulKatana").transform;
            rig.swordPivot.SetParent(rig.armR, false);
            rig.swordPivot.localPosition = new Vector3(0.04f, -0.50f, 0.08f);
            ProceduralMeshes.AttachModel(rig.swordPivot, "SskFbx", "jjk_maki_ssk", Vector3.zero, Vector3.one * 1.12f, sskM,
                default, true, ProceduralMeshes.GetSmoothCapsule(6, 4));
            Material furM = ProceduralMaterials.Solid(0xf4f6f8, 0.85f, 0f);
            Sph(rig.swordPivot, "FurGuardAccent", new Vector3(0f, 0f, 0.07f), new Vector3(0.28f, 0.28f, 0.14f), furM, false);

            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(ring.GetComponent<Collider>());
            ring.transform.SetParent(rig.root.transform, false);
            ring.transform.localPosition = new Vector3(0f, 0.10f, 0f);
            ring.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            ring.transform.localScale = Vector3.one * 2.5f;
            Material rm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
            rm.SetColor("_Color", new Color(0.75f, 0.96f, 0.92f));
            rm.SetColor("_InnerColor", Color.white);
            ring.GetComponent<Renderer>().sharedMaterial = rm;
            ring.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            rig.auraRing = ring.transform;
            rig.dynamicMats.Add(rm);

            GameObject sh = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(sh.GetComponent<Collider>());
            sh.transform.SetParent(rig.root.transform, false);
            sh.transform.localPosition = new Vector3(0f, 0.02f, 0f);
            sh.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            sh.transform.localScale = Vector3.one * 1.45f;
            sh.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.GetBlobShadowMaterial();
            sh.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            rig.root.SetActive(false);
            return rig;
        }

        // -------------------------------------------------------------------
        // 23. 日下部笃也 (Atsuya Kusakabe — Trench Coat, Steel & Energy Blade)
        // -------------------------------------------------------------------
        public static ShinjukuCharRig CreateKusakabe()
        {
            ShinjukuCharRig rig = new ShinjukuCharRig();
            rig.root = new GameObject("AtsuyaKusakabe");
            Material skinM = ProceduralMaterials.Solid(0xe8ccb8, 0.88f, 0f);
            Material coatM = ProceduralMaterials.Solid(0xc4b08c, 0.88f, 0.04f);
            Material shirtM = ProceduralMaterials.Solid(0xf2f4f8, 0.88f, 0.04f);
            Material darkM = ProceduralMaterials.Solid(0x202026, 0.88f, 0.08f);
            Material steelM = ProceduralMaterials.Solid(0xd6dde6, 0.24f, 0.85f);
            Material energyM = ProceduralMaterials.Unlit(0x6cf4ff, 3.8f);
            Material faceM = ProceduralMaterials.Textured("kusa_face", ShinjukuFaceTextures.Kusakabe(), 0xffffff, 0.90f, 0f, false, 0f);
            rig.dynamicMats.Add(faceM);

            rig.body = new GameObject("Body").transform; rig.body.SetParent(rig.root.transform, false);
            rig.head = new GameObject("Head").transform; rig.head.SetParent(rig.body, false); rig.head.localPosition = new Vector3(0f, 1.60f, 0f);
            rig.armL = new GameObject("ArmL").transform; rig.armL.SetParent(rig.body, false); rig.armL.localPosition = new Vector3(-0.23f, 1.38f, 0f);
            rig.armR = new GameObject("ArmR").transform; rig.armR.SetParent(rig.body, false); rig.armR.localPosition = new Vector3(0.23f, 1.38f, 0f);
            rig.legL = new GameObject("LegL").transform; rig.legL.SetParent(rig.body, false); rig.legL.localPosition = new Vector3(-0.13f, 0.84f, 0f);
            rig.legR = new GameObject("LegR").transform; rig.legR.SetParent(rig.body, false); rig.legR.localPosition = new Vector3(0.13f, 0.84f, 0f);

            ProceduralMeshes.AttachCharParts(rig.body, rig.head, rig.armL, rig.armR, rig.legL, rig.legR,
                "jjk_char_kusakabe", new Dictionary<string, Material> {
                    { "coat", coatM }, { "shirt", shirtM }, { "dark", darkM },
                    { "skin", skinM }, { "face", faceM }, { "hair", darkM }, { "shoe", darkM }
                }, fallbackMat: coatM);

            rig.swordPivot = new GameObject("KusakabeSwordPivot").transform;
            rig.swordPivot.SetParent(rig.armR, false);
            rig.swordPivot.localPosition = new Vector3(0.04f, -0.50f, 0.08f);

            rig.steelBladeRoot = new GameObject("SteelBlade").transform;
            rig.steelBladeRoot.SetParent(rig.swordPivot, false);
            ProceduralMeshes.AttachModel(rig.steelBladeRoot, "KusaKatanaFbx", "jjk_kusakabe_katana", Vector3.zero, Vector3.one * 1.15f, steelM,
                default, true, ProceduralMeshes.GetSmoothCapsule(6, 4));

            rig.energyBladeRoot = new GameObject("EnergyBlade").transform;
            rig.energyBladeRoot.SetParent(rig.swordPivot, false);
            Box(rig.energyBladeRoot, "Hilt", new Vector3(0f, 0f, -0.14f), new Vector3(0.055f, 0.055f, 0.34f), darkM);
            Box(rig.energyBladeRoot, "Guard", new Vector3(0f, 0f, 0.04f), new Vector3(0.20f, 0.20f, 0.03f), steelM);
            Box(rig.energyBladeRoot, "CEBlade", new Vector3(0f, 0f, 0.80f), new Vector3(0.055f, 0.09f, 1.52f), energyM, default, false);
            rig.energyBladeRoot.gameObject.SetActive(false);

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
        // 24. New Shadow Style Simple Domain Ring & Ch. 254 X-Slash VFX
        // -------------------------------------------------------------------
        public static GameObject CreateSimpleDomainRing()
        {
            GameObject root = new GameObject("SimpleDomainRing");
            Material ringM = ProceduralMaterials.Unlit(0x6cf4ff, 3.6f);
            ProceduralMeshes.AttachModel(root.transform, "SdRingFbx", "jjk_simple_domain_ring",
                new Vector3(0f, 0.16f, 0f), new Vector3(1f, 4.0f, 1f), ringM,
                default, false, ProceduralMeshes.GetSmoothSphere(8, 4));

            // Crisp glowing cyan double-circle LineRenderers guaranteed visible above cobblestone floor
            int segs = 48;
            float[] radii = new float[] { 1.0f, 0.80f };
            float[] widths = new float[] { 0.24f, 0.11f };
            for (int ri = 0; ri < radii.Length; ri++)
            {
                GameObject lGo = new GameObject("SdLine_" + ri);
                lGo.transform.SetParent(root.transform, false);
                LineRenderer lr = lGo.AddComponent<LineRenderer>();
                lr.useWorldSpace = false;
                lr.loop = true;
                lr.positionCount = segs;
                lr.startWidth = widths[ri];
                lr.endWidth = widths[ri];
                lr.material = ProceduralMaterials.Unlit(ri == 0 ? 0x6cf4ff : 0xffffff, 3.6f);
                lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                for (int s = 0; s < segs; s++)
                {
                    float a = (s / (float)segs) * Mathf.PI * 2f;
                    lr.SetPosition(s, new Vector3(Mathf.Cos(a) * radii[ri], 0.18f, Mathf.Sin(a) * radii[ri]));
                }
            }

            // Soft glowing translucent base aura disc
            GameObject glow = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(glow.GetComponent<Collider>());
            glow.transform.SetParent(root.transform, false);
            glow.transform.localPosition = new Vector3(0f, 0.12f, 0f);
            glow.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            glow.transform.localScale = Vector3.one * 2.08f;
            Material gm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
            gm.SetColor("_Color", new Color(0.32f, 0.94f, 1.0f));
            gm.SetColor("_InnerColor", Color.white);
            glow.GetComponent<Renderer>().sharedMaterial = gm;
            glow.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            root.SetActive(false);
            return root;
        }

        public static GameObject CreateXSlashVfx()
        {
            GameObject root = new GameObject("KusakabeXSlash");
            Material redM = ProceduralMaterials.Unlit(0xff1e2e, 4.0f);
            Material whiteM = ProceduralMaterials.Unlit(0xffffff, 4.4f);
            Box(root.transform, "SlashA", Vector3.zero, new Vector3(14f, 0.28f, 0.55f), redM, new Vector3(0f, 0f, 38f), false);
            Box(root.transform, "SlashACore", Vector3.zero, new Vector3(14f, 0.12f, 0.62f), whiteM, new Vector3(0f, 0f, 38f), false);
            Box(root.transform, "SlashB", Vector3.zero, new Vector3(14f, 0.28f, 0.55f), redM, new Vector3(0f, 0f, -38f), false);
            Box(root.transform, "SlashBCore", Vector3.zero, new Vector3(14f, 0.12f, 0.62f), whiteM, new Vector3(0f, 0f, -38f), false);
            root.SetActive(false);
            return root;
        }

        // -------------------------------------------------------------------
        // 25. 米格尔 (Miguel — Dark-skinned athletic rig, white shirt & beret)
        // -------------------------------------------------------------------
        public static ShinjukuCharRig CreateMiguel()
        {
            ShinjukuCharRig rig = new ShinjukuCharRig();
            rig.root = new GameObject("Miguel");
            Material skinM = ProceduralMaterials.Solid(0x523426, 0.88f, 0.06f);
            Material shirtM = ProceduralMaterials.Solid(0xf4f2ee, 0.88f, 0.04f);
            Material vestM = ProceduralMaterials.Solid(0x28242c, 0.88f, 0.08f);
            Material goldM = ProceduralMaterials.Solid(0xf5c84c, 0.30f, 0.72f, 0xffd248, 0.48f);
            Material beretM = ProceduralMaterials.Solid(0x8c2426, 0.88f, 0.08f);
            Material faceM = ProceduralMaterials.Textured("miguel_face", ShinjukuFaceTextures.Miguel(), 0xffffff, 0.90f, 0f, false, 0f);
            rig.dynamicMats.Add(faceM);

            rig.body = new GameObject("Body").transform; rig.body.SetParent(rig.root.transform, false);
            rig.head = new GameObject("Head").transform; rig.head.SetParent(rig.body, false); rig.head.localPosition = new Vector3(0f, 1.66f, 0f);
            rig.armL = new GameObject("ArmL").transform; rig.armL.SetParent(rig.body, false); rig.armL.localPosition = new Vector3(-0.32f, 1.42f, 0f);
            rig.armR = new GameObject("ArmR").transform; rig.armR.SetParent(rig.body, false); rig.armR.localPosition = new Vector3(0.32f, 1.42f, 0f);
            rig.legL = new GameObject("LegL").transform; rig.legL.SetParent(rig.body, false); rig.legL.localPosition = new Vector3(-0.14f, 0.86f, 0f);
            rig.legR = new GameObject("LegR").transform; rig.legR.SetParent(rig.body, false); rig.legR.localPosition = new Vector3(0.14f, 0.86f, 0f);

            ProceduralMeshes.AttachCharParts(rig.body, rig.head, rig.armL, rig.armR, rig.legL, rig.legR,
                "jjk_char_miguel", new Dictionary<string, Material> {
                    { "shirt", shirtM }, { "vest", vestM }, { "gold", goldM },
                    { "skin", skinM }, { "face", faceM }, { "glasses", vestM }, { "shoe", vestM }
                }, fallbackMat: shirtM);
            ProceduralMeshes.AttachModel(rig.head, "MiguelBeretFbx", "jjk_miguel_gear", new Vector3(0f, 0.02f, 0f), Vector3.one * 0.98f, beretM,
                default, true, ProceduralMeshes.GetSmoothSphere(12, 8));

            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(ring.GetComponent<Collider>());
            ring.transform.SetParent(rig.root.transform, false);
            ring.transform.localPosition = new Vector3(0f, 0.14f, 0f);
            ring.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            ring.transform.localScale = Vector3.one * 22f;
            Material rm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
            rm.SetColor("_Color", new Color(1.0f, 0.82f, 0.24f));
            rm.SetColor("_InnerColor", new Color(1.0f, 0.96f, 0.68f));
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
            sh.transform.localScale = Vector3.one * 1.65f;
            sh.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.GetBlobShadowMaterial();
            sh.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            rig.root.SetActive(false);
            return rig;
        }

        // -------------------------------------------------------------------
        // 26. 拉鲁 (Larue — Blonde muscular rig with pink Heart-Catch emblem)
        // -------------------------------------------------------------------
        public static ShinjukuCharRig CreateLarue()
        {
            ShinjukuCharRig rig = new ShinjukuCharRig();
            rig.root = new GameObject("Larue");
            Material skinM = ProceduralMaterials.Solid(0xe8c8b4, 0.88f, 0f);
            Material jacketM = ProceduralMaterials.Solid(0x2e2636, 0.88f, 0.12f);
            Material hairM = ProceduralMaterials.Solid(0xf2d268, 0.88f, 0.06f);
            Material heartM = ProceduralMaterials.Unlit(0xff5ea8, 2.8f);
            Material faceM = ProceduralMaterials.Textured("larue_face", ShinjukuFaceTextures.Larue(), 0xffffff, 0.90f, 0f, false, 0f);
            rig.dynamicMats.Add(faceM);

            rig.body = new GameObject("Body").transform; rig.body.SetParent(rig.root.transform, false);
            rig.head = new GameObject("Head").transform; rig.head.SetParent(rig.body, false); rig.head.localPosition = new Vector3(0f, 1.66f, 0f);
            rig.armL = new GameObject("ArmL").transform; rig.armL.SetParent(rig.body, false); rig.armL.localPosition = new Vector3(-0.27f, 1.42f, 0f);
            rig.armR = new GameObject("ArmR").transform; rig.armR.SetParent(rig.body, false); rig.armR.localPosition = new Vector3(0.27f, 1.42f, 0f);
            rig.legL = new GameObject("LegL").transform; rig.legL.SetParent(rig.body, false); rig.legL.localPosition = new Vector3(-0.14f, 0.86f, 0f);
            rig.legR = new GameObject("LegR").transform; rig.legR.SetParent(rig.body, false); rig.legR.localPosition = new Vector3(0.14f, 0.86f, 0f);

            ProceduralMeshes.AttachCharParts(rig.body, rig.head, rig.armL, rig.armR, rig.legL, rig.legR,
                "jjk_char_larue", new Dictionary<string, Material> {
                    { "skin", skinM }, { "jacket", jacketM }, { "heart", heartM },
                    { "face", faceM }, { "hair", hairM }, { "boot", jacketM }
                }, fallbackMat: jacketM);

            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(ring.GetComponent<Collider>());
            ring.transform.SetParent(rig.root.transform, false);
            ring.transform.localPosition = new Vector3(0f, 0.10f, 0f);
            ring.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            ring.transform.localScale = Vector3.one * 2.8f;
            Material rm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
            rm.SetColor("_Color", new Color(1.0f, 0.36f, 0.72f));
            rm.SetColor("_InnerColor", Color.white);
            ring.GetComponent<Renderer>().sharedMaterial = rm;
            ring.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            rig.auraRing = ring.transform;
            rig.dynamicMats.Add(rm);

            GameObject sh = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(sh.GetComponent<Collider>());
            sh.transform.SetParent(rig.root.transform, false);
            sh.transform.localPosition = new Vector3(0f, 0.02f, 0f);
            sh.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            sh.transform.localScale = Vector3.one * 1.65f;
            sh.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.GetBlobShadowMaterial();
            sh.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            rig.root.SetActive(false);
            return rig;
        }

        // -------------------------------------------------------------------
        // 27. Larue Giant Spectral Hand (Translucent luminous pink FBX)
        // -------------------------------------------------------------------
        public static GameObject CreateLarueSpectralHand()
        {
            GameObject root = new GameObject("LarueSpectralHand");
            Material hm = new Material(ProceduralMaterials.GetShader("Standard"));
            hm.SetFloat("_Mode", 3f);
            hm.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            hm.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            hm.SetInt("_ZWrite", 0);
            hm.EnableKeyword("_ALPHABLEND_ON");
            hm.EnableKeyword("_EMISSION");
            hm.renderQueue = 3075;
            hm.color = new Color(1.0f, 0.38f, 0.72f, 0.64f);
            hm.SetColor("_EmissionColor", new Color(1.0f, 0.32f, 0.68f) * 2.2f);
            ProceduralMeshes.AttachModel(root.transform, "LarueHandFbx", "jjk_larue_hand",
                new Vector3(0f, 1.4f, 0f), Vector3.one * 1.65f, hm,
                new Vector3(90f, 0f, 0f), false, ProceduralMeshes.GetSmoothSphere(12, 8));

            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(ring.GetComponent<Collider>());
            ring.transform.SetParent(root.transform, false);
            ring.transform.localPosition = new Vector3(0f, 0.14f, 0f);
            ring.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            ring.transform.localScale = Vector3.one * 7.6f;
            Material rm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
            rm.SetColor("_Color", new Color(1.0f, 0.34f, 0.70f));
            rm.SetColor("_InnerColor", Color.white);
            ring.GetComponent<Renderer>().sharedMaterial = rm;
            ring.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            root.SetActive(false);
            return root;
        }

        // -------------------------------------------------------------------
        // 28. 胀相 (Choso — Pale face w/ red nose mark, twin upright ponytails)
        // -------------------------------------------------------------------
        private static Texture2D _chosoFaceTex;

        private static Texture2D GetChosoFaceTexture()
        {
            if (_chosoFaceTex != null) return _chosoFaceTex;
            int w = 256, h = 256;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color skin = new Color(0.95f, 0.89f, 0.85f);
            Color ink = new Color(0.10f, 0.08f, 0.12f);
            Color mark = new Color(0.72f, 0.10f, 0.16f);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)(w - 1) - 0.5f;
                    float v = y / (float)(h - 1);
                    Color c = skin;
                    // Iconic horizontal crimson blood mark across nose bridge!
                    if (Mathf.Abs(u) < 0.24f && Mathf.Abs(v - 0.45f) < 0.030f) c = mark;
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float eu = (u - s * 0.15f) / 0.082f, ev = (v - 0.56f) / 0.034f;
                        if (eu * eu + ev * ev < 1f) c = ink;
                        if (Mathf.Abs(u - s * 0.15f) < 0.082f && Mathf.Abs(v - 0.65f) < 0.012f) c = ink;
                    }
                    if (Mathf.Abs(u) < 0.085f && Mathf.Abs(v - 0.27f) < 0.011f) c = ink;
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            _chosoFaceTex = tex;
            return tex;
        }

        public static ShinjukuCharRig CreateChoso()
        {
            ShinjukuCharRig rig = new ShinjukuCharRig();
            rig.root = new GameObject("Choso");
            Material skinM = ProceduralMaterials.Solid(0xf2e2d8, 0.88f, 0f);
            Material topM = ProceduralMaterials.Solid(0x2c202a, 0.88f, 0.08f);
            Material scarfM = ProceduralMaterials.Solid(0xefeae4, 0.88f, 0.02f);
            Material hairM = ProceduralMaterials.Solid(0x18141c, 0.88f, 0.10f);
            Material faceM = ProceduralMaterials.Textured("choso_face", ShinjukuFaceTextures.Choso(), 0xffffff, 0.90f, 0f, false, 0f);
            rig.dynamicMats.Add(faceM);

            rig.body = new GameObject("Body").transform; rig.body.SetParent(rig.root.transform, false);
            rig.head = new GameObject("Head").transform; rig.head.SetParent(rig.body, false); rig.head.localPosition = new Vector3(0f, 1.58f, 0f);
            rig.armL = new GameObject("ArmL").transform; rig.armL.SetParent(rig.body, false); rig.armL.localPosition = new Vector3(-0.28f, 1.36f, 0f);
            rig.armR = new GameObject("ArmR").transform; rig.armR.SetParent(rig.body, false); rig.armR.localPosition = new Vector3(0.28f, 1.36f, 0f);
            rig.legL = new GameObject("LegL").transform; rig.legL.SetParent(rig.body, false); rig.legL.localPosition = new Vector3(-0.13f, 0.84f, 0f);
            rig.legR = new GameObject("LegR").transform; rig.legR.SetParent(rig.body, false); rig.legR.localPosition = new Vector3(0.13f, 0.84f, 0f);

            ProceduralMeshes.AttachCharParts(rig.body, rig.head, rig.armL, rig.armR, rig.legL, rig.legR,
                "jjk_char_choso", new Dictionary<string, Material> {
                    { "tunic", topM }, { "scarf", scarfM }, { "skin", skinM }, { "face", faceM }, { "shoe", topM }
                }, fallbackMat: topM);
            ProceduralMeshes.AttachModel(rig.head, "ChosoHairFbx", "jjk_choso_hair", Vector3.zero, Vector3.one * 0.98f, hairM,
                default, true, ProceduralMeshes.GetSmoothSphere(12, 8));

            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(ring.GetComponent<Collider>());
            ring.transform.SetParent(rig.root.transform, false);
            ring.transform.localPosition = new Vector3(0f, 0.10f, 0f);
            ring.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            ring.transform.localScale = Vector3.one * 2.6f;
            Material rm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
            rm.SetColor("_Color", new Color(0.86f, 0.08f, 0.16f));
            rm.SetColor("_InnerColor", new Color(1.0f, 0.44f, 0.48f));
            ring.GetComponent<Renderer>().sharedMaterial = rm;
            ring.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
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
        // 29. Round 8 VFX: Scissor Dismantle Line, Supernova, Fuga Pillar & Blood Dome
        // -------------------------------------------------------------------
        public static GameObject CreateScissorLineVfx()
        {
            GameObject root = new GameObject("YujiScissorLine");
            Material dashM = ProceduralMaterials.Unlit(0xffffff, 3.8f);
            Material redEdgeM = ProceduralMaterials.Unlit(0xff2842, 3.2f);
            for (int i = 0; i < 8; i++)
            {
                float z = 0.9f + i * 1.15f;
                Box(root.transform, "Dash_" + i, new Vector3(0f, 0.16f, z), new Vector3(0.18f, 0.04f, 0.72f), dashM, default, false);
            }
            Box(root.transform, "EdgeL", new Vector3(-1.35f, 0.14f, 4.75f), new Vector3(0.08f, 0.04f, 9.5f), redEdgeM, default, false);
            Box(root.transform, "EdgeR", new Vector3(1.35f, 0.14f, 4.75f), new Vector3(0.08f, 0.04f, 9.5f), redEdgeM, default, false);
            // Stylized scissor icon at origin
            Box(root.transform, "BladeA", new Vector3(0f, 0.35f, 0.7f), new Vector3(0.12f, 0.05f, 1.35f), dashM, new Vector3(0f, 18f, 0f), false);
            Box(root.transform, "BladeB", new Vector3(0f, 0.35f, 0.7f), new Vector3(0.12f, 0.05f, 1.35f), dashM, new Vector3(0f, -18f, 0f), false);
            root.SetActive(false);
            return root;
        }

        public static GameObject CreateSupernovaOrbs()
        {
            GameObject root = new GameObject("ChosoSupernovaOrbs");
            Material bloodM = ProceduralMaterials.Unlit(0xd61428, 3.4f);
            Material coreM = ProceduralMaterials.Unlit(0xff7888, 3.8f);
            for (int i = 0; i < 4; i++)
            {
                float a = (i / 4f) * Mathf.PI * 2f;
                Vector3 p = new Vector3(Mathf.Cos(a) * 2.8f, 1.25f, Mathf.Sin(a) * 2.8f);
                Sph(root.transform, "BloodOrb_" + i, p, Vector3.one * 0.68f, bloodM, false);
                Sph(root.transform, "BloodCore_" + i, p, Vector3.one * 0.30f, coreM, false);
            }
            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(ring.GetComponent<Collider>());
            ring.transform.SetParent(root.transform, false);
            ring.transform.localPosition = new Vector3(0f, 0.14f, 0f);
            ring.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            ring.transform.localScale = Vector3.one * 11.0f;
            Material rm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
            rm.SetColor("_Color", new Color(0.95f, 0.12f, 0.22f));
            rm.SetColor("_InnerColor", new Color(1.0f, 0.56f, 0.42f));
            ring.GetComponent<Renderer>().sharedMaterial = rm;
            ring.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            root.SetActive(false);
            return root;
        }

        public static GameObject CreateFugaInfernoPillar()
        {
            GameObject root = new GameObject("FugaInfernoPillar");
            Material coreM = ProceduralMaterials.Unlit(0xfff4c8, 4.6f);
            Material fireM = new Material(ProceduralMaterials.GetShader("Standard"));
            fireM.SetFloat("_Mode", 3f);
            fireM.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            fireM.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            fireM.SetInt("_ZWrite", 0);
            fireM.EnableKeyword("_ALPHABLEND_ON");
            fireM.EnableKeyword("_EMISSION");
            fireM.renderQueue = 3080;
            fireM.color = new Color(1.0f, 0.36f, 0.06f, 0.72f);
            fireM.SetColor("_EmissionColor", new Color(1.0f, 0.46f, 0.08f) * 3.2f);

            GameObject core = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Object.Destroy(core.GetComponent<Collider>());
            core.transform.SetParent(root.transform, false);
            core.transform.localPosition = new Vector3(0f, 20f, 0f);
            core.transform.localScale = new Vector3(6.8f, 20f, 6.8f);
            core.GetComponent<Renderer>().sharedMaterial = coreM;
            core.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            GameObject outer = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Object.Destroy(outer.GetComponent<Collider>());
            outer.transform.SetParent(root.transform, false);
            outer.transform.localPosition = new Vector3(0f, 20f, 0f);
            outer.transform.localScale = new Vector3(13.5f, 20f, 13.5f);
            outer.GetComponent<Renderer>().sharedMaterial = fireM;
            outer.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            GameObject baseRing = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(baseRing.GetComponent<Collider>());
            baseRing.transform.SetParent(root.transform, false);
            baseRing.transform.localPosition = new Vector3(0f, 0.25f, 0f);
            baseRing.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            baseRing.transform.localScale = Vector3.one * 34f;
            Material rm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
            rm.SetColor("_Color", new Color(1.0f, 0.45f, 0.10f));
            rm.SetColor("_InnerColor", new Color(1.0f, 0.96f, 0.72f));
            baseRing.GetComponent<Renderer>().sharedMaterial = rm;
            baseRing.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            root.SetActive(false);
            return root;
        }

        public static GameObject CreateBloodShieldDome()
        {
            GameObject root = new GameObject("ChosoBloodShieldDome");
            Material dm = new Material(ProceduralMaterials.GetShader("Standard"));
            dm.SetFloat("_Mode", 3f);
            dm.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            dm.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            dm.SetInt("_ZWrite", 0);
            dm.EnableKeyword("_ALPHABLEND_ON");
            dm.EnableKeyword("_EMISSION");
            dm.renderQueue = 3070;
            dm.color = new Color(0.72f, 0.08f, 0.16f, 0.62f);
            dm.SetColor("_EmissionColor", new Color(0.95f, 0.16f, 0.24f) * 1.6f);
            ProceduralMeshes.AttachModel(root.transform, "BloodDomeFbx", "jjk_blood_shield_dome",
                Vector3.zero, Vector3.one, dm,
                default, false, ProceduralMeshes.GetSmoothSphere(16, 10));
            root.SetActive(false);
            return root;
        }

        // -------------------------------------------------------------------
        // 30. 东堂葵 (Aoi Todo — Topknot, Scarred Face & Vibraslap Prosthesis!)
        // -------------------------------------------------------------------
        private static Texture2D _todoFaceTex;

        private static Texture2D GetTodoFaceTexture()
        {
            if (_todoFaceTex != null) return _todoFaceTex;
            int w = 256, h = 256;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color skin = new Color(0.90f, 0.74f, 0.64f);
            Color ink = new Color(0.10f, 0.08f, 0.12f);
            Color scar = new Color(0.70f, 0.34f, 0.34f);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)(w - 1) - 0.5f;
                    float v = y / (float)(h - 1);
                    Color c = skin;
                    // Iconic diagonal facial scar across left cheek/brow
                    if (Mathf.Abs((u + 0.14f) - (v - 0.52f) * 0.42f) < 0.018f && v > 0.24f && v < 0.76f)
                        c = scar;
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float eu = (u - s * 0.15f) / 0.075f, ev = (v - 0.56f) / 0.032f;
                        if (eu * eu + ev * ev < 1f) c = ink;
                        if (Mathf.Abs(u - s * 0.15f) < 0.088f && Mathf.Abs(v - 0.66f) < 0.016f) c = ink;
                    }
                    if (Mathf.Abs(u) < 0.12f && Mathf.Abs(v - 0.28f) < 0.020f) c = ink; // Bold grin
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            _todoFaceTex = tex;
            return tex;
        }

        public static ShinjukuCharRig CreateTodo()
        {
            ShinjukuCharRig rig = new ShinjukuCharRig();
            rig.root = new GameObject("AoiTodo");
            Material skinM = ProceduralMaterials.Solid(0xe4b89c, 0.88f, 0.04f);
            Material pantsM = ProceduralMaterials.Solid(0x282430, 0.88f, 0.08f);
            Material sashM = ProceduralMaterials.Solid(0xf2f0ea, 0.88f, 0.04f);
            Material hairM = ProceduralMaterials.Solid(0x16141a, 0.88f, 0.10f);
            Material vibraWoodM = ProceduralMaterials.Solid(0xb07232, 0.46f, 0.14f, 0xffc844, 0.36f);
            Material vibraGlowM = ProceduralMaterials.Unlit(0xffe04c, 3.0f);
            Material faceM = ProceduralMaterials.Textured("todo_face", ShinjukuFaceTextures.Todo(), 0xffffff, 0.90f, 0f, false, 0f);
            rig.dynamicMats.Add(faceM);

            rig.body = new GameObject("Body").transform; rig.body.SetParent(rig.root.transform, false);
            rig.head = new GameObject("Head").transform; rig.head.SetParent(rig.body, false); rig.head.localPosition = new Vector3(0f, 1.66f, 0f);
            rig.armL = new GameObject("ArmL").transform; rig.armL.SetParent(rig.body, false); rig.armL.localPosition = new Vector3(-0.30f, 1.44f, 0f);
            rig.armR = new GameObject("ArmR").transform; rig.armR.SetParent(rig.body, false); rig.armR.localPosition = new Vector3(0.30f, 1.44f, 0f);
            rig.legL = new GameObject("LegL").transform; rig.legL.SetParent(rig.body, false); rig.legL.localPosition = new Vector3(-0.16f, 0.86f, 0f);
            rig.legR = new GameObject("LegR").transform; rig.legR.SetParent(rig.body, false); rig.legR.localPosition = new Vector3(0.16f, 0.86f, 0f);

            ProceduralMeshes.AttachCharParts(rig.body, rig.head, rig.armL, rig.armR, rig.legL, rig.legR,
                "jjk_char_todo", new Dictionary<string, Material> {
                    { "skin", skinM }, { "sash", sashM }, { "pant", pantsM }, { "face", faceM }, { "shoe", pantsM }
                }, fallbackMat: skinM);
            ProceduralMeshes.AttachModel(rig.head, "TodoHairFbx", "jjk_todo_hair", Vector3.zero, Vector3.one * 0.98f, hairM,
                default, true, ProceduralMeshes.GetSmoothSphere(12, 8));

            ProceduralMeshes.AttachModel(rig.armL, "VibraslapFbx", "jjk_todo_vibraslap",
                new Vector3(-0.05f, -0.42f, 0.02f), Vector3.one * 1.15f, vibraWoodM,
                default, true, ProceduralMeshes.GetSmoothSphere(8, 6));
            Sph(rig.armL, "VibraGlowBall", new Vector3(-0.05f, -0.82f, 0.28f), Vector3.one * 0.14f, vibraGlowM, false);

            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(ring.GetComponent<Collider>());
            ring.transform.SetParent(rig.root.transform, false);
            ring.transform.localPosition = new Vector3(0f, 0.10f, 0f);
            ring.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            ring.transform.localScale = Vector3.one * 3.0f;
            Material rm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
            rm.SetColor("_Color", new Color(0.28f, 0.94f, 1.0f));
            rm.SetColor("_InnerColor", new Color(1.0f, 0.88f, 0.36f));
            ring.GetComponent<Renderer>().sharedMaterial = rm;
            ring.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            rig.auraRing = ring.transform;
            rig.dynamicMats.Add(rm);

            GameObject sh = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(sh.GetComponent<Collider>());
            sh.transform.SetParent(rig.root.transform, false);
            sh.transform.localPosition = new Vector3(0f, 0.02f, 0f);
            sh.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            sh.transform.localScale = Vector3.one * 1.75f;
            sh.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.GetBlobShadowMaterial();
            sh.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            rig.root.SetActive(false);
            return rig;
        }

        // -------------------------------------------------------------------
        // 31. Cursed Energy Swap Rock & Boogie Woogie Clap Resonance Ring
        // -------------------------------------------------------------------
        public static GameObject CreateCursedRock(int idx)
        {
            GameObject root = new GameObject("CursedRock_" + idx);
            Material rockM = ProceduralMaterials.Solid(0x3a3e4c, 0.82f, 0.12f, 0x38d4ff, 0.30f);
            ProceduralMeshes.AttachModel(root.transform, "RockFbx", "jjk_cursed_rock",
                Vector3.zero, Vector3.one * 1.15f, rockM,
                default, true, ProceduralMeshes.GetSmoothSphere(8, 6));
            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(ring.GetComponent<Collider>());
            ring.transform.SetParent(root.transform, false);
            ring.transform.localPosition = new Vector3(0f, 0.10f, 0f);
            ring.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            ring.transform.localScale = Vector3.one * 2.1f;
            Material rm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
            rm.SetColor("_Color", new Color(0.28f, 0.90f, 1.0f));
            rm.SetColor("_InnerColor", Color.white);
            ring.GetComponent<Renderer>().sharedMaterial = rm;
            ring.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            root.SetActive(false);
            return root;
        }

        public static GameObject CreateBoogieClapRing()
        {
            GameObject root = new GameObject("BoogieClapRing");
            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(ring.GetComponent<Collider>());
            ring.transform.SetParent(root.transform, false);
            ring.transform.localPosition = new Vector3(0f, 1.3f, 0f);
            ring.transform.localScale = Vector3.one * 6.0f;
            Material rm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
            rm.SetColor("_Color", new Color(1.0f, 0.84f, 0.28f));
            rm.SetColor("_InnerColor", new Color(0.32f, 0.96f, 1.0f));
            ring.GetComponent<Renderer>().sharedMaterial = rm;
            ring.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            root.SetActive(false);
            return root;
        }

        // -------------------------------------------------------------------
        // 32. Ch. 261 Yujo Silhouette Teaser (Gojo Coat + Stitched Forehead + Six Eyes)
        // -------------------------------------------------------------------
        private static Texture2D _yujoFaceTex;

        private static Texture2D GetYujoFaceTexture()
        {
            if (_yujoFaceTex != null) return _yujoFaceTex;
            int w = 256, h = 256;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color skin = new Color(0.95f, 0.91f, 0.92f);
            Color stitch = new Color(0.10f, 0.08f, 0.12f);
            Color sixEyes = new Color(0.38f, 0.92f, 1.0f);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)(w - 1) - 0.5f;
                    float v = y / (float)(h - 1);
                    Color c = skin;
                    // Iconic Kenjaku forehead suture stitches!
                    if (Mathf.Abs(v - 0.78f) < 0.016f && Mathf.Abs(u) < 0.34f) c = stitch;
                    if (Mathf.Abs(v - 0.78f) < 0.056f && Mathf.Abs(u) < 0.32f)
                    {
                        float tick = Mathf.Repeat(u * 12f, 1f);
                        if (tick < 0.16f) c = stitch;
                    }
                    // Piercing glowing Six Eyes cyan irises
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float eu = (u - s * 0.15f) / 0.088f, ev = (v - 0.55f) / 0.046f;
                        if (eu * eu + ev * ev < 1f) c = sixEyes;
                        float pu = (u - s * 0.15f) / 0.032f, pv = (v - 0.55f) / 0.032f;
                        if (pu * pu + pv * pv < 1f) c = Color.white;
                    }
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            _yujoFaceTex = tex;
            return tex;
        }

        public static ShinjukuCharRig CreateYujoSilhouette()
        {
            ShinjukuCharRig rig = new ShinjukuCharRig();
            rig.root = new GameObject("YujoOkkotsu");
            Material coatM = ProceduralMaterials.Solid(0x141826, 0.88f, 0.16f, 0x1e4068, 0.22f);
            Material whiteM = ProceduralMaterials.Solid(0xf2f4fa, 0.88f, 0.05f);
            Material skinM = ProceduralMaterials.Solid(0xf2eaec, 0.88f, 0f);
            Material whiteHair = ProceduralMaterials.Solid(0xeef6ff, 0.88f, 0.08f, 0xd8ecff, 0.25f);
            Material stitchM = ProceduralMaterials.Solid(0x0a0810, 0.88f, 0.05f);
            Material faceM = ProceduralMaterials.Textured("yujo_face", ShinjukuFaceTextures.Yujo(), 0xffffff, 0.90f, 0f, false, 0f);
            rig.dynamicMats.Add(faceM);

            rig.body = new GameObject("Body").transform; rig.body.SetParent(rig.root.transform, false);
            rig.head = new GameObject("Head").transform; rig.head.SetParent(rig.body, false); rig.head.localPosition = new Vector3(0f, 1.64f, 0f);
            rig.armL = new GameObject("ArmL").transform; rig.armL.SetParent(rig.body, false); rig.armL.localPosition = new Vector3(-0.23f, 1.42f, 0f);
            rig.armR = new GameObject("ArmR").transform; rig.armR.SetParent(rig.body, false); rig.armR.localPosition = new Vector3(0.23f, 1.42f, 0f);
            rig.legL = new GameObject("LegL").transform; rig.legL.SetParent(rig.body, false); rig.legL.localPosition = new Vector3(-0.13f, 0.88f, 0f);
            rig.legR = new GameObject("LegR").transform; rig.legR.SetParent(rig.body, false); rig.legR.localPosition = new Vector3(0.13f, 0.88f, 0f);

            ProceduralMeshes.AttachCharParts(rig.body, rig.head, rig.armL, rig.armR, rig.legL, rig.legR,
                "jjk_char_yujo", new Dictionary<string, Material> {
                    { "coat", coatM }, { "white", whiteM }, { "skin", skinM },
                    { "face", faceM }, { "hair", whiteHair }, { "stitch", stitchM }, { "shoe", coatM }
                }, fallbackMat: coatM);

            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(ring.GetComponent<Collider>());
            ring.transform.SetParent(rig.root.transform, false);
            ring.transform.localPosition = new Vector3(0f, 0.14f, 0f);
            ring.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            ring.transform.localScale = Vector3.one * 8.5f;
            Material rm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
            rm.SetColor("_Color", new Color(0.35f, 0.88f, 1.0f));
            rm.SetColor("_InnerColor", new Color(0.75f, 0.42f, 1.0f));
            ring.GetComponent<Renderer>().sharedMaterial = rm;
            ring.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            rig.auraRing = ring.transform;
            rig.dynamicMats.Add(rm);

            // Translucent cyan Infinity Barrier Sphere (Round 10 Option 1B!)
            Shader infSh = ProceduralMaterials.GetShader("Standard");
            Material infMat = new Material(infSh);
            infMat.SetFloat("_Mode", 3f);
            infMat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            infMat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            infMat.SetInt("_ZWrite", 0);
            infMat.EnableKeyword("_ALPHABLEND_ON");
            infMat.EnableKeyword("_EMISSION");
            infMat.renderQueue = 3050;
            infMat.color = new Color(0.40f, 0.88f, 1.0f, 0.24f);
            infMat.SetColor("_EmissionColor", new Color(0.32f, 0.78f, 1.0f) * 1.35f);
            GameObject infGo = Sph(rig.root.transform, "InfinityBarrier", new Vector3(0f, 1.15f, 0f), Vector3.one * 2.65f, infMat, false);
            infGo.SetActive(false);
            rig.infinitySphere = infGo.transform;
            rig.infinityRen = infGo.GetComponent<Renderer>();
            rig.dynamicMats.Add(infMat);

            // Contact shadow
            GameObject sh = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(sh.GetComponent<Collider>());
            sh.transform.SetParent(rig.root.transform, false);
            sh.transform.localPosition = new Vector3(0f, 0.02f, 0f);
            sh.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            sh.transform.localScale = Vector3.one * 1.65f;
            sh.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.GetBlobShadowMaterial();
            sh.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            rig.root.SetActive(false);
            return rig;
        }

        // -------------------------------------------------------------------
        // 32. Round 10: Basketball Domain Dome, Inumaki Recorder & Unstable Purple
        // -------------------------------------------------------------------
        public static GameObject CreateYujoDomainDome()
        {
            GameObject root = new GameObject("YujoBasketballDome");
            Shader sh = ProceduralMaterials.GetShader("Standard");
            Material domeM = new Material(sh);
            domeM.SetFloat("_Mode", 3f);
            domeM.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            domeM.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            domeM.SetInt("_ZWrite", 0);
            domeM.EnableKeyword("_ALPHABLEND_ON");
            domeM.EnableKeyword("_EMISSION");
            domeM.renderQueue = 3010;
            domeM.color = new Color(0.16f, 0.24f, 0.44f, 0.22f);
            domeM.SetColor("_EmissionColor", new Color(0.28f, 0.52f, 0.96f) * 0.85f);

            ProceduralMeshes.AttachModel(root.transform, "DomeFbx", "jjk_yujo_domain_dome",
                Vector3.zero, Vector3.one * 30.5f, domeM, default, false, ProceduralMeshes.GetSmoothSphere(24, 16));

            // Half-crimson Shrine sky tint glow ring around horizon edge
            GameObject rim = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(rim.GetComponent<Collider>());
            rim.transform.SetParent(root.transform, false);
            rim.transform.localPosition = new Vector3(0f, 0.16f, 0f);
            rim.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            rim.transform.localScale = Vector3.one * 60f;
            Material rm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
            rm.SetColor("_Color", new Color(0.32f, 0.84f, 1.0f));
            rm.SetColor("_InnerColor", new Color(0.95f, 0.16f, 0.24f));
            rim.GetComponent<Renderer>().sharedMaterial = rm;
            rim.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            root.SetActive(false);
            return root;
        }

        public static GameObject CreateInumakiRecorder()
        {
            GameObject root = new GameObject("InumakiRecorder");
            Material bodyM = ProceduralMaterials.Solid(0x282632, 0.36f, 0.48f, 0x9b4dff, 0.55f);
            ProceduralMeshes.AttachModel(root.transform, "RecorderFbx", "jjk_inumaki_recorder",
                new Vector3(0f, 1.4f, 0f), Vector3.one * 1.45f, bodyM, default, true, ProceduralMeshes.GetSmoothSphere(10, 8));

            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(ring.GetComponent<Collider>());
            ring.transform.SetParent(root.transform, false);
            ring.transform.localPosition = new Vector3(0f, 1.4f, 0f);
            ring.transform.localScale = Vector3.one * 6.5f;
            Material rm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
            rm.SetColor("_Color", new Color(0.76f, 0.22f, 1.0f));
            rm.SetColor("_InnerColor", new Color(1.0f, 0.90f, 1.0f));
            ring.GetComponent<Renderer>().sharedMaterial = rm;
            ring.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            root.SetActive(false);
            return root;
        }

        public static GameObject CreateYujoUnstablePurple()
        {
            GameObject root = new GameObject("YujoUnstablePurple");
            Material coreM = ProceduralMaterials.Unlit(0xf6d8ff, 4.2f);
            Material outerM = new Material(ProceduralMaterials.GetShader("Standard"));
            outerM.SetFloat("_Mode", 3f);
            outerM.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            outerM.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            outerM.SetInt("_ZWrite", 0);
            outerM.EnableKeyword("_ALPHABLEND_ON");
            outerM.EnableKeyword("_EMISSION");
            outerM.renderQueue = 3090;
            outerM.color = new Color(0.68f, 0.20f, 1.0f, 0.62f);
            outerM.SetColor("_EmissionColor", new Color(0.82f, 0.26f, 1.0f) * 2.8f);
            Sph(root.transform, "Core", Vector3.zero, Vector3.one * 2.2f, coreM, false);
            Sph(root.transform, "Halo", Vector3.zero, Vector3.one * 5.2f, outerM, false);
            root.SetActive(false);
            return root;
        }

        // -------------------------------------------------------------------
        // 33. Finale Chapter (Rounds 11-12): Angel, Nobara, Ritual Chamber,
        //     Blobkuna, Yuji Domain "神秘农家乐", Shadow Puddle, Nails & Stones
        // -------------------------------------------------------------------
        public static ShinjukuCharRig CreateAngel()
        {
            ShinjukuCharRig rig = new ShinjukuCharRig();
            rig.root = new GameObject("HanaAngel");
            Material robeM = ProceduralMaterials.Solid(0xe8e2d8, 0.90f, 0.02f, 0xdad0be, 0.03f);
            Material sashM = ProceduralMaterials.Solid(0xdcb448, 0.44f, 0.62f, 0xe8c458, 0.16f);
            Material wingM = ProceduralMaterials.Solid(0xf2efe8, 0.88f, 0.02f, 0xe8e0cc, 0.06f);
            Material skinM = ProceduralMaterials.Solid(0xf0d6c8, 0.90f, 0f);
            Material hairM = ProceduralMaterials.Solid(0xc4924c, 0.88f, 0.04f);
            Material goldM = ProceduralMaterials.Solid(0xf0be3e, 0.30f, 0.84f, 0xf2c856, 0.25f);
            Material shoeM = ProceduralMaterials.Solid(0xd4c3ac, 0.88f, 0.04f);
            Material faceM = ProceduralMaterials.Textured("angel_face", ShinjukuFaceTextures.Angel(), 0xffffff, 0.92f, 0f, false, 0f);
            rig.dynamicMats.Add(faceM);

            rig.body = new GameObject("Body").transform; rig.body.SetParent(rig.root.transform, false);
            rig.head = new GameObject("Head").transform; rig.head.SetParent(rig.body, false); rig.head.localPosition = new Vector3(0f, 1.56f, 0f);
            rig.armL = new GameObject("ArmL").transform; rig.armL.SetParent(rig.body, false); rig.armL.localPosition = new Vector3(-0.20f, 1.38f, 0f);
            rig.armR = new GameObject("ArmR").transform; rig.armR.SetParent(rig.body, false); rig.armR.localPosition = new Vector3(0.20f, 1.38f, 0f);
            rig.legL = new GameObject("LegL").transform; rig.legL.SetParent(rig.body, false); rig.legL.localPosition = new Vector3(-0.11f, 0.86f, 0f);
            rig.legR = new GameObject("LegR").transform; rig.legR.SetParent(rig.body, false); rig.legR.localPosition = new Vector3(0.11f, 0.86f, 0f);

            ProceduralMeshes.AttachCharParts(rig.body, rig.head, rig.armL, rig.armR, rig.legL, rig.legR,
                "jjk_char_angel", new Dictionary<string, Material> {
                    { "robe", robeM }, { "sash", sashM }, { "wings", wingM },
                    { "skin", skinM }, { "face", faceM }, { "hair", hairM },
                    { "halo", goldM }, { "trumpet", goldM }, { "shoe", shoeM }
                }, fallbackMat: robeM);

            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(ring.GetComponent<Collider>());
            ring.transform.SetParent(rig.root.transform, false);
            ring.transform.localPosition = new Vector3(0f, 0.08f, 0f);
            ring.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            ring.transform.localScale = Vector3.one * 3.8f;
            Material rm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
            rm.SetColor("_Color", new Color(1.0f, 0.88f, 0.42f));
            rm.SetColor("_InnerColor", Color.white);
            ring.GetComponent<Renderer>().sharedMaterial = rm;
            ring.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            rig.auraRing = ring.transform;
            rig.dynamicMats.Add(rm);

            GameObject sh = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(sh.GetComponent<Collider>());
            sh.transform.SetParent(rig.root.transform, false);
            sh.transform.localPosition = new Vector3(0f, 0.02f, 0f);
            sh.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            sh.transform.localScale = Vector3.one * 1.45f;
            sh.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.GetBlobShadowMaterial();
            sh.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            rig.root.SetActive(false);
            return rig;
        }

        public static ShinjukuCharRig CreateNobara()
        {
            ShinjukuCharRig rig = new ShinjukuCharRig();
            rig.root = new GameObject("NobaraKugisaki");
            Material uniformM = ProceduralMaterials.Solid(0x1b2236, 0.88f, 0.06f);
            Material skirtM = ProceduralMaterials.Solid(0x151a2a, 0.88f, 0.05f);
            Material goldM = ProceduralMaterials.Solid(0xe8bd4c, 0.30f, 0.82f);
            Material skinM = ProceduralMaterials.Solid(0xf4d8c8, 0.88f, 0f);
            Material hairM = ProceduralMaterials.Solid(0xa24a24, 0.88f, 0.03f);
            Material patchM = ProceduralMaterials.Solid(0x0b0b0e, 0.90f, 0.04f);
            Material hammerM = ProceduralMaterials.Solid(0x4c525c, 0.42f, 0.68f);
            Material tightsM = ProceduralMaterials.Solid(0x1a1a22, 0.90f, 0.02f);
            Material shoeM = ProceduralMaterials.Solid(0x2d1e18, 0.78f, 0.10f);
            Material faceM = ProceduralMaterials.Textured("nobara_face", ShinjukuFaceTextures.Nobara(), 0xffffff, 0.94f, 0f, false, 0f);
            rig.dynamicMats.Add(faceM);

            rig.body = new GameObject("Body").transform; rig.body.SetParent(rig.root.transform, false);
            rig.head = new GameObject("Head").transform; rig.head.SetParent(rig.body, false); rig.head.localPosition = new Vector3(0f, 1.56f, 0f);
            rig.armL = new GameObject("ArmL").transform; rig.armL.SetParent(rig.body, false); rig.armL.localPosition = new Vector3(-0.20f, 1.38f, 0f);
            rig.armR = new GameObject("ArmR").transform; rig.armR.SetParent(rig.body, false); rig.armR.localPosition = new Vector3(0.20f, 1.38f, 0f);
            rig.legL = new GameObject("LegL").transform; rig.legL.SetParent(rig.body, false); rig.legL.localPosition = new Vector3(-0.11f, 0.86f, 0f);
            rig.legR = new GameObject("LegR").transform; rig.legR.SetParent(rig.body, false); rig.legR.localPosition = new Vector3(0.11f, 0.86f, 0f);

            ProceduralMeshes.AttachCharParts(rig.body, rig.head, rig.armL, rig.armR, rig.legL, rig.legR,
                "jjk_char_nobara", new Dictionary<string, Material> {
                    { "uniform", uniformM }, { "skirt", skirtM }, { "gold", goldM },
                    { "skin", skinM }, { "face", faceM }, { "hair", hairM },
                    { "eyepatch", patchM }, { "hammer", hammerM }, { "tights", tightsM }, { "shoe", shoeM }
                }, fallbackMat: uniformM);

            GameObject sh = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(sh.GetComponent<Collider>());
            sh.transform.SetParent(rig.root.transform, false);
            sh.transform.localPosition = new Vector3(0f, 0.02f, 0f);
            sh.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            sh.transform.localScale = Vector3.one * 1.40f;
            sh.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.GetBlobShadowMaterial();
            sh.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            rig.root.SetActive(false);
            return rig;
        }

        public static GameObject CreateBlobkuna()
        {
            GameObject root = new GameObject("Blobkuna");
            Material sludgeM = ProceduralMaterials.Solid(0x180c16, 0.84f, 0.06f, 0x380c1c, 0.16f);
            Material eyeM = ProceduralMaterials.Unlit(0xff1c32, 2.2f);
            Material teethM = ProceduralMaterials.Solid(0xe6dace, 0.82f, 0.02f);
            ProceduralMeshes.AttachCharParts(root.transform, null, null, null, null, null,
                "jjk_blobkuna", new Dictionary<string, Material> {
                    { "sludge", sludgeM }, { "eye", eyeM }, { "teeth", teethM }
                }, fallbackMat: sludgeM);
            root.SetActive(false);
            return root;
        }

        public static GameObject CreateNobaraResonanceChamber(out ShinjukuCharRig chamberNobara, out Light chamberSpot, out GameObject chamberFlashRing)
        {
            GameObject root = new GameObject("NobaraResonanceChamber");
            root.transform.position = new Vector3(140f, 0f, 0f);

            // Dark wooden chamber floor & backdrop walls
            Material woodM = ProceduralMaterials.Solid(0x2b1e16, 0.88f, 0.04f);
            Material wallM = ProceduralMaterials.Solid(0x131118, 0.92f, 0.02f);
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.Destroy(floor.GetComponent<Collider>());
            floor.transform.SetParent(root.transform, false);
            floor.transform.localPosition = new Vector3(0f, -0.1f, 0f);
            floor.transform.localScale = new Vector3(10f, 0.2f, 10f);
            floor.GetComponent<Renderer>().sharedMaterial = woodM;

            GameObject backWall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            backWall.name = "ChamberBackWall";
            Object.Destroy(backWall.GetComponent<Collider>());
            backWall.transform.SetParent(root.transform, false);
            backWall.transform.localPosition = new Vector3(0f, 2.4f, -3.2f);
            backWall.transform.localScale = new Vector3(10f, 5.2f, 0.2f);
            backWall.GetComponent<Renderer>().sharedMaterial = wallM;

            // Altar table directly in front of Nobara
            GameObject table = GameObject.CreatePrimitive(PrimitiveType.Cube);
            table.name = "ChamberTable";
            Object.Destroy(table.GetComponent<Collider>());
            table.transform.SetParent(root.transform, false);
            table.transform.localPosition = new Vector3(0f, 0.38f, 1.05f);
            table.transform.localScale = new Vector3(1.65f, 0.76f, 0.90f);
            table.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.Solid(0x3a261a, 0.88f, 0.03f);

            // Straw doll + Sukuna's 20th finger + black nail ritual prop on table
            Material strawM = ProceduralMaterials.Solid(0xc4a25e, 0.92f, 0f);
            Material fingerM = ProceduralMaterials.Solid(0x4f3532, 0.82f, 0.04f, 0x7c1c2a, 0.25f);
            Material nailM = ProceduralMaterials.Solid(0x16141a, 0.34f, 0.78f, 0xff2840, 0.35f);
            GameObject ritual = new GameObject("RitualProp");
            ritual.transform.SetParent(root.transform, false);
            ritual.transform.localPosition = new Vector3(0f, 0.76f, 1.05f);
            ritual.transform.localScale = new Vector3(1.05f, 0.72f, 1.05f);
            ProceduralMeshes.AttachCharParts(ritual.transform, null, null, null, null, null,
                "jjk_nobara_ritual", new Dictionary<string, Material> {
                    { "straw", strawM }, { "finger", fingerM }, { "nail", nailM }
                }, fallbackMat: strawM);

            // Resonance burst shock ring at nail impact
            chamberFlashRing = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(chamberFlashRing.GetComponent<Collider>());
            chamberFlashRing.transform.SetParent(root.transform, false);
            chamberFlashRing.transform.localPosition = new Vector3(0f, 0.98f, 1.05f);
            chamberFlashRing.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            chamberFlashRing.transform.localScale = Vector3.one * 2.4f;
            Material rm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
            rm.SetColor("_Color", new Color(1.0f, 0.24f, 0.36f));
            rm.SetColor("_InnerColor", Color.white);
            chamberFlashRing.GetComponent<Renderer>().sharedMaterial = rm;
            chamberFlashRing.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            chamberFlashRing.SetActive(false);

            // Standing Nobara behind the table facing camera (+Z)
            chamberNobara = CreateNobara();
            chamberNobara.root.transform.SetParent(root.transform, false);
            chamberNobara.root.transform.localPosition = new Vector3(0f, 0f, 0.10f);
            chamberNobara.root.transform.localRotation = Quaternion.identity;
            chamberNobara.root.SetActive(true);

            // Dramatic warm/cold chamber spotlight (balanced intensity so face stays crisp!)
            GameObject spGo = new GameObject("ChamberSpot");
            spGo.transform.SetParent(root.transform, false);
            spGo.transform.localPosition = new Vector3(2.2f, 3.2f, 2.8f);
            spGo.transform.LookAt(root.transform.position + new Vector3(0f, 1.35f, 0.45f));
            chamberSpot = spGo.AddComponent<Light>();
            chamberSpot.type = LightType.Point;
            chamberSpot.color = new Color(1.0f, 0.90f, 0.78f);
            chamberSpot.range = 14f;
            chamberSpot.intensity = 1.55f;
            chamberSpot.shadows = LightShadows.None;

            root.SetActive(false);
            return root;
        }

        public static GameObject CreateYujiDomainEnv()
        {
            GameObject root = new GameObject("YujiDomainEnv");
            Material skyM = new Material(ProceduralMaterials.GetShader("Standard"));
            skyM.SetFloat("_Mode", 3f);
            skyM.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            skyM.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            skyM.SetInt("_ZWrite", 0);
            skyM.EnableKeyword("_ALPHABLEND_ON");
            skyM.EnableKeyword("_EMISSION");
            skyM.renderQueue = 3005;
            skyM.color = new Color(0.86f, 0.93f, 0.99f, 0.34f);
            skyM.SetColor("_EmissionColor", new Color(0.76f, 0.88f, 0.98f) * 0.72f);
            Material fenceM = ProceduralMaterials.Solid(0x6c5846, 0.90f, 0f);

            GameObject domeGo = new GameObject("DomainDomeMesh");
            domeGo.transform.SetParent(root.transform, false);
            domeGo.transform.localScale = Vector3.one * 31.5f;
            ProceduralMeshes.AttachCharParts(domeGo.transform, null, null, null, null, null,
                "jjk_yuji_domain_dome", new Dictionary<string, Material> {
                    { "sky", skyM }, { "fence", fenceM }
                }, fallbackMat: skyM);

            // Bright snowy ground mist disc cleanly above ruin paving slabs
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Object.Destroy(ground.GetComponent<Collider>());
            ground.transform.SetParent(root.transform, false);
            ground.transform.localPosition = new Vector3(0f, 0.14f, 0f);
            ground.transform.localScale = new Vector3(60f, 0.04f, 60f);
            ground.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.Solid(0xdce6f0, 0.94f, 0f);
            ground.GetComponent<Renderer>().receiveShadows = true;
            ground.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            // Gentle falling snow particles
            GameObject snowGo = new GameObject("DomainSnow");
            snowGo.transform.SetParent(root.transform, false);
            snowGo.transform.localPosition = new Vector3(0f, 14f, 0f);
            ParticleSystem ps = snowGo.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true;
            main.startLifetime = 4.5f;
            main.startSpeed = 1.4f;
            main.startSize = 0.11f;
            main.maxParticles = 220;
            main.startColor = new Color(1f, 1f, 1f, 0.72f);
            var em = ps.emission;
            em.rateOverTime = 50f;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(44f, 1f, 44f);
            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.y = -3.0f;
            ParticleSystemRenderer psr = snowGo.GetComponent<ParticleSystemRenderer>();
            Texture2D snowTex = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            for (int sy = 0; sy < 64; sy++)
            {
                for (int sx = 0; sx < 64; sx++)
                {
                    float dx = (sx - 31.5f) / 31.5f;
                    float dy = (sy - 31.5f) / 31.5f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(1f - d);
                    snowTex.SetPixel(sx, sy, new Color(1f, 1f, 1f, a * a));
                }
            }
            snowTex.Apply();
            Material snowMat = new Material(ProceduralMaterials.GetShader("Standard"));
            snowMat.SetFloat("_Mode", 3f);
            snowMat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            snowMat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            snowMat.SetInt("_ZWrite", 0);
            snowMat.EnableKeyword("_ALPHABLEND_ON");
            snowMat.EnableKeyword("_EMISSION");
            snowMat.renderQueue = 3080;
            snowMat.mainTexture = snowTex;
            snowMat.color = new Color(1f, 1f, 1f, 0.85f);
            snowMat.SetColor("_EmissionColor", Color.white * 0.9f);
            psr.sharedMaterial = snowMat;

            root.SetActive(false);
            return root;
        }

        public static GameObject CreateMegumiShadowPuddle()
        {
            GameObject root = new GameObject("MegumiShadowPuddle");
            GameObject disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Object.Destroy(disc.GetComponent<Collider>());
            disc.transform.SetParent(root.transform, false);
            disc.transform.localPosition = new Vector3(0f, 0.06f, 0f);
            disc.transform.localScale = new Vector3(6.4f, 0.04f, 6.4f);
            disc.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.Solid(0x06060b, 0.25f, 0.40f, 0x162244, 0.40f);
            disc.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(ring.GetComponent<Collider>());
            ring.transform.SetParent(root.transform, false);
            ring.transform.localPosition = new Vector3(0f, 0.11f, 0f);
            ring.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            ring.transform.localScale = Vector3.one * 7.2f;
            Material rm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
            rm.SetColor("_Color", new Color(0.28f, 0.56f, 1.0f));
            rm.SetColor("_InnerColor", new Color(0.08f, 0.08f, 0.16f));
            ring.GetComponent<Renderer>().sharedMaterial = rm;
            ring.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            root.SetActive(false);
            return root;
        }

        public static GameObject CreateResonanceNails()
        {
            GameObject root = new GameObject("ResonanceNails");
            Material nailM = ProceduralMaterials.Solid(0x141016, 0.28f, 0.85f, 0xff203c, 1.35f);
            for (int i = 0; i < 6; i++)
            {
                float a = (i / 6f) * Mathf.PI * 2f;
                GameObject n = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                Object.Destroy(n.GetComponent<Collider>());
                n.transform.SetParent(root.transform, false);
                n.transform.localPosition = new Vector3(Mathf.Cos(a) * 1.15f, 1.35f + (i % 2) * 0.28f, Mathf.Sin(a) * 1.15f);
                n.transform.localEulerAngles = new Vector3(Mathf.Sin(a) * 75f, 0f, -Mathf.Cos(a) * 75f);
                n.transform.localScale = new Vector3(0.09f, 1.65f, 0.09f);
                n.GetComponent<Renderer>().sharedMaterial = nailM;
                n.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            root.SetActive(false);
            return root;
        }

        public static GameObject CreateJacobSteppingStones()
        {
            GameObject root = new GameObject("JacobSteppingStones");
            Material stoneM = ProceduralMaterials.Solid(0x706c64, 0.85f, 0.05f, 0xffd268, 0.35f);
            for (int i = 0; i < 5; i++)
            {
                GameObject s = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Object.Destroy(s.GetComponent<Collider>());
                s.transform.SetParent(root.transform, false);
                s.transform.localPosition = new Vector3((i % 2 == 0 ? -0.9f : 0.9f), 0.7f + i * 1.1f, i * 0.55f);
                s.transform.localEulerAngles = new Vector3(8f * i, 24f * i, 6f);
                s.transform.localScale = new Vector3(1.1f, 0.28f, 0.95f);
                s.GetComponent<Renderer>().sharedMaterial = stoneM;
            }
            root.SetActive(false);
            return root;
        }
    }
}
