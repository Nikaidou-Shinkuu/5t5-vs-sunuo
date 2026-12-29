// Pure C# 5.0 Marvel Crossover Easter Egg (Round 13):
// Fat Spider-Man vs Ultimate 250,000 HP Boss Sukuna (all inherited skills).
// STRICT C# 5.0: no $"" interpolation, no ?., no expression-bodied members.
using System;
using System.Collections.Generic;

namespace WarGod.Core
{
    public class MarvelRaccoon
    {
        public int id;
        public float x, z;
        public float vx, vz;
        public float yaw;
        public float life;
        public float dmg;
        public bool hitDone;
    }

    public class MarvelWebShot
    {
        public int id;
        public float x, y, z;
        public float vx, vz;
        public float life;
        public float dmg;
        public float webDur;
        public bool fromSummon;
    }

    public partial class ShinjukuEngine
    {
        // Exact Marvel crossover balance constants
        public const float MARVEL_SUKUNA_MAX_HP = GOJO_MAX_HP * 10f; // 250,000 HP (10x Gojo!)
        public const float MARVEL_SUKUNA_FINISHER_PCT = 0.05f;       // 12,500 HP triggers finisher
        public const float SPIDEY_MAX_HP = 2000f;
        public const float SPIDEY_MOVE_SPEED = 9.2f;
        public const float SPIDEY_DASH_SPEED = 31.0f;
        public const float SPIDEY_DASH_DURATION = 0.28f;
        public const float SPIDEY_DASH_CD = 0.60f;

        public const float SAUSAGE_CD = 0.24f;
        public const float SAUSAGE_RANGE = 5.4f;
        public const float SAUSAGE_DMG = 680f;
        public const int SAUSAGE_WEB_EVERY = 10;
        public const float SAUSAGE_BONUS_WEB_DMG = 1500f;
        public const float SAUSAGE_BONUS_WEB_DUR = 3.0f;

        public const float SPIDEY_WEB_CD = 1.2f;
        public const float SPIDEY_WEB_DMG = 380f;
        public const float SPIDEY_WEB_SLOW_DUR = 3.5f;

        public const float ZAKOU_CD = 8.5f;
        public const int ZAKOU_COUNT = 6;
        public const float ZAKOU_DMG_EACH = 1250f;
        public const float ZAKOU_SPEED = 19.5f;

        public const float ANTMAN_CD = 14.0f;
        public const float ANTMAN_DUR = 5.0f;
        public const float ANTMAN_TICK_INTERVAL = 0.5f;
        public const float ANTMAN_TICK_DMG = 720f;
        public const float ANTMAN_POP_DMG = 3800f;
        public const float ANTMAN_APPEAR_VISUAL_DUR = 1.4f;

        public const float MJ_CD = 16.0f;
        public const float MJ_DUR = 5.0f;
        public const float MJ_HEAL_PCT = 0.50f;
        public const float MJ_ATK_INTERVAL = 0.55f;
        public const float MJ_ATK_DMG = 620f;

        public const float MARVEL_ULT_CD = 35.0f;
        public const float MARVEL_ULT_DUR = 10.0f;
        public const float MARVEL_POISON_DUR = 30.0f;
        public const float MARVEL_POISON_TICK_INTERVAL = 0.1f;
        public const float MARVEL_POISON_TICK_DMG = 50f;
        public const float MARVEL_SUMMON_WEB_DMG = 900f;
        public const string MARVEL_SHRINE_SEAL_REASON = "宿傩无法吃完67餐厅的所有食物，受到了惩罚";

        // Phase & cutscene state
        public bool marvelActive;
        public bool r12IfTriggeredMarvel;
        public float marvelCutsceneT;
        public int marvelCutsceneStage;
        public float marvelFinisherT;
        public int marvelFinisherStage;

        // Player: Fat Spider-Man / Clown Form
        public float spideyX, spideyY, spideyZ, spideyVx, spideyVz, spideyYaw;
        public float spideyHp = SPIDEY_MAX_HP, spideyMaxHp = SPIDEY_MAX_HP, spideyHpLag = SPIDEY_MAX_HP;
        public float spideyInvulnT, spideyDashT, spideyDashDirX, spideyDashDirZ;
        public float spideyHitFlashT, spideyAtkAnimT;
        public bool spideyClownForm;
        public int spideySausageCount;

        // Player skill cooldowns
        public float cdSausage, cdSpideyWeb, cdZakou, cdAntMan, cdMj, cdMarvelUlt, cdSpideyDash;

        // Ultimate Domain ("流逝凄惨庭" / 67 Restaurant) & status effects
        public bool marvelDomainActive;
        public float marvelUltT;
        public bool marvelPoopFaceActive;
        public float marvelPoisonT;
        public float marvelPoisonAcc;

        public bool dogGuardAlive;
        public float dogGuardX, dogGuardZ, dogGuardYaw, dogGuardAngle, dogGuardAtkCd;
        public bool narratorAlive;
        public float narratorX, narratorZ, narratorYaw, narratorAngle, narratorAtkCd;

        public bool mjSpideyAlive;
        public float mjSpideyT, mjSpideyX, mjSpideyZ, mjSpideyYaw, mjSpideyAtkCd, mjSpideyAnimT;

        public float marvelAntManT, marvelAntManAcc, marvelAntManAppearT;
        public float marvelSukunaWebT;

        public readonly List<MarvelRaccoon> marvelRaccoons = new List<MarvelRaccoon>();
        public readonly List<MarvelWebShot> marvelWebShots = new List<MarvelWebShot>();
        private int _marvelEntityId;

        // Boss: Ultimate Sukuna (250,000 HP, all inherited skills!)
        public float bossSukunaX, bossSukunaY, bossSukunaZ, bossSukunaYaw;
        public float bossSukunaHp = MARVEL_SUKUNA_MAX_HP, bossSukunaMaxHp = MARVEL_SUKUNA_MAX_HP, bossSukunaHpLag = MARVEL_SUKUNA_MAX_HP;
        public float bossSukunaHitFlashT, bossSukunaAtkAnimT;
        public bool bossSukunaShrineActive;
        public float bossSukunaShrineT, bossSukunaShrineCd, bossSukunaShrineTickAcc;
        public bool bossSukunaShrinePermDisabled;
        public string bossSukunaShrineSealReason = "";
        public float bossSukunaDismantleCd, bossSukunaCleaveCd, bossSukunaFugaCd, bossSukunaFugaChargeT;
        public float bossSukunaRctCd, bossSukunaWorldSlashCd, bossSukunaWorldSlashChantT, bossSukunaTenShadowsCd;
        public bool bossSukunaSludgeForm;
        public bool bossMahoAlive, bossAgitoAlive;
        public float bossMahoX, bossMahoZ, bossMahoYaw, bossMahoHp, bossMahoT, bossMahoAtkCd;
        public float bossAgitoX, bossAgitoZ, bossAgitoYaw, bossAgitoHp, bossAgitoT, bossAgitoAtkCd;
        private float _bossStrafeDir = 1f;
        private float _bossStrafeT = 2.4f;
        private float _marvelWarnCd;
        private float _bossWorldSlashWarnDone;
        private float _bossFugaWarnDone;
        private float _bossPoisonEmitAcc;
        private float _bossPoisonDmgAcc;

