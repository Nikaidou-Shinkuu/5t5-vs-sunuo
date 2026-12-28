// Pure C# 5.0 partial module of ShinjukuEngine: Round 9 (Aoi Todo & Awakened Yuji) & Round 10 (Yuta-in-Gojo / Yujo).
// Zero UnityEngine dependencies; compiles cleanly with .NET Framework 4.0 csc.exe.
using System;
using System.Collections.Generic;

namespace WarGod.Core
{
    public partial class ShinjukuEngine
    {
        private void ResetRound10State()
        {
            r10Active = false;
            yujoAlive = false;
            yujoHp = YUJO_MAX_HP; yujoMaxHp = YUJO_MAX_HP; yujoHpLag = YUJO_MAX_HP;
            yujoYaw = 0f; yujoHitFlashT = 0f; yujoAnimT = 0f;
            yujoCopyTimer = YUJO_COPY_DURATION;
            yujoDomainActive = false; yujoClashM75 = false; yujoClashM45 = false; yujoPurpleUsed = false;
            yujoClashWarnT = 0f; yujoClashActiveT = 0f; yujoClashDmgAcc = 0f; yujoClashCd = 10.0f;
            yujoBurnoutT = 0f; yujoStunT = 0f; yujoClumsyT = 0f;
            yujoAtkCd = 1.4f; yujoBlueCd = 3.2f; yujoRedCd = 5.4f;
            yujoLungeTeleT = 0f; yujoLungeDirX = 0f; yujoLungeDirZ = 1f;
            _yujoStrafeDir = 1f;
            yujoPurpleSeqT = 0f; yujoPurpleStage = 0; yujoRecorderX = 0f; yujoRecorderZ = 0f;
            yujoCollapseT = 0f; yujoCollapseStage = 0; yujoCollapseReason = "";
        }

        private void BeginYujoBattle(bool directPreview)
        {
            kashimoActive = false; mbaActive = false; shrineActive = false;
            uvActive = false; uvClashActive = false; playerStunT = 0f;
            r3Active = false; r4Active = false; r5Active = false; r6Active = false;
            r7Active = false; r8Active = false; r9Active = false;
            yujiAlive = false; higurumaAlive = false; yutaAlive = false; makiAlive = false;
            kusaAlive = false; miguelAlive = false; larueAlive = false; chosoAlive = false; todoAlive = false;
            yujiScissorTeleT = 0f; chosoSupernovaTeleT = 0f; chosoBeamTeleT = 0f; yujiBloodShieldT = 0f;
            todoSwapTeleT = 0f; hwbActive = false; hwbT = 0f;
            orbs.Clear(); slashes.Clear();

            heianForm = true; woundedMeguna = false; damageMult = 2.0f;
            tenShadowsDestroyed = true; finaleLocked1Pct = false; shrineDisabled = false;
            sukunaMaxHp = SUKUNA_MAX_HP * 2.0f;
            sukunaHp = sukunaMaxHp;
            sukunaHpLag = sukunaMaxHp;
            sukunaMaxCe = SUKUNA_MAX_CE;
            sukunaCe = SUKUNA_MAX_CE;
            sukunaCeLag = SUKUNA_MAX_CE;
            paralyzeT = 0f; lightningStacks = 0; worldSlashChantT = 0f;
            sukunaOutput = 1.0f; sukunaHeartWound = false;
            cdDomain = 0f; cdHwb = 0f; cdDismantle = 0f; cdCleave = 0f; cdFuga = 0f; cdWorldSlashZ = 0f;

            ResetRound10State();
            r10Active = true;
            yujoAlive = true;
            yujoHp = YUJO_MAX_HP; yujoMaxHp = YUJO_MAX_HP; yujoHpLag = YUJO_MAX_HP;
            yujoX = 0f; yujoZ = -10.0f; yujoYaw = 0f;
            sukunaX = 0f; sukunaY = 0f; sukunaZ = 10.0f; sukunaYaw = GameMath.PI;
            yujoCopyTimer = YUJO_COPY_DURATION;
            yujoDomainActive = true;
            yujoClashCd = 10.0f;
            lockOn = true;

            phase = ShinjukuPhase.YujoBattle;
            phaseT = 0f;
            flashPurple = directPreview ? 0.45f : 0.60f;
            shake = 0.85f;
            SetSubtitle("「领域展开 · 无量空处」×「伏魔御厨子」—— 篮球缩壳领域对决开始！", 3.6f, 4f);
            Emit("yujo_battle_start", "乙骨忧太（骨条悟）", yujoX, 1.8f, yujoZ, 0f, 0f);
            Emit("sfx", "jjk_domain", yujoX, 1.4f, yujoZ, 1.0f, 0f);
        }

        public void StartYujoPreview()
        {
            Reset();
            inRuins = true;
            openingPurpleActive = false;
            openingResolved = true;
            gojoHp = 0f; gojoHpLag = 0f;
            gojoBisected = true; gojoCorpseX = 0f; gojoCorpseZ = -2f; gojoCorpseYaw = 0f;
            infinityActive = false; adaptProgress = 100f; adaptWheelStep = 8;
            Emit("enter_ruins", "", 0f, 0f, 0f, 0f, 0f);
            BeginYujoBattle(true);
        }

