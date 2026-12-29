// Partial module of ShinjukuModels: Rounds 7-12 character rigs, arenas & VFX.
using System.Collections.Generic;
using UnityEngine;
using WarGod.Core;

namespace WarGod.Runtime
{
    public static partial class ShinjukuModels
    {
        // -------------------------------------------------------------------
        // 25. 米格尔 (Miguel — Dark-skinned athletic rig, white shirt & beret)
        // -------------------------------------------------------------------
        public static ShinjukuCharRig CreateMiguel()
        {
            ShinjukuCharRig rig = new ShinjukuCharRig();
            rig.root = new GameObject("Miguel");
            Material skinM = ProceduralMaterials.ToonChar(0x583828, 0.88f, 0.06f, isSkin: true);
            Material shirtM = ProceduralMaterials.ToonChar(0xf4f2ee, 0.88f, 0.04f);
            Material vestM = ProceduralMaterials.ToonChar(0x2c2832, 0.88f, 0.08f);
            Material goldM = ProceduralMaterials.ToonChar(0xf5c84c, 0.30f, 0.72f, 0xffd248, 0.48f, outlineWidth: 1.2f);
            Material beretM = ProceduralMaterials.ToonChar(0x942628, 0.88f, 0.08f);
            Material faceM = ProceduralMaterials.ToonFace("miguel_face", ShinjukuFaceTextures.Miguel());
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
            rig.SyncLimbJoints();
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

            CustomHumanoidLoader.TryApplyCustomModel(rig, "miguel", 1.94f);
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
            Material skinM = ProceduralMaterials.ToonChar(0xe8c8b4, 0.88f, 0f, isSkin: true);
            Material jacketM = ProceduralMaterials.ToonChar(0x322a3c, 0.88f, 0.12f);
            Material hairM = ProceduralMaterials.ToonChar(0xf2d268, 0.82f, 0.06f, isHair: true);
            Material heartM = ProceduralMaterials.Unlit(0xff5ea8, 2.8f);
            Material faceM = ProceduralMaterials.ToonFace("larue_face", ShinjukuFaceTextures.Larue());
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
            rig.SyncLimbJoints();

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

            CustomHumanoidLoader.TryApplyCustomModel(rig, "larue", 1.92f);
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
            Material skinM = ProceduralMaterials.ToonChar(0xf2e2d8, 0.88f, 0f, isSkin: true);
            Material topM = ProceduralMaterials.ToonChar(0x322430, 0.88f, 0.08f);
            Material scarfM = ProceduralMaterials.ToonChar(0xefeae4, 0.88f, 0.02f);
            Material hairM = ProceduralMaterials.ToonChar(0x1a1620, 0.82f, 0.10f, isHair: true);
            Material faceM = ProceduralMaterials.ToonFace("choso_face", ShinjukuFaceTextures.Choso());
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
            rig.SyncLimbJoints();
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

            CustomHumanoidLoader.TryApplyCustomModel(rig, "choso", 1.81f);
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
            Material skinM = ProceduralMaterials.ToonChar(0xe4b89c, 0.88f, 0.04f, isSkin: true);
            Material pantsM = ProceduralMaterials.ToonChar(0x2a2634, 0.88f, 0.08f);
            Material sashM = ProceduralMaterials.ToonChar(0xf2f0ea, 0.88f, 0.04f);
            Material hairM = ProceduralMaterials.ToonChar(0x16141c, 0.82f, 0.10f, isHair: true);
            Material vibraWoodM = ProceduralMaterials.ToonChar(0xb87836, 0.46f, 0.14f, 0xffc844, 0.36f, outlineWidth: 1.3f);
            Material vibraGlowM = ProceduralMaterials.Unlit(0xffe04c, 3.0f);
            Material faceM = ProceduralMaterials.ToonFace("todo_face", ShinjukuFaceTextures.Todo());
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
            rig.SyncLimbJoints();
            ProceduralMeshes.AttachModel(rig.head, "TodoHairFbx", "jjk_todo_hair", Vector3.zero, Vector3.one * 0.98f, hairM,
                default, true, ProceduralMeshes.GetSmoothSphere(12, 8));

            GameObject vibGo = ProceduralMeshes.AttachModel(rig.armL, "VibraslapFbx", "jjk_todo_vibraslap",
                new Vector3(-0.05f, -0.42f, 0.02f), Vector3.one * 1.15f, vibraWoodM,
                default, true, ProceduralMeshes.GetSmoothSphere(8, 6));
            if (vibGo != null) ShinjukuCharRig.BindPropToForearm(rig.armL, rig.forearmL, vibGo.transform);
            GameObject vibBall = Sph(rig.armL, "VibraGlowBall", new Vector3(-0.05f, -0.82f, 0.28f), Vector3.one * 0.14f, vibraGlowM, false);
            if (vibBall != null) ShinjukuCharRig.BindPropToForearm(rig.armL, rig.forearmL, vibBall.transform);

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

            CustomHumanoidLoader.TryApplyCustomModel(rig, "todo", 1.90f);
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
            Material coatM = ProceduralMaterials.ToonChar(0x181e30, 0.88f, 0.16f, 0x1e4068, 0.22f);
            Material whiteM = ProceduralMaterials.ToonChar(0xf2f4fa, 0.88f, 0.05f);
            Material skinM = ProceduralMaterials.ToonChar(0xf2eaec, 0.88f, 0f, isSkin: true);
            Material whiteHair = ProceduralMaterials.ToonChar(0xeef6ff, 0.82f, 0.08f, 0xd8ecff, 0.25f, isHair: true);
            Material stitchM = ProceduralMaterials.ToonChar(0x0a0810, 0.88f, 0.05f, outlineWidth: 0.9f);
            Material faceM = ProceduralMaterials.ToonFace("yujo_face", ShinjukuFaceTextures.Yujo());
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
            rig.SyncLimbJoints();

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

            CustomHumanoidLoader.TryApplyCustomModel(rig, "yujo", 1.90f);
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
            Material robeM = ProceduralMaterials.ToonChar(0xe8e2d8, 0.90f, 0.02f, 0xdad0be, 0.03f);
            Material sashM = ProceduralMaterials.ToonChar(0xdcb448, 0.44f, 0.62f, 0xe8c458, 0.16f);
            Material wingM = ProceduralMaterials.ToonChar(0xf2efe8, 0.88f, 0.02f, 0xe8e0cc, 0.06f, outlineWidth: 1.4f);
            Material skinM = ProceduralMaterials.ToonChar(0xf0d6c8, 0.90f, 0f, isSkin: true);
            Material hairM = ProceduralMaterials.ToonChar(0xc4924c, 0.82f, 0.04f, isHair: true);
            Material goldM = ProceduralMaterials.ToonChar(0xf0be3e, 0.30f, 0.84f, 0xf2c856, 0.25f, outlineWidth: 1.3f);
            Material shoeM = ProceduralMaterials.ToonChar(0xd4c3ac, 0.88f, 0.04f);
            Material faceM = ProceduralMaterials.ToonFace("angel_face", ShinjukuFaceTextures.Angel());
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
            rig.SyncLimbJoints();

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

            CustomHumanoidLoader.TryApplyCustomModel(rig, "angel", 1.66f);
            rig.root.SetActive(false);
            return rig;
        }

