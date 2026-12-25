// Native GPU ParticleSystem + custom HLSL shader VFX manager (长沙火, 黄河水, 水火蒸腾,
// SlashArcs, ShockRings, Lock-On reticle, Parry/Riposte bursts, Blood Moon Purification fireworks,
// and refined Enemy VFX: occult/elemental charge telegraphs, parry glint flare, enemy slash arcs,
// Boss/Elite ground rune auras, multi-part projectiles with trails/impacts, and multi-stage hazards).
using System;
using System.Collections.Generic;
using UnityEngine;
using WarGod.Core;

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

        private class EnemyFxState
        {
            public string lastState = "";
            public GameObject teleGo, flareGo, auraGo, parryHaloGo;
            public Material teleMat, flareMat, auraMat, parryMat;
            public float statusAcc;
            public bool wasBoss, wasElite;
            public float lastH, lastR;
        }

        private class ProjFxState
        {
            public GameObject root;
            public Transform spinA, spinB;
            public readonly List<Material> mats = new List<Material>();
            public float trailAcc;
            public Vector3 lastPos;
            public string type, owner;
            public bool ignite;
        }

        private class HazardFxState
        {
            public GameObject root, runeGo, spireGo;
            public Material runeMat;
            public readonly List<Material> mats = new List<Material>();
            public bool wasActive;
            public string type;
            public float radius;
        }

        private class BoltItem
        {
            public GameObject go;
            public LineRenderer lr;
            public Material mat;
            public float t, dur;
        }

        private class PickupFxState
        {
            public GameObject root, body, halo;
            public readonly List<Material> mats = new List<Material>();
            public Vector3 lastPos;
        }

        private class EchoFxState
        {
            public GameObject root, rune;
            public Material runeMat, bodyMat;
            public Vector3 lastPos;
        }

        private class EventFxState
        {
            public GameObject root, crystal, rune;
            public Material runeMat;
            public readonly List<Material> mats = new List<Material>();
        }

        private ParticleSystem _burstPS;
        private ParticleSystem _ambientPS;
        private readonly List<FxItem> _fx = new List<FxItem>();
        private readonly List<BoltItem> _bolts = new List<BoltItem>();
        private GameObject _lockReticle;
        private readonly Dictionary<int, HazardFxState> _hazardViews = new Dictionary<int, HazardFxState>();
        private readonly Dictionary<int, EnemyFxState> _enemyViews = new Dictionary<int, EnemyFxState>();
        private readonly Dictionary<int, ProjFxState> _projViews = new Dictionary<int, ProjFxState>();
        private readonly Dictionary<int, PickupFxState> _pickupViews = new Dictionary<int, PickupFxState>();
        private readonly Dictionary<int, EchoFxState> _echoViews = new Dictionary<int, EchoFxState>();
        private readonly Dictionary<int, EventFxState> _eventViews = new Dictionary<int, EventFxState>();

        public void Init()
        {
            // GPU Burst Particle Pool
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

            // Ambient drift particles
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

            // 3D Target Lock-On Reticle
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

            for (int i = 0; i < _bolts.Count; i++)
            {
                if (_bolts[i].go != null) Destroy(_bolts[i].go);
                if (_bolts[i].mat != null) Destroy(_bolts[i].mat);
            }
            _bolts.Clear();

            foreach (var kv in _hazardViews) DisposeHazard(kv.Value);
            _hazardViews.Clear();

            foreach (var kv in _enemyViews) DisposeEnemyFx(kv.Value);
            _enemyViews.Clear();

            foreach (var kv in _projViews) DisposeProjFx(kv.Value);
            _projViews.Clear();

            foreach (var kv in _pickupViews) DisposePickupFx(kv.Value);
            _pickupViews.Clear();

            foreach (var kv in _echoViews) DisposeEchoFx(kv.Value);
            _echoViews.Clear();

            foreach (var kv in _eventViews) DisposeEventFx(kv.Value);
            _eventViews.Clear();

            if (_burstPS != null) _burstPS.Clear();
            if (_lockReticle != null) _lockReticle.SetActive(false);
        }

        private static void DisposeEnemyFx(EnemyFxState st)
        {
            if (st == null) return;
            if (st.teleGo != null) Destroy(st.teleGo);
            if (st.flareGo != null) Destroy(st.flareGo);
            if (st.auraGo != null) Destroy(st.auraGo);
            if (st.parryHaloGo != null) Destroy(st.parryHaloGo);
            if (st.teleMat != null) Destroy(st.teleMat);
            if (st.flareMat != null) Destroy(st.flareMat);
            if (st.auraMat != null) Destroy(st.auraMat);
            if (st.parryMat != null) Destroy(st.parryMat);
        }

        private static void DisposeProjFx(ProjFxState st)
        {
            if (st == null) return;
            if (st.root != null) Destroy(st.root);
            for (int i = 0; i < st.mats.Count; i++)
                if (st.mats[i] != null) Destroy(st.mats[i]);
            st.mats.Clear();
        }

        private static void DisposeHazard(HazardFxState st)
        {
            if (st == null) return;
            if (st.root != null) Destroy(st.root);
            if (st.runeMat != null) Destroy(st.runeMat);
            for (int i = 0; i < st.mats.Count; i++)
                if (st.mats[i] != null) Destroy(st.mats[i]);
            st.mats.Clear();
        }

        private static void DisposePickupFx(PickupFxState st)
        {
            if (st == null) return;
            if (st.root != null) Destroy(st.root);
            for (int i = 0; i < st.mats.Count; i++)
                if (st.mats[i] != null) Destroy(st.mats[i]);
            st.mats.Clear();
        }

        private static void DisposeEchoFx(EchoFxState st)
        {
            if (st == null) return;
            if (st.root != null) Destroy(st.root);
            if (st.runeMat != null) Destroy(st.runeMat);
            if (st.bodyMat != null) Destroy(st.bodyMat);
        }

        private static void DisposeEventFx(EventFxState st)
        {
            if (st == null) return;
            if (st.root != null) Destroy(st.root);
            if (st.runeMat != null) Destroy(st.runeMat);
            for (int i = 0; i < st.mats.Count; i++)
                if (st.mats[i] != null) Destroy(st.mats[i]);
            st.mats.Clear();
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

        private void EmitDirectionalSparks(Vector3 pos, Vector3 dir, int hexColor, int count, float speed, float sizeScale = 0.85f)
        {
            if (_burstPS == null || count <= 0) return;
            Vector3 nd = dir.sqrMagnitude > 0.001f ? dir.normalized : Vector3.forward;
            var ep = new ParticleSystem.EmitParams
            {
                position = pos,
                startColor = ProceduralMaterials.HexColor(hexColor),
                startSize = UnityEngine.Random.Range(0.14f, 0.30f) * sizeScale,
                startLifetime = UnityEngine.Random.Range(0.18f, 0.42f),
            };
            for (int i = 0; i < count; i++)
            {
                Vector3 v = nd * UnityEngine.Random.Range(speed * 0.5f, speed) + UnityEngine.Random.onUnitSphere * (speed * 0.42f);
                ep.velocity = v;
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

        public void HandleEvents(List<CombatEvent> events, float qualityMult)
        {
            if (events == null) return;
            for (int i = 0; i < events.Count; i++)
            {
                CombatEvent ev = events[i];
                Vector3 pos = new Vector3(ev.x, ev.y, ev.z);
                if (ev.type == "hit") EmitBurst(pos, ev.crit ? 0xffd040 : 0xffe8c0, Mathf.Max(3, Mathf.RoundToInt((ev.crit ? 12 : 6) * qualityMult)), 6f);
                else if (ev.type == "dog_slash") { SpawnSlashArc(pos + Vector3.up * 0.7f, ev.yaw, ev.isAlpha ? 2.6f : 1.55f, ev.isAlpha ? 0xffaa28 : 0x60e4ff, 0xfff8e0); EmitBurst(pos + Vector3.up * 0.8f, ev.isAlpha ? 0xffc040 : 0x80ecff, Mathf.RoundToInt(8 * qualityMult), 5.5f); }
                else if (ev.type == "changsha_fire") { SpawnShockRing(pos + Vector3.up * 0.15f, ev.radius > 0 ? ev.radius : 4.2f, 0xff5a18, 0.55f); EmitBurst(pos + Vector3.up * 1.2f, 0xff8028, Mathf.RoundToInt(22 * qualityMult), 9f); }
                else if (ev.type == "yellow_river") { SpawnShockRing(pos + Vector3.up * 0.15f, 3.6f, 0x40c8ff, 0.48f); EmitBurst(pos + Vector3.up * 1f, 0x80e8ff, Mathf.RoundToInt(18 * qualityMult), 8f); }
                else if (ev.type == "steam_burst") { SpawnShockRing(pos + Vector3.up * 0.25f, ev.radius > 0 ? ev.radius : 5.2f, 0xfff0d0, 0.65f); EmitBurst(pos + Vector3.up * 1.6f, 0xffffff, Mathf.RoundToInt(24 * qualityMult), 10f); }
                else if (ev.type == "frost_nova") { SpawnShockRing(pos + Vector3.up * 0.18f, ev.radius > 0 ? ev.radius : 4.8f, 0x70ecff, 0.5f); EmitBurst(pos + Vector3.up * 0.9f, 0xb0f8ff, Mathf.RoundToInt(16 * qualityMult), 7f); }
                else if (ev.type == "meteor") { float r = ev.radius > 0 ? ev.radius : 3.6f; SpawnShockRing(pos + Vector3.up * 0.20f, r * 1.15f, 0xff6818, 0.58f, 0xfff0b0); EmitBurst(pos + Vector3.up * 1.1f, 0xff9438, Mathf.RoundToInt(20 * qualityMult), 10f, 1.15f); }
                else if (ev.type == "plague_boom" || ev.type == "explosion") { int c = ev.type == "plague_boom" ? 0x88f038 : 0xff8028; SpawnShockRing(pos + Vector3.up * 0.2f, ev.radius > 0 ? ev.radius : 3.8f, c, 0.45f); EmitBurst(pos + Vector3.up * 1f, c, Mathf.RoundToInt(16 * qualityMult), 8f); }
                else if (ev.type == "heal") EmitBurst(pos + Vector3.up * 1.2f, 0x80ff90, Mathf.RoundToInt(12 * qualityMult), 4.5f);
                else if (ev.type == "parry_flash") { Vector3 off = new Vector3(Mathf.Sin(ev.yaw) * 1.1f, 0f, Mathf.Cos(ev.yaw) * 1.1f); SpawnShockRing(pos + off, 2.6f, 0xffe488, 0.25f); EmitBurst(pos + off, 0xfff0c0, Mathf.RoundToInt(14 * qualityMult), 8.5f); }
                else if (ev.type == "parry_success") { SpawnShockRing(pos, 5.2f, 0x70f0ff, 0.42f); SpawnShockRing(pos, 3.8f, 0xffe060, 0.36f); EmitBurst(pos, 0xffe880, Mathf.RoundToInt(26 * qualityMult), 11f); }
                else if (ev.type == "riposte") { SpawnShockRing(pos, 6.2f, 0xff3858, 0.52f); EmitBurst(pos, 0xff3858, Mathf.RoundToInt(32 * qualityMult), 13f); }
                else if (ev.type == "lightning_chain" && ev.points != null && ev.points.Count >= 2)
                {
                    SpawnLightningChain(ev.points, qualityMult);
                }
                else if (ev.type == "boss_phase2")
                {
                    SpawnShockRing(pos + Vector3.up * 0.25f, 8.2f, 0xd81830, 0.85f, 0xffd868);
                    SpawnShockRing(pos + Vector3.up * 0.50f, 5.5f, 0xffa828, 0.65f, 0xffffff);
                    EmitBurst(pos + Vector3.up * 1.4f, 0xff2840, Mathf.Max(14, Mathf.RoundToInt(32 * qualityMult)), 13.5f, 1.35f);
                    EmitBurst(pos + Vector3.up * 1.8f, 0xffd868, Mathf.Max(10, Mathf.RoundToInt(22 * qualityMult)), 10f, 1.1f);
                }
                else if (ev.type == "transform_slash")
                {
                    SpawnSlashArc(pos + Vector3.up * 1.0f, ev.yaw, 3.8f, ev.color != 0 ? ev.color : 0xff2848, 0xfff0b0, 0.34f);
                    SpawnShockRing(pos + Vector3.up * 0.2f, 4.0f, ev.color != 0 ? ev.color : 0xff2848, 0.38f, 0xffe880);
                    EmitBurst(pos + Vector3.up * 1.0f, ev.color != 0 ? ev.color : 0xff5868, Mathf.Max(8, Mathf.RoundToInt(18 * qualityMult)), 9.5f, 1.05f);
                }
                else if (ev.type == "ring" || ev.type == "formup" || ev.type == "perfect_dodge" || ev.type == "ult")
                {
                    int c = ev.color != 0 ? ev.color : (ev.type == "ult" ? 0xff3028 : 0xffd040);
                    SpawnShockRing(pos + Vector3.up * 0.25f, ev.radius > 0 ? ev.radius : 5f, c, ev.type == "ult" ? 0.75f : 0.45f);
                    if (ev.type == "ult") EmitBurst(pos + Vector3.up * 1.5f, 0xff4828, Mathf.RoundToInt(36 * qualityMult), 14f);
                }
            }
        }

        private GameObject MakeQuad(string name, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name = name;
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(transform, false);
            Renderer r = go.GetComponent<Renderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            return go;
        }

        private static void SetRune(Material m, Color primary, Color core, float progress, float alpha, float style)
        {
            if (m == null) return;
            if (m.HasProperty("_Color")) m.SetColor("_Color", primary);
            if (m.HasProperty("_CoreColor")) m.SetColor("_CoreColor", core);
            if (m.HasProperty("_Progress")) m.SetFloat("_Progress", progress);
            if (m.HasProperty("_Alpha")) m.SetFloat("_Alpha", alpha);
            if (m.HasProperty("_Style")) m.SetFloat("_Style", style);
        }

        // Refined live enemy VFX: charging rune telegraphs, parry glint flare, enemy slash arcs,
        // permanent Boss/Elite ground rune auras, parried stagger halo, elemental status particles, and death bursts.
        public void SyncEnemies(List<EnemyEntity> enemies, Func<float, float, float> getGroundY, Camera cam, float qualityMult, float dt)
        {
            float t = Time.time;
            float qSafe = Mathf.Max(0.4f, qualityMult);
            HashSet<int> alive = new HashSet<int>();

            for (int i = 0; i < enemies.Count; i++)
            {
                EnemyEntity e = enemies[i];
                alive.Add(e.id);
                if (!_enemyViews.TryGetValue(e.id, out EnemyFxState st))
                {
                    st = new EnemyFxState();
                    _enemyViews[e.id] = st;
                }
                st.wasBoss = e.boss;
                st.wasElite = e.elite;
                st.lastH = e.height;
                st.lastR = e.radius;

                string prevState = st.lastState;
                st.lastState = e.state;

                // 1. Transition: Enemy begins Attack -> stylized weapon slash arc & directional sparks
                if (prevState != "attack" && e.state == "attack" && e.alive)
                {
                    int edgeHex = 0xff3038, coreHex = 0xffb890;
                    float arcR = Mathf.Max(2.2f, e.radius * 2.35f);
                    if (e.boss) { edgeHex = 0xd81830; coreHex = 0xffd068; arcR = Mathf.Max(4.2f, e.radius * 3.1f); }
                    else if (e.elite) { edgeHex = 0xff3848; coreHex = 0xffc870; arcR = Mathf.Max(2.8f, e.radius * 2.65f); }
                    else if (e.type == "ghoul" || e.type == "rat") { edgeHex = 0x78e838; coreHex = 0xe0ffa8; }

                    Vector3 slashPos = new Vector3(e.x, e.y + e.height * 0.55f + e.hover, e.z);
                    SpawnSlashArc(slashPos, e.yaw, arcR, edgeHex, coreHex, e.boss ? 0.34f : 0.24f);
                    Vector3 fwd = new Vector3(Mathf.Sin(e.yaw), 0.15f, Mathf.Cos(e.yaw));
                    EmitDirectionalSparks(slashPos + fwd * (e.radius * 0.8f), fwd, edgeHex, Mathf.Max(3, Mathf.RoundToInt((e.boss ? 16 : 7) * qualityMult)), e.boss ? 10.5f : 6.5f, e.boss ? 1.25f : 0.85f);
                }

                // 2. Transition: Enemy dies -> crimson/ash burst + soul-wisp shock ring (triple ring for Boss!)
                if (prevState != "" && prevState != "dead" && e.state == "dead")
                {
                    Vector3 dPos = new Vector3(e.x, e.y + e.height * 0.45f, e.z);
                    if (e.boss)
                    {
                        SpawnShockRing(new Vector3(e.x, e.y + 0.18f, e.z), e.radius * 4.5f, 0xd81830, 0.92f, 0xffd868);
                        SpawnShockRing(new Vector3(e.x, e.y + 0.35f, e.z), e.radius * 3.1f, 0xffb830, 0.72f, 0xffffff);
                        SpawnShockRing(new Vector3(e.x, e.y + 0.55f, e.z), e.radius * 2.0f, 0xff4058, 0.55f, 0xffe8a8);
                        EmitBurst(dPos, 0xff3048, Mathf.Max(14, Mathf.RoundToInt(36 * qualityMult)), 14f, 1.35f);
                        EmitBurst(dPos, 0xffd868, Mathf.Max(10, Mathf.RoundToInt(24 * qualityMult)), 10f, 1.15f);
                    }
                    else
                    {
                        SpawnShockRing(new Vector3(e.x, e.y + 0.14f, e.z), Mathf.Max(2.2f, e.radius * 2.1f), e.elite ? 0xff4860 : 0xa02838, 0.46f, 0xffd8a8);
                        EmitBurst(dPos, e.elite ? 0xff5868 : 0x8a1828, Mathf.Max(5, Mathf.RoundToInt((e.elite ? 18 : 10) * qualityMult)), 7.5f, e.elite ? 1.1f : 0.85f);
                        EmitBurst(dPos, 0x483844, Mathf.Max(3, Mathf.RoundToInt(6 * qualityMult)), 4.2f, 0.9f);
                    }
                }

                // 3. Charging Attack Telegraph (ground WarGodEnemyRune) + Parry-Timing Glint Flare
                bool showTele = e.alive && e.hasTelegraph && e.state == "windup";
                if (showTele)
                {
                    float prog = Mathf.Clamp01(e.st / Mathf.Max(0.15f, e.windupT));
                    if (st.teleGo == null)
                    {
                        st.teleMat = ProceduralMaterials.FromShader("Shaders/WarGodEnemyRune");
                        st.teleGo = MakeQuad("EnemyTelegraph_" + e.id, st.teleMat);
                        st.teleGo.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                    }
                    st.teleGo.SetActive(true);
                    float gy = getGroundY != null ? getGroundY(e.teleX, e.teleZ) : e.y;
                    st.teleGo.transform.position = new Vector3(e.teleX, gy + 0.12f, e.teleZ);
                    st.teleGo.transform.localScale = Vector3.one * Mathf.Max(1.6f, e.teleR * 2f);

                    Color pri = new Color(1.0f, 0.18f, 0.24f);
                    Color cor = new Color(1.0f, 0.88f, 0.56f);
                    float style = 0f;
                    if (e.boss && e.act == "orbs") { pri = new Color(1.0f, 0.68f, 0.22f); cor = new Color(1.0f, 0.95f, 0.72f); style = 2f; }
                    else if (e.def != null && e.def.ai == "bomber") { pri = new Color(1.0f, 0.44f, 0.12f); cor = new Color(1.0f, 0.95f, 0.55f); style = 0f; }
                    SetRune(st.teleMat, pri, cor, prog, e.boss ? 0.95f : 0.82f, style);

                    // Weapon/chest danger glint flare (swells sharply in the final 35% of windup for Gun-Parry [G] timing!)
                    if (st.flareGo == null)
                    {
                        st.flareMat = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
                        st.flareGo = MakeQuad("EnemyGlint_" + e.id, st.flareMat);
                    }
                    st.flareGo.SetActive(true);
                    Vector3 fOff = new Vector3(Mathf.Sin(e.yaw) * e.radius * 0.65f, e.height * 0.65f + e.hover, Mathf.Cos(e.yaw) * e.radius * 0.65f);
                    st.flareGo.transform.position = new Vector3(e.x, e.y, e.z) + fOff;
                    if (cam != null) st.flareGo.transform.LookAt(cam.transform.position);
                    float parryBoost = prog > 0.65f ? Mathf.Lerp(1.0f, 2.35f, (prog - 0.65f) / 0.35f) : Mathf.Lerp(0.35f, 1.0f, prog / 0.65f);
                    float fScale = (e.boss ? 1.85f : 1.05f) * parryBoost;
                    st.flareGo.transform.localScale = Vector3.one * fScale;
                    if (st.flareMat.HasProperty("_Color")) st.flareMat.SetColor("_Color", prog > 0.65f ? new Color(1f, 0.92f, 0.35f) : new Color(1f, 0.25f, 0.30f));
                    if (st.flareMat.HasProperty("_InnerColor")) st.flareMat.SetColor("_InnerColor", Color.white);
                    if (st.flareMat.HasProperty("_Progress")) st.flareMat.SetFloat("_Progress", Mathf.Lerp(0.55f, 0.05f, prog));
                }
                else
                {
                    if (st.teleGo != null && st.teleGo.activeSelf) st.teleGo.SetActive(false);
                    if (st.flareGo != null && st.flareGo.activeSelf) st.flareGo.SetActive(false);
                }

                // 4. Permanent Boss & Elite Ground Rune Aura
                bool showAura = e.alive && (e.boss || e.elite);
                if (showAura)
                {
                    if (st.auraGo == null)
                    {
                        st.auraMat = ProceduralMaterials.FromShader("Shaders/WarGodEnemyRune");
                        st.auraGo = MakeQuad("EnemyAura_" + e.id, st.auraMat);
                    }
                    st.auraGo.SetActive(true);
                    float agy = getGroundY != null ? getGroundY(e.x, e.z) : e.y;
                    st.auraGo.transform.position = new Vector3(e.x, agy + 0.09f, e.z);
                    st.auraGo.transform.rotation = Quaternion.Euler(90f, t * (e.boss ? 26f : 38f), 0f);
                    float aSize = e.boss ? Mathf.Max(5.8f, e.radius * 3.8f) : Mathf.Max(2.8f, e.radius * 2.8f);
                    st.auraGo.transform.localScale = Vector3.one * aSize;

                    int auraHex = e.boss ? 0xc81832 : 0xff4858;
                    if (!e.boss && e.affix != null && GameConfig.ELITE_AFFIXES.TryGetValue(e.affix, out EliteAffixDef ad))
                        auraHex = ad.hex;
                    Color ac = ProceduralMaterials.HexColor(auraHex);
                    SetRune(st.auraMat, ac, e.boss ? new Color(1f, 0.80f, 0.42f) : Color.Lerp(ac, Color.white, 0.45f), 0f, e.boss ? 0.42f : 0.34f, e.boss ? 0f : 2f);
                }
                else if (st.auraGo != null && st.auraGo.activeSelf) st.auraGo.SetActive(false);

                // 5. Parried Stagger Riposte Halo
                bool showParry = e.alive && e.parriedT > 0f;
                if (showParry)
                {
                    if (st.parryHaloGo == null)
                    {
                        st.parryMat = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
                        if (st.parryMat.HasProperty("_Color")) st.parryMat.SetColor("_Color", new Color(1f, 0.25f, 0.38f));
                        if (st.parryMat.HasProperty("_InnerColor")) st.parryMat.SetColor("_InnerColor", new Color(1f, 0.90f, 0.32f));
                        st.parryHaloGo = MakeQuad("ParryHalo_" + e.id, st.parryMat);
                    }
                    st.parryHaloGo.SetActive(true);
                    st.parryHaloGo.transform.position = new Vector3(e.x, e.y + e.height + 0.55f + e.hover, e.z);
                    if (cam != null) st.parryHaloGo.transform.LookAt(cam.transform.position);
                    st.parryHaloGo.transform.Rotate(0f, 0f, t * 220f, Space.Self);
                    float pulse = 1f + Mathf.Sin(t * 16f) * 0.16f;
                    st.parryHaloGo.transform.localScale = Vector3.one * (e.boss ? 2.1f : 1.35f) * pulse;
                    if (st.parryMat.HasProperty("_Progress")) st.parryMat.SetFloat("_Progress", 0.15f + Mathf.PingPong(t * 0.9f, 0.25f));
                }
                else if (st.parryHaloGo != null && st.parryHaloGo.activeSelf) st.parryHaloGo.SetActive(false);

                // 6. Throttled Status Particles, Boss Ambient Embers & Dissolve Ash Sparks
                if (e.state == "dead")
                {
                    st.statusAcc += dt;
                    if (st.statusAcc >= 0.08f / qSafe)
                    {
                        st.statusAcc = 0f;
                        Vector3 ashPos = new Vector3(e.x + UnityEngine.Random.Range(-e.radius, e.radius), e.y + UnityEngine.Random.Range(0.2f, e.height), e.z + UnityEngine.Random.Range(-e.radius, e.radius));
                        EmitDirectionalSparks(ashPos, Vector3.up, UnityEngine.Random.value < 0.65f ? 0xff4820 : 0x584048, 2, 3.4f, 0.9f);
                    }
                }
                else if (e.alive)
                {
                    st.statusAcc += dt;
                    float interval = 0.12f / qSafe;
                    if (st.statusAcc >= interval)
                    {
                        st.statusAcc = 0f;
                        Vector3 basePos = new Vector3(e.x, e.y + e.height * 0.5f + e.hover, e.z);
                        if (e.burnT > 0f) EmitDirectionalSparks(basePos + UnityEngine.Random.insideUnitSphere * e.radius * 0.5f, Vector3.up, 0xff6e20, 2, 3.2f, 0.9f);
                        if (e.soakedT > 0f) EmitDirectionalSparks(basePos + UnityEngine.Random.insideUnitSphere * e.radius * 0.5f, Vector3.down, 0x48cfff, 2, 2.2f, 0.75f);
                        if (e.slowT > 0f) EmitDirectionalSparks(basePos + UnityEngine.Random.insideUnitSphere * e.radius * 0.5f, Vector3.up * 0.5f, 0x90e8ff, 2, 1.8f, 0.8f);
                        if (e.vulnT > 0f) EmitDirectionalSparks(basePos + UnityEngine.Random.insideUnitSphere * e.radius * 0.55f, Vector3.up, 0xc858ff, 2, 2.6f, 0.75f);
                        if (e.boss)
                        {
                            Vector3 ePos = new Vector3(e.x + UnityEngine.Random.Range(-e.radius, e.radius), e.y + 0.3f, e.z + UnityEngine.Random.Range(-e.radius, e.radius));
                            EmitDirectionalSparks(ePos, Vector3.up, UnityEngine.Random.value < 0.72f ? 0xc01830 : 0xffc850, 1, 3.6f, 1.0f);
                        }
                    }
                }
            }

            List<int> rem = new List<int>();
            foreach (var kv in _enemyViews) if (!alive.Contains(kv.Key)) rem.Add(kv.Key);
            for (int i = 0; i < rem.Count; i++) { DisposeEnemyFx(_enemyViews[rem[i]]); _enemyViews.Remove(rem[i]); }
        }

        private GameObject AddProjPart(Transform parent, PrimitiveType pt, string name, Vector3 pos, Vector3 scale, Vector3 rot, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(pt);
            go.name = name;
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.transform.localEulerAngles = rot;
            Renderer r = go.GetComponent<Renderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            return go;
        }

        private Material MakeAdditiveTintMat(Color c)
        {
            Shader sh = Shader.Find("Legacy Shaders/Particles/Additive");
            if (sh == null) sh = Shader.Find("Particles/Additive");
            if (sh == null) sh = Shader.Find("Unlit/Color");
            Material m = new Material(sh);
            if (m.HasProperty("_TintColor")) m.SetColor("_TintColor", c);
            if (m.HasProperty("_Color")) m.SetColor("_Color", c);
            return m;
        }

        // Sculpted multi-part enemy & player projectiles with GPU trails and impact bursts
        public void SyncProjectiles(List<ProjEntity> projs, float qualityMult, float dt)
        {
            float t = Time.time;
            float qSafe = Mathf.Max(0.4f, qualityMult);
            HashSet<int> alive = new HashSet<int>();

            for (int i = 0; i < projs.Count; i++)
            {
                ProjEntity q = projs[i];
                alive.Add(q.id);
                if (!_projViews.TryGetValue(q.id, out ProjFxState st))
                {
                    st = BuildProjectileView(q);
                    _projViews[q.id] = st;
                }
                Vector3 pos = new Vector3(q.x, q.y, q.z);
                st.lastPos = pos;
                st.root.transform.position = pos;

                Vector3 vel = new Vector3(q.vx, q.vy, q.vz);
                if (q.type == "bolt" || q.owner == "player")
                {
                    if (vel.sqrMagnitude > 0.01f)
                        st.root.transform.rotation = Quaternion.LookRotation(vel.normalized, Vector3.up);
                    if (st.spinA != null) st.spinA.localEulerAngles = new Vector3(0f, 0f, t * 420f);
                }
                else
                {
                    if (st.spinA != null) st.spinA.localEulerAngles = new Vector3(t * 180f, t * 240f, 0f);
                    if (st.spinB != null) st.spinB.localEulerAngles = new Vector3(-t * 210f, 0f, t * 190f);
                }

                // GPU trail particles
                st.trailAcc += dt;
                if (st.trailAcc >= 0.045f / qSafe)
                {
                    st.trailAcc = 0f;
                    int trailHex = q.owner == "player" ? (q.ignite ? 0xff7028 : 0xffd050)
                        : (q.type == "flask" ? 0x62f040 : (q.type == "holy" ? 0xffe468 : 0xff2840));
                    Vector3 back = vel.sqrMagnitude > 0.01f ? -vel.normalized : Vector3.up;
                    EmitDirectionalSparks(pos, back, trailHex, 1, 2.2f, q.type == "blood" || q.type == "holy" ? 0.9f : 0.65f);
                }
            }

            List<int> rem = new List<int>();
            foreach (var kv in _projViews) if (!alive.Contains(kv.Key)) rem.Add(kv.Key);
            for (int i = 0; i < rem.Count; i++)
            {
                ProjFxState st = _projViews[rem[i]];
                int impHex = st.owner == "player" ? (st.ignite ? 0xff7828 : 0xffd858)
                    : (st.type == "flask" ? 0x70f838 : (st.type == "holy" ? 0xffe878 : 0xff2840));
                SpawnShockRing(st.lastPos, st.type == "blood" || st.type == "holy" ? 1.85f : 1.15f, impHex, 0.28f, 0xfff8e0);
                EmitBurst(st.lastPos, impHex, Mathf.Max(3, Mathf.RoundToInt(8 * qualityMult)), 5.8f, 0.72f);
                DisposeProjFx(st);
                _projViews.Remove(rem[i]);
            }
        }

        private ProjFxState BuildProjectileView(ProjEntity q)
        {
            ProjFxState st = new ProjFxState { type = q.type, owner = q.owner, ignite = q.ignite };
            st.root = new GameObject($"Proj_{q.owner}_{q.type}_{q.id}");
            st.root.transform.SetParent(transform, false);
            st.lastPos = new Vector3(q.x, q.y, q.z);
            float r = Mathf.Max(0.24f, q.r);

            if (q.owner == "enemy" && q.type == "bolt")
            {
                Material shaftM = ProceduralMaterials.Solid(0x3a2e34, 0.35f, 0.85f, 0x5a1018, 0.4f);
                Material glowM = MakeAdditiveTintMat(new Color(1f, 0.28f, 0.24f, 0.95f));
                st.mats.Add(glowM);
                AddProjPart(st.root.transform, PrimitiveType.Cube, "Shaft", Vector3.zero, new Vector3(0.11f, 0.11f, r * 3.8f), Vector3.zero, shaftM);
                AddProjPart(st.root.transform, PrimitiveType.Sphere, "Tip", new Vector3(0f, 0f, r * 2.1f), new Vector3(0.20f, 0.20f, 0.48f), Vector3.zero, glowM);
                GameObject fins = new GameObject("Fins"); fins.transform.SetParent(st.root.transform, false); fins.transform.localPosition = new Vector3(0f, 0f, -r * 1.65f);
                AddProjPart(fins.transform, PrimitiveType.Cube, "FinA", Vector3.zero, new Vector3(0.56f, 0.04f, 0.42f), Vector3.zero, glowM);
                AddProjPart(fins.transform, PrimitiveType.Cube, "FinB", Vector3.zero, new Vector3(0.04f, 0.56f, 0.42f), Vector3.zero, glowM);
                st.spinA = fins.transform;
            }
            else if (q.owner == "enemy" && q.type == "flask")
            {
                Material glassM = MakeAdditiveTintMat(new Color(0.42f, 0.98f, 0.26f, 0.9f));
                Material capM = ProceduralMaterials.Solid(0x283024, 0.55f, 0.4f);
                Material ringM = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
                if (ringM.HasProperty("_Color")) ringM.SetColor("_Color", new Color(0.50f, 1.0f, 0.24f));
                if (ringM.HasProperty("_InnerColor")) ringM.SetColor("_InnerColor", new Color(0.88f, 1.0f, 0.65f));
                st.mats.Add(glassM); st.mats.Add(ringM);
                AddProjPart(st.root.transform, PrimitiveType.Sphere, "FlaskBody", Vector3.zero, Vector3.one * r * 1.85f, Vector3.zero, glassM);
                AddProjPart(st.root.transform, PrimitiveType.Cylinder, "Cork", new Vector3(0f, r * 0.95f, 0f), new Vector3(r * 0.55f, r * 0.35f, r * 0.55f), Vector3.zero, capM);
                GameObject ring = AddProjPart(st.root.transform, PrimitiveType.Quad, "ToxicRing", Vector3.zero, Vector3.one * r * 3.8f, new Vector3(90f, 0f, 0f), ringM);
                st.spinA = ring.transform;
            }
            else if (q.owner == "enemy" && q.type == "blood")
            {
                Material coreM = ProceduralMaterials.Solid(0x22040a, 0.2f, 0.2f, 0xff1c34, 1.6f);
                Material shellM = MakeAdditiveTintMat(new Color(0.95f, 0.14f, 0.24f, 0.72f));
                Material h1 = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
                if (h1.HasProperty("_Color")) h1.SetColor("_Color", new Color(1.0f, 0.16f, 0.28f));
                if (h1.HasProperty("_InnerColor")) h1.SetColor("_InnerColor", new Color(1.0f, 0.80f, 0.42f));
                Material h2 = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
                if (h2.HasProperty("_Color")) h2.SetColor("_Color", new Color(0.95f, 0.52f, 0.22f));
                if (h2.HasProperty("_InnerColor")) h2.SetColor("_InnerColor", new Color(1.0f, 0.24f, 0.36f));
                st.mats.Add(shellM); st.mats.Add(h1); st.mats.Add(h2);
                AddProjPart(st.root.transform, PrimitiveType.Sphere, "Core", Vector3.zero, Vector3.one * r * 1.18f, Vector3.zero, coreM);
                AddProjPart(st.root.transform, PrimitiveType.Sphere, "Shell", Vector3.zero, Vector3.one * r * 2.05f, Vector3.zero, shellM);
                st.spinA = AddProjPart(st.root.transform, PrimitiveType.Quad, "HaloA", Vector3.zero, Vector3.one * r * 4.2f, new Vector3(45f, 0f, 0f), h1).transform;
                st.spinB = AddProjPart(st.root.transform, PrimitiveType.Quad, "HaloB", Vector3.zero, Vector3.one * r * 3.8f, new Vector3(-45f, 60f, 0f), h2).transform;
            }
            else if (q.owner == "enemy" && q.type == "holy")
            {
                Material coreM = MakeAdditiveTintMat(new Color(1.0f, 0.94f, 0.55f, 0.98f));
                Material h1 = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
                if (h1.HasProperty("_Color")) h1.SetColor("_Color", new Color(1.0f, 0.82f, 0.25f));
                if (h1.HasProperty("_InnerColor")) h1.SetColor("_InnerColor", Color.white);
                st.mats.Add(coreM); st.mats.Add(h1);
                AddProjPart(st.root.transform, PrimitiveType.Sphere, "HolyCore", Vector3.zero, Vector3.one * r * 1.55f, Vector3.zero, coreM);
                st.spinA = AddProjPart(st.root.transform, PrimitiveType.Quad, "HolyHalo", Vector3.zero, Vector3.one * r * 4.4f, new Vector3(30f, 0f, 0f), h1).transform;
                GameObject cross = new GameObject("CrossFlare"); cross.transform.SetParent(st.root.transform, false);
                AddProjPart(cross.transform, PrimitiveType.Cube, "BarX", Vector3.zero, new Vector3(r * 3.4f, 0.08f, 0.08f), Vector3.zero, coreM);
                AddProjPart(cross.transform, PrimitiveType.Cube, "BarY", Vector3.zero, new Vector3(0.08f, r * 3.4f, 0.08f), Vector3.zero, coreM);
                st.spinB = cross.transform;
            }
            else
            {
                Color c = q.ignite ? new Color(1f, 0.44f, 0.16f, 0.95f) : new Color(1f, 0.84f, 0.30f, 0.95f);
                Material coreM = MakeAdditiveTintMat(c);
                Material haloM = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
                if (haloM.HasProperty("_Color")) haloM.SetColor("_Color", c);
                if (haloM.HasProperty("_InnerColor")) haloM.SetColor("_InnerColor", Color.white);
                st.mats.Add(coreM); st.mats.Add(haloM);
                AddProjPart(st.root.transform, PrimitiveType.Sphere, "PlayerProjCore", Vector3.zero, new Vector3(r * 1.6f, r * 1.6f, r * 2.4f), Vector3.zero, coreM);
                st.spinA = AddProjPart(st.root.transform, PrimitiveType.Quad, "PlayerProjHalo", Vector3.zero, Vector3.one * r * 3.5f, Vector3.zero, haloM).transform;
            }
            return st;
        }

        public void SyncHazards(List<HazardEntity> hazards, float qualityMult = 1f)
        {
            HashSet<int> alive = new HashSet<int>();
            for (int i = 0; i < hazards.Count; i++)
            {
                HazardEntity h = hazards[i];
                alive.Add(h.id);
                if (!_hazardViews.TryGetValue(h.id, out HazardFxState st))
                {
                    st = BuildHazardView(h);
                    _hazardViews[h.id] = st;
                }

                bool erupt = h.active && !st.wasActive;
                st.wasActive = h.active;

                if (h.type == "changsha_fire") st.root.transform.position = new Vector3(h.x, h.y + 2.1f, h.z);
                else if (h.type == "yellow_river") { st.root.transform.position = new Vector3(h.x, h.y + 1.3f, h.z); st.root.transform.rotation = Quaternion.Euler(0f, h.yaw * Mathf.Rad2Deg, 0f); }
                else if (h.type == "steam_burst") st.root.transform.position = new Vector3(h.x, h.y + 0.5f, h.z);
                else
                {
                    st.root.transform.position = new Vector3(h.x, h.y + 0.12f, h.z);
                    float prog = h.warn > 0.01f ? Mathf.Clamp01(h.t / h.warn) : 1f;
                    float alpha = h.active ? 0.96f : Mathf.Lerp(0.55f, 0.92f, prog);
                    if (st.runeMat != null)
                    {
                        if (st.runeMat.HasProperty("_Progress")) st.runeMat.SetFloat("_Progress", h.active ? 1f : prog);
                        if (st.runeMat.HasProperty("_Alpha")) st.runeMat.SetFloat("_Alpha", alpha);
                    }
                    if (st.spireGo != null)
                    {
                        st.spireGo.SetActive(h.active);
                        if (h.active)
                        {
                            float ak = Mathf.Clamp01((h.t - h.warn) / Mathf.Max(0.1f, h.dur));
                            float sy = h.type == "frost" ? Mathf.Lerp(0.3f, 1.15f, Mathf.Sin(ak * Mathf.PI)) : Mathf.Lerp(0.75f, 1.25f, 1f - ak);
                            st.spireGo.transform.localScale = new Vector3(1f, Mathf.Max(0.25f, sy), 1f);
                        }
                    }
                    if (erupt)
                    {
                        int col = h.type == "frost" ? 0x70ecff : (h.type == "blood" ? 0xd81830 : 0xff6820);
                        int inner = h.type == "frost" ? 0xe8fbff : (h.type == "blood" ? 0xff9aa8 : 0xfff0b0);
                        SpawnShockRing(new Vector3(h.x, h.y + 0.18f, h.z), h.radius * 1.18f, col, 0.42f, inner);
                        EmitBurst(new Vector3(h.x, h.y + 0.6f, h.z), col, Mathf.Max(6, Mathf.RoundToInt(18 * qualityMult)), 8.5f, 1.05f);
                    }
                }
            }

            List<int> rem = new List<int>();
            foreach (var kv in _hazardViews) if (!alive.Contains(kv.Key)) rem.Add(kv.Key);
            for (int i = 0; i < rem.Count; i++) { DisposeHazard(_hazardViews[rem[i]]); _hazardViews.Remove(rem[i]); }
        }

        private HazardFxState BuildHazardView(HazardEntity h)
        {
            HazardFxState st = new HazardFxState { type = h.type, radius = h.radius };
            if (h.type == "changsha_fire")
            {
                GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                Material m = ProceduralMaterials.FromShader("Shaders/WarGodFireVortex");
                go.GetComponent<Renderer>().sharedMaterial = m;
                go.transform.localScale = new Vector3(h.radius * 1.8f, 4.4f, h.radius * 1.8f);
                Destroy(go.GetComponent<Collider>());
                go.transform.SetParent(transform, false);
                st.root = go; st.mats.Add(m);
            }
            else if (h.type == "yellow_river")
            {
                GameObject go = GameObject.CreatePrimitive(PrimitiveType.Quad);
                Material m = ProceduralMaterials.FromShader("Shaders/WarGodWaterWave");
                go.GetComponent<Renderer>().sharedMaterial = m;
                go.transform.localScale = new Vector3(h.width, 2.8f, 1f);
                Destroy(go.GetComponent<Collider>());
                go.transform.SetParent(transform, false);
                st.root = go; st.mats.Add(m);
            }
            else if (h.type == "steam_burst")
            {
                GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                Material m = ProceduralMaterials.FromShader("Shaders/WarGodSteamDome");
                go.GetComponent<Renderer>().sharedMaterial = m;
                go.transform.localScale = Vector3.one * h.radius * 1.4f;
                Destroy(go.GetComponent<Collider>());
                go.transform.SetParent(transform, false);
                st.root = go; st.mats.Add(m);
            }
            else
            {
                st.root = new GameObject($"Hazard_{h.type}_{h.id}");
                st.root.transform.SetParent(transform, false);
                st.runeMat = ProceduralMaterials.FromShader("Shaders/WarGodEnemyRune");
                st.runeGo = MakeQuad("HazardRune", st.runeMat);
                st.runeGo.transform.SetParent(st.root.transform, false);
                st.runeGo.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                st.runeGo.transform.localScale = Vector3.one * h.radius * 2f;

                Color pri = new Color(1f, 0.2f, 0.25f);
                Color cor = new Color(1f, 0.85f, 0.55f);
                float style = 0f;
                if (h.type == "frost") { pri = new Color(0.40f, 0.88f, 1f); cor = new Color(0.92f, 0.99f, 1f); style = 1f; }
                else if (h.type == "shock") { pri = new Color(1f, 0.45f, 0.14f); cor = new Color(1f, 0.92f, 0.55f); style = 0f; }
                else if (h.type == "meteor") { pri = new Color(1f, 0.40f, 0.12f); cor = new Color(1f, 0.95f, 0.65f); style = 2f; }
                else if (h.type == "blood") { pri = new Color(0.95f, 0.14f, 0.24f); cor = new Color(1f, 0.68f, 0.48f); style = 0f; }
                SetRune(st.runeMat, pri, cor, 0f, 0.78f, style);

                st.spireGo = new GameObject("HazardEruption");
                st.spireGo.transform.SetParent(st.root.transform, false);
                if (h.type == "blood" || h.type == "meteor")
                {
                    GameObject col = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    Destroy(col.GetComponent<Collider>());
                    col.transform.SetParent(st.spireGo.transform, false);
                    col.transform.localPosition = new Vector3(0f, h.type == "meteor" ? 3.2f : 2.1f, 0f);
                    col.transform.localScale = new Vector3(h.radius * 0.92f, h.type == "meteor" ? 3.2f : 2.1f, h.radius * 0.92f);
                    Material fm = ProceduralMaterials.FromShader("Shaders/WarGodGpuFlame");
                    if (h.type == "blood")
                    {
                        if (fm.HasProperty("_OuterColor")) fm.SetColor("_OuterColor", ProceduralMaterials.HexColor(0xa80820));
                        if (fm.HasProperty("_InnerColor")) fm.SetColor("_InnerColor", ProceduralMaterials.HexColor(0xff5868));
                    }
                    else
                    {
                        if (fm.HasProperty("_OuterColor")) fm.SetColor("_OuterColor", ProceduralMaterials.HexColor(0xff4a0c));
                        if (fm.HasProperty("_InnerColor")) fm.SetColor("_InnerColor", ProceduralMaterials.HexColor(0xffe880));
                    }
                    Renderer fr = col.GetComponent<Renderer>();
                    fr.sharedMaterial = fm;
                    fr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    st.mats.Add(fm);
                }
                else if (h.type == "frost")
                {
                    Material iceM = MakeAdditiveTintMat(new Color(0.55f, 0.92f, 1f, 0.78f));
                    st.mats.Add(iceM);
                    for (int k = 0; k < 5; k++)
                    {
                        float a = (k / 5f) * Mathf.PI * 2f;
                        float dist = k == 0 ? 0f : h.radius * 0.42f;
                        GameObject spike = new GameObject("FrostSpike_" + k);
                        spike.transform.SetParent(st.spireGo.transform, false);
                        spike.transform.localPosition = new Vector3(Mathf.Cos(a) * dist, k == 0 ? 1.4f : 0.95f, Mathf.Sin(a) * dist);
                        spike.transform.localEulerAngles = new Vector3(k == 0 ? 0f : 18f, -a * Mathf.Rad2Deg, k == 0 ? 0f : -12f);
                        MeshFilter mf = spike.AddComponent<MeshFilter>();
                        mf.sharedMesh = ProceduralMeshes.GetCone(k == 0 ? 0.55f : 0.36f, 0.02f, k == 0 ? 2.8f : 1.9f, 6);
                        MeshRenderer mr = spike.AddComponent<MeshRenderer>();
                        mr.sharedMaterial = iceM;
                        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    }
                }
                else
                {
                    Material sm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
                    if (sm.HasProperty("_Color")) sm.SetColor("_Color", new Color(1f, 0.46f, 0.14f));
                    if (sm.HasProperty("_InnerColor")) sm.SetColor("_InnerColor", new Color(1f, 0.95f, 0.65f));
                    st.mats.Add(sm);
                    GameObject coreRing = MakeQuad("ShockCore", sm);
                    coreRing.transform.SetParent(st.spireGo.transform, false);
                    coreRing.transform.localPosition = new Vector3(0f, 0.35f, 0f);
                    coreRing.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                    coreRing.transform.localScale = Vector3.one * h.radius * 2.1f;
                }
                st.spireGo.SetActive(h.active);
            }
            return st;
        }

        public void SyncLockReticle(EnemyEntity target, Camera cam, float time)
        {
            if (_lockReticle == null) return;
            if (target != null && target.alive && cam != null)
            {
                _lockReticle.SetActive(true);
                _lockReticle.transform.position = new Vector3(target.x, target.y + target.height * 0.58f, target.z);
                _lockReticle.transform.LookAt(cam.transform.position);
                _lockReticle.transform.Rotate(0f, 0f, time * 140f, Space.Self);
                _lockReticle.transform.localScale = Vector3.one * 1.15f;
            }
            else _lockReticle.SetActive(false);
        }

        private void SpawnLightningChain(List<float[]> pts, float qualityMult)
        {
            List<Vector3> verts = new List<Vector3>();
            int segs = 4;
            for (int i = 0; i < pts.Count - 1; i++)
            {
                Vector3 a = new Vector3(pts[i][0], pts[i][1], pts[i][2]);
                Vector3 b = new Vector3(pts[i + 1][0], pts[i + 1][1], pts[i + 1][2]);
                if (i == 0) verts.Add(a);
                for (int s = 1; s < segs; s++)
                {
                    float u = s / (float)segs;
                    Vector3 p = Vector3.Lerp(a, b, u) + UnityEngine.Random.insideUnitSphere * 0.42f;
                    verts.Add(p);
                }
                verts.Add(b);
                EmitBurst(b, 0x80f0ff, Mathf.Max(3, Mathf.RoundToInt(7 * qualityMult)), 6.5f, 0.72f);
            }
            if (verts.Count < 2) return;

            GameObject go = new GameObject("LightningBolt");
            go.transform.SetParent(transform, false);
            LineRenderer lr = go.AddComponent<LineRenderer>();
            lr.useWorldSpace = true;
            lr.positionCount = verts.Count;
            lr.SetPositions(verts.ToArray());
            lr.startWidth = 0.24f;
            lr.endWidth = 0.08f;
            lr.numCornerVertices = 2;
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lr.receiveShadows = false;
            Material m = MakeAdditiveTintMat(new Color(0.56f, 0.94f, 1f, 0.98f));
            lr.sharedMaterial = m;
            _bolts.Add(new BoltItem { go = go, lr = lr, mat = m, dur = 0.28f });
        }

        public void SyncPickups(List<PickupEntity> pickups, float dt)
        {
            float t = Time.time;
            HashSet<int> alive = new HashSet<int>();
            for (int i = 0; i < pickups.Count; i++)
            {
                PickupEntity pk = pickups[i];
                alive.Add(pk.id);
                if (!_pickupViews.TryGetValue(pk.id, out PickupFxState st))
                {
                    st = new PickupFxState();
                    st.root = new GameObject("Pickup_Milk_" + pk.id);
                    st.root.transform.SetParent(transform, false);
                    GameObject body = new GameObject("Bottle");
                    body.transform.SetParent(st.root.transform, false);
                    Material milkM = ProceduralMaterials.Solid(0xfff8e6, 0.25f, 0.05f, 0x88ffaa, 0.85f);
                    Material capM = ProceduralMaterials.Solid(0xffd040, 0.22f, 0.85f, 0xffaa20, 0.45f);
                    Material haloM = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
                    if (haloM.HasProperty("_Color")) haloM.SetColor("_Color", new Color(0.45f, 1f, 0.62f));
                    if (haloM.HasProperty("_InnerColor")) haloM.SetColor("_InnerColor", new Color(1f, 0.98f, 0.85f));
                    st.mats.Add(haloM);
                    AddProjPart(body.transform, PrimitiveType.Cylinder, "Body", Vector3.zero, new Vector3(0.32f, 0.30f, 0.32f), Vector3.zero, milkM);
                    AddProjPart(body.transform, PrimitiveType.Cylinder, "Neck", new Vector3(0f, 0.34f, 0f), new Vector3(0.16f, 0.12f, 0.16f), Vector3.zero, milkM);
                    AddProjPart(body.transform, PrimitiveType.Cylinder, "Cap", new Vector3(0f, 0.47f, 0f), new Vector3(0.19f, 0.06f, 0.19f), Vector3.zero, capM);
                    GameObject halo = AddProjPart(st.root.transform, PrimitiveType.Quad, "Halo", new Vector3(0f, -0.18f, 0f), Vector3.one * 1.45f, new Vector3(90f, 0f, 0f), haloM);
                    st.body = body; st.halo = halo;
                    _pickupViews[pk.id] = st;
                }
                Vector3 pos = new Vector3(pk.x, pk.y + 0.18f + Mathf.Sin(t * 4.5f + pk.id) * 0.12f, pk.z);
                st.lastPos = pos;
                st.root.transform.position = pos;
                st.body.transform.localEulerAngles = new Vector3(0f, t * 95f + pk.id * 35f, 0f);
                st.halo.transform.localEulerAngles = new Vector3(90f, 0f, -t * 60f);
            }
            List<int> rem = new List<int>();
            foreach (var kv in _pickupViews) if (!alive.Contains(kv.Key)) rem.Add(kv.Key);
            for (int i = 0; i < rem.Count; i++)
            {
                PickupFxState st = _pickupViews[rem[i]];
                SpawnShockRing(st.lastPos, 1.8f, 0x80ff98, 0.35f, 0xffffff);
                DisposePickupFx(st);
                _pickupViews.Remove(rem[i]);
            }
        }

        public void SyncEchoes(List<EchoEntity> echoes, Func<float, float, float> getGroundY, float dt)
        {
            HashSet<int> alive = new HashSet<int>();
            for (int i = 0; i < echoes.Count; i++)
            {
                EchoEntity ec = echoes[i];
                alive.Add(ec.id);
                if (!_echoViews.TryGetValue(ec.id, out EchoFxState st))
                {
                    st = new EchoFxState();
                    st.root = new GameObject("PhantomEcho_" + ec.id);
                    st.root.transform.SetParent(transform, false);
                    st.bodyMat = MakeAdditiveTintMat(new Color(1.0f, 0.80f, 0.28f, 0.65f));
                    st.runeMat = ProceduralMaterials.FromShader("Shaders/WarGodEnemyRune");
                    SetRune(st.runeMat, new Color(1f, 0.78f, 0.22f), new Color(1f, 0.98f, 0.82f), 0f, 0.85f, 2f);
                    float sc = 0.85f + ec.form * 0.18f;
                    AddProjPart(st.root.transform, PrimitiveType.Capsule, "Torso", new Vector3(0f, 0.92f * sc, 0f), new Vector3(0.55f * sc, 0.62f * sc, 0.38f * sc), Vector3.zero, st.bodyMat);
                    AddProjPart(st.root.transform, PrimitiveType.Sphere, "Head", new Vector3(0f, 1.56f * sc, 0f), Vector3.one * 0.44f * sc, Vector3.zero, st.bodyMat);
                    AddProjPart(st.root.transform, PrimitiveType.Cube, "Blade", new Vector3(0.45f * sc, 1.25f * sc, 0.22f * sc), new Vector3(0.12f * sc, 1.85f * sc, 0.06f * sc), new Vector3(24f, 0f, -14f), st.bodyMat);
                    st.rune = MakeQuad("EchoRune", st.runeMat);
                    st.rune.transform.SetParent(st.root.transform, false);
                    st.rune.transform.localPosition = new Vector3(0f, 0.12f, 0f);
                    st.rune.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                    st.rune.transform.localScale = Vector3.one * 8.2f;
                    _echoViews[ec.id] = st;
                }
                float gy = getGroundY != null ? getGroundY(ec.x, ec.z) : 0f;
                Vector3 pos = new Vector3(ec.x, gy, ec.z);
                st.lastPos = pos;
                st.root.transform.position = pos;
                st.root.transform.rotation = Quaternion.Euler(0f, ec.yaw * Mathf.Rad2Deg, 0f);
                float k = Mathf.Clamp01(ec.t / Mathf.Max(0.1f, ec.dur));
                if (st.runeMat.HasProperty("_Progress")) st.runeMat.SetFloat("_Progress", k);
                Color bc = new Color(1.0f, 0.80f, 0.28f, Mathf.Lerp(0.55f, 0.95f, k));
                if (st.bodyMat.HasProperty("_TintColor")) st.bodyMat.SetColor("_TintColor", bc);
            }
            List<int> rem = new List<int>();
            foreach (var kv in _echoViews) if (!alive.Contains(kv.Key)) rem.Add(kv.Key);
            for (int i = 0; i < rem.Count; i++)
            {
                EchoFxState st = _echoViews[rem[i]];
                SpawnShockRing(st.lastPos + Vector3.up * 0.2f, 4.8f, 0xffd048, 0.45f, 0xffffff);
                EmitBurst(st.lastPos + Vector3.up * 1.0f, 0xffe060, 18, 9.5f, 1.05f);
                DisposeEchoFx(st);
                _echoViews.Remove(rem[i]);
            }
        }

        public void SyncEndlessEvents(List<EndlessEventEntity> events, float dt)
        {
            if (events == null) return;
            float t = Time.time;
            HashSet<int> alive = new HashSet<int>();
            for (int i = 0; i < events.Count; i++)
            {
                EndlessEventEntity ev = events[i];
                if (ev.used) continue;
                alive.Add(ev.id);
                if (!_eventViews.TryGetValue(ev.id, out EventFxState st))
                {
                    st = new EventFxState();
                    st.root = new GameObject($"EndlessEvent_{ev.kind}_{ev.id}");
                    st.root.transform.SetParent(transform, false);
                    bool altar = ev.kind == "blood_altar";
                    Material stoneM = ProceduralMaterials.Pbr("stone_wall", 0x5c5260, 1f, 1f, 0.35f, 0.12f);
                    Material glowM = MakeAdditiveTintMat(altar ? new Color(1f, 0.18f, 0.30f, 0.95f) : new Color(0.88f, 0.68f, 1f, 0.95f));
                    st.mats.Add(glowM);
                    if (altar)
                    {
                        AddProjPart(st.root.transform, PrimitiveType.Cylinder, "Pedestal", new Vector3(0f, 0.55f, 0f), new Vector3(1.1f, 0.55f, 1.1f), Vector3.zero, stoneM);
                        AddProjPart(st.root.transform, PrimitiveType.Cube, "Basin", new Vector3(0f, 1.18f, 0f), new Vector3(1.3f, 0.22f, 1.3f), Vector3.zero, stoneM);
                        st.crystal = AddProjPart(st.root.transform, PrimitiveType.Cube, "BloodCrystal", new Vector3(0f, 1.95f, 0f), new Vector3(0.45f, 0.68f, 0.45f), new Vector3(45f, 0f, 45f), glowM);
                    }
                    else
                    {
                        AddProjPart(st.root.transform, PrimitiveType.Cube, "ChestBase", new Vector3(0f, 0.42f, 0f), new Vector3(1.35f, 0.72f, 0.92f), Vector3.zero, ProceduralMaterials.Pbr("wood_plank", 0x483244, 1f, 1f, 0.4f, 0.2f));
                        st.crystal = AddProjPart(st.root.transform, PrimitiveType.Cube, "LidTrim", new Vector3(0f, 0.92f, 0f), new Vector3(1.40f, 0.24f, 0.96f), Vector3.zero, ProceduralMaterials.Solid(0xffd040, 0.28f, 0.85f, 0xffa820, 0.55f));
                        AddProjPart(st.root.transform, PrimitiveType.Sphere, "AuraOrb", new Vector3(0f, 1.68f, 0f), Vector3.one * 0.48f, Vector3.zero, glowM);
                    }
                    st.runeMat = ProceduralMaterials.FromShader("Shaders/WarGodEnemyRune");
                    SetRune(st.runeMat, altar ? new Color(1f, 0.16f, 0.28f) : new Color(0.84f, 0.54f, 1f), new Color(1f, 0.90f, 0.48f), 0f, 0.80f, altar ? 0f : 2f);
                    st.rune = MakeQuad("EventRune", st.runeMat);
                    st.rune.transform.SetParent(st.root.transform, false);
                    st.rune.transform.localPosition = new Vector3(0f, 0.11f, 0f);
                    st.rune.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                    st.rune.transform.localScale = Vector3.one * ev.radius * 2f;
                    _eventViews[ev.id] = st;
                }
                st.root.transform.position = new Vector3(ev.x, ev.y, ev.z);
                if (ev.kind == "blood_altar" && st.crystal != null)
                {
                    st.crystal.transform.localPosition = new Vector3(0f, 1.95f + Mathf.Sin(t * 3.5f) * 0.16f, 0f);
                    st.crystal.transform.localEulerAngles = new Vector3(45f, t * 85f, 45f);
                }
                if (st.runeMat != null && st.runeMat.HasProperty("_Progress"))
                    st.runeMat.SetFloat("_Progress", Mathf.Clamp01(ev.charge));
            }
            List<int> rem = new List<int>();
            foreach (var kv in _eventViews) if (!alive.Contains(kv.Key)) rem.Add(kv.Key);
            for (int i = 0; i < rem.Count; i++) { DisposeEventFx(_eventViews[rem[i]]); _eventViews.Remove(rem[i]); }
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
            for (int i = _bolts.Count - 1; i >= 0; i--)
            {
                BoltItem b = _bolts[i];
                b.t += dt;
                float k = Mathf.Clamp01(b.t / Mathf.Max(0.05f, b.dur));
                float alpha = 1f - k;
                if (b.mat != null && b.mat.HasProperty("_TintColor"))
                    b.mat.SetColor("_TintColor", new Color(0.62f, 0.95f, 1f, alpha));
                if (b.lr != null)
                {
                    b.lr.startWidth = Mathf.Lerp(0.26f, 0.03f, k);
                    b.lr.endWidth = Mathf.Lerp(0.10f, 0.01f, k);
                }
                if (b.t >= b.dur)
                {
                    if (b.go != null) Destroy(b.go);
                    if (b.mat != null) Destroy(b.mat);
                    _bolts.RemoveAt(i);
                }
            }
        }
    }
}
