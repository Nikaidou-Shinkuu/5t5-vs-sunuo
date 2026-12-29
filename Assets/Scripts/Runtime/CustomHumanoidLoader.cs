// Plug-and-play external Humanoid / rigged FBX hot-swap loader.
// Drop any Unity Humanoid or standard-bone FBX/Prefab into Assets/Resources/CustomModels/<charId>.fbx
// and this loader automatically swaps the character visual, binds bones to ShinjukuCharRig,
// and upgrades opaque materials to WarGod/AnimeToon!
using System;
using UnityEngine;

namespace WarGod.Runtime
{
    public static class CustomHumanoidLoader
    {
        public static bool TryApplyCustomModel(ShinjukuCharRig rig, string customId, float targetHeight = 1.78f)
        {
            if (rig == null || rig.root == null || string.IsNullOrEmpty(customId)) return false;

            GameObject prefab = Resources.Load<GameObject>("CustomModels/" + customId);
            if (prefab == null) return false;

            // Hide default procedural character meshes while keeping VFX, aura rings, and weapon hooks intact
            if (rig.body != null)
            {
                Renderer[] oldRens = rig.body.GetComponentsInChildren<Renderer>(true);
                for (int i = 0; i < oldRens.Length; i++)
                {
                    if (oldRens[i] != null) oldRens[i].enabled = false;
                }
            }

            GameObject inst = UnityEngine.Object.Instantiate(prefab, rig.root.transform, false);
            inst.name = "CustomModel_" + customId;
            inst.transform.localPosition = Vector3.zero;
            inst.transform.localRotation = Quaternion.identity;
            inst.transform.localScale = Vector3.one;

            NormalizeHeightAndGround(inst, targetHeight);
            UpgradeMaterialsToAnimeToon(inst, rig);
            BindBonesToRig(inst, rig);

            rig.isCustomHumanoid = true;
            return true;
        }

        private static void NormalizeHeightAndGround(GameObject inst, float targetHeight)
        {
            Renderer[] rens = inst.GetComponentsInChildren<Renderer>(true);
            if (rens == null || rens.Length == 0) return;

            Bounds b = rens[0].bounds;
            for (int i = 1; i < rens.Length; i++)
            {
                if (rens[i] != null) b.Encapsulate(rens[i].bounds);
            }

            float curH = b.size.y;
            if (curH > 0.08f && targetHeight > 0.1f)
            {
                float s = targetHeight / curH;
                inst.transform.localScale = Vector3.one * s;
            }

            // Recompute after scaling to plant feet cleanly at local y = 0
            rens = inst.GetComponentsInChildren<Renderer>(true);
            b = rens[0].bounds;
            for (int i = 1; i < rens.Length; i++)
            {
                if (rens[i] != null) b.Encapsulate(rens[i].bounds);
            }
            float minYLocal = b.min.y - inst.transform.parent.position.y;
            inst.transform.localPosition = new Vector3(0f, -minYLocal, 0f);
        }

        private static void UpgradeMaterialsToAnimeToon(GameObject inst, ShinjukuCharRig rig)
        {
            Shader toon = ProceduralMaterials.ToonShader;
            if (toon == null) return;

            Renderer[] rens = inst.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < rens.Length; i++)
            {
                Renderer r = rens[i];
                if (r == null) continue;
                Material[] mats = r.sharedMaterials;
                if (mats == null || mats.Length == 0) continue;

                bool changed = false;
                Material[] newMats = new Material[mats.Length];
                for (int m = 0; m < mats.Length; m++)
                {
                    Material src = mats[m];
                    if (src == null)
                    {
                        newMats[m] = null;
                        continue;
                    }
                    // Keep transparent / custom shaders untouched; upgrade Standard/Unlit opaque mats to AnimeToon
                    string shName = src.shader != null ? src.shader.name : "";
                    if (shName == "WarGod/AnimeToon" || src.renderQueue >= 2900)
                    {
                        newMats[m] = src;
                        continue;
                    }

                    Material nm = new Material(toon);
                    Color baseCol = src.HasProperty("_Color") ? src.GetColor("_Color") : Color.white;
                    nm.SetColor("_Color", baseCol);
                    if (src.HasProperty("_MainTex"))
                    {
                        Texture tex = src.GetTexture("_MainTex");
                        if (tex != null) nm.SetTexture("_MainTex", tex);
                    }
                    bool likelyFace = src.name.IndexOf("face", StringComparison.OrdinalIgnoreCase) >= 0
                                      || src.name.IndexOf("eye", StringComparison.OrdinalIgnoreCase) >= 0;
                    nm.SetColor("_ShadowColor", likelyFace ? new Color(0.86f, 0.72f, 0.70f, 1f) : new Color(0.72f, 0.68f, 0.82f, 1f));
                    nm.SetFloat("_FaceMode", likelyFace ? 0.85f : 0f);
                    nm.SetFloat("_OutlineWidth", likelyFace ? 0f : 1.55f);
                    nm.SetFloat("_VertexAO", 0.55f);
                    if (src.HasProperty("_EmissionColor"))
                        nm.SetColor("_EmissionColor", src.GetColor("_EmissionColor"));

                    newMats[m] = nm;
                    rig.dynamicMats.Add(nm);
                    changed = true;
                }
                if (changed) r.sharedMaterials = newMats;
            }
        }

