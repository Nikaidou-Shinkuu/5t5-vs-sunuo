// Partial module of ShinjukuModels: Rounds 2-6 character rigs, arenas & VFX.
using System.Collections.Generic;
using UnityEngine;
using WarGod.Core;

namespace WarGod.Runtime
{
    public static partial class ShinjukuModels
    {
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
            Material skinM = ProceduralMaterials.ToonChar(0xf2d9cc, 0.88f, 0f, isSkin: true);
            Material whiteHaori = ProceduralMaterials.ToonChar(0xe4e2f2, 0.88f, 0.04f);
            Material navyWrap = ProceduralMaterials.ToonChar(0x38364a, 0.88f, 0.12f);
            Material bandageWhite = ProceduralMaterials.ToonChar(0xf0f2f8, 0.88f, 0.02f);
            Material tabiDark = ProceduralMaterials.ToonChar(0x242838, 0.88f, 0.12f);
            Material cyanHair = ProceduralMaterials.ToonChar(0x7ce6c6, 0.82f, 0.10f, 0x4ceeff, 0.24f, isHair: true);
            Material staffM = ProceduralMaterials.ToonChar(0x9c1824, 0.32f, 0.42f, outlineWidth: 1.25f);
            Material staffBandM = ProceduralMaterials.ToonChar(0x242028, 0.35f, 0.72f, outlineWidth: 1.25f);
            Material staffGoldM = ProceduralMaterials.ToonChar(0xdba840, 0.28f, 0.85f, outlineWidth: 1.25f);
            Material elecM = ProceduralMaterials.Unlit(0x78f6ff, 3.0f);
            Material faceM = ProceduralMaterials.ToonFace("kashimo_face", ShinjukuFaceTextures.Kashimo());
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
            rig.SyncLimbJoints();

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
            ShinjukuCharRig.BindPropToForearm(rig.armR, rig.forearmR, rig.swordPivot);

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

            CustomHumanoidLoader.TryApplyCustomModel(rig, "kashimo", 1.80f);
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
            Material skinM = ProceduralMaterials.ToonChar(0xeaccc0, 0.88f, 0f, isSkin: true, outlineWidth: 1.85f);
            Material markM = ProceduralMaterials.ToonChar(0x141016, 0.88f, 0.08f, outlineWidth: 1.1f);
            Material whiteKimono = ProceduralMaterials.ToonChar(0xf2efe9, 0.88f, 0.04f, outlineWidth: 1.85f);
            Material blackM = ProceduralMaterials.ToonChar(0x181520, 0.88f, 0.10f, outlineWidth: 1.85f);
            Material crimsonM = ProceduralMaterials.Solid(0xc41c28, 0.35f, 0.1f, 0xe82030, 1.0f);
            Material hairM = ProceduralMaterials.ToonChar(0xd96c7b, 0.82f, 0.08f, isHair: true, outlineWidth: 1.75f);
            Material maskM = ProceduralMaterials.ToonChar(0xd8ccb8, 0.82f, 0.06f, outlineWidth: 1.45f);
            Material mawM = ProceduralMaterials.ToonChar(0x3a060e, 0.78f, 0.1f, outlineWidth: 1.1f);
            Material teethM = ProceduralMaterials.ToonChar(0xf8f4ec, 0.72f, 0.1f, outlineWidth: 1.0f);
            Material faceM = ProceduralMaterials.ToonFace("heian_sukuna_face", ShinjukuFaceTextures.Sukuna());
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
            rig.SyncLimbJoints();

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

            CustomHumanoidLoader.TryApplyCustomModel(rig, "sukuna_heian", 2.25f);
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
            Material skinM = ProceduralMaterials.ToonChar(0xf2d4c2, 0.88f, 0f, isSkin: true);
            Material navyUniform = ProceduralMaterials.ToonChar(0x1b2542, 0.88f, 0.08f);
            Material redHood = ProceduralMaterials.ToonChar(0xc22430, 0.88f, 0.06f);
            Material pinkHair = ProceduralMaterials.ToonChar(0xf29ca8, 0.82f, 0.06f, isHair: true);
            Material darkUndercut = ProceduralMaterials.ToonChar(0x18161e, 0.82f, 0.08f, isHair: true);
            Material goldM = ProceduralMaterials.ToonChar(0xe8be4c, 0.28f, 0.85f, outlineWidth: 1.2f);
            Material whiteM = ProceduralMaterials.ToonChar(0xf2f4f8, 0.88f, 0.04f);
            Material gauntletM = ProceduralMaterials.ToonChar(0xa61a28, 0.28f, 0.48f, 0xff2838, 0.35f, outlineWidth: 1.45f);
            Material faceM = ProceduralMaterials.ToonFace("yuji_face", ShinjukuFaceTextures.Yuji());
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
            rig.SyncLimbJoints();