        public static ShinjukuCharRig CreateNobara()
        {
            ShinjukuCharRig rig = new ShinjukuCharRig();
            rig.root = new GameObject("NobaraKugisaki");
            Material uniformM = ProceduralMaterials.ToonChar(0x1f2840, 0.88f, 0.06f);
            Material skirtM = ProceduralMaterials.ToonChar(0x181f32, 0.88f, 0.05f);
            Material goldM = ProceduralMaterials.ToonChar(0xe8bd4c, 0.30f, 0.82f, outlineWidth: 1.2f);
            Material skinM = ProceduralMaterials.ToonChar(0xf4d8c8, 0.88f, 0f, isSkin: true);
            Material hairM = ProceduralMaterials.ToonChar(0xa84e26, 0.82f, 0.03f, isHair: true);
            Material patchM = ProceduralMaterials.ToonChar(0x0d0d12, 0.90f, 0.04f, outlineWidth: 1.0f);
            Material hammerM = ProceduralMaterials.ToonChar(0x545a66, 0.42f, 0.68f, outlineWidth: 1.3f);
            Material tightsM = ProceduralMaterials.ToonChar(0x1c1c26, 0.90f, 0.02f);
            Material shoeM = ProceduralMaterials.ToonChar(0x32221c, 0.78f, 0.10f);
            Material faceM = ProceduralMaterials.ToonFace("nobara_face", ShinjukuFaceTextures.Nobara());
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
            rig.SyncLimbJoints();

            GameObject sh = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(sh.GetComponent<Collider>());
            sh.transform.SetParent(rig.root.transform, false);
            sh.transform.localPosition = new Vector3(0f, 0.02f, 0f);
            sh.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            sh.transform.localScale = Vector3.one * 1.40f;
            sh.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.GetBlobShadowMaterial();
            sh.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            CustomHumanoidLoader.TryApplyCustomModel(rig, "nobara", 1.62f);
            rig.root.SetActive(false);
            return rig;
        }

        public static GameObject CreateBlobkuna()
        {
            GameObject root = new GameObject("Blobkuna");
            Material sludgeM = ProceduralMaterials.ToonChar(0x1f101d, 0.64f, 0.08f, 0x380c1c, 0.16f, outlineWidth: 1.55f);
            Material eyeM = ProceduralMaterials.Unlit(0xff1c32, 2.2f);
            Material teethM = ProceduralMaterials.ToonChar(0xe6dace, 0.72f, 0.02f, outlineWidth: 1.0f);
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
