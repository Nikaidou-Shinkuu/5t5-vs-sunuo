// Pure C# 5.0 partial module of ShinjukuEngine: Rounds 5-8 (Maki Zenin, Atsuya Kusakabe, Miguel & Larue, Awakened Yuji & Choso).
// Zero UnityEngine dependencies; compiles cleanly with .NET Framework 4.0 csc.exe.
using System;
using System.Collections.Generic;

namespace WarGod.Core
{
    public partial class ShinjukuEngine
    {
        private void ResetRound7State()
        {
            r7Active = false; r7LockTarget = 0;
            miguelAlive = false;
            miguelX = -3.8f; miguelY = 0f; miguelZ = -8.5f; miguelYaw = 0f;
            miguelHp = MIGUEL_MAX_HP; miguelMaxHp = MIGUEL_MAX_HP; miguelHpLag = MIGUEL_MAX_HP;
            miguelAtkCd = 1.2f; miguelAnimT = 0f; miguelHitFlashT = 0f;
            miguelPrayerActive = false; miguelPrayerT = 0f; miguelPrayerCd = 2.0f; miguelStunT = 0f;
            miguelDismantleEvadeCount = 0; _miguelStrafeDir = 1f;

            larueAlive = false;
            larueX = 5.4f; larueY = 0f; larueZ = -12.5f; larueYaw = 0f;
            larueHp = LARUE_MAX_HP; larueMaxHp = LARUE_MAX_HP; larueHpLag = LARUE_MAX_HP;
            larueAtkCd = 3.2f; larueAnimT = 0f; larueHitFlashT = 0f;
            larueHandTeleT = 0f; larueHandX = 0f; larueHandZ = 0f;
            larueHeartCd = 4.5f; larueHeartPullT = 0f; larueStaggerT = 0f;
            _larueStrafeDir = -1f;

            r7FinisherT = 0f; r7FinisherHitDone = false;
        }

        private void ResetRound8State()
        {
            r8Active = false; r8LockTarget = 0;
            yujiAwakenBfStacks = 0;
            yujiScissorCd = 5.2f; yujiScissorTeleT = 0f; yujiScissorX = 0f; yujiScissorZ = 0f; yujiScissorYaw = 0f;
            yujiBloodShieldT = 0f;

            chosoAlive = false;
            chosoX = 5.6f; chosoY = 0f; chosoZ = -12.5f; chosoYaw = 0f;
            chosoHp = CHOSO_MAX_HP; chosoMaxHp = CHOSO_MAX_HP; chosoHpLag = CHOSO_MAX_HP;
            chosoAtkCd = 2.4f; chosoAnimT = 0f; chosoHitFlashT = 0f;
            chosoSupernovaCd = 5.5f; chosoSupernovaTeleT = 0f; chosoSupernovaX = 0f; chosoSupernovaZ = 0f;
            chosoBeamCd = 6.0f; chosoBeamTeleT = 0f; chosoBeamTargetX = 0f; chosoBeamTargetZ = 0f;
            chosoShield70Done = false; chosoShield45Done = false;
            _chosoStrafeDir = -1f;

            fugaClimaxT = 0f; fugaClimaxStage = 0;
        }

        private void BeginMiguelLarueIntro()
        {
            kashimoActive = false; mbaActive = false; shrineActive = false;
            uvActive = false; uvClashActive = false; playerStunT = 0f;
            r3Active = false; r4Active = false; r5Active = false; r6Active = false;
            yutaAlive = false; yujiAlive = false; rikaActive = false; makiAlive = false; kusaAlive = false;
            yutaDomainOpen = false; hwbActive = false; hwbT = 0f; jacobChargeT = 0f;
            kusaSimpleDomainActive = false; kusaEveningMoonTeleT = 0f; kusaEveningMoonHitsLeft = 0;
            yutaStunSukunaT = 0f; sukunaGrabbedT = 0f;
            orbs.Clear(); slashes.Clear();

            heianForm = true; woundedMeguna = false; damageMult = 2.0f;
            tenShadowsDestroyed = true; finaleLocked1Pct = false; shrineDisabled = false;
            sukunaMaxHp = SUKUNA_MAX_HP * 2.0f;
            sukunaHp = Math.Max(sukunaHp, sukunaMaxHp * 0.72f);
            sukunaHpLag = sukunaHp;
            paralyzeT = 0f; lightningStacks = 0; worldSlashChantT = 0f;
            sukunaOutput = 1.0f; sukunaHeartWound = false;

            ResetRound7State();
            r7Active = true;
            miguelAlive = true;
            larueAlive = true;
            r7LockTarget = 0;
            lockOn = true;

            miguelX = -3.8f; miguelY = 0f; miguelZ = -8.5f; miguelYaw = 0f;
            larueX = 5.4f; larueY = 0f; larueZ = -12.5f; larueYaw = 0f;
            sukunaX = 0f; sukunaY = 0f; sukunaZ = 10f; sukunaYaw = GameMath.PI;

            phase = ShinjukuPhase.MiguelLarueIntro;
            phaseT = 0f;
            SetSubtitle("「只有我和你两个人，可是连特级咒术师都得头疼的组合啊！」", 3.4f, 0f);
            Emit("r7_intro_start", "米格尔 & 拉鲁", miguelX, 1.4f, miguelZ, 0f, 0f);
            Emit("sfx", "heavyhit", miguelX, 1.0f, miguelZ, 0.90f, 0f);
        }

        public void StartMiguelLaruePreview()
        {
            Reset();
            inRuins = true;
            openingPurpleActive = false;
            openingResolved = true;
            gojoHp = 0f; gojoHpLag = 0f;
            gojoBisected = true; gojoCorpseX = 0f; gojoCorpseZ = -2f; gojoCorpseYaw = 0f;
            infinityActive = false; adaptProgress = 100f; adaptWheelStep = 8;
            shrineDisabled = false; tenShadowsDestroyed = true;
            sukunaMaxHp = SUKUNA_MAX_HP * 2.0f;
            sukunaHp = sukunaMaxHp; sukunaHpLag = sukunaMaxHp;
            Emit("enter_ruins", "", 0f, 0f, 0f, 0f, 0f);
            Emit("gojo_bisected", "五条悟腰斩", gojoCorpseX, 0.2f, gojoCorpseZ, gojoCorpseYaw, 0f);
            BeginMiguelLarueIntro();
        }