            GameObject gL = ProceduralMeshes.AttachModel(rig.armL, "GauntletL", "jjk_yuji_gauntlets", new Vector3(-0.04f, -0.22f, 0.02f), Vector3.one * 0.92f, gauntletM,
                default, true, ProceduralMeshes.GetSmoothCapsule(8, 6));
            if (gL != null) ShinjukuCharRig.BindPropToForearm(rig.armL, rig.forearmL, gL.transform);
            GameObject gR = ProceduralMeshes.AttachModel(rig.armR, "GauntletR", "jjk_yuji_gauntlets", new Vector3(0.04f, -0.22f, 0.02f), Vector3.one * 0.92f, gauntletM,
                default, true, ProceduralMeshes.GetSmoothCapsule(8, 6));
            if (gR != null) ShinjukuCharRig.BindPropToForearm(rig.armR, rig.forearmR, gR.transform);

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

            CustomHumanoidLoader.TryApplyCustomModel(rig, "yuji", 1.74f);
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
            Material skinM = ProceduralMaterials.ToonChar(0xebd4c6, 0.88f, 0f, isSkin: true);
            Material suitM = ProceduralMaterials.ToonChar(0x1c1c26, 0.88f, 0.08f);
            Material shirtM = ProceduralMaterials.ToonChar(0xf2f2f6, 0.88f, 0.04f);
            Material hairM = ProceduralMaterials.ToonChar(0x16161e, 0.82f, 0.10f, isHair: true);
            Material goldM = ProceduralMaterials.ToonChar(0xf0c248, 0.24f, 0.88f, 0xffd24c, 0.6f, outlineWidth: 1.2f);
            Material gavelM = ProceduralMaterials.ToonChar(0x643a24, 0.46f, 0.22f, outlineWidth: 1.3f);
            Material execGlowM = ProceduralMaterials.Unlit(0xffe066, 3.8f);
            Material execCoreM = ProceduralMaterials.Unlit(0xffffff, 4.2f);
            Material faceM = ProceduralMaterials.ToonFace("higu_face", ShinjukuFaceTextures.Higuruma());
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
            rig.SyncLimbJoints();

            rig.gavelRoot = new GameObject("GavelRoot").transform;
            rig.gavelRoot.SetParent(rig.armR, false);
            rig.gavelRoot.localPosition = new Vector3(0.04f, -0.50f, 0.06f);
            ProceduralMeshes.AttachModel(rig.gavelRoot, "GavelFbx", "jjk_higuruma_gavel", Vector3.zero, Vector3.one * 1.45f, gavelM,
                default, true, ProceduralMeshes.GetSmoothSphere(10, 6));
            ShinjukuCharRig.BindPropToForearm(rig.armR, rig.forearmR, rig.gavelRoot);

            rig.execSwordRoot = new GameObject("ExecutionerSword").transform;
            rig.execSwordRoot.SetParent(rig.armR, false);
            rig.execSwordRoot.localPosition = new Vector3(0.04f, -0.50f, 0.08f);
            ProceduralMeshes.AttachCharParts(rig.execSwordRoot, null, null, null, null, null, "jjk_exec_sword",
                new Dictionary<string, Material> { { "glow", execGlowM }, { "core", execCoreM } }, fallbackMat: execGlowM);
            ShinjukuCharRig.BindPropToForearm(rig.armR, rig.forearmR, rig.execSwordRoot);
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

            CustomHumanoidLoader.TryApplyCustomModel(rig, "higuruma", 1.82f);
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

            // Polished dark wooden courtroom floor disk + static barrier pillars batched together
            GameObject staticBatch = new GameObject("CourtStaticBatch");
            staticBatch.transform.SetParent(root.transform, false);

            GameObject fl = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Object.Destroy(fl.GetComponent<Collider>());
            fl.transform.SetParent(staticBatch.transform, false);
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
                Box(staticBatch.transform, "BarrierPillar_" + i, new Vector3(Mathf.Cos(a) * 18.5f, 4.5f, -4f + Mathf.Sin(a) * 18.5f),
                    new Vector3(0.45f, 9f, 0.45f), woodM);
                Box(staticBatch.transform, "GoldBand_" + i, new Vector3(Mathf.Cos(a) * 18.5f, 8.8f, -4f + Mathf.Sin(a) * 18.5f),
                    new Vector3(0.65f, 0.25f, 0.65f), goldTrimM, default, false);
            }
            StaticBatchingUtility.Combine(staticBatch);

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
            StaticBatchingUtility.Combine(root);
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
            Material skinM = ProceduralMaterials.ToonChar(0xf3dfd4, 0.88f, 0f, isSkin: true);
            Material whiteCoat = ProceduralMaterials.ToonChar(0xf2f4f8, 0.88f, 0.05f);
            Material blackM = ProceduralMaterials.ToonChar(0x1a1c28, 0.88f, 0.10f);
            Material hairM = ProceduralMaterials.ToonChar(0x161822, 0.82f, 0.10f, isHair: true);
            Material goldM = ProceduralMaterials.ToonChar(0xf0c64c, 0.25f, 0.85f, 0xffd858, 0.4f, outlineWidth: 1.2f);
            Material bladeGlowM = ProceduralMaterials.Unlit(0x88f4ff, 2.8f);
            Material faceM = ProceduralMaterials.ToonFace("yuta_face", ShinjukuFaceTextures.Yuta());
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
            rig.SyncLimbJoints();

