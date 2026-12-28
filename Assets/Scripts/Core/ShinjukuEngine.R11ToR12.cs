// Pure C# 5.0 partial module of ShinjukuEngine: Round 11 (Hana Kurusu / Angel) & Round 12 (Yuji Domain, Nobara Resonance & Dual Endings).
// Zero UnityEngine dependencies; compiles cleanly with .NET Framework 4.0 csc.exe.
using System;
using System.Collections.Generic;

namespace WarGod.Core
{
    public partial class ShinjukuEngine
    {
        private void ResetRound11And12State()
        {
            r11Active = false;
            r11LockTarget = 0;
            angelAlive = false;
            angelX = 0f; angelY = ANGEL_HOVER_Y; angelZ = -13f; angelYaw = 0f;
            angelHp = ANGEL_MAX_HP; angelMaxHp = ANGEL_MAX_HP; angelHpLag = ANGEL_MAX_HP;
            angelHitFlashT = 0f; angelAnimT = 0f; angelHoverPhase = 0f;
            angelLadderCd = 5.0f; angelLadderWarnT = 0f; angelLadderActiveT = 0f;
            angelLadderX = 0f; angelLadderZ = 0f; angelLadderTickAcc = 0f;
            angelGroundedT = 0f; angelClimbDashT = 0f; angelClimbStartX = 0f; angelClimbStartZ = 0f;
            angelAtkCd = 2.4f;
            r11SukunaWoundedArms = false;
            r11FinisherT = 0f; r11FinisherStage = 0;
            _r11TodoSwapCd = 4.8f;

            r12Active = false;
            r12IntroStage = 0;
            r12SureHitAcc = 0f;
            r12ShadowCd = 6.5f; r12ShadowWarnT = 0f; r12ShadowX = 0f; r12ShadowZ = 0f;
            r12MegumiAwakened = false;
            megumiTrapT = 0f;
            r12ResonanceUsed = false;
            r12ResonanceT = 0f; r12ResonanceStage = 0;
            r12HwbShattered = false;
            r12FinalBfCd = 2.8f; r12FinalBfTeleT = 0f; r12FinalBfTargetX = 0f; r12FinalBfTargetZ = 0f;
            r12EndingT = 0f; r12EndingStage = 0;
            finaleEndingKind = 0;
        }

        private void BeginRound11FromR10()
        {
            ClearPriorRoundFlags();
            ResetRound11And12State();

            heianForm = true; woundedMeguna = false; damageMult = 2.0f;
            tenShadowsDestroyed = true; finaleLocked1Pct = false; shrineDisabled = false;
            sukunaMaxHp = SUKUNA_MAX_HP * 2.0f;
            sukunaHp = Math.Max(sukunaHp, sukunaMaxHp * 0.72f);
            sukunaHpLag = sukunaHp;
            sukunaMaxCe = SUKUNA_MAX_CE;
            sukunaCe = Math.Max(sukunaCe, 700f);
            sukunaCeLag = sukunaCe;
            paralyzeT = 0f; lightningStacks = 0; worldSlashChantT = 0f;
            sukunaOutput = 0.88f; sukunaHeartWound = false;
            cdDomain = 0f; cdHwb = 0f; cdDismantle = 0f; cdCleave = 0f; cdFuga = 0f; cdWorldSlashZ = 0f;

            r11Active = true;
            r11SukunaWoundedArms = true;
            r11LockTarget = 0;

            angelAlive = true;
            angelHp = ANGEL_MAX_HP; angelMaxHp = ANGEL_MAX_HP; angelHpLag = ANGEL_MAX_HP;
            angelX = 0f; angelY = ANGEL_HOVER_Y; angelZ = -13.0f; angelYaw = 0f;
            angelLadderCd = 4.2f;

            yujiAlive = true;
            yujiHp = R11_YUJI_MAX_HP; yujiMaxHp = R11_YUJI_MAX_HP; yujiHpLag = R11_YUJI_MAX_HP;
            yujiX = -5.5f; yujiY = 0f; yujiZ = -9.5f; yujiYaw = 0f;
            yujiAtkCd = 1.2f;

            todoAlive = true;
            todoHp = R11_TODO_MAX_HP; todoMaxHp = R11_TODO_MAX_HP; todoHpLag = R11_TODO_MAX_HP;
            todoX = 5.5f; todoY = 0f; todoZ = -10.5f; todoYaw = 0f;
            todoAtkCd = 1.8f;

            sukunaX = 0f; sukunaY = 0f; sukunaZ = 10.5f; sukunaYaw = GameMath.PI;
            lockOn = true;

            phase = ShinjukuPhase.AngelIntro;
            phaseT = 0f;
            flashWhite = 0.55f;
            shake = 0.70f;
            SetSubtitle("天使 · 来栖华降临！「邪念尽灭——『雅各布天梯』！！」", 3.2f, 0f);
            Emit("angel_intro", "来栖华（天使）& 虎杖 & 东堂", angelX, angelY, angelZ, 0f, 0f);
            Emit("sfx", "formup", angelX, angelY, angelZ, 1.0f, 0f);
        }