        private void BeginAwakenedYujiBattle()
        {
            kashimoActive = false; mbaActive = false; shrineActive = false;
            uvActive = false; uvClashActive = false; playerStunT = 0f;
            r3Active = false; r4Active = false; r5Active = false; r6Active = false; r7Active = false;
            miguelAlive = false; larueAlive = false; larueHeartPullT = 0f; larueStaggerT = 0f;
            miguelPrayerActive = false; larueHandTeleT = 0f;
            orbs.Clear(); slashes.Clear();

            heianForm = true; woundedMeguna = false; damageMult = 2.0f;
            tenShadowsDestroyed = true; finaleLocked1Pct = false; shrineDisabled = false;
            sukunaMaxHp = SUKUNA_MAX_HP * 2.0f;
            sukunaHp = Math.Max(sukunaHp, sukunaMaxHp * 0.72f);
            sukunaHpLag = sukunaHp;
            paralyzeT = 0f; lightningStacks = 0; worldSlashChantT = 0f;
            sukunaOutput = 1.0f; sukunaHeartWound = false;

            ResetRound8State();
            r8Active = true;
            yujiAlive = true;
            yujiPhase2 = true;
            yujiRctDone = true;
            yujiMaxHp = R8_YUJI_MAX_HP;
            yujiHp = R8_YUJI_MAX_HP;
            yujiHpLag = R8_YUJI_MAX_HP;
            yujiX = -3.6f; yujiY = 0f; yujiZ = -7.5f; yujiYaw = 0f;
            yujiAtkCd = 1.15f; yujiAnimT = 0f; yujiHitFlashT = 0f;
            yujiAwakenBfStacks = 1; // Awakened by Ch. 256 blindside Black Flash!
            chosoAlive = true;
            chosoX = 5.6f; chosoY = 0f; chosoZ = -12.5f; chosoYaw = 0f;
            chosoHp = CHOSO_MAX_HP; chosoHpLag = CHOSO_MAX_HP;
            r8LockTarget = 0;
            lockOn = true;

            sukunaX = 0f; sukunaY = 0f; sukunaZ = 10f; sukunaYaw = GameMath.PI;
            phase = ShinjukuPhase.AwakenedYujiBattle;
            phaseT = 0f;
            SetSubtitle("第 8 战：觉醒虎杖悠仁（御厨子 · 七连黑闪）& 胀相（赤血操术）！", 3.4f, 4f);
            Emit("r8_battle_start", "觉醒虎杖 & 胀相", yujiX, 1.5f, yujiZ, 0f, 0f);
            Emit("sfx", "jjk_black_flash", yujiX, 1.4f, yujiZ, 0.95f, 0f);
        }

        public void StartAwakenedYujiPreview()
        {
            Reset();
            inRuins = true;
            openingPurpleActive = false;
            openingResolved = true;
            gojoHp = 0f; gojoHpLag = 0f;
            gojoBisected = true; gojoCorpseX = 0f; gojoCorpseZ = -2f; gojoCorpseYaw = 0f;
            infinityActive = false; adaptProgress = 100f; adaptWheelStep = 8;
            shrineDisabled = false; tenShadowsDestroyed = true;
            sukunaMaxHp = SUKUNA_MAX_HP * 2.0f;
            sukunaHp = sukunaMaxHp; sukunaHpLag = sukunaMaxHp;
            Emit("enter_ruins", "", 0f, 0f, 0f, 0f, 0f);
            Emit("gojo_bisected", "五条悟腰斩", gojoCorpseX, 0.2f, gojoCorpseZ, gojoCorpseYaw, 0f);
            BeginAwakenedYujiBattle();
        }

        private void ResetRound5And6State()
        {
            r5Active = false; makiAlive = false;
            makiX = 0f; makiY = 0f; makiZ = 20f; makiYaw = GameMath.PI;
            makiHp = MAKI_MAX_HP; makiMaxHp = MAKI_MAX_HP; makiHpLag = MAKI_MAX_HP;
            makiAtkCd = 1.1f; makiBlitzCd = 4.6f; makiIaiCd = 6.8f;
            makiIaiTeleT = 0f; makiIaiStartX = 0f; makiIaiStartZ = 0f; makiIaiTargetX = 0f; makiIaiTargetZ = 0f;
            makiAnimT = 0f; makiHitFlashT = 0f; makiStealthT = 0f; makiAirHopT = 0f;
            makiAmbushDodged = false; makiAmbushResolved = false;
            makiRangedDismantleHits = 0;
            sukunaHeartWound = false; soulTraumaT = 0f;
            makiFinisherT = 0f; makiFinisherHitDone = false;
            _makiStrafeDir = 1f; _makiComboLeft = 0;

            r6Active = false; kusaAlive = false;
            kusaX = 0f; kusaY = 0f; kusaZ = -9f; kusaYaw = 0f;
            kusaHp = KUSAKABE_MAX_HP; kusaMaxHp = KUSAKABE_MAX_HP; kusaHpLag = KUSAKABE_MAX_HP;
            kusaAtkCd = 1.4f; kusaAnimT = 0f; kusaHitFlashT = 0f;
            kusaSimpleDomainActive = false; kusaSimpleDomainR = SIMPLE_DOMAIN_RADIUS; kusaSimpleDomainCd = 0f;
            kusaInterceptCd = 0f; kusaInterceptRecoveryT = 0f; kusaDomainBrokenT = 0f;
            kusaEveningMoonCd = 9.0f; kusaEveningMoonTeleT = 0f; kusaEveningMoonTickT = 0f; kusaEveningMoonHitsLeft = 0;
            kusaPhase2Blade = false; kusaKickCd = 5.5f;
            kusaFinisherT = 0f; kusaFinisherHitDone = false;
            _kusaStrafeDir = -1f;
        }

        private void BeginMakiAmbush()
        {
            kashimoActive = false; mbaActive = false; shrineActive = false;
            uvActive = false; uvClashActive = false; playerStunT = 0f;
            r3Active = false; r4Active = false; yutaAlive = false; yujiAlive = false; rikaActive = false;
            yutaDomainOpen = false; hwbActive = false; hwbT = 0f; jacobChargeT = 0f;
            yutaStunSukunaT = 0f; sukunaGrabbedT = 0f;
            orbs.Clear(); slashes.Clear();

            heianForm = true; woundedMeguna = false; damageMult = 2.0f;
            tenShadowsDestroyed = true; finaleLocked1Pct = false;
            sukunaMaxHp = SUKUNA_MAX_HP * 2.0f;
            sukunaHp = Math.Max(sukunaHp, sukunaMaxHp * 0.70f);
            sukunaHpLag = sukunaHp;
            paralyzeT = 0f; lightningStacks = 0; worldSlashChantT = 0f;

            ResetRound5And6State();
            r5Active = true;
            makiAlive = true;
            lockOn = true;
            sukunaX = 0f; sukunaY = 0f; sukunaZ = 8f; sukunaYaw = GameMath.PI;
            makiX = 0f; makiY = 0f; makiZ = 20f; makiYaw = GameMath.PI;
            makiHp = MAKI_MAX_HP; makiHpLag = MAKI_MAX_HP;

            phase = ShinjukuPhase.MakiAmbush;
            phaseT = 0f;
            SetSubtitle("彻底消除气息的“零咒力”——禅院真希，突袭贯穿宿傩心脏！", 2.8f, 4f);
            Emit("maki_ambush_start", "禅院真希突袭", makiX, 1.3f, makiZ, 0f, 0f);
            Emit("sfx", "dash", makiX, 1.2f, makiZ, 1.25f, 0f);
        }