        private void ResetRound9State()
        {
            r9Active = false; r9LockTarget = 0;
            todoAlive = false;
            todoX = 5.2f; todoY = 0f; todoZ = -10.5f; todoYaw = 0f;
            todoHp = TODO_MAX_HP; todoMaxHp = TODO_MAX_HP; todoHpLag = TODO_MAX_HP;
            todoAtkCd = 1.6f; todoAnimT = 0f; todoHitFlashT = 0f;
            todoSwapCd = TODO_SWAP_CD_HARDCORE; todoSwapTeleT = 0f;
            todoPendingSwapKind = 0; todoSwapCount = 0; todoSwapCycle = 0;
            sukunaAdaptedTodoT = 0f; _todoStrafeDir = 1f;
            todoRockX[0] = -10.5f; todoRockZ[0] = -2.5f;
            todoRockX[1] = 10.5f;  todoRockZ[1] = -3.0f;
            todoRockX[2] = 0.0f;   todoRockZ[2] = -17.0f;
            yujoOutroT = 0f; yujoOutroStage = 0;
            yujoX = 0f; yujoZ = -14.0f;
        }

        private void BeginTodoYujiIntro()
        {
            kashimoActive = false; mbaActive = false; shrineActive = false;
            uvActive = false; uvClashActive = false; playerStunT = 0f;
            r3Active = false; r4Active = false; r5Active = false; r6Active = false; r7Active = false; r8Active = false;
            miguelAlive = false; larueAlive = false; chosoAlive = false;
            yujiScissorTeleT = 0f; chosoSupernovaTeleT = 0f; chosoBeamTeleT = 0f; yujiBloodShieldT = 0f;
            orbs.Clear(); slashes.Clear();

            heianForm = true; woundedMeguna = false; damageMult = 2.0f;
            tenShadowsDestroyed = true; finaleLocked1Pct = false; shrineDisabled = false;
            sukunaMaxHp = SUKUNA_MAX_HP * 2.0f;
            sukunaHp = Math.Max(sukunaHp, sukunaMaxHp * 0.72f);
            sukunaHpLag = sukunaHp;
            paralyzeT = 0f; lightningStacks = 0; worldSlashChantT = 0f;
            sukunaOutput = 1.0f; sukunaHeartWound = false;

            ResetRound9State();
            ResetRound10State();
            r9Active = true;
            yujiAlive = true;
            yujiPhase2 = true;
            yujiRctDone = true;
            yujiMaxHp = R9_YUJI_MAX_HP;
            yujiHp = R9_YUJI_MAX_HP;
            yujiHpLag = R9_YUJI_MAX_HP;
            yujiX = -4.2f; yujiY = 0f; yujiZ = -9.5f; yujiYaw = 0f;
            yujiAtkCd = 1.25f; yujiAnimT = 0f; yujiHitFlashT = 0f;
            yujiScissorCd = 5.2f;
            if (yujiAwakenBfStacks < 1) yujiAwakenBfStacks = 1;

            todoAlive = true;
            todoX = 5.2f; todoY = 0f; todoZ = -10.5f; todoYaw = 0f;
            todoHp = TODO_MAX_HP; todoHpLag = TODO_MAX_HP;
            r9LockTarget = 1;
            lockOn = true;

            sukunaX = 0f; sukunaY = 0f; sukunaZ = 10f; sukunaYaw = GameMath.PI;
            phase = ShinjukuPhase.TodoYujiIntro;
            phaseT = 0f;
            SetSubtitle("东堂葵：「咔哒咔哒——！放心吧，Brother！大家全都被我救出领域了！」", 3.4f, 1f);
            Emit("r9_intro_start", "东堂葵 & 觉醒虎杖", todoX, 1.6f, todoZ, 0f, 0f);
            Emit("sfx", "jjk_wheel", todoX, 1.4f, todoZ, 1.35f, 0f);
        }

        public void StartTodoYujiPreview()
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
            BeginTodoYujiIntro();
        }

