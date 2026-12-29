// 3D Rig & Environment assemblers for the Marvel Crossover Easter Egg (Round 13):
// Fat Spider-Man, Clown Form, MJ Summon Spider-Man, Dog Guard, Bald Military Narrator,
// White-Sock Raccoon, Ant-Man, Giant Red Sausage, Phone Cutscene Room, 67 Restaurant,
// Poop-Yellow Face Splatter, Web Wrap Overlay & Crying Tears Effect.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace WarGod.Runtime
{
    public static class MarvelModels
    {
        private static ShinjukuCharRig InitStandardRig(string name)
        {
            ShinjukuCharRig rig = new ShinjukuCharRig();
            rig.root = new GameObject(name);
            rig.body = new GameObject("Body").transform; rig.body.SetParent(rig.root.transform, false);
            rig.head = new GameObject("Head").transform; rig.head.SetParent(rig.body, false); rig.head.localPosition = new Vector3(0f, 1.56f, 0f);
            rig.armL = new GameObject("ArmL").transform; rig.armL.SetParent(rig.body, false); rig.armL.localPosition = new Vector3(-0.24f, 1.38f, 0f);
            rig.armR = new GameObject("ArmR").transform; rig.armR.SetParent(rig.body, false); rig.armR.localPosition = new Vector3(0.24f, 1.38f, 0f);
            rig.legL = new GameObject("LegL").transform; rig.legL.SetParent(rig.body, false); rig.legL.localPosition = new Vector3(-0.14f, 0.82f, 0f);
            rig.legR = new GameObject("LegR").transform; rig.legR.SetParent(rig.body, false); rig.legR.localPosition = new Vector3(0.14f, 0.82f, 0f);
            return rig;
        }

        private static void AddShadowAndAura(ShinjukuCharRig rig, Color auraColor, float shadowScale = 1.65f, float auraScale = 3.2f)
        {
            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(ring.GetComponent<Collider>());
            ring.transform.SetParent(rig.root.transform, false);
            ring.transform.localPosition = new Vector3(0f, 0.08f, 0f);
            ring.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            ring.transform.localScale = Vector3.one * auraScale;
            Material rm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
            if (rm != null)
            {
                rm.SetColor("_Color", auraColor);
                rm.SetColor("_InnerColor", Color.white);
                ring.GetComponent<Renderer>().sharedMaterial = rm;
                rig.dynamicMats.Add(rm);
            }
            ring.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            rig.auraRing = ring.transform;

            GameObject sh = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(sh.GetComponent<Collider>());
            sh.transform.SetParent(rig.root.transform, false);
            sh.transform.localPosition = new Vector3(0f, 0.02f, 0f);
            sh.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            sh.transform.localScale = Vector3.one * shadowScale;
            sh.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.GetBlobShadowMaterial();
            sh.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        private static Transform AttachGiantSausage(Transform armR, Transform forearmR)
        {
            GameObject pivot = new GameObject("GiantRedSausage");
            pivot.transform.SetParent(armR, false);
            pivot.transform.localScale = Vector3.one * 0.85f;
            Material meatM = ProceduralMaterials.ToonChar(0xcc1a22, 0.38f, 0.14f, 0x44080a, 0.10f, outlineWidth: 1.55f);
            Material clipM = ProceduralMaterials.ToonChar(0xc4c8d0, 0.28f, 0.85f, outlineWidth: 1.25f);
            ProceduralMeshes.AttachCharParts(pivot.transform, null, null, null, null, null,
                "jjk_prop_sausage", new Dictionary<string, Material> {
                    { "meat", meatM }, { "clip", clipM }
                }, fallbackMat: meatM);
            ShinjukuCharRig.BindPropToForearm(armR, forearmR, pivot.transform);
            return pivot.transform;
        }

        public static ShinjukuCharRig CreateFatSpidey(out Transform sausagePivot)
        {
            ShinjukuCharRig rig = InitStandardRig("FatSpiderMan");
            rig.armL.localPosition = new Vector3(-0.32f, 1.38f, 0f);
            rig.armR.localPosition = new Vector3(0.32f, 1.38f, 0f);
            rig.legL.localPosition = new Vector3(-0.18f, 0.80f, 0f);
            rig.legR.localPosition = new Vector3(0.18f, 0.80f, 0f);

            Material redM = ProceduralMaterials.ToonChar(0xc81620, 0.82f, 0.05f, outlineWidth: 1.75f);
            Material blueM = ProceduralMaterials.ToonChar(0x143da0, 0.86f, 0.04f, outlineWidth: 1.75f);
            Material blackM = ProceduralMaterials.ToonChar(0x14141c, 0.88f, 0.06f, outlineWidth: 1.2f);
            Material faceM = ProceduralMaterials.ToonFace("spidey_mask", MarvelTextures.FatSpideyMask());
            rig.dynamicMats.Add(faceM);

            ProceduralMeshes.AttachCharParts(rig.body, rig.head, rig.armL, rig.armR, rig.legL, rig.legR,
                "jjk_char_fat_spidey", new Dictionary<string, Material> {
                    { "red", redM }, { "blue", blueM }, { "black", blackM }, { "face", faceM }
                }, fallbackMat: redM);
            rig.SyncLimbJoints();

            sausagePivot = AttachGiantSausage(rig.armR, rig.forearmR);
            AddShadowAndAura(rig, new Color(1f, 0.25f, 0.30f), 2.15f, 3.6f);
            CustomHumanoidLoader.TryApplyCustomModel(rig, "fat_spidey", 1.76f);
            rig.root.SetActive(false);
            return rig;
        }

        public static ShinjukuCharRig CreateClownSpidey(out Transform sausagePivot)
        {
            ShinjukuCharRig rig = InitStandardRig("ClownSpiderMan");
            rig.armL.localPosition = new Vector3(-0.34f, 1.38f, 0f);
            rig.armR.localPosition = new Vector3(0.34f, 1.38f, 0f);
            rig.legL.localPosition = new Vector3(-0.18f, 0.80f, 0f);
            rig.legR.localPosition = new Vector3(0.18f, 0.80f, 0f);

            Material suitM = ProceduralMaterials.ToonChar(0xffd22e, 0.88f, 0.04f, outlineWidth: 1.75f);
            Material ruffleM = ProceduralMaterials.ToonChar(0xf8f8fa, 0.90f, 0f, outlineWidth: 1.45f);
            Material btnM = ProceduralMaterials.ToonChar(0xe81f2a, 0.72f, 0.12f, outlineWidth: 1.25f);
            Material skinM = ProceduralMaterials.ToonChar(0xf7f5f2, 0.92f, 0f, isSkin: true);
            Material wig1M = ProceduralMaterials.ToonChar(0xff2c42, 0.82f, 0.02f, isHair: true);
            Material wig2M = ProceduralMaterials.ToonChar(0x22a6ff, 0.82f, 0.02f, isHair: true);
            Material noseM = ProceduralMaterials.ToonChar(0xf21622, 0.36f, 0.16f, 0xff2838, 0.30f, outlineWidth: 1.15f);
            Material gloveM = ProceduralMaterials.ToonChar(0xffffff, 0.86f, 0.02f);
            Material shoeM = ProceduralMaterials.ToonChar(0xd81c28, 0.74f, 0.08f);
            Material faceM = ProceduralMaterials.ToonFace("clown_face", MarvelTextures.ClownFace());
            rig.dynamicMats.Add(faceM);

            ProceduralMeshes.AttachCharParts(rig.body, rig.head, rig.armL, rig.armR, rig.legL, rig.legR,
                "jjk_char_clown_spidey", new Dictionary<string, Material> {
                    { "suit", suitM }, { "ruffle", ruffleM }, { "buttons", btnM },
                    { "skin", skinM }, { "face", faceM }, { "wig1", wig1M }, { "wig2", wig2M },
                    { "nose", noseM }, { "glove", gloveM }, { "shoe", shoeM }
                }, fallbackMat: suitM);
            rig.SyncLimbJoints();

            sausagePivot = AttachGiantSausage(rig.armR, rig.forearmR);
            AddShadowAndAura(rig, new Color(1f, 0.85f, 0.22f), 2.3f, 4.0f);
            CustomHumanoidLoader.TryApplyCustomModel(rig, "clown_spidey", 1.76f);
            rig.root.SetActive(false);
            return rig;
        }

        public static ShinjukuCharRig CreateMjSpidey()
        {
            ShinjukuCharRig rig = InitStandardRig("MjSpiderMan");
            Material redM = ProceduralMaterials.ToonChar(0xe0222e, 0.82f, 0.06f);
            Material blueM = ProceduralMaterials.ToonChar(0x1644b0, 0.84f, 0.05f);
            Material blackM = ProceduralMaterials.ToonChar(0x14141c, 0.88f, 0.06f, outlineWidth: 1.2f);
            Material faceM = ProceduralMaterials.ToonFace("spidey_mask_mj", MarvelTextures.FatSpideyMask());
            rig.dynamicMats.Add(faceM);

            ProceduralMeshes.AttachCharParts(rig.body, rig.head, rig.armL, rig.armR, rig.legL, rig.legR,
                "jjk_char_mj_spidey", new Dictionary<string, Material> {
                    { "red", redM }, { "blue", blueM }, { "black", blackM }, { "face", faceM }
                }, fallbackMat: redM);
            rig.SyncLimbJoints();

            AddShadowAndAura(rig, new Color(0.32f, 0.96f, 0.65f), 1.5f, 2.8f);
            CustomHumanoidLoader.TryApplyCustomModel(rig, "mj_spidey", 1.78f);
            rig.root.SetActive(false);
            return rig;
        }

        public static ShinjukuCharRig CreateDogGuard()
        {
            ShinjukuCharRig rig = InitStandardRig("DogGuard");
            Material uniM = ProceduralMaterials.ToonChar(0x1f3462, 0.88f, 0.06f);
            Material beltM = ProceduralMaterials.ToonChar(0x1c1818, 0.72f, 0.14f);
            Material goldM = ProceduralMaterials.ToonChar(0xf2c642, 0.28f, 0.86f, outlineWidth: 1.2f);
            Material furM = ProceduralMaterials.ToonChar(0xc89258, 0.90f, 0f, isSkin: true);
            Material snoutM = ProceduralMaterials.ToonChar(0xe8d0a8, 0.90f, 0f, isSkin: true);
            Material capM = ProceduralMaterials.ToonChar(0x162238, 0.76f, 0.12f);
            Material shoeM = ProceduralMaterials.ToonChar(0x18181e, 0.68f, 0.16f);
            Material faceM = ProceduralMaterials.ToonFace("dog_guard_face", MarvelTextures.DogGuardFace());
            rig.dynamicMats.Add(faceM);

            ProceduralMeshes.AttachCharParts(rig.body, rig.head, rig.armL, rig.armR, rig.legL, rig.legR,
                "jjk_char_dog_guard", new Dictionary<string, Material> {
                    { "uniform", uniM }, { "belt", beltM }, { "gold", goldM },
                    { "fur", furM }, { "face", faceM }, { "snout", snoutM },
                    { "cap", capM }, { "shoe", shoeM }
                }, fallbackMat: uniM);
            rig.SyncLimbJoints();

            AddShadowAndAura(rig, new Color(0.42f, 0.76f, 1.0f), 1.75f, 3.0f);
            CustomHumanoidLoader.TryApplyCustomModel(rig, "dog_guard", 1.84f);
            rig.root.SetActive(false);
            return rig;
        }

        public static ShinjukuCharRig CreateNarrator()
        {
            ShinjukuCharRig rig = InitStandardRig("MilitaryNarrator");
            Material oliveM = ProceduralMaterials.ToonChar(0x4f5e38, 0.88f, 0.05f);
            Material beltM = ProceduralMaterials.ToonChar(0x2c231c, 0.72f, 0.14f);
            Material goldM = ProceduralMaterials.ToonChar(0xedc246, 0.30f, 0.85f, outlineWidth: 1.2f);
            Material skinM = ProceduralMaterials.ToonChar(0xecc4ac, 0.86f, 0.04f, isSkin: true);
            Material batonM = ProceduralMaterials.ToonChar(0x2c2420, 0.44f, 0.65f, outlineWidth: 1.2f);
            Material shoeM = ProceduralMaterials.ToonChar(0x1d1916, 0.65f, 0.18f);
            Material faceM = ProceduralMaterials.ToonFace("narrator_face", MarvelTextures.NarratorFace());
            rig.dynamicMats.Add(faceM);

            ProceduralMeshes.AttachCharParts(rig.body, rig.head, rig.armL, rig.armR, rig.legL, rig.legR,
                "jjk_char_narrator", new Dictionary<string, Material> {
                    { "olive", oliveM }, { "belt", beltM }, { "gold", goldM },
                    { "skin", skinM }, { "face", faceM }, { "baton", batonM }, { "shoe", shoeM }
                }, fallbackMat: oliveM);
            rig.SyncLimbJoints();

            AddShadowAndAura(rig, new Color(0.95f, 0.84f, 0.38f), 1.75f, 3.0f);
            CustomHumanoidLoader.TryApplyCustomModel(rig, "narrator", 1.84f);
            rig.root.SetActive(false);
            return rig;
        }

        public static GameObject CreateRaccoon()
        {
            GameObject root = new GameObject("WhiteSockRaccoon");
            Material furM = ProceduralMaterials.ToonChar(0x8c8276, 0.92f, 0f, outlineWidth: 1.45f);
            Material darkM = ProceduralMaterials.ToonChar(0x262220, 0.92f, 0f, outlineWidth: 1.35f);
            Material tailM = ProceduralMaterials.ToonChar(0x9a8f82, 0.92f, 0f, outlineWidth: 1.35f);
            // Crisp pure white crew socks!
            Material sockM = ProceduralMaterials.ToonChar(0xfafafa, 0.86f, 0f, 0xffffff, 0.22f, outlineWidth: 1.3f);
            Material faceM = ProceduralMaterials.ToonFace("raccoon_face", MarvelTextures.RaccoonFace());

            ProceduralMeshes.AttachCharParts(root.transform, null, null, null, null, null,
                "jjk_char_raccoon", new Dictionary<string, Material> {
                    { "fur", furM }, { "dark", darkM }, { "tail", tailM },
                    { "whitesock", sockM }, { "face", faceM }
                }, fallbackMat: furM);

            root.transform.localScale = Vector3.one * 1.15f;
            root.SetActive(false);
            return root;
        }

        public static ShinjukuCharRig CreateAntMan()
        {
            ShinjukuCharRig rig = InitStandardRig("AntMan");
            Material redM = ProceduralMaterials.ToonChar(0xc81e28, 0.56f, 0.26f);
            Material darkM = ProceduralMaterials.ToonChar(0x1f222c, 0.68f, 0.18f);
            Material silverM = ProceduralMaterials.ToonChar(0xd8dde4, 0.26f, 0.88f);
            Material visorM = ProceduralMaterials.Unlit(0xff2a38, 2.8f);

            ProceduralMeshes.AttachCharParts(rig.body, rig.head, rig.armL, rig.armR, rig.legL, rig.legR,
                "jjk_char_antman", new Dictionary<string, Material> {
                    { "red", redM }, { "dark", darkM }, { "silver", silverM }, { "visor", visorM }
                }, fallbackMat: redM);
            rig.SyncLimbJoints();

            CustomHumanoidLoader.TryApplyCustomModel(rig, "antman", 1.75f);
            rig.root.SetActive(false);
            return rig;
        }

        public static GameObject CreatePhoneCutsceneRoom(out ShinjukuCharRig roomSpidey, out Transform phonePivot, out Light roomLight)
        {
            GameObject root = new GameObject("MarvelPhoneRoom");
            root.transform.position = new Vector3(240f, 0f, 0f);

            Material floorM = ProceduralMaterials.Solid(0x3a2e28, 0.90f, 0f);
            Material wallM = ProceduralMaterials.Solid(0x1e2436, 0.92f, 0f);

            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.Destroy(floor.GetComponent<Collider>());
            floor.transform.SetParent(root.transform, false);
            floor.transform.localPosition = new Vector3(0f, -0.1f, 0f);
            floor.transform.localScale = new Vector3(12f, 0.2f, 12f);
            floor.GetComponent<Renderer>().sharedMaterial = floorM;

            GameObject backWall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.Destroy(backWall.GetComponent<Collider>());
            backWall.transform.SetParent(root.transform, false);
            backWall.transform.localPosition = new Vector3(0f, 2.6f, -3.5f);
            backWall.transform.localScale = new Vector3(12f, 5.6f, 0.25f);
            backWall.GetComponent<Renderer>().sharedMaterial = wallM;

            Transform dummySausage;
            roomSpidey = CreateFatSpidey(out dummySausage);
            if (dummySausage != null) dummySausage.gameObject.SetActive(false);
            roomSpidey.root.transform.SetParent(root.transform, false);
            roomSpidey.root.transform.localPosition = new Vector3(0f, 0f, 0f);
            roomSpidey.root.transform.localRotation = Quaternion.identity;
            roomSpidey.armR.localEulerAngles = new Vector3(-68f, -18f, 0f);
            roomSpidey.armL.localEulerAngles = new Vector3(-56f, 22f, 0f);
            roomSpidey.head.localEulerAngles = new Vector3(24f, 0f, 0f);
            roomSpidey.root.SetActive(true);

            // Large glowing smartphone held in front of Fat Spider-Man
            phonePivot = new GameObject("SmartphonePivot").transform;
            phonePivot.SetParent(root.transform, false);
            phonePivot.localPosition = new Vector3(0f, 1.24f, 0.62f);
            phonePivot.localEulerAngles = new Vector3(-18f, 180f, 0f);
            phonePivot.localScale = Vector3.one * 2.15f;

            Material bodyM = ProceduralMaterials.Solid(0x14161e, 0.35f, 0.65f);
            Material screenM = ProceduralMaterials.Unlit(0x52a8ff, 1.6f);
            ProceduralMeshes.AttachCharParts(phonePivot, null, null, null, null, null,
                "jjk_prop_phone", new Dictionary<string, Material> {
                    { "body", bodyM }, { "screen", screenM }
                }, fallbackMat: bodyM);

            GameObject lGo = new GameObject("RoomWarmLight");
            lGo.transform.SetParent(root.transform, false);
            lGo.transform.localPosition = new Vector3(1.8f, 3.2f, 2.8f);
            roomLight = lGo.AddComponent<Light>();
            roomLight.type = LightType.Point;
            roomLight.color = new Color(1.0f, 0.90f, 0.78f);
            roomLight.range = 16f;
            roomLight.intensity = 2.2f;
            roomLight.shadows = LightShadows.None;

            root.SetActive(false);
            return root;
        }

        public static GameObject CreateRestaurant67Env(Font uiFont)
        {
            GameObject root = new GameObject("Restaurant67Env");

            Material wallM = ProceduralMaterials.Solid(0xf2dec0, 0.88f, 0f, 0xffe4b8, 0.16f);
            Material trimM = ProceduralMaterials.Solid(0xc42028, 0.64f, 0.14f, 0xe82e36, 0.18f);
            Material tableM = ProceduralMaterials.Solid(0x523422, 0.82f, 0.06f);
            Material clothM = ProceduralMaterials.Solid(0xfaf0e2, 0.90f, 0f);
            Material foodM = ProceduralMaterials.Solid(0xe89c2e, 0.76f, 0.08f, 0xf2b444, 0.12f);
            Material signM = ProceduralMaterials.Solid(0x8c1218, 0.42f, 0.35f, 0xffd044, 0.25f);

            ProceduralMeshes.AttachCharParts(root.transform, null, null, null, null, null,
                "jjk_restaurant_67", new Dictionary<string, Material> {
                    { "wall", wallM }, { "trim", trimM }, { "table", tableM },
                    { "cloth", clothM }, { "food", foodM }, { "sign", signM }
                }, fallbackMat: wallM);

            // Checkered diner floor disc cleanly above ruin floor
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Object.Destroy(floor.GetComponent<Collider>());
            floor.transform.SetParent(root.transform, false);
            floor.transform.localPosition = new Vector3(0f, 0.24f, 0f);
            floor.transform.localScale = new Vector3(58f, 0.04f, 58f);
            Material fm = ProceduralMaterials.Textured("diner_floor_67", MarvelTextures.CheckeredDinerFloor(), 0xffffff, 0.82f, 0.04f, false, 0f);
            fm.mainTextureScale = new Vector2(12f, 12f);
            floor.GetComponent<Renderer>().sharedMaterial = fm;
            floor.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            // Prominent World-Space Signboard reading "67 餐厅" facing inward!
            GameObject signCanvasGo = new GameObject("Sign67Canvas");
            signCanvasGo.transform.SetParent(root.transform, false);
            signCanvasGo.transform.localPosition = new Vector3(0f, 5.4f, 22.5f);
            signCanvasGo.transform.localRotation = Quaternion.identity;
            Canvas sc = signCanvasGo.AddComponent<Canvas>();
            sc.renderMode = RenderMode.WorldSpace;
            RectTransform srt = signCanvasGo.GetComponent<RectTransform>();
            srt.sizeDelta = new Vector2(560f, 150f);
            srt.localScale = Vector3.one * 0.020f;

            GameObject bgGo = new GameObject("SignBg");
            bgGo.transform.SetParent(signCanvasGo.transform, false);
            Image bgImg = bgGo.AddComponent<Image>();
            bgImg.color = new Color(0.58f, 0.06f, 0.08f, 0.98f);
            Outline bgOl = bgGo.AddComponent<Outline>();
            bgOl.effectColor = new Color(1f, 0.84f, 0.26f, 1f);
            bgOl.effectDistance = new Vector2(8f, -8f);
            RectTransform brt = bgGo.GetComponent<RectTransform>();
            brt.anchorMin = Vector2.zero; brt.anchorMax = Vector2.one;
            brt.offsetMin = Vector2.zero; brt.offsetMax = Vector2.zero;

            GameObject lblGo = new GameObject("SignLbl");
            lblGo.transform.SetParent(signCanvasGo.transform, false);
            Text txt = lblGo.AddComponent<Text>();
            txt.font = uiFont != null ? uiFont : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            txt.text = "★ 67 餐厅 ★";
            txt.fontSize = 86;
            txt.fontStyle = FontStyle.Bold;
            txt.color = new Color(1f, 0.90f, 0.34f);
            txt.alignment = TextAnchor.MiddleCenter;
            Outline ol = lblGo.AddComponent<Outline>();
            ol.effectColor = new Color(0.24f, 0.02f, 0.04f, 1f);
            ol.effectDistance = new Vector2(3f, -3f);
            RectTransform lrt = txt.GetComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero; lrt.anchorMax = Vector2.one;
            lrt.offsetMin = Vector2.zero; lrt.offsetMax = Vector2.zero;

            // Second signboard on opposite side facing inward (+Z)
            GameObject sign2 = Object.Instantiate(signCanvasGo, root.transform);
            sign2.transform.localPosition = new Vector3(0f, 5.4f, -22.5f);
            sign2.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);

            // Warm cozy diner point lights
            for (int i = 0; i < 4; i++)
            {
                float a = (i / 4f) * Mathf.PI * 2f + 0.78f;
                GameObject lp = new GameObject("DinerLamp_" + i);
                lp.transform.SetParent(root.transform, false);
                lp.transform.localPosition = new Vector3(Mathf.Cos(a) * 14f, 8.5f, Mathf.Sin(a) * 14f);
                Light pl = lp.AddComponent<Light>();
                pl.type = LightType.Point;
                pl.color = new Color(1.0f, 0.88f, 0.62f);
                pl.range = 32f;
                pl.intensity = 1.6f;
                pl.shadows = LightShadows.None;
            }

            root.SetActive(false);
            return root;
        }

        public static GameObject CreatePoopFaceSplatter()
        {
            GameObject root = new GameObject("PoopFaceSplatter");
            Material gooM = ProceduralMaterials.Solid(0x8c6d14, 0.28f, 0.08f, 0x56460a, 0.14f);
            Vector3[] blobs = {
                new Vector3(0f, 0f, 0.19f),
                new Vector3(-0.11f, 0.07f, 0.17f),
                new Vector3(0.11f, -0.06f, 0.18f),
                new Vector3(0.03f, 0.12f, 0.15f),
                new Vector3(-0.07f, -0.12f, 0.16f),
            };
            float[] scales = { 0.30f, 0.19f, 0.20f, 0.17f, 0.18f };
            for (int i = 0; i < blobs.Length; i++)
            {
                GameObject b = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                Object.Destroy(b.GetComponent<Collider>());
                b.transform.SetParent(root.transform, false);
                b.transform.localPosition = blobs[i];
                b.transform.localScale = Vector3.one * scales[i];
                b.GetComponent<Renderer>().sharedMaterial = gooM;
                b.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            root.SetActive(false);
            return root;
        }

        public static GameObject CreateWebWrapOverlay()
        {
            GameObject root = new GameObject("WebWrapOverlay");
            Material webM = ProceduralMaterials.Unlit(0xfafcff, 1.35f);
            for (int i = 0; i < 6; i++)
            {
                GameObject band = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                Object.Destroy(band.GetComponent<Collider>());
                band.transform.SetParent(root.transform, false);
                band.transform.localPosition = new Vector3(0f, 0.55f + i * 0.22f, 0f);
                band.transform.localEulerAngles = new Vector3((i % 2 == 0 ? 12f : -14f), i * 28f, (i % 3 - 1) * 18f);
                band.transform.localScale = new Vector3(1.18f, 0.032f, 1.18f);
                band.GetComponent<Renderer>().sharedMaterial = webM;
                band.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            root.SetActive(false);
            return root;
        }

        public static GameObject CreateCryTearsEffect()
        {
            GameObject root = new GameObject("SukunaCryTears");
            Material tearM = ProceduralMaterials.Unlit(0x52c8ff, 2.0f);
            for (int s = -1; s <= 1; s += 2)
            {
                GameObject stream = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                Object.Destroy(stream.GetComponent<Collider>());
                stream.transform.SetParent(root.transform, false);
                stream.transform.localPosition = new Vector3(s * 0.28f, 0.42f, 0.56f);
                stream.transform.localEulerAngles = new Vector3(26f, 0f, s * 18f);
                stream.transform.localScale = new Vector3(0.10f, 0.52f, 0.08f);
                stream.GetComponent<Renderer>().sharedMaterial = tearM;
                stream.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            root.SetActive(false);
            return root;
        }
    }
}