        public void StartAngelPreview()
        {
            Reset();
            inRuins = true;
            openingPurpleActive = false;
            openingResolved = true;
            gojoHp = 0f; gojoHpLag = 0f;
            gojoBisected = true; gojoCorpseX = 0f; gojoCorpseZ = -2f; gojoCorpseYaw = 0f;
            infinityActive = false; adaptProgress = 100f; adaptWheelStep = 8;
            Emit("enter_ruins", "", 0f, 0f, 0f, 0f, 0f);
            BeginRound11FromR10();
            sukunaHp = sukunaMaxHp;
            sukunaHpLag = sukunaMaxHp;
            sukunaCe = SUKUNA_MAX_CE;
            sukunaCeLag = SUKUNA_MAX_CE;
        }

        private void BeginRound12YujiDomain(bool directPreview)
        {
            ClearPriorRoundFlags();
            ResetRound11And12State();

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

            r12Active = true;
            yujiAlive = true;
            yujiHp = R12_YUJI_MAX_HP; yujiMaxHp = R12_YUJI_MAX_HP; yujiHpLag = R12_YUJI_MAX_HP;
            yujiX = 0f; yujiY = 0f; yujiZ = -10.5f; yujiYaw = 0f;
            yujiAtkCd = 1.15f;

            sukunaX = 0f; sukunaY = 0f; sukunaZ = 10.5f; sukunaYaw = GameMath.PI;
            lockOn = true;

            phase = ShinjukuPhase.YujiDomainIntro;
            phaseT = 0f;
            r12IntroStage = 0;
            flashWhite = directPreview ? 0.50f : 0.72f;
            shake = 0.85f;
            SetSubtitle("虎杖悠仁：「领域展开 —— 『神秘农家乐』！！」", 2.4f, 1f);
            Emit("yuji_domain_open", "神秘农家乐", 0f, 1.5f, 0f, 0f, ARENA_RADIUS);
            Emit("sfx", "jjk_domain", 0f, 1.5f, 0f, 0.92f, 0f);
        }

        public void StartYujiDomainPreview()
        {
            Reset();
            inRuins = true;
            openingPurpleActive = false;
            openingResolved = true;
            gojoHp = 0f; gojoHpLag = 0f;
            gojoBisected = true; gojoCorpseX = 0f; gojoCorpseZ = -2f; gojoCorpseYaw = 0f;
            infinityActive = false; adaptProgress = 100f; adaptWheelStep = 8;
            Emit("enter_ruins", "", 0f, 0f, 0f, 0f, 0f);
            BeginRound12YujiDomain(true);
        }

        // ===================================================================
        // ROUND 11: Hana Kurusu / Angel & Yuji & Todo (Ch. 263-264)
        // ===================================================================
        private void UpdateAngelIntro(float dt)
        {
            angelHoverPhase += dt * 2.2f;
            angelY = ANGEL_HOVER_Y + (float)Math.Sin(angelHoverPhase) * 0.25f;
            angelYaw = (float)Math.Atan2(sukunaX - angelX, sukunaZ - angelZ);
            if (phaseT >= 3.2f)
            {
                phase = ShinjukuPhase.AngelBattle;
                phaseT = 0f;
                SetSubtitle("雅各布天梯下按 [Shift] 或 [右键] 踏碎石逆光攀梯击落天使！", 3.6f, 0f);
                Emit("angel_battle_start", "第 11 战 · 来栖华（天使）", angelX, angelY, angelZ, 0f, 0f);
            }
        }

