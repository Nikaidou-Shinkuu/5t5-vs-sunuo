// Pure C# 5.0 partial module of ShinjukuEngine: Round 3 (Yuji Itadori & Hiromi Higuruma) & Round 4 (Yuta Okkotsu & Yuji).
// Zero UnityEngine dependencies; compiles cleanly with .NET Framework 4.0 csc.exe.
using System;
using System.Collections.Generic;

namespace WarGod.Core
{
    public partial class ShinjukuEngine
    {
        private void ResetRound3State()
        {
            r3Active = false;
            r3LockTarget = 1;
            yujiAlive = false; yujiPhase2 = false; yujiRctDone = false;
            yujiX = -4.5f; yujiY = 34f; yujiZ = -18f; yujiYaw = 0f;
            yujiHp = YUJI_MAX_HP; yujiHpLag = YUJI_MAX_HP;
            yujiAtkCd = 1.1f; yujiBeamCd = 4.2f; yujiAnimT = 0f; yujiHitFlashT = 0f;
            yujiBeamTeleT = 0f; _yujiPunchCount = 0;
            divergentFistT = 0f; divergentX = 0f; divergentZ = 0f;
            sukunaOutput = 1.0f; outputRecoverDelayT = 0f;

            higurumaAlive = false; higuTrialDone = false; higuExecSwordActive = false; higuAwakenedDone = false;
            higuX = 4.5f; higuY = 36f; higuZ = -18f; higuYaw = 0f;
            higuHp = HIGURUMA_MAX_HP; higuHpLag = HIGURUMA_MAX_HP;
            higuAtkCd = 1.5f; higuAnimT = 0f; higuHitFlashT = 0f; higuDomainAmpT = 0f; higuGavelSlamT = 0f;
            higuSwordTeleT = 0f;

            trialTimer = 0f; trialResolveT = 0f; confiscatedT = 0f; trialDmgBuffT = 0f;
            trialChoice = -1; confiscatedSkill = 0;
            passSwordT = 0f; passSwordDodged = false; passSwordResolved = false;
            _r3CoopT = 0f; _yujiStrafeDir = 1f; _higuStrafeDir = -1f;
        }

        private void ResetRound4State()
        {
            r4Active = false;
            r4LockTarget = 1;
            yutaAlive = false;
            yutaX = 4.5f; yutaY = 36f; yutaZ = -18f; yutaYaw = 0f;
            yutaHp = YUTA_MAX_HP; yutaMaxHp = YUTA_MAX_HP; yutaHpLag = YUTA_MAX_HP;
            yutaAtkCd = 1.4f; yutaMimicCd = 3.8f; yutaBeamCd = 8.0f; yutaAnimT = 0f; yutaHitFlashT = 0f;
            yutaMimicCycle = 0; yutaLastMimicName = "";
            yutaBeamTeleT = 0f; yutaBeamTargetX = 0f; yutaBeamTargetZ = 0f;
            yutaSpeechTeleT = 0f; yutaSpeechX = 0f; yutaSpeechZ = 0f; yutaStunSukunaT = 0f;
            yutaShikigamiRingT = 0f; yutaShikigamiX = 0f; yutaShikigamiZ = 0f;
            yutaDomainOpen = false; yutaDomainDone = false; yutaDomainSuppressT = 0f;
            yutaSlashFinisherT = 0f; yutaSlashHitDone = false;

            rikaActive = false;
            rikaX = 7.8f; rikaY = 40f; rikaZ = -21f; rikaYaw = 0f;
            rikaSlamCd = 3.2f; rikaGrabCd = 7.5f; rikaGrabTeleT = 0f; rikaGrabX = 0f; rikaGrabZ = 0f; rikaAnimT = 0f;
            sukunaGrabbedT = 0f; _rikaOrbitA = 0f;

            jacobCd = 6.5f; jacobChargeT = 0f;
            hwbActive = false; hwbT = 0f; cdHwb = 0f; hwbDurability = HWB_MAX_DURABILITY;

            bloodBurstCd = 6.5f; bloodBurstT = 0f; bloodBurstX = 0f; bloodBurstZ = 0f;
            _r4CoopT = 0f; _yutaStrafeDir = -1f;
        }

        private void BeginYutaYujiIntro()
        {
            kashimoActive = false; mbaActive = false; shrineActive = false;
            uvActive = false; uvClashActive = false; playerStunT = 0f;
            confiscatedT = 0f; confiscatedSkill = 0; higuExecSwordActive = false;
            higuTrialDone = true; higurumaAlive = false; higuHp = 0f; r3Active = false;
            orbs.Clear(); slashes.Clear();
            divergentFistT = 0f; yujiBeamTeleT = 0f; higuSwordTeleT = 0f;

            heianForm = true; woundedMeguna = false; damageMult = 2.0f;
            tenShadowsDestroyed = true; finaleLocked1Pct = false;
            sukunaMaxHp = SUKUNA_MAX_HP * 2.0f;
            sukunaHp = Math.Max(sukunaHp, sukunaMaxHp * 0.65f);
            sukunaHpLag = sukunaHp;
            paralyzeT = 0f; lightningStacks = 0; worldSlashChantT = 0f;

            ResetRound4State();
            r4Active = true;
            yutaAlive = true;
            yujiAlive = true;
            rikaActive = true;
            yujiPhase2 = true;
            yujiRctDone = true;
            yujiMaxHp = R4_YUJI_MAX_HP;
            yujiHp = R4_YUJI_MAX_HP;
            yujiHpLag = R4_YUJI_MAX_HP;
            yutaMaxHp = YUTA_MAX_HP;
            yutaHp = YUTA_MAX_HP;
            yutaHpLag = YUTA_MAX_HP;
            r4LockTarget = 1;
            lockOn = true;

            sukunaX = 0f; sukunaY = 0f; sukunaZ = 10f; sukunaYaw = GameMath.PI;
            yujiX = -4.2f; yujiY = 0f; yujiZ = -6.5f; yujiYaw = (float)Math.Atan2(sukunaX - yujiX, sukunaZ - yujiZ);
            yutaX = 4.5f; yutaY = 36f; yutaZ = -18f; yutaYaw = 0f;
            rikaX = 7.8f; rikaY = 40f; rikaZ = -21f; rikaYaw = 0f;

            phase = ShinjukuPhase.YutaYujiIntro;
            phaseT = 0f;
            SetSubtitle("乙骨忧太与特级过咒怨灵·里香天降救场！「我们来终结你了，宿傩！」", 3.6f, 1f);
            Emit("r4_intro_start", "乙骨忧太 & 里香", 4.5f, 14f, -12f, 0f, 0f);
            Emit("sfx", "heavyhit", 0f, 0f, -8f, 0.92f, 0f);
        }

        public void StartYutaYujiPreview()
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
            BeginYutaYujiIntro();
        }

