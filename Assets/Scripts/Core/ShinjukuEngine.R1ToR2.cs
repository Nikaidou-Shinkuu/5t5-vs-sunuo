// Pure C# 5.0 partial module of ShinjukuEngine: Round 1 (Satoru Gojo) & Round 2 (Hajime Kashimo / True-Form Heian Sukuna).
// Zero UnityEngine dependencies; compiles cleanly with .NET Framework 4.0 csc.exe.
using System;
using System.Collections.Generic;

namespace WarGod.Core
{
    public partial class ShinjukuEngine
    {
        public bool TriggerWorldSlash()
        {
            if (!worldSlashUnlocked || phase != ShinjukuPhase.Battle) return false;
            worldSlashUnlocked = false;
            phase = ShinjukuPhase.WorldSlash;
            phaseT = 0f;
            worldSlashT = 0f;
            worldSlashHitDone = false;
            gojoLanded = false;
            gojoBisected = false;
            gojoCorpseX = gojoCorpseZ = gojoCorpseYaw = 0f;

            kashimoActive = false; kashimoLanded = false;
            kashimoX = 22f; kashimoY = 44f; kashimoZ = -34f; kashimoYaw = 0f;
            kashimoHp = KASHIMO_MAX_HP; kashimoHpLag = KASHIMO_MAX_HP;
            kashimoAtkCd = 1.4f; kashimoDashCd = 2.2f; kashimoAnimT = 0f;
            kashimoOrbCd = 1.8f; kashimoSpitAnimT = 0f;
            kashimoRangedMode = false; kashimoModeT = 0f; kashimoDamageSinceRetreat = 0f; _kashimoStrafeDir = 1f;
            mbaActive = false; mbaElapsed = 0f; kashimoStaffSwingT = 0f;
            lightningStacks = 0; paralyzeT = 0f;
            woundedMeguna = false; tenShadowsDestroyed = false; shrineDisabled = false;
            heianForm = false; damageMult = 1.0f;
            sukunaMaxHp = SUKUNA_MAX_HP;
            sukunaMaxCe = SUKUNA_MAX_CE; sukunaCe = SUKUNA_MAX_CE; sukunaCeLag = SUKUNA_MAX_CE;
            cdWorldSlashZ = 0f; worldSlashChantT = 0f;
            waffleHitDone = false; waffleSlashT = 0f;
            _kashimoDiveBoltT = 0.25f;
            _lockWarnCd = 0f;
            ResetRound3State();
            ResetRound4State();
            ResetRound5And6State();
            ResetRound7State();
            ResetRound8State();
            ResetRound9State();
            ResetRound10State();
            ResetRound11And12State();
            uvActive = false;
            uvClashActive = false;
            orbs.Clear();
            slashes.Clear();
            SetSubtitle("「龙鳞、反发、成双之流星」", 3.4f, 4f);
            Emit("world_slash_start", "「龙鳞、反发、成双之流星」", sukunaX, sukunaY + 1.5f, sukunaZ, 0f, 0f);
            Emit("sfx", "jjk_world_slash", sukunaX, sukunaY, sukunaZ, 1f, 0f);
            shake = 1.4f;
            flashWhite = 0.65f;
            return true;
        }

        public void EnterBattleDirectlyForTest()
        {
            inRuins = true;
            openingPurpleActive = false;
            openingResolved = true;
            phase = ShinjukuPhase.Battle;
            phaseT = 0f;
            sukunaX = 0f; sukunaY = 0f; sukunaZ = 14f; sukunaYaw = GameMath.PI;
            gojoX = 0f; gojoY = 0f; gojoZ = -14f; gojoYaw = 0f;
            Emit("enter_ruins", "", 0f, 0f, 0f, 0f, 0f);
        }

        public void StartKashimoGauntletPreview()
        {
            Reset();
            inRuins = true;
            openingPurpleActive = false;
            openingResolved = true;
            gojoBisected = false;
            sukunaX = 0f; sukunaY = 0f; sukunaZ = 10f; sukunaYaw = GameMath.PI;
            gojoX = 0f; gojoY = 0f; gojoZ = -2f; gojoYaw = 0f;
            gojoHp = 2500f; gojoHpLag = 2500f;
            infinityActive = false; adaptProgress = 100f; adaptWheelStep = 8;
            sukunaHp = SUKUNA_MAX_HP * 0.01f; sukunaHpLag = sukunaHp;
            finaleLocked1Pct = true;
            worldSlashUnlocked = true;
            phase = ShinjukuPhase.Battle;
            phaseT = 0f;
            Emit("enter_ruins", "", 0f, 0f, 0f, 0f, 0f);
            TriggerWorldSlash();
        }