        // -------------------------------------------------------------------
        // Round 10: Yuta Okkotsu in Gojo's Body (骨条悟 / Yujo — Ch. 261-263)
        // Option 1B (Hardcore Canon Infinity) + Option 2B (Guaranteed Recorder & Purple)
        // -------------------------------------------------------------------
        public void DamageYujo(float amount, string source)
        {
            if (phase != ShinjukuPhase.YujoBattle || !yujoAlive || amount <= 0f) return;

            // Option 1B: Hardcore Canon Limitless Infinity — ranged Dismantle/Fuga deal 0 dmg!
            if (yujoBurnoutT <= 0f)
            {
                bool bypass = source != null && (
                    source.IndexOf("捌") >= 0 ||
                    source.IndexOf("御厨子") >= 0 ||
                    source.IndexOf("世界斩") >= 0 ||
                    source.IndexOf("空间斩") >= 0);
                if (!bypass)
                {
                    infinityRippleT = 0.65f;
                    Emit("yujo_infinity_block", "无下限完全阻隔！请贴身用 [RMB] 捌 / [Q] 御厨子 / [Z] 世界斩", yujoX, 1.8f, yujoZ, 0f, 0f);
                    Emit("sfx", "jjk_infinity", yujoX, 1.6f, yujoZ, 1.1f, 0f);
                    return;
                }
            }

            if (yujoBurnoutT > 0f) amount *= 1.30f;
            else if (yujoClumsyT > 0f) amount *= 1.25f;

            if (CanTriggerSukunaBlackFlash(source)) ApplySukunaBlackFlashBonus(ref amount, ref source, yujoX, 0f, yujoZ);
            yujoHp = Math.Max(0f, yujoHp - amount);
            yujoHitFlashT = 0.14f;
            Emit("yujo_dmg", source, yujoX, 2.2f, yujoZ, amount, 0f);

            // Basketball Domain Clash break check!
            if (yujoClashActiveT > 0f)
            {
                yujoClashDmgAcc += amount;
                if (yujoClashDmgAcc >= YUJO_CLASH_BREAK_DMG)
                {
                    yujoClashActiveT = 0f;
                    yujoDomainActive = false;
                    yujoBurnoutT = YUJO_BURNOUT_DUR;
                    yujoStunT = YUJO_STUN_DUR;
                    yujoClashCd = YUJO_CLASH_CD;
                    flashWhite = 0.65f;
                    shake = 1.1f;
                    SetSubtitle("篮球缩壳结界崩碎！骨条悟陷入术式熔断（5s 无下限失效 · 易伤 +30%）！", 3.4f, 4f);
                    Emit("yujo_domain_shatter", "缩壳结界崩碎！术式熔断 5s！", yujoX, 1.8f, yujoZ, YUJO_BURNOUT_DUR, 0f);
                    Emit("sfx", "jjk_domain", yujoX, 1.5f, yujoZ, 1.25f, 0f);
                }
            }

            // Option 2B: Pure Canon Guaranteed 35% HP Inumaki Recorder + Hollow Purple sequence
            if (!yujoPurpleUsed && yujoHp <= YUJO_MAX_HP * YUJO_PURPLE_HP_PCT)
            {
                TriggerYujoPurpleClimax();
                return;
            }

            if ((yujoPurpleUsed && yujoHp <= YUJO_MAX_HP * YUJO_DEFEAT_PCT) || yujoHp <= 0f)
            {
                TriggerYujoCollapse("宿傩正面压垮骨条悟，羂索术式彻底熔断！");
            }
        }

        private void TriggerYujoPurpleClimax()
        {
            yujoPurpleUsed = true;
            phase = ShinjukuPhase.YujoPurpleClimax;
            phaseT = 0f;
            yujoPurpleSeqT = 0f;
            yujoPurpleStage = 0;
            yujoClashWarnT = 0f;
            yujoClashActiveT = 0f;
            yujoLungeTeleT = 0f;
            orbs.Clear();
            slashes.Clear();

            float dx = yujoX - sukunaX, dz = yujoZ - sukunaZ;
            float d = GameMath.Hypot(dx, dz);
            float nx = d > 0.1f ? dx / d : 0f;
            float nz = d > 0.1f ? dz / d : -1f;
            yujoX = sukunaX + nx * 11.0f;
            yujoZ = sukunaZ + nz * 11.0f;
            ClampToArena(ref yujoX, ref yujoZ, 1.5f);
            yujoYaw = (float)Math.Atan2(sukunaX - yujoX, sukunaZ - yujoZ);
            sukunaYaw = (float)Math.Atan2(yujoX - sukunaX, yujoZ - sukunaZ);
            yujoRecorderX = sukunaX + (yujoX - sukunaX) * 0.45f;
            yujoRecorderZ = sukunaZ + (yujoZ - sukunaZ) * 0.45f;

            flashPurple = 0.65f;
            shake = 0.85f;
            SetSubtitle("狗卷棘（录音机）：「别动（动くな）！！」", 1.8f, 3f);
            Emit("yujo_recorder_freeze", "咒言「别动」—— 录音机强制冻结！", yujoRecorderX, 1.5f, yujoRecorderZ, 0f, 0f);
            Emit("sfx", "jjk_domain", yujoRecorderX, 1.4f, yujoRecorderZ, 1.35f, 0f);
        }

