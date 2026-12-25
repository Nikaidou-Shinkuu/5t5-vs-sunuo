// Pure C# 3D combat & roguelike simulation engine (zero UnityEngine dependency).
// Compatible with both .NET 4.0 csc.exe (C# 5.0) and Unity 2022.3 LTS (C# 9.0).
using System;
using System.Collections.Generic;

namespace WarGod.Core
{
    public class CombatInput
    {
        public bool fpsMode, left, right, up, down, jump, attack, heavy, dash, whirl, rise, wave, ult, summon, parry, heal, lockOn, transformWeapon;
    }

    public class CombatEvent
    {
        public string type, name;
        public float x, y, z, yaw, radius, p;
        public int color;
        public bool crit, heavy, isAlpha, byPlayer;
        public List<float[]> points;
    }

    public class FloatingTextItem
    {
        public int id;
        public float x, y, z, life, maxLife;
        public string text, color;
        public int size;
    }

    public class AttackState
    {
        public string name;
        public float t, dur;
        public bool spawned, sfx;
        public Dictionary<int, float> hits = new Dictionary<int, float>();
    }

    public class PlayerState
    {
        public int id, age, form, combo, maxCombo, deaths, hearts, maxHearts, vials, maxVials;
        public float x, y, z, vx, vy, vz, yaw, maxHp, hp, hpLag, shield, shieldT, rage;
        public float power, speed, critChance, critMult, dmgReduce, attackSpeed;
        public float comboT, t, invuln, reviveT, iframe, buffT, perfectCritT, hurtT, deadT, dashT, flash;
        public float rallyPool, rallyT, vialCd, parryT, parryCd;
        public float cdU, cdI, cdO, cdDash, cdC;
        public int weaponStance; // 0 = 重巨剑, 1 = 疾风血刃
        public float stanceCd;
        public float dashYaw;
        public bool hasDashYaw, onGround, gold, gameOverSent;
        public float height, radius, scale;
        public float relicAtk, relicHp, relicCrit, relicCritDmg;
        public string state = "idle", buffer;
        public AttackState atk;
        public Dictionary<string, int> blessings = new Dictionary<string, int>();
        public Dictionary<string, bool> synergies = new Dictionary<string, bool>();
    }

    public class EnemyEntity
    {
        public int id, phase = 1;
        public string type, affix, bossTitle, state = "spawn", act;
        public EnemyDef def;
        public float x, y, z, vx, vy, vz, yaw, hp, maxHp, shield, maxShield, dmg, speed, scale, radius, height;
        public float st, t, seed, cdT, flash, poiseAcc, windupT, invulnT, alpha = 1f, hover, deadT;
        public float burnT, burnAcc, soakedT, slowT, vulnT, parriedT, stunDur;
        public float wallNx, wallNz, wallT, aggroRadius, homeX, homeZ;
        public bool onGround = true, token, alive = true, dead, elite, boss, hitDone, superArmor, reassembled, engaged, noAge, hasTelegraph;
        public float teleX, teleZ, teleR;
    }

    public class AllyEntity
    {
        public int id, summonCount;
        public string kind, name, castSkill, nextSkill;
        public float x, y, z, vx, vz, yaw, t, life, maxLife, cd, castT;
        public bool dead;
    }

    public class DogEntity
    {
        public int id, slashesLeft;
        public bool isAlpha, dead;
        public string state = "chase";
        public float x, y, z, yaw, t, life, slashT, slashCd;
    }

    public class ProjEntity
    {
        public int id;
        public string type, owner;
        public float x, y, z, vx, vy, vz, g, r, dmg, life, t, kb;
        public bool pierce, gb, ignite, dead;
        public HashSet<int> hitSet = new HashSet<int>();
    }

    public class HazardEntity
    {
        public int id;
        public string type, owner, elemental;
        public float x, y, z, radius, width, yaw, warn, dur, dmg, pdmg, tick, t, vx, vz, kb, kby, lastTick = -9f;
        public bool hurtPlayer, hurtEnemies, active, dead;
        public HashSet<int> hitSet = new HashSet<int>();
    }

    public class PickupEntity
    {
        public int id;
        public string kind;
        public float x, y, z, vy, t;
        public bool dead;
    }

    public class BreakableEntity
    {
        public int id;
        public string kind;
        public float x, y, z, radius = 0.72f, height = 1.0f;
        public bool dead;
    }

    public class OrbitSwordEntity
    {
        public int id;
        public float angle, x, y, z, radius = 2.75f;
        public Dictionary<int, float> hitMap = new Dictionary<int, float>();
    }

    public class EchoEntity
    {
        public int id, form;
        public float x, z, yaw, t, dur = 0.85f, power;
        public bool dead;
    }

    public class CombatEngine
    {
        private int _nextId = 1;
        private int Uid() { return _nextId++; }

        public string mode = "endless";
        public DiffDef diff = GameConfig.DIFFS[1];
        public int stageIdx, waveNum = 1;
        public bool isCircleBounds = true;
        public float boundsRadius = GameConst.ARENA_PLAY_RADIUS;
        public float minX = 1f, maxX = 84f, minZ = GameConst.STORY_Z_MIN, maxZ = GameConst.STORY_Z_MAX;
        public List<ObsBox> obstacles = new List<ObsBox>();
        public Func<float, float, float> groundHeightFn;
        public bool fpsMode, godMode, blessed;

        public PlayerState player;
        public List<EnemyEntity> enemies = new List<EnemyEntity>();
        public List<AllyEntity> allies = new List<AllyEntity>();
        public List<DogEntity> dogs = new List<DogEntity>();
        public List<ProjEntity> projs = new List<ProjEntity>();
        public List<HazardEntity> hazards = new List<HazardEntity>();
        public List<PickupEntity> pickups = new List<PickupEntity>();
        public List<BreakableEntity> breakables = new List<BreakableEntity>();
        public List<OrbitSwordEntity> orbitSwords = new List<OrbitSwordEntity>();
        public List<EchoEntity> echoes = new List<EchoEntity>();
        public List<FloatingTextItem> floatingTexts = new List<FloatingTextItem>();
        public List<CombatEvent> events = new List<CombatEvent>();

        public float hitstop, slowT, perfectDodgeT, shake, flashWhite, flashRed, ultSlash;
        public float lastHitSrcX, lastHitSrcZ, lastHitDirT;
        public MetaUpgradeState meta = new MetaUpgradeState();
        public float meteorTimer = 3.2f, immortalShieldTimer = 4.0f;
        public int ageKillAcc, vialKillAcc;
        public EnemyEntity boss, lockTarget;

        public Action<EnemyEntity, bool> onKill;
        public Action<EnemyEntity> onBossDefeated;
        public Action<EnemyEntity> onBossEngaged;
        public Action onPlayerDied;
        public Action onPlayerGameOver;
        public Action<string, string, string> onFormUp;

        public void Emit(CombatEvent ev) { events.Add(ev); }
        public void Sfx(string name, float p = 1f) { events.Add(new CombatEvent { type = "sfx", name = name, p = p }); }

        public void FloatText(float x, float y, float z, string text, string color = "#ffffff", int size = 20, float life = 0.95f)
        {
            floatingTexts.Add(new FloatingTextItem { id = Uid(), x = x, y = y, z = z, text = text, color = color, size = size, life = life, maxLife = life });
            if (floatingTexts.Count > 80) floatingTexts.RemoveAt(0);
        }

        public List<CombatEvent> DrainEvents()
        {
            if (events.Count == 0) return null;
            List<CombatEvent> copy = new List<CombatEvent>(events);
            events.Clear();
            return copy;
        }

        public void Reset(string mode, DiffDef diff, bool circle, float radius, float x0, float x1, float z0, float z1, List<ObsBox> obs, Func<float, float, float> gh)
        {
            this.mode = mode;
            this.diff = diff;
            isCircleBounds = circle;
            boundsRadius = radius;
            minX = x0; maxX = x1; minZ = z0; maxZ = z1;
            obstacles = obs != null ? obs : new List<ObsBox>();
            groundHeightFn = gh;

            enemies.Clear(); allies.Clear(); dogs.Clear(); projs.Clear(); hazards.Clear();
            pickups.Clear(); breakables.Clear(); orbitSwords.Clear(); echoes.Clear();
            floatingTexts.Clear(); events.Clear();

            hitstop = slowT = perfectDodgeT = shake = flashWhite = flashRed = ultSlash = 0f;
            lastHitDirT = 0f;
            boss = null; lockTarget = null;
            meteorTimer = 3.2f; immortalShieldTimer = 4.0f;
            ageKillAcc = 0; vialKillAcc = 0;
            blessed = (mode == "endless" || mode == "yharnam");

            player = CreatePlayer();
            if (mode == "story") { player.x = 5f; player.z = 0f; player.yaw = GameMath.PI * 0.5f; }
        }

        private PlayerState CreatePlayer()
        {
            int bonusVials = meta != null ? meta.vialLv : 0;
            PlayerState p = new PlayerState
            {
                id = Uid(), age = 0, hearts = GameConst.ENDLESS_HEARTS, maxHearts = GameConst.ENDLESS_HEARTS,
                vials = 5 + bonusVials, maxVials = 5 + bonusVials, critChance = 0.14f, critMult = 1.65f, onGround = true,
            };
            RecalcPlayerStats(p);
            p.hp = p.maxHp;
            p.hpLag = p.maxHp;
            return p;
        }

        public int GetBlessingStack(string id)
        {
            int v;
            if (player != null && player.blessings.TryGetValue(id, out v)) return v;
            return 0;
        }

        public bool HasSynergy(string id)
        {
            bool v;
            return player != null && player.synergies.TryGetValue(id, out v) && v;
        }

        public void RecalcPlayerStats(PlayerState p = null)
        {
            if (p == null) p = player;
            if (p == null) return;
            p.form = GameConfig.FormOf(p.age);
            HeroFormDef F = GameConfig.FORMS[p.form];
            int sEdge = GetBlessingStack("tempered_edge");
            int sTitan = GetBlessingStack("titan_vitality");
            int sGale = GetBlessingStack("gale_diapers");
            int sCrit = GetBlessingStack("berserker_blood");
            int sAegis = GetBlessingStack("aegis_plating");

            float mAtk = meta != null ? meta.atkLv * 0.08f : 0f;
            float mHp = meta != null ? 1f + meta.hpLv * 0.10f : 1f;
            float baseHp = (float)Math.Round((95f + p.age * 7.5f + p.relicHp) * (1f + sTitan * 0.30f) * mHp);
            p.maxHp = baseHp;
            if (p.hp > p.maxHp) p.hp = p.maxHp;
            float shieldPow = (HasSynergy("immortal_wargod") && p.shield > 0f) ? 1.30f : 1f;
            bool dualStance = p.weaponStance == 1;
            p.power = (12f + p.age * 1.15f) * (1f + sEdge * 0.22f + p.relicAtk + mAtk) * shieldPow;
            p.speed = (F.moveSpeed + p.age * 0.045f) * (1f + sGale * 0.15f) * (dualStance ? 1.12f : 1f);
            p.attackSpeed = (1f + p.age * 0.003f) * (1f + sGale * 0.14f) * (dualStance ? 1.38f : 1f);
            p.critChance = Math.Min(0.95f, 0.14f + sCrit * 0.14f + p.relicCrit + (dualStance ? 0.18f : 0f));
            p.critMult = 1.65f + sCrit * 0.35f + p.relicCritDmg;
            p.dmgReduce = Math.Min(0.68f, (p.form == 3 ? 0.20f : 0f) + sAegis * 0.14f);
            p.scale = 1f + Math.Min(0.28f, (p.age - F.minAge) * 0.006f);
            p.height = F.height * p.scale;
            p.radius = F.radius * p.scale;

            int sOrbit = GetBlessingStack("spirit_swords");
            int want = sOrbit > 0 ? sOrbit + 1 + (HasSynergy("blade_pack_storm") ? 1 : 0) : 0;
            while (orbitSwords.Count < want)
            {
                orbitSwords.Add(new OrbitSwordEntity { id = Uid(), angle = (orbitSwords.Count / (float)Math.Max(1, want)) * GameMath.TAU, x = p.x, y = p.y + 1f, z = p.z });
            }
            if (orbitSwords.Count > want) orbitSwords.RemoveRange(want, orbitSwords.Count - want);
        }

        public int ApplyBlessing(string id)
        {
            BlessingDef def;
            if (player == null || !GameConfig.BLESSING_MAP.TryGetValue(id, out def)) return 0;
            int cur = GetBlessingStack(id);
            int next = Math.Min(def.maxStack, cur + 1);
            player.blessings[id] = next;
            RecalcPlayerStats(player);

            if (id == "titan_vitality")
            {
                float heal = (float)Math.Round(player.maxHp * 0.35f);
                player.hp = Math.Min(player.maxHp, player.hp + heal);
                FloatText(player.x, player.y + player.height + 0.8f, player.z, "生命 +" + (int)heal, "#70ff90", 22, 1.3f);
            }
            else if (id == "eternal_comrades")
            {
                player.cdC = 0f;
                for (int i = 0; i < allies.Count; i++) { allies[i].life += 20f; allies[i].maxLife += 20f; }
            }
            else if (id == "aegis_plating")
            {
                player.shield = Math.Max(player.shield, (float)Math.Round(player.maxHp * 0.15f));
                player.shieldT = 12f;
            }

            Emit(new CombatEvent { type = "formup", x = player.x, y = player.y, z = player.z, radius = 6f, color = 0xffd050 });
            FloatText(player.x, player.y + player.height + 1.2f, player.z, "获得祝福：" + def.name + " Lv." + next, def.color, 24, 1.6f);
            Sfx("blessing_pick");
            CheckSynergies();
            return next;
        }