        public void DamageKashimo(float amount, string source)
        {
            if (phase != ShinjukuPhase.KashimoBattle || amount <= 0f) return;
            if (CanTriggerSukunaBlackFlash(source))
            {
                amount *= 2.0f;
                sukunaCe = sukunaMaxCe;
                if (!woundedMeguna)
                {
                    sukunaHp = Math.Min(sukunaMaxHp, sukunaHp + sukunaMaxHp * 0.20f);
                }
                bool unlockedShrine = false;
                if (shrineDisabled)
                {
                    shrineDisabled = false;
                    cdDomain = 0f;
                    unlockedShrine = true;
                    Emit("shrine_unlocked", "黑闪觉醒！大脑回路修复，已解锁 [Q] 伏魔御厨子！", sukunaX, sukunaY + 1.8f, sukunaZ, 0f, 0f);
                    Emit("sfx", "formup", sukunaX, sukunaY + 1.5f, sukunaZ, 1.15f, 0f);
                }
                flashRed = Math.Max(flashRed, 0.72f);
                shake = Math.Max(shake, 1.25f);
                SetSubtitle(unlockedShrine ? "「黑 闪」！！大脑回路修复，已解锁「伏魔御厨子」！" : "「黑 闪」！！", unlockedShrine ? 2.8f : 1.6f, 4f);
                Emit("black_flash", "宿傩·黑闪", kashimoX, kashimoY + 1.5f, kashimoZ, amount, 0f);
                Emit("sfx", "jjk_black_flash", kashimoX, kashimoY + 1.5f, kashimoZ, 1.0f, 0f);
                source = "黑闪·" + source;
            }
            kashimoHp = Math.Max(0f, kashimoHp - amount);
            Emit("kashimo_dmg", source, kashimoX, kashimoY + 2.2f, kashimoZ, amount, 0f);

            // At <= 1% HP, trigger 「龙鳞、反发、成双之流星」 Waffle Grid Spatial Slash Finisher!
            float onePct = KASHIMO_MAX_HP * 0.01f;
            if (kashimoHp <= onePct)
            {
                kashimoHp = onePct;
                if (shrineActive)
                {
                    shrineActive = false;
                    Emit("shrine_close", "", 0f, 0f, 0f, 0f, 0f);
                }
                phase = ShinjukuPhase.KashimoWaffleFinisher;
                phaseT = 0f;
                waffleSlashT = 0f;
                waffleHitDone = false;
                worldSlashChantT = 0f;
                slashes.Clear();
                orbs.Clear();
                SetSubtitle("「龙鳞、反发、成双之流星」", 3.6f, 4f);
                Emit("waffle_chant", "「龙鳞、反发、成双之流星」", sukunaX, 1.6f, sukunaZ, 0f, 0f);
                Emit("sfx", "jjk_world_slash", sukunaX, 1.5f, sukunaZ, 0.92f, 0f);
            }
            else if (!kashimoRangedMode)
            {
                kashimoDamageSinceRetreat += amount;
                if (kashimoDamageSinceRetreat >= KASHIMO_RETREAT_HP_STEP)
                {
                    EnterKashimoRangedMode();
                }
            }
        }

        private void EnterKashimoRangedMode()
        {
            kashimoRangedMode = true;
            kashimoModeT = 0f;
            kashimoDamageSinceRetreat = 0f;
            _kashimoStrafeDir = -_kashimoStrafeDir;
            if (kashimoOrbCd > 0.55f) kashimoOrbCd = 0.55f;
            Emit("kashimo_retreat", "雷神后撤 · 远程电浆炮击！", kashimoX, 0.8f, kashimoZ, kashimoYaw, 0f);
            Emit("sfx", "dash", kashimoX, 1.0f, kashimoZ, 1.25f, 0f);
        }