        public void DamageAngel(float amount, string source)
        {
            if (phase != ShinjukuPhase.AngelBattle || !angelAlive || amount <= 0f) return;
            if (angelGroundedT > 0f) amount *= 1.35f;
            else if (source == "解") amount *= 0.55f;

            if (CanTriggerSukunaBlackFlash(source)) ApplySukunaBlackFlashBonus(ref amount, ref source, angelX, angelY, angelZ);
            angelHp = Math.Max(0f, angelHp - amount);
            angelHitFlashT = 0.14f;
            Emit("angel_dmg", source, angelX, angelY + 1.8f, angelZ, amount, 0f);
            if (angelHp <= ANGEL_MAX_HP * ANGEL_FINISHER_HP_PCT)
            {
                angelHp = ANGEL_MAX_HP * ANGEL_FINISHER_HP_PCT;
                TriggerAngelClimbFinisher();
            }
        }

        public void TriggerAngelClimbStrike()
        {
            if (phase != ShinjukuPhase.AngelBattle || !angelAlive) return;
            angelLadderActiveT = 0f;
            angelLadderWarnT = 0f;
            angelLadderCd = ANGEL_LADDER_CD;
            angelGroundedT = ANGEL_GROUNDED_DUR;
            angelY = 0f;
            angelClimbDashT = 0.55f;
            angelClimbStartX = sukunaX;
            angelClimbStartZ = sukunaZ;
            float dx = angelX - sukunaX, dz = angelZ - sukunaZ;
            float d = GameMath.Hypot(dx, dz);
            float nx = d > 0.1f ? dx / d : 0f, nz = d > 0.1f ? dz / d : -1f;
            sukunaX = angelX - nx * 2.1f;
            sukunaZ = angelZ - nz * 2.1f;
            ClampToArena(ref sukunaX, ref sukunaZ, 0.8f);
            sukunaYaw = (float)Math.Atan2(angelX - sukunaX, angelZ - sukunaZ);
            sukunaInvulnT = 0.65f;
            cdDash = 0.65f;
            flashWhite = 0.72f;
            shake = 1.25f;
            SetSubtitle("逆光攀梯！！宿傩踏碎石冲天击落来栖华！（破防 4.5s · 易伤 +35%）", 2.8f, 4f);
            Emit("angel_climb_strike", "逆光攀梯！击落天使！", angelX, 3.0f, angelZ, ANGEL_CLIMB_BURST_DMG, 0f);
            Emit("sfx", "jjk_black_flash", angelX, 2.5f, angelZ, 1.05f, 0f);
            DamageAngel(ANGEL_CLIMB_BURST_DMG, "逆光攀梯");
        }

        private void TriggerAngelClimbFinisher()
        {
            angelLadderActiveT = 0f;
            angelLadderWarnT = 0f;
            orbs.Clear();
            slashes.Clear();
            if (shrineActive) { shrineActive = false; Emit("shrine_close", "", 0f, 0f, 0f, 0f, 0f); }
            phase = ShinjukuPhase.AngelClimbFinisher;
            phaseT = 0f;
            r11FinisherT = 0f;
            r11FinisherStage = 0;
            flashWhite = 0.85f;
            flashRed = 0.75f;
            shake = 1.60f;
            SetSubtitle("黑闪！！东堂挺身挡下致命一击，来栖华重创退场！", 2.4f, 4f);
            Emit("angel_finisher_bf", "黑闪 · 反转术式回路复苏！", angelX, 2.0f, angelZ, 0f, 0f);
            Emit("sfx", "jjk_black_flash", angelX, 1.8f, angelZ, 1.0f, 0f);
        }

        private void UpdateAngelClimbFinisher(float dt)
        {
            r11FinisherT += dt;
            if (r11FinisherStage == 0 && r11FinisherT >= 2.2f)
            {
                r11FinisherStage = 1;
                r11SukunaWoundedArms = false;
                sukunaMaxHp = SUKUNA_MAX_HP * 2.0f;
                sukunaHp = sukunaMaxHp;
                sukunaHpLag = sukunaMaxHp;
                sukunaCe = SUKUNA_MAX_CE;
                sukunaCeLag = SUKUNA_MAX_CE;
                sukunaOutput = 1.0f;
                angelAlive = false;
                todoAlive = false;
                flashWhite = 0.75f;
                shake = 1.15f;
                SetSubtitle("两面宿傩四臂完整复原！反转术式全开 · 生命与咒力回满！！", 2.2f, 4f);
                Emit("sukuna_four_arms_restore", "四臂完全复原！", sukunaX, 1.6f, sukunaZ, 0f, 0f);
                Emit("sfx", "formup", sukunaX, 1.5f, sukunaZ, 1.1f, 0f);
            }
            if (r11FinisherT >= 4.4f)
            {
                BeginRound12YujiDomain(false);
            }
        }