        public bool IsMarvelPhase()
        {
            return phase == ShinjukuPhase.MarvelPhoneCutscene
                || phase == ShinjukuPhase.MarvelBattle
                || phase == ShinjukuPhase.MarvelFinisherOutro;
        }

        private void ResetMarvelFields()
        {
            marvelActive = false;
            r12IfTriggeredMarvel = false;
            marvelCutsceneT = 0f;
            marvelCutsceneStage = 0;
            marvelFinisherT = 0f;
            marvelFinisherStage = 0;

            spideyX = 0f; spideyY = 0f; spideyZ = 12f;
            spideyVx = 0f; spideyVz = 0f; spideyYaw = (float)Math.PI;
            spideyHp = SPIDEY_MAX_HP; spideyMaxHp = SPIDEY_MAX_HP; spideyHpLag = SPIDEY_MAX_HP;
            spideyInvulnT = 0f; spideyDashT = 0f; spideyDashDirX = 0f; spideyDashDirZ = -1f;
            spideyHitFlashT = 0f; spideyAtkAnimT = 0f;
            spideyClownForm = false;
            spideySausageCount = 0;

            cdSausage = 0f; cdSpideyWeb = 0f; cdZakou = 0f; cdAntMan = 0f;
            cdMj = 0f; cdMarvelUlt = 0f; cdSpideyDash = 0f;

            marvelDomainActive = false;
            marvelUltT = 0f;
            marvelPoopFaceActive = false;
            marvelPoisonT = 0f;
            marvelPoisonAcc = 0f;
            _bossPoisonEmitAcc = 0f;
            _bossPoisonDmgAcc = 0f;

            dogGuardAlive = false; dogGuardX = 0f; dogGuardZ = 0f; dogGuardYaw = 0f; dogGuardAngle = 0f; dogGuardAtkCd = 0f;
            narratorAlive = false; narratorX = 0f; narratorZ = 0f; narratorYaw = 0f; narratorAngle = (float)Math.PI; narratorAtkCd = 0f;

            mjSpideyAlive = false; mjSpideyT = 0f; mjSpideyX = 0f; mjSpideyZ = 0f; mjSpideyYaw = 0f; mjSpideyAtkCd = 0f; mjSpideyAnimT = 0f;

            marvelAntManT = 0f; marvelAntManAcc = 0f; marvelAntManAppearT = 0f;
            marvelSukunaWebT = 0f;

            marvelRaccoons.Clear();
            marvelWebShots.Clear();

            bossSukunaX = 0f; bossSukunaY = 0f; bossSukunaZ = -10f; bossSukunaYaw = 0f;
            bossSukunaHp = MARVEL_SUKUNA_MAX_HP; bossSukunaMaxHp = MARVEL_SUKUNA_MAX_HP; bossSukunaHpLag = MARVEL_SUKUNA_MAX_HP;
            bossSukunaHitFlashT = 0f; bossSukunaAtkAnimT = 0f;
            bossSukunaShrineActive = false; bossSukunaShrineT = 0f; bossSukunaShrineCd = 9.0f; bossSukunaShrineTickAcc = 0f;
            bossSukunaShrinePermDisabled = false;
            bossSukunaShrineSealReason = "";
            bossSukunaDismantleCd = 1.6f; bossSukunaCleaveCd = 1.2f;
            bossSukunaFugaCd = 6.5f; bossSukunaFugaChargeT = 0f;
            bossSukunaRctCd = 18.0f;
            bossSukunaWorldSlashCd = 14.0f; bossSukunaWorldSlashChantT = 0f;
            bossSukunaTenShadowsCd = 11.0f;
            bossSukunaSludgeForm = false;
            bossMahoAlive = false; bossMahoHp = 0f; bossMahoT = 0f; bossMahoAtkCd = 0f;
            bossAgitoAlive = false; bossAgitoHp = 0f; bossAgitoT = 0f; bossAgitoAtkCd = 0f;
            _marvelWarnCd = 0f;
            _bossWorldSlashWarnDone = 0f;
            _bossFugaWarnDone = 0f;
        }

        public void StartMarvelPreview()
        {
            Reset();
            inRuins = true;
            BeginMarvelPhoneCutscene();
        }

        public void StartMarvelBattlePreview()
        {
            Reset();
            inRuins = true;
            EnterMarvelBattleNow();
        }

        public void BeginMarvelPhoneCutscene()
        {
            bool fromIf = (phase == ShinjukuPhase.IfEndingOutro);
            ClearPriorRoundFlags();
            ResetMarvelFields();
            r12IfTriggeredMarvel = fromIf;
            inRuins = true;
            marvelActive = true;
            lockOn = true;
            phase = ShinjukuPhase.MarvelPhoneCutscene;
            phaseT = 0f;
            marvelCutsceneT = 0f;
            marvelCutsceneStage = 0;
            flashWhite = 0.55f;
            SetSubtitle("与此同时，多元宇宙的另一端……胖蜘蛛侠正低头刷着手机……", 2.0f, 0f);
            Emit("marvel_phone_start", "隐藏彩蛋 · 漫威联动", 0f, 1.5f, 0f, 0f, 0f);
        }

        public void EnterMarvelBattleNow()
        {
            ClearPriorRoundFlags();
            ResetMarvelFields();
            inRuins = true;
            marvelActive = true;
            lockOn = true;
            phase = ShinjukuPhase.MarvelBattle;
            phaseT = 0f;
            spideyX = 0f; spideyY = 0f; spideyZ = 12f; spideyYaw = (float)Math.PI;
            bossSukunaX = 0f; bossSukunaY = 0f; bossSukunaZ = -10f; bossSukunaYaw = 0f;
            SetSubtitle("隐藏终战 · 胖蜘蛛侠 VS 终极两面宿傩（250,000 HP）！", 3.4f, 0f);
            Emit("marvel_battle_start", "胖蜘蛛侠参战！", 0f, 1.6f, 0f, 0f, 0f);
        }

        private void UpdateMarvelPhoneCutscene(float dt, ShinjukuInput input)
        {
            marvelCutsceneT += dt;
            if (input != null && input.skipCutscene && marvelCutsceneT >= 0.5f)
            {
                EnterMarvelBattleNow();
                return;
            }
            if (marvelCutsceneStage == 0 && marvelCutsceneT >= 1.6f)
            {
                marvelCutsceneStage = 1;
                SetSubtitle("📱 手机弹出消息：「我不行了，接下来靠你了」", 2.8f, 1f);
                Emit("marvel_phone_msg", "我不行了，接下来靠你了", 0f, 1.5f, 0f, 0f, 0f);
                Emit("sfx", "select", 0f, 1.5f, 0f, 1.0f, 0f);
            }
            else if (marvelCutsceneStage == 1 && marvelCutsceneT >= 4.4f)
            {
                marvelCutsceneStage = 2;
                flashWhite = 0.72f;
                shake = 0.65f;
                SetSubtitle("胖蜘蛛侠：「唉，刚吃饱就加班……新宿战场？交给我吧！」", 2.4f, 0f);
                Emit("marvel_phone_to_shinjuku", "切入新宿战场！", 0f, 1.5f, 0f, 0f, 0f);
                Emit("sfx", "formup", 0f, 1.5f, 0f, 0.95f, 0f);
            }
            if (marvelCutsceneT >= 6.8f)
            {
                EnterMarvelBattleNow();
            }
        }