        private static void BindBonesToRig(GameObject inst, ShinjukuCharRig rig)
        {
            Animator anim = inst.GetComponentInChildren<Animator>(true);
            rig.customAnimator = anim;

            Transform hips = null, head = null;
            Transform armL = null, forearmL = null, armR = null, forearmR = null;
            Transform legL = null, shinL = null, legR = null, shinR = null;

            if (anim != null && anim.isHuman)
            {
                hips = anim.GetBoneTransform(HumanBodyBones.Hips);
                head = anim.GetBoneTransform(HumanBodyBones.Head);
                armL = anim.GetBoneTransform(HumanBodyBones.LeftUpperArm);
                forearmL = anim.GetBoneTransform(HumanBodyBones.LeftLowerArm);
                armR = anim.GetBoneTransform(HumanBodyBones.RightUpperArm);
                forearmR = anim.GetBoneTransform(HumanBodyBones.RightLowerArm);
                legL = anim.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
                shinL = anim.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
                legR = anim.GetBoneTransform(HumanBodyBones.RightUpperLeg);
                shinR = anim.GetBoneTransform(HumanBodyBones.RightLowerLeg);
            }
            else
            {
                Transform[] all = inst.GetComponentsInChildren<Transform>(true);
                hips = FindBone(all, "hips", "pelvis", "root");
                head = FindBone(all, "head");
                armL = FindBone(all, "leftupperarm", "leftarm", "upperarm_l", "arm_l");
                forearmL = FindBone(all, "leftlowerarm", "leftforearm", "forearm_l", "lowerarm_l");
                armR = FindBone(all, "rightupperarm", "rightarm", "upperarm_r", "arm_r");
                forearmR = FindBone(all, "rightlowerarm", "rightforearm", "forearm_r", "lowerarm_r");
                legL = FindBone(all, "leftupperleg", "leftupleg", "thigh_l", "upperleg_l");
                shinL = FindBone(all, "leftlowerleg", "leftleg", "shin_l", "calf_l");
                legR = FindBone(all, "rightupperleg", "rightupleg", "thigh_r", "upperleg_r");
                shinR = FindBone(all, "rightlowerleg", "rightleg", "shin_r", "calf_r");
            }

            // If user dropped a rigged model without a custom AnimatorController, disable Animator so combat poses drive bones
            if (anim != null && anim.runtimeAnimatorController == null)
                anim.enabled = false;

            if (hips != null) rig.body = hips;
            if (head != null) rig.head = head;
            if (armL != null) rig.armL = armL;
            if (forearmL != null) rig.forearmL = forearmL;
            if (armR != null) rig.armR = armR;
            if (forearmR != null) rig.forearmR = forearmR;
            if (legL != null) rig.legL = legL;
            if (shinL != null) rig.shinL = shinL;
            if (legR != null) rig.legR = legR;
            if (shinR != null) rig.shinR = shinR;
        }

        private static Transform FindBone(Transform[] all, params string[] keywords)
        {
            for (int k = 0; k < keywords.Length; k++)
            {
                string kw = keywords[k];
                for (int i = 0; i < all.Length; i++)
                {
                    if (all[i] == null) continue;
                    string n = all[i].name.ToLowerInvariant().Replace("mixamorig:", "").Replace(".", "").Replace(" ", "");
                    if (n == kw || n.EndsWith("_" + kw) || n.Contains(kw))
                        return all[i];
                }
            }
            return null;
        }
    }
}