        private void UpdateKashimo(float dt)
        {
            // Mythical Beast Amber (幻兽琥珀) 180s auto-death countdown
            if (mbaActive)
            {
                mbaElapsed += dt;
                if (mbaElapsed >= MBA_DURATION)
                {
                    kashimoHp = 0f;
                    mbaActive = false;
                    BeginYujiHigurumaIntro();
                    return;
                }
            }

            float dx = sukunaX - kashimoX, dz = sukunaZ - kashimoZ;
            float dist = GameMath.Hypot(dx, dz);
            if (dist > 0.05f) kashimoYaw = (float)Math.Atan2(dx, dz);
            kashimoAnimT = Math.Max(0f, kashimoAnimT - dt);
            kashimoStaffSwingT = Math.Max(0f, kashimoStaffSwingT - dt);
            kashimoSpitAnimT = Math.Max(0f, kashimoSpitAnimT - dt);

            // Alternating Melee Pressure <-> Retreat & Ranged Kiting phase
            kashimoModeT += dt;
            if (!kashimoRangedMode)
            {
                if (kashimoModeT >= KASHIMO_MELEE_WINDOW)
                    EnterKashimoRangedMode();
            }
            else if (kashimoModeT >= KASHIMO_RANGED_DURATION)
            {
                kashimoRangedMode = false;
                kashimoModeT = 0f;
                kashimoDamageSinceRetreat = 0f;
            }

            if (!kashimoRangedMode)
            {
                // Melee pressure phase (less clingy: 14.0 m/s chase + subtle weave at close range)
                if (dist > 3.4f)
                {
                    float spd = mbaActive ? 14.0f : 11.0f;
                    kashimoX += (dx / dist) * spd * dt;
                    kashimoZ += (dz / dist) * spd * dt;
                }
                else if (dist > 0.1f)
                {
                    float lx = -(dz / dist) * _kashimoStrafeDir;
                    float lz = (dx / dist) * _kashimoStrafeDir;
                    kashimoX += lx * 4.5f * dt;
                    kashimoZ += lz * 4.5f * dt;
                }
                ClampToArena(ref kashimoX, ref kashimoZ, 0.9f);
            }
            else
            {
                // Retreat & Ranged phase: actively disengage to 14.5..20.5m and kite tangentially
                float awayX = dist > 0.05f ? -dx / dist : 0f;
                float awayZ = dist > 0.05f ? -dz / dist : -1f;
                float latX = -awayZ * _kashimoStrafeDir;
                float latZ = awayX * _kashimoStrafeDir;
                float rimR = GameMath.Hypot(kashimoX, kashimoZ);
                bool nearRim = rimR > ARENA_RADIUS - 4.0f;

                float mx = 0f, mz = 0f, spd = 12.5f;
                if (dist < KASHIMO_RANGED_MIN_DIST)
                {
                    spd = 16.5f;
                    if (nearRim && rimR > 0.1f)
                    {
                        mx = latX * 0.92f - (kashimoX / rimR) * 0.35f;
                        mz = latZ * 0.92f - (kashimoZ / rimR) * 0.35f;
                    }
                    else
                    {
                        mx = awayX * 0.88f + latX * 0.48f;
                        mz = awayZ * 0.88f + latZ * 0.48f;
                    }
                }
                else if (dist <= KASHIMO_RANGED_MAX_DIST)
                {
                    spd = 11.5f;
                    mx = latX; mz = latZ;
                }
                else
                {
                    spd = 12.5f;
                    mx = -awayX * 0.45f + latX * 0.88f;
                    mz = -awayZ * 0.45f + latZ * 0.88f;
                }
                float mLen = GameMath.Hypot(mx, mz);
                if (mLen > 0.01f)
                {
                    kashimoX += (mx / mLen) * spd * dt;
                    kashimoZ += (mz / mLen) * spd * dt;
                    ClampToArena(ref kashimoX, ref kashimoZ, 0.9f);
                }
            }

            // MBA Peashooter head ranged lightning orb spit (ALL lightning attribute!)
            if (mbaActive)
            {
                kashimoOrbCd -= dt;
                if (kashimoOrbCd <= 0f && dist > 0.1f && dist <= 32f && (kashimoRangedMode || dist >= 9.0f))
                {
                    kashimoOrbCd = kashimoRangedMode ? 1.45f : 2.2f;
                    kashimoSpitAnimT = 0.42f;
                    kashimoAnimT = 0.35f;
                    float nx = dx / dist, nz = dz / dist;
                    ShinjukuOrb lo = new ShinjukuOrb();
                    lo.id = _nextId++;
                    lo.type = "lightning_orb";
                    lo.x = kashimoX + nx * 0.95f;
                    lo.y = 1.62f;
                    lo.z = kashimoZ + nz * 0.95f;
                    lo.vx = nx * KASHIMO_LIGHTNING_ORB_SPEED;
                    lo.vz = nz * KASHIMO_LIGHTNING_ORB_SPEED;
                    lo.r = 0.85f;
                    lo.dmg = KASHIMO_LIGHTNING_ORB_DMG;
                    lo.life = 2.6f;
                    lo.neverExpires = false;
                    orbs.Add(lo);
                    Emit("kashimo_spit_orb", "幻兽琥珀·闪电球", lo.x, lo.y, lo.z, kashimoYaw, 0f);
                    Emit("sfx", "lightning", lo.x, lo.y, lo.z, 1.32f, 0f);
                }
            }

            // Nyoi Staff close-range AoE sweep (ALL lightning attribute!)
            kashimoAtkCd -= dt;
            float staffRange = kashimoRangedMode ? 4.2f : KASHIMO_STAFF_AOE_RANGE;
            if (dist <= staffRange && kashimoAtkCd <= 0f)
            {
                kashimoAtkCd = kashimoRangedMode ? 1.75f : 1.35f;
                kashimoAnimT = 0.42f;
                kashimoStaffSwingT = 0.42f;
                Emit("kashimo_staff_aoe", "", kashimoX, 0.3f, kashimoZ, kashimoYaw, KASHIMO_STAFF_AOE_RANGE);
                Emit("sfx", "lightning", kashimoX, 1.3f, kashimoZ, 0.92f, 0f);
                DamageSukuna(65f, "如意棒·雷击", true);
            }

            // High-voltage discharge bolt (ranged phase pressure, lightning attribute!)
            kashimoDashCd -= dt;
            if (kashimoDashCd <= 0f && kashimoRangedMode && dist >= 7.5f && dist <= 24f)
            {
                kashimoDashCd = 3.4f;
                kashimoAnimT = 0.32f;
                EmitLine("kashimo_bolt", kashimoX, 1.8f, kashimoZ, sukunaX, sukunaY + 1.3f, sukunaZ, 85f);
                Emit("sfx", "lightning", sukunaX, sukunaY + 1.3f, sukunaZ, 1.08f, 0f);
                DamageSukuna(85f, "雷神·放电", true);
            }
        }