        private void UpdateMarvelBattle(float dt, ShinjukuInput input, float camYaw)
        {
            // Smooth HP lag bars
            if (spideyHpLag > spideyHp) spideyHpLag = Math.Max(spideyHp, spideyHpLag - SPIDEY_MAX_HP * 0.45f * dt);
            else spideyHpLag = spideyHp;
            if (bossSukunaHpLag > bossSukunaHp) bossSukunaHpLag = Math.Max(bossSukunaHp, bossSukunaHpLag - MARVEL_SUKUNA_MAX_HP * 0.25f * dt);
            else bossSukunaHpLag = bossSukunaHp;

            // Tick cooldowns & status timers
            cdSausage = Math.Max(0f, cdSausage - dt);
            cdSpideyWeb = Math.Max(0f, cdSpideyWeb - dt);
            cdZakou = Math.Max(0f, cdZakou - dt);
            cdAntMan = Math.Max(0f, cdAntMan - dt);
            cdMj = Math.Max(0f, cdMj - dt);
            cdMarvelUlt = Math.Max(0f, cdMarvelUlt - dt);
            cdSpideyDash = Math.Max(0f, cdSpideyDash - dt);
            spideyInvulnT = Math.Max(0f, spideyInvulnT - dt);
            spideyHitFlashT = Math.Max(0f, spideyHitFlashT - dt);
            spideyAtkAnimT = Math.Max(0f, spideyAtkAnimT - dt);
            bossSukunaHitFlashT = Math.Max(0f, bossSukunaHitFlashT - dt);
            bossSukunaAtkAnimT = Math.Max(0f, bossSukunaAtkAnimT - dt);
            _marvelWarnCd = Math.Max(0f, _marvelWarnCd - dt);
            if (mjSpideyAnimT > 0f) mjSpideyAnimT = Math.Max(0f, mjSpideyAnimT - dt);
            if (marvelSukunaWebT > 0f) marvelSukunaWebT = Math.Max(0f, marvelSukunaWebT - dt);
            if (marvelAntManAppearT > 0f)
            {
                marvelAntManAppearT = Math.Max(0f, marvelAntManAppearT - dt);
                if (marvelAntManAppearT <= 0f)
                    Emit("marvel_antman_vanish", "蚁人消失了！", bossSukunaX, 1.5f, bossSukunaZ, 0f, 0f);
            }

            if (input.lockOn)
            {
                lockOn = !lockOn;
                Emit("sfx", "lock_on", spideyX, spideyY, spideyZ, lockOn ? 1.1f : 0.85f, 0f);
            }

            // Player movement & Shift dash
            float moveX = 0f, moveZ = 0f;
            float fwdX = -(float)Math.Sin(camYaw), fwdZ = -(float)Math.Cos(camYaw);
            float rightX = -(float)Math.Cos(camYaw), rightZ = (float)Math.Sin(camYaw);
            if (input.up) { moveX += fwdX; moveZ += fwdZ; }
            if (input.down) { moveX -= fwdX; moveZ -= fwdZ; }
            if (input.right) { moveX += rightX; moveZ += rightZ; }
            if (input.left) { moveX -= rightX; moveZ -= rightZ; }
            float mLen = GameMath.Hypot(moveX, moveZ);
            if (mLen > 0.001f) { moveX /= mLen; moveZ /= mLen; }

            if (input.dash && cdSpideyDash <= 0f)
            {
                cdSpideyDash = SPIDEY_DASH_CD;
                spideyDashT = SPIDEY_DASH_DURATION;
                spideyInvulnT = Math.Max(spideyInvulnT, 0.34f);
                if (mLen > 0.001f) { spideyDashDirX = moveX; spideyDashDirZ = moveZ; }
                else { spideyDashDirX = fwdX; spideyDashDirZ = fwdZ; }
                Emit("sfx", "dash", spideyX, spideyY, spideyZ, 0.9f, 0f);
            }

            if (spideyDashT > 0f)
            {
                spideyDashT -= dt;
                spideyVx = spideyDashDirX * SPIDEY_DASH_SPEED;
                spideyVz = spideyDashDirZ * SPIDEY_DASH_SPEED;
            }
            else
            {
                spideyVx = moveX * SPIDEY_MOVE_SPEED;
                spideyVz = moveZ * SPIDEY_MOVE_SPEED;
            }
            spideyX += spideyVx * dt;
            spideyZ += spideyVz * dt;
            ClampToArena(ref spideyX, ref spideyZ, 0.95f);

            float dxToBoss = bossSukunaX - spideyX, dzToBoss = bossSukunaZ - spideyZ;
            if (lockOn && GameMath.Hypot(dxToBoss, dzToBoss) > 0.1f)
                spideyYaw = (float)Math.Atan2(dxToBoss, dzToBoss);
            else if (mLen > 0.001f)
                spideyYaw = (float)Math.Atan2(moveX, moveZ);

            // Player Skills:
            // [LMB] 红肠 (every 10 swings fires white spider-web attaching 3s!)
            if (input.dismantle && cdSausage <= 0f)
            {
                CastSpideySausage();
                if (phase != ShinjukuPhase.MarvelBattle) return;
            }
            // [RMB] 蜘蛛丝
            if (input.cleave && cdSpideyWeb <= 0f)
            {
                CastSpideyWeb();
            }
            // [E] 砸口 (summon white-sock raccoons)
            if (input.fuga && cdZakou <= 0f)
            {
                CastZakouRaccoons();
            }
            // [C] 蚁人去哪里了 (5s root + DoT, then Ant-Man pops out & vanishes)
            if (input.tenShadows && cdAntMan <= 0f)
            {
                CastAntMan();
            }
            // [F] MJ！ (summon Spider-Man ally 5s + heal 50% HP continuously)
            if (input.rct && cdMj <= 0f)
            {
                CastMjSummon();
            }
            // [Q] 大招「流逝凄惨庭」(requires <= 50% HP, clashes & removes Sukuna Shrine!)
            if (input.domain)
            {
                TryCastMarvelUlt();
            }

            // Update Active Ultimate Domain ("流逝凄惨庭" / 67 Restaurant)
            if (marvelDomainActive)
            {
                marvelUltT -= dt;
                // Keep Sukuna wrapped in web while Dog Guard & Narrator orbit and shoot
                UpdateMarvelUltSummons(dt);
                if (phase != ShinjukuPhase.MarvelBattle) return;
                if (marvelUltT <= 0f)
                {
                    EndMarvelUltAndSealShrine();
                }
            }

            // 30s Poison from Poop-Yellow Face Splatter (ticks every 0.1s for exact 50 dmg, persists after 10s domain!)
            if (marvelPoisonT > 0f)
            {
                marvelPoisonT = Math.Max(0f, marvelPoisonT - dt);
                marvelPoisonAcc += dt;
                while (marvelPoisonAcc >= MARVEL_POISON_TICK_INTERVAL)
                {
                    marvelPoisonAcc -= MARVEL_POISON_TICK_INTERVAL;
                    _bossPoisonDmgAcc += MARVEL_POISON_TICK_DMG;
                    DamageBossSukuna(MARVEL_POISON_TICK_DMG, "屎黄剧毒", true);
                    if (phase != ShinjukuPhase.MarvelBattle) return;
                }
                _bossPoisonEmitAcc += dt;
                if (_bossPoisonEmitAcc >= 0.5f && _bossPoisonDmgAcc > 0f)
                {
                    Emit("marvel_boss_dmg", "中毒", bossSukunaX, bossSukunaY + 2.5f, bossSukunaZ, _bossPoisonDmgAcc, 0f);
                    _bossPoisonEmitAcc = 0f;
                    _bossPoisonDmgAcc = 0f;
                }
            }

            // Ant-Man 5s root & continuous damage -> pop-out reveal
            if (marvelAntManT > 0f)
            {
                marvelAntManT -= dt;
                marvelAntManAcc += dt;
                while (marvelAntManAcc >= ANTMAN_TICK_INTERVAL)
                {
                    marvelAntManAcc -= ANTMAN_TICK_INTERVAL;
                    DamageBossSukuna(ANTMAN_TICK_DMG, "蚁人内部打击", false);
                    if (phase != ShinjukuPhase.MarvelBattle) return;
                }
                if (marvelAntManT <= 0f)
                {
                    marvelAntManT = 0f;
                    marvelAntManAppearT = ANTMAN_APPEAR_VISUAL_DUR;
                    DamageBossSukuna(ANTMAN_POP_DMG, "蚁人现身！", false);
                    Emit("marvel_antman_appear", "蚁人从宿傩身上钻出来了！", bossSukunaX, 1.8f, bossSukunaZ, ANTMAN_POP_DMG, 0f);
                    Emit("sfx", "heavyhit", bossSukunaX, 1.5f, bossSukunaZ, 1.0f, 0f);
                    if (phase != ShinjukuPhase.MarvelBattle) return;
                }
            }

            // MJ Spider-Man ally (5s duration, continuous 50% Max HP heal)
            if (mjSpideyAlive)
            {
                mjSpideyT -= dt;
                float healStep = spideyMaxHp * (MJ_HEAL_PCT / MJ_DUR) * dt;
                spideyHp = Math.Min(spideyMaxHp, spideyHp + healStep);

                float mdx = bossSukunaX - mjSpideyX, mdz = bossSukunaZ - mjSpideyZ;
                float mDist = GameMath.Hypot(mdx, mdz);
                if (mDist > 0.05f) mjSpideyYaw = (float)Math.Atan2(mdx, mdz);
                if (mDist > 2.3f)
                {
                    mjSpideyX += (mdx / mDist) * 14.5f * dt;
                    mjSpideyZ += (mdz / mDist) * 14.5f * dt;
                    ClampToArena(ref mjSpideyX, ref mjSpideyZ, 0.9f);
                }
                mjSpideyAtkCd -= dt;
                if (mDist <= 3.6f && mjSpideyAtkCd <= 0f)
                {
                    mjSpideyAtkCd = MJ_ATK_INTERVAL;
                    mjSpideyAnimT = 0.25f;
                    DamageBossSukuna(MJ_ATK_DMG, "MJ蜘蛛侠连击", false);
                    if (phase != ShinjukuPhase.MarvelBattle) return;
                }
                if (mjSpideyT <= 0f)
                {
                    mjSpideyAlive = false;
                    mjSpideyT = 0f;
                    Emit("feedback", "MJ！助阵结束！", spideyX, 1.8f, spideyZ, 0f, 0f);
                }
            }

            // Update projectiles & raccoons
            UpdateMarvelRaccoons(dt);
            if (phase != ShinjukuPhase.MarvelBattle) return;
            UpdateMarvelWebShots(dt);
            if (phase != ShinjukuPhase.MarvelBattle) return;

            // Update Boss Ultimate Sukuna AI + Boss Ten Shadows + Boss projectiles
            UpdateBossSukunaAI(dt);
            if (phase != ShinjukuPhase.MarvelBattle) return;
            UpdateBossTenShadows(dt);
            if (phase != ShinjukuPhase.MarvelBattle) return;
            UpdateBossSlashesForMarvel(dt);
            SeparateBodies(ref spideyX, ref spideyZ, ref bossSukunaX, ref bossSukunaZ, 1.85f);
        }