        private void BeginYujiHigurumaIntro()
        {
            kashimoActive = false; mbaActive = false; shrineActive = false;
            uvActive = false; uvClashActive = false; playerStunT = 0f;
            orbs.Clear(); slashes.Clear();

            heianForm = true; woundedMeguna = false; damageMult = 2.0f;
            tenShadowsDestroyed = true; finaleLocked1Pct = false;
            sukunaMaxHp = SUKUNA_MAX_HP * 2.0f;
            sukunaHp = Math.Max(sukunaHp, sukunaMaxHp * 0.65f);
            sukunaHpLag = sukunaHp;
            paralyzeT = 0f; lightningStacks = 0; worldSlashChantT = 0f;

            ResetRound3State();
            r3Active = true;
            yujiAlive = true;
            higurumaAlive = true;
            r3LockTarget = 1;
            lockOn = true;
            sukunaX = 0f; sukunaY = 0f; sukunaZ = 10f; sukunaYaw = GameMath.PI;
            yujiX = -4.8f; yujiY = 34f; yujiZ = -18f;
            higuX = 4.8f; higuY = 36f; higuZ = -18f;

            phase = ShinjukuPhase.YujiHigurumaIntro;
            phaseT = 0f;
            SetSubtitle("连喘息的间隙都没有——虎杖悠仁与日车宽见，投入战场！", 3.4f, 0f);
            Emit("r3_intro_start", "虎杖悠仁 & 日车宽见", 0f, 10f, -12f, 0f, 0f);
            Emit("sfx", "heavyhit", 0f, 0f, -8f, 0.88f, 0f);
        }