        public void DamageGojo(float amount, string source)
        {
            if (phase != ShinjukuPhase.Battle || amount <= 0f) return;

            if (infinityActive)
            {
                infinityRippleT = 0.45f;
                Emit("infinity_block", "无下限", gojoX, gojoY + 1.4f, gojoZ, 0f, 0f);
                Emit("sfx", "jjk_infinity", gojoX, gojoY + 1.4f, gojoZ, 1.0f, 0f);
                return;
            }
            if (gojoInvulnT > 0f || finaleLocked1Pct)
            {
                Emit("gojo_invuln_block", "无敌", gojoX, gojoY + 1.4f, gojoZ, 0f, 0f);
                return;
            }
            if (gojoFallingBlossom && (source == "御厨子·解" || source == "御厨子·捌"))
            {
                Emit("falling_blossom_block", "落花之情 · 免疫", gojoX, gojoY + 1.4f, gojoZ, 0f, 0f);
                Emit("sfx", "block", gojoX, gojoY + 1.4f, gojoZ, 1.1f, 0f);
                return;
            }

            if (CanTriggerSukunaBlackFlash(source))
            {
                amount *= 2.0f;
                sukunaCe = sukunaMaxCe;
                if (!finaleLocked1Pct && !woundedMeguna)
                {
                    sukunaHp = Math.Min(sukunaMaxHp, sukunaHp + sukunaMaxHp * 0.20f);
                }
                bool unlockedShrine = false;
                if (shrineDisabled)
                {
                    shrineDisabled = false;
                    cdDomain = 0f;
                    unlockedShrine = true;
                    Emit("shrine_unlocked", "黑闪觉醒！大脑回路修复，已解锁 [Q] 伏魔御厨子！", sukunaX, sukunaY + 1.8f, sukunaZ, 0f, 0f);
                    Emit("sfx", "formup", sukunaX, sukunaY + 1.5f, sukunaZ, 1.15f, 0f);
                }
                flashRed = Math.Max(flashRed, 0.72f);
                shake = Math.Max(shake, 1.25f);
                SetSubtitle(unlockedShrine ? "「黑 闪」！！大脑回路修复，已解锁「伏魔御厨子」！" : "「黑 闪」！！", unlockedShrine ? 2.8f : 1.6f, 4f);
                Emit("black_flash", "宿傩·黑闪", gojoX, gojoY + 1.5f, gojoZ, amount, 0f);
                Emit("sfx", "jjk_black_flash", gojoX, gojoY + 1.5f, gojoZ, 1.0f, 0f);
                source = "黑闪·" + source;
            }

            float prev = gojoHp;
            gojoHp = Math.Max(0f, gojoHp - amount);
            gojoHitFlashT = 0.14f;
            Emit("gojo_dmg", source, gojoX, gojoY + 2.2f, gojoZ, amount, 0f);

            // Unlimited Void at 70% & 40%
            float t70 = GOJO_MAX_HP * 0.70f;
            float t40 = GOJO_MAX_HP * 0.40f;
            float t20 = GOJO_MAX_HP * 0.20f;
            float t10 = GOJO_MAX_HP * 0.10f;

            if (!uv70Done && prev > t70 && gojoHp <= t70)
            {
                gojoHp = t70;
                uv70Done = true;
                TriggerUnlimitedVoid();
                return;
            }
            if (!uv40Done && prev > t40 && gojoHp <= t40)
            {
                gojoHp = t40;
                uv40Done = true;
                TriggerUnlimitedVoid();
                return;
            }
            if (!phase20Done && prev > t20 && gojoHp <= t20)
            {
                gojoHp = t20;
                phase20Done = true;
                TriggerPhase20();
                return;
            }
            if (!phase10Done && prev > t10 && gojoHp <= t10)
            {
                gojoHp = t10;
                phase10Done = true;
                TriggerPhase10();
                return;
            }
            // Prevent killing Gojo before the scripted 10% finale!
            if (gojoHp < 1f && !worldSlashHitDone) gojoHp = 1f;
        }

