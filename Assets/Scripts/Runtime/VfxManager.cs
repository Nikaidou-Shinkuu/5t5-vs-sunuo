// Native GPU ParticleSystem + custom HLSL shader VFX manager for Shinjuku Showdown
// (GPU burst & ambient particle pools, SlashArcs, and ShockRings — stripped of unreferenced legacy WarGod/Yharnam sync methods).
using System.Collections.Generic;
using UnityEngine;

namespace WarGod.Runtime
{
    public class VfxManager : MonoBehaviour
    {
        private class FxItem
        {
            public GameObject go;
            public Material mat;
            public float t, dur, targetScale;
            public string kind;
        }

        private ParticleSystem _burstPS;
        private ParticleSystem _ambientPS;
        private readonly List<FxItem> _fx = new List<FxItem>();
        private GameObject _lockReticle;

        public void Init()
        {
            GameObject bp = new GameObject("GpuBurstParticles");
            bp.transform.SetParent(transform, false);
            _burstPS = bp.AddComponent<ParticleSystem>();
            var main = _burstPS.main;
            main.loop = false;
            main.playOnAwake = false;
            main.maxParticles = 3200;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = 0.55f;
            var em = _burstPS.emission; em.enabled = false;
            var ren = bp.GetComponent<ParticleSystemRenderer>();
            Shader pSh = Shader.Find("Legacy Shaders/Particles/Additive");
            if (pSh == null) pSh = Shader.Find("Particles/Additive");
            if (pSh == null) pSh = Shader.Find("Sprites/Default");
            Material pMat = new Material(pSh != null ? pSh : Shader.Find("Unlit/Color"));
            if (pMat.HasProperty("_TintColor")) pMat.SetColor("_TintColor", new Color(1f, 1f, 1f, 0.85f));
            if (pMat.HasProperty("_Color")) pMat.SetColor("_Color", Color.white);
            ren.material = pMat;

            GameObject ap = new GameObject("GpuAmbientParticles");
            ap.transform.SetParent(transform, false);
            _ambientPS = ap.AddComponent<ParticleSystem>();
            var am = _ambientPS.main;
            am.loop = true; am.playOnAwake = true; am.maxParticles = 450;
            am.startLifetime = 4.5f; am.startSpeed = 0.7f; am.startSize = 0.14f;
            am.simulationSpace = ParticleSystemSimulationSpace.World;
            am.startColor = new Color(1f, 0.72f, 0.45f, 0.55f);
            var aem = _ambientPS.emission; aem.rateOverTime = 75f;
            var ash = _ambientPS.shape; ash.shapeType = ParticleSystemShapeType.Box; ash.scale = new Vector3(36f, 10f, 36f);
            ap.GetComponent<ParticleSystemRenderer>().material = pMat;

            _lockReticle = GameObject.CreatePrimitive(PrimitiveType.Quad);
            _lockReticle.name = "LockReticle";
            Destroy(_lockReticle.GetComponent<Collider>());
            _lockReticle.transform.SetParent(transform, false);
            Material lm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
            lm.SetColor("_Color", new Color(1f, 0.82f, 0.25f));
            lm.SetColor("_InnerColor", new Color(1f, 0.26f, 0.35f));
            _lockReticle.GetComponent<Renderer>().material = lm;
            _lockReticle.SetActive(false);
        }

        public void ClearDynamicViews()
        {
            for (int i = 0; i < _fx.Count; i++)
            {
                if (_fx[i].go != null) Destroy(_fx[i].go);
                if (_fx[i].mat != null) Destroy(_fx[i].mat);
            }
            _fx.Clear();

            if (_burstPS != null) _burstPS.Clear();
            if (_lockReticle != null) _lockReticle.SetActive(false);
        }

        public void SetAmbientPosition(Vector3 pos, string ambType)
        {
            if (_ambientPS == null) return;
            _ambientPS.transform.position = pos + Vector3.up * 3f;
            var m = _ambientPS.main;
            if (ambType == "spore") m.startColor = new Color(0.55f, 0.96f, 0.35f, 0.55f);
            else if (ambType == "mist") m.startColor = new Color(0.75f, 0.86f, 1f, 0.45f);
            else m.startColor = new Color(1f, 0.68f, 0.38f, 0.55f);
        }

        public void EmitBurst(Vector3 pos, int hexColor, int count, float speed, float sizeScale = 1f)
        {
            if (_burstPS == null || count <= 0) return;
            var ep = new ParticleSystem.EmitParams
            {
                position = pos,
                startColor = ProceduralMaterials.HexColor(hexColor),
                startSize = UnityEngine.Random.Range(0.18f, 0.42f) * sizeScale,
                startLifetime = UnityEngine.Random.Range(0.28f, 0.62f),
            };
            for (int i = 0; i < count; i++)
            {
                ep.velocity = UnityEngine.Random.onUnitSphere * UnityEngine.Random.Range(speed * 0.4f, speed);
                ep.velocity += Vector3.up * speed * 0.35f;
                _burstPS.Emit(ep, 1);
            }
        }

        public void SpawnSlashArc(Vector3 pos, float yawRad, float radius, int colorHex, int coreHex, float dur = 0.28f)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(transform, false);
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(90f, yawRad * Mathf.Rad2Deg - 90f, 0f);
            go.transform.localScale = Vector3.one * radius * 2f;
            Material m = ProceduralMaterials.FromShader("Shaders/WarGodSlashArc");
            if (m.HasProperty("_Color")) m.SetColor("_Color", ProceduralMaterials.HexColor(colorHex));
            if (m.HasProperty("_CoreColor")) m.SetColor("_CoreColor", ProceduralMaterials.HexColor(coreHex));
            go.GetComponent<Renderer>().sharedMaterial = m;
            _fx.Add(new FxItem { go = go, mat = m, dur = dur, targetScale = radius * 2.5f, kind = "arc" });
        }

        public void SpawnShockRing(Vector3 pos, float targetR, int colorHex, float dur = 0.48f, int innerHex = 0xfff5d8)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(transform, false);
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            go.transform.localScale = Vector3.one * 0.5f;
            Material m = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
            if (m.HasProperty("_Color")) m.SetColor("_Color", ProceduralMaterials.HexColor(colorHex));
            if (m.HasProperty("_InnerColor")) m.SetColor("_InnerColor", ProceduralMaterials.HexColor(innerHex));
            go.GetComponent<Renderer>().sharedMaterial = m;
            _fx.Add(new FxItem { go = go, mat = m, dur = dur, targetScale = targetR * 2f, kind = "ring" });
        }

        public void Tick(float dt)
        {
            for (int i = _fx.Count - 1; i >= 0; i--)
            {
                FxItem f = _fx[i];
                f.t += dt;
                float k = Mathf.Clamp01(f.t / Mathf.Max(0.05f, f.dur));
                if (f.mat != null && f.mat.HasProperty("_Progress")) f.mat.SetFloat("_Progress", k);
                if (f.kind == "ring") f.go.transform.localScale = Vector3.one * Mathf.Lerp(0.5f, f.targetScale, k);
                if (f.t >= f.dur)
                {
                    if (f.go != null) Destroy(f.go);
                    if (f.mat != null) Destroy(f.mat);
                    _fx.RemoveAt(i);
                }
            }
        }
    }
}