        private void UpdateAngelBattle(float dt)
        {
            angelHoverPhase += dt * 2.0f;
            if (angelAlive)
            {
                if (angelGroundedT > 0f)
                {
                    angelGroundedT = Math.Max(0f, angelGroundedT - dt);
                    angelY = 0f;
                    if (angelGroundedT <= 0f)
                    {
                        angelY = ANGEL_HOVER_Y;
                        Emit("feedback", "来栖华重振双翼，再次升空！", angelX, 3.0f, angelZ, 0f, 0f);
                    }
                }
                else
                {
                    // Gentle airborne orbit around the arena center
                    float ang = angelHoverPhase * 0.42f;
                    float tx = (float)Math.Cos(ang) * 12.5f;
                    float tz = (float)Math.Sin(ang) * 12.5f;
                    angelX += (tx - angelX) * Math.Min(1f, dt * 1.4f);
                    angelZ += (tz - angelZ) * Math.Min(1f, dt * 1.4f);
                    angelY = ANGEL_HOVER_Y + (float)Math.Sin(angelHoverPhase) * 0.35f;
                }
                angelYaw = (float)Math.Atan2(sukunaX - angelX, sukunaZ - angelZ);

                // Jacob's Ladder cycle
                if (angelLadderWarnT > 0f)
                {
                    angelLadderWarnT -= dt;
                    if (angelLadderWarnT <= 0f)
                    {
                        angelLadderWarnT = 0f;
                        angelLadderActiveT = ANGEL_LADDER_DUR;
                        angelLadderTickAcc = 0f;
                        flashWhite = 0.45f;
                        shake = 0.90f;
                        Emit("angel_ladder_fire", "雅各布天梯降临！", angelLadderX, 0.2f, angelLadderZ, ANGEL_LADDER_DUR, ANGEL_LADDER_RADIUS);
                        Emit("sfx", "jjk_domain", angelLadderX, 1.0f, angelLadderZ, 1.15f, 0f);
                    }
                }
                else if (angelLadderActiveT > 0f)
                {
                    angelLadderActiveT -= dt;
                    angelLadderTickAcc += dt;
                    if (angelLadderTickAcc >= 0.50f)
                    {
                        angelLadderTickAcc -= 0.50f;
                        if (GameMath.Hypot(sukunaX - angelLadderX, sukunaZ - angelLadderZ) <= ANGEL_LADDER_RADIUS)
                        {
                            sukunaCe = Math.Max(0f, sukunaCe - 40f);
                            sukunaOutput = Math.Max(0.55f, sukunaOutput - 0.03f);
                            outputRecoverDelayT = 2.0f;
                            DamageSukunaFromFinale(45f, "雅各布天梯");
                        }
                    }
                    if (angelLadderActiveT <= 0f)
                        angelLadderCd = ANGEL_LADDER_CD;
                }
                else if (angelGroundedT <= 0f)
                {
                    angelLadderCd -= dt;
                    if (angelLadderCd <= 0f)
                    {
                        angelLadderWarnT = ANGEL_LADDER_WARN;
                        angelLadderX = sukunaX;
                        angelLadderZ = sukunaZ;
                        SetSubtitle("警告！「雅各布天梯」蓄力！留在光柱内按 [Shift/右键] 逆光攀梯反杀！", 2.8f, 0f);
                        Emit("angel_ladder_warn", "雅各布天梯预警", angelLadderX, 0.1f, angelLadderZ, ANGEL_LADDER_WARN, ANGEL_LADDER_RADIUS);
                    }
                }
            }

            // Yuji ground soul-boundary pressure
            if (yujiAlive)
            {
                float dx = sukunaX - yujiX, dz = sukunaZ - yujiZ;
                float dist = GameMath.Hypot(dx, dz);
                if (dist > 0.05f) yujiYaw = (float)Math.Atan2(dx, dz);
                if (dist > 2.4f)
                {
                    float spd = 8.4f;
                    yujiX += (dx / dist) * spd * dt;
                    yujiZ += (dz / dist) * spd * dt;
                    ClampToArena(ref yujiX, ref yujiZ, 0.9f);
                }
                yujiAtkCd -= dt;
                if (dist <= 3.1f && yujiAtkCd <= 0f)
                {
                    yujiAtkCd = 1.65f;
                    yujiAnimT = 0.35f;
                    sukunaOutput = Math.Max(0.55f, sukunaOutput - 0.05f);
                    outputRecoverDelayT = 2.5f;
                    DamageSukunaFromFinale(52f, "虎杖·灵魂解");
                }
                SeparateBodies(ref sukunaX, ref sukunaZ, ref yujiX, ref yujiZ, 1.55f);
            }

            // Todo restrained Boogie Woogie support (~4.8s cd)
            if (todoAlive)
            {
                float dx = sukunaX - todoX, dz = sukunaZ - todoZ;
                float dist = GameMath.Hypot(dx, dz);
                if (dist > 0.05f) todoYaw = (float)Math.Atan2(dx, dz);
                if (dist > 4.2f)
                {
                    float spd = 7.4f;
                    todoX += (dx / dist) * spd * dt;
                    todoZ += (dz / dist) * spd * dt;
                    ClampToArena(ref todoX, ref todoZ, 0.9f);
                }
                _r11TodoSwapCd -= dt;
                if (_r11TodoSwapCd <= 0f && yujiAlive)
                {
                    _r11TodoSwapCd = 4.8f;
                    float tx = yujiX, tz = yujiZ;
                    yujiX = todoX; yujiZ = todoZ;
                    todoX = tx; todoZ = tz;
                    Emit("todo_swap", "不义游戏·掩护换位", yujiX, 1.4f, yujiZ, 0f, 0f);
                    Emit("sfx", "dash", todoX, 1.3f, todoZ, 1.3f, 0f);
                }
                todoAtkCd -= dt;
                if (dist <= 3.2f && todoAtkCd <= 0f)
                {
                    todoAtkCd = 2.2f;
                    todoAnimT = 0.35f;
                    DamageSukunaFromFinale(40f, "东堂·重击");
                }
                SeparateBodies(ref sukunaX, ref sukunaZ, ref todoX, ref todoZ, 1.65f);
            }
        }