        private void BeginKusakabeIntro()
        {
            kashimoActive = false; mbaActive = false; shrineActive = false;
            uvActive = false; uvClashActive = false; playerStunT = 0f;
            r3Active = false; r4Active = false; r5Active = false; makiAlive = false;
            sukunaHeartWound = false; soulTraumaT = 0f;
            orbs.Clear(); slashes.Clear();

            heianForm = true; woundedMeguna = false; damageMult = 2.0f;
            tenShadowsDestroyed = true; finaleLocked1Pct = false;
            sukunaMaxHp = SUKUNA_MAX_HP * 2.0f;
            sukunaHp = Math.Max(sukunaHp, sukunaMaxHp * 0.70f);
            sukunaHpLag = sukunaHp;
            paralyzeT = 0f; lightningStacks = 0; worldSlashChantT = 0f;

            r6Active = true;
            kusaAlive = true;
            kusaX = 0f; kusaY = 0f; kusaZ = -9f; kusaYaw = 0f;
            kusaHp = KUSAKABE_MAX_HP; kusaMaxHp = KUSAKABE_MAX_HP; kusaHpLag = KUSAKABE_MAX_HP;
            kusaAtkCd = 1.4f; kusaAnimT = 0f; kusaHitFlashT = 0f;
            kusaSimpleDomainActive = true; kusaSimpleDomainR = SIMPLE_DOMAIN_RADIUS; kusaSimpleDomainCd = 0f;
            kusaInterceptCd = 0f; kusaInterceptRecoveryT = 0f; kusaDomainBrokenT = 0f;
            kusaEveningMoonCd = 7.5f; kusaEveningMoonTeleT = 0f; kusaEveningMoonTickT = 0f; kusaEveningMoonHitsLeft = 0;
            kusaPhase2Blade = false; kusaKickCd = 5.5f;
            kusaFinisherT = 0f; kusaFinisherHitDone = false;
            lockOn = true;

            sukunaX = 0f; sukunaY = 0f; sukunaZ = 10f; sukunaYaw = GameMath.PI;
            phase = ShinjukuPhase.KusakabeIntro;
            phaseT = 0f;
            SetSubtitle("除了御三家以外，最强的一级咒术师是谁？——“那还用说吗，当然是日下部啊。”", 3.4f, 1f);
            Emit("kusa_intro_start", "日下部笃也 · 新阴流", kusaX, 1.3f, kusaZ, kusaSimpleDomainR, 0f);
            Emit("sfx", "jjk_domain", kusaX, 1.2f, kusaZ, 0.90f, 0f);
        }

        public void StartMakiPreview()
        {
            Reset();
            inRuins = true;
            openingPurpleActive = false;
            openingResolved = true;
            gojoHp = 0f; gojoHpLag = 0f;
            gojoBisected = true; gojoCorpseX = 0f; gojoCorpseZ = -2f; gojoCorpseYaw = 0f;
            infinityActive = false; adaptProgress = 100f; adaptWheelStep = 8;
            shrineDisabled = true; tenShadowsDestroyed = true;
            sukunaMaxHp = SUKUNA_MAX_HP * 2.0f;
            sukunaHp = sukunaMaxHp; sukunaHpLag = sukunaMaxHp;
            Emit("enter_ruins", "", 0f, 0f, 0f, 0f, 0f);
            Emit("gojo_bisected", "五条悟腰斩", gojoCorpseX, 0.2f, gojoCorpseZ, gojoCorpseYaw, 0f);
            BeginMakiAmbush();
        }

        public void StartKusakabePreview()
        {
            Reset();
            inRuins = true;
            openingPurpleActive = false;
            openingResolved = true;
            gojoHp = 0f; gojoHpLag = 0f;
            gojoBisected = true; gojoCorpseX = 0f; gojoCorpseZ = -2f; gojoCorpseYaw = 0f;
            infinityActive = false; adaptProgress = 100f; adaptWheelStep = 8;
            shrineDisabled = false; tenShadowsDestroyed = true;
            sukunaMaxHp = SUKUNA_MAX_HP * 2.0f;
            sukunaHp = sukunaMaxHp; sukunaHpLag = sukunaMaxHp;
            Emit("enter_ruins", "", 0f, 0f, 0f, 0f, 0f);
            Emit("gojo_bisected", "五条悟腰斩", gojoCorpseX, 0.2f, gojoCorpseZ, gojoCorpseYaw, 0f);
            BeginKusakabeIntro();
        }

        public void DamageMaki(float amount, string source)
        {
            if (phase != ShinjukuPhase.MakiBattle || !makiAlive || amount <= 0f) return;
            if (CanTriggerSukunaBlackFlash(source)) ApplySukunaBlackFlashBonus(ref amount, ref source, makiX, makiY, makiZ);
            makiHp = Math.Max(0f, makiHp - amount);
            makiHitFlashT = 0.14f;
            Emit("maki_dmg", source, makiX, makiY + 2.1f, makiZ, amount, 0f);

            float trig = MAKI_MAX_HP * MAKI_FINISHER_PCT;
            if (makiHp <= trig)
            {
                makiHp = trig;
                makiIaiTeleT = 0f;
                makiStealthT = 0f;
                orbs.Clear();
                slashes.Clear();
                phase = ShinjukuPhase.MakiBlackFlashFinisher;
                phaseT = 0f;
                makiFinisherT = 0f;
                makiFinisherHitDone = false;
                SetSubtitle("「你强加给我的角色——让我首次产生了想要证明的欲望！」", 3.0f, 4f);
                Emit("maki_finisher_start", "极度亢奋 · 全力黑闪", sukunaX, 1.5f, sukunaZ, 0f, 0f);
                Emit("sfx", "heavyhit", makiX, 1.4f, makiZ, 1.15f, 0f);
            }
        }