        private void TriggerUnlimitedVoid()
        {
            gojoInvulnT = 5.0f;
            uvActive = true;
            uvClashActive = true;
            uvClashT = 5.0f;
            cdDomain = 0f; // Ensure fair domain clash response!
            SetSubtitle("「无量空处」", 4.5f, 1f);
            Emit("uv_open", "「无量空处」", 0f, 0f, 0f, 5.0f, 0f);
            Emit("sfx", "jjk_domain", gojoX, gojoY + 2f, gojoZ, 1.35f, 0f);
            flashWhite = 0.65f;
            shake = 0.85f;
        }

        private void TriggerPhase20()
        {
            gojoInvulnT = 5.0f;
            SetSubtitle("「位相、黄昏、智慧之瞳」", 4.8f, 1f);
            Emit("phase20_special", "「位相、黄昏、智慧之瞳」", gojoX, gojoY + 2.0f, gojoZ, 0f, 0f);
            Emit("sfx", "jjk_purple", gojoX, gojoY + 2f, gojoZ, 0.95f, 0f);

            ShinjukuOrb sb = new ShinjukuOrb();
            sb.id = _nextId++;
            sb.type = "special_blue";
            sb.x = gojoX; sb.y = 1.65f; sb.z = gojoZ;
            sb.r = 2.15f;
            sb.dmg = GOJO_BLUE_DMG * 1.5f;
            sb.neverExpires = true;
            sb.orbitAngle = (float)Math.Atan2(gojoZ, gojoX);
            sb.orbitRadius = 13.5f;
            sb.orbitDir = 1f;
            orbs.Add(sb);
        }

        private void TriggerPhase10()
        {
            gojoInvulnT = 5.0f;
            SetSubtitle("「位相、波罗蜜、光之柱」", 4.0f, 2f);
            Emit("phase10_special", "「位相、波罗蜜、光之柱」", gojoX, gojoY + 2.0f, gojoZ, 0f, 0f);
            Emit("sfx", "jjk_purple", gojoX, gojoY + 2f, gojoZ, 1.1f, 0f);

            // Guarantee special_blue exists for the scripted Unlimited Purple collision
            bool hasBlue = false;
            for (int i = 0; i < orbs.Count; i++) if (orbs[i].type == "special_blue") { hasBlue = true; break; }
            if (!hasBlue)
            {
                ShinjukuOrb sb = new ShinjukuOrb();
                sb.id = _nextId++;
                sb.type = "special_blue";
                sb.x = 12f; sb.y = 1.65f; sb.z = 0f;
                sb.r = 2.15f;
                sb.dmg = GOJO_BLUE_DMG * 1.5f;
                sb.neverExpires = true;
                sb.orbitRadius = 13.5f;
                sb.orbitDir = 1f;
                orbs.Add(sb);
            }

            ShinjukuOrb sr = new ShinjukuOrb();
            sr.id = _nextId++;
            sr.type = "special_red";
            sr.x = gojoX; sr.y = 1.65f; sr.z = gojoZ;
            sr.r = 2.15f;
            sr.dmg = GOJO_RED_DMG * 1.5f;
            sr.neverExpires = true;
            sr.orbitAngle = (float)Math.Atan2(gojoZ, gojoX) + GameMath.PI;
            sr.orbitRadius = 13.5f;
            sr.orbitDir = -1f;
            sr.homingBlue = false;
            orbs.Add(sr);
            specialCollideDelay = 1.6f;
        }