        // ===================================================================
        // ROUND 12: Yuji Domain "神秘农家乐" + Megumi + Nobara Resonance + Dual Ending
        // ===================================================================
        private void UpdateYujiDomainIntro(float dt, ShinjukuInput input)
        {
            if (phaseT >= 0.35f && (input.skipCutscene || input.worldSlash))
            {
                EnterYujiDomainBattleNow();
                return;
            }
            if (r12IntroStage == 0 && phaseT >= 2.2f)
            {
                r12IntroStage = 1;
                SetSubtitle("虎杖悠仁：「这里是我从小长大的故乡……陪我走一段路吧，宿傩。」", 2.8f, 1f);
            }
            else if (r12IntroStage == 1 && phaseT >= 5.0f)
            {
                r12IntroStage = 2;
                SetSubtitle("虎杖悠仁：「我可以杀了你。放过伏黑，回到我体内吧，宿傩。」", 3.0f, 1f);
            }
            else if (r12IntroStage == 2 && phaseT >= 8.0f)
            {
                r12IntroStage = 3;
                SetSubtitle("两面宿傩：「少看扁我了，臭小鬼！！我绝对要把你珍视的一切碾得粉碎！！」", 3.2f, 4f);
            }
            if (phaseT >= 11.2f)
            {
                EnterYujiDomainBattleNow();
            }
        }

        private void EnterYujiDomainBattleNow()
        {
            phase = ShinjukuPhase.YujiDomainBattle;
            phaseT = 0f;
            r12SureHitAcc = 0f;
            SetSubtitle("「神秘农家乐」必中生效中！按 [X] 维持四手「弥虚葛笼」抵御灵魂剪裁！", 3.6f, 1f);
            Emit("yuji_domain_battle_start", "第 12 战 · 神秘农家乐", 0f, 1.5f, 0f, 0f, 0f);
        }

        private void TriggerNobaraResonanceCutscene()
        {
            r12ResonanceUsed = true;
            hwbActive = false; hwbT = 0f;
            r12ShadowWarnT = 0f;
            megumiTrapT = 0f;
            r12FinalBfTeleT = 0f;
            orbs.Clear(); slashes.Clear();
            if (shrineActive) { shrineActive = false; Emit("shrine_close", "", 0f, 0f, 0f, 0f, 0f); }
            phase = ShinjukuPhase.NobaraResonanceCutscene;
            phaseT = 0f;
            r12ResonanceT = 0f;
            r12ResonanceStage = 0;
            flashRed = 0.55f;
            shake = 0.90f;
            SetSubtitle("两面宿傩：「术式恢复了！臭小鬼——领域展开 · 伏魔御厨……」", 1.2f, 4f);
            Emit("nobara_pre_shrine", "宿傩强行重启大脑！", sukunaX, 1.8f, sukunaZ, 0f, 0f);
            Emit("sfx", "jjk_domain", sukunaX, 1.6f, sukunaZ, 1.2f, 0f);
        }