        private void UpdateMaki(float dt)
        {
            if (!makiAlive) return;
            makiAnimT = Math.Max(0f, makiAnimT - dt);
            float dx = sukunaX - makiX, dz = sukunaZ - makiZ;
            float dist = GameMath.Hypot(dx, dz);
            if (dist > 0.05f) makiYaw = (float)Math.Atan2(dx, dz);

            // Air-hop vertical arc during zero-CE stealth blitz
            if (makiAirHopT > 0f)
            {
                makiAirHopT = Math.Max(0f, makiAirHopT - dt);
                float u = 1f - makiAirHopT / 0.60f;
                makiY = (float)Math.Sin(u * GameMath.PI) * 3.8f;
            }
            else makiY = 0f;

            // Iai linear flash thrust (0.65s telegraph -> 14m dash)
            if (makiIaiTeleT > 0f)
            {
                makiIaiTeleT -= dt;
                if (makiIaiTeleT <= 0f)
                {
                    makiIaiTeleT = 0f;
                    makiIaiCd = 6.8f;
                    makiAnimT = 0.44f;
                    float tx = makiIaiTargetX, tz = makiIaiTargetZ;
                    ClampToArena(ref tx, ref tz, 1.0f);
                    makiX = tx; makiZ = tz;
                    EmitLine("maki_iai_dash", makiIaiStartX, 1.3f, makiIaiStartZ, makiX, 1.3f, makiZ, 125f);
                    Emit("sfx", "jjk_slash", makiX, 1.3f, makiZ, 1.25f, 0f);
                    float dSeg = DistPointToSegment(sukunaX, sukunaZ, makiIaiStartX, makiIaiStartZ, makiX, makiZ);
                    if (dSeg <= 2.3f) DamageSukunaFromR56(125f, "释魂刀·拔刀突刺", true);
                }
                return;
            }

            // Aggressive zero-CE flanking chase
            float spd = 14.4f;
            if (dist > 3.1f)
            {
                float nx = dx / dist, nz = dz / dist;
                float lx = -nz * _makiStrafeDir, lz = nx * _makiStrafeDir;
                makiX += (nx * 0.86f + lx * 0.48f) * spd * dt;
                makiZ += (nz * 0.86f + lz * 0.48f) * spd * dt;
                ClampToArena(ref makiX, ref makiZ, 0.9f);
            }

            // Air-Hop Stealth Blitz
            makiBlitzCd -= dt;
            if (makiBlitzCd <= 0f && dist >= 4.2f)
            {
                makiBlitzCd = 4.6f;
                makiStealthT = 0.60f;
                makiAirHopT = 0.60f;
                _makiStrafeDir = -_makiStrafeDir;
                float ang = (float)Math.Atan2(-dz, -dx) + _makiStrafeDir * 1.15f;
                makiX = sukunaX + (float)Math.Cos(ang) * 4.8f;
                makiZ = sukunaZ + (float)Math.Sin(ang) * 4.8f;
                ClampToArena(ref makiX, ref makiZ, 1.2f);
                Emit("maki_air_hop", "零咒力 · 踏空隐匿", makiX, 1.2f, makiZ, 0f, 3.2f);
                Emit("sfx", "dash", makiX, 1.2f, makiZ, 1.32f, 0f);
            }

            // SSK 3-hit melee combo
            makiAtkCd -= dt;
            if (dist <= 3.9f && makiAtkCd <= 0f)
            {
                if (_makiComboLeft <= 0) _makiComboLeft = 3;
                _makiComboLeft--;
                makiAtkCd = _makiComboLeft > 0 ? 0.48f : 1.55f;
                makiAnimT = 0.34f;
                soulTraumaT = 3.5f;
                Emit("maki_ssk_slash", "", sukunaX, 1.35f, sukunaZ, makiYaw, 0f);
                Emit("sfx", "jjk_slash", makiX, 1.3f, makiZ, 1.15f, 0f);
                DamageSukunaFromR56(72f, "释魂刀·裂魂斩", true);
            }

            // Iai thrust trigger
            makiIaiCd -= dt;
            if (makiIaiCd <= 0f && dist >= 4.5f && dist <= 15.5f)
            {
                makiIaiTeleT = 0.65f;
                makiIaiStartX = makiX; makiIaiStartZ = makiZ;
                float nx = dist > 0.05f ? dx / dist : 0f;
                float nz = dist > 0.05f ? dz / dist : 1f;
                makiIaiTargetX = makiX + nx * 14f;
                makiIaiTargetZ = makiZ + nz * 14f;
                EmitLine("maki_iai_tele", makiX, 1.3f, makiZ, makiIaiTargetX, 1.3f, makiIaiTargetZ, 0.65f);
                Emit("sfx", "blip", makiX, 1.4f, makiZ, 1.45f, 0f);
            }
        }

        public void DamageKusakabe(float amount, string source)
        {
            if (phase != ShinjukuPhase.KusakabeBattle || !kusaAlive || amount <= 0f) return;

            if (kusaSimpleDomainActive && kusaDomainBrokenT <= 0f)
            {
                if (source == "灶「开」" || source == "世界斩" || source == "御厨子·解" || source == "御厨子·捌")
                {
                    kusaSimpleDomainActive = false;
                    kusaDomainBrokenT = KUSAKABE_BROKEN_STUN;
                    kusaSimpleDomainCd = 7.5f;
                    kusaEveningMoonTeleT = 0f;
                    kusaEveningMoonHitsLeft = 0;
                    SetSubtitle("简易领域轰碎！日下部笃也陷入 3.5 秒崩解易伤（+30%）！", 2.6f, 0f);
                    Emit("kusa_domain_shatter", "简易领域崩解！", kusaX, 0.5f, kusaZ, 0f, kusaSimpleDomainR);
                    Emit("sfx", "explode", kusaX, 1.2f, kusaZ, 0.85f, 0f);
                }
                else if (source == "解")
                {
                    amount *= (1.0f - SIMPLE_DOMAIN_REDUCE);
                    Emit("kusa_domain_reduce", "简易领域 -40%", kusaX, kusaY + 1.6f, kusaZ, amount, 0f);
                }
            }

            if (kusaDomainBrokenT > 0f) amount *= KUSAKABE_BROKEN_VULN;
            if (CanTriggerSukunaBlackFlash(source)) ApplySukunaBlackFlashBonus(ref amount, ref source, kusaX, kusaY, kusaZ);

            kusaHp = Math.Max(0f, kusaHp - amount);
            kusaHitFlashT = 0.14f;
            Emit("kusa_dmg", source, kusaX, kusaY + 2.1f, kusaZ, amount, 0f);

            if (!kusaPhase2Blade && kusaHp > 0f && kusaHp <= KUSAKABE_MAX_HP * 0.40f)
            {
                kusaPhase2Blade = true;
                SetSubtitle("「断了又如何——用咒力接上就是了！」（咒力刀刃二阶段！）", 3.0f, 1f);
                Emit("kusa_energy_blade", "断刀续接咒力刃！", kusaX, 1.4f, kusaZ, 0f, 0f);
                Emit("sfx", "formup", kusaX, 1.3f, kusaZ, 1.1f, 0f);
            }

            float trig = KUSAKABE_MAX_HP * KUSAKABE_FINISHER_PCT;
            if (kusaHp <= trig)
            {
                kusaHp = trig;
                kusaSimpleDomainActive = false;
                kusaEveningMoonTeleT = 0f;
                kusaEveningMoonHitsLeft = 0;
                orbs.Clear();
                slashes.Clear();
                phase = ShinjukuPhase.KusakabeXSlashFinisher;
                phaseT = 0f;
                kusaFinisherT = 0f;
                kusaFinisherHitDone = false;
                SetSubtitle("宿傩单手捏住咒力刀刃——「看好了，接下来就是这一招。」", 3.0f, 4f);
                Emit("kusa_finisher_start", "不动零前置「解」", sukunaX, 1.5f, sukunaZ, 0f, 0f);
                Emit("sfx", "heavyhit", kusaX, 1.4f, kusaZ, 1.1f, 0f);
            }
        }