        private void CheckSynergies()
        {
            bool any = false;
            for (int i = 0; i < GameConfig.BLESSING_SYNERGIES.Length; i++)
            {
                SynergyDef syn = GameConfig.BLESSING_SYNERGIES[i];
                if (HasSynergy(syn.id)) continue;
                bool ok = true;
                for (int j = 0; j < syn.req.Length; j++)
                    if (GetBlessingStack(syn.req[j]) <= 0) { ok = false; break; }
                if (ok)
                {
                    player.synergies[syn.id] = true;
                    any = true;
                    Emit(new CombatEvent { type = "formup", x = player.x, y = player.y, z = player.z, radius = 7.5f, color = 0xffe060 });
                    FloatText(player.x, player.y + player.height + 1.6f, player.z, "羁绊觉醒：" + syn.name + "！", syn.color, 28, 2.4f);
                    Sfx("formup");
                }
            }
            if (any) RecalcPlayerStats(player);
        }

        public float GetGroundY(float x, float z) { return groundHeightFn != null ? groundHeightFn(x, z) : 0f; }

        public CollisionResult ClampPos(ref float x, ref float z, float margin)
        {
            if (isCircleBounds)
            {
                float rMax = Math.Max(2f, boundsRadius - margin);
                float d = GameMath.Hypot(x, z);
                if (d > rMax && d > 1e-5f) { float k = rMax / d; x *= k; z *= k; }
            }
            else
            {
                x = GameMath.Clamp(x, minX + margin, maxX - margin);
                z = GameMath.Clamp(z, minZ + margin, maxZ - margin);
            }
            return YharnamMap.ResolveCircleObstacles(ref x, ref z, margin, obstacles);
        }

        public EnemyEntity ToggleLockOn(float camYaw)
        {
            if (player == null) return null;
            if (lockTarget != null && lockTarget.alive) { lockTarget = null; Sfx("select"); return null; }
            float fx = -(float)Math.Sin(camYaw), fz = -(float)Math.Cos(camYaw);
            EnemyEntity best = null;
            float bestScore = 1e9f;
            for (int i = 0; i < enemies.Count; i++)
            {
                EnemyEntity e = enemies[i];
                if (!EnemyHittable(e)) continue;
                float d = GameMath.DistXZ(e.x, e.z, player.x, player.z);
                if (d > 28f) continue;
                float dx = (e.x - player.x) / Math.Max(0.01f, d), dz = (e.z - player.z) / Math.Max(0.01f, d);
                float score = d - (dx * fx + dz * fz) * 7.5f - (e.boss ? 6f : 0f);
                if (score < bestScore) { bestScore = score; best = e; }
            }
            lockTarget = best;
            if (best != null) Sfx("lock_on");
            return best;
        }

        public bool UseBloodVial()
        {
            if (player == null || player.state == "dead" || player.vialCd > 0f || player.vials <= 0 || player.hp >= player.maxHp) return false;
            player.vials--;
            player.vialCd = 1.0f;
            float heal = (float)Math.Round(player.maxHp * 0.42f);
            player.hp = Math.Min(player.maxHp, player.hp + heal);
            player.hpLag = Math.Max(player.hpLag, player.hp);
            player.rallyPool = 0f; player.rallyT = 0f;
            Sfx("vial");
            Emit(new CombatEvent { type = "heal", x = player.x, y = player.y, z = player.z });
            FloatText(player.x, player.y + player.height + 0.9f, player.z, string.Format("血瓶 +{0} ({1}/{2})", (int)heal, player.vials, player.maxVials), "#ff6880", 22, 1.3f);
            return true;
        }

        public bool TryParry()
        {
            if (player == null || player.state == "dead" || player.parryCd > 0f) return false;
            player.parryT = 0.34f; player.parryCd = 0.88f; player.atk = null;
            Sfx("parry_flash");
            Emit(new CombatEvent { type = "parry_flash", x = player.x, y = player.y + player.height * 0.65f, z = player.z, yaw = player.yaw });

            bool success = false;
            for (int i = 0; i < enemies.Count; i++)
            {
                EnemyEntity e = enemies[i];
                if (!EnemyHittable(e)) continue;
                float d = GameMath.DistXZ(e.x, e.z, player.x, player.z);
                if (d > 6.2f + e.radius) continue;
                float toE = (float)Math.Atan2(e.x - player.x, e.z - player.z);
                if (d > 2.2f && Math.Abs(GameMath.AngleDiff(player.yaw, toE)) > 1.55f) continue;
                if (e.state == "windup" || e.state == "attack" || e.state == "chargeWind" || e.state == "charge" || e.state == "act")
                {
                    success = true;
                    e.parriedT = 2.6f; e.state = "hurt"; e.st = 0f; e.stunDur = 2.6f;
                    e.hasTelegraph = false; e.superArmor = false; e.act = null; e.vx = 0f; e.vz = 0f;
                    e.token = false;
                    Emit(new CombatEvent { type = "parry_success", x = e.x, y = e.y + e.height * 0.6f, z = e.z });
                    FloatText(e.x, e.y + e.height + 0.9f, e.z, "枪反破防！快攻击处决！", "#ffe060", 26, 1.8f);
                }
            }
            for (int i = 0; i < projs.Count; i++)
            {
                ProjEntity q = projs[i];
                if (q.owner != "enemy" || q.dead) continue;
                if (GameMath.DistXZ(q.x, q.z, player.x, player.z) <= 4.4f)
                {
                    success = true;
                    q.owner = "player"; q.vx = -q.vx * 1.65f; q.vz = -q.vz * 1.65f;
                    q.dmg = Math.Max(q.dmg * 1.8f, player.power * 2.5f); q.life = 2.5f; q.hitSet.Clear();
                    Emit(new CombatEvent { type = "parry_success", x = q.x, y = q.y, z = q.z });
                    FloatText(q.x, q.y + 0.8f, q.z, "反弹！", "#88f4ff", 22, 1.1f);
                }
            }
            if (success)
            {
                player.rage = Math.Min(100f, player.rage + 18f);
                player.iframe = Math.Max(player.iframe, 0.55f);
                hitstop = 0.14f; slowT = 0.45f; shake = Math.Max(shake, 0.85f);
                Sfx("parry_success");
            }
            return success;
        }