        private void CastSpideySausage()
        {
            cdSausage = SAUSAGE_CD;
            spideyAtkAnimT = 0.28f;
            spideySausageCount++;
            Emit("marvel_sausage_swing", "红肠", spideyX, 1.3f, spideyZ, spideyYaw, SAUSAGE_RANGE);
            Emit("sfx", "slash", spideyX, 1.2f, spideyZ, 0.95f, 0f);

            float dist = GameMath.Hypot(bossSukunaX - spideyX, bossSukunaZ - spideyZ);
            if (dist <= SAUSAGE_RANGE)
            {
                DamageBossSukuna(SAUSAGE_DMG, "红肠重击", false);
                shake = Math.Max(shake, 0.28f);
            }
            if (bossMahoAlive && GameMath.Hypot(bossMahoX - spideyX, bossMahoZ - spideyZ) <= SAUSAGE_RANGE)
            {
                bossMahoHp -= SAUSAGE_DMG * 1.6f;
                if (bossMahoHp <= 0f) { bossMahoAlive = false; Emit("feedback", "魔虚罗被红肠抽散！", bossMahoX, 1.6f, bossMahoZ, 0f, 0f); }
            }
            if (bossAgitoAlive && GameMath.Hypot(bossAgitoX - spideyX, bossAgitoZ - spideyZ) <= SAUSAGE_RANGE)
            {
                bossAgitoHp -= SAUSAGE_DMG * 1.6f;
                if (bossAgitoHp <= 0f) { bossAgitoAlive = false; Emit("feedback", "颚吐被红肠抽散！", bossAgitoX, 1.6f, bossAgitoZ, 0f, 0f); }
            }

            // Every 10 attacks, fire a white spider-web beam attaching to Boss Sukuna for 3 seconds!
            if (spideySausageCount % SAUSAGE_WEB_EVERY == 0)
            {
                SpawnMarvelWebShot(spideyX, 1.4f, spideyZ, bossSukunaX, bossSukunaZ, SAUSAGE_BONUS_WEB_DMG, SAUSAGE_BONUS_WEB_DUR, false);
                Emit("marvel_sausage_10_web", "红肠10连！发射蜘蛛丝附着3秒！", spideyX, 2.0f, spideyZ, SAUSAGE_BONUS_WEB_DUR, 0f);
                Emit("sfx", "formup", spideyX, 1.4f, spideyZ, 1.15f, 0f);
            }
        }

        private void CastSpideyWeb()
        {
            cdSpideyWeb = SPIDEY_WEB_CD;
            spideyAtkAnimT = 0.22f;
            SpawnMarvelWebShot(spideyX, 1.35f, spideyZ, bossSukunaX, bossSukunaZ, SPIDEY_WEB_DMG, SPIDEY_WEB_SLOW_DUR, false);
            Emit("marvel_web_shoot", "蜘蛛丝", spideyX, 1.35f, spideyZ, 0f, 0f);
            Emit("sfx", "slash", spideyX, 1.3f, spideyZ, 1.3f, 0f);
        }