        public void StartYujiHigurumaPreview()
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
            BeginYujiHigurumaIntro();
        }

        public void SubmitTrialChoice(int choice)
        {
            if (phase != ShinjukuPhase.DeadlySentencing || trialChoice >= 0) return;
            if (choice < 0 || choice > 2) choice = 0;
            trialChoice = choice;

            // Confiscate [E] Fuga or [Z] World Slash for 18 seconds
            confiscatedSkill = (_rng.NextDouble() < 0.5) ? 1 : 2;
            confiscatedT = CONFISCATE_DURATION;
            string skillName = confiscatedSkill == 1 ? "[E] 灶「开」" : "[Z] 世界斩";

            bool deathPenalty;
            if (choice == 1)
                deathPenalty = trialDeathPenaltyOverride >= 0 ? (trialDeathPenaltyOverride > 0) : (_rng.NextDouble() < 0.5);
            else
                deathPenalty = true;

            if (choice == 0)
            {
                trialDmgBuffT = 4.0f;
                Emit("feedback", "无视辩论气势压制！破域后获得 4 秒伤害 +25%！", sukunaX, sukunaY + 1.5f, sukunaZ, 0f, 0f);
            }

            higuExecSwordActive = deathPenalty;
            trialResolveT = 1.75f;
            if (deathPenalty)
            {
                SetSubtitle("判决：没收 " + skillName + "（18s）· 死刑！！「处刑人之剑」显现！", 3.2f, 0f);
                Emit("trial_verdict", "死刑！处刑人之剑显现 · 没收 " + skillName, higuX, 1.8f, higuZ, 1f, confiscatedSkill);
            }
            else
            {
                SetSubtitle("判决：没收 " + skillName + "（18s）· 未判处死刑！", 3.0f, 1f);
                Emit("trial_verdict", "没收 " + skillName + " · 未判死刑", higuX, 1.8f, higuZ, 0f, confiscatedSkill);
            }
            Emit("sfx", "heavyhit", 0f, 1.5f, 0f, 0.78f, 0f);
        }

        public void DamageYuji(float amount, string source)
        {
            if ((phase != ShinjukuPhase.YujiHigurumaBattle && phase != ShinjukuPhase.YutaYujiBattle && phase != ShinjukuPhase.AwakenedYujiBattle && phase != ShinjukuPhase.TodoYujiBattle && phase != ShinjukuPhase.AngelBattle && phase != ShinjukuPhase.YujiDomainBattle && phase != ShinjukuPhase.FinaleLastStand) || !yujiAlive || amount <= 0f) return;
            if (CanTriggerSukunaBlackFlash(source)) ApplySukunaBlackFlashBonus(ref amount, ref source, yujiX, yujiY, yujiZ);
            if (phase == ShinjukuPhase.AwakenedYujiBattle && yujiBloodShieldT > 0f)
            {
                amount *= 0.65f;
                Emit("yuji_blood_shield_block", "血盾 -35%", yujiX, yujiY + 1.5f, yujiZ, amount, 0f);
            }
            yujiHp = Math.Max(0f, yujiHp - amount);
            yujiHitFlashT = 0.14f;
            Emit("yuji_dmg", source, yujiX, yujiY + 2.1f, yujiZ, amount, 0f);

            if (phase == ShinjukuPhase.AngelBattle)
            {
                if (yujiHp <= 0f)
                {
                    yujiHp = R11_YUJI_MAX_HP * 0.08f; // Yuji holds on for the final domain showdown!
                    Emit("feedback", "虎杖悠仁咬牙撑住！「还没结束，宿傩！！」", yujiX, 1.8f, yujiZ, 0f, 0f);
                }
                return;
            }
            if (phase == ShinjukuPhase.YujiDomainBattle)
            {
                if (!r12MegumiAwakened && yujiHp <= R12_YUJI_MAX_HP * 0.65f)
                {
                    r12MegumiAwakened = true;
                    r12ShadowCd = 2.0f;
                    SetSubtitle("伏黑惠的灵魂在领域深处反抗——小心脚下「十影影潭」！！", 3.2f, 1f);
                    Emit("megumi_awaken", "伏黑惠觉醒！小心脚下影潭！", sukunaX, 0.3f, sukunaZ, 0f, 0f);
                    Emit("sfx", "formup", sukunaX, 1.0f, sukunaZ, 0.85f, 0f);
                }
                if (!r12ResonanceUsed && yujiHp <= R12_YUJI_MAX_HP * R12_RESONANCE_HP_PCT)
                {
                    yujiHp = R12_YUJI_MAX_HP * R12_RESONANCE_HP_PCT;
                    TriggerNobaraResonanceCutscene();
                }
                return;
            }
            if (phase == ShinjukuPhase.FinaleLastStand)
            {
                if (yujiHp <= 0f)
                {
                    TriggerIfEndingOutro();
                }
                return;
            }

            if (phase == ShinjukuPhase.TodoYujiBattle)
            {
                if (yujiHp <= 0f) { yujiAlive = false; r9LockTarget = 1; }
                CheckTriggerYujoOutro();
                return;
            }

            // Round 8: Choso Brother's Blood Shield at 70% / 45% HP + Auto Ch. 258-259 Climax!
            if (phase == ShinjukuPhase.AwakenedYujiBattle)
            {
                if (chosoAlive && !chosoShield70Done && yujiHp > 0f && yujiHp <= R8_YUJI_MAX_HP * 0.70f)
                {
                    chosoShield70Done = true;
                    chosoX = yujiX + 1.8f; chosoZ = yujiZ - 1.2f; ClampToArena(ref chosoX, ref chosoZ, 1.0f);
                    yujiBloodShieldT = 4.0f;
                    Emit("choso_blood_shield", "胀相·赤血护弟（4s -35%减伤）", yujiX, 1.2f, yujiZ, 4.0f, 2.8f);
                    Emit("sfx", "formup", yujiX, 1.2f, yujiZ, 1.0f, 0f);
                }
                else if (chosoAlive && !chosoShield45Done && yujiHp > 0f && yujiHp <= R8_YUJI_MAX_HP * 0.45f)
                {
                    chosoShield45Done = true;
                    chosoX = yujiX - 1.8f; chosoZ = yujiZ - 1.2f; ClampToArena(ref chosoX, ref chosoZ, 1.0f);
                    yujiBloodShieldT = 4.0f;
                    Emit("choso_blood_shield", "胀相·血铠护盾！（4s -35%减伤）", yujiX, 1.2f, yujiZ, 4.0f, 2.8f);
                    Emit("sfx", "formup", yujiX, 1.2f, yujiZ, 1.05f, 0f);
                }
                CheckTriggerFugaClimax();
                return;
            }

            // Approved Round 3 -> Round 4 seamless rescue when Higuruma is down and Yuji <= 30% HP!
            if (phase == ShinjukuPhase.YujiHigurumaBattle && !higurumaAlive && yujiHp <= YUJI_MAX_HP * R4_RESCUE_YUJI_PCT)
            {
                yujiHp = YUJI_MAX_HP * R4_RESCUE_YUJI_PCT;
                BeginYutaYujiIntro();
                return;
            }

            if (phase == ShinjukuPhase.YujiHigurumaBattle && !yujiRctDone && yujiHp > 0f && yujiHp <= YUJI_MAX_HP * 0.35f)
            {
                yujiRctDone = true;
                yujiPhase2 = true;
                float heal = YUJI_MAX_HP * 0.20f;
                yujiHp = Math.Min(YUJI_MAX_HP, yujiHp + heal);
                SetSubtitle("虎杖悠仁反转术式自愈！咒力激增进入二阶段！", 2.8f, 2f);
                Emit("rct_heal", "虎杖·反转术式 +" + (int)heal, yujiX, yujiY + 1.6f, yujiZ, heal, 0f);
                Emit("sfx", "heal", yujiX, yujiY + 1.2f, yujiZ, 1.05f, 0f);
            }
            if (yujiHp <= 0f)
            {
                yujiAlive = false;
                if (phase == ShinjukuPhase.YutaYujiBattle)
                {
                    if (yutaAlive)
                    {
                        r4LockTarget = 1;
                        Emit("feedback", "虎杖悠仁倒下！锁定转移至乙骨忧太！", yujiX, yujiY + 1.2f, yujiZ, 0f, 0f);
                    }
                    else
                    {
                        BeginMakiAmbush();
                    }
                }
                else if (higurumaAlive)
                {
                    r3LockTarget = 1;
                    Emit("feedback", "虎杖悠仁倒下！锁定转移至日车宽见！", yujiX, yujiY + 1.2f, yujiZ, 0f, 0f);
                }
                else
                {
                    BeginYutaYujiIntro();
                }
            }
        }

        public void DamageYuta(float amount, string source)
        {
            if (phase != ShinjukuPhase.YutaYujiBattle || !yutaAlive || amount <= 0f) return;
            if (CanTriggerSukunaBlackFlash(source)) ApplySukunaBlackFlashBonus(ref amount, ref source, yutaX, yutaY, yutaZ);
            yutaHp = Math.Max(0f, yutaHp - amount);
            yutaHitFlashT = 0.14f;
            Emit("yuta_dmg", source, yutaX, yutaY + 2.1f, yutaZ, amount, 0f);

            // Approved Ch. 251 climax trigger at Yuta <= 10% HP!
            float triggerHp = YUTA_MAX_HP * YUTA_FINISHER_PCT;
            if (yutaHp <= triggerHp)
            {
                yutaHp = triggerHp;
                hwbActive = false;
                hwbT = 0f;
                jacobChargeT = 0f;
                yutaBeamTeleT = 0f;
                yutaSpeechTeleT = 0f;
                yutaShikigamiRingT = 0f;
                rikaGrabTeleT = 0f;
                sukunaGrabbedT = 0f;
                yutaStunSukunaT = 0f;
                bloodBurstT = 0f;
                divergentFistT = 0f;
                yujiBeamTeleT = 0f;
                orbs.Clear();
                slashes.Clear();
                phase = ShinjukuPhase.YutaWorldSlashFinisher;
                phaseT = 0f;
                yutaSlashFinisherT = 0f;
                yutaSlashHitDone = false;
                SetSubtitle("解开弥虚葛笼，孤注一掷——「龙鳞、反发、成双之流星」！！", 3.2f, 4f);
                Emit("yuta_finisher_start", "「龙鳞、反发、成双之流星」", sukunaX, 1.6f, sukunaZ, 0f, 0f);
                Emit("sfx", "jjk_world_slash", sukunaX, 1.5f, sukunaZ, 0.96f, 0f);
            }
        }

        public void DamageHiguruma(float amount, string source)
        {
            if (phase != ShinjukuPhase.YujiHigurumaBattle || !higurumaAlive || amount <= 0f) return;
            if (higuDomainAmpT > 0f && source == "解")
            {
                amount *= 0.50f;
                Emit("domain_amp_block", "领域展延 -50%", higuX, higuY + 1.5f, higuZ, amount, 0f);
            }
            if (CanTriggerSukunaBlackFlash(source)) ApplySukunaBlackFlashBonus(ref amount, ref source, higuX, higuY, higuZ);
            higuHp = Math.Max(0f, higuHp - amount);
            higuHitFlashT = 0.14f;
            Emit("higu_dmg", source, higuX, higuY + 2.1f, higuZ, amount, 0f);

            if (!higuAwakenedDone && higuHp > 0f && higuHp <= HIGURUMA_MAX_HP * 0.30f)
            {
                higuAwakenedDone = true;
                higuDomainAmpT = 4.0f;
                float heal = HIGURUMA_MAX_HP * 0.20f;
                higuHp = Math.Min(HIGURUMA_MAX_HP, higuHp + heal);
                SetSubtitle("「你也是天才啊，日车宽见！」（领域展延 + 反转术式！）", 3.2f, 0f);
                Emit("rct_heal", "日车·反转术式 +" + (int)heal, higuX, higuY + 1.6f, higuZ, heal, 0f);
                Emit("sfx", "formup", higuX, higuY + 1.2f, higuZ, 1.05f, 0f);
            }
            if (higuHp <= 0f)
            {
                higurumaAlive = false;
                if (yujiAlive)
                {
                    r3LockTarget = 0;
                    if (higuExecSwordActive)
                    {
                        phase = ShinjukuPhase.HigurumaPassSword;
                        phaseT = 0f;
                        passSwordT = 0f;
                        passSwordDodged = false;
                        passSwordResolved = false;
                        SetSubtitle("「拜托了……虎杖！」—— 日车抛出了处刑人之剑！", 2.4f, 0f);
                        Emit("pass_sword_start", "处刑人之剑传承", higuX, 1.4f, higuZ, yujiX, yujiZ);
                    }
                    else
                    {
                        yujiPhase2 = true;
                        if (yujiHp <= YUJI_MAX_HP * R4_RESCUE_YUJI_PCT)
                        {
                            BeginYutaYujiIntro();
                            return;
                        }
                        Emit("feedback", "日车宽见倒下！虎杖悠仁进入二阶段！", higuX, higuY + 1.2f, higuZ, 0f, 0f);
                    }
                }
                else
                {
                    higuExecSwordActive = false;
                    BeginYutaYujiIntro();
                    return;
                }
            }
        }

        private void UpdateYujiAndHiguruma(float dt)
        {
            // Trigger Higuruma's 「诛伏赐死」 Domain Expansion once!
            if (higurumaAlive && !higuTrialDone && (phaseT >= 3.8f || higuHp <= HIGURUMA_MAX_HP * 0.85f))
            {
                higuTrialDone = true;
                phase = ShinjukuPhase.DeadlySentencing;
                phaseT = 0f;
                trialTimer = TRIAL_DURATION;
                trialChoice = -1;
                trialResolveT = 0f;
                yujiBeamTeleT = 0f; higuSwordTeleT = 0f; divergentFistT = 0f;
                orbs.Clear(); slashes.Clear();
                SetSubtitle("「领域展开 · 诛伏赐死」—— 被告人两面宿傩，涉谷屠杀罪！", 4.5f, 0f);
                Emit("trial_open", "诛伏赐死", 0f, 0f, 0f, 0f, 0f);
                Emit("sfx", "jjk_domain", 0f, 1.5f, 0f, 0.92f, 0f);
                return;
            }

            // Alternate focus every 5s so the two bosses don't dogpile Sukuna at once
            _r3CoopT += dt;
            bool yujiPrimary = !higurumaAlive || ((int)(_r3CoopT / 5.0f) % 2 == 0);

            // Delayed Divergent Fist (迳庭拳) second impact!
            if (divergentFistT > 0f)
            {
                divergentFistT -= dt;
                if (divergentFistT <= 0f)
                {
                    divergentFistT = 0f;
                    Emit("divergent_fist_boom", "迳庭拳·二段", divergentX, 1.2f, divergentZ, 55f, 3.4f);
                    Emit("sfx", "heavyhit", divergentX, 1.0f, divergentZ, 1.15f, 0f);
                    if (GameMath.Hypot(sukunaX - divergentX, sukunaZ - divergentZ) <= 3.4f)
                        DamageSukunaFromR3(55f, "迳庭拳·二段", true, 0f);
                }
            }

            // --- YUJI ITADORI AI ---
            if (yujiAlive)
            {
                yujiAnimT = Math.Max(0f, yujiAnimT - dt);
                float dx = sukunaX - yujiX, dz = sukunaZ - yujiZ;
                float dist = GameMath.Hypot(dx, dz);
                if (dist > 0.05f) yujiYaw = (float)Math.Atan2(dx, dz);

                if (yujiBeamTeleT > 0f)
                {
                    yujiBeamTeleT -= dt;
                    if (yujiBeamTeleT <= 0f)
                    {
                        yujiBeamTeleT = 0f;
                        yujiBeamCd = yujiPhase2 ? 4.2f : 6.0f;
                        float dBeam = DistPointToSegment(sukunaX, sukunaZ, yujiX, yujiZ, yujiBeamTargetX, yujiBeamTargetZ);
                        EmitLine("yuji_piercing_blood", yujiX, 1.35f, yujiZ, yujiBeamTargetX, 1.35f, yujiBeamTargetZ, 115f);
                        Emit("sfx", "jjk_slash", yujiX, 1.35f, yujiZ, 0.85f, 0f);
                        if (dBeam <= 1.35f) DamageSukunaFromR3(115f, "赤血操控·穿血", false, 0f);
                    }
                }
                else
                {
                    float spd = yujiPhase2 ? 12.2f : 10.2f;
                    if (yujiPrimary)
                    {
                        if (dist > 3.2f)
                        {
                            yujiX += (dx / dist) * spd * dt;
                            yujiZ += (dz / dist) * spd * dt;
                        }
                    }
                    else if (dist > 0.1f)
                    {
                        float nx = dx / dist, nz = dz / dist;
                        float lx = -nz * _yujiStrafeDir, lz = nx * _yujiStrafeDir;
                        float fwd = dist < 8.5f ? -0.55f : (dist > 12.5f ? 0.55f : 0f);
                        yujiX += (nx * fwd + lx * 0.82f) * (spd * 0.88f) * dt;
                        yujiZ += (nz * fwd + lz * 0.82f) * (spd * 0.88f) * dt;
                    }
                    ClampToArena(ref yujiX, ref yujiZ, 0.9f);

                    yujiAtkCd -= dt;
                    if (dist <= 4.0f && yujiAtkCd <= 0f)
                    {
                        yujiAtkCd = yujiPhase2 ? 1.15f : 1.45f;
                        yujiAnimT = 0.36f;
                        _yujiPunchCount++;
                        float punchDmg = yujiPhase2 ? 82f : 68f;
                        DamageSukunaFromR3(punchDmg, "虎杖·灵魂打击", true, YUJI_BLACK_FLASH_CHANCE);
                        if (_yujiPunchCount % 2 == 0)
                        {
                            divergentFistT = 0.45f;
                            divergentX = sukunaX; divergentZ = sukunaZ;
                            Emit("divergent_fist_prime", "", divergentX, 1.1f, divergentZ, 0f, 3.0f);
                        }
                    }

                    yujiBeamCd -= dt;
                    if (yujiBeamCd <= 0f && (!yujiPrimary || dist >= 7.5f || yujiPhase2))
                    {
                        yujiBeamTeleT = 0.65f;
                        float nx = dist > 0.05f ? dx / dist : 0f;
                        float nz = dist > 0.05f ? dz / dist : 1f;
                        yujiBeamTargetX = yujiX + nx * 24f;
                        yujiBeamTargetZ = yujiZ + nz * 24f;
                        EmitLine("yuji_beam_tele", yujiX, 1.35f, yujiZ, yujiBeamTargetX, 1.35f, yujiBeamTargetZ, 0.65f);
                        Emit("sfx", "blip", yujiX, 1.3f, yujiZ, 1.2f, 0f);
                    }
                }
            }

            // --- HIROMI HIGURUMA AI ---
            if (higurumaAlive)
            {
                higuAnimT = Math.Max(0f, higuAnimT - dt);
                float dx = sukunaX - higuX, dz = sukunaZ - higuZ;
                float dist = GameMath.Hypot(dx, dz);
                if (dist > 0.05f) higuYaw = (float)Math.Atan2(dx, dz);

                if (higuSwordTeleT > 0f)
                {
                    higuSwordTeleT -= dt;
                    if (higuSwordTeleT <= 0f)
                    {
                        higuSwordTeleT = 0f;
                        higuAtkCd = 2.8f;
                        higuAnimT = 0.45f;
                        float tx = higuSwordTargetX, tz = higuSwordTargetZ;
                        ClampToArena(ref tx, ref tz, 1.0f);
                        higuX = tx; higuZ = tz;
                        EmitLine("exec_sword_slash", higuSwordStartX, 1.35f, higuSwordStartZ, higuX, 1.35f, higuZ, 0f);
                        Emit("sfx", "jjk_world_slash", higuX, 1.2f, higuZ, 1.15f, 0f);
                        if (GameMath.Hypot(sukunaX - higuX, sukunaZ - higuZ) <= 4.2f)
                        {
                            float execDmg = sukunaMaxHp * EXEC_SWORD_MAXHP_PCT; // Exact 80% MaxHP!
                            Emit("exec_sword_hit", "处刑人之剑！-80%生命上限", sukunaX, 1.6f, sukunaZ, execDmg, 0f);
                            DamageSukunaFromR3(execDmg, "处刑人之剑", false, 0f);
                        }
                    }
                }
                else
                {
                    float spd = higuExecSwordActive ? 10.6f : 8.8f;
                    if (!yujiPrimary || !yujiAlive)
                    {
                        if (dist > 3.6f)
                        {
                            higuX += (dx / dist) * spd * dt;
                            higuZ += (dz / dist) * spd * dt;
                        }
                    }
                    else if (dist > 0.1f)
                    {
                        float nx = dx / dist, nz = dz / dist;
                        float lx = -nz * _higuStrafeDir, lz = nx * _higuStrafeDir;
                        float fwd = dist < 9.0f ? -0.50f : (dist > 13.0f ? 0.50f : 0f);
                        higuX += (nx * fwd + lx * 0.85f) * (spd * 0.9f) * dt;
                        higuZ += (nz * fwd + lz * 0.85f) * (spd * 0.9f) * dt;
                    }
                    ClampToArena(ref higuX, ref higuZ, 0.9f);

                    higuAtkCd -= dt;
                    if (higuAtkCd <= 0f)
                    {
                        if (higuExecSwordActive && dist <= 15f)
                        {
                            higuSwordTeleT = 0.60f;
                            higuSwordStartX = higuX; higuSwordStartZ = higuZ;
                            float nx = dist > 0.05f ? dx / dist : 0f;
                            float nz = dist > 0.05f ? dz / dist : 1f;
                            float lunge = Math.Min(13.5f, dist + 1.8f);
                            higuSwordTargetX = higuX + nx * lunge;
                            higuSwordTargetZ = higuZ + nz * lunge;
                            EmitLine("exec_sword_tele", higuX, 1.35f, higuZ, higuSwordTargetX, 1.35f, higuSwordTargetZ, 0.60f);
                            Emit("sfx", "blip", higuX, 1.4f, higuZ, 1.4f, 0f);
                        }
                        else if (!higuExecSwordActive && dist <= 5.6f)
                        {
                            higuAtkCd = 2.0f;
                            higuAnimT = 0.45f;
                            higuGavelSlamT = 0.55f;
                            Emit("gavel_slam", "法槌重砸", higuX, 0.3f, higuZ, higuYaw, 5.6f);
                            Emit("sfx", "heavyhit", higuX, 0.4f, higuZ, 0.88f, 0f);
                            DamageSukunaFromR3(85f, "审判法槌", false, 0f);
                        }
                        else if (!higuExecSwordActive && dist <= 9.5f)
                        {
                            higuAtkCd = 2.2f;
                            higuAnimT = 0.38f;
                            Emit("gavel_slam", "法槌横扫", sukunaX, 0.4f, sukunaZ, higuYaw, 3.6f);
                            Emit("sfx", "heavyhit", sukunaX, 0.8f, sukunaZ, 1.05f, 0f);
                            DamageSukunaFromR3(65f, "法槌横扫", false, 0f);
                        }
                    }
                }
            }

            // Soft separation so bodies never overlap awkwardly
            if (yujiAlive) SeparateBodies(ref sukunaX, ref sukunaZ, ref yujiX, ref yujiZ, 1.65f);
            if (higurumaAlive) SeparateBodies(ref sukunaX, ref sukunaZ, ref higuX, ref higuZ, 1.65f);
            if (yujiAlive && higurumaAlive) SeparateBodies(ref yujiX, ref yujiZ, ref higuX, ref higuZ, 2.1f);
        }

        private void UpdateYutaAndYuji(float dt)
        {
            // Trigger Yuta's 「真赝相爱」 Domain Expansion once!
            if (yutaAlive && !yutaDomainDone && (phaseT >= 3.8f || yutaHp <= YUTA_MAX_HP * 0.90f))
            {
                yutaDomainDone = true;
                yutaDomainOpen = true;
                jacobCd = 6.5f;
                SetSubtitle("「领域展开 · 真赝相爱」—— 必中术式设定为「雅各布天梯」！（按 [X] 开启弥虚葛笼）", 4.6f, 1f);
                Emit("yuta_domain_open", "真赝相爱", 0f, 0f, 0f, 0f, ARENA_RADIUS);
                Emit("sfx", "jjk_domain", 0f, 1.5f, 0f, 0.96f, 0f);
                flashWhite = Math.Max(flashWhite, 0.55f);
                shake = Math.Max(shake, 0.85f);
            }

            // Sure-hit Angel's Technique: 「雅各布天梯」 (Jacob's Ladder)
            if (yutaDomainOpen && yutaAlive && yutaDomainSuppressT <= 0f)
            {
                if (jacobChargeT > 0f)
                {
                    jacobChargeT -= dt;
                    if (jacobChargeT <= 0f)
                    {
                        jacobChargeT = 0f;
                        jacobCd = JACOB_LADDER_CD;
                        if (hwbActive && hwbDurability > 0f)
                        {
                            Emit("jacob_blocked", "弥虚葛笼完美抵御「雅各布天梯」！", sukunaX, sukunaY + 1.8f, sukunaZ, 0f, 0f);
                            Emit("sfx", "block", sukunaX, sukunaY + 1.5f, sukunaZ, 1.25f, 0f);
                        }
                        else
                        {
                            float jDmg = sukunaMaxHp * JACOB_LADDER_HP_PCT;
                            sukunaOutput = Math.Max(OUTPUT_MIN, sukunaOutput - JACOB_LADDER_OUTPUT_DROP);
                            outputRecoverDelayT = 6.0f;
                            yutaStunSukunaT = Math.Max(yutaStunSukunaT, 1.2f);
                            flashWhite = Math.Max(flashWhite, 0.85f);
                            shake = Math.Max(shake, 1.55f);
                            SetSubtitle("「雅各布天梯」命中！-30%生命上限，咒力出力骤降！", 2.8f, 0f);
                            Emit("jacob_ladder_hit", "雅各布天梯！-" + (int)jDmg, sukunaX, sukunaY + 1.8f, sukunaZ, jDmg, 0f);
                            Emit("sfx", "explode", sukunaX, sukunaY + 1.5f, sukunaZ, 0.96f, 0f);
                            DamageSukunaFromR4(jDmg, "雅各布天梯", false, false, 0f, true);
                            if (phase != ShinjukuPhase.YutaYujiBattle) return;
                        }
                    }
                }
                else
                {
                    jacobCd -= dt;
                    if (jacobCd <= 0f)
                    {
                        jacobChargeT = JACOB_LADDER_CHARGE;
                        SetSubtitle("警告！「雅各布天梯」必中蓄力中！立即按 [X] 开启「弥虚葛笼」！", 3.2f, 0f);
                        Emit("jacob_ladder_charge", "雅各布天梯蓄力", sukunaX, sukunaY + 0.5f, sukunaZ, JACOB_LADDER_CHARGE, 0f);
                        Emit("sfx", "jjk_domain", sukunaX, sukunaY + 2f, sukunaZ, 1.28f, 0f);
                    }
                }
            }

            // 3-beat staggered aggression so Yuta / Yuji / Rika pressure cleanly without unfair dogpile
            _r4CoopT += dt;
            int beat = (int)(_r4CoopT / 4.2f) % 3;
            bool yujiPrimary = !yutaAlive || beat == 0;
            bool yutaPrimary = yutaAlive && (beat == 1 || !yujiAlive);

            // Delayed Yuji Divergent Fist second impact
            if (divergentFistT > 0f)
            {
                divergentFistT -= dt;
                if (divergentFistT <= 0f)
                {
                    divergentFistT = 0f;
                    Emit("divergent_fist_boom", "迳庭拳·二段", divergentX, 1.2f, divergentZ, 55f, 3.4f);
                    Emit("sfx", "heavyhit", divergentX, 1.0f, divergentZ, 1.15f, 0f);
                    if (GameMath.Hypot(sukunaX - divergentX, sukunaZ - divergentZ) <= 3.4f)
                        DamageSukunaFromR4(55f, "迳庭拳·二段", true, false, 0f, false);
                }
            }

            // Ch. 251 Yuji Blood Burst (赤血操控·爆血)
            if (bloodBurstT > 0f)
            {
                bloodBurstT -= dt;
                if (bloodBurstT <= 0f)
                {
                    bloodBurstT = 0f;
                    Emit("yuji_blood_burst_boom", "赤血操控·爆血", bloodBurstX, 1.2f, bloodBurstZ, 90f, 3.8f);
                    Emit("sfx", "explode", bloodBurstX, 1.0f, bloodBurstZ, 0.85f, 0f);
                    if (GameMath.Hypot(sukunaX - bloodBurstX, sukunaZ - bloodBurstZ) <= 3.8f)
                        DamageSukunaFromR4(90f, "赤血操控·爆血", false, false, 0f, false);
                }
            }

            // Yuta Cursed Speech delayed freeze check
            if (yutaSpeechTeleT > 0f)
            {
                yutaSpeechTeleT -= dt;
                if (yutaSpeechTeleT <= 0f)
                {
                    yutaSpeechTeleT = 0f;
                    Emit("yuta_cursed_speech_hit", "咒言 · 别动！", yutaSpeechX, 1.3f, yutaSpeechZ, 0f, 5.5f);
                    Emit("sfx", "heavyhit", yutaSpeechX, 1.2f, yutaSpeechZ, 1.2f, 0f);
                    if (sukunaInvulnT <= 0f && GameMath.Hypot(sukunaX - yutaSpeechX, sukunaZ - yutaSpeechZ) <= 5.5f)
                    {
                        yutaStunSukunaT = Math.Max(yutaStunSukunaT, 1.6f);
                        DamageSukunaFromR4(60f, "咒言·别动", false, false, 0f, false);
                    }
                }
            }

            // Yuta Dhruv Shikigami Trajectory delayed ring burst
            if (yutaShikigamiRingT > 0f)
            {
                yutaShikigamiRingT -= dt;
                if (yutaShikigamiRingT <= 0f)
                {
                    yutaShikigamiRingT = 0f;
                    Emit("yuta_shikigami_boom", "杜鲁夫式神轨迹", yutaShikigamiX, 1.2f, yutaShikigamiZ, 88f, 4.4f);
                    Emit("sfx", "jjk_slash", yutaShikigamiX, 1.1f, yutaShikigamiZ, 0.92f, 0f);
                    if (GameMath.Hypot(sukunaX - yutaShikigamiX, sukunaZ - yutaShikigamiZ) <= 4.4f)
                        DamageSukunaFromR4(88f, "式神轨迹斩", false, false, 0f, false);
                }
            }

            // --- YUJI ITADORI AI (Round 4) ---
            if (yujiAlive)
            {
                yujiAnimT = Math.Max(0f, yujiAnimT - dt);
                float dx = sukunaX - yujiX, dz = sukunaZ - yujiZ;
                float dist = GameMath.Hypot(dx, dz);
                if (dist > 0.05f) yujiYaw = (float)Math.Atan2(dx, dz);

                if (yujiBeamTeleT > 0f)
                {
                    yujiBeamTeleT -= dt;
                    if (yujiBeamTeleT <= 0f)
                    {
                        yujiBeamTeleT = 0f;
                        yujiBeamCd = 5.2f;
                        float dBeam = DistPointToSegment(sukunaX, sukunaZ, yujiX, yujiZ, yujiBeamTargetX, yujiBeamTargetZ);
                        EmitLine("yuji_piercing_blood", yujiX, 1.35f, yujiZ, yujiBeamTargetX, 1.35f, yujiBeamTargetZ, 115f);
                        Emit("sfx", "jjk_slash", yujiX, 1.35f, yujiZ, 0.85f, 0f);
                        if (dBeam <= 1.35f) DamageSukunaFromR4(115f, "赤血操控·穿血", false, false, 0f, false);
                    }
                }
                else
                {
                    float spd = 12.0f;
                    if (yujiPrimary)
                    {
                        if (dist > 3.2f) { yujiX += (dx / dist) * spd * dt; yujiZ += (dz / dist) * spd * dt; }
                    }
                    else if (dist > 0.1f)
                    {
                        float nx = dx / dist, nz = dz / dist;
                        float lx = -nz * _yujiStrafeDir, lz = nx * _yujiStrafeDir;
                        float fwd = dist < 8.0f ? -0.50f : (dist > 12.0f ? 0.55f : 0f);
                        yujiX += (nx * fwd + lx * 0.84f) * (spd * 0.88f) * dt;
                        yujiZ += (nz * fwd + lz * 0.84f) * (spd * 0.88f) * dt;
                    }
                    ClampToArena(ref yujiX, ref yujiZ, 0.9f);

                    yujiAtkCd -= dt;
                    if (dist <= 4.0f && yujiAtkCd <= 0f)
                    {
                        yujiAtkCd = 1.25f;
                        yujiAnimT = 0.36f;
                        _yujiPunchCount++;
                        DamageSukunaFromR4(78f, "虎杖·灵魂打击", true, false, YUJI_BLACK_FLASH_CHANCE, false);
                        if (_yujiPunchCount % 2 == 0)
                        {
                            divergentFistT = 0.45f;
                            divergentX = sukunaX; divergentZ = sukunaZ;
                            Emit("divergent_fist_prime", "", divergentX, 1.1f, divergentZ, 0f, 3.0f);
                        }
                    }

                    yujiBeamCd -= dt;
                    if (yujiBeamCd <= 0f && (!yujiPrimary || dist >= 7.5f))
                    {
                        yujiBeamTeleT = 0.65f;
                        float nx = dist > 0.05f ? dx / dist : 0f;
                        float nz = dist > 0.05f ? dz / dist : 1f;
                        yujiBeamTargetX = yujiX + nx * 24f;
                        yujiBeamTargetZ = yujiZ + nz * 24f;
                        EmitLine("yuji_beam_tele", yujiX, 1.35f, yujiZ, yujiBeamTargetX, 1.35f, yujiBeamTargetZ, 0.65f);
                        Emit("sfx", "blip", yujiX, 1.3f, yujiZ, 1.2f, 0f);
                    }

                    bloodBurstCd -= dt;
                    if (bloodBurstCd <= 0f && dist <= 13.5f)
                    {
                        bloodBurstCd = 6.8f;
                        bloodBurstT = 0.60f;
                        bloodBurstX = sukunaX; bloodBurstZ = sukunaZ;
                        Emit("yuji_blood_burst_tele", "赤血操控·爆血", bloodBurstX, 0.3f, bloodBurstZ, 0.60f, 3.8f);
                        Emit("sfx", "blip", bloodBurstX, 0.8f, bloodBurstZ, 1.3f, 0f);
                    }
                }
            }

            // --- YUTA OKKOTSU AI ---
            if (yutaAlive)
            {
                yutaAnimT = Math.Max(0f, yutaAnimT - dt);
                float dx = sukunaX - yutaX, dz = sukunaZ - yutaZ;
                float dist = GameMath.Hypot(dx, dz);
                if (dist > 0.05f) yutaYaw = (float)Math.Atan2(dx, dz);

                if (yutaBeamTeleT > 0f)
                {
                    yutaBeamTeleT -= dt;
                    if (yutaBeamTeleT <= 0f)
                    {
                        yutaBeamTeleT = 0f;
                        yutaBeamCd = 9.0f;
                        float dBeam = DistPointToSegment(sukunaX, sukunaZ, yutaX, yutaZ, yutaBeamTargetX, yutaBeamTargetZ);
                        EmitLine("yuta_love_beam", yutaX, 1.45f, yutaZ, yutaBeamTargetX, 1.45f, yutaBeamTargetZ, 145f);
                        Emit("sfx", "jjk_purple", yutaX, 1.4f, yutaZ, 1.05f, 0f);
                        if (dBeam <= 1.8f) DamageSukunaFromR4(145f, "纯爱炮", false, false, 0f, false);
                    }
                }
                else
                {
                    float spd = 11.4f;
                    if (yutaPrimary)
                    {
                        if (dist > 3.5f) { yutaX += (dx / dist) * spd * dt; yutaZ += (dz / dist) * spd * dt; }
                    }
                    else if (dist > 0.1f)
                    {
                        float nx = dx / dist, nz = dz / dist;
                        float lx = -nz * _yutaStrafeDir, lz = nx * _yutaStrafeDir;
                        float fwd = dist < 9.0f ? -0.50f : (dist > 13.5f ? 0.55f : 0f);
                        yutaX += (nx * fwd + lx * 0.85f) * (spd * 0.90f) * dt;
                        yutaZ += (nz * fwd + lz * 0.85f) * (spd * 0.90f) * dt;
                    }
                    ClampToArena(ref yutaX, ref yutaZ, 0.9f);

                    yutaAtkCd -= dt;
                    if (dist <= 4.1f && yutaAtkCd <= 0f)
                    {
                        yutaAtkCd = 1.45f;
                        yutaAnimT = 0.36f;
                        Emit("yuta_katana_slash", "", sukunaX, 1.3f, sukunaZ, yutaYaw, 0f);
                        Emit("sfx", "jjk_slash", yutaX, 1.3f, yutaZ, 0.95f, 0f);
                        DamageSukunaFromR4(78f, "乙骨·太刀斩", false, false, 0f, false);
                    }

                    yutaMimicCd -= dt;
                    if (yutaMimicCd <= 0f && dist <= 16.5f)
                    {
                        yutaMimicCd = 4.5f;
                        yutaAnimT = 0.42f;
                        int m = yutaMimicCycle % 4;
                        yutaMimicCycle++;
                        if (m == 0)
                        {
                            yutaLastMimicName = "宇守罗弹·薄冰斩";
                            Emit("yuta_thin_ice", yutaLastMimicName, sukunaX, 1.25f, sukunaZ, yutaYaw, 4.5f);
                            Emit("sfx", "heavyhit", sukunaX, 1.2f, sukunaZ, 1.0f, 0f);
                            if (dist <= 11.0f)
                            {
                                DamageSukunaFromR4(92f, yutaLastMimicName, false, false, 0f, false);
                                if (dist > 0.1f && sukunaInvulnT <= 0f)
                                {
                                    sukunaX += (dx / dist) * 2.4f;
                                    sukunaZ += (dz / dist) * 2.4f;
                                    ClampToArena(ref sukunaX, ref sukunaZ, 0.7f);
                                }
                            }
                        }
                        else if (m == 1)
                        {
                            yutaLastMimicName = "咒言·别动";
                            yutaSpeechTeleT = 0.55f;
                            yutaSpeechX = sukunaX; yutaSpeechZ = sukunaZ;
                            Emit("yuta_cursed_speech_tele", "「别 动！」", yutaSpeechX, 0.4f, yutaSpeechZ, 0.55f, 5.5f);
                            Emit("sfx", "blip", yutaX, 1.4f, yutaZ, 1.38f, 0f);
                        }
                        else if (m == 2)
                        {
                            yutaLastMimicName = "模倣·宿傩之解";
                            SetSubtitle("「连我的术式也被模仿了吗……小鬼！」", 2.2f, 4f);
                            Emit("yuta_mimic_dismantle", yutaLastMimicName, sukunaX, 1.35f, sukunaZ, yutaYaw, 0f);
                            Emit("sfx", "jjk_slash", sukunaX, 1.35f, sukunaZ, 1.05f, 0f);
                            DamageSukunaFromR4(105f, yutaLastMimicName, false, false, 0f, false);
                        }
                        else
                        {
                            yutaLastMimicName = "杜鲁夫式神轨迹";
                            yutaShikigamiRingT = 0.70f;
                            yutaShikigamiX = sukunaX; yutaShikigamiZ = sukunaZ;
                            Emit("yuta_shikigami_tele", yutaLastMimicName, yutaShikigamiX, 0.3f, yutaShikigamiZ, 0.70f, 4.4f);
                            Emit("sfx", "magic", yutaShikigamiX, 1.2f, yutaShikigamiZ, 1.1f, 0f);
                        }
                    }

                    yutaBeamCd -= dt;
                    if (yutaBeamCd <= 0f && (!yutaPrimary || dist >= 8.5f))
                    {
                        yutaBeamTeleT = 0.65f;
                        float nx = dist > 0.05f ? dx / dist : 0f;
                        float nz = dist > 0.05f ? dz / dist : 1f;
                        yutaBeamTargetX = yutaX + nx * 26f;
                        yutaBeamTargetZ = yutaZ + nz * 26f;
                        EmitLine("yuta_beam_tele", yutaX, 1.45f, yutaZ, yutaBeamTargetX, 1.45f, yutaBeamTargetZ, 0.65f);
                        Emit("sfx", "magic", yutaX, 1.4f, yutaZ, 1.25f, 0f);
                    }
                }
            }

            // --- RIKA ORIMOTO AI ---
            if (rikaActive && yutaAlive)
            {
                rikaAnimT = Math.Max(0f, rikaAnimT - dt);
                _rikaOrbitA += dt * 1.15f;
                float rTargetX = beat == 2 ? sukunaX : (yutaX + (float)Math.Cos(_rikaOrbitA) * 4.4f);
                float rTargetZ = beat == 2 ? sukunaZ : (yutaZ + (float)Math.Sin(_rikaOrbitA) * 4.4f);
                float rdx = rTargetX - rikaX, rdz = rTargetZ - rikaZ;
                float rdist = GameMath.Hypot(rdx, rdz);
                float rSpd = beat == 2 ? 12.6f : 9.6f;
                if (rdist > 2.4f)
                {
                    rikaX += (rdx / rdist) * rSpd * dt;
                    rikaZ += (rdz / rdist) * rSpd * dt;
                    ClampToArena(ref rikaX, ref rikaZ, 1.2f);
                }
                rikaYaw = (float)Math.Atan2(sukunaX - rikaX, sukunaZ - rikaZ);
                float sDist = GameMath.Hypot(sukunaX - rikaX, sukunaZ - rikaZ);

                if (rikaGrabTeleT > 0f)
                {
                    rikaGrabTeleT -= dt;
                    if (rikaGrabTeleT <= 0f)
                    {
                        rikaGrabTeleT = 0f;
                        rikaGrabCd = 7.8f;
                        rikaAnimT = 0.50f;
                        Emit("rika_grab_hit", "里香·双臂擒抱", rikaGrabX, 1.2f, rikaGrabZ, 0f, 3.8f);
                        Emit("sfx", "heavyhit", rikaGrabX, 1.2f, rikaGrabZ, 0.85f, 0f);
                        if (GameMath.Hypot(sukunaX - rikaGrabX, sukunaZ - rikaGrabZ) <= 3.8f)
                        {
                            if (sukunaInvulnT <= 0f) sukunaGrabbedT = Math.Max(sukunaGrabbedT, 1.4f);
                            DamageSukunaFromR4(70f, "里香·擒抱", false, true, 0f, false);
                        }
                    }
                }
                else
                {
                    rikaSlamCd -= dt;
                    if (rikaSlamCd <= 0f && sDist <= 5.5f)
                    {
                        rikaSlamCd = 3.6f;
                        rikaAnimT = 0.45f;
                        Emit("rika_slam", "里香·重爪砸地", rikaX, 0.3f, rikaZ, rikaYaw, 5.5f);
                        Emit("sfx", "heavyhit", rikaX, 0.6f, rikaZ, 0.92f, 0f);
                        DamageSukunaFromR4(95f, "里香·重爪砸地", false, false, 0f, false);
                    }

                    rikaGrabCd -= dt;
                    if (rikaGrabCd <= 0f && sDist <= 9.0f)
                    {
                        rikaGrabTeleT = 0.65f;
                        rikaGrabX = sukunaX; rikaGrabZ = sukunaZ;
                        Emit("rika_grab_tele", "里香擒抱预警！[Shift] 闪避", rikaGrabX, 0.25f, rikaGrabZ, 0.65f, 3.8f);
                        Emit("sfx", "blip", rikaGrabX, 0.9f, rikaGrabZ, 1.35f, 0f);
                    }
                }
            }

            if (yujiAlive) SeparateBodies(ref sukunaX, ref sukunaZ, ref yujiX, ref yujiZ, 1.65f);
            if (yutaAlive) SeparateBodies(ref sukunaX, ref sukunaZ, ref yutaX, ref yutaZ, 1.65f);
            if (yujiAlive && yutaAlive) SeparateBodies(ref yujiX, ref yujiZ, ref yutaX, ref yutaZ, 2.2f);
            if (rikaActive && yutaAlive) SeparateBodies(ref yutaX, ref yutaZ, ref rikaX, ref rikaZ, 2.5f);
        }

        public void DamageSukunaFromR4(float amount, string source, bool isYujiMelee, bool isRikaGrab, float customBfChance, bool ignoreInvuln)
        {
            if (phase != ShinjukuPhase.YutaYujiBattle || amount <= 0f) return;
            if (!ignoreInvuln && sukunaInvulnT > 0f) return;

            if (hwbActive && (isYujiMelee || isRikaGrab))
            {
                float drain = isRikaGrab ? 65f : 35f;
                hwbDurability = Math.Max(0f, hwbDurability - drain);
                Emit("hwb_hit", "弥虚葛笼耐久 -" + (int)drain, sukunaX, sukunaY + 2.2f, sukunaZ, hwbDurability, 0f);
                if (hwbDurability <= 0f)
                {
                    hwbActive = false;
                    hwbT = 0f;
                    SetSubtitle("「弥虚葛笼」耐久归零，结界碎裂！！", 2.4f, 4f);
                    Emit("hwb_shatter", "弥虚葛笼碎裂！", sukunaX, sukunaY + 1.5f, sukunaZ, 0f, 0f);
                    Emit("sfx", "explode", sukunaX, sukunaY + 1.5f, sukunaZ, 0.72f, 0f);
                }
            }

            if (isYujiMelee)
            {
                sukunaOutput = Math.Max(OUTPUT_MIN, sukunaOutput - OUTPUT_DROP_PER_HIT);
                outputRecoverDelayT = 6.0f;
                Emit("output_drop", "咒力出力 " + (int)Math.Round(sukunaOutput * 100f) + "%", sukunaX, sukunaY + 2.3f, sukunaZ, sukunaOutput, 0f);
            }

            float ch = blackFlashChanceOverride >= 0f ? blackFlashChanceOverride : customBfChance;
            if (customBfChance > 0f && ch > 0f && _rng.NextDouble() < ch)
            {
                amount *= 2.0f;
                yujiHp = Math.Min(R4_YUJI_MAX_HP, yujiHp + R4_YUJI_MAX_HP * 0.12f);
                flashRed = Math.Max(flashRed, 0.80f);
                shake = Math.Max(shake, 1.35f);
                SetSubtitle("虎杖悠仁「黑 闪」！！", 1.8f, 4f);
                Emit("black_flash", "虎杖·黑闪", sukunaX, sukunaY + 1.5f, sukunaZ, amount, 0f);
                Emit("sfx", "jjk_black_flash", sukunaX, sukunaY + 1.5f, sukunaZ, 0.92f, 0f);
                source = "黑闪·" + source;
            }

            sukunaHp = Math.Max(0f, sukunaHp - amount);
            sukunaHitFlashT = 0.18f;
            flashRed = Math.Max(flashRed, 0.42f);
            shake = Math.Max(shake, source == "雅各布天梯" ? 1.55f : 0.48f);
            Emit("sukuna_dmg", source, sukunaX, sukunaY + 2.0f, sukunaZ, amount, 0f);
            Emit("sfx", "hurt", sukunaX, sukunaY, sukunaZ, 0.95f, 0f);
            if (sukunaHp <= 0f)
            {
                phase = ShinjukuPhase.Defeat;
                phaseT = 0f;
                Emit("defeat", "宿傩败于「真赝相爱」围剿之下……", sukunaX, sukunaY, sukunaZ, 0f, 0f);
            }
        }

        public void DamageSukunaFromR3(float amount, string source, bool isYujiMelee, float customBfChance)
        {
            if (phase != ShinjukuPhase.YujiHigurumaBattle || amount <= 0f) return;
            if (sukunaInvulnT > 0f) return;

            if (isYujiMelee)
            {
                sukunaOutput = Math.Max(OUTPUT_MIN, sukunaOutput - OUTPUT_DROP_PER_HIT);
                outputRecoverDelayT = 6.0f;
                Emit("output_drop", "咒力出力 " + (int)Math.Round(sukunaOutput * 100f) + "%", sukunaX, sukunaY + 2.3f, sukunaZ, sukunaOutput, 0f);
            }

            float ch = blackFlashChanceOverride >= 0f ? blackFlashChanceOverride : customBfChance;
            if (customBfChance > 0f && ch > 0f && _rng.NextDouble() < ch)
            {
                amount *= 2.0f;
                yujiHp = Math.Min(YUJI_MAX_HP, yujiHp + YUJI_MAX_HP * 0.12f);
                flashRed = Math.Max(flashRed, 0.80f);
                shake = Math.Max(shake, 1.35f);
                SetSubtitle("虎杖悠仁「黑 闪」！！", 1.8f, 4f);
                Emit("black_flash", "虎杖·黑闪", sukunaX, sukunaY + 1.5f, sukunaZ, amount, 0f);
                Emit("sfx", "jjk_black_flash", sukunaX, sukunaY + 1.5f, sukunaZ, 0.92f, 0f);
                source = "黑闪·" + source;
            }

            sukunaHp = Math.Max(0f, sukunaHp - amount);
            sukunaHitFlashT = 0.18f;
            flashRed = Math.Max(flashRed, 0.42f);
            shake = Math.Max(shake, source == "处刑人之剑" ? 1.55f : 0.48f);
            Emit("sukuna_dmg", source, sukunaX, sukunaY + 2.0f, sukunaZ, amount, 0f);
            Emit("sfx", "hurt", sukunaX, sukunaY, sukunaZ, 0.95f, 0f);
            if (sukunaHp <= 0f)
            {
                phase = ShinjukuPhase.Defeat;
                phaseT = 0f;
                Emit("defeat", "宿傩败于虎杖悠仁与日车宽见之手……", sukunaX, sukunaY, sukunaZ, 0f, 0f);
            }
        }

    }
}