        private void UpdateKusakabe(float dt)
        {
            if (!kusaAlive) return;
            kusaAnimT = Math.Max(0f, kusaAnimT - dt);
            float dx = sukunaX - kusaX, dz = sukunaZ - kusaZ;
            float dist = GameMath.Hypot(dx, dz);
            if (dist > 0.05f) kusaYaw = (float)Math.Atan2(dx, dz);

            // Re-open Simple Domain after shatter cooldown
            if (!kusaSimpleDomainActive && kusaDomainBrokenT <= 0f && kusaSimpleDomainCd <= 0f)
            {
                kusaSimpleDomainActive = true;
                kusaSimpleDomainR = SIMPLE_DOMAIN_RADIUS;
                SetSubtitle("日下部笃也重新展开「新阴流 · 简易领域」！", 2.2f, 1f);
                Emit("kusa_domain_reopen", "新阴流 · 简易领域", kusaX, 0.3f, kusaZ, kusaSimpleDomainR, 0f);
                Emit("sfx", "jjk_domain", kusaX, 1.1f, kusaZ, 0.85f, 0f);
            }

            // Broken / Parry recovery opening window (perfect for [RMB] 捌!)
            if (kusaDomainBrokenT > 0f || kusaInterceptRecoveryT > 0f) return;

            // Evening Moon (夕月) 5-hit iai barrage
            if (kusaEveningMoonTeleT > 0f)
            {
                kusaEveningMoonTeleT -= dt;
                if (kusaEveningMoonTeleT <= 0f)
                {
                    kusaEveningMoonTeleT = 0f;
                    kusaEveningMoonHitsLeft = 5;
                    kusaEveningMoonTickT = 0.02f;
                    kusaEveningMoonCd = kusaPhase2Blade ? 7.2f : 9.0f;
                    SetSubtitle("「新阴流 · 夕月」—— 超高速五连居合！", 2.0f, 1f);
                }
                return;
            }
            if (kusaEveningMoonHitsLeft > 0)
            {
                kusaEveningMoonTickT -= dt;
                if (kusaEveningMoonTickT <= 0f)
                {
                    kusaEveningMoonHitsLeft--;
                    kusaEveningMoonTickT = 0.22f;
                    kusaAnimT = 0.26f;
                    Emit("kusa_evening_moon_slash", "夕月", sukunaX, 1.35f, sukunaZ, kusaYaw + kusaEveningMoonHitsLeft * 0.7f, 0f);
                    Emit("sfx", "jjk_slash", sukunaX, 1.3f, sukunaZ, 1.18f, 0f);
                    if (dist <= kusaSimpleDomainR + 1.5f)
                        DamageSukunaFromR56(48f, "夕月·居合斩", false);
                }
                return;
            }

            // Disciplined swordsman spacing
            float spd = kusaPhase2Blade ? 10.6f : 8.6f;
            if (dist > 0.1f)
            {
                float nx = dx / dist, nz = dz / dist;
                float lx = -nz * _kusaStrafeDir, lz = nx * _kusaStrafeDir;
                float fwd = dist > 6.8f ? 0.72f : (dist < 3.6f ? -0.32f : 0.05f);
                kusaX += (nx * fwd + lx * 0.65f) * spd * dt;
                kusaZ += (nz * fwd + lz * 0.65f) * spd * dt;
                ClampToArena(ref kusaX, ref kusaZ, 0.9f);
            }

            // Simple Domain Melee Auto-Intercept!
            if (kusaSimpleDomainActive && dist <= 4.2f && kusaInterceptCd <= 0f)
            {
                kusaInterceptCd = 2.6f;
                kusaInterceptRecoveryT = 0.80f;
                kusaAnimT = 0.38f;
                Emit("kusa_melee_intercept", "自动迎击！", sukunaX, 1.35f, sukunaZ, kusaYaw, 0f);
                Emit("sfx", "block", kusaX, 1.3f, kusaZ, 1.18f, 0f);
                DamageSukunaFromR56(68f, "简易领域·自动迎击", false);
                return;
            }

            // Phase 2 knockback flying kick
            kusaKickCd -= dt;
            if (kusaPhase2Blade && dist <= 4.8f && kusaKickCd <= 0f)
            {
                kusaKickCd = 5.5f;
                kusaAnimT = 0.36f;
                if (dist > 0.1f)
                {
                    sukunaX += (dx / dist) * 4.5f;
                    sukunaZ += (dz / dist) * 4.5f;
                    ClampToArena(ref sukunaX, ref sukunaZ, 0.7f);
                }
                Emit("kusa_kick", "飞踢击退！", sukunaX, 1.2f, sukunaZ, kusaYaw, 3.6f);
                Emit("sfx", "heavyhit", sukunaX, 1.2f, sukunaZ, 0.95f, 0f);
                DamageSukunaFromR56(65f, "日下部·飞踢", false);
                return;
            }

            // Standard katana slash
            kusaAtkCd -= dt;
            if (dist <= 4.0f && kusaAtkCd <= 0f)
            {
                kusaAtkCd = kusaPhase2Blade ? 1.15f : 1.55f;
                kusaAnimT = 0.32f;
                Emit("kusa_katana_slash", "", sukunaX, 1.35f, sukunaZ, kusaYaw, 0f);
                Emit("sfx", "jjk_slash", kusaX, 1.3f, kusaZ, 1.0f, 0f);
                DamageSukunaFromR56(kusaPhase2Blade ? 72f : 58f, kusaPhase2Blade ? "咒力刀刃" : "拔刀斩", false);
            }

            // Evening Moon telegraph
            kusaEveningMoonCd -= dt;
            if (kusaEveningMoonCd <= 0f && kusaSimpleDomainActive && dist <= kusaSimpleDomainR + 1.5f)
            {
                kusaEveningMoonTeleT = 0.75f;
                Emit("kusa_evening_moon_tele", "夕月蓄力！准备 [Shift] 闪避！", kusaX, 0.3f, kusaZ, 0.75f, kusaSimpleDomainR);
                Emit("sfx", "blip", kusaX, 1.3f, kusaZ, 1.4f, 0f);
            }
        }

        public void DamageSukunaFromR56(float amount, string source, bool isMaki)
        {
            if ((phase != ShinjukuPhase.MakiBattle && phase != ShinjukuPhase.KusakabeBattle) || amount <= 0f) return;
            if (sukunaInvulnT > 0f) return;
            sukunaHp = Math.Max(0f, sukunaHp - amount);
            sukunaHitFlashT = 0.18f;
            flashRed = Math.Max(flashRed, 0.42f);
            shake = Math.Max(shake, 0.50f);
            Emit("sukuna_dmg", source, sukunaX, sukunaY + 2.0f, sukunaZ, amount, 0f);
            Emit("sfx", "hurt", sukunaX, sukunaY, sukunaZ, 0.95f, 0f);
            if (sukunaHp <= 0f)
            {
                phase = ShinjukuPhase.Defeat;
                phaseT = 0f;
                Emit("defeat", isMaki ? "宿傩败于零咒力天与咒缚・禅院真希……" : "宿傩败于最强一级咒术师・日下部笃也……", sukunaX, sukunaY, sukunaZ, 0f, 0f);
            }
        }

        // -------------------------------------------------------------------
        // Round 7: Miguel & Larue (Ch. 254-256 — Hardcore 1B)
        // -------------------------------------------------------------------
        public void DamageMiguel(float amount, string source)
        {
            if (phase != ShinjukuPhase.MiguelLarueBattle || !miguelAlive || amount <= 0f) return;
            if (miguelStunT > 0f) amount *= 1.30f;
            if (CanTriggerSukunaBlackFlash(source)) ApplySukunaBlackFlashBonus(ref amount, ref source, miguelX, miguelY, miguelZ);
            miguelHp = Math.Max(0f, miguelHp - amount);
            miguelHitFlashT = 0.14f;
            Emit("miguel_dmg", source, miguelX, miguelY + 2.1f, miguelZ, amount, 0f);
            CheckTriggerR7Finisher();
        }