        private void UpdateNobaraResonanceCutscene(float dt)
        {
            r12ResonanceT += dt;
            if (r12ResonanceStage == 0 && r12ResonanceT >= 0.95f)
            {
                r12ResonanceStage = 1;
                flashWhite = 0.65f;
                shake = 1.0f;
                SetSubtitle("钉崎野蔷薇：「喂——！臭混蛋！！刍灵咒法 · 共 鸣！！」", 2.0f, 0f);
                Emit("nobara_cutscene_start", "钉崎野蔷薇 · 共鸣！", 0f, 1.5f, 0f, 0f, 0f);
                Emit("sfx", "heavyhit", 0f, 1.5f, 0f, 1.15f, 0f);
            }
            else if (r12ResonanceStage == 1 && r12ResonanceT >= 2.75f)
            {
                r12ResonanceStage = 2;
                r12HwbShattered = true;
                hwbActive = false; hwbT = 0f;
                sukunaHp = Math.Max(250f, Math.Min(sukunaHp, sukunaMaxHp * 0.28f));
                sukunaHitFlashT = 0.45f;
                flashRed = 0.92f;
                flashWhite = 0.85f;
                shake = 1.85f;
                SetSubtitle("巨钉贯穿宿傩灵魂！御厨子中断 · 弥虚葛笼粉碎 — 最终背水死斗！！", 2.8f, 4f);
                Emit("nobara_resonance_impact", "共鸣贯穿！！", sukunaX, 1.6f, sukunaZ, 0f, 0f);
                Emit("sfx", "jjk_black_flash", sukunaX, 1.6f, sukunaZ, 1.1f, 0f);
            }
            if (r12ResonanceT >= 3.60f)
            {
                phase = ShinjukuPhase.FinaleLastStand;
                phaseT = 0f;
                r12SureHitAcc = 0f;
                r12FinalBfCd = 2.0f;
                Emit("finale_last_stand", "最终背水死斗！", 0f, 1.5f, 0f, 0f, 0f);
            }
        }

        private void TriggerCanonEndingOutro()
        {
            if (phase == ShinjukuPhase.CanonEndingOutro) return;
            finaleEndingKind = 1;
            r12EndingT = 0f;
            r12EndingStage = 0;
            r12FinalBfTeleT = 0f;
            orbs.Clear(); slashes.Clear();
            if (shrineActive) { shrineActive = false; Emit("shrine_close", "", 0f, 0f, 0f, 0f, 0f); }
            phase = ShinjukuPhase.CanonEndingOutro;
            phaseT = 0f;
            flashWhite = 0.90f;
            flashRed = 0.80f;
            shake = 1.80f;
            SetSubtitle("虎杖悠仁：「——结束了吧，宿傩。我们走吧，伏黑。」", 3.2f, 1f);
            Emit("canon_ending_blobkuna", "原著真结局 · 黑泥宿傩", sukunaX, 1.0f, sukunaZ, 0f, 0f);
            Emit("sfx", "jjk_black_flash", sukunaX, 1.5f, sukunaZ, 0.95f, 0f);
        }

        private void UpdateCanonEndingOutro(float dt)
        {
            r12EndingT += dt;
            if (r12EndingStage == 0 && r12EndingT >= 3.0f)
            {
                r12EndingStage = 1;
                SetSubtitle("两面宿傩：「……休想同情我，臭小鬼！我可是……诅咒啊……！！」", 3.2f, 4f);
            }
            if (r12EndingT >= 6.2f)
            {
                phase = ShinjukuPhase.Victory;
                phaseT = 0f;
                Emit("victory", "原著真结局 · 诅咒之王的落幕", sukunaX, 0f, sukunaZ, 1f, 0f);
            }
        }

        private void TriggerIfEndingOutro()
        {
            if (phase == ShinjukuPhase.IfEndingOutro) return;
            finaleEndingKind = 2;
            r12EndingT = 0f;
            r12EndingStage = 0;
            r12FinalBfTeleT = 0f;
            orbs.Clear(); slashes.Clear();
            if (shrineActive) { shrineActive = false; Emit("shrine_close", "", 0f, 0f, 0f, 0f, 0f); }
            phase = ShinjukuPhase.IfEndingOutro;
            phaseT = 0f;
            flashRed = 0.95f;
            flashWhite = 0.85f;
            shake = 1.85f;
            SetSubtitle("两面宿傩：「『神秘农家乐』？呵——连同你的妄想，一并碾碎吧！！」", 3.2f, 4f);
            Emit("if_ending_reign", "IF隐藏结局 · 天上天下唯我独尊", sukunaX, 1.6f, sukunaZ, 0f, 0f);
            Emit("sfx", "jjk_world_slash", sukunaX, 1.5f, sukunaZ, 1.0f, 0f);
        }

