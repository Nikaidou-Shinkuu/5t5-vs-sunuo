// Native GPU ParticleSystem + custom HLSL shader VFX manager for Shinjuku Showdown
// (GPU burst & ambient particle pools, pooled SlashArcs and ShockRings with static Shader caching).
using System.Collections.Generic;
using UnityEngine;

namespace WarGod.Runtime
{
    public class VfxManager : MonoBehaviour
    {
        private const int MAX_FX_POOL = 48;

        private class FxItem
        {
            public GameObject go;
            public Material mat;
            public float t, dur, targetScale;
            public string kind;
        }

        private ParticleSystem _burstPS;
        private ParticleSystem _ambientPS;
        private float _particleCountScale = 1f;
        private readonly List<FxItem> _fx = new List<FxItem>();
        private readonly Stack<FxItem> _arcPool = new Stack<FxItem>();
        private readonly Stack<FxItem> _ringPool = new Stack<FxItem>();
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
            Shader pSh = ProceduralMaterials.GetShader("Legacy Shaders/Particles/Additive");
            if (pSh == null) pSh = ProceduralMaterials.GetShader("Particles/Additive");
            if (pSh == null) pSh = ProceduralMaterials.GetShader("Sprites/Default");
            Material pMat = new Material(pSh != null ? pSh : ProceduralMaterials.GetShader("Unlit/Color"));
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

        private void ReleaseFx(FxItem f)
        {
            if (f == null) return;
            Stack<FxItem> pool = f.kind == "arc" ? _arcPool : _ringPool;
            if (f.go != null && f.mat != null && pool.Count < MAX_FX_POOL)
            {
                f.go.SetActive(false);
                pool.Push(f);
            }
            else
            {
                if (f.go != null) Destroy(f.go);
                if (f.mat != null) Destroy(f.mat);
            }
        }

        private FxItem AcquireFx(string kind, string shaderResourcePath)
        {
            Stack<FxItem> pool = kind == "arc" ? _arcPool : _ringPool;
            while (pool.Count > 0)
            {
                FxItem cached = pool.Pop();
                if (cached != null && cached.go != null && cached.mat != null)
                {
                    cached.t = 0f;
                    cached.go.SetActive(true);
                    return cached;
                }
            }
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(transform, false);
            Material m = ProceduralMaterials.FromShader(shaderResourcePath);
            go.GetComponent<Renderer>().sharedMaterial = m;
            return new FxItem { go = go, mat = m, kind = kind };
        }

        public void ClearDynamicViews()
        {
            for (int i = 0; i < _fx.Count; i++) ReleaseFx(_fx[i]);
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

        public void SetQualityTier(string qid)
        {
            int burstMax = 3200;
            int ambMax = 450;
            float ambRate = 75f;
            if (qid == "low")
            {
                _particleCountScale = 0.45f;
                burstMax = 1200;
                ambMax = 160;
                ambRate = 28f;
            }
            else if (qid == "med")
            {
                _particleCountScale = 0.75f;
                burstMax = 2200;
                ambMax = 300;
                ambRate = 52f;
            }
            else if (qid == "ultra")
            {
                _particleCountScale = 1.25f;
                burstMax = 4200;
                ambMax = 600;
                ambRate = 96f;
            }
            else
            {
                _particleCountScale = 1.0f;
            }

            if (_burstPS != null)
            {
                var bm = _burstPS.main;
                bm.maxParticles = burstMax;
            }
            if (_ambientPS != null)
            {
                var am = _ambientPS.main;
                am.maxParticles = ambMax;
                var aem = _ambientPS.emission;
                aem.rateOverTime = ambRate;
            }
        }

        public void EmitBurst(Vector3 pos, int hexColor, int count, float speed, float sizeScale = 1f)
        {
            if (_burstPS == null || count <= 0) return;
            int emitCount = Mathf.Max(1, Mathf.RoundToInt(count * _particleCountScale));
            var ep = new ParticleSystem.EmitParams
            {
                position = pos,
                startColor = ProceduralMaterials.HexColor(hexColor),
                startSize = UnityEngine.Random.Range(0.18f, 0.42f) * sizeScale,
                startLifetime = UnityEngine.Random.Range(0.28f, 0.62f),
            };
            for (int i = 0; i < emitCount; i++)
            {
                ep.velocity = UnityEngine.Random.onUnitSphere * UnityEngine.Random.Range(speed * 0.4f, speed);
                ep.velocity += Vector3.up * speed * 0.35f;
                _burstPS.Emit(ep, 1);
            }
        }

        public void SpawnSlashArc(Vector3 pos, float yawRad, float radius, int colorHex, int coreHex, float dur = 0.28f)
        {
            FxItem item = AcquireFx("arc", "Shaders/WarGodSlashArc");
            item.go.transform.position = pos;
            item.go.transform.rotation = Quaternion.Euler(90f, yawRad * Mathf.Rad2Deg - 90f, 0f);
            item.go.transform.localScale = Vector3.one * radius * 2f;
            if (item.mat.HasProperty("_Color")) item.mat.SetColor("_Color", ProceduralMaterials.HexColor(colorHex));
            if (item.mat.HasProperty("_CoreColor")) item.mat.SetColor("_CoreColor", ProceduralMaterials.HexColor(coreHex));
            if (item.mat.HasProperty("_Progress")) item.mat.SetFloat("_Progress", 0f);
            item.t = 0f;
            item.dur = dur;
            item.targetScale = radius * 2.5f;
            _fx.Add(item);
        }

        public void SpawnShockRing(Vector3 pos, float targetR, int colorHex, float dur = 0.48f, int innerHex = 0xfff5d8)
        {
            FxItem item = AcquireFx("ring", "Shaders/WarGodShockRing");
            item.go.transform.position = pos;
            item.go.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            item.go.transform.localScale = Vector3.one * 0.5f;
            if (item.mat.HasProperty("_Color")) item.mat.SetColor("_Color", ProceduralMaterials.HexColor(colorHex));
            if (item.mat.HasProperty("_InnerColor")) item.mat.SetColor("_InnerColor", ProceduralMaterials.HexColor(innerHex));
            if (item.mat.HasProperty("_Progress")) item.mat.SetFloat("_Progress", 0f);
            item.t = 0f;
            item.dur = dur;
            item.targetScale = targetR * 2f;
            _fx.Add(item);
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
                    ReleaseFx(f);
                    _fx.RemoveAt(i);
                }
            }
        }
    }
}