        public void DamageLarue(float amount, string source)
        {
            if (phase != ShinjukuPhase.MiguelLarueBattle || !larueAlive || amount <= 0f) return;
            if (CanTriggerSukunaBlackFlash(source)) ApplySukunaBlackFlashBonus(ref amount, ref source, larueX, larueY, larueZ);
            larueHp = Math.Max(0f, larueHp - amount);
            larueHitFlashT = 0.14f;
            Emit("larue_dmg", source, larueX, larueY + 2.1f, larueZ, amount, 0f);
            if (larueHp <= 0f)
            {
                larueAlive = false;
                larueHeartPullT = 0f;
                larueStaggerT = 0f;
                larueHandTeleT = 0f;
                r7LockTarget = 0;
                Emit("feedback", "拉鲁倒下！「心抓」视线夺取已解除！", larueX, 1.3f, larueZ, 0f, 0f);
                CheckTriggerR7Finisher();
            }
        }

        private void CheckTriggerR7Finisher()
        {
            if (phase != ShinjukuPhase.MiguelLarueBattle) return;
            float trig = miguelAlive ? MIGUEL_MAX_HP * (!larueAlive ? 0.30f : MIGUEL_FINISHER_PCT) : MIGUEL_MAX_HP;
            if (miguelHp <= trig)
            {
                miguelHp = Math.Max(trig, miguelHp);
                miguelPrayerActive = false;
                larueHeartPullT = 0f;
                larueStaggerT = 0f;
                larueHandTeleT = 0f;
                orbs.Clear();
                slashes.Clear();
                phase = ShinjukuPhase.YujiReturnBlackFlash;
                phaseT = 0f;
                r7FinisherT = 0f;
                r7FinisherHitDone = false;
                SetSubtitle("米格尔：「收工了！」—— 拉鲁拼尽余力发动终极「心抓」牵制宿傩！", 2.0f, 3f);
                Emit("r7_finisher_start", "终极心抓牵制！", larueX, 1.4f, larueZ, 0f, 0f);
                Emit("sfx", "heavyhit", larueX, 1.2f, larueZ, 0.95f, 0f);
            }
        }

        private void UpdateMiguelAndLarue(float dt)
        {
            // Miguel AI: Prayer Song rhythm aura + point-burst melee rush
            if (miguelAlive)
            {
                if (miguelStunT > 0f)
                {
                    // Panicking after [Q] Malevolent Shrine broke Prayer Song
                }
                else
                {
                    if (miguelPrayerActive)
                    {
                        miguelPrayerT -= dt;
                        if (miguelPrayerT <= 0f)
                        {
                            miguelPrayerActive = false;
                            miguelPrayerCd = MIGUEL_PRAYER_CD;
                            Emit("feedback", "米格尔「祈祷歌」暂歇！", miguelX, 1.5f, miguelZ, 0f, 0f);
                        }
                    }
                    else
                    {
                        miguelPrayerCd -= dt;
                        if (miguelPrayerCd <= 0f)
                        {
                            miguelPrayerActive = true;
                            miguelPrayerT = MIGUEL_PRAYER_DUR;
                            Emit("miguel_prayer_start", "「祈祷歌 · 律动！」（[Q] 领域可打断！）", miguelX, 0.25f, miguelZ, MIGUEL_PRAYER_DUR, MIGUEL_PRAYER_RADIUS);
                            Emit("sfx", "formup", miguelX, 1.2f, miguelZ, 1.08f, 0f);
                        }
                    }

                    float dx = sukunaX - miguelX, dz = sukunaZ - miguelZ;
                    float dist = GameMath.Hypot(dx, dz);
                    miguelYaw = (float)Math.Atan2(dx, dz);
                    float spd = miguelPrayerActive ? 13.8f : 11.0f;
                    if (dist > 2.8f)
                    {
                        float nx = dx / dist, nz = dz / dist;
                        float lx = -nz * _miguelStrafeDir, lz = nx * _miguelStrafeDir;
                        miguelX += (nx * 0.85f + lx * 0.42f) * spd * dt;
                        miguelZ += (nz * 0.85f + lz * 0.42f) * spd * dt;
                        ClampToArena(ref miguelX, ref miguelZ, 0.9f);
                    }
                    miguelAtkCd -= dt;
                    if (dist <= 3.8f && miguelAtkCd <= 0f)
                    {
                        miguelAtkCd = miguelPrayerActive ? 1.15f : 1.55f;
                        miguelAnimT = 0.34f;
                        float dmg = miguelPrayerActive ? 70f : 56f;
                        Emit("miguel_punch", miguelPrayerActive ? "点爆发 · 重拳！" : "重拳", sukunaX, 1.35f, sukunaZ, miguelYaw, 0f);
                        Emit("sfx", "heavyhit", sukunaX, 1.2f, sukunaZ, 0.95f, 0f);
                        if (dist > 0.1f)
                        {
                            sukunaX += (dx / dist) * 2.4f;
                            sukunaZ += (dz / dist) * 2.4f;
                            ClampToArena(ref sukunaX, ref sukunaZ, 0.7f);
                        }
                        DamageSukunaFromR7(dmg, miguelPrayerActive ? "米格尔·祈祷重拳" : "米格尔·拳击", false);
                    }
                }
            }

            // Larue AI: ranged Heart Catch spectral giant hand + Hardcore 0.6s stagger pull!
            if (larueAlive)
            {
                float dx = sukunaX - larueX, dz = sukunaZ - larueZ;
                float dist = GameMath.Hypot(dx, dz);
                larueYaw = (float)Math.Atan2(dx, dz);
                float spd = 8.4f;
                if (dist > 0.1f)
                {
                    float nx = dx / dist, nz = dz / dist;
                    float lx = -nz * _larueStrafeDir, lz = nx * _larueStrafeDir;
                    float fwd = dist < 9.0f ? -0.65f : (dist > 15.0f ? 0.65f : 0f);
                    larueX += (nx * fwd + lx * 0.72f) * spd * dt;
                    larueZ += (nz * fwd + lz * 0.72f) * spd * dt;
                    ClampToArena(ref larueX, ref larueZ, 0.9f);
                }

                if (larueHandTeleT > 0f)
                {
                    larueHandTeleT -= dt;
                    if (larueHandTeleT <= 0f)
                    {
                        larueAnimT = 0.42f;
                        Emit("larue_hand_slam", "心抓·巨手拍击！", larueHandX, 0.4f, larueHandZ, larueYaw, 3.8f);
                        Emit("sfx", "heavyhit", larueHandX, 0.8f, larueHandZ, 1.0f, 0f);
                        if (GameMath.Hypot(sukunaX - larueHandX, sukunaZ - larueHandZ) <= 3.8f)
                            DamageSukunaFromR7(58f, "拉鲁·心抓巨手", false);
                    }
                }
                else
                {
                    larueAtkCd -= dt;
                    if (larueAtkCd <= 0f)
                    {
                        larueAtkCd = 3.8f;
                        larueHandTeleT = 0.65f;
                        larueHandX = sukunaX; larueHandZ = sukunaZ;
                        Emit("larue_hand_tele", "心抓巨手预警！", larueHandX, 0.25f, larueHandZ, 0.65f, 3.8f);
                        Emit("sfx", "blip", larueHandX, 1.0f, larueHandZ, 1.3f, 0f);
                    }
                }

                larueHeartCd -= dt;
                if (larueHeartCd <= 0f && larueHeartPullT <= 0f)
                {
                    larueHeartCd = LARUE_HEART_CATCH_CD;
                    larueHeartPullT = LARUE_HEART_PULL_DUR;
                    larueStaggerT = LARUE_HEART_STAGGER_DUR; // Hardcore 1B: 0.60s stagger!
                    r7LockTarget = 1;
                    lockOn = true;
                    if (miguelAlive) miguelAtkCd = Math.Min(miguelAtkCd, 0.72f);
                    SetSubtitle("拉鲁：「请把视线交给我吧！」（心抓硬直 0.6s · 强制锁定 2.0s！）", 2.4f, 3f);
                    Emit("larue_heart_catch", "心抓夺取视线！", larueX, 1.5f, larueZ, LARUE_HEART_PULL_DUR, 0f);
                    Emit("sfx", "jjk_infinity", larueX, 1.4f, larueZ, 1.25f, 0f);
                }
            }

            if (miguelAlive) SeparateBodies(ref sukunaX, ref sukunaZ, ref miguelX, ref miguelZ, 1.65f);
            if (larueAlive) SeparateBodies(ref sukunaX, ref sukunaZ, ref larueX, ref larueZ, 1.65f);
            if (miguelAlive && larueAlive) SeparateBodies(ref miguelX, ref miguelZ, ref larueX, ref larueZ, 2.4f);
        }