        private void SpawnMarvelWebShot(float sx, float sy, float sz, float tx, float tz, float dmg, float webDur, bool fromSummon)
        {
            float dx = tx - sx, dz = tz - sz;
            float d = GameMath.Hypot(dx, dz);
            float nx = d > 0.05f ? dx / d : 0f;
            float nz = d > 0.05f ? dz / d : -1f;
            MarvelWebShot ws = new MarvelWebShot();
            ws.id = ++_marvelEntityId;
            ws.x = sx + nx * 0.9f;
            ws.y = sy;
            ws.z = sz + nz * 0.9f;
            ws.vx = nx * 36.0f;
            ws.vz = nz * 36.0f;
            ws.life = 1.6f;
            ws.dmg = dmg;
            ws.webDur = webDur;
            ws.fromSummon = fromSummon;
            marvelWebShots.Add(ws);
        }

        private void CastZakouRaccoons()
        {
            cdZakou = ZAKOU_CD;
            spideyAtkAnimT = 0.30f;
            float dx = bossSukunaX - spideyX, dz = bossSukunaZ - spideyZ;
            float baseYaw = (float)Math.Atan2(dx, dz);
            float rx = (float)Math.Cos(baseYaw), rz = -(float)Math.Sin(baseYaw);
            for (int i = 0; i < ZAKOU_COUNT; i++)
            {
                float spread = (i - (ZAKOU_COUNT - 1) * 0.5f) * 1.15f;
                MarvelRaccoon rc = new MarvelRaccoon();
                rc.id = ++_marvelEntityId;
                rc.x = spideyX + rx * spread;
                rc.z = spideyZ + rz * spread;
                float tdx = bossSukunaX - rc.x, tdz = bossSukunaZ - rc.z;
                float td = Math.Max(0.1f, GameMath.Hypot(tdx, tdz));
                rc.vx = (tdx / td) * ZAKOU_SPEED;
                rc.vz = (tdz / td) * ZAKOU_SPEED;
                rc.yaw = (float)Math.Atan2(rc.vx, rc.vz);
                rc.life = 3.2f;
                rc.dmg = ZAKOU_DMG_EACH;
                rc.hitDone = false;
                marvelRaccoons.Add(rc);
            }
            Emit("marvel_zakou_cast", "砸口！白袜浣熊军团出击！", spideyX, 1.8f, spideyZ, ZAKOU_COUNT, 0f);
            Emit("sfx", "select", spideyX, 1.2f, spideyZ, 1.2f, 0f);
        }

        private void CastAntMan()
        {
            cdAntMan = ANTMAN_CD;
            marvelAntManT = ANTMAN_DUR;
            marvelAntManAcc = 0f;
            bossSukunaFugaChargeT = 0f;
            bossSukunaWorldSlashChantT = 0f;
            Emit("marvel_antman_start", "蚁人去哪里了？宿傩定身5秒并持续受伤！", bossSukunaX, 2.0f, bossSukunaZ, ANTMAN_DUR, 0f);
            Emit("sfx", "dark", bossSukunaX, 1.4f, bossSukunaZ, 0.9f, 0f);
        }

        private void CastMjSummon()
        {
            cdMj = MJ_CD;
            mjSpideyAlive = true;
            mjSpideyT = MJ_DUR;
            mjSpideyX = spideyX + 2.1f;
            mjSpideyZ = spideyZ + 0.6f;
            ClampToArena(ref mjSpideyX, ref mjSpideyZ, 0.9f);
            mjSpideyAtkCd = 0.25f;
            Emit("marvel_mj_summon", "MJ！蜘蛛侠助阵5秒，持续回复50%血量！", mjSpideyX, 1.8f, mjSpideyZ, MJ_DUR, 0f);
            Emit("sfx", "heal", spideyX, 1.4f, spideyZ, 1.0f, 0f);
        }

        public void TryCastMarvelUlt()
        {
            if (phase != ShinjukuPhase.MarvelBattle) return;
            if (cdMarvelUlt > 0f)
            {
                if (_marvelWarnCd <= 0f)
                {
                    _marvelWarnCd = 1.0f;
                    Emit("feedback", "「流逝凄惨庭」冷却中！", spideyX, 1.8f, spideyZ, 0f, 0f);
                }
                return;
            }
            if (spideyHp > spideyMaxHp * 0.50f)
            {
                if (_marvelWarnCd <= 0f)
                {
                    _marvelWarnCd = 1.2f;
                    Emit("feedback", "需半血及以下（≤50% HP）才可开启大招「流逝凄惨庭」！", spideyX, 1.8f, spideyZ, 0f, 0f);
                }
                return;
            }

            cdMarvelUlt = MARVEL_ULT_CD;
            marvelUltT = MARVEL_ULT_DUR;
            marvelDomainActive = true;
            spideyClownForm = true;
            marvelPoopFaceActive = true;
            marvelPoisonT = MARVEL_POISON_DUR;
            marvelPoisonAcc = 0f;
            _bossPoisonEmitAcc = 0f;
            _bossPoisonDmgAcc = 0f;

            // Domain clash cancels Boss Sukuna's Malevolent Shrine immediately!
            if (bossSukunaShrineActive)
            {
                bossSukunaShrineActive = false;
                bossSukunaShrineT = 0f;
                Emit("marvel_domain_clash", "「流逝凄惨庭」与伏魔御厨子对冲，消除宿傩领域！", bossSukunaX, 3.0f, bossSukunaZ, 0f, 18f);
            }

            dogGuardAlive = true;
            dogGuardAngle = 0f;
            dogGuardAtkCd = 0.45f;
            narratorAlive = true;
            narratorAngle = (float)Math.PI;
            narratorAtkCd = 0.65f;
            marvelSukunaWebT = Math.Max(marvelSukunaWebT, 2.0f);

            flashWhite = 0.72f;
            shake = 1.2f;
            SetSubtitle("领域展开 · 「流逝凄惨庭」！67 餐厅降临 · 小丑形态 · 汪汪警卫 & 讲解师出击！", 4.0f, 0f);
            Emit("marvel_ult_open", "流逝凄惨庭", bossSukunaX, 1.5f, bossSukunaZ, MARVEL_ULT_DUR, 28f);
            Emit("sfx", "jjk_domain", spideyX, 1.6f, spideyZ, 1.15f, 0f);
        }