        private void UpdateIfEndingOutro(float dt)
        {
            r12EndingT += dt;
            if (r12EndingT >= 4.5f)
            {
                phase = ShinjukuPhase.Victory;
                phaseT = 0f;
                Emit("victory", "IF 隐藏结局 · 天上天下唯我独尊", sukunaX, 0f, sukunaZ, 2f, 0f);
            }
        }

        public void DamageSukunaFromFinale(float amount, string source)
        {
            if ((phase != ShinjukuPhase.AngelBattle && phase != ShinjukuPhase.YujiDomainBattle && phase != ShinjukuPhase.FinaleLastStand) || amount <= 0f) return;
            if (sukunaInvulnT > 0f) return;
            if (hwbActive && phase == ShinjukuPhase.YujiDomainBattle)
            {
                hwbDurability = Math.Max(0f, hwbDurability - 16f);
                if (hwbDurability <= 0f)
                {
                    hwbActive = false; hwbT = 0f;
                    Emit("feedback", "「弥虚葛笼」被虎杖强攻震碎！", sukunaX, 1.6f, sukunaZ, 0f, 0f);
                }
            }
            sukunaHp = Math.Max(0f, sukunaHp - amount);
            sukunaHitFlashT = 0.18f;
            flashRed = Math.Max(flashRed, 0.42f);
            shake = Math.Max(shake, 0.50f);
            Emit("sukuna_dmg", source, sukunaX, sukunaY + 2.0f, sukunaZ, amount, 0f);
            Emit("sfx", "hurt", sukunaX, sukunaY, sukunaZ, 0.95f, 0f);
            if (sukunaHp <= 0f)
            {
                if (phase == ShinjukuPhase.FinaleLastStand)
                {
                    TriggerCanonEndingOutro();
                }
                else
                {
                    phase = ShinjukuPhase.Defeat;
                    phaseT = 0f;
                    Emit("defeat", phase == ShinjukuPhase.AngelBattle ? "宿傩败于雅各布天梯与虎杖东堂联手……" : "宿傩败于「神秘农家乐」……", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                }
            }
        }

        private void UpdateYujiDomainBattle(float dt)
        {
            bool lastStand = phase == ShinjukuPhase.FinaleLastStand;

            // Domain sure-hit: 「神秘农家乐 · 灵魂境界·解」
            r12SureHitAcc += dt;
            float interval = lastStand ? 4.0f : R12_SUREHIT_INTERVAL;
            if (r12SureHitAcc >= interval)
            {
                r12SureHitAcc -= interval;
                if (hwbActive && !lastStand)
                {
                    hwbDurability = Math.Max(0f, hwbDurability - 18f);
                    Emit("feedback", "四手「弥虚葛笼」抵御了神秘农家乐必中！", sukunaX, 1.7f, sukunaZ, 0f, 0f);
                    if (hwbDurability <= 0f)
                    {
                        hwbActive = false; hwbT = 0f;
                        Emit("feedback", "「弥虚葛笼」耐久耗尽！", sukunaX, 1.7f, sukunaZ, 0f, 0f);
                    }
                }
                else
                {
                    float sDmg = lastStand ? 30f : R12_SUREHIT_DMG;
                    if (!lastStand)
                    {
                        sukunaCe = Math.Max(0f, sukunaCe - 60f);
                        sukunaOutput = Math.Max(0.55f, sukunaOutput - 0.06f);
                        outputRecoverDelayT = 2.5f;
                    }
                    Emit("r12_surehit", "神秘农家乐·灵魂解", sukunaX, 1.6f, sukunaZ, sDmg, 0f);
                    DamageSukunaFromFinale(sDmg, "神秘农家乐·灵魂解");
                }
            }

            // Megumi Ten Shadows Puddle (active after Yuji <= 65% HP in YujiDomainBattle)
            if (r12MegumiAwakened && !lastStand)
            {
                if (r12ShadowWarnT > 0f)
                {
                    r12ShadowWarnT -= dt;
                    if (r12ShadowWarnT <= 0f)
                    {
                        r12ShadowWarnT = 0f;
                        if (GameMath.Hypot(sukunaX - r12ShadowX, sukunaZ - r12ShadowZ) <= R12_SHADOW_PUDDLE_RADIUS)
                        {
                            megumiTrapT = R12_SHADOW_TRAP_DUR;
                            Emit("megumi_trapped", "十影影潭陷足 1.6s！", sukunaX, 0.4f, sukunaZ, R12_SHADOW_TRAP_DUR, 0f);
                            Emit("sfx", "hurt", sukunaX, 0.8f, sukunaZ, 0.72f, 0f);
                        }
                        r12ShadowCd = R12_SHADOW_PUDDLE_CD;
                    }
                }
                else
                {
                    r12ShadowCd -= dt;
                    if (r12ShadowCd <= 0f)
                    {
                        r12ShadowWarnT = R12_SHADOW_PUDDLE_WARN;
                        r12ShadowX = sukunaX;
                        r12ShadowZ = sukunaZ;
                        Emit("megumi_puddle_warn", "伏黑影潭！快 [Shift] 闪开！", r12ShadowX, 0.08f, r12ShadowZ, R12_SHADOW_PUDDLE_WARN, R12_SHADOW_PUDDLE_RADIUS);
                    }
                }
            }

            // Yuji AI (with FinaleLastStand final Black Flash rush!)
            if (yujiAlive)
            {
                float dx = sukunaX - yujiX, dz = sukunaZ - yujiZ;
                float dist = GameMath.Hypot(dx, dz);
                if (dist > 0.05f) yujiYaw = (float)Math.Atan2(dx, dz);

                if (lastStand)
                {
                    if (r12FinalBfTeleT > 0f)
                    {
                        r12FinalBfTeleT -= dt;
                        if (r12FinalBfTeleT <= 0f)
                        {
                            r12FinalBfTeleT = 0f;
                            yujiX = r12FinalBfTargetX;
                            yujiZ = r12FinalBfTargetZ;
                            ClampToArena(ref yujiX, ref yujiZ, 0.9f);
                            yujiAnimT = 0.45f;
                            if (GameMath.Hypot(sukunaX - yujiX, sukunaZ - yujiZ) <= 3.6f)
                            {
                                flashRed = 0.85f;
                                shake = 1.45f;
                                Emit("black_flash", "虎杖·终极黑闪！", sukunaX, 1.5f, sukunaZ, R12_YUJI_FINAL_BF_DMG, 0f);
                                Emit("sfx", "jjk_black_flash", sukunaX, 1.5f, sukunaZ, 1.0f, 0f);
                                DamageSukunaFromFinale(R12_YUJI_FINAL_BF_DMG, "虎杖·终极黑闪");
                            }
                            r12FinalBfCd = R12_YUJI_FINAL_BF_CD;
                        }
                        return;
                    }
                    r12FinalBfCd -= dt;
                    if (r12FinalBfCd <= 0f)
                    {
                        r12FinalBfTeleT = R12_YUJI_FINAL_BF_TELE;
                        float nx = dist > 0.1f ? dx / dist : 0f, nz = dist > 0.1f ? dz / dist : 1f;
                        r12FinalBfTargetX = sukunaX - nx * 1.4f;
                        r12FinalBfTargetZ = sukunaZ - nz * 1.4f;
                        Emit("yuji_final_bf_warn", "终极黑闪来袭！快 [Shift] 闪避！", sukunaX, 1.6f, sukunaZ, R12_YUJI_FINAL_BF_TELE, 0f);
                    }
                }

                if (dist > 2.2f)
                {
                    float spd = lastStand ? 9.8f : (megumiTrapT > 0f ? 10.6f : 8.8f);
                    yujiX += (dx / dist) * spd * dt;
                    yujiZ += (dz / dist) * spd * dt;
                    ClampToArena(ref yujiX, ref yujiZ, 0.9f);
                }
                yujiAtkCd -= dt;
                if (dist <= 3.1f && yujiAtkCd <= 0f)
                {
                    yujiAtkCd = lastStand ? 1.4f : 1.35f;
                    yujiAnimT = 0.35f;
                    DamageSukunaFromFinale(lastStand ? 75f : 64f, "虎杖·灵魂黑闪拳");
                }
                SeparateBodies(ref sukunaX, ref sukunaZ, ref yujiX, ref yujiZ, 1.55f);
            }
        }

    }
}