        public void DamageSukunaFromR7(float amount, string source, bool ignoreInvuln)
        {
            if (phase != ShinjukuPhase.MiguelLarueBattle || amount <= 0f) return;
            if (!ignoreInvuln && sukunaInvulnT > 0f) return;
            sukunaHp = Math.Max(0f, sukunaHp - amount);
            sukunaHitFlashT = 0.18f;
            flashRed = Math.Max(flashRed, 0.42f);
            shake = Math.Max(shake, 0.50f);
            Emit("sukuna_dmg", source, sukunaX, sukunaY + 2.0f, sukunaZ, amount, 0f);
            Emit("sfx", "hurt", sukunaX, sukunaY, sukunaZ, 0.95f, 0f);
            if (sukunaHp <= 0f)
            {
                phase = ShinjukuPhase.Defeat;
                phaseT = 0f;
                Emit("defeat", "宿傩败于米格尔「祈祷歌」与拉鲁「心抓」联手之下……", sukunaX, sukunaY, sukunaZ, 0f, 0f);
            }
        }

        // -------------------------------------------------------------------
        // Round 8: Awakened Yuji (7x BF + Scissor Dismantle) & Choso
        // -------------------------------------------------------------------
        public void DamageChoso(float amount, string source)
        {
            if (phase != ShinjukuPhase.AwakenedYujiBattle || !chosoAlive || amount <= 0f) return;
            if (CanTriggerSukunaBlackFlash(source)) ApplySukunaBlackFlashBonus(ref amount, ref source, chosoX, chosoY, chosoZ);
            chosoHp = Math.Max(0f, chosoHp - amount);
            chosoHitFlashT = 0.14f;
            Emit("choso_dmg", source, chosoX, chosoY + 2.1f, chosoZ, amount, 0f);
            if (chosoHp <= 0f)
            {
                chosoAlive = false;
                chosoSupernovaTeleT = 0f;
                chosoBeamTeleT = 0f;
                r8LockTarget = 0;
                Emit("feedback", "胀相重伤倒下！超新星与血盾已解除！", chosoX, 1.3f, chosoZ, 0f, 0f);
                CheckTriggerFugaClimax();
            }
        }

        private void CheckTriggerFugaClimax()
        {
            if (phase != ShinjukuPhase.AwakenedYujiBattle) return;
            bool trigger = yujiHp <= R8_YUJI_MAX_HP * R8_CLIMAX_YUJI_PCT
                || (!chosoAlive && yujiHp <= R8_YUJI_MAX_HP * R8_CLIMAX_SOLO_YUJI_PCT);
            if (!trigger) return;

            yujiScissorTeleT = 0f;
            chosoSupernovaTeleT = 0f;
            chosoBeamTeleT = 0f;
            orbs.Clear();
            slashes.Clear();
            phase = ShinjukuPhase.FugaFurnaceClimax;
            phaseT = 0f;
            fugaClimaxT = 0f;
            fugaClimaxStage = 0;
            shrineActive = true;
            shrineElapsed = 0f;
            SetSubtitle("「领域展开 · 伏魔御厨子（99秒限定）」—— 斩击将全场碾作漫天咒力粉尘！", 2.4f, 4f);
            Emit("shrine_open", "伏魔御厨子·99秒", 0f, 0f, 0f, 0f, ARENA_RADIUS);
            Emit("r8_shrine99_open", "不完全伏魔御厨子", 0f, 0f, 0f, 99f, ARENA_RADIUS);
            Emit("sfx", "jjk_domain", 0f, 0f, 0f, 1.0f, 0f);
            flashRed = 0.65f;
            shake = 1.4f;
        }