        private void UpdateYujoPurpleClimax(float dt)
        {
            yujoPurpleSeqT += dt;
            if (yujoPurpleStage == 0 && yujoPurpleSeqT >= 1.5f)
            {
                yujoPurpleStage = 1;
                flashPurple = 0.50f;
                SetSubtitle("乙骨忧太：「九纲、偏光、乌与声明、表里之间——虚式·『茈』！！」", 1.8f, 3f);
                Emit("yujo_purple_chant", "虚式·「茈」蓄力中！", yujoX, 2.0f, yujoZ, 0f, 0f);
                Emit("sfx", "jjk_infinity", yujoX, 1.6f, yujoZ, 1.15f, 0f);
            }
            else if (yujoPurpleStage == 1 && yujoPurpleSeqT >= 3.1f)
            {
                yujoPurpleStage = 2;
                float dmg = sukunaMaxHp * YUJO_PURPLE_SUKUNA_DMG_PCT;
                float minHp = sukunaMaxHp * 0.10f;
                sukunaHp = Math.Max(minHp, sukunaHp - dmg);
                sukunaHitFlashT = 0.35f;
                yujoDomainActive = false;
                yujoBurnoutT = YUJO_POST_PURPLE_BURNOUT;
                yujoStunT = 2.0f;
                if (shrineActive)
                {
                    shrineActive = false;
                    Emit("shrine_close", "", 0f, 0f, 0f, 0f, 0f);
                }
                flashWhite = 0.90f;
                flashPurple = 0.95f;
                shake = 1.60f;
                SetSubtitle("未完全掌控的「虚式·茈」炸碎双方领域！骨条悟陷入 12 秒术式熔断，趁机终结他！", 3.6f, 3f);
                Emit("yujo_purple_detonate", "虚式·「茈」炸碎篮球领域！", yujoX, 1.8f, yujoZ, dmg, ARENA_RADIUS);
                Emit("sfx", "jjk_purple", yujoX, 1.8f, yujoZ, 0.95f, 0f);
            }
            if (yujoPurpleSeqT >= 4.2f)
            {
                phase = ShinjukuPhase.YujoBattle;
                phaseT = 0f;
            }
        }

        private void TriggerYujoCollapse(string reason)
        {
            if (phase == ShinjukuPhase.YujoCollapseOutro) return;
            yujoCollapseReason = reason;
            yujoAlive = false;
            yujoDomainActive = false;
            yujoClashWarnT = 0f;
            yujoClashActiveT = 0f;
            yujoLungeTeleT = 0f;
            orbs.Clear();
            slashes.Clear();
            if (shrineActive)
            {
                shrineActive = false;
                Emit("shrine_close", "", 0f, 0f, 0f, 0f, 0f);
            }
            phase = ShinjukuPhase.YujoCollapseOutro;
            phaseT = 0f;
            yujoCollapseT = 0f;
            yujoCollapseStage = 0;
            flashWhite = 0.45f;
            shake = 0.70f;
            SetSubtitle("乙骨忧太：「……身体……动不了了……连羂索的术式都一起熔断了吗……」", 2.8f, 1f);
            Emit("yujo_collapse", reason, yujoX, 1.0f, yujoZ, 0f, 0f);
            Emit("sfx", "hurt", yujoX, 1.0f, yujoZ, 0.85f, 0f);
        }

        private void UpdateYujoCollapseOutro(float dt)
        {
            yujoCollapseT += dt;
            if (yujoCollapseStage == 0 && yujoCollapseT >= 2.6f)
            {
                yujoCollapseStage = 1;
                SetSubtitle("两面宿傩：「看来那副借来的躯壳，终究驾驭不了啊——」", 2.8f, 4f);
            }
            if (yujoCollapseT >= 5.5f)
            {
                BeginRound11FromR10();
            }
        }