        public void DeaggroAllYharnam()
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                EnemyEntity e = enemies[i];
                if (!e.alive || !e.engaged) continue;
                e.engaged = false; e.state = "move"; e.st = 0f; e.act = null;
                e.hasTelegraph = false; e.superArmor = false; e.parriedT = 0f;
                e.vx = 0f; e.vz = 0f; e.token = false;
                e.x = e.homeX; e.z = e.homeZ;
                e.y = e.def.fly ? GetGroundY(e.x, e.z) + 3.1f : GetGroundY(e.x, e.z);
            }
            boss = null; lockTarget = null;
            projs.RemoveAll(delegate (ProjEntity q) { return q.owner == "enemy"; });
            hazards.RemoveAll(delegate (HazardEntity h) { return h.owner == "enemy" || h.hurtPlayer; });
        }

        public bool SummonAllies()
        {
            if (player == null || !blessed) return false;
            if (allies.Count > 0 && player.cdC > 0f) return false;
            int sBond = GetBlessingStack("eternal_comrades");
            float dur = GameConst.SUMMON_DURATION + sBond * 20f;
            float baseCd = mode == "yharnam" ? 22f : (mode == "endless" ? GameConst.SUMMON_CD_ENDLESS : GameConst.SUMMON_CD_STORY);
            player.cdC = Math.Max(8f, baseCd * (float)Math.Pow(0.7, sBond));

            float fx = (float)Math.Sin(player.yaw), fz = (float)Math.Cos(player.yaw);
            float rx = (float)Math.Cos(player.yaw), rz = -(float)Math.Sin(player.yaw);

            allies.Clear();
            AllyEntity wang = new AllyEntity { id = Uid(), kind = "wangwang", name = "汪汪警卫", x = player.x - rx * 2.2f - fx * 1.1f, z = player.z - rz * 2.2f - fz * 1.1f, yaw = player.yaw, life = dur, maxLife = dur, cd = 0.45f };
            AllyEntity lect = new AllyEntity { id = Uid(), kind = "lecturer", name = "讲解师", x = player.x + rx * 2.2f - fx * 1.1f, z = player.z + rz * 2.2f - fz * 1.1f, yaw = player.yaw, life = dur, maxLife = dur, cd = 0.75f, nextSkill = "changsha_fire" };
            ClampPos(ref wang.x, ref wang.z, 0.8f); wang.y = GetGroundY(wang.x, wang.z);
            ClampPos(ref lect.x, ref lect.z, 0.8f); lect.y = GetGroundY(lect.x, lect.z);
            allies.Add(wang); allies.Add(lect);

            Sfx("magic"); Sfx("bark");
            Emit(new CombatEvent { type = "ring", x = player.x, y = player.y, z = player.z, radius = 5.5f, color = 0x70e8ff });
            FloatText(player.x, player.y + player.height + 1.3f, player.z, "汪汪警卫 & 讲解师 参战！", "#ffe088", 25, 1.7f);
            return true;
        }

        public void Update(float dt, CombatInput input, float camYaw, bool cutscene = false, bool autoWalk = false)
        {
            if (player == null) return;
            shake = Math.Max(0f, shake - dt * 3.8f);
            flashWhite = Math.Max(0f, flashWhite - dt * 1.6f);
            flashRed = Math.Max(0f, flashRed - dt * 1.3f);
            ultSlash = Math.Max(0f, ultSlash - dt);
            lastHitDirT = Math.Max(0f, lastHitDirT - dt);

            for (int i = floatingTexts.Count - 1; i >= 0; i--)
            {
                floatingTexts[i].life -= dt;
                floatingTexts[i].y += dt * 1.35f;
                if (floatingTexts[i].life <= 0f) floatingTexts.RemoveAt(i);
            }

            if (hitstop > 0f) { hitstop -= dt; return; }

            float worldDt = dt, playerDt = dt;
            if (slowT > 0f) { slowT -= dt; worldDt = dt * 0.35f; playerDt = dt * 0.35f; }
            else if (perfectDodgeT > 0f) { perfectDodgeT -= dt; worldDt = dt * 0.35f; }

            if (lockTarget != null && (!lockTarget.alive || GameMath.DistXZ(lockTarget.x, lockTarget.z, player.x, player.z) > 34f))
                lockTarget = null;

            UpdatePlayer(playerDt, input ?? new CombatInput(), camYaw, cutscene, autoWalk);
            UpdatePassives(worldDt);
            for (int i = 0; i < enemies.Count; i++) UpdateEnemy(enemies[i], worldDt);
            SeparateEnemies();
            for (int i = 0; i < allies.Count; i++) UpdateAlly(allies[i], worldDt);
            for (int i = 0; i < dogs.Count; i++) UpdateDog(dogs[i], worldDt);
            for (int i = 0; i < projs.Count; i++) UpdateProj(projs[i], worldDt);
            for (int i = 0; i < hazards.Count; i++) UpdateHazard(hazards[i], worldDt);
            for (int i = 0; i < pickups.Count; i++) UpdatePickup(pickups[i], worldDt);
            for (int i = 0; i < echoes.Count; i++) UpdateEcho(echoes[i], worldDt);

            enemies.RemoveAll(delegate (EnemyEntity x) { return x.dead; });
            allies.RemoveAll(delegate (AllyEntity x) { return x.dead; });
            dogs.RemoveAll(delegate (DogEntity x) { return x.dead; });
            projs.RemoveAll(delegate (ProjEntity x) { return x.dead; });
            hazards.RemoveAll(delegate (HazardEntity x) { return x.dead; });
            pickups.RemoveAll(delegate (PickupEntity x) { return x.dead; });
            breakables.RemoveAll(delegate (BreakableEntity x) { return x.dead; });
            echoes.RemoveAll(delegate (EchoEntity x) { return x.dead; });
        }

        private void UpdatePlayer(float dt, CombatInput input, float camYaw, bool cutscene, bool autoWalk)
        {
            PlayerState p = player;
            p.t += dt;
            p.cdU = Math.Max(0f, p.cdU - dt); p.cdI = Math.Max(0f, p.cdI - dt);
            p.cdO = Math.Max(0f, p.cdO - dt); p.cdDash = Math.Max(0f, p.cdDash - dt); p.cdC = Math.Max(0f, p.cdC - dt);
            p.stanceCd = Math.Max(0f, p.stanceCd - dt);
            p.invuln = Math.Max(0f, p.invuln - dt); p.iframe = Math.Max(0f, p.iframe - dt);
            p.buffT = Math.Max(0f, p.buffT - dt); p.perfectCritT = Math.Max(0f, p.perfectCritT - dt);
            p.flash = Math.Max(0f, p.flash - dt);
            p.vialCd = Math.Max(0f, p.vialCd - dt); p.parryT = Math.Max(0f, p.parryT - dt); p.parryCd = Math.Max(0f, p.parryCd - dt);
            if (p.rallyT > 0f) p.rallyT = Math.Max(0f, p.rallyT - dt);
            else if (p.rallyPool > 0f) p.rallyPool = Math.Max(0f, p.rallyPool - p.maxHp * 0.48f * dt);
            if (p.invuln <= 0f) p.reviveT = 0f;
            if (p.shieldT > 0f) { p.shieldT -= dt; if (p.shieldT <= 0f) { p.shield = 0f; if (HasSynergy("immortal_wargod")) RecalcPlayerStats(p); } }
            if (HasSynergy("immortal_wargod") && p.state != "dead")
            {
                immortalShieldTimer -= dt;
                if (immortalShieldTimer <= 0f)
                {
                    immortalShieldTimer = 4.0f;
                    float cap = (float)Math.Round(p.maxHp * 0.25f);
                    if (p.shield < cap) { p.shield = Math.Min(cap, p.shield + (float)Math.Round(p.maxHp * 0.08f)); p.shieldT = 10f; RecalcPlayerStats(p); }
                }
            }
            if (p.comboT > 0f) { p.comboT -= dt; if (p.comboT <= 0f) p.combo = 0; }
            p.hpLag = p.hpLag > p.hp ? Math.Max(p.hp, p.hpLag - p.maxHp * 0.45f * dt) : p.hp;

            if (p.state == "dead")
            {
                p.deadT += dt;
                p.vx *= (float)Math.Pow(0.05, dt); p.vz *= (float)Math.Pow(0.05, dt);
                PlayerPhysics(dt);
                if (p.deadT > 1.45f)
                {
                    if (mode == "endless" && p.hearts <= 1)
                    {
                        p.hearts = 0;
                        if (!p.gameOverSent) { p.gameOverSent = true; Emit(new CombatEvent { type = "player_dead" }); if (onPlayerGameOver != null) onPlayerGameOver(); }
                    }
                    else RevivePlayer();
                }
                return;
            }

            if (cutscene)
            {
                p.atk = null;
                if (autoWalk) { p.vx = p.speed * 0.65f; p.vz = 0f; p.yaw = GameMath.PI * 0.5f; }
                else { p.vx = 0f; p.vz = 0f; }
                PlayerPhysics(dt);
                p.state = !p.onGround ? "jump" : (GameMath.Hypot(p.vx, p.vz) > 0.3f ? "run" : "idle");
                return;
            }

            fpsMode = input.fpsMode;
            float aimYaw = camYaw + GameMath.PI;
            float rawX = (input.right ? 1f : 0f) - (input.left ? 1f : 0f);
            float rawZ = (input.down ? 1f : 0f) - (input.up ? 1f : 0f);
            float mvX = 0f, mvZ = 0f;
            if (rawX != 0f || rawZ != 0f)
            {
                float len = GameMath.Hypot(rawX, rawZ);
                float nx = rawX / len, nz = rawZ / len;
                float cy = (float)Math.Cos(camYaw), sy = (float)Math.Sin(camYaw);
                mvX = -nx * cy + nz * sy;
                mvZ = nx * sy + nz * cy;
            }
            bool hasMv = GameMath.Hypot(mvX, mvZ) > 0.05f;

            if (p.state == "hurt")
            {
                p.hurtT -= dt;
                p.vx *= (float)Math.Pow(0.02, dt); p.vz *= (float)Math.Pow(0.02, dt);
                if (p.hurtT <= 0f && p.onGround) p.state = "idle";
            }
            else if (p.state == "dash")
            {
                p.dashT -= dt;
                float spd = p.speed * 2.55f;
                float dYaw = p.hasDashYaw ? p.dashYaw : p.yaw;
                p.vx = (float)Math.Sin(dYaw) * spd; p.vz = (float)Math.Cos(dYaw) * spd;
                if (fpsMode) p.yaw = aimYaw;
                if (p.dashT <= 0f) { p.state = "idle"; p.hasDashYaw = false; p.vx *= 0.35f; p.vz *= 0.35f; }
            }
            else if (p.atk != null)
            {
                MoveDef m = GameConfig.MOVES[p.atk.name];
                if (fpsMode) p.yaw = aimYaw;
                if (m.move > 0f)
                {
                    p.vx = mvX * p.speed * m.move; p.vz = mvZ * p.speed * m.move;
                    if (!fpsMode && hasMv) p.yaw = (float)Math.Atan2(mvX, mvZ);
                }
                else if (p.onGround) { p.vx *= (float)Math.Pow(0.004, dt); p.vz *= (float)Math.Pow(0.004, dt); }
            }
            else
            {
                p.vx = mvX * p.speed; p.vz = mvZ * p.speed;
                if (fpsMode) p.yaw = aimYaw;
                else if (hasMv) p.yaw = (float)Math.Atan2(mvX, mvZ);
                p.state = !p.onGround ? "jump" : (hasMv ? "run" : "idle");
            }

            bool free = p.atk == null && (p.state == "idle" || p.state == "run" || p.state == "jump");
            bool cancel = p.atk != null && GameConfig.MOVES[p.atk.name].hasAct && p.atk.t >= GameConfig.MOVES[p.atk.name].actEnd && p.atk.name != "ult";
            bool lightCancel = p.atk != null && (p.atk.name == "light1" || p.atk.name == "light2" || p.atk.name == "light3" || p.atk.name == "light4" || p.atk.name == "air") && p.atk.t >= GameConfig.MOVES[p.atk.name].actStart;
            bool can = free || cancel;
            bool canSkill = can || lightCancel;
            bool notUlt = p.state != "hurt" && (p.atk == null || p.atk.name != "ult");

            if (input.lockOn) ToggleLockOn(camYaw);
            if (input.transformWeapon && p.stanceCd <= 0f && notUlt) TransformWeaponStance();
            if (input.heal) UseBloodVial();
            if (input.parry && canSkill) TryParry();
            if (input.jump && p.onGround && canSkill) { p.atk = null; p.vy = GameConfig.FORMS[p.form].jumpVel; p.onGround = false; p.state = "jump"; Sfx("jump"); }
            if (input.dash && p.cdDash <= 0f && notUlt)
            {
                p.atk = null;
                if (fpsMode) { p.dashYaw = hasMv ? (float)Math.Atan2(mvX, mvZ) : aimYaw; p.hasDashYaw = true; p.yaw = aimYaw; }
                else { if (hasMv) p.yaw = (float)Math.Atan2(mvX, mvZ); p.dashYaw = p.yaw; p.hasDashYaw = true; }
                int sGale = GetBlessingStack("gale_diapers");
                p.state = "dash"; p.dashT = 0.22f; p.iframe = 0.34f;
                p.cdDash = Math.Max(0.24f, 0.56f * (float)Math.Pow(0.85, sGale));
                Sfx("dash"); OnPlayerDodge();
            }
            if (input.attack) { if (p.atk != null) p.buffer = "J"; else if (free) StartMove(p.onGround ? "light1" : "air"); }
            if (input.heavy && canSkill) StartMove(p.onGround ? "heavy" : "air");
            if (input.whirl && canSkill && p.cdU <= 0f) StartMove("whirl");
            if (input.rise && canSkill && p.form >= 1 && p.cdI <= 0f) StartMove("rise");
            if (input.wave && canSkill && p.form >= 2 && p.cdO <= 0f) StartMove("wave");
            if (input.ult && p.rage >= 100f && notUlt) StartMove("ult");
            if (input.summon && blessed && p.cdC <= 0f && notUlt) SummonAllies();

            if (p.atk != null) ProcessAtk(dt);
            PlayerPhysics(dt);
        }

        private void PlayerPhysics(float dt)
        {
            PlayerState p = player;
            if (!(p.atk != null && p.atk.name == "ult" && p.atk.t < 0.85f)) p.vy += GameConst.GRAV * dt;
            else p.vy = Math.Max(p.vy, 0f) * 0.9f;
            p.x += p.vx * dt; p.y += p.vy * dt; p.z += p.vz * dt;
            ClampPos(ref p.x, ref p.z, p.radius);
            float gy = GetGroundY(p.x, p.z);
            if (p.y <= gy + (p.onGround ? 0.65f : 0.02f) && p.vy <= 0f) { p.y = gy; p.vy = 0f; p.onGround = true; }
            else if (p.y < gy) { p.y = gy; p.vy = Math.Max(0f, p.vy); p.onGround = true; }
            else p.onGround = false;
        }

        private void OnPlayerDodge()
        {
            PlayerState p = player;
            bool danger = false;
            for (int i = 0; i < enemies.Count; i++)
            {
                EnemyEntity e = enemies[i];
                if (!e.alive) continue;
                float r = e.def.range > 0f ? e.def.range : 2.5f;
                if (GameMath.DistXZ(e.x, e.z, p.x, p.z) < r + 1.8f && (e.state == "attack" || e.state == "charge" || (e.state == "windup" && e.st > e.windupT * 0.55f))) { danger = true; break; }
            }
            if (danger && perfectDodgeT <= 0f)
            {
                perfectDodgeT = 1.15f; p.perfectCritT = 3.2f; p.rage = Math.Min(100f, p.rage + 15f);
                Sfx("perfect_dodge");
                Emit(new CombatEvent { type = "perfect_dodge", x = p.x, y = p.y, z = p.z, radius = 5.5f, color = 0x60f0ff });
                FloatText(p.x, p.y + p.height + 1.1f, p.z, "极限闪避！怒气 +15", "#70f4ff", 24, 1.3f);
            }
            int sFrost = GetBlessingStack("frost_nova");
            if (sFrost > 0)
            {
                float r = 4.6f + (sFrost - 1) * 0.7f;
                float dmg = p.power * (1.45f + (sFrost - 1) * 0.65f);
                Sfx("frost");
                Emit(new CombatEvent { type = "frost_nova", x = p.x, y = p.y, z = p.z, radius = r });
                for (int i = 0; i < enemies.Count; i++)
                {
                    EnemyEntity e = enemies[i];
                    if (!e.alive || GameMath.DistXZ(e.x, e.z, p.x, p.z) > r + e.radius) continue;
                    e.slowT = Math.Max(e.slowT, 2.8f);
                    DamageEnemy(e, dmg, e.x - p.x, e.z - p.z, 5f, 2f, 0.45f, false, false, false, "player", "frost");
                }
            }
            int sEcho = GetBlessingStack("phantom_echo");
            if (sEcho > 0)
                echoes.Add(new EchoEntity { id = Uid(), x = p.x, z = p.z, yaw = p.yaw, form = p.form, power = p.power * (2.1f + (sEcho - 1) * 0.85f) });
        }

        private void SoftAim(float maxDist)
        {
            if (lockTarget != null && lockTarget.alive) { player.yaw = (float)Math.Atan2(lockTarget.x - player.x, lockTarget.z - player.z); return; }
            if (fpsMode) return;
            EnemyEntity best = null; float bestD = maxDist;
            for (int i = 0; i < enemies.Count; i++)
            {
                EnemyEntity e = enemies[i];
                if (!EnemyHittable(e)) continue;
                float d = GameMath.DistXZ(e.x, e.z, player.x, player.z);
                if (d < bestD) { bestD = d; best = e; }
            }
            if (best != null) player.yaw = (float)Math.Atan2(best.x - player.x, best.z - player.z);
        }

        private void StartMove(string name)
        {
            MoveDef m = GameConfig.MOVES[name];
            HeroFormDef F = GameConfig.FORMS[player.form];
            if (name != "whirl" && name != "ult") SoftAim(name == "wave" ? 16f : F.reach * player.scale * 1.65f);
            player.atk = new AttackState { name = name, dur = m.dur };
            player.buffer = null;
            if (m.key == "U") player.cdU = m.cd;
            else if (m.key == "I") player.cdI = m.cd;
            else if (m.key == "O") player.cdO = m.cd;
            if (name == "rise") { player.vy = 11.2f; player.onGround = false; }
            if (name == "air") player.vy = Math.Max(player.vy, 3.2f);
            if (name == "ult") { player.rage = 0f; player.invuln = Math.Max(player.invuln, 1.5f); player.vy = 5.5f; Sfx("ult"); FloatText(player.x, player.y + player.height + 1.5f, player.z, "战神之怒！", "#ffd040", 34, 1.5f); }
            if (name == "whirl") Sfx("swing", 1.2f);
        }

        private void ProcessAtk(float dt)
        {
            PlayerState p = player;
            AttackState a = p.atk;
            MoveDef m = GameConfig.MOVES[a.name];
            a.t += dt * p.attackSpeed;

            if (m.hasAct && !a.sfx && a.t >= m.actStart)
            {
                a.sfx = true;
                Sfx("swing", m.heavy ? 1.5f : 0.95f);
                if (m.lunge > 0f) { p.vx = (float)Math.Sin(p.yaw) * m.lunge; p.vz = (float)Math.Cos(p.yaw) * m.lunge; }
                int sBlaze = GetBlessingStack("blazing_slash");
                if (sBlaze > 0 && (a.name == "light1" || a.name == "light2" || a.name == "light3" || a.name == "heavy"))
                {
                    float fx = (float)Math.Sin(p.yaw), fz = (float)Math.Cos(p.yaw);
                    projs.Add(new ProjEntity { id = Uid(), type = "blazing_wave", owner = "player", x = p.x + fx * 1.1f, y = p.y + 1f, z = p.z + fz * 1.1f, vx = fx * 17f, vz = fz * 17f, r = 0.95f, dmg = p.power * (0.65f + (sBlaze - 1) * 0.35f), pierce = true, life = 0.65f, kb = 4.5f, ignite = true });
                }
            }

            if (a.name == "wave" && !a.spawned && a.t >= m.spawnAt)
            {
                a.spawned = true;
                float fx = (float)Math.Sin(p.yaw), fz = (float)Math.Cos(p.yaw);
                projs.Add(new ProjEntity { id = Uid(), type = "wave", owner = "player", x = p.x + fx * 1.4f, y = p.y + 1f, z = p.z + fz * 1.4f, vx = fx * 20f, vz = fz * 20f, r = 1.25f, dmg = p.power * 2.15f, pierce = true, gb = true, life = 1.2f, kb = 8f, ignite = GetBlessingStack("blazing_slash") > 0 });
                Sfx("swing", 1.4f);
            }

            if (a.name == "ult" && !a.spawned && a.t >= m.spawnAt)
            {
                a.spawned = true; flashWhite = 0.72f; shake = 1.45f; ultSlash = 0.55f;
                Emit(new CombatEvent { type = "ult", x = p.x, y = p.y, z = p.z, radius = 14f });
                for (int i = 0; i < enemies.Count; i++)
                {
                    EnemyEntity e = enemies[i];
                    if (EnemyHittable(e) && GameMath.DistXZ(e.x, e.z, p.x, p.z) <= 14.5f)
                        DamageEnemy(e, p.power * 5.2f, e.x - p.x, e.z - p.z, 13f, 7f, 1.1f, true, true, true, "player", null);
                }
            }

            if (m.hasAct && a.t >= m.actStart && a.t <= m.actEnd)
            {
                HeroFormDef F = GameConfig.FORMS[p.form];
                float reach = F.reach * p.scale * m.reach;
                int sPull = a.name == "whirl" ? GetBlessingStack("vortex_pull") : 0;
                for (int i = 0; i < enemies.Count; i++)
                {
                    EnemyEntity e = enemies[i];
                    if (!EnemyHittable(e)) continue;
                    float d = GameMath.DistXZ(e.x, e.z, p.x, p.z);
                    if (sPull > 0 && d < 9.5f && d > 1.2f && !e.boss)
                    {
                        float k = (6.5f + sPull * 2.5f) * dt / d;
                        e.x += (p.x - e.x) * k; e.z += (p.z - e.z) * k;
                    }
                    if (d > reach + e.radius) continue;
                    if (!m.area && Math.Abs(GameMath.AngleDiff(p.yaw, (float)Math.Atan2(e.x - p.x, e.z - p.z))) > m.arc) continue;
                    float lastHit;
                    if (a.hits.TryGetValue(e.id, out lastHit))
                    {
                        if (m.multi <= 0f || a.t - lastHit < m.multi) continue;
                    }
                    a.hits[e.id] = a.t;
                    PlayerHitEnemy(e, m);
                }
                for (int i = 0; i < breakables.Count; i++)
                {
                    BreakableEntity b = breakables[i];
                    if (!b.dead && GameMath.DistXZ(b.x, b.z, p.x, p.z) <= reach + b.radius) SmashBreakable(b);
                }
            }

            if (a.t >= a.dur)
            {
                string buf = p.buffer;
                p.atk = null; p.buffer = null;
                if (buf == "J" && m.next != null && (m.next != "light4" || p.form >= 3)) StartMove(m.next);
                else if (p.onGround) p.state = "idle";
            }
        }

        public bool TransformWeaponStance()
        {
            PlayerState p = player;
            if (p == null || p.state == "dead" || p.state == "hurt" || p.stanceCd > 0f) return false;
            p.weaponStance = 1 - p.weaponStance;
            p.stanceCd = 0.45f;
            RecalcPlayerStats(p);
            bool dual = p.weaponStance == 1;
            Sfx("transform", dual ? 1.15f : 0.88f);
            shake = Math.Max(shake, 0.35f);
            Emit(new CombatEvent { type = "transform_slash", x = p.x, y = p.y, z = p.z, yaw = p.yaw, color = dual ? 0xff2848 : 0xffc840 });
            FloatText(p.x, p.y + p.height + 1.0f, p.z, dual ? "变形斩 · 疾风血刃！" : "变形斩 · 战神巨剑！", dual ? "#ff6884" : "#ffd860", 24, 1.3f);
            float reach = GameConfig.FORMS[p.form].reach * p.scale * 1.15f;
            for (int i = 0; i < enemies.Count; i++)
            {
                EnemyEntity e = enemies[i];
                if (!EnemyHittable(e) || GameMath.DistXZ(e.x, e.z, p.x, p.z) > reach + e.radius) continue;
                DamageEnemy(e, p.power * 1.35f, e.x - p.x, e.z - p.z, dual ? 5.5f : 10.5f, 3.5f, 0.45f, !dual, !dual, dual, "player", null);
            }
            return true;
        }

        private void PlayerHitEnemy(EnemyEntity e, MoveDef m)
        {
            PlayerState p = player;
            bool dual = p.weaponStance == 1;
            bool crit = p.perfectCritT > 0f || GameMath.Rand(0f, 1f) < p.critChance;
            float dmg = p.power * m.mult * (dual ? 0.78f : 1f) * (crit ? p.critMult : 1f) * GameMath.Rand(0.92f, 1.08f);
            int sExec = GetBlessingStack("executioner");
            if (sExec > 0 && e.hp / e.maxHp < 0.35f) dmg *= 1f + 0.45f * sExec;
            string res = DamageEnemy(e, dmg, e.x - p.x, e.z - p.z, m.kb * (dual ? 0.65f : 1f), m.kby, m.stun, m.gb, m.heavy, crit, "player", null);
            if (res != "blocked")
            {
                if (dual && p.hp < p.maxHp)
                    p.hp = Math.Min(p.maxHp, p.hp + Math.Max(1f, dmg * 0.05f));
                int sFury = GetBlessingStack("fury_core");
                p.rage = Math.Min(100f, p.rage + (m.rage > 0f ? m.rage : 5f) * (1f + sFury * 0.35f));
                p.combo++; p.comboT = 2.4f; if (p.combo > p.maxCombo) p.maxCombo = p.combo;
                hitstop = Math.Max(hitstop, m.hitstop > 0f ? m.hitstop : (crit ? 0.055f : 0.032f));
                if (m.shake > 0f) shake = Math.Max(shake, m.shake);
                float pitch = 1f + Math.Min(0.45f, p.combo * 0.025f);
                Sfx(m.heavy || crit ? "heavyhit" : "hit", pitch);
                OnPlayerDamageDealt(e, dmg);
            }
            else hitstop = Math.Max(hitstop, 0.035f);
        }

        public void OnPlayerDamageDealt(EnemyEntity target, float dmg)
        {
            PlayerState p = player;
            if (p.rallyPool > 0f && p.hp < p.maxHp)
            {
                float ra = Math.Min(p.rallyPool, Math.Max(1f, dmg * 0.42f));
                ra = Math.Min(ra, p.maxHp - p.hp);
                if (ra > 0f) { p.hp = Math.Min(p.maxHp, p.hp + ra); p.rallyPool = Math.Max(0f, p.rallyPool - ra); }
            }
            int sVamp = GetBlessingStack("vampiric_blade");
            if (sVamp > 0 && p.hp < p.maxHp)
            {
                float heal = Math.Min(p.maxHp * 0.06f, Math.Max(1f, dmg * (0.08f + (sVamp - 1) * 0.05f)));
                p.hp = Math.Min(p.maxHp, p.hp + heal);
            }
            if (HasSynergy("crimson_frost") && target != null && target.slowT > 0f && p.hp < p.maxHp)
            {
                p.hp = Math.Min(p.maxHp, p.hp + Math.Max(2f, (float)Math.Round(p.maxHp * 0.04f)));
                Emit(new CombatEvent { type = "frost_nova", x = target.x, y = target.y, z = target.z, radius = 2.8f });
            }
            int sBolt = GetBlessingStack("chain_lightning");
            if (sBolt > 0 && target != null && GameMath.Rand(0f, 1f) < Math.Min(0.75f, 0.32f + (sBolt - 1) * 0.1f))
                TriggerChainLightning(target, 2 + sBolt, p.power * (1.05f + (sBolt - 1) * 0.45f));
        }

        private void TriggerChainLightning(EnemyEntity first, int bounces, float dmg)
        {
            List<float[]> pts = new List<float[]>();
            pts.Add(new float[] { first.x, first.y + first.height * 0.6f, first.z });
            HashSet<int> hit = new HashSet<int>(); hit.Add(first.id);
            EnemyEntity cur = first;
            for (int i = 0; i < bounces; i++)
            {
                EnemyEntity next = null; float bestD = 9f;
                for (int j = 0; j < enemies.Count; j++)
                {
                    EnemyEntity e = enemies[j];
                    if (!e.alive || hit.Contains(e.id)) continue;
                    float d = GameMath.DistXZ(e.x, e.z, cur.x, cur.z);
                    if (d < bestD) { bestD = d; next = e; }
                }
                if (next == null) break;
                hit.Add(next.id);
                pts.Add(new float[] { next.x, next.y + next.height * 0.6f, next.z });
                DamageEnemy(next, dmg, next.x - cur.x, next.z - cur.z, 3.5f, 0f, 0.25f, false, false, false, "player", "lightning");
                cur = next;
            }
            if (pts.Count >= 2) { Sfx("lightning"); Emit(new CombatEvent { type = "lightning_chain", points = pts }); }
        }

        private void UpdatePassives(float dt)
        {
            PlayerState p = player;
            if (p == null || p.state == "dead") return;
            int sOrbit = GetBlessingStack("spirit_swords");
            if (sOrbit > 0 && orbitSwords.Count > 0)
            {
                float spinSpd = 3.2f + (sOrbit - 1) * 0.55f;
                for (int i = 0; i < orbitSwords.Count; i++)
                {
                    OrbitSwordEntity sw = orbitSwords[i];
                    sw.angle += spinSpd * dt;
                    sw.x = p.x + (float)Math.Cos(sw.angle) * sw.radius;
                    sw.y = p.y + 1.05f + (float)Math.Sin(p.t * 4f + i) * 0.14f;
                    sw.z = p.z + (float)Math.Sin(sw.angle) * sw.radius;
                    for (int j = 0; j < enemies.Count; j++)
                    {
                        EnemyEntity e = enemies[j];
                        if (!EnemyHittable(e) || GameMath.DistXZ(sw.x, sw.z, e.x, e.z) > 1.05f + e.radius) continue;
                        float last; if (sw.hitMap.TryGetValue(e.id, out last) && p.t - last < 0.42f) continue;
                        sw.hitMap[e.id] = p.t;
                        DamageEnemy(e, p.power * (0.72f + (sOrbit - 1) * 0.28f), e.x - p.x, e.z - p.z, 3.5f, 0f, 0.18f, false, false, false, "player", "spirit");
                        Sfx("hit");
                    }
                }
            }
            int sMeteor = GetBlessingStack("meteor_strike");
            if (sMeteor > 0)
            {
                meteorTimer -= dt;
                if (meteorTimer <= 0f)
                {
                    List<EnemyEntity> alive = enemies.FindAll(delegate (EnemyEntity e) { return e.alive; });
                    if (alive.Count > 0)
                    {
                        meteorTimer = Math.Max(1.5f, 4.1f - (sMeteor - 1) * 0.72f);
                        EnemyEntity tgt = GameMath.Choose(alive);
                        float r = 3.6f + (sMeteor - 1) * 0.45f;
                        Sfx("meteor");
                        Emit(new CombatEvent { type = "meteor", x = tgt.x, y = tgt.y, z = tgt.z, radius = r });
                        hazards.Add(MakeHazard("meteor", tgt.x, tgt.z, r, r, 0.36f, 0.45f, 0f, p.power * (2.6f + (sMeteor - 1) * 0.9f), false, true, "player", "fire"));
                    }
                }
            }
        }

        private void UpdateEcho(EchoEntity ec, float dt)
        {
            ec.t += dt;
            if (ec.t >= ec.dur)
            {
                ec.dead = true;
                Sfx("heavyhit");
                Emit(new CombatEvent { type = "ring", x = ec.x, y = GetGroundY(ec.x, ec.z), z = ec.z, radius = 4.6f, color = 0xffd050 });
                for (int i = 0; i < enemies.Count; i++)
                {
                    EnemyEntity e = enemies[i];
                    if (e.alive && GameMath.DistXZ(e.x, e.z, ec.x, ec.z) <= 4.6f + e.radius)
                        DamageEnemy(e, ec.power, e.x - ec.x, e.z - ec.z, 9f, 5f, 0.5f, true, true, false, "player", null);
                }
            }
        }

        public bool HurtPlayer(float dmg, float srcX, float srcZ, bool noStun = false, float kb = 6f, float kby = 4.2f, float stun = 0.28f)
        {
            PlayerState p = player;
            if (p == null || p.state == "dead" || p.invuln > 0f || p.iframe > 0f || godMode) return false;
            dmg = Math.Max(1f, (float)Math.Round(dmg * (1f - p.dmgReduce)));

            int sThorns = GetBlessingStack("thorns_nova");
            if (sThorns > 0)
            {
                Emit(new CombatEvent { type = "ring", x = p.x, y = p.y, z = p.z, radius = 5.4f, color = 0xffe480 });
                for (int i = 0; i < enemies.Count; i++)
                {
                    EnemyEntity e = enemies[i];
                    if (e.alive && GameMath.DistXZ(e.x, e.z, p.x, p.z) <= 5.4f + e.radius)
                        DamageEnemy(e, p.power * (1.75f + (sThorns - 1) * 0.8f), e.x - p.x, e.z - p.z, 10f, 5f, 0.5f, true, false, false, "player", null);
                }
            }
            if (p.shield > 0f)
            {
                float ab = Math.Min(p.shield, dmg); p.shield -= ab; dmg -= ab;
                Emit(new CombatEvent { type = "ring", x = p.x, y = p.y, z = p.z, radius = 2.2f, color = 0x70d8ff });
                if (dmg <= 0f) { Sfx("shield"); p.invuln = 0.28f; return true; }
            }

            p.hp -= dmg;
            p.rallyPool = Math.Min(p.maxHp * 0.65f, p.rallyPool + dmg);
            p.rallyT = 3.8f;
            p.flash = 0.14f;
            lastHitSrcX = srcX; lastHitSrcZ = srcZ; lastHitDirT = 0.65f;
            FloatText(p.x, p.y + p.height + 0.6f, p.z, "-" + (int)dmg, "#ff4a4a", 23, 0.9f);
            Sfx("hurt"); shake = Math.Max(shake, 0.65f); flashRed = 0.35f;
            p.rage = Math.Min(100f, p.rage + 6f); p.combo = 0;

            if (p.hp <= 0f)
            {
                p.hp = 0f; p.state = "dead"; p.deadT = 0f; p.atk = null; p.deaths++; p.vy = 6.5f; p.shield = 0f;
                Sfx("die");
                if (onPlayerDied != null) onPlayerDied();
                slowT = 0.7f;
                FloatText(p.x, p.y + p.height + 1f, p.z, p.form == 0 ? "哇——！" : "倒下了……", "#ff8080", 26, 1.4f);
                return true;
            }
            p.invuln = 0.45f;
            if (!noStun)
            {
                p.atk = null; p.state = "hurt"; p.hurtT = stun;
                float dx = p.x - srcX, dz = p.z - srcZ, d = Math.Max(0.01f, GameMath.Hypot(dx, dz));
                p.vx = (dx / d) * kb; p.vz = (dz / d) * kb; p.vy = kby; p.onGround = false;
            }
            return true;
        }

        private void RevivePlayer()
        {
            PlayerState p = player;
            int oldForm = p.form;
            p.age = Math.Max(0, p.age - 1);
            if (mode == "endless") p.hearts = Math.Max(1, p.hearts - 1);
            RecalcPlayerStats(p);
            p.hp = p.maxHp; p.hpLag = p.maxHp; p.rallyPool = 0f; p.rallyT = 0f;
            p.state = "idle"; p.invuln = mode == "endless" ? 6f : 10f; p.reviveT = p.invuln;
            p.vx = p.vy = p.vz = 0f;
            Sfx("revive"); Sfx("agedown");
            Emit(new CombatEvent { type = "ring", x = p.x, y = p.y, z = p.z, radius = 9f, color = 0xffe080 });
            for (int i = 0; i < enemies.Count; i++)
            {
                EnemyEntity e = enemies[i];
                if (e.alive && GameMath.DistXZ(e.x, e.z, p.x, p.z) < 9.5f)
                    DamageEnemy(e, 0f, e.x - p.x, e.z - p.z, 14f, 6f, 0.9f, true, false, false, "revive", null);
            }
            projs.RemoveAll(delegate (ProjEntity q) { return q.owner == "enemy"; });
            if (p.form < oldForm && onFormUp != null) onFormUp("退化为「" + GameConfig.FORMS[p.form].name + "」……", "年龄下降，能力衰退", "#a0a8ff");
        }

        public void GainAge(int n)
        {
            PlayerState p = player;
            int oldForm = p.form;
            float ratio = p.maxHp > 0f ? p.hp / p.maxHp : 1f;
            p.age += n;
            RecalcPlayerStats(p);
            p.hp = Math.Min(p.maxHp, (float)Math.Round(ratio * p.maxHp + p.maxHp * 0.03f * n));
            FloatText(p.x, p.y + p.height + 0.9f, p.z, "+" + n + " 岁", "#ffd040", 23, 1.1f);
            if (p.form > oldForm)
            {
                p.hp = p.maxHp; Sfx("formup"); flashWhite = 0.45f;
                Emit(new CombatEvent { type = "formup", x = p.x, y = p.y, z = p.z, radius = 8.5f, color = 0xffd040 });
                HeroFormDef F = GameConfig.FORMS[p.form];
                if (onFormUp != null) onFormUp("成长为「" + F.name + "」！", F.unlockText, "#ffd040");
            }
            else Sfx("ageup");
        }

        private void UpdateAlly(AllyEntity a, float dt)
        {
            PlayerState p = player;
            a.t += dt; a.life -= dt; a.cd -= dt; a.castT = Math.Max(0f, a.castT - dt);
            if (a.castT <= 0f) a.castSkill = null;
            if (a.life <= 0f) { a.dead = true; return; }

            float side = a.kind == "wangwang" ? -1f : 1f;
            float rx = (float)Math.Cos(p.yaw), rz = -(float)Math.Sin(p.yaw);
            float fx = (float)Math.Sin(p.yaw), fz = (float)Math.Cos(p.yaw);
            float tx = p.x + side * rx * 2.4f - fx * 1.2f;
            float tz = p.z + side * rz * 2.4f - fz * 1.2f;
            float dx = tx - a.x, dz = tz - a.z, d = GameMath.Hypot(dx, dz);
            if (d > 0.6f) { float spd = Math.Min(d * 3.5f, p.speed * 1.25f); a.vx = (dx / d) * spd; a.vz = (dz / d) * spd; a.x += a.vx * dt; a.z += a.vz * dt; }
            else { a.vx = 0f; a.vz = 0f; }
            ClampPos(ref a.x, ref a.z, 0.8f); a.y = GetGroundY(a.x, a.z);

            EnemyEntity target = null; float best = 22f;
            for (int i = 0; i < enemies.Count; i++)
            {
                EnemyEntity e = enemies[i];
                if (!EnemyHittable(e)) continue;
                float ed = GameMath.DistXZ(e.x, e.z, a.x, a.z);
                if (ed < best) { best = ed; target = e; }
            }
            a.yaw = target != null ? (float)Math.Atan2(target.x - a.x, target.z - a.z) : p.yaw;

            if (a.kind == "wangwang" && target != null && a.cd <= 0f)
            {
                int sPack = GetBlessingStack("sword_dog_pack");
                int sAlpha = GetBlessingStack("alpha_blade_hound");
                a.cd = Math.Max(1.25f, 2.55f / (1f + sPack * 0.16f));
                a.castT = 0.65f; a.castSkill = "summon"; a.summonCount++;
                int cap = GameConst.MAX_ACTIVE_DOGS + sPack * 2;
                int count = 1 + sPack;
                int alphaInt = sAlpha > 0 ? Math.Max(1, 3 - sAlpha) : 5;
                bool spawnAlpha = (sAlpha > 0 && a.summonCount == 1) || (a.summonCount % alphaInt == 0);
                for (int i = 0; i < count && dogs.Count < cap; i++)
                {
                    bool alpha = spawnAlpha && i == 0;
                    dogs.Add(new DogEntity { id = Uid(), isAlpha = alpha, x = a.x + (float)Math.Sin(a.yaw) * 1.4f + GameMath.Rand(-0.8f, 0.8f), y = a.y, z = a.z + (float)Math.Cos(a.yaw) * 1.4f + GameMath.Rand(-0.8f, 0.8f), yaw = a.yaw, life = alpha ? 16f : 11f, slashesLeft = alpha ? 12 : 7 });
                }
                Sfx("bark");
                FloatText(a.x, a.y + 2.4f, a.z, spawnAlpha ? "去吧，剑圣犬王！" : "汪汪警卫：去吧，含剑狗！", "#60d4ff", 22, 1.5f);
            }
            else if (a.kind == "lecturer" && target != null && a.cd <= 0f)
            {
                a.cd = 3.2f; a.castT = 0.75f;
                if (a.nextSkill == "changsha_fire")
                {
                    a.castSkill = "changsha_fire"; a.nextSkill = "yellow_river";
                    int sFire = GetBlessingStack("inferno_changsha");
                    float r = 4.2f * (1f + sFire * 0.45f);
                    float dmg = p.power * (1.25f + sFire * 0.65f);
                    Sfx("changsha_fire");
                    Emit(new CombatEvent { type = "changsha_fire", x = target.x, y = target.y, z = target.z, radius = r });
                    FloatText(a.x, a.y + 2.6f, a.z, "讲解师：长沙火！", "#ff7838", 26, 1.6f);
                    HazardEntity h = MakeHazard("changsha_fire", target.x, target.z, r, r * 2f, 0f, 3.8f + sFire * 1.2f, 0f, dmg, false, true, "ally", "fire");
                    h.tick = 0.5f; hazards.Add(h);
                }
                else
                {
                    a.castSkill = "yellow_river"; a.nextSkill = "changsha_fire";
                    int sWater = GetBlessingStack("deluge_yellow_river");
                    float dmg = p.power * (1.55f + sWater * 0.55f);
                    float[] angs = sWater > 0 ? new float[] { -0.32f, 0f, 0.32f } : new float[] { 0f };
                    Sfx("yellow_river"); shake = Math.Max(shake, 0.5f);
                    Emit(new CombatEvent { type = "yellow_river", x = a.x, y = a.y, z = a.z, yaw = a.yaw });
                    FloatText(a.x, a.y + 2.6f, a.z, "讲解师：黄河水！", "#48dcff", 26, 1.7f);
                    for (int k = 0; k < angs.Length; k++)
                    {
                        float yaw = a.yaw + angs[k];
                        float wfx = (float)Math.Sin(yaw), wfz = (float)Math.Cos(yaw);
                        HazardEntity h = MakeHazard("yellow_river", a.x + wfx * 1.6f, a.z + wfz * 1.6f, 2.8f, 5.0f + sWater * 0.5f, 0f, 1.25f, 0f, dmg, false, true, "ally", "water");
                        h.yaw = yaw; h.vx = wfx * 14.5f; h.vz = wfz * 14.5f; h.kb = 12.5f; h.kby = 3.8f;
                        hazards.Add(h);
                    }
                }
            }
        }

        private void ApplyElement(EnemyEntity enemy, string elem, float dur)
        {
            if (enemy == null || !enemy.alive) return;
            int sCat = GetBlessingStack("elemental_cataclysm");
            if (elem == "fire")
            {
                enemy.burnT = Math.Max(enemy.burnT, dur);
                if (enemy.soakedT > 0f) { enemy.soakedT = 0f; TriggerSteamExplosion(enemy.x, enemy.z, sCat); }
            }
            else if (elem == "water")
            {
                enemy.soakedT = Math.Max(enemy.soakedT, dur);
                if (GetBlessingStack("deluge_yellow_river") > 0) enemy.slowT = Math.Max(enemy.slowT, 3.2f);
                if (enemy.burnT > 0f) { enemy.burnT = 0f; TriggerSteamExplosion(enemy.x, enemy.z, sCat); }
            }
        }

        private void TriggerSteamExplosion(float x, float z, int sCat)
        {
            bool syn = HasSynergy("steam_apocalypse");
            float r = (5.0f + sCat * 2.0f) * (syn ? 1.9f : 1f);
            float dmg = player.power * (2.5f + sCat * 1.6f) * (syn ? 2.2f : 1f);
            Sfx("steam_burst"); shake = Math.Max(shake, syn ? 1.15f : 0.85f);
            Emit(new CombatEvent { type = "steam_burst", x = x, y = GetGroundY(x, z), z = z, radius = r });
            FloatText(x, GetGroundY(x, z) + 2.5f, z, syn ? "蒸腾天灾！！" : "水火蒸腾爆裂！！", syn ? "#ff9048" : "#fff0a8", syn ? 30 : 26, 1.45f);
            hazards.Add(MakeHazard("steam_burst", x, z, r, r * 2f, 0f, syn ? 0.75f : 0.45f, 0f, 0f, false, false, "ally", null));
            for (int i = 0; i < enemies.Count; i++)
            {
                EnemyEntity e = enemies[i];
                if (!EnemyHittable(e) || GameMath.DistXZ(e.x, e.z, x, z) > r + e.radius) continue;
                e.vulnT = Math.Max(e.vulnT, 5.5f + sCat * 2f);
                if (syn) e.burnT = Math.Max(e.burnT, 6.0f);
                DamageEnemy(e, dmg, e.x - x, e.z - z, 9.5f, 6f, 0.65f, true, true, true, "ally", "steam");
            }
        }

        private void UpdateDog(DogEntity dog, float dt)
        {
            PlayerState p = player;
            dog.t += dt; dog.life -= dt;
            dog.slashT = Math.Max(0f, dog.slashT - dt); dog.slashCd = Math.Max(0f, dog.slashCd - dt);
            if (dog.life <= 0f || dog.slashesLeft <= 0) { dog.dead = true; return; }
            EnemyEntity tgt = null; float best = 30f;
            for (int i = 0; i < enemies.Count; i++)
            {
                EnemyEntity e = enemies[i];
                if (!EnemyHittable(e)) continue;
                float d = GameMath.DistXZ(e.x, e.z, dog.x, dog.z);
                if (d < best) { best = d; tgt = e; }
            }
            int sPack = GetBlessingStack("sword_dog_pack");
            int sAlpha = GetBlessingStack("alpha_blade_hound");
            float spd = (dog.isAlpha ? 12.5f : 14.2f) * (1f + sPack * 0.12f);
            if (tgt != null)
            {
                float dx = tgt.x - dog.x, dz = tgt.z - dog.z, d = Math.Max(0.01f, GameMath.Hypot(dx, dz));
                dog.yaw = (float)Math.Atan2(dx, dz);
                float range = (dog.isAlpha ? 2.7f : 1.95f) + tgt.radius;
                if (d > range * 0.78f) { dog.state = "chase"; dog.x += (dx / d) * spd * dt; dog.z += (dz / d) * spd * dt; }
                else if (dog.slashCd <= 0f)
                {
                    bool synDog = HasSynergy("blade_pack_storm");
                    dog.slashesLeft--; dog.slashT = 0.34f;
                    dog.slashCd = Math.Max(0.20f, ((dog.isAlpha ? 0.68f : 0.58f) / (1f + sPack * 0.18f)) * (synDog ? 0.62f : 1f));
                    dog.state = (dog.isAlpha || synDog) ? "spin" : "slash";
                    float slashR = dog.isAlpha ? 3.5f + sAlpha * 0.5f : (synDog ? 2.85f : 2.3f);
                    float dmg = p.power * (dog.isAlpha ? 1.85f + sAlpha * 0.45f : 0.98f) * (1f + sPack * 0.30f);
                    Sfx("bark"); Sfx("swing", dog.isAlpha ? 1.35f : 0.85f);
                    Emit(new CombatEvent { type = "dog_slash", x = dog.x, y = dog.y, z = dog.z, yaw = dog.yaw, isAlpha = dog.isAlpha || synDog });
                    for (int i = 0; i < enemies.Count; i++)
                    {
                        EnemyEntity e = enemies[i];
                        if (!EnemyHittable(e) || GameMath.DistXZ(e.x, e.z, dog.x, dog.z) > slashR + e.radius) continue;
                        bool crit = dog.isAlpha || (synDog && GameMath.Rand(0f, 1f) < 0.35f);
                        DamageEnemy(e, dmg, e.x - dog.x, e.z - dog.z, dog.isAlpha ? 8.5f : 5f, dog.isAlpha ? 4.5f : 2.2f, 0.35f, dog.isAlpha || synDog, false, crit, "ally", null);
                        if (dog.isAlpha) ApplyElement(e, "fire", 3.5f);
                        if (synDog && crit) Emit(new CombatEvent { type = "ring", x = e.x, y = e.y, z = e.z, radius = 2.8f, color = 0x78ffe8 });
                    }
                }
            }
            else
            {
                float ang = dog.t * 2.2f + dog.id;
                float tx = p.x + (float)Math.Cos(ang) * 3f, tz = p.z + (float)Math.Sin(ang) * 3f;
                float dx = tx - dog.x, dz = tz - dog.z, d = Math.Max(0.01f, GameMath.Hypot(dx, dz));
                dog.state = "chase"; dog.yaw = (float)Math.Atan2(dx, dz);
                dog.x += (dx / d) * Math.Min(spd * 0.75f, d * 3f) * dt; dog.z += (dz / d) * Math.Min(spd * 0.75f, d * 3f) * dt;
            }
            ClampPos(ref dog.x, ref dog.z, 0.7f); dog.y = GetGroundY(dog.x, dog.z);
        }

        public EnemyEntity SpawnEnemy(string type, float x, float z, bool instant = false, bool elite = false, string affix = null, float hpMult = 1f, float dmgMult = 1f, float aggroRadius = 0f, string bossTitle = null, bool deferBossBar = false, bool noAge = false)
        {
            EnemyDef d;
            if (!GameConfig.EDEFS.TryGetValue(type, out d)) return null;
            float tHp, tDmg;
            GameConfig.EnemyTier(player != null ? player.age : 0, out tHp, out tDmg);
            float waveMult = mode == "endless" ? (1f + (waveNum - 1) * 0.14f) : GameConfig.STAGE_MULT[GameMath.ClampInt(stageIdx, 0, GameConfig.STAGE_MULT.Length - 1)];
            EliteAffixDef af = null;
            if (affix != null) GameConfig.ELITE_AFFIXES.TryGetValue(affix, out af);
            bool isElite = elite || af != null;
            float eHpM = af != null ? af.hpMult : (isElite ? 1.65f : 1f);
            float eDmgM = af != null ? af.dmgMult : (isElite ? 1.25f : 1f);
            float eSpdM = af != null ? af.spdMult : 1f;
            float eScM = af != null ? af.scaleMult : (isElite ? 1.14f : 1f);

            float maxHp = (float)Math.Round(d.hp * tHp * waveMult * diff.hp * eHpM * hpMult);
            float maxSh = af != null && af.shieldRatio > 0f ? (float)Math.Round(maxHp * af.shieldRatio) : 0f;
            float gy = GetGroundY(x, z);
            EnemyEntity e = new EnemyEntity
            {
                id = Uid(), type = type, def = d, x = x, y = d.fly ? gy + 3.1f : gy, z = z,
                homeX = x, homeZ = z, aggroRadius = aggroRadius, engaged = aggroRadius <= 0f,
                yaw = player != null ? (float)Math.Atan2(player.x - x, player.z - z) : 0f,
                hp = maxHp, maxHp = maxHp, shield = maxSh, maxShield = maxSh,
                dmg = d.dmg * 1.15f * tDmg * (mode == "endless" ? (1f + (waveNum - 1) * 0.06f) : waveMult) * diff.dmg * eDmgM * dmgMult,
                speed = d.speed * diff.spd * eSpdM * GameMath.Rand(0.92f, 1.08f),
                scale = d.scale * eScM, radius = d.radius * eScM, height = d.height * eScM,
                state = instant ? "move" : "spawn", t = GameMath.Rand(0f, 10f), seed = GameMath.Rand(0f, 10f),
                cdT = GameMath.Rand(0.35f, 1.15f), onGround = !d.fly, noAge = noAge,
                elite = isElite, affix = af != null ? af.id : null, boss = d.boss,
                windupT = d.windup > 0f ? d.windup : 0.5f, bossTitle = bossTitle ?? d.name,
            };
            ClampPos(ref e.x, ref e.z, e.radius);
            enemies.Add(e);
            if (d.boss && !deferBossBar) boss = e;
            return e;
        }

        private bool EnemyHittable(EnemyEntity e)
        {
            return e != null && e.alive && e.state != "dead" && !(e.state == "spawn" && e.st < 0.3f) && e.invulnT <= 0f && e.alpha > 0.3f;
        }

        private bool TakeToken(EnemyEntity e)
        {
            if (e.token) return true;
            int cnt = 0;
            for (int i = 0; i < enemies.Count; i++) if (enemies[i].token && enemies[i].alive) cnt++;
            if (cnt < diff.tokens) { e.token = true; return true; }
            return false;
        }

        public string DamageEnemy(EnemyEntity e, float dmg, float dirX, float dirZ, float kb, float kby, float stun, bool gb, bool heavy, bool crit, string src, string elem)
        {
            if (!EnemyHittable(e)) return "miss";
            if (e.state == "pile") { e.hp = 0f; KillEnemy(e, src); return "kill"; }

            if (e.def.block && dmg > 0f && (e.state == "move" || e.state == "recover" || e.state == "spawn"))
            {
                float incYaw = (float)Math.Atan2(-dirX, -dirZ);
                if (Math.Abs(GameMath.AngleDiff(e.yaw, incYaw)) < 1.05f)
                {
                    if (!gb) { e.hp -= dmg * 0.12f; Sfx("block"); FloatText(e.x, e.y + e.height + 0.5f, e.z, "格挡", "#a0b8ff", 17, 0.7f); if (e.hp <= 0f) { KillEnemy(e, src); return "kill"; } return "blocked"; }
                    FloatText(e.x, e.y + e.height + 0.8f, e.z, "破防！", "#ffd040", 22, 0.9f); Sfx("block");
                }
            }

            bool isRiposte = false;
            if (e.parriedT > 0f && src == "player" && dmg > 0f)
            {
                isRiposte = true; e.parriedT = 0f; dmg *= 3.2f;
                if (player != null)
                {
                    float heal = (float)Math.Round(player.rallyPool + player.maxHp * 0.12f);
                    player.hp = Math.Min(player.maxHp, player.hp + heal);
                    player.rallyPool = 0f; player.rallyT = 0f; player.rage = Math.Min(100f, player.rage + 22f);
                }
                hitstop = 0.14f; shake = Math.Max(shake, 1.1f); Sfx("riposte");
                Emit(new CombatEvent { type = "riposte", x = e.x, y = e.y + e.height * 0.6f, z = e.z });
                FloatText(e.x, e.y + e.height + 1f, e.z, "内脏暴击处决！" + (int)dmg, "#ff4868", 30, 1.8f);
            }

            if (e.vulnT > 0f) dmg *= 1.35f;
            if (dmg > 0f)
            {
                if (e.shield > 0f) { float ab = Math.Min(e.shield, dmg); e.shield -= ab; dmg -= ab; }
                e.hp -= dmg; e.flash = 0.11f;
                if (!isRiposte)
                {
                    string col = elem == "fire" ? "#ff7030" : (elem == "water" ? "#50d8ff" : (elem == "steam" ? "#fff0a0" : (elem == "lightning" ? "#88f0ff" : (crit ? "#ffd040" : "#ffffff"))));
                    FloatText(e.x, e.y + e.height + 0.35f + e.hover, e.z, ((int)Math.Round(dmg)) + (crit ? "!" : ""), col, crit ? 26 : 19, 0.85f);
                }
                Emit(new CombatEvent { type = "hit", x = e.x, y = e.y + e.height * 0.55f, z = e.z, crit = crit || isRiposte, heavy = heavy || isRiposte });
            }

            if (e.hp <= 0f)
            {
                if (e.def.reassemble && !e.reassembled) { e.hp = 1f; e.state = "pile"; e.st = 0f; e.vx = e.vz = 0f; e.token = false; return "hit"; }
                KillEnemy(e, src); return "kill";
            }

            if (e.boss && e.phase == 1 && e.hp <= e.maxHp * 0.50f)
            {
                e.phase = 2;
                e.speed *= 1.18f;
                e.dmg *= 1.18f;
                e.flash = 0.25f;
                shake = Math.Max(shake, 1.05f);
                Sfx("roar", 0.85f);
                Emit(new CombatEvent { type = "boss_phase2", x = e.x, y = e.y, z = e.z, radius = 7.5f, color = 0xd81830 });
                FloatText(e.x, e.y + e.height + 1.4f, e.z, "狂暴二阶段！", "#ff4058", 30, 2.0f);
            }

            bool stagger = true;
            if (e.def.boss) { e.poiseAcc += dmg; stagger = e.poiseAcc >= e.maxHp * (e.def.poise > 0f ? e.def.poise : 0.08f) && !e.superArmor && src != "revive"; if (stagger) e.poiseAcc = 0f; }
            else if (e.def.poise > 0f) { e.poiseAcc += dmg; if (!gb && !heavy && e.poiseAcc < e.maxHp * e.def.poise) stagger = false; else e.poiseAcc = 0f; }
            if (e.superArmor && src != "revive") stagger = false;

            if (stagger)
            {
                e.token = false; e.hasTelegraph = false; if (e.def.boss) { e.act = null; e.alpha = 1f; }
                float km = e.def.boss ? 0.25f : 1f;
                float dLen = Math.Max(0.01f, GameMath.Hypot(dirX, dirZ));
                e.state = "hurt"; e.st = 0f; e.stunDur = (stun > 0f ? stun : 0.3f) * (e.def.boss ? 0.45f : 1f);
                e.vx = (dirX / dLen) * (kb > 0f ? kb : 4.8f) * km; e.vz = (dirZ / dLen) * (kb > 0f ? kb : 4.8f) * km;
                if (kby > 0f && !e.def.boss) { e.vy = kby * (e.def.light ? 1.1f : 0.9f); e.onGround = false; }
            }
            return "hit";
        }

        private void KillEnemy(EnemyEntity e, string src)
        {
            if (!e.alive) return;
            e.alive = false; e.state = "dead"; e.deadT = 0f; e.hasTelegraph = false; e.superArmor = false; e.token = false;
            Sfx("die");
            bool byPlayer = src != "self";
            PlayerState p = player;

            int sPlague = GetBlessingStack("plague_detonation");
            if (byPlayer && sPlague > 0)
            {
                float r = 4.2f + (sPlague - 1) * 0.55f;
                float bDmg = Math.Min(p.power * 9f, e.maxHp * (0.20f + (sPlague - 1) * 0.10f));
                Emit(new CombatEvent { type = "plague_boom", x = e.x, y = e.y, z = e.z, radius = r }); Sfx("explode");
                for (int i = 0; i < enemies.Count; i++)
                {
                    EnemyEntity o = enemies[i];
                    if (o != e && o.alive && GameMath.DistXZ(o.x, o.z, e.x, e.z) <= r + o.radius)
                        DamageEnemy(o, bDmg, o.x - e.x, o.z - e.z, 6f, 0f, 0.35f, false, false, false, "player", "plague");
                }
                if (HasSynergy("starfall_plague"))
                {
                    Sfx("meteor");
                    Emit(new CombatEvent { type = "meteor", x = e.x, y = e.y, z = e.z, radius = 4f });
                    hazards.Add(MakeHazard("meteor", e.x, e.z, 4f, 4f, 0.3f, 0.45f, 0f, p.power * 3f, false, true, "player", "fire"));
                }
            }
            if (byPlayer && HasSynergy("crimson_frost") && e.slowT > 0f && p.hp < p.maxHp)
                p.hp = Math.Min(p.maxHp, p.hp + (float)Math.Round(p.maxHp * 0.10f));
            if (byPlayer && p.vials < p.maxVials)
            {
                vialKillAcc++;
                if (vialKillAcc >= (mode == "yharnam" ? 3 : 6)) { vialKillAcc = 0; p.vials = Math.Min(p.maxVials, p.vials + 1); }
            }
            int sAegis = GetBlessingStack("aegis_plating");
            if (byPlayer && sAegis > 0) { p.shield = Math.Min(p.maxHp * 0.65f, p.shield + (float)Math.Round(p.maxHp * 0.04f * sAegis)); p.shieldT = 10f; }
            if (byPlayer && !e.noAge)
            {
                int ag = e.def.ageValue > 0 ? e.def.ageValue : (e.elite ? 2 : 1);
                int sG = GetBlessingStack("accelerated_growth");
                if (sG > 0) { ageKillAcc += sG; while (ageKillAcc >= 3) { ageKillAcc -= 3; ag++; } }
                GainAge(ag);
            }
            if (!e.boss && byPlayer && GameMath.Rand(0f, 1f) < 0.085f)
                pickups.Add(new PickupEntity { id = Uid(), kind = "milk", x = e.x, y = e.y + 0.6f, z = e.z, vy = 6.5f });

            Emit(new CombatEvent { type = "kill", x = e.x, y = e.y, z = e.z, byPlayer = byPlayer });
            if (onKill != null) onKill(e, byPlayer);
            if (e.boss && onBossDefeated != null) onBossDefeated(e);
        }

        private void UpdateEnemy(EnemyEntity e, float dt)
        {
            e.t += dt; e.st += dt; e.flash = Math.Max(0f, e.flash - dt); e.cdT -= dt;
            e.invulnT = Math.Max(0f, e.invulnT - dt); e.soakedT = Math.Max(0f, e.soakedT - dt);
            e.slowT = Math.Max(0f, e.slowT - dt); e.vulnT = Math.Max(0f, e.vulnT - dt);
            e.parriedT = Math.Max(0f, e.parriedT - dt); e.wallT = Math.Max(0f, e.wallT - dt);

            if (e.burnT > 0f && e.alive)
            {
                e.burnT -= dt; e.burnAcc += dt;
                if (e.burnAcc >= 0.5f)
                {
                    e.burnAcc = 0f;
                    int sFire = GetBlessingStack("inferno_changsha");
                    DamageEnemy(e, Math.Max(2f, player.power * (0.28f + sFire * 0.24f)), 0f, 0f, 0f, 0f, 0f, false, false, false, "ally", "fire");
                    if (!e.alive) return;
                }
            }
            if (e.def.hover && e.alive) e.hover = 0.35f + (float)Math.Sin(e.t * 2.4f) * 0.18f;
            if (e.state == "spawn") { if (e.st > 0.55f) { e.state = "move"; e.st = 0f; } EnemyPhys(e, dt); return; }
            if (e.state == "dead") { e.deadT += dt; EnemyPhys(e, dt); if (e.deadT > 1.25f) e.dead = true; return; }
            if (e.state == "pile") { e.vx = e.vz = 0f; EnemyPhys(e, dt); if (e.st > 3.0f) { e.reassembled = true; e.hp = (float)Math.Round(e.maxHp * 0.45f); e.state = "spawn"; e.st = 0f; } return; }
            if (e.state == "hurt") { if (e.st >= e.stunDur && (e.onGround || e.def.fly)) { e.state = "move"; e.st = 0f; } EnemyPhys(e, dt); return; }

            if (e.aggroRadius > 0f && e.alive)
            {
                float dp = GameMath.DistXZ(e.x, e.z, player.x, player.z);
                if (!e.engaged)
                {
                    if (dp <= e.aggroRadius || e.hp < e.maxHp) { e.engaged = true; if (e.boss) { boss = e; if (onBossEngaged != null) onBossEngaged(e); } }
                    else { e.vx = e.vz = 0f; return; }
                }
                else if (dp > Math.Max(e.aggroRadius * 2.2f, 42f))
                {
                    e.engaged = false; e.hasTelegraph = false; e.act = null; e.state = "move"; e.superArmor = false; e.parriedT = 0f; e.token = false;
                    if (boss == e) boss = null;
                    hazards.RemoveAll(delegate (HazardEntity h) { return h.owner == "enemy" && GameMath.DistXZ(h.x, h.z, e.x, e.z) <= 20f; });
                    MoveToward(e, e.homeX, e.homeZ, e.speed);
                    return;
                }
            }

            float slowMul = e.slowT > 0f ? 0.45f : (e.soakedT > 0f ? 0.68f : 1f);
            RunEnemyAI(e, dt, slowMul);
            EnemyPhys(e, dt);
        }

        private void MoveToward(EnemyEntity e, float tx, float tz, float spd)
        {
            float dx = tx - e.x, dz = tz - e.z, d = Math.Max(0.01f, GameMath.Hypot(dx, dz));
            float mx = dx / d, mz = dz / d;
            if (e.wallT > 0f)
            {
                float wx = -e.wallNz, wz = e.wallNx;
                if (wx * mx + wz * mz < 0f) { wx = -wx; wz = -wz; }
                mx = mx * 0.25f + wx * 0.75f; mz = mz * 0.25f + wz * 0.75f;
                float ml = Math.Max(0.01f, GameMath.Hypot(mx, mz));
                mx /= ml; mz /= ml;
            }
            e.vx = mx * spd; e.vz = mz * spd;
        }

        private void RunEnemyAI(EnemyEntity e, float dt, float slowMul)
        {
            PlayerState p = player;
            float dx = p.x - e.x, dz = p.z - e.z, dist = Math.Max(0.01f, GameMath.Hypot(dx, dz));
            float toP = (float)Math.Atan2(dx, dz);
            float spd = e.speed * slowMul;
            string ai = e.def.ai;

            if (ai == "ranged" || ai == "caster" || ai == "crossbow" || ai == "necro" || ai == "spitter")
            {
                float keepMin = e.def.keepMin > 0f ? e.def.keepMin : 8f, keepMax = e.def.keepMax > 0f ? e.def.keepMax : 14f;
                if (e.state == "move")
                {
                    e.yaw = toP;
                    if (dist < keepMin) MoveToward(e, e.x - dx, e.z - dz, spd * 0.8f);
                    else if (dist > keepMax) MoveToward(e, p.x, p.z, spd);
                    else { e.vx = e.vz = 0f; }
                    if (dist <= keepMax + 2f && e.cdT <= 0f && p.state != "dead" && TakeToken(e)) { e.state = "windup"; e.st = 0f; e.vx = e.vz = 0f; }
                }
                else if (e.state == "windup")
                {
                    e.vx = e.vz = 0f;
                    if (e.st >= e.windupT)
                    {
                        e.state = "recover"; e.st = 0f; e.token = false; e.cdT = GameMath.Rand(e.def.cdMin, e.def.cdMax);
                        if (ai == "spitter" || ai == "caster" || ai == "necro")
                            hazards.Add(MakeHazard(ai == "necro" ? "frost" : "blood", p.x, p.z, 2.3f, 2.3f, 0.85f, 0.45f, e.dmg, 0f, true, false, "enemy", null));
                        else
                        {
                            float spdP = ai == "crossbow" ? 15f : 11f;
                            projs.Add(new ProjEntity { id = Uid(), type = ai == "crossbow" ? "bolt" : "flask", owner = "enemy", x = e.x, y = e.y + 1.3f, z = e.z, vx = (float)Math.Sin(toP) * spdP, vz = (float)Math.Cos(toP) * spdP, r = 0.38f, dmg = e.dmg, life = 3f });
                            Sfx(ai == "crossbow" ? "arrow" : "throw");
                        }
                    }
                }
                else if (e.st >= 0.5f) { e.state = "move"; e.st = 0f; }
                return;
            }

            if (ai == "bomber")
            {
                if (e.state == "move") { e.yaw = toP; MoveToward(e, p.x, p.z, spd); if (dist < 2.4f && p.state != "dead") { e.state = "windup"; e.st = 0f; e.vx = e.vz = 0f; e.hasTelegraph = true; e.teleX = e.x; e.teleZ = e.z; e.teleR = 3.6f; Sfx("dark"); } }
                else if (e.state == "windup" && e.st >= 0.72f / diff.spd)
                {
                    Sfx("explode"); Emit(new CombatEvent { type = "explosion", x = e.x, y = e.y, z = e.z, radius = 3.8f });
                    if (dist <= 3.8f + p.radius) HurtPlayer(e.dmg, e.x, e.z, false, 10f, 6f);
                    e.hp = 0f; KillEnemy(e, "self");
                }
                return;
            }

            // Specialized Regular Mobs: Assassin Blink, Charger Bull-Rush, Flyer Dive
            if (!e.boss && ai == "assassin")
            {
                if (e.state == "move")
                {
                    e.yaw = toP;
                    if (dist >= 5.5f && dist <= 14.5f && e.cdT <= 0f && p.state != "dead" && TakeToken(e))
                    {
                        float backX = p.x - (float)Math.Sin(p.yaw) * 2.1f;
                        float backZ = p.z - (float)Math.Cos(p.yaw) * 2.1f;
                        e.x = backX; e.z = backZ; ClampPos(ref e.x, ref e.z, e.radius); e.y = GetGroundY(e.x, e.z);
                        e.yaw = (float)Math.Atan2(p.x - e.x, p.z - e.z);
                        e.alpha = 0.45f; e.state = "windup"; e.st = 0f; e.hitDone = false; e.vx = e.vz = 0f;
                        e.windupT = 0.36f / diff.spd; e.hasTelegraph = true; e.teleX = e.x; e.teleZ = e.z; e.teleR = 2.0f;
                        Sfx("dash", 1.35f);
                        return;
                    }
                }
                else if (e.state == "attack") e.alpha = 1f;
                else if (e.state == "recover") e.alpha = 1f;
            }
            if (!e.boss && ai == "flyer")
            {
                float gy = GetGroundY(e.x, e.z);
                float wantY = (e.state == "attack") ? gy + 1.0f : gy + 3.1f;
                e.y = GameMath.Lerp(e.y, wantY, Math.Min(1f, dt * 6f));
            }

            // Melee / Charger / 4 Distinct Boss Movesets (with Phase 2 escalation)
            float range = (e.def.range > 0f ? e.def.range : 2.1f) * (e.boss ? 1.15f : e.scale);
            if (e.state == "move")
            {
                e.yaw = toP;
                float trigDist = e.boss ? Math.Max(range, e.type == "priest" ? 14f : 9.5f) : (ai == "charger" ? 8.5f : range);
                if (dist < trigDist && e.cdT <= 0f && p.state != "dead" && (e.boss || TakeToken(e)))
                {
                    e.state = "windup"; e.st = 0f; e.hitDone = false; e.vx = e.vz = 0f;
                    float p2Spd = e.phase >= 2 ? 0.85f : 1f;
                    e.windupT = ((e.def.windup > 0f ? e.def.windup : 0.55f) / diff.spd) * p2Spd;
                    e.hasTelegraph = true; e.teleX = p.x; e.teleZ = p.z; e.teleR = e.boss ? 3.8f : (ai == "charger" ? 2.4f : 1.9f);
                    if (e.boss)
                    {
                        float rPick = GameMath.Rand(0f, 1f);
                        if (e.type == "butcher")
                        {
                            if (rPick < 0.35f) { e.act = "cleave"; e.teleX = e.x; e.teleZ = e.z; e.teleR = 4.2f; }
                            else if (rPick < 0.70f) { e.act = "leap_slam"; e.teleX = p.x; e.teleZ = p.z; e.teleR = e.phase >= 2 ? 4.6f : 3.6f; }
                            else { e.act = "hook_burst"; e.teleX = e.x; e.teleZ = e.z; e.teleR = 3.2f; }
                        }
                        else if (e.type == "priest")
                        {
                            if (e.phase >= 2 && dist < 4.5f && rPick < 0.45f) { e.act = "blink"; e.teleR = 2.8f; }
                            else if (rPick < 0.52f) { e.act = "holy_orbs"; e.teleR = 3.4f; }
                            else { e.act = "holy_pillars"; e.teleX = p.x; e.teleZ = p.z; e.teleR = 2.8f; }
                        }
                        else if (e.type == "mother")
                        {
                            int aliveBats = 0;
                            for (int bi = 0; bi < enemies.Count; bi++) if (enemies[bi].alive && enemies[bi].type == "bat") aliveBats++;
                            if (e.phase >= 2 && aliveBats < 3 && rPick < 0.32f) { e.act = "summon_bats"; e.teleR = 4.0f; }
                            else if (rPick < 0.65f) { e.act = "plague_ring"; e.teleX = e.x; e.teleZ = e.z; e.teleR = 3.8f; }
                            else { e.act = "blood_pool"; e.teleX = p.x; e.teleZ = p.z; e.teleR = 3.4f; }
                        }
                        else // dreadknight
                        {
                            if (e.phase >= 2 && rPick < 0.38f) { e.act = "abyss_slam"; e.teleX = e.x; e.teleZ = e.z; e.teleR = 5.2f; }
                            else if (rPick < 0.68f) { e.act = "flame_charge"; e.teleX = p.x; e.teleZ = p.z; e.teleR = 3.2f; }
                            else { e.act = "wave_triple"; e.teleR = 3.2f; }
                        }
                    }
                    else if (ai == "charger") e.act = "charge";
                }
                else if (dist > range * 0.75f && p.state != "dead") MoveToward(e, p.x, p.z, spd);
                else { e.vx = e.vz = 0f; }
            }
            else if (e.state == "windup")
            {
                e.vx = e.vz = 0f;
                if (ai == "juggernaut" || ai == "charger" || e.boss) e.superArmor = true;
                if (e.st >= e.windupT)
                {
                    e.state = "attack"; e.st = 0f; e.hasTelegraph = false;
                    float lungeSpd = (ai == "charger" || e.act == "flame_charge") ? spd * 2.6f : (e.def.lunge > 0f ? e.def.lunge : 5f);
                    e.vx = (float)Math.Sin(e.yaw) * lungeSpd;
                    e.vz = (float)Math.Cos(e.yaw) * lungeSpd;
                    if (e.boss)
                    {
                        if (e.act == "leap_slam")
                        {
                            Sfx("explode"); shake = Math.Max(shake, 0.85f);
                            int cnt = e.phase >= 2 ? 3 : 1;
                            for (int k = 0; k < cnt; k++)
                            {
                                float fx = (float)Math.Sin(e.yaw), fz = (float)Math.Cos(e.yaw);
                                float distStep = 2.0f + k * 2.8f;
                                hazards.Add(MakeHazard("blood", e.x + fx * distStep, e.z + fz * distStep, e.phase >= 2 ? 3.5f : 4.0f, 3.6f, 0.15f * k, 0.45f, e.dmg * 1.15f, 0f, true, false, "enemy", null));
                            }
                        }
                        else if (e.act == "hook_burst" || e.act == "wave_triple")
                        {
                            Sfx("dark");
                            int n = e.phase >= 2 ? 5 : 3;
                            for (int i = 0; i < n; i++)
                            {
                                float ay = toP + (i - (n - 1) * 0.5f) * 0.24f;
                                projs.Add(new ProjEntity { id = Uid(), type = "blood", owner = "enemy", x = e.x, y = e.y + 1.4f, z = e.z, vx = (float)Math.Sin(ay) * 12.5f, vz = (float)Math.Cos(ay) * 12.5f, r = 0.46f, dmg = e.dmg * 0.9f, life = 3.2f });
                            }
                        }
                        else if (e.act == "holy_orbs")
                        {
                            Sfx("magic");
                            int n = e.phase >= 2 ? 9 : 6;
                            for (int i = 0; i < n; i++)
                            {
                                float ay = toP + (i - (n - 1) * 0.5f) * 0.20f;
                                projs.Add(new ProjEntity { id = Uid(), type = "holy", owner = "enemy", x = e.x, y = e.y + 1.6f, z = e.z, vx = (float)Math.Sin(ay) * 10.5f, vz = (float)Math.Cos(ay) * 10.5f, r = 0.44f, dmg = e.dmg * 0.85f, life = 3.5f });
                            }
                        }
                        else if (e.act == "holy_pillars")
                        {
                            Sfx("frost");
                            int n = e.phase >= 2 ? 5 : 3;
                            for (int i = 0; i < n; i++)
                            {
                                float ang = (i / (float)n) * GameMath.TAU;
                                float px = p.x + (i == 0 ? 0f : (float)Math.Cos(ang) * 3.8f);
                                float pz = p.z + (i == 0 ? 0f : (float)Math.Sin(ang) * 3.8f);
                                hazards.Add(MakeHazard("frost", px, pz, 2.5f, 2.5f, 0.72f, 0.48f, e.dmg * 1.1f, 0f, true, false, "enemy", null));
                            }
                        }
                        else if (e.act == "blink")
                        {
                            float bAng = GameMath.Rand(0f, GameMath.TAU);
                            e.x = p.x + (float)Math.Cos(bAng) * 11f; e.z = p.z + (float)Math.Sin(bAng) * 11f;
                            ClampPos(ref e.x, ref e.z, e.radius); e.y = GetGroundY(e.x, e.z);
                            Sfx("portal"); Emit(new CombatEvent { type = "ring", x = e.x, y = e.y, z = e.z, radius = 4f, color = 0xffe060 });
                        }
                        else if (e.act == "plague_ring")
                        {
                            Sfx("dark");
                            int n = e.phase >= 2 ? 12 : 8;
                            for (int i = 0; i < n; i++)
                            {
                                float ay = (i / (float)n) * GameMath.TAU;
                                projs.Add(new ProjEntity { id = Uid(), type = "flask", owner = "enemy", x = e.x, y = e.y + 1.5f, z = e.z, vx = (float)Math.Sin(ay) * 9.5f, vz = (float)Math.Cos(ay) * 9.5f, r = 0.42f, dmg = e.dmg * 0.8f, life = 3.2f });
                            }
                        }
                        else if (e.act == "blood_pool")
                        {
                            Sfx("explode");
                            int n = e.phase >= 2 ? 4 : 2;
                            for (int i = 0; i < n; i++)
                            {
                                float px = p.x + (i == 0 ? 0f : GameMath.Rand(-4.5f, 4.5f));
                                float pz = p.z + (i == 0 ? 0f : GameMath.Rand(-4.5f, 4.5f));
                                hazards.Add(MakeHazard("blood", px, pz, 3.2f, 3.2f, 0.65f, 1.4f, e.dmg * 0.9f, 0f, true, false, "enemy", null));
                            }
                        }
                        else if (e.act == "summon_bats")
                        {
                            Sfx("roar", 1.25f);
                            for (int bi = 0; bi < 2; bi++)
                            {
                                float ang = GameMath.Rand(0f, GameMath.TAU);
                                SpawnEnemy("bat", e.x + (float)Math.Cos(ang) * 3f, e.z + (float)Math.Sin(ang) * 3f, true, false, null, 0.9f, 0.9f, 0f, null, false, true);
                            }
                        }
                        else if (e.act == "flame_charge")
                        {
                            Sfx("explode"); shake = Math.Max(shake, 0.7f);
                            for (int k = 0; k < 3; k++)
                            {
                                float fx = (float)Math.Sin(e.yaw), fz = (float)Math.Cos(e.yaw);
                                hazards.Add(MakeHazard("shock", e.x + fx * (1.2f + k * 2.4f), e.z + fz * (1.2f + k * 2.4f), 2.5f, 2.5f, 0.18f * k, 0.5f, e.dmg * 0.95f, 0f, true, false, "enemy", null));
                            }
                        }
                        else if (e.act == "abyss_slam")
                        {
                            Sfx("explode"); shake = Math.Max(shake, 1.2f);
                            hazards.Add(MakeHazard("blood", e.x, e.z, 5.2f, 5.2f, 0f, 0.48f, e.dmg * 1.25f, 0f, true, false, "enemy", null));
                            for (int i = 0; i < 6; i++)
                            {
                                float ay = (i / 6f) * GameMath.TAU;
                                projs.Add(new ProjEntity { id = Uid(), type = "blood", owner = "enemy", x = e.x, y = e.y + 1.5f, z = e.z, vx = (float)Math.Sin(ay) * 10.5f, vz = (float)Math.Cos(ay) * 10.5f, r = 0.46f, dmg = e.dmg * 0.85f, life = 3.2f });
                            }
                        }
                    }
                    else if (ai == "juggernaut")
                    {
                        Sfx("explode"); shake = Math.Max(shake, 0.7f);
                        hazards.Add(MakeHazard("shock", e.x + (float)Math.Sin(e.yaw) * 1.8f, e.z + (float)Math.Cos(e.yaw) * 1.8f, 3.0f, 3.4f, 0f, 0.35f, e.dmg * 1.15f, 0f, true, false, "enemy", null));
                    }
                }
            }
            else if (e.state == "attack")
            {
                if (!e.hitDone && p.state != "dead" && GameMath.DistXZ(e.x, e.z, p.x, p.z) <= range + p.radius)
                {
                    e.hitDone = true;
                    if (HurtPlayer(e.dmg, e.x, e.z, false, e.def.kb > 0f ? e.def.kb : 6.5f) && e.affix == "vampiric")
                        e.hp = Math.Min(e.maxHp, e.hp + (float)Math.Round(e.maxHp * 0.08f));
                }
                e.vx *= (float)Math.Pow(0.03, dt); e.vz *= (float)Math.Pow(0.03, dt);
                if (e.st >= (e.def.active > 0f ? e.def.active : 0.2f)) { e.state = "recover"; e.st = 0f; e.superArmor = false; }
            }
            else if (e.st >= (e.def.recover > 0f ? e.def.recover : 0.6f))
            {
                e.token = false; e.act = null; e.cdT = GameMath.Rand(e.def.cdMin, e.def.cdMax) / diff.spd; e.state = "move"; e.st = 0f;
            }
        }

        private void EnemyPhys(EnemyEntity e, float dt)
        {
            bool flying = e.def.fly && e.alive && e.state != "hurt";
            if (!flying) e.vy += GameConst.GRAV * dt;
            e.x += e.vx * dt; e.y += e.vy * dt; e.z += e.vz * dt;
            CollisionResult col = ClampPos(ref e.x, ref e.z, e.radius);
            if (col.hit && e.alive && e.state == "move") { e.wallNx = col.nx; e.wallNz = col.nz; e.wallT = 0.45f; }
            float gy = GetGroundY(e.x, e.z);
            if (!flying)
            {
                if (e.y <= gy + (e.onGround ? 0.65f : 0.02f) && e.vy <= 0f) { e.y = gy; e.vy = 0f; e.onGround = true; }
                else if (e.y < gy) { e.y = gy; e.vy = Math.Max(0f, e.vy); e.onGround = true; }
                else e.onGround = false;
            }
            if ((e.state == "hurt" || e.state == "dead") && e.onGround) { e.vx *= (float)Math.Pow(0.015, dt); e.vz *= (float)Math.Pow(0.015, dt); }
        }

        private void SeparateEnemies()
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                EnemyEntity a = enemies[i]; if (!a.alive || a.def.fly || !a.engaged) continue;
                for (int j = i + 1; j < enemies.Count; j++)
                {
                    EnemyEntity b = enemies[j]; if (!b.alive || b.def.fly || !b.engaged) continue;
                    float dx = b.x - a.x, dz = b.z - a.z, d = Math.Max(0.001f, GameMath.Hypot(dx, dz)), min = a.radius + b.radius;
                    if (d < min)
                    {
                        float push = (min - d) * 0.22f, nx = dx / d, nz = dz / d;
                        if (!a.boss) { a.x -= nx * push; a.z -= nz * push; }
                        if (!b.boss) { b.x += nx * push; b.z += nz * push; }
                    }
                }
            }
        }

        private void UpdateProj(ProjEntity q, float dt)
        {
            q.t += dt; q.life -= dt;
            q.vy += q.g * dt; q.x += q.vx * dt; q.y += q.vy * dt; q.z += q.vz * dt;
            for (int i = 0; i < obstacles.Count; i++)
            {
                ObsBox b = obstacles[i];
                if (b.tag != "bonfire" && b.tag != "rail" && q.x > b.minX && q.x < b.maxX && q.z > b.minZ && q.z < b.maxZ) { q.dead = true; return; }
            }
            if (q.owner == "enemy")
            {
                if (!q.hitSet.Contains(player.id) && player.state != "dead" && GameMath.DistXZ(q.x, q.z, player.x, player.z) <= q.r + player.radius)
                {
                    q.hitSet.Add(player.id);
                    HurtPlayer(q.dmg, q.x - q.vx * 0.1f, q.z - q.vz * 0.1f, false, q.kb);
                    if (!q.pierce) q.dead = true;
                }
            }
            else
            {
                for (int i = 0; i < enemies.Count; i++)
                {
                    EnemyEntity e = enemies[i];
                    if (!EnemyHittable(e) || q.hitSet.Contains(e.id) || GameMath.DistXZ(q.x, q.z, e.x, e.z) > q.r + e.radius) continue;
                    q.hitSet.Add(e.id);
                    string res = DamageEnemy(e, q.dmg * GameMath.Rand(0.92f, 1.08f), q.vx, q.vz, q.kb, 2.5f, 0.3f, q.gb, false, false, q.owner, q.ignite ? "fire" : null);
                    if (q.ignite)
                    {
                        ApplyElement(e, "fire", 3.5f);
                        if (HasSynergy("thunder_flame")) TriggerChainLightning(e, 2, q.dmg * 0.65f);
                    }
                    if (res != "miss" && q.owner == "player") { player.rage = Math.Min(100f, player.rage + 3f); Sfx("hit"); }
                    if (!q.pierce || res == "blocked") { q.dead = true; break; }
                }
                for (int i = 0; i < breakables.Count; i++)
                    if (!breakables[i].dead && GameMath.DistXZ(q.x, q.z, breakables[i].x, breakables[i].z) <= q.r + breakables[i].radius) SmashBreakable(breakables[i]);
            }
            if (q.life <= 0f) q.dead = true;
        }

        public HazardEntity MakeHazard(string type, float x, float z, float radius, float width, float warn, float dur, float dmg, float pdmg, bool hurtPlayer, bool hurtEnemies, string owner, string elem)
        {
            return new HazardEntity { id = Uid(), type = type, x = x, y = GetGroundY(x, z), z = z, radius = radius, width = width, warn = warn, dur = dur, dmg = dmg, pdmg = pdmg, hurtPlayer = hurtPlayer, hurtEnemies = hurtEnemies, owner = owner, elemental = elem, kb = 7f, kby = 4.5f };
        }

        private void UpdateHazard(HazardEntity h, float dt)
        {
            bool wasActive = h.t >= h.warn && h.t < h.warn + h.dur;
            h.t += dt;
            if (h.t >= h.warn) { h.x += h.vx * dt; h.z += h.vz * dt; h.y = GetGroundY(h.x, h.z); }
            bool active = h.t >= h.warn && h.t < h.warn + h.dur;
            h.active = active;
            if (active && !wasActive && (h.type == "fire" || h.type == "meteor" || h.type == "blood")) Sfx("explode");
            if (active)
            {
                if (h.hurtPlayer && player.state != "dead" && GameMath.DistXZ(h.x, h.z, player.x, player.z) <= h.radius + player.radius && !h.hitSet.Contains(player.id))
                {
                    h.hitSet.Add(player.id);
                    HurtPlayer(h.dmg, h.x, h.z, false, h.kb, h.kby);
                }
                if (h.hurtEnemies)
                {
                    bool doTick = h.tick > 0f && (h.t - h.lastTick >= h.tick);
                    if (doTick) h.lastTick = h.t;
                    for (int i = 0; i < enemies.Count; i++)
                    {
                        EnemyEntity e = enemies[i];
                        if (!EnemyHittable(e)) continue;
                        float hitR = h.type == "yellow_river" ? (h.width * 0.55f) : h.radius;
                        if (GameMath.DistXZ(h.x, h.z, e.x, e.z) > hitR + e.radius) continue;
                        if (h.tick > 0f) { if (!doTick) continue; }
                        else { if (h.hitSet.Contains(e.id)) continue; h.hitSet.Add(e.id); }
                        DamageEnemy(e, h.pdmg > 0f ? h.pdmg : h.dmg, h.vx != 0f ? h.vx : (e.x - h.x), h.vz != 0f ? h.vz : (e.z - h.z), h.kb, h.kby, 0.4f, true, false, false, h.owner, h.elemental);
                        if (h.elemental != null) ApplyElement(e, h.elemental, h.elemental == "water" ? 5.5f : 4.5f);
                    }
                }
            }
            if (h.t >= h.warn + h.dur) h.dead = true;
        }

        private void UpdatePickup(PickupEntity k, float dt)
        {
            k.t += dt; k.vy += GameConst.GRAV * dt;
            float fl = GetGroundY(k.x, k.z) + 0.25f;
            k.y = Math.Max(fl, k.y + k.vy * dt);
            if (k.y <= fl) k.vy = 0f;
            if (player.state != "dead" && GameMath.DistXZ(k.x, k.z, player.x, player.z) < 1.35f + player.radius)
            {
                k.dead = true;
                float amt = (float)Math.Round(player.maxHp * 0.24f);
                player.hp = Math.Min(player.maxHp, player.hp + amt);
                Sfx("heal"); Emit(new CombatEvent { type = "heal", x = player.x, y = player.y, z = player.z });
                FloatText(player.x, player.y + player.height + 0.9f, player.z, "神圣奶瓶 +" + (int)amt, "#80ff90", 21, 1.2f);
            }
            if (k.t > 24f) k.dead = true;
        }

        public void SpawnBreakable(float x, float z, string kind = "crate")
        {
            breakables.Add(new BreakableEntity { id = Uid(), kind = kind, x = x, y = GetGroundY(x, z), z = z });
        }

        private void SmashBreakable(BreakableEntity b)
        {
            b.dead = true; Sfx("break");
            Emit(new CombatEvent { type = "hit", x = b.x, y = b.y + 0.6f, z = b.z });
            if (GameMath.Rand(0f, 1f) < 0.65f) pickups.Add(new PickupEntity { id = Uid(), kind = "milk", x = b.x, y = b.y + 0.6f, z = b.z, vy = 6.5f });
            if (player != null && player.vials < player.maxVials && GameMath.Rand(0f, 1f) < 0.45f)
            {
                player.vials = Math.Min(player.maxVials, player.vials + 1);
                FloatText(b.x, b.y + 1.1f, b.z, "血瓶 +1", "#ff7088", 18, 1.0f);
            }
        }
    }
}