        private void UpdateMarvelUltSummons(float dt)
        {
            float r = 4.6f;
            if (dogGuardAlive)
            {
                dogGuardAngle += 1.65f * dt;
                dogGuardX = bossSukunaX + (float)Math.Cos(dogGuardAngle) * r;
                dogGuardZ = bossSukunaZ + (float)Math.Sin(dogGuardAngle) * r;
                ClampToArena(ref dogGuardX, ref dogGuardZ, 0.9f);
                dogGuardYaw = (float)Math.Atan2(bossSukunaX - dogGuardX, bossSukunaZ - dogGuardZ);
                dogGuardAtkCd -= dt;
                if (dogGuardAtkCd <= 0f)
                {
                    dogGuardAtkCd = 1.0f;
                    marvelSukunaWebT = Math.Max(marvelSukunaWebT, 1.8f);
                    EmitLine("marvel_summon_web", dogGuardX, 1.45f, dogGuardZ, bossSukunaX, 1.65f, bossSukunaZ, 0f);
                    DamageBossSukuna(MARVEL_SUMMON_WEB_DMG, "汪汪警卫·蛛丝", false);
                    if (phase != ShinjukuPhase.MarvelBattle) return;
                }
            }
            if (narratorAlive)
            {
                narratorAngle += 1.65f * dt;
                narratorX = bossSukunaX + (float)Math.Cos(narratorAngle) * r;
                narratorZ = bossSukunaZ + (float)Math.Sin(narratorAngle) * r;
                ClampToArena(ref narratorX, ref narratorZ, 0.9f);
                narratorYaw = (float)Math.Atan2(bossSukunaX - narratorX, bossSukunaZ - narratorZ);
                narratorAtkCd -= dt;
                if (narratorAtkCd <= 0f)
                {
                    narratorAtkCd = 1.0f;
                    marvelSukunaWebT = Math.Max(marvelSukunaWebT, 1.8f);
                    EmitLine("marvel_summon_web", narratorX, 1.45f, narratorZ, bossSukunaX, 1.65f, bossSukunaZ, 1f);
                    DamageBossSukuna(MARVEL_SUMMON_WEB_DMG, "讲解师·蛛丝", false);
                    if (phase != ShinjukuPhase.MarvelBattle) return;
                }
            }
        }

        private void EndMarvelUltAndSealShrine()
        {
            marvelDomainActive = false;
            marvelUltT = 0f;
            spideyClownForm = false;
            dogGuardAlive = false;
            narratorAlive = false;
            marvelPoopFaceActive = false;
            marvelSukunaWebT = 0f;

            // Permanent seal on Sukuna's Malevolent Shrine (Black Flash cannot restore!)
            bossSukunaShrinePermDisabled = true;
            bossSukunaShrineActive = false;
            bossSukunaShrineT = 0f;
            bossSukunaShrineSealReason = MARVEL_SHRINE_SEAL_REASON;

            SetSubtitle("「流逝凄惨庭」结束！御厨子永久失效（黑闪无法恢复）— 原因：" + MARVEL_SHRINE_SEAL_REASON, 4.8f, 2f);
            Emit("marvel_ult_end", MARVEL_SHRINE_SEAL_REASON, bossSukunaX, 2.4f, bossSukunaZ, 0f, 0f);
            Emit("sfx", "formup", spideyX, 1.4f, spideyZ, 0.85f, 0f);
        }

        private void UpdateMarvelRaccoons(float dt)
        {
            for (int i = marvelRaccoons.Count - 1; i >= 0; i--)
            {
                MarvelRaccoon rc = marvelRaccoons[i];
                rc.life -= dt;
                // Gentle homing so charging raccoons reliably connect
                float dx = bossSukunaX - rc.x, dz = bossSukunaZ - rc.z;
                float d = GameMath.Hypot(dx, dz);
                if (d > 0.1f)
                {
                    rc.vx = (dx / d) * ZAKOU_SPEED;
                    rc.vz = (dz / d) * ZAKOU_SPEED;
                    rc.yaw = (float)Math.Atan2(rc.vx, rc.vz);
                }
                rc.x += rc.vx * dt;
                rc.z += rc.vz * dt;
                if (!rc.hitDone && d <= 2.35f)
                {
                    rc.hitDone = true;
                    rc.life = 0f;
                    Emit("marvel_zakou_hit", "砸口！", rc.x, 1.3f, rc.z, rc.dmg, 0f);
                    Emit("sfx", "heavyhit", rc.x, 1.0f, rc.z, 0.65f, 0f);
                    DamageBossSukuna(rc.dmg, "砸口！", false);
                    if (phase != ShinjukuPhase.MarvelBattle) return;
                }
                if (rc.life <= 0f)
                {
                    marvelRaccoons.RemoveAt(i);
                }
            }
        }

        private void UpdateMarvelWebShots(float dt)
        {
            for (int i = marvelWebShots.Count - 1; i >= 0; i--)
            {
                MarvelWebShot ws = marvelWebShots[i];
                ws.life -= dt;
                float dx = bossSukunaX - ws.x, dz = bossSukunaZ - ws.z;
                float d = GameMath.Hypot(dx, dz);
                if (d > 0.1f)
                {
                    ws.vx = (dx / d) * 36.0f;
                    ws.vz = (dz / d) * 36.0f;
                }
                ws.x += ws.vx * dt;
                ws.z += ws.vz * dt;
                if (d <= 2.0f)
                {
                    marvelSukunaWebT = Math.Max(marvelSukunaWebT, ws.webDur);
                    Emit("marvel_web_hit", "蛛丝附着！", bossSukunaX, 1.5f, bossSukunaZ, ws.webDur, 0f);
                    DamageBossSukuna(ws.dmg, "蜘蛛丝", false);
                    marvelWebShots.RemoveAt(i);
                    if (phase != ShinjukuPhase.MarvelBattle) return;
                    continue;
                }
                if (ws.life <= 0f) marvelWebShots.RemoveAt(i);
            }
        }

        public void DamageBossSukuna(float amount, string source, bool isPoisonTick)
        {
            if (phase != ShinjukuPhase.MarvelBattle || amount <= 0f) return;
            bossSukunaHp = Math.Max(0f, bossSukunaHp - amount);
            if (!isPoisonTick)
            {
                bossSukunaHitFlashT = 0.14f;
                Emit("marvel_boss_dmg", source, bossSukunaX, bossSukunaY + 2.3f, bossSukunaZ, amount, 0f);
            }
            if (bossSukunaHp <= bossSukunaMaxHp * MARVEL_SUKUNA_FINISHER_PCT)
            {
                TriggerMarvelFinisherOutro();
            }
        }

        private void DamageSpidey(float amount, string source)
        {
            if (phase != ShinjukuPhase.MarvelBattle || amount <= 0f || spideyInvulnT > 0f) return;
            spideyHp = Math.Max(0f, spideyHp - amount);
            spideyHitFlashT = 0.18f;
            flashRed = Math.Max(flashRed, 0.36f);
            shake = Math.Max(shake, 0.45f);
            Emit("spidey_dmg", source, spideyX, spideyY + 1.9f, spideyZ, amount, 0f);
            Emit("sfx", "hurt", spideyX, spideyY, spideyZ, 0.9f, 0f);
            if (spideyHp <= 0f)
            {
                phase = ShinjukuPhase.Defeat;
                phaseT = 0f;
                Emit("defeat", "胖蜘蛛侠倒在了新宿战场……", spideyX, 0f, spideyZ, 0f, 0f);
            }
        }