        public void DamageSukunaFromR10(float amount, string source)
        {
            if (phase != ShinjukuPhase.YujoBattle || amount <= 0f) return;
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
                Emit("defeat", "宿傩败于乙骨忧太（骨条悟）缩壳领域与虚式·「茈」之下……", sukunaX, sukunaY, sukunaZ, 0f, 0f);
            }
        }

        private void UpdateYujoBattle(float dt)
        {
            if (!yujoAlive) return;

            yujoCopyTimer = Math.Max(0f, yujoCopyTimer - dt);
            if (yujoCopyTimer <= 0f)
            {
                TriggerYujoCollapse("五分钟复制时限耗尽！羂索术式强制熔断！");
                return;
            }

            yujoBurnoutT = Math.Max(0f, yujoBurnoutT - dt);
            yujoStunT = Math.Max(0f, yujoStunT - dt);
            yujoClumsyT = Math.Max(0f, yujoClumsyT - dt);
            yujoClashCd = Math.Max(0f, yujoClashCd - dt);
            yujoAtkCd = Math.Max(0f, yujoAtkCd - dt);
            yujoBlueCd = Math.Max(0f, yujoBlueCd - dt);
            yujoRedCd = Math.Max(0f, yujoRedCd - dt);

            // Handle active Domain Clash countdown
            if (yujoClashActiveT > 0f)
            {
                yujoClashActiveT -= dt;
                if (yujoClashActiveT <= 0f)
                {
                    yujoClashActiveT = 0f;
                    yujoClashCd = YUJO_CLASH_CD;
                    Emit("feedback", "领域对拼势均力敌，双方结界暂时平息！", 0f, 1.5f, 0f, 0f, 0f);
                }
            }
            else if (yujoClashWarnT > 0f)
            {
                yujoClashWarnT -= dt;
                if (yujoClashWarnT <= 0f)
                {
                    yujoClashWarnT = 0f;
                    yujoClashCd = YUJO_CLASH_CD;
                    if (hwbActive)
                    {
                        hwbDurability = Math.Max(0f, hwbDurability - 55f);
                        DamageSukunaFromR10(60f, "缩壳·无量空处(葛笼削减)");
                        Emit("feedback", "弥虚葛笼硬顶住了「缩壳·无量空处」！", sukunaX, sukunaY + 1.5f, sukunaZ, 0f, 0f);
                        if (hwbDurability <= 0f) hwbActive = false;
                    }
                    else
                    {
                        playerStunT = 4.5f;
                        DamageSukunaFromR10(220f, "缩壳·无量空处");
                        SetSubtitle("大脑信息过载！被「缩壳·无量空处」定身 4.5 秒！", 3.5f, 1f);
                        Emit("uv_stun", "缩壳·无量空处！定身 4.5s", sukunaX, sukunaY + 1.8f, sukunaZ, 4.5f, 0f);
                    }
                }
            }
            else if (yujoBurnoutT <= 0f && yujoStunT <= 0f)
            {
                float hpRatio = yujoHp / YUJO_MAX_HP;
                bool m75 = !yujoClashM75 && hpRatio <= 0.75f;
                bool m45 = !yujoClashM45 && hpRatio <= 0.45f;
                if (m75 || m45 || yujoClashCd <= 0f)
                {
                    if (m75) yujoClashM75 = true;
                    if (m45) yujoClashM45 = true;
                    yujoClashWarnT = YUJO_CLASH_WARN;
                    yujoDomainActive = true;
                    SetSubtitle("乙骨忧太：「领域展开 · 缩壳无量空处！」（5s 内按 [Q] 御厨子对拼或 [X] 弥虚葛笼保命！）", 4.2f, 1f);
                    Emit("yujo_clash_warn", "缩壳·无量空处展开！按 [Q] 对拼或 [X] 葛笼！", yujoX, 2.0f, yujoZ, YUJO_CLASH_WARN, 0f);
                    Emit("sfx", "jjk_domain", yujoX, 1.6f, yujoZ, 0.95f, 0f);
                }
            }

            if (yujoStunT > 0f || yujoClumsyT > 0f)
            {
                SeparateBodies(ref sukunaX, ref sukunaZ, ref yujoX, ref yujoZ, 1.65f);
                return;
            }

            float dx = sukunaX - yujoX, dz = sukunaZ - yujoZ;
            float dist = GameMath.Hypot(dx, dz);
            if (dist > 0.05f) yujoYaw = (float)Math.Atan2(dx, dz);

            // Clumsy Blue-Assisted Lunge Punch telegraph & execution
            if (yujoLungeTeleT > 0f)
            {
                yujoLungeTeleT -= dt;
                if (yujoLungeTeleT <= 0f)
                {
                    yujoX += yujoLungeDirX * 8.5f;
                    yujoZ += yujoLungeDirZ * 8.5f;
                    ClampToArena(ref yujoX, ref yujoZ, 1.0f);
                    yujoAnimT = 0.42f;
                    float postD = GameMath.Hypot(sukunaX - yujoX, sukunaZ - yujoZ);
                    if (postD <= 3.2f && sukunaDashT <= 0f)
                    {
                        DamageSukunaFromR10(82f, "骨条悟·苍加速突进拳");
                        Emit("sfx", "hurt", sukunaX, 1.4f, sukunaZ, 1.1f, 0f);
                    }
                    else
                    {
                        yujoClumsyT = YUJO_CLUMSY_DUR;
                        SetSubtitle("躯壳手长脚长不习惯 · 破绽 1.8s！（捌 / 御厨子 / 世界斩 +25%伤）", 2.0f, 0f);
                        Emit("yujo_clumsy_open", "躯壳不适应 · 破绽 1.8s！", yujoX, 2.0f, yujoZ, YUJO_CLUMSY_DUR, 0f);
                        Emit("sfx", "blip", yujoX, 1.2f, yujoZ, 0.72f, 0f);
                    }
                }
                SeparateBodies(ref sukunaX, ref sukunaZ, ref yujoX, ref yujoZ, 1.65f);
                return;
            }

            // Orbiting movement trying to hold ~8.5m spacing (Infinity advantage!)
            float desired = yujoBurnoutT > 0f ? 11.5f : 8.5f;
            float nx = dist > 0.05f ? dx / dist : 0f;
            float nz = dist > 0.05f ? dz / dist : 1f;
            float radial = 0f;
            if (dist < desired - 1.5f) radial = -1f;
            else if (dist > desired + 2.5f) radial = 1f;
            float tx = -nz * _yujoStrafeDir, tz = nx * _yujoStrafeDir;
            float spd = 8.4f;
            yujoX += (nx * radial * 0.68f + tx * 0.72f) * spd * dt;
            yujoZ += (nz * radial * 0.68f + tz * 0.72f) * spd * dt;
            ClampToArena(ref yujoX, ref yujoZ, 1.1f);
            if (((int)(phaseT * 0.4f)) % 2 == 0) _yujoStrafeDir = 1f; else _yujoStrafeDir = -1f;

            // Blue Pull Orb
            if (yujoBlueCd <= 0f)
            {
                yujoBlueCd = 4.6f;
                yujoAnimT = 0.35f;
                orbs.Add(new ShinjukuOrb
                {
                    id = _nextId++,
                    type = "blue",
                    x = yujoX + nx * 1.4f,
                    y = 1.4f,
                    z = yujoZ + nz * 1.4f,
                    vx = nx * 18.5f,
                    vz = nz * 18.5f,
                    r = 1.35f,
                    dmg = 72f,
                    life = 3.2f
                });
                Emit("yujo_blue", "苍", yujoX, 1.6f, yujoZ, yujoYaw, 0f);
                Emit("sfx", "jjk_blue", yujoX, 1.4f, yujoZ, 1.0f, 0f);
            }
            // Red Repulsion Orb (knocks Sukuna back to regain Infinity spacing)
            else if (yujoRedCd <= 0f && dist <= 15.0f)
            {
                yujoRedCd = 6.2f;
                yujoAnimT = 0.38f;
                orbs.Add(new ShinjukuOrb
                {
                    id = _nextId++,
                    type = "red",
                    x = yujoX + nx * 1.4f,
                    y = 1.4f,
                    z = yujoZ + nz * 1.4f,
                    vx = nx * 24.0f,
                    vz = nz * 24.0f,
                    r = 1.25f,
                    dmg = 95f,
                    life = 2.6f
                });
                Emit("yujo_red", "赫", yujoX, 1.6f, yujoZ, yujoYaw, 0f);
                Emit("sfx", "jjk_red", yujoX, 1.4f, yujoZ, 1.0f, 0f);
            }
            // Clumsy Blue-Assisted Lunge Punch
            else if (yujoAtkCd <= 0f && dist <= 12.0f && dist >= 4.0f)
            {
                yujoAtkCd = 5.4f;
                yujoLungeTeleT = 0.65f;
                yujoLungeDirX = nx;
                yujoLungeDirZ = nz;
                Emit("feedback", "骨条悟蓄势「苍加速突进拳」！快用 [Shift] 闪避抓破绽！", yujoX, 2.0f, yujoZ, 0f, 0f);
                Emit("sfx", "blip", yujoX, 1.5f, yujoZ, 1.35f, 0f);
            }

            SeparateBodies(ref sukunaX, ref sukunaZ, ref yujoX, ref yujoZ, 1.65f);
        }

        // -------------------------------------------------------------------
        // Round 9: Awakened Yuji & Aoi Todo (Hardcore 1B 2.5s Boogie Woogie Revised)
        // -------------------------------------------------------------------
        public void DamageTodo(float amount, string source)
        {
            if ((phase != ShinjukuPhase.TodoYujiBattle && phase != ShinjukuPhase.AngelBattle) || !todoAlive || amount <= 0f) return;
            if (sukunaAdaptedTodoT > 0f) amount *= 1.25f;
            if (CanTriggerSukunaBlackFlash(source)) ApplySukunaBlackFlashBonus(ref amount, ref source, todoX, todoY, todoZ);
            todoHp = Math.Max(0f, todoHp - amount);
            todoHitFlashT = 0.14f;
            Emit("todo_dmg", source, todoX, todoY + 2.1f, todoZ, amount, 0f);
            if (phase == ShinjukuPhase.AngelBattle)
            {
                if (todoHp <= 0f)
                {
                    todoAlive = false;
                    r11LockTarget = angelAlive ? 0 : 1;
                    Emit("feedback", "东堂葵重创退场！", todoX, 1.3f, todoZ, 0f, 0f);
                }
                return;
            }
            if (todoHp <= 0f)
            {
                todoAlive = false;
                todoSwapTeleT = 0f;
                r9LockTarget = 0;
                Emit("feedback", "东堂葵重创倒下！「不义游戏·改」已停止！", todoX, 1.3f, todoZ, 0f, 0f);
            }
            CheckTriggerYujoOutro();
        }

        private void CheckTriggerYujoOutro()
        {
            if (phase != ShinjukuPhase.TodoYujiBattle) return;
            bool trigger = (!todoAlive && yujiHp <= R9_YUJI_MAX_HP * 0.15f)
                || (yujiHp <= R9_YUJI_MAX_HP * R9_OUTRO_YUJI_PCT && todoHp <= TODO_MAX_HP * 0.25f)
                || (!yujiAlive && !todoAlive);
            if (!trigger) return;

            yujiScissorTeleT = 0f;
            todoSwapTeleT = 0f;
            orbs.Clear();
            slashes.Clear();
            phase = ShinjukuPhase.YujoTeaserOutro;
            phaseT = 0f;
            yujoOutroT = 0f;
            yujoOutroStage = 0;
            yujoX = 0f; yujoZ = -14.0f;
            flashPurple = 0.55f;
            shake = 1.1f;
            SetSubtitle("一股熟悉到令人战栗的苍蓝咒力，突然从漫天烟尘中压迫而来……", 2.2f, 1f);
            Emit("yujo_aura_surge", "苍蓝咒力压迫", yujoX, 1.5f, yujoZ, 0f, 16f);
            Emit("sfx", "jjk_infinity", yujoX, 1.4f, yujoZ, 0.95f, 0f);
        }

        private void RegisterTodoSwap(string evType, string label, float fxX, float fxZ)
        {
            todoSwapCount++;
            Emit(evType, label, fxX, 1.4f, fxZ, todoSwapCount, 0f);
            Emit("sfx", "jjk_wheel", todoX, 1.4f, todoZ, evType == "todo_feint_clap" ? 1.55f : 1.25f, 0f);
            if (todoSwapCount >= TODO_ADAPT_THRESHOLD)
            {
                todoSwapCount = 0;
                sukunaAdaptedTodoT = TODO_ADAPT_DURATION;
                SetSubtitle("★ 宿傩已看穿「不义游戏·改」节奏！(8s 换位变慢 · 对东堂伤害 +25%)", 2.4f, 0f);
                Emit("sukuna_adapt_todo", "看穿不义游戏！东堂易伤 +25%", sukunaX, 1.8f, sukunaZ, TODO_ADAPT_DURATION, 0f);
                Emit("sfx", "formup", sukunaX, 1.5f, sukunaZ, 1.15f, 0f);
            }
        }

        private void ExecuteTodoPendingSwap()
        {
            int kind = todoPendingSwapKind;
            todoPendingSwapKind = 0;
            if (kind == 0 && yujiAlive && todoAlive)
            {
                float tx = yujiX, tz = yujiZ;
                yujiX = todoX; yujiZ = todoZ;
                todoX = tx; todoZ = tz;
                yujiAtkCd = Math.Min(yujiAtkCd, 0.25f);
                RegisterTodoSwap("todo_swap_exec", "不义游戏·双人换位！", yujiX, yujiZ);
            }
            else if (kind == 1 && yujiAlive)
            {
                float oldSx = sukunaX, oldSz = sukunaZ;
                float dx = sukunaX - yujiX, dz = sukunaZ - yujiZ;
                float d = GameMath.Hypot(dx, dz);
                float nx = d > 0.1f ? dx / d : 0f, nz = d > 0.1f ? dz / d : 1f;
                sukunaX = yujiX + nx * 2.8f;
                sukunaZ = yujiZ + nz * 2.8f;
                ClampToArena(ref sukunaX, ref sukunaZ, 0.7f);
                todoRockX[1] = oldSx; todoRockZ[1] = oldSz;
                yujiAtkCd = Math.Min(yujiAtkCd, 0.35f);
                RegisterTodoSwap("todo_swap_sukuna", "不义游戏·改！宿傩被换至虎杖面前！", sukunaX, sukunaZ);
            }
            else if (kind == 2)
            {
                // Ch. 260 signature Feint Clap — ZERO positions swapped!
                RegisterTodoSwap("todo_feint_clap", "不义游戏 · 假动作（没换）！", todoX, todoZ);
            }
            else
            {
                // Swap Yuji (or Todo) with the Cursed Rock furthest from Sukuna's front
                int best = 0;
                float bestD = -1f;
                for (int r = 0; r < 3; r++)
                {
                    float rd = GameMath.Hypot(todoRockX[r] - sukunaX, todoRockZ[r] - sukunaZ);
                    if (rd > bestD) { bestD = rd; best = r; }
                }
                if (yujiAlive)
                {
                    float tx = yujiX, tz = yujiZ;
                    yujiX = todoRockX[best]; yujiZ = todoRockZ[best];
                    todoRockX[best] = tx; todoRockZ[best] = tz;
                    RegisterTodoSwap("todo_swap_exec", "不义游戏·咒力石奇袭！", yujiX, yujiZ);
                }
                else if (todoAlive)
                {
                    float tx = todoX, tz = todoZ;
                    todoX = todoRockX[best]; todoZ = todoRockZ[best];
                    todoRockX[best] = tx; todoRockZ[best] = tz;
                    RegisterTodoSwap("todo_swap_exec", "不义游戏·咒力石奇袭！", todoX, todoZ);
                }
            }
        }

        private void UpdateTodoAndYuji(float dt)
        {
            // Aoi Todo AI: Hardcore 2.5s Vibraslap Boogie Woogie Revised + dropkick melee
            if (todoAlive)
            {
                float dx = sukunaX - todoX, dz = sukunaZ - todoZ;
                float dist = GameMath.Hypot(dx, dz);
                todoYaw = (float)Math.Atan2(dx, dz);

                if (todoSwapTeleT > 0f)
                {
                    todoSwapTeleT -= dt;
                    if (todoSwapTeleT <= 0f)
                    {
                        todoAnimT = 0.34f;
                        ExecuteTodoPendingSwap();
                    }
                }
                else
                {
                    todoSwapCd -= dt;
                    if (todoSwapCd <= 0f)
                    {
                        todoPendingSwapKind = todoSwapCycle % 4;
                        todoSwapCycle++;
                        todoSwapCd = sukunaAdaptedTodoT > 0f ? TODO_SWAP_CD_ADAPTED : TODO_SWAP_CD_HARDCORE;
                        todoSwapTeleT = sukunaAdaptedTodoT > 0f ? TODO_SWAP_TELE_ADAPTED : TODO_SWAP_TELE;
                        Emit("todo_swap_tele", "颤音琴响起！换位预警！", todoX, 1.4f, todoZ, todoSwapTeleT, 0f);
                        Emit("sfx", "blip", todoX, 1.4f, todoZ, 1.5f, 0f);
                    }
                }

                float spd = 11.8f;
                if (dist > 2.9f)
                {
                    float nx = dx / dist, nz = dz / dist;
                    float lx = -nz * _todoStrafeDir, lz = nx * _todoStrafeDir;
                    todoX += (nx * 0.80f + lx * 0.50f) * spd * dt;
                    todoZ += (nz * 0.80f + lz * 0.50f) * spd * dt;
                    ClampToArena(ref todoX, ref todoZ, 0.9f);
                }
                todoAtkCd -= dt;
                if (dist <= 3.7f && todoAtkCd <= 0f)
                {
                    todoAtkCd = 1.65f;
                    todoAnimT = 0.36f;
                    Emit("todo_dropkick", "东堂·重踢！", sukunaX, 1.3f, sukunaZ, todoYaw, 0f);
                    Emit("sfx", "heavyhit", sukunaX, 1.2f, sukunaZ, 0.95f, 0f);
                    if (dist > 0.1f)
                    {
                        sukunaX += (dx / dist) * 2.2f;
                        sukunaZ += (dz / dist) * 2.2f;
                        ClampToArena(ref sukunaX, ref sukunaZ, 0.7f);
                    }
                    DamageSukunaFromR9(62f, "东堂葵·飞踢", false, 0f);
                }
            }

            // Awakened Yuji AI: aggressive chase + 25% BF + modern Scissor Dismantle!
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
                            DamageSukunaFromR9(92f, "虎杖·裁剪「解」", false, 0f);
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
                        DamageSukunaFromR9(dmg, "觉醒虎杖·重击", true, R8_YUJI_BF_CHANCE);
                    }
                    yujiScissorCd -= dt;
                    if (yujiScissorCd <= 0f && dist <= 12.0f)
                    {
                        yujiScissorCd = 5.4f;
                        yujiScissorTeleT = 0.85f;
                        yujiScissorX = yujiX; yujiScissorZ = yujiZ;
                        yujiScissorYaw = yujiYaw;
                        Emit("yuji_scissor_tele", "裁剪「解」虚线预警！", yujiScissorX, 0.16f, yujiScissorZ, yujiScissorYaw, 9.5f);
                        Emit("sfx", "blip", yujiScissorX, 1.0f, yujiScissorZ, 1.4f, 0f);
                    }
                }
            }

            if (yujiAlive) SeparateBodies(ref sukunaX, ref sukunaZ, ref yujiX, ref yujiZ, 1.65f);
            if (todoAlive) SeparateBodies(ref sukunaX, ref sukunaZ, ref todoX, ref todoZ, 1.65f);
            if (yujiAlive && todoAlive) SeparateBodies(ref yujiX, ref yujiZ, ref todoX, ref todoZ, 2.4f);
        }

        public void DamageSukunaFromR9(float amount, string source, bool isYujiMelee, float customBfChance)
        {
            if (phase != ShinjukuPhase.TodoYujiBattle || amount <= 0f) return;
            if (sukunaInvulnT > 0f) return;

            float ch = blackFlashChanceOverride >= 0f ? blackFlashChanceOverride : customBfChance;
            if (isYujiMelee && ch > 0f && _rng.NextDouble() < ch)
            {
                amount *= 2.0f;
                yujiAwakenBfStacks = Math.Min(R8_YUJI_BF_STACKS_MAX, yujiAwakenBfStacks + 1);
                sukunaOutput = Math.Max(OUTPUT_MIN, sukunaOutput - R8_YUJI_OUTPUT_DROP);
                outputRecoverDelayT = 6.5f;
                yujiHp = Math.Min(R9_YUJI_MAX_HP, yujiHp + R9_YUJI_MAX_HP * 0.06f);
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
                Emit("defeat", "宿傩败于东堂葵「不义游戏·改」与虎杖悠仁兄弟联手之下……", sukunaX, sukunaY, sukunaZ, 0f, 0f);
            }
        }

    }
}