            rig.swordPivot = new GameObject("YutaKatana").transform;
            rig.swordPivot.SetParent(rig.armR, false);
            rig.swordPivot.localPosition = new Vector3(0.04f, -0.50f, 0.08f);
            ProceduralMeshes.AttachCharParts(rig.swordPivot, null, null, null, null, null, "jjk_yuta_katana",
                new Dictionary<string, Material> { { "hilt", whiteCoat }, { "gold", goldM }, { "blade", bladeGlowM } }, fallbackMat: bladeGlowM);
            ShinjukuCharRig.BindPropToForearm(rig.armR, rig.forearmR, rig.swordPivot);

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

            CustomHumanoidLoader.TryApplyCustomModel(rig, "yuta", 1.78f);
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
            Material cursedM = ProceduralMaterials.ToonChar(0x1b1628, 0.36f, 0.32f, 0x3b1858, 0.28f, outlineWidth: 1.9f);
            Material eyeM = ProceduralMaterials.Unlit(0xfff2fb, 4.0f);
            Material maskRimM = ProceduralMaterials.ToonChar(0xe8e4f0, 0.42f, 0.12f, 0xd8c8e8, 0.25f, outlineWidth: 1.4f);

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

            CustomHumanoidLoader.TryApplyCustomModel(rig, "sukuna_heian", 2.25f);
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
            Material skinM = ProceduralMaterials.ToonChar(0xeac8b4, 0.88f, 0f, isSkin: true);
            Material suitM = ProceduralMaterials.ToonChar(0x1a222a, 0.88f, 0.14f);
            Material beltM = ProceduralMaterials.ToonChar(0x322a24, 0.88f, 0.22f);
            Material hairM = ProceduralMaterials.ToonChar(0x14261c, 0.82f, 0.10f, isHair: true);
            Material sskM = ProceduralMaterials.ToonChar(0xdce6ea, 0.22f, 0.80f, 0x8cf4e0, 0.42f, outlineWidth: 1.25f);
            Material faceM = ProceduralMaterials.ToonFace("maki_face", ShinjukuFaceTextures.Maki());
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
            rig.SyncLimbJoints();
            ProceduralMeshes.AttachModel(rig.head, "MakiHairFbx", "jjk_maki_hair", Vector3.zero, Vector3.one * 0.96f, hairM,
                default, true, ProceduralMeshes.GetSmoothSphere(12, 8));

            rig.swordPivot = new GameObject("SplitSoulKatana").transform;
            rig.swordPivot.SetParent(rig.armR, false);
            rig.swordPivot.localPosition = new Vector3(0.04f, -0.50f, 0.08f);
            ProceduralMeshes.AttachModel(rig.swordPivot, "SskFbx", "jjk_maki_ssk", Vector3.zero, Vector3.one * 1.12f, sskM,
                default, true, ProceduralMeshes.GetSmoothCapsule(6, 4));
            Material furM = ProceduralMaterials.ToonChar(0xf4f6f8, 0.85f, 0f, outlineWidth: 1.1f);
            Sph(rig.swordPivot, "FurGuardAccent", new Vector3(0f, 0f, 0.07f), new Vector3(0.28f, 0.28f, 0.14f), furM, false);
            ShinjukuCharRig.BindPropToForearm(rig.armR, rig.forearmR, rig.swordPivot);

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

            CustomHumanoidLoader.TryApplyCustomModel(rig, "maki", 1.70f);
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
            Material skinM = ProceduralMaterials.ToonChar(0xe8ccb8, 0.88f, 0f, isSkin: true);
            Material coatM = ProceduralMaterials.ToonChar(0xc8b490, 0.88f, 0.04f);
            Material shirtM = ProceduralMaterials.ToonChar(0xf2f4f8, 0.88f, 0.04f);
            Material darkM = ProceduralMaterials.ToonChar(0x22222c, 0.88f, 0.08f);
            Material hairM = ProceduralMaterials.ToonChar(0x201e26, 0.82f, 0.08f, isHair: true);
            Material steelM = ProceduralMaterials.ToonChar(0xd6dde6, 0.24f, 0.85f, outlineWidth: 1.25f);
            Material energyM = ProceduralMaterials.Unlit(0x6cf4ff, 3.8f);
            Material faceM = ProceduralMaterials.ToonFace("kusa_face", ShinjukuFaceTextures.Kusakabe());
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
                    { "skin", skinM }, { "face", faceM }, { "hair", hairM }, { "shoe", darkM }
                }, fallbackMat: coatM);
            rig.SyncLimbJoints();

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
            ShinjukuCharRig.BindPropToForearm(rig.armR, rig.forearmR, rig.swordPivot);

            GameObject sh = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(sh.GetComponent<Collider>());
            sh.transform.SetParent(rig.root.transform, false);
            sh.transform.localPosition = new Vector3(0f, 0.02f, 0f);
            sh.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            sh.transform.localScale = Vector3.one * 1.55f;
            sh.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.GetBlobShadowMaterial();
            sh.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            CustomHumanoidLoader.TryApplyCustomModel(rig, "kusakabe", 1.82f);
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

    }
}