        private void UpdateBossSukunaAI(float dt)
        {
            float dx = spideyX - bossSukunaX, dz = spideyZ - bossSukunaZ;
            float dist = GameMath.Hypot(dx, dz);
            if (dist > 0.05f) bossSukunaYaw = (float)Math.Atan2(dx, dz);

            // Rooted during Ant-Man 5s skill
            if (marvelAntManT > 0f) return;

            float slowMult = marvelSukunaWebT > 0f ? 0.42f : 1.0f;

            // Active Malevolent Shrine tick (only possible if not permanently disabled by 67 Restaurant!)
            if (bossSukunaShrineActive)
            {
                if (bossSukunaShrinePermDisabled)
                {
                    bossSukunaShrineActive = false;
                }
                else
                {
                    bossSukunaShrineT -= dt;
                    bossSukunaShrineTickAcc += dt;
                    if (bossSukunaShrineTickAcc >= 0.45f)
                    {
                        bossSukunaShrineTickAcc -= 0.45f;
                        DamageSpidey(72f, "伏魔御厨子");
                        Emit("shrine_slash", "", spideyX, 1.3f, spideyZ, 0f, 3.0f);
                    }
                    if (bossSukunaShrineT <= 0f)
                    {
                        bossSukunaShrineActive = false;
                        bossSukunaShrineCd = 18.0f;
                        Emit("shrine_close", "", 0f, 0f, 0f, 0f, 0f);
                    }
                    return;
                }
            }

            // World Slash 2.0s chant telegraph
            if (bossSukunaWorldSlashChantT > 0f)
            {
                bossSukunaWorldSlashChantT -= dt;
                if (bossSukunaWorldSlashChantT <= 0f)
                {
                    bossSukunaAtkAnimT = 0.45f;
                    float wdx = spideyX - bossSukunaX, wdz = spideyZ - bossSukunaZ;
                    float wd = Math.Max(0.1f, GameMath.Hypot(wdx, wdz));
                    SpawnBossSlash(bossSukunaX, bossSukunaZ, wdx / wd, wdz / wd, 34.0f, 220f, "boss_world_slash");
                    Emit("sfx", "jjk_world_slash", bossSukunaX, 1.5f, bossSukunaZ, 1.0f, 0f);
                    bossSukunaWorldSlashCd = 16.0f;
                    _bossWorldSlashWarnDone = 0f;
                }
                return;
            }

            // Fuga 1.4s telegraph fire blast
            if (bossSukunaFugaChargeT > 0f)
            {
                bossSukunaFugaChargeT -= dt;
                if (bossSukunaFugaChargeT <= 0f)
                {
                    bossSukunaAtkAnimT = 0.4f;
                    float fdx = spideyX - bossSukunaX, fdz = spideyZ - bossSukunaZ;
                    float fd = Math.Max(0.1f, GameMath.Hypot(fdx, fdz));
                    SpawnBossSlash(bossSukunaX, bossSukunaZ, fdx / fd, fdz / fd, 28.0f, 180f, "boss_fuga");
                    Emit("sfx", "changsha_fire", bossSukunaX, 1.4f, bossSukunaZ, 1.0f, 0f);
                    bossSukunaFugaCd = 11.0f;
                    _bossFugaWarnDone = 0f;
                }
                return;
            }

            // Movement & strafing
            _bossStrafeT -= dt;
            if (_bossStrafeT <= 0f) { _bossStrafeDir = -_bossStrafeDir; _bossStrafeT = 2.2f; }
            float spd = (dist > 6.5f ? 8.6f : 5.2f) * slowMult;
            if (dist > 3.2f)
            {
                bossSukunaX += (dx / dist) * spd * dt;
                bossSukunaZ += (dz / dist) * spd * dt;
            }
            else
            {
                float sx = -dz / Math.Max(0.1f, dist), sz = dx / Math.Max(0.1f, dist);
                bossSukunaX += sx * _bossStrafeDir * spd * 0.65f * dt;
                bossSukunaZ += sz * _bossStrafeDir * spd * 0.65f * dt;
            }
            ClampToArena(ref bossSukunaX, ref bossSukunaZ, 1.0f);

            // Cooldowns & ALL inherited Sukuna skills
            bossSukunaDismantleCd -= dt * slowMult;
            bossSukunaCleaveCd -= dt * slowMult;
            bossSukunaFugaCd -= dt * slowMult;
            bossSukunaShrineCd -= dt;
            bossSukunaRctCd -= dt;
            bossSukunaWorldSlashCd -= dt;
            bossSukunaTenShadowsCd -= dt;

            // Malevolent Shrine (ONLY when not permanently sealed by 67 Restaurant!)
            if (!bossSukunaShrinePermDisabled && bossSukunaShrineCd <= 0f)
            {
                bossSukunaShrineActive = true;
                bossSukunaShrineT = 8.0f;
                bossSukunaShrineTickAcc = 0f;
                Emit("shrine_open", "宿傩展开「伏魔御厨子」！半血可开 [Q] 流逝凄惨庭对冲！", bossSukunaX, 0f, bossSukunaZ, 8f, 26f);
                Emit("sfx", "jjk_domain", bossSukunaX, 1.6f, bossSukunaZ, 1.1f, 0f);
                return;
            }

            // World Slash
            if (bossSukunaWorldSlashCd <= 0f && dist > 4.5f)
            {
                bossSukunaWorldSlashChantT = 2.0f;
                if (_bossWorldSlashWarnDone <= 0f)
                {
                    _bossWorldSlashWarnDone = 1f;
                    Emit("feedback", "⚠ 宿傩正在吟唱「世界斩」！准备 [Shift] 闪避或 [C] 蚁人打断！", bossSukunaX, 2.2f, bossSukunaZ, 0f, 0f);
                }
                return;
            }

            // Fuga fire arrow
            if (bossSukunaFugaCd <= 0f && dist > 4.0f)
            {
                bossSukunaFugaChargeT = 1.4f;
                if (_bossFugaWarnDone <= 0f)
                {
                    _bossFugaWarnDone = 1f;
                    Emit("feedback", "⚠ 宿傩蓄力「灶·开」！快闪避！", bossSukunaX, 2.2f, bossSukunaZ, 0f, 0f);
                }
                return;
            }

            // Ten Shadows summon (Mahoraga + Agito)
            if (bossSukunaTenShadowsCd <= 0f && !bossMahoAlive && !bossAgitoAlive)
            {
                bossSukunaTenShadowsCd = 24.0f;
                bossMahoAlive = true; bossMahoHp = 2200f; bossMahoT = 8.5f; bossMahoAtkCd = 1.2f;
                bossMahoX = bossSukunaX + 3.2f; bossMahoZ = bossSukunaZ + 1.5f;
                bossAgitoAlive = true; bossAgitoHp = 1800f; bossAgitoT = 8.5f; bossAgitoAtkCd = 1.6f;
                bossAgitoX = bossSukunaX - 3.2f; bossAgitoZ = bossSukunaZ + 1.5f;
                Emit("feedback", "宿傩召唤十种影法术（魔虚罗 & 颚吐）！", bossSukunaX, 2.0f, bossSukunaZ, 0f, 0f);
            }

            // RCT modest heal (never exceeds max HP)
            if (bossSukunaRctCd <= 0f && bossSukunaHp < bossSukunaMaxHp * 0.85f && bossSukunaHp > bossSukunaMaxHp * 0.12f)
            {
                bossSukunaRctCd = 22.0f;
                bossSukunaHp = Math.Min(bossSukunaMaxHp, bossSukunaHp + 6000f);
                Emit("feedback", "宿傩发动反转术式回复 6,000 生命！", bossSukunaX, 2.2f, bossSukunaZ, 6000f, 0f);
            }

            // Dismantle 3-slash volley
            if (bossSukunaDismantleCd <= 0f && dist > 3.2f)
            {
                bossSukunaDismantleCd = 2.6f;
                bossSukunaAtkAnimT = 0.25f;
                float baseAng = (float)Math.Atan2(dx, dz);
                for (int k = -1; k <= 1; k++)
                {
                    float a = baseAng + k * 0.18f;
                    SpawnBossSlash(bossSukunaX, bossSukunaZ, (float)Math.Sin(a), (float)Math.Cos(a), 26.0f, 75f, "boss_dismantle");
                }
                Emit("sfx", "slash", bossSukunaX, 1.4f, bossSukunaZ, 0.9f, 0f);
            }

            // Cleave melee + Black Flash (NOTE: even Black Flash CANNOT restore Shrine once permanently sealed!)
            if (bossSukunaCleaveCd <= 0f && dist <= 4.0f)
            {
                bossSukunaCleaveCd = 1.65f;
                bossSukunaAtkAnimT = 0.30f;
                bool isBf = (blackFlashChanceOverride >= 0f ? blackFlashChanceOverride : 0.18f) > (float)_rng.NextDouble();
                if (isBf)
                {
                    DamageSpidey(165f, "宿傩·黑闪");
                    Emit("black_flash", "宿傩·黑闪！", spideyX, 1.8f, spideyZ, 165f, 0f);
                    if (bossSukunaShrinePermDisabled)
                    {
                        Emit("marvel_boss_bf_blocked", "黑闪无法恢复御厨子！" + MARVEL_SHRINE_SEAL_REASON, bossSukunaX, 2.4f, bossSukunaZ, 0f, 0f);
                    }
                }
                else
                {
                    DamageSpidey(95f, "宿傩·捌");
                }
            }
        }

