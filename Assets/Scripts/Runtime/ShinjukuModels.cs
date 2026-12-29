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
        public Transform forearmL, forearmR, forearmL2, forearmR2, shinL, shinR;
        public Transform wheelPivot, infinitySphere, swordPivot, bowPivot, fistGlowL, fistGlowR, auraRing, handsignGlow, mbaMorphRoot;
        public Transform normalHeadRoot, peashooterHeadRoot, peashooterMuzzle;
        public Transform leftHandGroup, kamutokeProp;
        public Transform gavelRoot, execSwordRoot;
        public Transform steelBladeRoot, energyBladeRoot;
        public Renderer infinityRen;
        public Material mbaMat;
        public float wheelTargetAngle, wheelCurrentAngle;
        public bool isCustomHumanoid;
        public Animator customAnimator;
        public readonly List<Material> dynamicMats = new List<Material>();

        public void SyncLimbJoints()
        {
            if (armL != null) forearmL = armL.Find("Forearm");
            if (armR != null) forearmR = armR.Find("Forearm");
            if (armL2 != null) forearmL2 = armL2.Find("Forearm");
            if (armR2 != null) forearmR2 = armR2.Find("Forearm");
            if (legL != null) shinL = legL.Find("Shin");
            if (legR != null) shinR = legR.Find("Shin");
        }

        public static void BindPropToForearm(Transform arm, Transform forearm, Transform prop)
        {
            if (arm == null || forearm == null || prop == null) return;
            if (prop.parent != arm) return;
            Vector3 lp = prop.localPosition;
            Quaternion lr = prop.localRotation;
            Vector3 ls = prop.localScale;
            prop.SetParent(forearm, false);
            prop.localPosition = lp - forearm.localPosition;
            prop.localRotation = lr;
            prop.localScale = ls;
        }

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
        public bool alongX;
        public bool isHeadlight;
        public float dir;
        public float laneCoord;
        public float pos;
        public float speed;
        public float limit;
        public Vector3 scale;
    }

    public class ShinjukuRooftopView
    {
        public GameObject root;
        public GameObject purpleBeaconOrb;
        public GameObject purpleBeaconHalo;
        public Light purpleBeaconLight;
        public Material purpleBeaconMat;
        public Mesh carMesh;
        public Material carHeadMat;
        public Material carTailMat;
        public readonly List<ShinjukuTrafficCar> cars = new List<ShinjukuTrafficCar>();
        public readonly Matrix4x4[] headMatrices = new Matrix4x4[32];
        public readonly Matrix4x4[] tailMatrices = new Matrix4x4[32];
        public int headCount;
        public int tailCount;
        public readonly List<Material> dynamicMats = new List<Material>();

        public void StepTraffic(float dt)
        {
            for (int i = 0; i < cars.Count; i++)
            {
                ShinjukuTrafficCar car = cars[i];
                car.pos += car.dir * car.speed * dt;
                if (car.pos > car.limit) car.pos = -car.limit;
                else if (car.pos < -car.limit) car.pos = car.limit;
            }
        }

        public void DrawTrafficInstanced()
        {
            if (root == null || !root.activeInHierarchy || carMesh == null) return;
            Matrix4x4 rootMat = root.transform.localToWorldMatrix;
            int hIdx = 0;
            int tIdx = 0;
            for (int i = 0; i < cars.Count; i++)
            {
                ShinjukuTrafficCar car = cars[i];
                Vector3 lp = car.alongX ? new Vector3(car.pos, -47.2f, car.laneCoord) : new Vector3(car.laneCoord, -47.2f, car.pos);
                Matrix4x4 m = rootMat * Matrix4x4.TRS(lp, Quaternion.identity, car.scale);
                if (car.isHeadlight)
                {
                    if (hIdx < headMatrices.Length) headMatrices[hIdx++] = m;
                }
                else
                {
                    if (tIdx < tailMatrices.Length) tailMatrices[tIdx++] = m;
                }
            }
            headCount = hIdx;
            tailCount = tIdx;
            if (headCount > 0 && carHeadMat != null)
                Graphics.DrawMeshInstanced(carMesh, 0, carHeadMat, headMatrices, headCount, null, UnityEngine.Rendering.ShadowCastingMode.Off, false);
            if (tailCount > 0 && carTailMat != null)
                Graphics.DrawMeshInstanced(carMesh, 0, carTailMat, tailMatrices, tailCount, null, UnityEngine.Rendering.ShadowCastingMode.Off, false);
        }

        public void Dispose()
        {
            for (int i = 0; i < dynamicMats.Count; i++)
                if (dynamicMats[i] != null) Object.Destroy(dynamicMats[i]);
            dynamicMats.Clear();
            if (root != null) Object.Destroy(root);
        }
    }

    public static partial class ShinjukuModels
    {
        private static Sprite _wheelSprite;
        private static Texture2D _sukunaFaceTex, _gojoFaceTex, _kashimoFaceTex;
        private static readonly Texture2D[] _buildingTex = new Texture2D[4];
        private static Mesh _unitCubeMesh;

        private static Mesh GetUnitCubeMesh()
        {
            if (_unitCubeMesh != null) return _unitCubeMesh;
            GameObject tmp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            MeshFilter mf = tmp.GetComponent<MeshFilter>();
            if (mf != null) _unitCubeMesh = mf.sharedMesh;
            Object.Destroy(tmp);
            return _unitCubeMesh;
        }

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
            Material skinM = ProceduralMaterials.ToonChar(0xeaccc0, 0.88f, 0.0f, isSkin: true);
            Material whiteKimono = ProceduralMaterials.ToonChar(0xf2efe9, 0.88f, 0.04f);
            Material blackM = ProceduralMaterials.ToonChar(0x181620, 0.88f, 0.08f);
            Material hairM = ProceduralMaterials.ToonChar(0x14121a, 0.82f, 0.12f, isHair: true);
            Material crimsonM = ProceduralMaterials.Solid(0xc41c28, 0.35f, 0.1f, 0xe82030, 0.9f);
            Material faceM = ProceduralMaterials.ToonFace("sukuna_face", ShinjukuFaceTextures.Sukuna());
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
            rig.SyncLimbJoints();

            Material stumpM = ProceduralMaterials.ToonChar(0x3a0f16, 0.62f, 0.08f, outlineWidth: 1.0f);
            GameObject stumpGo = Sph(rig.armL, "StumpCapL", new Vector3(-0.04f, -0.38f, 0f), new Vector3(0.10f, 0.08f, 0.10f), stumpM);
            ShinjukuCharRig.BindPropToForearm(rig.armL, rig.forearmL, stumpGo.transform);

            // Ch.237 silver cursed tool Kamutoke (Blender FBX jjk_kamutoke!)
            Material silverM = ProceduralMaterials.ToonChar(0xb6c4d8, 0.24f, 0.88f, outlineWidth: 1.25f);
            rig.kamutokeProp = new GameObject("Kamutoke").transform;
            rig.kamutokeProp.SetParent(rig.armR, false);
            rig.kamutokeProp.localPosition = new Vector3(0.04f, -0.50f, 0.10f);
            ProceduralMeshes.AttachCharParts(rig.kamutokeProp, null, null, null, null, null, "jjk_kamutoke",
                new Dictionary<string, Material> { { "black", blackM }, { "silver", silverM } }, fallbackMat: silverM);
            ShinjukuCharRig.BindPropToForearm(rig.armR, rig.forearmR, rig.kamutokeProp);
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

            CustomHumanoidLoader.TryApplyCustomModel(rig, "sukuna_meguna", 1.76f);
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
            Material skinM = ProceduralMaterials.ToonChar(0xf2dfd6, 0.88f, 0.0f, isSkin: true);
            Material blackTop = ProceduralMaterials.ToonChar(0x181822, 0.88f, 0.12f);
            Material whitePants = ProceduralMaterials.ToonChar(0xf4f6fa, 0.88f, 0.05f);
            Material whiteHair = ProceduralMaterials.ToonChar(0xeef3ff, 0.82f, 0.08f, isHair: true);
            Material faceM = ProceduralMaterials.ToonFace("gojo_face", ShinjukuFaceTextures.Gojo());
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
            rig.SyncLimbJoints();

            Material blueGlow = ProceduralMaterials.Unlit(0x38b6ff, 2.8f);
            rig.fistGlowL = Sph(rig.armL, "BlueAuraL", new Vector3(-0.04f, -0.52f, 0f), Vector3.one * 0.34f, blueGlow, false).transform;
            ShinjukuCharRig.BindPropToForearm(rig.armL, rig.forearmL, rig.fistGlowL);
            rig.fistGlowL.gameObject.SetActive(false);
            rig.fistGlowR = Sph(rig.armR, "BlueAuraR", new Vector3(0.04f, -0.52f, 0f), Vector3.one * 0.34f, blueGlow, false).transform;
            ShinjukuCharRig.BindPropToForearm(rig.armR, rig.forearmR, rig.fistGlowR);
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

            CustomHumanoidLoader.TryApplyCustomModel(rig, "gojo", 1.90f);
            return rig;
        }

        // -------------------------------------------------------------------
        // 5. 八握剑异戒神将·魔虚罗 (Mahoraga) 3.3m Tall Rig + Blender FBX Head & Wheel
        // -------------------------------------------------------------------
        public static ShinjukuCharRig CreateMahoraga()
        {
            ShinjukuCharRig rig = new ShinjukuCharRig();
            rig.root = new GameObject("Mahoraga");
            Material paleM = ProceduralMaterials.ToonChar(0xeef2fa, 0.84f, 0.08f, outlineWidth: 1.9f);
            Material darkCloth = ProceduralMaterials.ToonChar(0x1e1d26, 0.88f, 0.04f, outlineWidth: 1.8f);
            Material goldM = ProceduralMaterials.ToonChar(0xe8b838, 0.25f, 0.88f, 0xffc840, 0.42f, outlineWidth: 1.5f);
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
            rig.SyncLimbJoints();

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
            ShinjukuCharRig.BindPropToForearm(rig.armR, rig.forearmR, rig.swordPivot);

            CustomHumanoidLoader.TryApplyCustomModel(rig, "mahoraga", 3.30f);
            return rig;
        }

        // -------------------------------------------------------------------
        // 6. 嵌合兽·颚吐 (Merged Beast Agito) 3.1m Tall Rig + Blender FBX Body & Legs
        // -------------------------------------------------------------------
        public static ShinjukuCharRig CreateAgito()
        {
            ShinjukuCharRig rig = new ShinjukuCharRig();
            rig.root = new GameObject("MergedBeastAgito");
            Material chimeraM = ProceduralMaterials.ToonChar(0x2d243b, 0.82f, 0.25f, 0x3b285c, 0.22f, outlineWidth: 1.85f);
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
            rig.SyncLimbJoints();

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
            GameObject staticCity = new GameObject("StaticCityBatch");
            staticCity.transform.SetParent(view.root.transform, false);

            Material concreteM = ProceduralMaterials.Pbr("stone_wall", 0x5c5e6a, 4f, 4f, 0.28f, 0.08f);
            Material ironM = ProceduralMaterials.Pbr("rust_iron", 0x3b3e48, 2f, 2f, 0.45f, 0.72f);
            Material redBeacon = ProceduralMaterials.Unlit(0xff2828, 3.0f);
            Material roadM = ProceduralMaterials.Solid(0x161820, 0.75f, 0.05f);

            // Player rooftop slab (y = 0) & building tower shaft going down to street level (-50m)
            Box(staticCity.transform, "HeroRoofSlab", new Vector3(0f, -0.5f, 0f), new Vector3(24f, 1.0f, 24f), concreteM);
            Material heroTowerM = ProceduralMaterials.Textured("bldg_hero", GetSkyscraperWindowTexture(0), 0xffffff, 0.35f, 0.2f, true, 1f);
            view.dynamicMats.Add(heroTowerM);
            Box(staticCity.transform, "HeroTowerShaft", new Vector3(0f, -26f, 0f), new Vector3(23f, 50f, 23f), heroTowerM, default, false);

            // Rooftop parapet railings, HVAC units, vents, water tank & red aircraft warning lights
            Box(staticCity.transform, "ParapetN", new Vector3(0f, 0.55f, -11.7f), new Vector3(24f, 1.1f, 0.6f), ironM);
            Box(staticCity.transform, "ParapetS", new Vector3(0f, 0.55f, 11.7f), new Vector3(24f, 1.1f, 0.6f), ironM);
            Box(staticCity.transform, "ParapetW", new Vector3(-11.7f, 0.55f, 0f), new Vector3(0.6f, 1.1f, 24f), ironM);
            Box(staticCity.transform, "ParapetE", new Vector3(11.7f, 0.55f, 0f), new Vector3(0.6f, 1.1f, 24f), ironM);
            Box(staticCity.transform, "HvacA", new Vector3(-7.2f, 0.9f, 6.2f), new Vector3(3.4f, 1.8f, 2.2f), ironM);
            Box(staticCity.transform, "HvacB", new Vector3(7.6f, 1.1f, 5.4f), new Vector3(2.8f, 2.2f, 3.6f), concreteM);
            Box(staticCity.transform, "WaterTank", new Vector3(-7.8f, 2.2f, -6.8f), new Vector3(2.8f, 2.4f, 2.8f), concreteM);
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    Sph(staticCity.transform, "WarnBeacon", new Vector3(sx * 11.5f, 1.45f, sz * 11.5f), Vector3.one * 0.45f, redBeacon, false);

            // Opposite skyscraper (z = -78m) at matching rooftop height (y = 0) with glowing Purple Orb!
            Material oppTowerM = ProceduralMaterials.Textured("bldg_opp", GetSkyscraperWindowTexture(1), 0xffffff, 0.3f, 0.25f, true, 1f);
            view.dynamicMats.Add(oppTowerM);
            Box(staticCity.transform, "OppRoofSlab", new Vector3(0f, -0.5f, -78f), new Vector3(26f, 1.0f, 24f), concreteM);
            Box(staticCity.transform, "OppTowerShaft", new Vector3(0f, -26f, -78f), new Vector3(25f, 50f, 23f), oppTowerM, default, false);
            Box(staticCity.transform, "OppAntenna", new Vector3(0f, 4.5f, -86f), new Vector3(0.4f, 9f, 0.4f), ironM);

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
            Box(staticCity.transform, "CityGround", new Vector3(0f, -49f, 0f), new Vector3(520f, 2f, 520f), roadM, default, false);
            Material laneGlow = ProceduralMaterials.Unlit(0xffe09a, 1.3f);
            for (int l = -2; l <= 2; l++)
            {
                if (l == 0) continue;
                Box(staticCity.transform, "AveZ_" + l, new Vector3(l * 46f, -47.9f, 0f), new Vector3(0.5f, 0.1f, 380f), laneGlow, default, false);
                Box(staticCity.transform, "AveX_" + l, new Vector3(0f, -47.9f, l * 46f), new Vector3(380f, 0.1f, 0.5f), laneGlow, default, false);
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
                Box(staticCity.transform, "SkyTower_" + i, new Vector3(bx, -48f + bh * 0.5f, bz), new Vector3(bw, bh, bd), winMats[i % 4], default, false);
                Sph(staticCity.transform, "TowerBeacon_" + i, new Vector3(bx, -48f + bh + 1.1f, bz), Vector3.one * 0.65f, redBeacon, false);

                if (i % 3 == 0)
                {
                    Material signM = ProceduralMaterials.Unlit(neonHex[i % neonHex.Length], 1.8f);
                    Box(staticCity.transform, "NeonSign_" + i, new Vector3(bx, -48f + bh * 0.68f, bz + bd * 0.52f), new Vector3(bw * 0.62f, 3.8f, 0.45f), signM, default, false);
                }
            }

            // Combine all static primitive city meshes into batched draw calls!
            StaticBatchingUtility.Combine(staticCity);

            // 64 animated bustling traffic light streaks rendered via 2 GPU-instanced DrawMeshInstanced calls (zero GameObjects!)
            view.carMesh = GetUnitCubeMesh();
            view.carHeadMat = ProceduralMaterials.Unlit(0xfff4c8, 2.4f);
            view.carTailMat = ProceduralMaterials.Unlit(0xff2a36, 2.4f);
            for (int c = 0; c < 64; c++)
            {
                bool alongX = (c % 2 == 0);
                float dir = (c % 4 < 2) ? 1f : -1f;
                float laneIdx = ((c / 4) % 4) - 1.5f;
                float laneCoord = laneIdx * 42f + dir * 3.5f;
                float pos = ((float)rng.NextDouble() * 2f - 1f) * 160f;
                float spd = 18f + (float)rng.NextDouble() * 16f;

                view.cars.Add(new ShinjukuTrafficCar
                {
                    alongX = alongX,
                    isHeadlight = dir > 0f,
                    dir = dir,
                    laneCoord = laneCoord,
                    pos = pos,
                    speed = spd,
                    limit = 165f,
                    scale = alongX ? new Vector3(4.2f, 0.65f, 1.4f) : new Vector3(1.4f, 0.65f, 4.2f)
                });
            }

            return view;
        }

        // -------------------------------------------------------------------
        // 9. Shinjuku Ruined Battlefield 2.0 (High-Detail Rebar Pillars, Hollowed Skyscrapers & Crater Rim!)
        // -------------------------------------------------------------------
        public static GameObject BuildShinjukuRuins(List<ShinjukuRuinPillar> pillars)
        {
            GameObject root = new GameObject("ShinjukuRuinsEnv");
            Material groundM = ProceduralMaterials.Pbr("cobble", 0x423e48, 15f, 15f, 0.22f, 0.10f);
            Material concM = ProceduralMaterials.Pbr("stone_wall", 0x6c6874, 2.2f, 2.2f, 0.20f, 0.08f);
            Material asphaltM = ProceduralMaterials.Pbr("cobble", 0x34323a, 3.0f, 3.0f, 0.18f, 0.08f);
            Material rebarM = ProceduralMaterials.Pbr("rust_iron", 0x5c423c, 2f, 2f, 0.42f, 0.78f);
            Material steelM = ProceduralMaterials.Pbr("rust_iron", 0x484b56, 2f, 2f, 0.45f, 0.76f);
            Material lampGlowM = ProceduralMaterials.Unlit(0xffbe5c, 2.4f);

            // Cracked scorched asphalt ground
            GameObject fl = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Object.Destroy(fl.GetComponent<Collider>());
            fl.transform.SetParent(root.transform, false);
            fl.transform.localPosition = new Vector3(0f, -0.25f, 0f);
            fl.transform.localScale = new Vector3(72f, 0.5f, 72f);
            fl.GetComponent<Renderer>().sharedMaterial = groundM;

            // Subtle scorched blast crater rim encircling the 30m battlefield perimeter
            GameObject rimGo = new GameObject("ArenaCraterRim");
            rimGo.transform.SetParent(root.transform, false);
            ProceduralMeshes.AttachCharParts(rimGo.transform, null, null, null, null, null,
                "jjk_arena_crater_rim", new Dictionary<string, Material> {
                    { "asphalt", asphaltM }, { "concrete", concM }
                }, fallbackMat: concM);

            // Exact obstacle shattered reinforced-concrete ruin pillars matching ShinjukuEngine.pillars!
            var pillarMats = new Dictionary<string, Material> {
                { "concrete", concM }, { "rebar", rebarM }, { "asphalt", asphaltM }
            };
            if (pillars != null)
            {
                for (int i = 0; i < pillars.Count; i++)
                {
                    ShinjukuRuinPillar pl = pillars[i];
                    GameObject go = new GameObject("RuinPillar_" + i);
                    go.transform.SetParent(root.transform, false);
                    go.transform.localPosition = new Vector3(pl.x, 0f, pl.z);
                    go.transform.localEulerAngles = new Vector3(0f, i * 53f, 0f);
                    go.transform.localScale = Vector3.one * (pl.r / 1.9f);
                    string fbxName = (i % 2 == 0) ? "jjk_ruin_pillar_hd_a" : "jjk_ruin_pillar_hd_b";
                    if (!ProceduralMeshes.AttachCharParts(go.transform, null, null, null, null, null, fbxName, pillarMats, fallbackMat: concM))
                    {
                        ProceduralMeshes.AttachModel(go.transform, "Chunk", "jjk_shinjuku_ruin_chunk", Vector3.zero,
                            Vector3.one, concM, default, true, ProceduralMeshes.GetCone(1.8f, 1.0f, 3.8f, 7));
                    }
                }
            }

            // Perimeter hollowed multi-story broken Shinjuku skyscraper husks!
            System.Random rng = new System.Random(12242);
            Material winM = ProceduralMaterials.Textured("ruin_sky", GetSkyscraperWindowTexture(3), 0x868a9c, 0.32f, 0.25f, true, 1f);
            var skyMats = new Dictionary<string, Material> {
                { "concrete", concM }, { "window", winM }, { "steel", steelM }
            };
            for (int i = 0; i < 20; i++)
            {
                float a = (i / 20f) * Mathf.PI * 2f + ((i % 2) * 0.04f);
                float r = 42f + (float)rng.NextDouble() * 32f;
                float scH = 0.85f + (float)rng.NextDouble() * 1.15f;
                float scW = 0.90f + (i % 3) * 0.22f;
                GameObject tw = new GameObject("BrokenTower_" + i);
                tw.transform.SetParent(root.transform, false);
                tw.transform.localPosition = new Vector3(Mathf.Cos(a) * r, -1.2f, Mathf.Sin(a) * r);
                tw.transform.localEulerAngles = new Vector3(((float)rng.NextDouble() - 0.5f) * 7f, -a * Mathf.Rad2Deg + 90f, ((float)rng.NextDouble() - 0.5f) * 7f);
                tw.transform.localScale = new Vector3(scW, scH, scW);
                string skyFbx = (i % 2 == 0) ? "jjk_broken_skyscraper_a" : "jjk_broken_skyscraper_b";
                ProceduralMeshes.AttachCharParts(tw.transform, null, null, null, null, null, skyFbx, skyMats, fallbackMat: concM);
            }

            // High-detail street wreckage clusters (Jersey barriers, bent Shinjuku streetlamps, twisted I-beams)
            var debrisMats = new Dictionary<string, Material> {
                { "concrete", concM }, { "steel", steelM }, { "glow", lampGlowM }
            };
            for (int i = 0; i < 14; i++)
            {
                float a = (i / 14f) * Mathf.PI * 2f + 0.16f;
                float r = 24.5f + (float)rng.NextDouble() * 4.5f;
                GameObject db = new GameObject("DebrisCluster_" + i);
                db.transform.SetParent(root.transform, false);
                db.transform.localPosition = new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
                db.transform.localEulerAngles = new Vector3(0f, i * 67f, 0f);
                db.transform.localScale = Vector3.one * (0.95f + (i % 3) * 0.18f);
                ProceduralMeshes.AttachCharParts(db.transform, null, null, null, null, null,
                    "jjk_ruin_debris_cluster", debrisMats, fallbackMat: concM);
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

    }
}