        private void UpdateGojo(float dt)
        {
            float dx = sukunaX - gojoX, dz = sukunaZ - gojoZ;
            float dist = GameMath.Hypot(dx, dz);
            if (dist > 0.05f) gojoYaw = (float)Math.Atan2(dx, dz);

            // Pause lethal offense during finale 1% HP climax so World Slash button moment feels cinematic
            if (finaleLocked1Pct) return;

            // Movement & strafing
            gojoStrafeTimer -= dt;
            if (gojoStrafeTimer <= 0f) { gojoStrafeTimer = 1.8f + (float)_rng.NextDouble() * 2.0f; gojoStrafeDir = -gojoStrafeDir; }
            if (dist > 0.1f && !uvClashActive)
            {
                float nx = dx / dist, nz = dz / dist;
                float rx = -nz * gojoStrafeDir, rz = nx * gojoStrafeDir;
                float spd = 8.4f;
                float fwd = dist > 11.5f ? 0.85f : (dist < 4.5f ? -0.35f : 0.12f);
                gojoX += (nx * fwd + rx * 0.72f) * spd * dt;
                gojoZ += (nz * fwd + rz * 0.72f) * spd * dt;
                ClampToArena(ref gojoX, ref gojoZ, 0.9f);
            }

            // Teleport blink
            gojoBlinkCd -= dt;
            if (gojoBlinkCd <= 0f && !uvClashActive)
            {
                gojoBlinkCd = 4.6f + (float)_rng.NextDouble() * 2.0f;
                float ang = (float)(_rng.NextDouble() * GameMath.TAU);
                float r = 9.0f + (float)_rng.NextDouble() * 5.0f;
                gojoX = sukunaX + (float)Math.Cos(ang) * r;
                gojoZ = sukunaZ + (float)Math.Sin(ang) * r;
                ClampToArena(ref gojoX, ref gojoZ, 1.2f);
                Emit("gojo_blink", "", gojoX, gojoY + 1.2f, gojoZ, 0f, 0f);
            }

            // Blue-infused melee strike
            gojoMeleeCd -= dt;
            if (gojoMeleeWindupT > 0f)
            {
                gojoMeleeBlueActive = true;
                gojoMeleeWindupT -= dt;
                if (gojoMeleeWindupT <= 0f)
                {
                    if (DistSukunaGojo() <= 4.5f)
                    {
                        Emit("gojo_melee", "", sukunaX, sukunaY + 1.3f, sukunaZ, gojoYaw, 0f);
                        DamageSukuna(GOJO_MELEE_DMG, "苍·体术");
                    }
                    gojoMeleeBlueActive = false;
                }
            }
            else if (dist <= 4.2f && gojoMeleeCd <= 0f && !uvClashActive)
            {
                gojoMeleeCd = 1.65f;
                gojoMeleeWindupT = 0.42f;
                gojoMeleeBlueActive = true;
            }

            // Follow-up Red aimed at lingering Blue for natural Blue+Red -> Hollow Purple fusion!
            if (gojoRedFollowT > 0f)
            {
                gojoRedFollowT -= dt;
                if (gojoRedFollowT <= 0f)
                {
                    gojoRedFollowT = -1f;
                    ShinjukuOrb blueTarget = null;
                    for (int i = 0; i < orbs.Count; i++) if (orbs[i].type == "blue") { blueTarget = orbs[i]; break; }
                    float tx = blueTarget != null ? blueTarget.x : sukunaX;
                    float tz = blueTarget != null ? blueTarget.z : sukunaZ;
                    SpawnGojoOrb("red", tx, tz, 19.5f, GOJO_RED_DMG, 4.5f);
                }
            }

            // Blue & Red orb casting cycle
            gojoAtkCd -= dt;
            if (gojoAtkCd <= 0f && !uvClashActive)
            {
                gojoOrbCycle++;
                if (gojoOrbCycle % 3 == 2)
                {
                    // Setup combo: slow Blue followed by Red targeting it to fuse into Hollow Purple!
                    gojoAtkCd = 3.8f;
                    SpawnGojoOrb("blue", sukunaX, sukunaZ, 7.6f, GOJO_BLUE_DMG, 5.5f);
                    gojoRedFollowT = 0.85f;
                }
                else if (gojoOrbCycle % 2 == 1)
                {
                    gojoAtkCd = 2.6f;
                    SpawnGojoOrb("blue", sukunaX, sukunaZ, 13.0f, GOJO_BLUE_DMG, 5.0f);
                }
                else
                {
                    gojoAtkCd = 2.8f;
                    SpawnGojoOrb("red", sukunaX, sukunaZ, 18.5f, GOJO_RED_DMG, 4.5f);
                }
            }
        }