        private void SpawnBossSlash(float sx, float sz, float nx, float nz, float speed, float dmg, string type)
        {
            ShinjukuSlash sl = new ShinjukuSlash();
            sl.id = ++_marvelEntityId;
            sl.type = type;
            sl.x = sx + nx * 1.1f;
            sl.y = 1.2f;
            sl.z = sz + nz * 1.1f;
            sl.vx = nx * speed;
            sl.vz = nz * speed;
            sl.yaw = (float)Math.Atan2(nx, nz);
            sl.r = type == "boss_fuga" ? 2.4f : (type == "boss_world_slash" ? 2.2f : 1.1f);
            sl.dmg = dmg;
            sl.life = 1.8f;
            slashes.Add(sl);
        }

        private void UpdateBossTenShadows(float dt)
        {
            if (bossMahoAlive)
            {
                bossMahoT -= dt;
                float dx = spideyX - bossMahoX, dz = spideyZ - bossMahoZ;
                float d = GameMath.Hypot(dx, dz);
                if (d > 0.1f) bossMahoYaw = (float)Math.Atan2(dx, dz);
                if (d > 2.6f) { bossMahoX += (dx / d) * 7.8f * dt; bossMahoZ += (dz / d) * 7.8f * dt; ClampToArena(ref bossMahoX, ref bossMahoZ, 0.9f); }
                bossMahoAtkCd -= dt;
                if (d <= 3.1f && bossMahoAtkCd <= 0f) { bossMahoAtkCd = 1.5f; DamageSpidey(68f, "魔虚罗"); }
                if (bossMahoT <= 0f) bossMahoAlive = false;
            }
            if (bossAgitoAlive)
            {
                bossAgitoT -= dt;
                float dx = spideyX - bossAgitoX, dz = spideyZ - bossAgitoZ;
                float d = GameMath.Hypot(dx, dz);
                if (d > 0.1f) bossAgitoYaw = (float)Math.Atan2(dx, dz);
                if (d > 3.2f) { bossAgitoX += (dx / d) * 8.4f * dt; bossAgitoZ += (dz / d) * 8.4f * dt; ClampToArena(ref bossAgitoX, ref bossAgitoZ, 0.9f); }
                bossAgitoAtkCd -= dt;
                if (d <= 3.8f && bossAgitoAtkCd <= 0f) { bossAgitoAtkCd = 1.8f; DamageSpidey(52f, "颚吐"); }
                if (bossAgitoT <= 0f) bossAgitoAlive = false;
            }
        }

        private void UpdateBossSlashesForMarvel(float dt)
        {
            for (int i = slashes.Count - 1; i >= 0; i--)
            {
                ShinjukuSlash sl = slashes[i];
                sl.life -= dt;
                sl.x += sl.vx * dt;
                sl.z += sl.vz * dt;
                if (GameMath.Hypot(sl.x - spideyX, sl.z - spideyZ) <= sl.r + 0.85f)
                {
                    DamageSpidey(sl.dmg, sl.type == "boss_fuga" ? "宿傩·灶「开」" : (sl.type == "boss_world_slash" ? "宿傩·世界斩" : "宿傩·解"));
                    slashes.RemoveAt(i);
                    continue;
                }
                if (sl.life <= 0f) slashes.RemoveAt(i);
            }
        }

        public void TriggerMarvelFinisherOutro()
        {
            if (phase == ShinjukuPhase.MarvelFinisherOutro) return;
            marvelDomainActive = false;
            spideyClownForm = false;
            dogGuardAlive = false;
            narratorAlive = false;
            mjSpideyAlive = false;
            marvelPoopFaceActive = false;
            marvelAntManT = 0f;
            marvelAntManAppearT = 0f;
            marvelPoisonT = 0f;
            bossSukunaShrineActive = false;
            bossMahoAlive = false;
            bossAgitoAlive = false;
            marvelRaccoons.Clear();
            marvelWebShots.Clear();
            slashes.Clear();
            orbs.Clear();

            bossSukunaHp = Math.Max(1f, Math.Min(bossSukunaHp, bossSukunaMaxHp * MARVEL_SUKUNA_FINISHER_PCT));
            phase = ShinjukuPhase.MarvelFinisherOutro;
            phaseT = 0f;
            marvelFinisherT = 0f;
            marvelFinisherStage = 0;
            flashWhite = 0.85f;
            shake = 1.6f;
            SetSubtitle("胖蜘蛛侠：「宿傩的爸爸是宿建国！！」", 2.5f, 0f);
            Emit("marvel_finisher_shout", "宿傩的爸爸是宿建国！", spideyX, 1.8f, spideyZ, 0f, 0f);
            Emit("sfx", "jjk_black_flash", bossSukunaX, 1.6f, bossSukunaZ, 1.0f, 0f);
        }

        private void UpdateMarvelFinisherOutro(float dt)
        {
            marvelFinisherT += dt;
            if (marvelFinisherStage == 0 && marvelFinisherT >= 2.4f)
            {
                marvelFinisherStage = 1;
                bossSukunaSludgeForm = true;
                bossSukunaHp = 0f;
                flashRed = 0.70f;
                shake = 1.40f;
                SetSubtitle("两面宿傩：「我不跟你们玩了！！」（哭着化作一滩宿坨）", 3.8f, 4f);
                Emit("marvel_sukuna_sludge", "我不跟你们玩了", bossSukunaX, 1.0f, bossSukunaZ, 0f, 0f);
                Emit("sfx", "hurt", bossSukunaX, 1.0f, bossSukunaZ, 1.15f, 0f);
            }
            if (marvelFinisherT >= 6.2f)
            {
                finaleEndingKind = 3;
                phase = ShinjukuPhase.Victory;
                phaseT = 0f;
                Emit("victory", "漫威联动大胜利 · 宿傩化作宿坨！", spideyX, 0f, spideyZ, 3f, 0f);
            }
        }
    }
}