        private void UpdateAwakenedYujiAndChoso(float dt)
        {
            // Awakened Yuji AI: aggressive close rush + 25% BF + modern Scissor Dismantle!
            if (yujiAlive)
            {
                float dx = sukunaX - yujiX, dz = sukunaZ - yujiZ;
                float dist = GameMath.Hypot(dx, dz);
                yujiYaw = (float)Math.Atan2(dx, dz);
                yujiAnimT = Math.Max(0f, yujiAnimT - dt);

                if (yujiScissorTeleT > 0f)
                {
                    yujiScissorTeleT -= dt;
                    if (yujiScissorTeleT <= 0f)
                    {
                        float fx = (float)Math.Sin(yujiScissorYaw), fz = (float)Math.Cos(yujiScissorYaw);
                        float ex = yujiScissorX + fx * 9.5f, ez = yujiScissorZ + fz * 9.5f;
                        yujiAnimT = 0.38f;
                        EmitLine("yuji_scissor_cut", yujiScissorX, 0.35f, yujiScissorZ, ex, 0.35f, ez, yujiScissorYaw);
                        Emit("sfx", "jjk_slash", yujiScissorX, 1.0f, yujiScissorZ, 1.25f, 0f);
                        if (DistPointToSegment(sukunaX, sukunaZ, yujiScissorX, yujiScissorZ, ex, ez) <= 2.2f)
                            DamageSukunaFromR8(92f, "虎杖·裁剪「解」", false, 0f);
                    }
                }
                else
                {
                    float spd = 12.6f;
                    if (dist > 2.6f)
                    {
                        yujiX += (dx / dist) * spd * dt;
                        yujiZ += (dz / dist) * spd * dt;
                        ClampToArena(ref yujiX, ref yujiZ, 0.9f);
                    }
                    yujiAtkCd -= dt;
                    if (dist <= 3.6f && yujiAtkCd <= 0f)
                    {
                        yujiAtkCd = 1.05f;
                        yujiAnimT = 0.28f;
                        float dmg = 54f * (1f + 0.06f * yujiAwakenBfStacks);
                        Emit("yuji_punch", "觉醒拳击", sukunaX, 1.3f, sukunaZ, yujiYaw, 0f);
                        DamageSukunaFromR8(dmg, "觉醒虎杖·重击", true, R8_YUJI_BF_CHANCE);
                    }
                    yujiScissorCd -= dt;
                    if (yujiScissorCd <= 0f && dist <= 12.0f)
                    {
                        yujiScissorCd = 5.2f;
                        yujiScissorTeleT = 0.85f;
                        yujiScissorX = yujiX; yujiScissorZ = yujiZ;
                        yujiScissorYaw = yujiYaw;
                        Emit("yuji_scissor_tele", "裁剪「解」虚线预警！", yujiScissorX, 0.16f, yujiScissorZ, yujiScissorYaw, 9.5f);
                        Emit("sfx", "blip", yujiScissorX, 1.0f, yujiScissorZ, 1.4f, 0f);
                    }
                }
            }

            // Choso AI: Supernova floating mines + Piercing Blood crimson laser
            if (chosoAlive)
            {
                float dx = sukunaX - chosoX, dz = sukunaZ - chosoZ;
                float dist = GameMath.Hypot(dx, dz);
                chosoYaw = (float)Math.Atan2(dx, dz);
                if (dist > 0.1f)
                {
                    float nx = dx / dist, nz = dz / dist;
                    float lx = -nz * _chosoStrafeDir, lz = nx * _chosoStrafeDir;
                    float fwd = dist < 11.0f ? -0.60f : (dist > 17.0f ? 0.60f : 0f);
                    chosoX += (nx * fwd + lx * 0.72f) * 8.2f * dt;
                    chosoZ += (nz * fwd + lz * 0.72f) * 8.2f * dt;
                    ClampToArena(ref chosoX, ref chosoZ, 0.9f);
                }

                if (chosoSupernovaTeleT > 0f)
                {
                    chosoSupernovaTeleT -= dt;
                    if (chosoSupernovaTeleT <= 0f)
                    {
                        chosoAnimT = 0.36f;
                        Emit("choso_supernova_boom", "赤血操术·超新星！", chosoSupernovaX, 1.1f, chosoSupernovaZ, 0f, 5.5f);
                        Emit("sfx", "explode", chosoSupernovaX, 1.0f, chosoSupernovaZ, 0.85f, 0f);
                        if (GameMath.Hypot(sukunaX - chosoSupernovaX, sukunaZ - chosoSupernovaZ) <= 5.5f)
                            DamageSukunaFromR8(88f, "胀相·超新星", false, 0f);
                    }
                }
                else
                {
                    chosoSupernovaCd -= dt;
                    if (chosoSupernovaCd <= 0f)
                    {
                        chosoSupernovaCd = 7.2f;
                        chosoSupernovaTeleT = 1.60f;
                        chosoSupernovaX = sukunaX; chosoSupernovaZ = sukunaZ;
                        Emit("choso_supernova_tele", "超新星蓄力！快撤出红圈！", chosoSupernovaX, 1.0f, chosoSupernovaZ, 1.60f, 5.5f);
                        Emit("sfx", "blip", chosoSupernovaX, 1.1f, chosoSupernovaZ, 1.25f, 0f);
                    }
                }

                if (chosoBeamTeleT > 0f)
                {
                    chosoBeamTeleT -= dt;
                    if (chosoBeamTeleT <= 0f)
                    {
                        chosoAnimT = 0.35f;
                        EmitLine("choso_piercing_blood", chosoX, 1.35f, chosoZ, chosoBeamTargetX, 1.35f, chosoBeamTargetZ, chosoYaw);
                        Emit("sfx", "jjk_slash", chosoX, 1.2f, chosoZ, 1.3f, 0f);
                        if (DistPointToSegment(sukunaX, sukunaZ, chosoX, chosoZ, chosoBeamTargetX, chosoBeamTargetZ) <= 1.6f)
                            DamageSukunaFromR8(78f, "胀相·穿血", false, 0f);
                    }
                }
                else
                {
                    chosoBeamCd -= dt;
                    if (chosoBeamCd <= 0f && dist >= 5.0f)
                    {
                        chosoBeamCd = 6.0f;
                        chosoBeamTeleT = 0.75f;
                        float nx = dist > 0.1f ? dx / dist : 0f, nz = dist > 0.1f ? dz / dist : 1f;
                        chosoBeamTargetX = chosoX + nx * 24f;
                        chosoBeamTargetZ = chosoZ + nz * 24f;
                        EmitLine("choso_beam_tele", chosoX, 1.35f, chosoZ, chosoBeamTargetX, 1.35f, chosoBeamTargetZ, 0.75f);
                    }
                }
            }

            if (yujiAlive) SeparateBodies(ref sukunaX, ref sukunaZ, ref yujiX, ref yujiZ, 1.65f);
            if (chosoAlive) SeparateBodies(ref sukunaX, ref sukunaZ, ref chosoX, ref chosoZ, 1.65f);
            if (yujiAlive && chosoAlive) SeparateBodies(ref yujiX, ref yujiZ, ref chosoX, ref chosoZ, 2.4f);
        }

        public void DamageSukunaFromR8(float amount, string source, bool isYujiMelee, float customBfChance)
        {
            if (phase != ShinjukuPhase.AwakenedYujiBattle || amount <= 0f) return;
            if (sukunaInvulnT > 0f) return;

            float ch = blackFlashChanceOverride >= 0f ? blackFlashChanceOverride : customBfChance;
            if (isYujiMelee && ch > 0f && _rng.NextDouble() < ch)
            {
                amount *= 2.0f;
                yujiAwakenBfStacks = Math.Min(R8_YUJI_BF_STACKS_MAX, yujiAwakenBfStacks + 1);
                sukunaOutput = Math.Max(OUTPUT_MIN, sukunaOutput - R8_YUJI_OUTPUT_DROP);
                outputRecoverDelayT = 6.5f;
                yujiHp = Math.Min(R8_YUJI_MAX_HP, yujiHp + R8_YUJI_MAX_HP * 0.06f);
                flashRed = Math.Max(flashRed, 0.85f);
                shake = Math.Max(shake, 1.45f);
                SetSubtitle("虎杖悠仁「黑 闪」！！（觉醒 " + yujiAwakenBfStacks + "/7 · 宿傩出力 " + (int)Math.Round(sukunaOutput * 100f) + "%）", 2.2f, 4f);
                Emit("black_flash", "觉醒虎杖·黑闪", sukunaX, sukunaY + 1.5f, sukunaZ, amount, 0f);
                Emit("r8_yuji_bf_stack", "觉醒 " + yujiAwakenBfStacks + "/7", yujiX, yujiY + 2.3f, yujiZ, yujiAwakenBfStacks, sukunaOutput);
                Emit("sfx", "jjk_black_flash", sukunaX, sukunaY + 1.5f, sukunaZ, 0.96f, 0f);
                source = "黑闪·" + source;
            }

            sukunaHp = Math.Max(0f, sukunaHp - amount);
            sukunaHitFlashT = 0.18f;
            flashRed = Math.Max(flashRed, 0.42f);
            shake = Math.Max(shake, 0.50f);
            Emit("sukuna_dmg", source, sukunaX, sukunaY + 2.0f, sukunaZ, amount, 0f);
            Emit("sfx", "hurt", sukunaX, sukunaY, sukunaZ, 0.95f, 0f);
            if (sukunaHp <= 0f)
            {
                phase = ShinjukuPhase.Defeat;
                phaseT = 0f;
                Emit("defeat", "宿傩败于觉醒虎杖悠仁与胀相兄弟联手之下……", sukunaX, sukunaY, sukunaZ, 0f, 0f);
            }
        }

    }
}