        public void SpawnGojoOrb(string type, float targetX, float targetZ, float speed, float dmg, float life)
        {
            float dx = targetX - gojoX, dz = targetZ - gojoZ;
            float d = GameMath.Hypot(dx, dz);
            if (d < 0.05f) { dx = 0f; dz = 1f; d = 1f; }
            ShinjukuOrb o = new ShinjukuOrb();
            o.id = _nextId++;
            o.type = type;
            o.x = gojoX + (dx / d) * 1.4f;
            o.y = 1.45f;
            o.z = gojoZ + (dz / d) * 1.4f;
            o.vx = (dx / d) * speed;
            o.vz = (dz / d) * speed;
            o.r = type == "blue" ? 1.4f : 1.35f;
            o.dmg = dmg;
            o.life = life;
            orbs.Add(o);
            Emit(type == "blue" ? "cast_blue" : "cast_red", "", o.x, o.y, o.z, 0f, o.r);
            Emit("sfx", type == "blue" ? "magic" : "heavyhit", o.x, o.y, o.z, type == "blue" ? 1.15f : 0.9f, 0f);
        }

        private void UpdateOrbs(float dt)
        {
            if (specialCollideDelay > 0f)
            {
                specialCollideDelay -= dt;
                if (specialCollideDelay <= 0f)
                {
                    specialCollideDelay = -1f;
                    for (int i = 0; i < orbs.Count; i++)
                        if (orbs[i].type == "special_red") orbs[i].homingBlue = true;
                }
            }

            // First update motion
            ShinjukuOrb specialBlue = null;
            for (int i = 0; i < orbs.Count; i++)
                if (orbs[i].type == "special_blue") { specialBlue = orbs[i]; break; }

            for (int i = orbs.Count - 1; i >= 0; i--)
            {
                ShinjukuOrb o = orbs[i];
                o.age += dt;
                o.hitCd = Math.Max(0f, o.hitCd - dt);

                if (o.type == "special_blue")
                {
                    o.orbitAngle += 1.65f * dt;
                    o.orbitRadius = 13.5f + (float)Math.Sin(o.age * 1.4f) * 4.2f;
                    o.x = (float)Math.Cos(o.orbitAngle) * o.orbitRadius;
                    o.z = (float)Math.Sin(o.orbitAngle) * o.orbitRadius;
                }
                else if (o.type == "special_red")
                {
                    if (o.homingBlue && specialBlue != null)
                    {
                        float dx = specialBlue.x - o.x, dz = specialBlue.z - o.z;
                        float d = GameMath.Hypot(dx, dz);
                        if (d > 0.05f)
                        {
                            float spd = 26.0f;
                            o.x += (dx / d) * spd * dt;
                            o.z += (dz / d) * spd * dt;
                        }
                    }
                    else
                    {
                        o.orbitAngle += 1.95f * o.orbitDir * dt;
                        o.orbitRadius = 13.5f + (float)Math.Cos(o.age * 1.5f) * 3.5f;
                        o.x = (float)Math.Cos(o.orbitAngle) * o.orbitRadius;
                        o.z = (float)Math.Sin(o.orbitAngle) * o.orbitRadius;
                    }
                }
                else
                {
                    o.x += o.vx * dt;
                    o.z += o.vz * dt;
                    o.life -= dt;
                    // Gentle suction pull from Blue orbs
                    if (o.type == "blue" && playerStunT <= 0f)
                    {
                        float dx = o.x - sukunaX, dz = o.z - sukunaZ;
                        float d = GameMath.Hypot(dx, dz);
                        if (d > 0.8f && d < 6.2f)
                        {
                            sukunaX += (dx / d) * 3.2f * dt;
                            sukunaZ += (dz / d) * 3.2f * dt;
                        }
                    }
                }

                // Check orb contact with Sukuna
                if (!finaleLocked1Pct && o.hitCd <= 0f && GameMath.Hypot(o.x - sukunaX, o.z - sukunaZ) <= o.r + 0.75f)
                {
                    if (o.type == "lightning_orb")
                    {
                        DamageSukuna(o.dmg, "幻兽琥珀·闪电球", true);
                        Emit("lightning_orb_hit", "", o.x, o.y, o.z, o.dmg, 2.6f);
                        Emit("sfx", "lightning", o.x, o.y, o.z, 1.18f, 0f);
                        orbs.RemoveAt(i);
                        continue;
                    }
                    o.hitCd = o.neverExpires ? 0.9f : 0.45f;
                    DamageSukuna(o.dmg, o.type == "blue" || o.type == "special_blue" ? "苍" : "赫");
                    if (phase == ShinjukuPhase.YujoBattle && o.type == "red")
                    {
                        float kdx = sukunaX - yujoX, kdz = sukunaZ - yujoZ;
                        float kd = GameMath.Hypot(kdx, kdz);
                        float knx = kd > 0.05f ? kdx / kd : 0f;
                        float knz = kd > 0.05f ? kdz / kd : 1f;
                        sukunaX += knx * 4.5f;
                        sukunaZ += knz * 4.5f;
                        ClampToArena(ref sukunaX, ref sukunaZ, 0.7f);
                    }
                    if (!o.neverExpires)
                    {
                        orbs.RemoveAt(i);
                        continue;
                    }
                }

                // Expire non-special orbs
                if (!o.neverExpires && (o.life <= 0f || GameMath.Hypot(o.x, o.z) > ARENA_RADIUS + 8f))
                {
                    orbs.RemoveAt(i);
                }
            }

            // Check special_blue + special_red collision -> Scripted Unlimited Hollow Purple!
            if (!unlimitedPurpleTriggered)
            {
                int bIdx = -1, rIdx = -1;
                for (int i = 0; i < orbs.Count; i++)
                {
                    if (orbs[i].type == "special_blue") bIdx = i;
                    else if (orbs[i].type == "special_red") rIdx = i;
                }
                if (bIdx >= 0 && rIdx >= 0)
                {
                    float d = GameMath.Hypot(orbs[bIdx].x - orbs[rIdx].x, orbs[bIdx].z - orbs[rIdx].z);
                    if (d <= 2.4f && orbs[rIdx].homingBlue)
                    {
                        float cx = (orbs[bIdx].x + orbs[rIdx].x) * 0.5f;
                        float cz = (orbs[bIdx].z + orbs[rIdx].z) * 0.5f;
                        orbs.RemoveAll(delegate(ShinjukuOrb x) { return x.type == "special_blue" || x.type == "special_red"; });
                        TriggerUnlimitedPurpleClimax(cx, cz);
                        return;
                    }
                }
            }

            // Check normal blue + red collision -> Hollow Purple AoE!
            for (int i = orbs.Count - 1; i >= 0; i--)
            {
                if (i >= orbs.Count || orbs[i].type != "blue") continue;
                for (int j = orbs.Count - 1; j >= 0; j--)
                {
                    if (j >= orbs.Count || orbs[j].type != "red" || j == i) continue;
                    float d = GameMath.Hypot(orbs[i].x - orbs[j].x, orbs[i].z - orbs[j].z);
                    if (d <= 2.8f)
                    {
                        float cx = (orbs[i].x + orbs[j].x) * 0.5f;
                        float cz = (orbs[i].z + orbs[j].z) * 0.5f;
                        int hi = Math.Max(i, j), lo = Math.Min(i, j);
                        orbs.RemoveAt(hi);
                        orbs.RemoveAt(lo);
                        TriggerHollowPurpleBlast(cx, cz);
                        break;
                    }
                }
            }
        }

        private void TriggerHollowPurpleBlast(float x, float z)
        {
            flashPurple = Math.Max(flashPurple, 0.72f);
            shake = Math.Max(shake, 1.2f);
            SetSubtitle("虚式·「茈」！", 2.2f, 3f);
            Emit("hollow_purple_blast", "虚式·「茈」", x, 1.6f, z, GOJO_PURPLE_DMG, 9.5f);
            Emit("sfx", "jjk_purple", x, 1.6f, z, 1.2f, 0f);
            if (!finaleLocked1Pct && GameMath.Hypot(sukunaX - x, sukunaZ - z) <= 9.5f)
                DamageSukuna(GOJO_PURPLE_DMG, "虚式·「茈」");
            if (mahoAlive && GameMath.Hypot(mahoX - x, mahoZ - z) <= 9.5f)
                mahoHp = Math.Max(100f, mahoHp - GOJO_PURPLE_DMG * 0.9f);
            if (agitoAlive && GameMath.Hypot(agitoX - x, agitoZ - z) <= 9.5f)
                agitoHp = Math.Max(100f, agitoHp - GOJO_PURPLE_DMG * 1.2f);
        }

        private void TriggerUnlimitedPurpleClimax(float x, float z)
        {
            unlimitedPurpleTriggered = true;
            finaleLocked1Pct = true;
            sukunaHp = SUKUNA_MAX_HP * 0.01f; // Exact 1%!
            mahoAlive = false;
            agitoAlive = false;
            uvActive = false;
            uvClashActive = false;
            playerStunT = 0f;
            flashPurple = 1.0f;
            flashWhite = 0.85f;
            shake = 1.85f;
            worldSlashUnlockDelay = 1.2f;
            SetSubtitle("「九纲、偏光、乌与声明、表里之间」", 4.6f, 3f);
            Emit("unlimited_purple_boom", "「九纲、偏光、乌与声明、表里之间」", x, 2.0f, z, 0f, ARENA_RADIUS);
            Emit("sfx", "jjk_purple", x, 2f, z, 0.78f, 0f);
        }

    }
}
