// Pure C# 5.0 core simulation engine for the 《咒术回战》新宿决战 Easter Egg mode (两面宿傩 vs 五条悟).
// Zero UnityEngine dependency so Tests/HeadlessSimTest.exe compiles with .NET 4.0 csc.exe.
// STRICT C# 5.0: no $"" interpolation, no ?., no expression-bodied members.
using System;
using System.Collections.Generic;

namespace WarGod.Core
{
    public enum ShinjukuPhase
    {
        IntroBlack = 0,
        IntroOrbit = 1,
        OpeningCharge = 2,
        OpeningDodge = 3,
        RuinTransition = 4,
        GojoLanding = 5,
        Battle = 6,
        WorldSlash = 7,
        KashimoIntro = 8,
        KashimoBattle = 9,
        HeianTransform = 10,
        KashimoWaffleFinisher = 11,
        Victory = 12,
        Defeat = 13,
        YujiHigurumaIntro = 14,
        YujiHigurumaBattle = 15,
        DeadlySentencing = 16,
        HigurumaPassSword = 17,
        YutaYujiIntro = 18,
        YutaYujiBattle = 19,
        YutaWorldSlashFinisher = 20,
        MakiAmbush = 21,
        MakiBattle = 22,
        MakiBlackFlashFinisher = 23,
        KusakabeIntro = 24,
        KusakabeBattle = 25,
        KusakabeXSlashFinisher = 26,
        MiguelLarueIntro = 27,
        MiguelLarueBattle = 28,
        YujiReturnBlackFlash = 29,
        AwakenedYujiBattle = 30,
        FugaFurnaceClimax = 31,
        TodoYujiIntro = 32,
        TodoYujiBattle = 33,
        YujoTeaserOutro = 34,
        YujoBattle = 35,
        YujoPurpleClimax = 36,
        YujoCollapseOutro = 37,
        AngelIntro = 38,
        AngelBattle = 39,
        AngelClimbFinisher = 40,
        YujiDomainIntro = 41,
        YujiDomainBattle = 42,
        NobaraResonanceCutscene = 43,
        FinaleLastStand = 44,
        CanonEndingOutro = 45,
        IfEndingOutro = 46
    }

    public class ShinjukuInput
    {
        public bool fpsMode;
        public bool left, right, up, down;
        public bool dash;           // Shift
        public bool dismantle;      // Left Click 「解」
        public bool cleave;         // Right Click 「捌」
        public bool fuga;           // E 灶「开」
        public bool domain;         // Q 伏魔御厨子
        public bool tenShadows;     // C 十种影法术
        public bool rct;            // F 反转术式
        public bool lockOn;         // Tab
        public bool worldSlash;     // Final button / R / Space (Gojo climax)
        public bool worldSlashZ;    // Z key (Heian Sukuna 2s chant World Slash)
        public bool hwb;            // X key (Hollow Wicker Basket 「弥虚葛笼」)
        public bool skipCutscene;   // Space skips cinematic lead-ins, never a dodge window.
    }

    public class ShinjukuEvent
    {
        public string type;
        public string text;
        public float x, y, z;
        public float x2, y2, z2;
        public float value;
        public float radius;
        public float yaw;
    }

    public class ShinjukuOrb
    {
        public int id;
        public string type; // "blue", "red", "special_blue", "special_red"
        public float x, y, z;
        public float vx, vz;
        public float r;
        public float dmg;
        public float life;
        public bool neverExpires;
        public float hitCd;
        public float orbitAngle;
        public float orbitRadius;
        public float orbitDir;
        public float age;
        public bool homingBlue;
    }

    public class ShinjukuSlash
    {
        public int id;
        public string type; // "dismantle", "fuga_arrow"
        public float x, y, z;
        public float vx, vz;
        public float yaw;
        public float r;
        public float dmg;
        public float life;
    }

    public class ShinjukuRuinPillar
    {
        public float x, z, r;
        public ShinjukuRuinPillar(float x, float z, float r) { this.x = x; this.z = z; this.r = r; }
    }

    public class ShinjukuEngine
    {
        // Exact balance constants
        public const float SUKUNA_MAX_HP = 500f;            // -50% HP nerf (Meguna 500, Heian 1000)
        public const float GOJO_MAX_HP = 25000f;
        public const float KASHIMO_MAX_HP = 18000f;
        public const float MBA_DURATION = 180.0f;
        public const float PARALYZE_DURATION = 10.0f;
        public const int LIGHTNING_STACKS_MAX = 5;
        public const float WORLD_SLASH_Z_CHANT = 2.0f;
        public const float WORLD_SLASH_Z_CD = 10.0f;
        public const float SUKUNA_MAX_CE = 1000f;
        public const float SHRINE_OPEN_MIN_CE = 1000f;
        public const float SHRINE_CE_DRAIN_PER_SEC = 150f;
        public const float FUGA_CE_COST = 100f;
        public const float CE_GAIN_SLASH = 25f;
        public const float RCT_CE_COST = 300f;
        public const float WORLD_SLASH_Z_CE_COST = 200f;
        public const float KASHIMO_STAFF_AOE_RANGE = 4.8f;
        public const float KASHIMO_LIGHTNING_ORB_DMG = 78f;
        public const float KASHIMO_LIGHTNING_ORB_SPEED = 24.5f;
        public const float SUKUNA_DASH_DURATION = 0.30f;
        public const float SUKUNA_MOVE_SPEED = 10.6f * 0.70f;     // -30% walk speed (7.42 m/s)
        public const float SUKUNA_DASH_SPEED = 36.0f * 0.70f;     // -30% dash speed (25.2 m/s)
        public const float KASHIMO_MELEE_WINDOW = 5.5f;
        public const float KASHIMO_RETREAT_HP_STEP = 1800f;
        public const float KASHIMO_RANGED_DURATION = 5.0f;
        public const float KASHIMO_RANGED_MIN_DIST = 14.5f;
        public const float KASHIMO_RANGED_MAX_DIST = 20.5f;
        public const float YUJI_MAX_HP = 22000f;
        public const float HIGURUMA_MAX_HP = 9000f;
        public const float YUJI_BLACK_FLASH_CHANCE = 0.08f;
        public const float EXEC_SWORD_MAXHP_PCT = 0.80f;
        public const float CONFISCATE_DURATION = 18.0f;
        public const float TRIAL_DURATION = 6.0f;
        public const float OUTPUT_MIN = 0.50f;
        public const float OUTPUT_DROP_PER_HIT = 0.05f;
        public const float YUTA_MAX_HP = 19000f;
        public const float R4_YUJI_MAX_HP = 20000f;
        public const float HWB_DURATION = 5.0f;
        public const float HWB_CD = 7.5f;
        public const float HWB_MAX_DURABILITY = 100f;
        public const float JACOB_LADDER_CD = 14.0f;
        public const float JACOB_LADDER_CHARGE = 3.5f;
        public const float JACOB_LADDER_HP_PCT = 0.30f;
        public const float JACOB_LADDER_OUTPUT_DROP = 0.20f;
        public const float R4_RESCUE_YUJI_PCT = 0.30f;
        public const float YUTA_FINISHER_PCT = 0.10f;
        public const float MAKI_MAX_HP = 18500f;
        public const float MAKI_FINISHER_PCT = 0.15f;
        public const float MAKI_AMBUSH_DODGE_START = 0.65f;
        public const float MAKI_AMBUSH_DODGE_END = 1.35f;
        public const float MAKI_AMBUSH_HP_PCT = 0.20f;
        public const float MAKI_PARRY_DIST = 6.0f;
        public const int MAKI_PARRY_EVERY = 3;
        public const float KUSAKABE_MAX_HP = 17000f;
        public const float KUSAKABE_FINISHER_PCT = 0.12f;
        public const float SIMPLE_DOMAIN_RADIUS = 10.5f;
        public const float SIMPLE_DOMAIN_REDUCE = 0.40f;
        public const float KUSAKABE_BROKEN_STUN = 3.5f;
        public const float KUSAKABE_BROKEN_VULN = 1.30f;
        // Round 7: Miguel & Larue (Hardcore 1B: Heart Catch 0.6s stagger + 2.0s lock pull)
        public const float MIGUEL_MAX_HP = 17500f;
        public const float LARUE_MAX_HP = 11000f;
        public const float MIGUEL_PRAYER_DUR = 7.0f;
        public const float MIGUEL_PRAYER_CD = 11.0f;
        public const float MIGUEL_PRAYER_RADIUS = 11.0f;
        public const float LARUE_HEART_CATCH_CD = 11.5f;
        public const float LARUE_HEART_PULL_DUR = 2.0f;
        public const float LARUE_HEART_STAGGER_DUR = 0.60f;
        public const float MIGUEL_FINISHER_PCT = 0.18f;
        // Round 8: Awakened Yuji & Choso (Ch. 257-259 + Auto Fuga Furnace Climax)
        public const float R8_YUJI_MAX_HP = 26000f;
        public const float CHOSO_MAX_HP = 13500f;
        public const float R8_YUJI_BF_CHANCE = 0.25f;
        public const int R8_YUJI_BF_STACKS_MAX = 7;
        public const float R8_YUJI_OUTPUT_DROP = 0.08f;
        public const float R8_CLIMAX_YUJI_PCT = 0.20f;
        public const float R8_CLIMAX_SOLO_YUJI_PCT = 0.35f;
        // Round 9: Awakened Yuji & Aoi Todo (Hardcore 1B: 2.5s Boogie Woogie Revised + Ch. 261 Yujo Teaser)
        public const float R9_YUJI_MAX_HP = 22000f;
        public const float TODO_MAX_HP = 16500f;
        public const float TODO_SWAP_CD_HARDCORE = 2.5f;
        public const float TODO_SWAP_CD_ADAPTED = 4.0f;
        public const float TODO_SWAP_TELE = 0.35f;
        public const float TODO_SWAP_TELE_ADAPTED = 0.55f;
        public const int TODO_ADAPT_THRESHOLD = 4;
        public const float TODO_ADAPT_DURATION = 8.0f;
        public const float R9_OUTRO_YUJI_PCT = 0.12f;
        public const float DISMANTLE_DMG = 100f;
        public const float SUKUNA_DISMANTLE_DMG = DISMANTLE_DMG * 0.80f;   // -20% 解 dmg across all rounds
        public const float SUKUNA_DISMANTLE_SPEED = 46.0f * 0.70f;         // -30% 解 speed (32.2 m/s)
        public const float SUKUNA_DISMANTLE_LIFE = 0.425f;                 // range = 32.2 * 0.425 = 13.685m (-30% of 19.55m)
        public const float SUKUNA_DISMANTLE_RADIUS = 1.15f * 0.70f;        // -30% 解 width (0.805m)
        public const float HEIAN_REGEN_PCT_PER_SEC = 0.01f;                // +1% MaxHP/sec regen for Heian Sukuna (10 HP/s)
        public const float CLEAVE_DMG = 200f;       // 2x 解
        public const float FUGA_DMG = 500f;         // 5x 解
        public const float CLEAVE_RANGE = 4.2f;
        public const float FUGA_RADIUS = 7.5f;
        public const float GOJO_BLUE_DMG = 95f;
        public const float GOJO_RED_DMG = 155f;
        public const float GOJO_PURPLE_DMG = 260f;
        public const float GOJO_MELEE_DMG = 45f;
        public const float ARENA_RADIUS = 30f;
        public const float YUJO_MAX_HP = 24000f;
        public const float YUJO_COPY_DURATION = 120.0f;
        public const float YUJO_CLASH_CD = 24.0f;
        public const float YUJO_CLASH_WARN = 5.0f;
        public const float YUJO_CLASH_ACTIVE = 6.0f;
        public const float YUJO_CLASH_BREAK_DMG = 1400f;
        public const float YUJO_BURNOUT_DUR = 5.0f;
        public const float YUJO_STUN_DUR = 3.0f;
        public const float YUJO_CLUMSY_DUR = 1.8f;
        public const float YUJO_PURPLE_HP_PCT = 0.35f;
        public const float YUJO_PURPLE_SUKUNA_DMG_PCT = 0.40f;
        public const float YUJO_POST_PURPLE_BURNOUT = 12.0f;
        public const float YUJO_DEFEAT_PCT = 0.08f;
        // Round 11: Hana Kurusu / Angel & Yuji & Todo (Ch. 263-264)
        public const float ANGEL_MAX_HP = 18000f;
        public const float R11_YUJI_MAX_HP = 21000f;
        public const float R11_TODO_MAX_HP = 14000f;
        public const float ANGEL_HOVER_Y = 5.6f;
        public const float ANGEL_LADDER_CD = 13.5f;
        public const float ANGEL_LADDER_WARN = 1.6f;
        public const float ANGEL_LADDER_DUR = 4.5f;
        public const float ANGEL_LADDER_RADIUS = 9.0f;
        public const float ANGEL_GROUNDED_DUR = 4.5f;
        public const float ANGEL_FINISHER_HP_PCT = 0.15f;
        public const float ANGEL_CLIMB_BURST_DMG = 1800f;
        // Round 12: Yuji Domain "神秘农家乐" + Megumi Shadow Puddle + Nobara Resonance + Dual Ending (Ch. 265-268)
        public const float R12_YUJI_MAX_HP = 24000f;
        public const float R12_RESONANCE_HP_PCT = 0.25f;
        public const float R12_SUREHIT_INTERVAL = 2.6f;
        public const float R12_SUREHIT_DMG = 68f;
        public const float R12_HWB_DUR = 8.0f;
        public const float R12_SHADOW_PUDDLE_CD = 9.5f;
        public const float R12_SHADOW_PUDDLE_WARN = 0.70f;
        public const float R12_SHADOW_PUDDLE_RADIUS = 3.2f;
        public const float R12_SHADOW_TRAP_DUR = 1.6f;
        public const float R12_YUJI_FINAL_BF_CD = 3.6f;
        public const float R12_YUJI_FINAL_BF_TELE = 0.85f;
        public const float R12_YUJI_FINAL_BF_DMG = 260f;
        public const float BLACK_FLASH_CHANCE = 0.01f;
        // Optional accessibility preset. Normal difficulty and scripted chapter
        // thresholds, resource costs, cooldowns and endings are unchanged.
        public bool assistMode;
        public float blackFlashChanceOverride = -1f;

        // Phase state
        public ShinjukuPhase phase = ShinjukuPhase.IntroBlack;
        public float phaseT;
        public float realT;
        public bool inRuins;
        public float orbitAngle;
        public float openingFlare;
        public float openingPurpleZ = -78f;
        public bool openingPurpleActive;
        public bool openingDodged;
        public bool openingResolved;
        public float worldSlashT;
        public bool worldSlashHitDone;
        public bool gojoLanded;
        public bool gojoBisected;
        public float gojoCorpseX, gojoCorpseZ, gojoCorpseYaw;

        // Kashimo Hajime (Gauntlet Round 2)
        public bool kashimoActive, kashimoLanded;
        public float kashimoX, kashimoY, kashimoZ, kashimoYaw;
        public float kashimoHp = KASHIMO_MAX_HP, kashimoMaxHp = KASHIMO_MAX_HP, kashimoHpLag = KASHIMO_MAX_HP;
        public float kashimoAtkCd = 1.4f, kashimoDashCd = 2.2f, kashimoAnimT;
        public float kashimoOrbCd = 1.8f, kashimoSpitAnimT;
        public bool kashimoRangedMode;
        public float kashimoModeT;
        public float kashimoDamageSinceRetreat;
        private float _kashimoStrafeDir = 1f;
        public bool mbaActive;
        public float mbaElapsed;
        public float kashimoStaffSwingT;
        public int lightningStacks;
        public float paralyzeT;
        public bool woundedMeguna;
        public bool tenShadowsDestroyed;
        public bool shrineDisabled;
        public bool heianForm;
        public float damageMult = 1.0f;
        public float cdWorldSlashZ;
        public float worldSlashChantT;
        public bool waffleHitDone;
        public float waffleSlashT;
        private float _kashimoDiveBoltT;
        private float _lockWarnCd;

        // Round 3: Yuji Itadori & Hiromi Higuruma (Ch. 238-247)
        public bool r3Active;
        public int r3LockTarget; // 0 = Yuji, 1 = Higuruma
        public bool yujiAlive, yujiPhase2, yujiRctDone;
        public float yujiX, yujiY, yujiZ, yujiYaw;
        public float yujiHp = YUJI_MAX_HP, yujiMaxHp = YUJI_MAX_HP, yujiHpLag = YUJI_MAX_HP;
        public float yujiAtkCd = 1.1f, yujiBeamCd = 4.2f, yujiAnimT, yujiHitFlashT;
        public float yujiBeamTeleT, yujiBeamTargetX, yujiBeamTargetZ;
        private int _yujiPunchCount;
        public float divergentFistT, divergentX, divergentZ;
        public float sukunaOutput = 1.0f, outputRecoverDelayT;

        public bool higurumaAlive, higuTrialDone, higuExecSwordActive, higuAwakenedDone;
        public float higuX, higuY, higuZ, higuYaw;
        public float higuHp = HIGURUMA_MAX_HP, higuMaxHp = HIGURUMA_MAX_HP, higuHpLag = HIGURUMA_MAX_HP;
        public float higuAtkCd = 1.5f, higuAnimT, higuHitFlashT, higuDomainAmpT, higuGavelSlamT;
        public float higuSwordTeleT, higuSwordStartX, higuSwordStartZ, higuSwordTargetX, higuSwordTargetZ;

        public float trialTimer, trialResolveT, confiscatedT, trialDmgBuffT;
        public int trialChoice = -1; // -1 pending, 0 swagger, 1 silence, 2 confess
        public int confiscatedSkill; // 0 none, 1 E Fuga, 2 Z WorldSlash
        public int trialDeathPenaltyOverride = -1; // -1 RNG, 0 force no death, 1 force death
        public float passSwordT;
        public bool passSwordDodged, passSwordResolved;
        private float _r3CoopT;
        private float _yujiStrafeDir = 1f, _higuStrafeDir = -1f;

        // Round 4: Yuji Itadori & Yuta Okkotsu (+ Rika) — Authentic Mutual Love (Ch. 248-251)
        public bool r4Active;
        public int r4LockTarget; // 0 = Yuji, 1 = Yuta
        public bool yutaAlive;
        public float yutaX, yutaY, yutaZ, yutaYaw;
        public float yutaHp = YUTA_MAX_HP, yutaMaxHp = YUTA_MAX_HP, yutaHpLag = YUTA_MAX_HP;
        public float yutaAtkCd = 1.4f, yutaMimicCd = 3.8f, yutaBeamCd = 8.0f, yutaAnimT, yutaHitFlashT;
        public int yutaMimicCycle;
        public string yutaLastMimicName = "";
        public float yutaBeamTeleT, yutaBeamTargetX, yutaBeamTargetZ;
        public float yutaSpeechTeleT, yutaSpeechX, yutaSpeechZ, yutaStunSukunaT;
        public float yutaShikigamiRingT, yutaShikigamiX, yutaShikigamiZ;
        public bool yutaDomainOpen, yutaDomainDone;
        public float yutaDomainSuppressT;
        public float yutaSlashFinisherT;
        public bool yutaSlashHitDone;

        public bool rikaActive;
        public float rikaX, rikaY, rikaZ, rikaYaw;
        public float rikaSlamCd = 3.2f, rikaGrabCd = 7.5f, rikaGrabTeleT, rikaGrabX, rikaGrabZ, rikaAnimT;
        public float sukunaGrabbedT;
        private float _rikaOrbitA;

        public float jacobCd = 6.5f, jacobChargeT;
        public bool hwbActive;
        public float hwbT, cdHwb, hwbDurability = HWB_MAX_DURABILITY;

        public float bloodBurstCd = 6.5f, bloodBurstT, bloodBurstX, bloodBurstZ;
        private float _r4CoopT;
        private float _yutaStrafeDir = -1f;

        // Round 5: Maki Zenin — Zero Cursed Energy Ambush (Ch. 251-253)
        public bool r5Active, makiAlive;
        public float makiX, makiY, makiZ, makiYaw;
        public float makiHp = MAKI_MAX_HP, makiMaxHp = MAKI_MAX_HP, makiHpLag = MAKI_MAX_HP;
        public float makiAtkCd = 1.1f, makiBlitzCd = 4.6f, makiIaiCd = 6.8f;
        public float makiIaiTeleT, makiIaiStartX, makiIaiStartZ, makiIaiTargetX, makiIaiTargetZ;
        public float makiAnimT, makiHitFlashT, makiStealthT, makiAirHopT;
        public bool makiAmbushDodged, makiAmbushResolved;
        public int makiRangedDismantleHits;
        public bool sukunaHeartWound;
        public float soulTraumaT;
        public float makiFinisherT;
        public bool makiFinisherHitDone;
        private float _makiStrafeDir = 1f;
        private int _makiComboLeft;

        // Round 6: Atsuya Kusakabe — Simple Domain Sword Duel (Ch. 253-254)
        public bool r6Active, kusaAlive;
        public float kusaX, kusaY, kusaZ, kusaYaw;
        public float kusaHp = KUSAKABE_MAX_HP, kusaMaxHp = KUSAKABE_MAX_HP, kusaHpLag = KUSAKABE_MAX_HP;
        public float kusaAtkCd = 1.4f, kusaAnimT, kusaHitFlashT;
        public bool kusaSimpleDomainActive;
        public float kusaSimpleDomainR = SIMPLE_DOMAIN_RADIUS, kusaSimpleDomainCd;
        public float kusaInterceptCd, kusaInterceptRecoveryT, kusaDomainBrokenT;
        public float kusaEveningMoonCd = 9.0f, kusaEveningMoonTeleT, kusaEveningMoonTickT;
        public int kusaEveningMoonHitsLeft;
        public bool kusaPhase2Blade;
        public float kusaKickCd = 5.5f;
        public float kusaFinisherT;
        public bool kusaFinisherHitDone;
        private float _kusaStrafeDir = -1f;

        // Round 7: Miguel & Larue (Ch. 254-256 — Hardcore 1B)
        public bool r7Active;
        public int r7LockTarget; // 0 = Miguel, 1 = Larue
        public bool miguelAlive;
        public float miguelX, miguelY, miguelZ, miguelYaw;
        public float miguelHp = MIGUEL_MAX_HP, miguelMaxHp = MIGUEL_MAX_HP, miguelHpLag = MIGUEL_MAX_HP;
        public float miguelAtkCd = 1.2f, miguelAnimT, miguelHitFlashT;
        public bool miguelPrayerActive;
        public float miguelPrayerT, miguelPrayerCd = 2.0f, miguelStunT;
        public int miguelDismantleEvadeCount;
        private float _miguelStrafeDir = 1f;

        public bool larueAlive;
        public float larueX, larueY, larueZ, larueYaw;
        public float larueHp = LARUE_MAX_HP, larueMaxHp = LARUE_MAX_HP, larueHpLag = LARUE_MAX_HP;
        public float larueAtkCd = 3.2f, larueAnimT, larueHitFlashT;
        public float larueHandTeleT, larueHandX, larueHandZ;
        public float larueHeartCd = 4.5f, larueHeartPullT, larueStaggerT;
        private float _larueStrafeDir = -1f;

        public float r7FinisherT;
        public bool r7FinisherHitDone;

        // Round 8: Awakened Yuji & Choso (Ch. 257-259 + Auto Fuga Furnace Climax)
        public bool r8Active;
        public int r8LockTarget; // 0 = Awakened Yuji, 1 = Choso
        public int yujiAwakenBfStacks;
        public float yujiScissorCd = 5.2f, yujiScissorTeleT, yujiScissorX, yujiScissorZ, yujiScissorYaw;
        public float yujiBloodShieldT;
        public bool chosoAlive;
        public float chosoX, chosoY, chosoZ, chosoYaw;
        public float chosoHp = CHOSO_MAX_HP, chosoMaxHp = CHOSO_MAX_HP, chosoHpLag = CHOSO_MAX_HP;
        public float chosoAtkCd = 2.4f, chosoAnimT, chosoHitFlashT;
        public float chosoSupernovaCd = 5.5f, chosoSupernovaTeleT, chosoSupernovaX, chosoSupernovaZ;
        public float chosoBeamCd = 6.0f, chosoBeamTeleT, chosoBeamTargetX, chosoBeamTargetZ;
        public bool chosoShield70Done, chosoShield45Done;
        private float _chosoStrafeDir = -1f;

        public float fugaClimaxT;
        public int fugaClimaxStage; // 0 = 99s Shrine, 1 = Fuga Inferno Pillar, 2 = Choso Sacrifice Dome

        // Round 9: Awakened Yuji & Aoi Todo (Ch. 259-261 — Hardcore 1B 2.5s Boogie Woogie Revised)
        public bool r9Active;
        public int r9LockTarget; // 0 = Awakened Yuji, 1 = Aoi Todo
        public bool todoAlive;
        public float todoX, todoY, todoZ, todoYaw;
        public float todoHp = TODO_MAX_HP, todoMaxHp = TODO_MAX_HP, todoHpLag = TODO_MAX_HP;
        public float todoAtkCd = 1.6f, todoAnimT, todoHitFlashT;
        public float todoSwapCd = TODO_SWAP_CD_HARDCORE, todoSwapTeleT;
        public int todoPendingSwapKind; // 0=Yuji<->Todo, 1=Sukuna->Yuji-face, 2=Feint Clap, 3=Rock Swap
        public int todoSwapCount, todoSwapCycle;
        public float sukunaAdaptedTodoT;
        private float _todoStrafeDir = 1f;
        public readonly float[] todoRockX = new float[3];
        public readonly float[] todoRockZ = new float[3];
        public float yujoOutroT;
        public int yujoOutroStage; // 0=Six Eyes aura surge, 1=stitched-forehead silhouette reveal, 2=Yuta shock
        public float yujoX, yujoZ = -14f;

        // Round 10: Yuta Okkotsu in Gojo's Body (骨条悟 / Yujo — Ch. 261-263, 1B + 2B)
        public bool r10Active;
        public bool yujoAlive;
        public float yujoHp = YUJO_MAX_HP, yujoMaxHp = YUJO_MAX_HP, yujoHpLag = YUJO_MAX_HP;
        public float yujoYaw, yujoHitFlashT, yujoAnimT;
        public float yujoCopyTimer = YUJO_COPY_DURATION;
        public bool yujoDomainActive, yujoClashM75, yujoClashM45, yujoPurpleUsed;
        public float yujoClashWarnT, yujoClashActiveT, yujoClashDmgAcc, yujoClashCd;
        public float yujoBurnoutT, yujoStunT, yujoClumsyT;
        public float yujoAtkCd, yujoBlueCd, yujoRedCd;
        public float yujoLungeTeleT, yujoLungeDirX, yujoLungeDirZ;
        private float _yujoStrafeDir = 1f;
        public float yujoPurpleSeqT, yujoRecorderX, yujoRecorderZ;
        public int yujoPurpleStage;
        public float yujoCollapseT;
        public int yujoCollapseStage;
        public string yujoCollapseReason = "";

        // Round 11: Hana Kurusu / Angel & Yuji & Todo (Ch. 263-264)
        public bool r11Active;
        public int r11LockTarget; // 0=Angel, 1=Yuji, 2=Todo
        public bool angelAlive;
        public float angelX, angelY, angelZ, angelYaw;
        public float angelHp = ANGEL_MAX_HP, angelMaxHp = ANGEL_MAX_HP, angelHpLag = ANGEL_MAX_HP;
        public float angelHitFlashT, angelAnimT, angelHoverPhase;
        public float angelLadderCd = 5.0f, angelLadderWarnT, angelLadderActiveT;
        public float angelLadderX, angelLadderZ, angelLadderTickAcc;
        public float angelGroundedT, angelClimbDashT, angelClimbStartX, angelClimbStartZ;
        public float angelAtkCd = 2.4f;
        public bool r11SukunaWoundedArms;
        public float r11FinisherT;
        public int r11FinisherStage;
        private float _r11TodoSwapCd = 4.8f;

        // Round 12: Yuji Domain "神秘农家乐" + Megumi + Nobara Resonance + Dual Ending (Ch. 265-268)
        public bool r12Active;
        public int r12IntroStage;
        public float r12SureHitAcc;
        public float r12ShadowCd = 6.5f, r12ShadowWarnT, r12ShadowX, r12ShadowZ;
        public bool r12MegumiAwakened;
        public float megumiTrapT;
        public bool r12ResonanceUsed;
        public float r12ResonanceT;
        public int r12ResonanceStage;
        public bool r12HwbShattered;
        public float r12FinalBfCd = 2.8f, r12FinalBfTeleT, r12FinalBfTargetX, r12FinalBfTargetZ;
        public float r12EndingT;
        public int r12EndingStage;
        public int finaleEndingKind; // 0=none, 1=Canon(Blobkuna), 2=IF(Sukuna reigns)

        // Sukuna state
        public float sukunaX, sukunaY, sukunaZ, sukunaYaw;
        public float sukunaVx, sukunaVz;
        public float sukunaHp = SUKUNA_MAX_HP;
        public float sukunaMaxHp = SUKUNA_MAX_HP;
        public float sukunaHpLag = SUKUNA_MAX_HP;
        public float sukunaCe = SUKUNA_MAX_CE;
        public float sukunaMaxCe = SUKUNA_MAX_CE;
        public float sukunaCeLag = SUKUNA_MAX_CE;
        public float sukunaInvulnT;
        public float sukunaDashT;
        public float sukunaDashYaw;
        public bool sukunaHasDashYaw;
        public float sukunaHitFlashT;
        public float sukunaAtkAnimT;
        public string sukunaAtkKind = "";
        public float playerStunT;       // 10s lock if Unlimited Void clash fails
        public bool finaleLocked1Pct;   // Locked at 1% HP after Unlimited Purple

        // Sukuna cooldowns & active skills
        public float cdDismantle, cdCleave, cdFuga, cdDomain, cdTenShadows, cdRct, cdDash;
        private float _cleaveWarnCd;
        private float _shrineSealWarnCd;
        public float fugaChargeT;
        public float fugaAimX, fugaAimZ;
        public bool shrineActive;
        public float shrineElapsed;
        public float shrineTickAcc;
        public bool worldSlashUnlocked;
        public float worldSlashUnlockDelay = -1f;
        public bool lockOn;

        // Mahoraga & Agito (Ten Shadows)
        public bool mahoAlive;
        public float mahoX, mahoY, mahoZ, mahoYaw;
        public float mahoHp = 2400f, mahoMaxHp = 2400f;
        public float mahoAtkCd;
        public float mahoAnimT;

        public bool agitoAlive;
        public float agitoX, agitoY, agitoZ, agitoYaw;
        public float agitoHp = 1600f, agitoMaxHp = 1600f;
        public float agitoAtkCd;
        public float agitoDashCd = 2.0f;
        public float agitoAnimT;
        public float agitoOrbitA;

        // Adaptation bar
        public bool adaptBarVisible;
        public float adaptProgress;     // 0..100 (+3% / sec while Mahoraga alive)
        public int adaptWheelStep;      // 0..8

        // Gojo Satoru state
        public float gojoX, gojoY, gojoZ, gojoYaw;
        public float gojoHp = GOJO_MAX_HP;
        public float gojoMaxHp = GOJO_MAX_HP;
        public float gojoHpLag = GOJO_MAX_HP;
        public bool infinityActive = true;
        public float gojoInvulnT;
        public float gojoHitFlashT;
        public float gojoAtkCd = 1.6f;
        public float gojoMeleeCd = 0.8f;
        public float gojoMeleeWindupT;
        public bool gojoMeleeBlueActive;
        public int gojoOrbCycle;
        public float gojoRedFollowT = -1f;
        public float gojoBlinkCd = 4.2f;
        public float gojoStrafeDir = 1f;
        public float gojoStrafeTimer = 2.5f;

        // Gojo Domain & Special Phases
        public bool uvActive;
        public bool uvClashActive;
        public float uvClashT;
        public bool gojoFallingBlossom;
        public bool uv70Done, uv40Done;
        public bool phase20Done, phase10Done;
        public bool unlimitedPurpleTriggered;
        public float specialCollideDelay = -1f;

        // Subtitle & Screen FX timers
        public string subtitleText = "";
        public float subtitleTimer;
        public float subtitleColorKind; // 0=gold, 1=cyan/blue, 2=red, 3=purple, 4=crimson
        public float flashPurple;
        public float flashRed;
        public float flashWhite;
        public float shake;
        public float infinityRippleT;

        // Dynamic lists & obstacles
        public readonly List<ShinjukuOrb> orbs = new List<ShinjukuOrb>();
        public readonly List<ShinjukuSlash> slashes = new List<ShinjukuSlash>();
        public readonly List<ShinjukuRuinPillar> pillars = new List<ShinjukuRuinPillar>();
        private readonly List<ShinjukuEvent> _events = new List<ShinjukuEvent>();
        private int _nextId = 1;
        private readonly Random _rng = new Random(1224);

        public ShinjukuEngine()
        {
            BuildObstacles();
            Reset();
        }

        private void BuildObstacles()
        {
            pillars.Clear();
            pillars.Add(new ShinjukuRuinPillar(-15f, -12f, 2.2f));
            pillars.Add(new ShinjukuRuinPillar(15f, -12f, 2.2f));
            pillars.Add(new ShinjukuRuinPillar(-18f, 6f, 2.3f));
            pillars.Add(new ShinjukuRuinPillar(18f, 6f, 2.3f));
            pillars.Add(new ShinjukuRuinPillar(-9f, -23f, 2.4f));
            pillars.Add(new ShinjukuRuinPillar(9f, -23f, 2.4f));
            pillars.Add(new ShinjukuRuinPillar(-11f, 22f, 2.2f));
            pillars.Add(new ShinjukuRuinPillar(11f, 22f, 2.2f));
        }

        public void Reset()
        {
            phase = ShinjukuPhase.IntroBlack;
            phaseT = 0f;
            realT = 0f;
            inRuins = false;
            orbitAngle = 0f;
            openingFlare = 0f;
            openingPurpleZ = -78f;
            openingPurpleActive = false;
            openingDodged = false;
            openingResolved = false;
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

            sukunaX = 0f; sukunaY = 0f; sukunaZ = 0f; sukunaYaw = GameMath.PI;
            sukunaVx = 0f; sukunaVz = 0f;
            sukunaHp = SUKUNA_MAX_HP; sukunaHpLag = SUKUNA_MAX_HP;
            sukunaMaxCe = SUKUNA_MAX_CE; sukunaCe = SUKUNA_MAX_CE; sukunaCeLag = SUKUNA_MAX_CE;
            sukunaInvulnT = 0f; sukunaDashT = 0f; sukunaHasDashYaw = false;
            sukunaHitFlashT = 0f; sukunaAtkAnimT = 0f; sukunaAtkKind = "";
            playerStunT = 0f;
            finaleLocked1Pct = false;

            cdDismantle = cdCleave = cdFuga = cdDomain = cdTenShadows = cdRct = cdDash = 0f;
            _cleaveWarnCd = 0f;
            _shrineSealWarnCd = 0f;
            fugaChargeT = 0f;
            shrineActive = false; shrineElapsed = 0f; shrineTickAcc = 0f;
            worldSlashUnlocked = false;
            worldSlashUnlockDelay = -1f;
            lockOn = true;

            mahoAlive = false; mahoHp = mahoMaxHp; mahoAtkCd = 0f; mahoAnimT = 0f;
            agitoAlive = false; agitoHp = agitoMaxHp; agitoAtkCd = 0f; agitoDashCd = 2.0f; agitoAnimT = 0f; agitoOrbitA = 0f;
            adaptBarVisible = false; adaptProgress = 0f; adaptWheelStep = 0;

            gojoX = 0f; gojoY = 0f; gojoZ = -78f; gojoYaw = 0f;
            gojoHp = GOJO_MAX_HP; gojoHpLag = GOJO_MAX_HP;
            infinityActive = true;
            gojoInvulnT = 0f; gojoHitFlashT = 0f;
            gojoAtkCd = 1.6f; gojoMeleeCd = 0.8f; gojoMeleeWindupT = 0f; gojoMeleeBlueActive = false;
            gojoOrbCycle = 0; gojoRedFollowT = -1f; gojoBlinkCd = 4.2f;
            gojoStrafeDir = 1f; gojoStrafeTimer = 2.5f;

            uvActive = false; uvClashActive = false; uvClashT = 0f;
            gojoFallingBlossom = false;
            uv70Done = false; uv40Done = false;
            phase20Done = false; phase10Done = false;
            unlimitedPurpleTriggered = false;
            specialCollideDelay = -1f;

            subtitleText = "时间很快来到12月24号";
            subtitleTimer = 2.8f;
            subtitleColorKind = 0f;
            flashPurple = flashRed = flashWhite = shake = infinityRippleT = 0f;

            orbs.Clear();
            slashes.Clear();
            _events.Clear();
            Emit("phase_intro_black", "时间很快来到12月24号", 0f, 0f, 0f, 0f, 0f);
        }

        private void Emit(string type, string text, float x, float y, float z, float value, float radius)
        {
            ShinjukuEvent ev = new ShinjukuEvent();
            ev.type = type; ev.text = text;
            ev.x = x; ev.y = y; ev.z = z;
            ev.value = value; ev.radius = radius;
            _events.Add(ev);
        }

        private void EmitLine(string type, float x1, float y1, float z1, float x2, float y2, float z2, float value)
        {
            ShinjukuEvent ev = new ShinjukuEvent();
            ev.type = type;
            ev.x = x1; ev.y = y1; ev.z = z1;
            ev.x2 = x2; ev.y2 = y2; ev.z2 = z2;
            ev.value = value;
            _events.Add(ev);
        }

        private void SetSubtitle(string txt, float dur, float colorKind)
        {
            subtitleText = txt;
            subtitleTimer = dur;
            subtitleColorKind = colorKind;
            Emit("subtitle", txt, 0f, 0f, 0f, dur, colorKind);
        }

        // Existing callers may keep independent snapshots. Renderers can instead
        // supply a persistent buffer and avoid allocating one list per event tick.
        public List<ShinjukuEvent> DrainEvents()
        {
            if (_events.Count == 0) return null;
            var copy = new List<ShinjukuEvent>(_events.Count);
            DrainEvents(copy);
            return copy;
        }

        public void DrainEvents(List<ShinjukuEvent> destination)
        {
            if (destination == null) throw new ArgumentNullException("destination");
            destination.Clear();
            if (_events.Count == 0) return;
            destination.AddRange(_events);
            _events.Clear();
        }

        public float DistSukunaGojo()
        {
            return GameMath.Hypot(ActiveEnemyX() - sukunaX, ActiveEnemyZ() - sukunaZ);
        }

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

        public bool IsRound3Phase()
        {
            return phase == ShinjukuPhase.YujiHigurumaIntro
                || phase == ShinjukuPhase.YujiHigurumaBattle
                || phase == ShinjukuPhase.DeadlySentencing
                || phase == ShinjukuPhase.HigurumaPassSword;
        }

        public bool IsRound4Phase()
        {
            return phase == ShinjukuPhase.YutaYujiIntro
                || phase == ShinjukuPhase.YutaYujiBattle
                || phase == ShinjukuPhase.YutaWorldSlashFinisher;
        }

        public bool IsRound5Phase()
        {
            return phase == ShinjukuPhase.MakiAmbush
                || phase == ShinjukuPhase.MakiBattle
                || phase == ShinjukuPhase.MakiBlackFlashFinisher;
        }

        public bool IsRound6Phase()
        {
            return phase == ShinjukuPhase.KusakabeIntro
                || phase == ShinjukuPhase.KusakabeBattle
                || phase == ShinjukuPhase.KusakabeXSlashFinisher;
        }

        public bool IsRound7Phase()
        {
            return phase == ShinjukuPhase.MiguelLarueIntro
                || phase == ShinjukuPhase.MiguelLarueBattle
                || phase == ShinjukuPhase.YujiReturnBlackFlash;
        }

        public bool IsRound8Phase()
        {
            return phase == ShinjukuPhase.AwakenedYujiBattle
                || phase == ShinjukuPhase.FugaFurnaceClimax;
        }

        public bool IsRound9Phase()
        {
            return phase == ShinjukuPhase.TodoYujiIntro
                || phase == ShinjukuPhase.TodoYujiBattle
                || phase == ShinjukuPhase.YujoTeaserOutro;
        }

        public bool IsRound10Phase()
        {
            return phase == ShinjukuPhase.YujoBattle
                || phase == ShinjukuPhase.YujoPurpleClimax
                || phase == ShinjukuPhase.YujoCollapseOutro;
        }

        public bool IsRound11Phase()
        {
            return phase == ShinjukuPhase.AngelIntro
                || phase == ShinjukuPhase.AngelBattle
                || phase == ShinjukuPhase.AngelClimbFinisher;
        }

        public bool IsRound12Phase()
        {
            return phase == ShinjukuPhase.YujiDomainIntro
                || phase == ShinjukuPhase.YujiDomainBattle
                || phase == ShinjukuPhase.NobaraResonanceCutscene
                || phase == ShinjukuPhase.FinaleLastStand
                || phase == ShinjukuPhase.CanonEndingOutro
                || phase == ShinjukuPhase.IfEndingOutro;
        }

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

        private void ClearPriorRoundFlags()
        {
            kashimoActive = false; mbaActive = false; shrineActive = false;
            uvActive = false; uvClashActive = false; playerStunT = 0f;
            r3Active = false; r4Active = false; r5Active = false; r6Active = false;
            r7Active = false; r8Active = false; r9Active = false; r10Active = false;
            yujiAlive = false; higurumaAlive = false; yutaAlive = false; makiAlive = false;
            kusaAlive = false; miguelAlive = false; larueAlive = false; chosoAlive = false;
            todoAlive = false; yujoAlive = false;
            yujiScissorTeleT = 0f; chosoSupernovaTeleT = 0f; chosoBeamTeleT = 0f; yujiBloodShieldT = 0f;
            todoSwapTeleT = 0f; hwbActive = false; hwbT = 0f;
            yujoDomainActive = false; yujoClashWarnT = 0f; yujoClashActiveT = 0f;
            orbs.Clear(); slashes.Clear();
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

        public float ActiveEnemyX()
        {
            if (phase == ShinjukuPhase.KashimoBattle) return kashimoX;
            if (IsRound3Phase())
            {
                if (r3LockTarget == 1 && higurumaAlive) return higuX;
                if (yujiAlive) return yujiX;
                if (higurumaAlive) return higuX;
            }
            if (IsRound4Phase())
            {
                if (r4LockTarget == 1 && yutaAlive) return yutaX;
                if (yujiAlive) return yujiX;
                if (yutaAlive) return yutaX;
            }
            if (IsRound5Phase()) return makiX;
            if (IsRound6Phase()) return kusaX;
            if (IsRound7Phase())
            {
                if (larueHeartPullT > 0f && larueAlive) return larueX;
                if (r7LockTarget == 1 && larueAlive) return larueX;
                if (miguelAlive) return miguelX;
                if (larueAlive) return larueX;
            }
            if (IsRound8Phase())
            {
                if (r8LockTarget == 1 && chosoAlive) return chosoX;
                if (yujiAlive) return yujiX;
                if (chosoAlive) return chosoX;
            }
            if (IsRound9Phase())
            {
                if (phase == ShinjukuPhase.YujoTeaserOutro) return yujoX;
                if (r9LockTarget == 1 && todoAlive) return todoX;
                if (yujiAlive) return yujiX;
                if (todoAlive) return todoX;
            }
            if (IsRound10Phase()) return yujoX;
            if (IsRound11Phase())
            {
                if (r11LockTarget == 1 && yujiAlive) return yujiX;
                if (r11LockTarget == 2 && todoAlive) return todoX;
                if (angelAlive) return angelX;
                if (yujiAlive) return yujiX;
                if (todoAlive) return todoX;
            }
            if (IsRound12Phase()) return yujiX;
            return gojoX;
        }

        public float ActiveEnemyZ()
        {
            if (phase == ShinjukuPhase.KashimoBattle) return kashimoZ;
            if (IsRound3Phase())
            {
                if (r3LockTarget == 1 && higurumaAlive) return higuZ;
                if (yujiAlive) return yujiZ;
                if (higurumaAlive) return higuZ;
            }
            if (IsRound4Phase())
            {
                if (r4LockTarget == 1 && yutaAlive) return yutaZ;
                if (yujiAlive) return yujiZ;
                if (yutaAlive) return yutaZ;
            }
            if (IsRound5Phase()) return makiZ;
            if (IsRound6Phase()) return kusaZ;
            if (IsRound7Phase())
            {
                if (larueHeartPullT > 0f && larueAlive) return larueZ;
                if (r7LockTarget == 1 && larueAlive) return larueZ;
                if (miguelAlive) return miguelZ;
                if (larueAlive) return larueZ;
            }
            if (IsRound8Phase())
            {
                if (r8LockTarget == 1 && chosoAlive) return chosoZ;
                if (yujiAlive) return yujiZ;
                if (chosoAlive) return chosoZ;
            }
            if (IsRound9Phase())
            {
                if (phase == ShinjukuPhase.YujoTeaserOutro) return yujoZ;
                if (r9LockTarget == 1 && todoAlive) return todoZ;
                if (yujiAlive) return yujiZ;
                if (todoAlive) return todoZ;
            }
            if (IsRound10Phase()) return yujoZ;
            if (IsRound11Phase())
            {
                if (r11LockTarget == 1 && yujiAlive) return yujiZ;
                if (r11LockTarget == 2 && todoAlive) return todoZ;
                if (angelAlive) return angelZ;
                if (yujiAlive) return yujiZ;
                if (todoAlive) return todoZ;
            }
            if (IsRound12Phase()) return yujiZ;
            return gojoZ;
        }

        public float ActiveEnemyMaxHp()
        {
            if (phase == ShinjukuPhase.KashimoBattle) return kashimoMaxHp;
            if (IsRound3Phase())
            {
                if (r3LockTarget == 1 && higurumaAlive) return higuMaxHp;
                if (yujiAlive) return yujiMaxHp;
                if (higurumaAlive) return higuMaxHp;
            }
            if (IsRound4Phase())
            {
                if (r4LockTarget == 1 && yutaAlive) return yutaMaxHp;
                if (yujiAlive) return yujiMaxHp;
                if (yutaAlive) return yutaMaxHp;
            }
            if (IsRound5Phase()) return makiMaxHp;
            if (IsRound6Phase()) return kusaMaxHp;
            if (IsRound7Phase())
            {
                if (larueHeartPullT > 0f && larueAlive) return larueMaxHp;
                if (r7LockTarget == 1 && larueAlive) return larueMaxHp;
                if (miguelAlive) return miguelMaxHp;
                if (larueAlive) return larueMaxHp;
            }
            if (IsRound8Phase())
            {
                if (r8LockTarget == 1 && chosoAlive) return chosoMaxHp;
                if (yujiAlive) return yujiMaxHp;
                if (chosoAlive) return chosoMaxHp;
            }
            if (IsRound9Phase())
            {
                if (r9LockTarget == 1 && todoAlive) return todoMaxHp;
                if (yujiAlive) return yujiMaxHp;
                if (todoAlive) return todoMaxHp;
            }
            if (IsRound10Phase()) return yujoMaxHp;
            if (IsRound11Phase())
            {
                if (r11LockTarget == 1 && yujiAlive) return yujiMaxHp;
                if (r11LockTarget == 2 && todoAlive) return todoMaxHp;
                if (angelAlive) return angelMaxHp;
                if (yujiAlive) return yujiMaxHp;
                if (todoAlive) return todoMaxHp;
            }
            if (IsRound12Phase()) return yujiMaxHp;
            return gojoMaxHp;
        }

        public void Update(float dt, ShinjukuInput input, float camYaw)
        {
            if (dt <= 0f) return;
            if (dt > 0.05f) dt = 0.05f;
            if (input == null) input = new ShinjukuInput();

            realT += dt;
            phaseT += dt;

            flashPurple = Math.Max(0f, flashPurple - dt * 1.45f);
            flashRed = Math.Max(0f, flashRed - dt * 2.2f);
            flashWhite = Math.Max(0f, flashWhite - dt * 2.4f);
            shake = Math.Max(0f, shake - dt * 2.6f);
            infinityRippleT = Math.Max(0f, infinityRippleT - dt * 2.5f);
            if (subtitleTimer > 0f)
            {
                subtitleTimer -= dt;
                if (subtitleTimer <= 0f) subtitleText = "";
            }
            if (sukunaHpLag > sukunaHp) sukunaHpLag = Math.Max(sukunaHp, sukunaHpLag - SUKUNA_MAX_HP * 0.45f * dt);
            else sukunaHpLag = sukunaHp;
            if (sukunaCeLag > sukunaCe) sukunaCeLag = Math.Max(sukunaCe, sukunaCeLag - SUKUNA_MAX_CE * 0.45f * dt);
            else sukunaCeLag = sukunaCe;
            if (gojoHpLag > gojoHp) gojoHpLag = Math.Max(gojoHp, gojoHpLag - GOJO_MAX_HP * 0.25f * dt);
            else gojoHpLag = gojoHp;
            if (kashimoHpLag > kashimoHp) kashimoHpLag = Math.Max(kashimoHp, kashimoHpLag - KASHIMO_MAX_HP * 0.25f * dt);
            else kashimoHpLag = kashimoHp;
            if (yujiHpLag > yujiHp) yujiHpLag = Math.Max(yujiHp, yujiHpLag - YUJI_MAX_HP * 0.25f * dt);
            else yujiHpLag = yujiHp;
            if (higuHpLag > higuHp) higuHpLag = Math.Max(higuHp, higuHpLag - HIGURUMA_MAX_HP * 0.25f * dt);
            else higuHpLag = higuHp;
            if (yutaHpLag > yutaHp) yutaHpLag = Math.Max(yutaHp, yutaHpLag - YUTA_MAX_HP * 0.25f * dt);
            else yutaHpLag = yutaHp;
            if (miguelHpLag > miguelHp) miguelHpLag = Math.Max(miguelHp, miguelHpLag - MIGUEL_MAX_HP * 0.25f * dt);
            else miguelHpLag = miguelHp;
            if (larueHpLag > larueHp) larueHpLag = Math.Max(larueHp, larueHpLag - LARUE_MAX_HP * 0.25f * dt);
            else larueHpLag = larueHp;
            if (chosoHpLag > chosoHp) chosoHpLag = Math.Max(chosoHp, chosoHpLag - CHOSO_MAX_HP * 0.25f * dt);
            else chosoHpLag = chosoHp;
            if (todoHpLag > todoHp) todoHpLag = Math.Max(todoHp, todoHpLag - TODO_MAX_HP * 0.25f * dt);
            else todoHpLag = todoHp;
            if (yujoHpLag > yujoHp) yujoHpLag = Math.Max(yujoHp, yujoHpLag - YUJO_MAX_HP * 0.25f * dt);
            else yujoHpLag = yujoHp;
            if (angelHpLag > angelHp) angelHpLag = Math.Max(angelHp, angelHpLag - ANGEL_MAX_HP * 0.25f * dt);
            else angelHpLag = angelHp;
            if (makiHpLag > makiHp) makiHpLag = Math.Max(makiHp, makiHpLag - MAKI_MAX_HP * 0.25f * dt);
            else makiHpLag = makiHp;
            if (kusaHpLag > kusaHp) kusaHpLag = Math.Max(kusaHp, kusaHpLag - KUSAKABE_MAX_HP * 0.25f * dt);
            else kusaHpLag = kusaHp;

            if (input.skipCutscene && (phase == ShinjukuPhase.IntroBlack || phase == ShinjukuPhase.IntroOrbit))
            {
                // Jump to the telegraph, keeping the full warning and the player's choice.
                phase = ShinjukuPhase.IntroOrbit;
                phaseT = 5.0f;
                subtitleText = "";
                subtitleTimer = 0f;
            }
            if (phase == ShinjukuPhase.IntroBlack)
            {
                if (phaseT >= 2.8f)
                {
                    phase = ShinjukuPhase.IntroOrbit;
                    phaseT = 0f;
                    orbitAngle = 0f;
                    subtitleText = "";
                    Emit("phase_orbit", "", 0f, 0f, 0f, 0f, 0f);
                }
                return;
            }

            if (phase == ShinjukuPhase.IntroOrbit)
            {
                float dur = 5.0f;
                orbitAngle = Math.Min(1f, phaseT / dur) * GameMath.TAU;
                if (phaseT >= dur)
                {
                    phase = ShinjukuPhase.OpeningCharge;
                    phaseT = 0f;
                    openingFlare = 0f;
                    Emit("opening_charge", "", 0f, 1.8f, -78f, 0f, 0f);
                    Emit("sfx", "jjk_purple", 0f, 1.8f, -78f, 0.9f, 0f);
                }
                return;
            }

            if (phase == ShinjukuPhase.OpeningCharge)
            {
                float dur = 0.85f;
                openingFlare = Math.Min(1f, phaseT / dur);
                if (phaseT >= dur)
                {
                    phase = ShinjukuPhase.OpeningDodge;
                    phaseT = 0f;
                    openingPurpleActive = true;
                    openingPurpleZ = -78f;
                    openingDodged = false;
                    openingResolved = false;
                    SetSubtitle("200% 虚式·「茈」来袭！立即按 [Shift] 闪避！", 1.0f, 3f);
                    Emit("opening_launch", "", 0f, 1.8f, -78f, 0f, 0f);
                    Emit("sfx", "jjk_purple", 0f, 1.8f, -40f, 1.25f, 0f);
                }
                return;
            }

            if (phase == ShinjukuPhase.OpeningDodge)
            {
                float dur = 1.00f;
                float u = Math.Min(1f, phaseT / dur);
                openingPurpleZ = -78f + u * 78f;

                if (input.dash && !openingDodged)
                {
                    openingDodged = true;
                    sukunaDashT = 0.36f;
                    sukunaInvulnT = 0.65f;
                    sukunaX = 5.2f;
                    sukunaYaw = GameMath.PI;
                    Emit("opening_dodged", "完美闪避！躲开了 200% 虚式·「茈」！", sukunaX, 1.2f, sukunaZ, 0f, 0f);
                    Emit("sfx", "perfect_dodge", sukunaX, 1.0f, sukunaZ, 1.1f, 0f);
                    flashWhite = 0.45f;
                }
                if (openingDodged && sukunaDashT > 0f)
                {
                    sukunaDashT = Math.Max(0f, sukunaDashT - dt);
                }

                if (phaseT >= dur && !openingResolved)
                {
                    openingResolved = true;
                    openingPurpleActive = false;
                    if (!openingDodged)
                    {
                        float half = SUKUNA_MAX_HP * 0.50f;
                        sukunaHp = Math.Max(1f, sukunaHp - half);
                        flashPurple = 1.0f;
                        flashRed = 0.7f;
                        shake = 1.6f;
                        Emit("opening_hit", "未能闪避！承受 200% 虚式·「茈」，生命值减半！", sukunaX, 1.5f, sukunaZ, half, 0f);
                        Emit("sfx", "explode", sukunaX, 1.5f, sukunaZ, 0.85f, 0f);
                    }
                    else
                    {
                        flashPurple = 0.75f;
                        shake = 1.0f;
                    }
                    phase = ShinjukuPhase.RuinTransition;
                    phaseT = 0f;
                    Emit("ruin_transition", "", 0f, 0f, 0f, 0f, 0f);
                }
                return;
            }

            if (phase == ShinjukuPhase.RuinTransition)
            {
                if (phaseT >= 0.45f && !inRuins)
                {
                    inRuins = true;
                    sukunaX = 0f; sukunaY = 0f; sukunaZ = 14f; sukunaYaw = GameMath.PI;
                    gojoX = 0f; gojoY = 18f; gojoZ = -26f; gojoYaw = 0f;
                    Emit("enter_ruins", "", 0f, 0f, 0f, 0f, 0f);
                }
                if (phaseT >= 1.0f)
                {
                    phase = ShinjukuPhase.GojoLanding;
                    phaseT = 0f;
                    gojoLanded = false;
                }
                return;
            }

            if (phase == ShinjukuPhase.GojoLanding)
            {
                float jumpDur = 0.65f;
                if (phaseT < jumpDur)
                {
                    float u = phaseT / jumpDur;
                    gojoX = 0f;
                    gojoZ = -26f + u * 33.2f;
                    gojoY = 18f * (1f - u) * (1f - u) + (float)Math.Sin(u * GameMath.PI) * 5.5f;
                    gojoYaw = 0f;
                }
                else
                {
                    gojoX = 0f; gojoY = 0f; gojoZ = 7.2f; gojoYaw = 0f;
                    if (!gojoLanded)
                    {
                        gojoLanded = true;
                        shake = Math.Max(shake, 0.85f);
                        SetSubtitle("「你才是挑战者」", 2.0f, 1f);
                        Emit("gojo_land", "「你才是挑战者」", gojoX, 0.2f, gojoZ, 0f, 5.5f);
                        Emit("sfx", "heavyhit", gojoX, 0f, gojoZ, 0.80f, 0f);
                    }
                }
                if (phaseT >= 2.3f)
                {
                    phase = ShinjukuPhase.Battle;
                    phaseT = 0f;
                    Emit("feedback", "新宿决战开始！按 [C] 召唤魔虚罗适应「无下限」", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                }
                return;
            }

            if (phase == ShinjukuPhase.WorldSlash)
            {
                worldSlashT += dt;
                if (!worldSlashHitDone && worldSlashT >= 0.85f)
                {
                    worldSlashHitDone = true;
                    gojoHp = 0f;
                    infinityActive = false;
                    gojoFallingBlossom = false;
                    gojoBisected = true;
                    gojoCorpseX = gojoX;
                    gojoCorpseZ = gojoZ;
                    gojoCorpseYaw = gojoYaw;
                    flashWhite = 1.0f;
                    flashRed = 0.55f;
                    shake = 2.0f;
                    SetSubtitle("「没能让宿傩大人尽兴」", 2.3f, 0f);
                    Emit("world_slash_cut", "", gojoX, gojoY + 1.4f, gojoZ, 0f, 0f);
                    Emit("gojo_bisected", "五条悟腰斩", gojoCorpseX, 0.2f, gojoCorpseZ, gojoCorpseYaw, 0f);
                    Emit("gojo_slain", "没能让宿傩大人尽兴", gojoX, gojoY + 1.2f, gojoZ, 0f, 0f);
                    Emit("sfx", "heavyhit", gojoX, gojoY, gojoZ, 0.72f, 0f);
                }
                if (worldSlashT >= 3.2f)
                {
                    phase = ShinjukuPhase.KashimoIntro;
                    phaseT = 0f;
                    kashimoActive = true;
                    kashimoLanded = false;
                    kashimoX = 22f; kashimoY = 44f; kashimoZ = -34f;
                    kashimoYaw = (float)Math.Atan2(sukunaX - kashimoX, sukunaZ - kashimoZ);
                    _kashimoDiveBoltT = 0.25f;
                    SetSubtitle("一刻也没有为五条悟的死哀悼，立即赶到战场的是——雷神——鹿紫云一！", 5.2f, 1f);
                    Emit("kashimo_intro_start", "雷神 · 鹿紫云一", kashimoX, kashimoY, kashimoZ, 0f, 0f);
                    Emit("sfx", "lightning", kashimoX, kashimoY, kashimoZ, 0.85f, 0f);
                }
                return;
            }

            if (phase == ShinjukuPhase.KashimoIntro)
            {
                float diveDur = 3.7f;
                float tx = sukunaX;
                float tz = sukunaZ - 8.5f;
                ClampToArena(ref tx, ref tz, 2.0f);

                if (phaseT < diveDur)
                {
                    float u = phaseT / diveDur;
                    float ease = u * 0.45f + u * u * 0.55f;
                    kashimoX = 22f + (tx - 22f) * ease;
                    kashimoZ = -34f + (tz - (-34f)) * ease;
                    kashimoY = 44f * (1f - u * u);
                    kashimoYaw = (float)Math.Atan2(sukunaX - kashimoX, sukunaZ - kashimoZ);
                    _kashimoDiveBoltT -= dt;
                    if (_kashimoDiveBoltT <= 0f)
                    {
                        _kashimoDiveBoltT = 0.42f;
                        Emit("kashimo_dive_bolt", "", kashimoX, kashimoY + 1.0f, kashimoZ, 0f, 0f);
                        Emit("sfx", "lightning", kashimoX, kashimoY, kashimoZ, 1.15f, 0f);
                    }
                }
                else
                {
                    kashimoX = tx; kashimoY = 0f; kashimoZ = tz;
                    kashimoYaw = (float)Math.Atan2(sukunaX - kashimoX, sukunaZ - kashimoZ);
                    if (!kashimoLanded)
                    {
                        kashimoLanded = true;
                        shake = 1.45f;
                        flashWhite = 0.72f;
                        Emit("kashimo_land", "", kashimoX, 0.2f, kashimoZ, 0f, 8.5f);
                        Emit("sfx", "explode", kashimoX, 0.2f, kashimoZ, 0.90f, 0f);
                    }
                }
                if (phaseT >= 5.2f)
                {
                    phase = ShinjukuPhase.KashimoBattle;
                    phaseT = 0f;
                    // Post-Gojo Wounded Meguna: EXACT 1% HP, no healing, no Shrine, dead Ten Shadows!
                    finaleLocked1Pct = false;
                    woundedMeguna = true;
                    heianForm = false;
                    damageMult = 1.0f;
                    sukunaMaxHp = SUKUNA_MAX_HP;
                    sukunaHp = SUKUNA_MAX_HP * 0.01f;
                    sukunaHpLag = sukunaHp;
                    mahoAlive = false; agitoAlive = false;
                    tenShadowsDestroyed = true;
                    shrineActive = false; shrineDisabled = true;
                    gojoFallingBlossom = false;
                    uvActive = false; uvClashActive = false; playerStunT = 0f;
                    lightningStacks = 0; paralyzeT = 0f;
                    worldSlashChantT = 0f; cdWorldSlashZ = 0f;
                    cdRct = 0f; cdDomain = 0f; cdFuga = 0f;
                    orbs.Clear(); slashes.Clear();

                    // Kashimo activates Mythical Beast Amber (幻兽琥珀)!
                    mbaActive = true;
                    mbaElapsed = 0f;
                    kashimoRangedMode = false;
                    kashimoModeT = 0f;
                    kashimoDamageSinceRetreat = 0f;
                    kashimoHp = KASHIMO_MAX_HP;
                    kashimoHpLag = KASHIMO_MAX_HP;
                    SetSubtitle("「幻兽琥珀」—— 全身缠绕雷电，移速极快（180 秒后自动死亡）！", 4.2f, 1f);
                    Emit("mba_activate", "幻兽琥珀", kashimoX, 1.5f, kashimoZ, MBA_DURATION, 0f);
                    Emit("kashimo_battle_start", "战损宿傩 (1%血) vs 幻兽琥珀 · 鹿紫云一！", kashimoX, 0f, kashimoZ, 0f, 0f);
                }
                return;
            }

            if (phase == ShinjukuPhase.HeianTransform)
            {
                if (phaseT >= 2.4f)
                {
                    phase = ShinjukuPhase.KashimoBattle;
                    phaseT = 0f;
                    Emit("feedback", "两面四手原身降临！生命翻倍、伤害翻倍、解锁 [Z] 世界斩！", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                }
                return;
            }

            if (phase == ShinjukuPhase.KashimoWaffleFinisher)
            {
                waffleSlashT += dt;
                if (waffleSlashT >= 1.05f && waffleSlashT - dt < 1.05f)
                {
                    Emit("waffle_grid_launch", "网格形空间斩", sukunaX, 1.5f, sukunaZ, (float)Math.Atan2(kashimoX - sukunaX, kashimoZ - sukunaZ), 0f);
                    Emit("sfx", "jjk_slash", sukunaX, 1.5f, sukunaZ, 0.72f, 0f);
                }
                if (!waffleHitDone && waffleSlashT >= 1.95f)
                {
                    waffleHitDone = true;
                    kashimoHp = 0f;
                    mbaActive = false;
                    flashWhite = 1.0f;
                    flashRed = 0.65f;
                    shake = 2.0f;
                    Emit("waffle_grid_kill", "网格形空间斩 · 鹿紫云一斩杀！", kashimoX, 1.5f, kashimoZ, 0f, 0f);
                    Emit("sfx", "explode", kashimoX, 1.5f, kashimoZ, 0.72f, 0f);
                }
                if (waffleSlashT >= 3.6f)
                {
                    BeginYujiHigurumaIntro();
                }
                return;
            }

            if (phase == ShinjukuPhase.YujiHigurumaIntro)
            {
                float diveDur = 1.35f;
                if (phaseT < diveDur)
                {
                    float u = phaseT / diveDur;
                    float ease = u * u;
                    yujiX = -4.8f; yujiZ = -18f + u * 9.5f; yujiY = 34f * (1f - ease);
                    higuX = 4.8f; higuZ = -18f + u * 9.0f; higuY = 36f * (1f - ease);
                    yujiYaw = (float)Math.Atan2(sukunaX - yujiX, sukunaZ - yujiZ);
                    higuYaw = (float)Math.Atan2(sukunaX - higuX, sukunaZ - higuZ);
                }
                else
                {
                    yujiX = -4.8f; yujiY = 0f; yujiZ = -8.5f;
                    higuX = 4.8f; higuY = 0f; higuZ = -9.0f;
                    if (phaseT - dt < diveDur)
                    {
                        shake = 1.25f;
                        Emit("r3_land", "", yujiX, 0.2f, yujiZ, higuX, higuZ);
                        Emit("sfx", "explode", 0f, 0.2f, -8.5f, 0.90f, 0f);
                    }
                }
                if (phaseT >= 3.2f)
                {
                    phase = ShinjukuPhase.YujiHigurumaBattle;
                    phaseT = 0f;
                    Emit("feedback", "第 3 战开始！[Tab] 可在虎杖与日车之间切换锁定！", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                }
                return;
            }

            if (phase == ShinjukuPhase.DeadlySentencing)
            {
                if (trialChoice < 0)
                {
                    trialTimer = Math.Max(0f, trialTimer - dt);
                    if (trialTimer <= 0f) SubmitTrialChoice(0);
                }
                else
                {
                    trialResolveT -= dt;
                    if (trialResolveT <= 0f)
                    {
                        phase = ShinjukuPhase.YujiHigurumaBattle;
                        phaseT = 0f;
                        Emit("trial_end", "", 0f, 0f, 0f, 0f, 0f);
                    }
                }
                return;
            }

            if (phase == ShinjukuPhase.HigurumaPassSword)
            {
                passSwordT += dt;
                if (passSwordT >= 0.7f && passSwordT <= 1.9f && input.dash && !passSwordDodged)
                {
                    passSwordDodged = true;
                    sukunaInvulnT = 0.65f;
                    sukunaX = Math.Min(ARENA_RADIUS - 2f, sukunaX + 5.5f);
                    Emit("opening_dodged", "完美闪避！避开了继承的处刑人之剑！", sukunaX, 1.2f, sukunaZ, 0f, 0f);
                    Emit("sfx", "perfect_dodge", sukunaX, 1.0f, sukunaZ, 1.15f, 0f);
                }
                if (!passSwordResolved && passSwordT >= 1.9f)
                {
                    passSwordResolved = true;
                    higuExecSwordActive = false;
                    yujiPhase2 = true;
                    flashWhite = 0.72f;
                    SetSubtitle("术式熄灭……处刑人之剑在最后瞬间化作金光消散！", 2.8f, 0f);
                    Emit("pass_sword_dissolve", "处刑人之剑消散", sukunaX, 1.5f, sukunaZ, 0f, 0f);
                    Emit("sfx", "formup", sukunaX, 1.4f, sukunaZ, 0.9f, 0f);
                }
                if (passSwordT >= 2.6f)
                {
                    if (yujiHp <= YUJI_MAX_HP * R4_RESCUE_YUJI_PCT)
                    {
                        BeginYutaYujiIntro();
                        return;
                    }
                    phase = ShinjukuPhase.YujiHigurumaBattle;
                    phaseT = 0f;
                    r3LockTarget = 0;
                    Emit("feedback", "日车倒下！虎杖悠仁觉醒进入二阶段！", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                }
                return;
            }

            if (phase == ShinjukuPhase.YutaYujiIntro)
            {
                float dropDur = 1.25f;
                if (phaseT < dropDur)
                {
                    float u = phaseT / dropDur;
                    float ease = u * u;
                    yutaX = 4.5f; yutaZ = -18f + u * 9.5f; yutaY = 36f * (1f - ease);
                    rikaX = 7.8f; rikaZ = -21f + u * 10.0f; rikaY = 40f * (1f - ease) + 0.6f * ease;
                    yutaYaw = (float)Math.Atan2(sukunaX - yutaX, sukunaZ - yutaZ);
                    rikaYaw = (float)Math.Atan2(sukunaX - rikaX, sukunaZ - rikaZ);
                    yujiYaw = (float)Math.Atan2(sukunaX - yujiX, sukunaZ - yujiZ);
                }
                else
                {
                    yutaX = 4.5f; yutaY = 0f; yutaZ = -8.5f;
                    rikaX = 7.8f; rikaY = 0.6f; rikaZ = -11.0f;
                    if (phaseT - dt < dropDur)
                    {
                        shake = 1.45f;
                        flashWhite = 0.55f;
                        Emit("r4_land", "乙骨忧太 & 里香降临！", yutaX, 0.2f, yutaZ, rikaX, rikaZ);
                        Emit("sfx", "explode", yutaX, 0.2f, yutaZ, 0.94f, 0f);
                    }
                }
                if (phaseT >= 3.4f)
                {
                    phase = ShinjukuPhase.YutaYujiBattle;
                    phaseT = 0f;
                    Emit("feedback", "第 4 战开始！[Tab] 切换锁定，随时按 [X] 开启「弥虚葛笼」！", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                }
                return;
            }

            if (phase == ShinjukuPhase.YutaWorldSlashFinisher)
            {
                yutaSlashFinisherT += dt;
                if (!yutaSlashHitDone && yutaSlashFinisherT >= 1.20f)
                {
                    yutaSlashHitDone = true;
                    yutaHp = 0f;
                    yutaAlive = false;
                    rikaActive = false;
                    yutaDomainOpen = false;
                    yutaDomainSuppressT = 0f;
                    jacobChargeT = 0f;
                    hwbActive = false;
                    hwbT = 0f;
                    flashWhite = 1.0f;
                    flashRed = 0.70f;
                    shake = 2.0f;
                    SetSubtitle("世界斩劈裂「真赝相爱」！重伤的乙骨被里香悲鸣带离战场！", 3.0f, 4f);
                    Emit("yuta_finisher_cut", "世界斩碎域！乙骨忧太撤离！", yutaX, 1.5f, yutaZ, 0f, 0f);
                    Emit("sfx", "explode", yutaX, 1.4f, yutaZ, 0.90f, 0f);
                }
                if (yutaSlashFinisherT >= 3.20f)
                {
                    if (yujiAlive)
                    {
                        phase = ShinjukuPhase.YutaYujiBattle;
                        phaseT = 0f;
                        r4LockTarget = 0;
                        Emit("feedback", "乙骨撤离、「真赝相爱」碎裂！终结残余的虎杖悠仁！", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                    }
                    else
                    {
                        BeginMakiAmbush();
                    }
                }
                return;
            }

            if (phase == ShinjukuPhase.MakiAmbush)
            {
                float rushU = Math.Min(1f, phaseT / MAKI_AMBUSH_DODGE_END);
                makiX = 0f;
                makiZ = 20f - rushU * 10.6f;
                makiYaw = GameMath.PI;

                if (phaseT >= MAKI_AMBUSH_DODGE_START && phaseT <= MAKI_AMBUSH_DODGE_END && input.dash && !makiAmbushDodged)
                {
                    makiAmbushDodged = true;
                    sukunaInvulnT = 0.65f;
                    sukunaX = Math.Min(ARENA_RADIUS - 2f, sukunaX + 4.8f);
                    Emit("opening_dodged", "神反应闪避！避开了真希的释魂刀偷袭！", sukunaX, 1.3f, sukunaZ, 0f, 0f);
                    Emit("sfx", "perfect_dodge", sukunaX, 1.2f, sukunaZ, 1.15f, 0f);
                    flashWhite = 0.50f;
                }

                if (!makiAmbushResolved && phaseT >= MAKI_AMBUSH_DODGE_END)
                {
                    makiAmbushResolved = true;
                    sukunaYaw = (float)Math.Atan2(makiX - sukunaX, makiZ - sukunaZ);
                    if (!makiAmbushDodged)
                    {
                        float dmg = sukunaMaxHp * MAKI_AMBUSH_HP_PCT;
                        sukunaHp = Math.Max(1f, sukunaHp - dmg);
                        sukunaHeartWound = true;
                        flashRed = 0.90f;
                        shake = 1.65f;
                        SetSubtitle("释魂刀贯穿心脏！-20% 生命上限，[F] 反转术式降至 25%！（黑闪可修复）", 3.0f, 4f);
                        Emit("maki_ambush_hit", "释魂刀刺心！-" + (int)dmg, sukunaX, 1.5f, sukunaZ, dmg, 0f);
                        Emit("sfx", "heavyhit", sukunaX, 1.4f, sukunaZ, 0.95f, 0f);
                    }
                    else
                    {
                        SetSubtitle("真希：「反应真快啊！就让我看看咒术与肉体，哪边更有磨砺的价值！」", 2.6f, 0f);
                        Emit("maki_ambush_dodged", "完美回避偷袭", makiX, 1.4f, makiZ, 0f, 0f);
                    }
                }
                if (phaseT >= 2.60f)
                {
                    phase = ShinjukuPhase.MakiBattle;
                    phaseT = 0f;
                    Emit("feedback", "第 5 战开始！真希能看穿远程第 3 发「解」，快贴身用 [RMB] 捌！", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                }
                return;
            }

            if (phase == ShinjukuPhase.MakiBlackFlashFinisher)
            {
                makiFinisherT += dt;
                if (!makiFinisherHitDone && makiFinisherT >= 1.15f)
                {
                    makiFinisherHitDone = true;
                    makiHp = 0f;
                    makiAlive = false;
                    sukunaHeartWound = false;
                    soulTraumaT = 0f;
                    sukunaOutput = 1.0f;
                    shrineDisabled = false;
                    cdDomain = 0f;
                    sukunaHp = Math.Min(sukunaMaxHp, sukunaHp + sukunaMaxHp * 0.25f);
                    flashRed = 0.92f;
                    flashWhite = 0.85f;
                    shake = 2.0f;
                    SetSubtitle("「黑 闪 ！！」—— 宿傩全力黑闪轰飞禅院真希！（泵血解除 & 御厨子就绪）", 3.0f, 4f);
                    Emit("maki_bf_finisher", "全力黑闪轰飞真希！", makiX, 1.5f, makiZ, 0f, 0f);
                    Emit("black_flash", "宿傩·全力黑闪", makiX, 1.5f, makiZ, 3800f, 0f);
                    Emit("sfx", "jjk_black_flash", makiX, 1.5f, makiZ, 1.1f, 0f);
                }
                if (makiFinisherT >= 3.20f)
                {
                    BeginKusakabeIntro();
                }
                return;
            }

            if (phase == ShinjukuPhase.KusakabeIntro)
            {
                if (phaseT >= 1.5f && phaseT - dt < 1.5f)
                    SetSubtitle("「真是的……一个个全都不干活了吗。没办法，就由我来当你的对手吧。」", 2.0f, 0f);
                if (phaseT >= 3.20f)
                {
                    phase = ShinjukuPhase.KusakabeBattle;
                    phaseT = 0f;
                    Emit("feedback", "第 6 战开始！闪避骗招后打 [RMB] 捌，或用 [E][Z][Q] 轰碎简易领域！", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                }
                return;
            }

            if (phase == ShinjukuPhase.KusakabeXSlashFinisher)
            {
                kusaFinisherT += dt;
                if (!kusaFinisherHitDone && kusaFinisherT >= 1.20f)
                {
                    kusaFinisherHitDone = true;
                    kusaHp = 0f;
                    kusaAlive = false;
                    kusaSimpleDomainActive = false;
                    flashWhite = 0.95f;
                    flashRed = 0.78f;
                    shake = 1.95f;
                    SetSubtitle("零前置「解」· X 字斩杀！最强一级咒术师日下部笃也落败！", 3.0f, 4f);
                    Emit("kusa_x_slash_kill", "X 字斩杀！日下部败北！", kusaX, 1.5f, kusaZ, 0f, 0f);
                    Emit("sfx", "jjk_world_slash", kusaX, 1.4f, kusaZ, 1.05f, 0f);
                }
                if (kusaFinisherT >= 3.20f)
                {
                    if (shrineActive) { shrineActive = false; Emit("shrine_close", "", 0f, 0f, 0f, 0f, 0f); }
                    BeginMiguelLarueIntro();
                }
                return;
            }

            if (phase == ShinjukuPhase.MiguelLarueIntro)
            {
                if (phaseT >= 1.4f && phaseT - dt < 1.4f)
                    SetSubtitle("米格尔：「只有我和你两个人，可是连特级咒术师都得头疼的组合啊！」", 2.0f, 0f);
                if (phaseT >= 3.0f)
                {
                    phase = ShinjukuPhase.MiguelLarueBattle;
                    phaseT = 0f;
                    Emit("feedback", "第 7 战开始！拉鲁心抓带 0.6s 硬直，[Q] 领域可打断米格尔祈祷歌！", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                }
                return;
            }

            if (phase == ShinjukuPhase.YujiReturnBlackFlash)
            {
                r7FinisherT += dt;
                if (!r7FinisherHitDone && r7FinisherT >= 1.45f)
                {
                    r7FinisherHitDone = true;
                    miguelAlive = false; miguelHp = 0f;
                    larueAlive = false; larueHp = 0f;
                    yujiAlive = true;
                    yujiX = sukunaX + 1.2f; yujiZ = sukunaZ - 2.2f; yujiY = 0f;
                    yujiYaw = (float)Math.Atan2(sukunaX - yujiX, sukunaZ - yujiZ);
                    flashRed = 0.92f;
                    flashWhite = 0.78f;
                    shake = 2.05f;
                    SetSubtitle("这一击黑闪，彻底唤醒了虎杖悠仁体内的「御厨子」！！", 2.6f, 4f);
                    Emit("r7_yuji_awaken_bf", "虎杖悠仁 · 盲区觉醒黑闪！", sukunaX, 1.5f, sukunaZ, 0f, 0f);
                    Emit("black_flash", "觉醒虎杖·黑闪", sukunaX, 1.5f, sukunaZ, 2600f, 0f);
                    Emit("sfx", "jjk_black_flash", sukunaX, 1.5f, sukunaZ, 1.12f, 0f);
                }
                if (r7FinisherT >= 3.60f)
                {
                    BeginAwakenedYujiBattle();
                }
                return;
            }

            if (phase == ShinjukuPhase.FugaFurnaceClimax)
            {
                fugaClimaxT += dt;
                if (fugaClimaxStage == 0 && fugaClimaxT >= 2.20f)
                {
                    fugaClimaxStage = 1;
                    flashRed = 0.96f;
                    flashWhite = 0.85f;
                    shake = 2.2f;
                    SetSubtitle("「灶 · 开（究极焚城）」—— 粉尘爆燃，炽热炼狱吞没新宿！！", 2.6f, 4f);
                    Emit("fuga_furnace_pillar", "灶·开 究极焚城", 0f, 0f, -6f, 0f, 18f);
                    Emit("sfx", "changsha_fire", 0f, 2f, -6f, 1.15f, 0f);
                    Emit("sfx", "explode", 0f, 1f, -6f, 0.95f, 0f);
                }
                else if (fugaClimaxStage == 1 && fugaClimaxT >= 4.30f)
                {
                    fugaClimaxStage = 2;
                    chosoHp = 0f; chosoAlive = false;
                    yujiHp = R8_YUJI_MAX_HP * 0.15f;
                    yujiBloodShieldT = 3.0f;
                    flashRed = 0.65f;
                    shake = 1.1f;
                    SetSubtitle("胀相：「谢谢你，悠仁……能做你的哥哥，真是太好了。」", 3.0f, 2f);
                    Emit("choso_sacrifice_dome", "胀相舍身护弟！", yujiX, 0.1f, yujiZ, 0f, 3.6f);
                    Emit("sfx", "formup", yujiX, 1.5f, yujiZ, 0.92f, 0f);
                }
                if (fugaClimaxT >= 7.20f)
                {
                    if (shrineActive) { shrineActive = false; Emit("shrine_close", "", 0f, 0f, 0f, 0f, 0f); }
                    BeginTodoYujiIntro();
                }
                return;
            }

            if (phase == ShinjukuPhase.TodoYujiIntro)
            {
                if (phaseT >= 1.5f && phaseT - dt < 1.5f)
                    SetSubtitle("宿傩：「最让人厌烦的家伙，偏偏在这种节骨眼冒出来了……」", 1.8f, 4f);
                if (phaseT >= 3.0f)
                {
                    phase = ShinjukuPhase.TodoYujiBattle;
                    phaseT = 0f;
                    Emit("feedback", "第 9 战开始！硬核版 2.5s「不义游戏·改」，看穿 4 次可反制东堂！", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                }
                return;
            }

            if (phase == ShinjukuPhase.YujoTeaserOutro)
            {
                yujoOutroT += dt;
                if (yujoOutroStage == 0 && yujoOutroT >= 2.1f)
                {
                    yujoOutroStage = 1;
                    flashWhite = 0.55f;
                    SetSubtitle("「那个亡灵……不可能，那个家伙明明已经被我亲手斩断了——」", 2.4f, 1f);
                    Emit("yujo_reveal", "白发缝线剪影显现！", yujoX, 1.5f, yujoZ, 0f, 0f);
                    Emit("sfx", "jjk_infinity", yujoX, 1.6f, yujoZ, 1.15f, 0f);
                }
                else if (yujoOutroStage == 1 && yujoOutroT >= 4.5f)
                {
                    yujoOutroStage = 2;
                    flashPurple = 0.72f;
                    shake = 1.15f;
                    SetSubtitle("「……没想到你竟然能做到这种地步啊，乙骨忧太！！」", 2.6f, 3f);
                    Emit("sfx", "jjk_domain", yujoX, 1.6f, yujoZ, 1.05f, 0f);
                }
                if (yujoOutroT >= 7.0f)
                {
                    if (shrineActive) { shrineActive = false; Emit("shrine_close", "", 0f, 0f, 0f, 0f, 0f); }
                    BeginYujoBattle(false);
                }
                return;
            }

            if (phase == ShinjukuPhase.YujoPurpleClimax)
            {
                UpdateYujoPurpleClimax(dt);
                return;
            }

            if (phase == ShinjukuPhase.YujoCollapseOutro)
            {
                UpdateYujoCollapseOutro(dt);
                return;
            }

            if (phase == ShinjukuPhase.AngelIntro)
            {
                UpdateAngelIntro(dt);
                return;
            }
            if (phase == ShinjukuPhase.AngelClimbFinisher)
            {
                UpdateAngelClimbFinisher(dt);
                return;
            }
            if (phase == ShinjukuPhase.YujiDomainIntro)
            {
                UpdateYujiDomainIntro(dt, input);
                return;
            }
            if (phase == ShinjukuPhase.NobaraResonanceCutscene)
            {
                UpdateNobaraResonanceCutscene(dt);
                return;
            }
            if (phase == ShinjukuPhase.CanonEndingOutro)
            {
                UpdateCanonEndingOutro(dt);
                return;
            }
            if (phase == ShinjukuPhase.IfEndingOutro)
            {
                UpdateIfEndingOutro(dt);
                return;
            }

            if (phase != ShinjukuPhase.Battle && phase != ShinjukuPhase.KashimoBattle && phase != ShinjukuPhase.YujiHigurumaBattle && phase != ShinjukuPhase.YutaYujiBattle && phase != ShinjukuPhase.MakiBattle && phase != ShinjukuPhase.KusakabeBattle && phase != ShinjukuPhase.MiguelLarueBattle && phase != ShinjukuPhase.AwakenedYujiBattle && phase != ShinjukuPhase.TodoYujiBattle && phase != ShinjukuPhase.YujoBattle && phase != ShinjukuPhase.AngelBattle && phase != ShinjukuPhase.YujiDomainBattle && phase != ShinjukuPhase.FinaleLastStand) return;

            // Active Battle Step
            if (worldSlashUnlockDelay > 0f)
            {
                worldSlashUnlockDelay -= dt;
                if (worldSlashUnlockDelay <= 0f)
                {
                    worldSlashUnlockDelay = -1f;
                    worldSlashUnlocked = true;
                    Emit("world_slash_unlocked", "龙鳞、反发、成双之流星 已解锁！", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                    Emit("sfx", "formup", sukunaX, sukunaY, sukunaZ, 1.0f, 0f);
                }
            }

            if (input.worldSlash && worldSlashUnlocked)
            {
                TriggerWorldSlash();
                return;
            }

            if (input.lockOn)
            {
                if (phase == ShinjukuPhase.YujiHigurumaBattle && yujiAlive && higurumaAlive)
                {
                    r3LockTarget = 1 - r3LockTarget;
                    lockOn = true;
                    Emit("feedback", "切换锁定：" + (r3LockTarget == 1 ? "日车宽见" : "虎杖悠仁"), sukunaX, sukunaY, sukunaZ, 0f, 0f);
                    Emit("sfx", "lock_on", sukunaX, sukunaY, sukunaZ, r3LockTarget == 1 ? 1.2f : 0.95f, 0f);
                }
                else if (phase == ShinjukuPhase.YutaYujiBattle && yujiAlive && yutaAlive)
                {
                    r4LockTarget = 1 - r4LockTarget;
                    lockOn = true;
                    Emit("feedback", "切换锁定：" + (r4LockTarget == 1 ? "乙骨忧太" : "虎杖悠仁"), sukunaX, sukunaY, sukunaZ, 0f, 0f);
                    Emit("sfx", "lock_on", sukunaX, sukunaY, sukunaZ, r4LockTarget == 1 ? 1.2f : 0.95f, 0f);
                }
                else if (phase == ShinjukuPhase.MiguelLarueBattle && miguelAlive && larueAlive)
                {
                    if (larueHeartPullT > 0f)
                    {
                        r7LockTarget = 1;
                        lockOn = true;
                        Emit("feedback", "拉鲁「心抓」强制牵引视线中，无法切换锁定！", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                    }
                    else
                    {
                        r7LockTarget = 1 - r7LockTarget;
                        lockOn = true;
                        Emit("feedback", "切换锁定：" + (r7LockTarget == 1 ? "拉鲁" : "米格尔"), sukunaX, sukunaY, sukunaZ, 0f, 0f);
                        Emit("sfx", "lock_on", sukunaX, sukunaY, sukunaZ, r7LockTarget == 1 ? 1.2f : 0.95f, 0f);
                    }
                }
                else if (phase == ShinjukuPhase.AwakenedYujiBattle && yujiAlive && chosoAlive)
                {
                    r8LockTarget = 1 - r8LockTarget;
                    lockOn = true;
                    Emit("feedback", "切换锁定：" + (r8LockTarget == 1 ? "胀相" : "觉醒虎杖"), sukunaX, sukunaY, sukunaZ, 0f, 0f);
                    Emit("sfx", "lock_on", sukunaX, sukunaY, sukunaZ, r8LockTarget == 1 ? 1.2f : 0.95f, 0f);
                }
                else if (phase == ShinjukuPhase.TodoYujiBattle && yujiAlive && todoAlive)
                {
                    r9LockTarget = 1 - r9LockTarget;
                    lockOn = true;
                    Emit("feedback", "切换锁定：" + (r9LockTarget == 1 ? "东堂葵" : "觉醒虎杖"), sukunaX, sukunaY, sukunaZ, 0f, 0f);
                    Emit("sfx", "lock_on", sukunaX, sukunaY, sukunaZ, r9LockTarget == 1 ? 1.2f : 0.95f, 0f);
                }
                else if (phase == ShinjukuPhase.AngelBattle)
                {
                    for (int step = 1; step <= 3; step++)
                    {
                        int cand = (r11LockTarget + step) % 3;
                        if ((cand == 0 && angelAlive) || (cand == 1 && yujiAlive) || (cand == 2 && todoAlive))
                        {
                            r11LockTarget = cand;
                            break;
                        }
                    }
                    lockOn = true;
                    string tName = r11LockTarget == 0 ? "来栖华（天使）" : (r11LockTarget == 1 ? "觉醒虎杖" : "东堂葵");
                    Emit("feedback", "切换锁定：" + tName, sukunaX, sukunaY, sukunaZ, 0f, 0f);
                    Emit("sfx", "lock_on", sukunaX, sukunaY, sukunaZ, 1.15f, 0f);
                }
                else
                {
                    lockOn = !lockOn;
                    Emit("sfx", "lock_on", sukunaX, sukunaY, sukunaZ, lockOn ? 1.1f : 0.85f, 0f);
                }
            }

            UpdateTimers(dt);
            UpdateSukuna(dt, input, camYaw);
            UpdateShrine(dt);
            UpdateShikigami(dt);
            if (phase == ShinjukuPhase.KashimoBattle)
            {
                UpdateKashimo(dt);
                SeparateBodies(ref sukunaX, ref sukunaZ, ref kashimoX, ref kashimoZ, 1.65f);
            }
            else if (phase == ShinjukuPhase.YujiHigurumaBattle)
            {
                UpdateYujiAndHiguruma(dt);
            }
            else if (phase == ShinjukuPhase.YutaYujiBattle)
            {
                UpdateYutaAndYuji(dt);
            }
            else if (phase == ShinjukuPhase.MakiBattle)
            {
                UpdateMaki(dt);
                SeparateBodies(ref sukunaX, ref sukunaZ, ref makiX, ref makiZ, 1.60f);
            }
            else if (phase == ShinjukuPhase.KusakabeBattle)
            {
                UpdateKusakabe(dt);
                SeparateBodies(ref sukunaX, ref sukunaZ, ref kusaX, ref kusaZ, 1.65f);
            }
            else if (phase == ShinjukuPhase.MiguelLarueBattle)
            {
                UpdateMiguelAndLarue(dt);
            }
            else if (phase == ShinjukuPhase.AwakenedYujiBattle)
            {
                UpdateAwakenedYujiAndChoso(dt);
            }
            else if (phase == ShinjukuPhase.TodoYujiBattle)
            {
                UpdateTodoAndYuji(dt);
            }
            else if (phase == ShinjukuPhase.YujoBattle)
            {
                UpdateYujoBattle(dt);
            }
            else if (phase == ShinjukuPhase.AngelBattle)
            {
                UpdateAngelBattle(dt);
            }
            else if (phase == ShinjukuPhase.YujiDomainBattle || phase == ShinjukuPhase.FinaleLastStand)
            {
                UpdateYujiDomainBattle(dt);
            }
            else if (phase == ShinjukuPhase.Battle)
            {
                UpdateGojo(dt);
                SeparateBodies(ref sukunaX, ref sukunaZ, ref gojoX, ref gojoZ, 1.65f);
            }
            if (phase == ShinjukuPhase.Defeat || phase == ShinjukuPhase.Victory) return;
            UpdateSlashes(dt);
            if (phase != ShinjukuPhase.Defeat && phase != ShinjukuPhase.Victory) UpdateOrbs(dt);
        }

        private void UpdateTimers(float dt)
        {
            cdDismantle = Math.Max(0f, cdDismantle - dt);
            cdCleave = Math.Max(0f, cdCleave - dt);
            cdFuga = Math.Max(0f, cdFuga - dt);
            cdDomain = Math.Max(0f, cdDomain - dt);
            cdTenShadows = Math.Max(0f, cdTenShadows - dt);
            cdRct = Math.Max(0f, cdRct - dt);
            cdDash = Math.Max(0f, cdDash - dt);
            cdWorldSlashZ = Math.Max(0f, cdWorldSlashZ - dt);
            cdHwb = Math.Max(0f, cdHwb - dt);
            if (hwbActive)
            {
                hwbT = Math.Max(0f, hwbT - dt);
                if (hwbT <= 0f)
                {
                    hwbActive = false;
                    Emit("feedback", "「弥虚葛笼」持续时间结束！", sukunaX, sukunaY + 1.4f, sukunaZ, 0f, 0f);
                }
            }
            if (yutaDomainSuppressT > 0f) yutaDomainSuppressT = Math.Max(0f, yutaDomainSuppressT - dt);
            if (yutaStunSukunaT > 0f) yutaStunSukunaT = Math.Max(0f, yutaStunSukunaT - dt);
            if (sukunaGrabbedT > 0f) sukunaGrabbedT = Math.Max(0f, sukunaGrabbedT - dt);
            yutaHitFlashT = Math.Max(0f, yutaHitFlashT - dt);
            makiHitFlashT = Math.Max(0f, makiHitFlashT - dt);
            kusaHitFlashT = Math.Max(0f, kusaHitFlashT - dt);
            if (makiStealthT > 0f) makiStealthT = Math.Max(0f, makiStealthT - dt);
            if (soulTraumaT > 0f) soulTraumaT = Math.Max(0f, soulTraumaT - dt);
            if (kusaInterceptCd > 0f) kusaInterceptCd = Math.Max(0f, kusaInterceptCd - dt);
            if (kusaInterceptRecoveryT > 0f) kusaInterceptRecoveryT = Math.Max(0f, kusaInterceptRecoveryT - dt);
            if (kusaDomainBrokenT > 0f) kusaDomainBrokenT = Math.Max(0f, kusaDomainBrokenT - dt);
            if (kusaSimpleDomainCd > 0f) kusaSimpleDomainCd = Math.Max(0f, kusaSimpleDomainCd - dt);
            miguelHitFlashT = Math.Max(0f, miguelHitFlashT - dt);
            larueHitFlashT = Math.Max(0f, larueHitFlashT - dt);
            chosoHitFlashT = Math.Max(0f, chosoHitFlashT - dt);
            todoHitFlashT = Math.Max(0f, todoHitFlashT - dt);
            miguelAnimT = Math.Max(0f, miguelAnimT - dt);
            larueAnimT = Math.Max(0f, larueAnimT - dt);
            chosoAnimT = Math.Max(0f, chosoAnimT - dt);
            todoAnimT = Math.Max(0f, todoAnimT - dt);
            yujoHitFlashT = Math.Max(0f, yujoHitFlashT - dt);
            yujoAnimT = Math.Max(0f, yujoAnimT - dt);
            angelHitFlashT = Math.Max(0f, angelHitFlashT - dt);
            angelAnimT = Math.Max(0f, angelAnimT - dt);
            if (angelClimbDashT > 0f) angelClimbDashT = Math.Max(0f, angelClimbDashT - dt);
            if (megumiTrapT > 0f) megumiTrapT = Math.Max(0f, megumiTrapT - dt);
            if (sukunaAdaptedTodoT > 0f) sukunaAdaptedTodoT = Math.Max(0f, sukunaAdaptedTodoT - dt);
            if (miguelStunT > 0f) miguelStunT = Math.Max(0f, miguelStunT - dt);
            if (larueHeartPullT > 0f) larueHeartPullT = Math.Max(0f, larueHeartPullT - dt);
            if (larueStaggerT > 0f) larueStaggerT = Math.Max(0f, larueStaggerT - dt);
            if (yujiBloodShieldT > 0f) yujiBloodShieldT = Math.Max(0f, yujiBloodShieldT - dt);
            _cleaveWarnCd = Math.Max(0f, _cleaveWarnCd - dt);
            _shrineSealWarnCd = Math.Max(0f, _shrineSealWarnCd - dt);
            _lockWarnCd = Math.Max(0f, _lockWarnCd - dt);

            if (paralyzeT > 0f)
            {
                paralyzeT = Math.Max(0f, paralyzeT - dt);
                if (paralyzeT <= 0f)
                    Emit("feedback", "麻痹状态解除！", sukunaX, sukunaY, sukunaZ, 0f, 0f);
            }

            if (heianForm && !finaleLocked1Pct && sukunaHp > 0f && sukunaHp < sukunaMaxHp)
                sukunaHp = Math.Min(sukunaMaxHp, sukunaHp + sukunaMaxHp * HEIAN_REGEN_PCT_PER_SEC * dt);

            sukunaInvulnT = Math.Max(0f, sukunaInvulnT - dt);
            sukunaHitFlashT = Math.Max(0f, sukunaHitFlashT - dt);
            sukunaAtkAnimT = Math.Max(0f, sukunaAtkAnimT - dt);
            gojoInvulnT = Math.Max(0f, gojoInvulnT - dt);
            gojoHitFlashT = Math.Max(0f, gojoHitFlashT - dt);
            yujiHitFlashT = Math.Max(0f, yujiHitFlashT - dt);
            higuHitFlashT = Math.Max(0f, higuHitFlashT - dt);
            higuDomainAmpT = Math.Max(0f, higuDomainAmpT - dt);
            higuGavelSlamT = Math.Max(0f, higuGavelSlamT - dt);
            trialDmgBuffT = Math.Max(0f, trialDmgBuffT - dt);

            if (confiscatedT > 0f)
            {
                confiscatedT = Math.Max(0f, confiscatedT - dt);
                if (confiscatedT <= 0f && confiscatedSkill != 0)
                {
                    string restored = confiscatedSkill == 1 ? "[E] 灶「开」" : "[Z] 世界斩";
                    confiscatedSkill = 0;
                    Emit("feedback", "⚖️ 没收结束！" + restored + " 已恢复使用！", sukunaX, sukunaY + 1.4f, sukunaZ, 0f, 0f);
                }
            }

            if (r3Active || r4Active || r5Active || r6Active || r7Active || r8Active || r9Active || r11Active || r12Active)
            {
                if (outputRecoverDelayT > 0f) outputRecoverDelayT = Math.Max(0f, outputRecoverDelayT - dt);
                else if (sukunaOutput < 1.0f) sukunaOutput = Math.Min(1.0f, sukunaOutput + 0.04f * dt);
            }

            if (playerStunT > 0f)
            {
                playerStunT = Math.Max(0f, playerStunT - dt);
                if (playerStunT <= 0f)
                {
                    if (!uvClashActive) uvActive = false;
                    Emit("feedback", "无量空处信息过载结束，恢复行动！", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                }
            }

            if (uvClashActive)
            {
                uvClashT -= dt;
                if (uvClashT <= 0f)
                {
                    uvClashActive = false;
                    playerStunT = 10.0f;
                    flashWhite = 0.8f;
                    shake = 1.1f;
                    SetSubtitle("「无量空处」命中！10 秒无法进行任何操作！", 3.5f, 1f);
                    Emit("uv_stun_hit", "未能开启领域对抗！大脑过载 10 秒！", sukunaX, sukunaY, sukunaZ, 10f, 0f);
                    Emit("sfx", "dark", sukunaX, sukunaY, sukunaZ, 0.75f, 0f);
                }
            }
        }

        private void ComputeAimDir(float camYaw, out float ax, out float az)
        {
            if (lockOn)
            {
                float dx = ActiveEnemyX() - sukunaX, dz = ActiveEnemyZ() - sukunaZ;
                float d = GameMath.Hypot(dx, dz);
                if (d > 0.05f) { ax = dx / d; az = dz / d; return; }
            }
            ax = -(float)Math.Sin(camYaw);
            az = -(float)Math.Cos(camYaw);
        }

        private void GainSukunaCe(float amount)
        {
            sukunaCe = Math.Min(sukunaMaxCe, sukunaCe + amount);
        }

        private float SukunaOutgoingMult()
        {
            float m = damageMult * (assistMode ? 1.5f : 1f);
            if (paralyzeT > 0f) m *= 0.50f;
            if (r3Active || r4Active || r5Active || r6Active || r7Active || r8Active || r9Active || r11Active || r12Active) m *= sukunaOutput;
            if (r11Active && r11SukunaWoundedArms) m *= 0.85f;
            if (phase == ShinjukuPhase.AngelBattle && angelLadderActiveT > 0f
                && GameMath.Hypot(sukunaX - angelLadderX, sukunaZ - angelLadderZ) <= ANGEL_LADDER_RADIUS)
                m *= 0.82f;
            if (phase == ShinjukuPhase.MiguelLarueBattle && miguelAlive && miguelPrayerActive && miguelStunT <= 0f
                && GameMath.Hypot(sukunaX - miguelX, sukunaZ - miguelZ) <= MIGUEL_PRAYER_RADIUS)
                m *= 0.85f;
            if (trialDmgBuffT > 0f) m *= 1.25f;
            return m;
        }

        private void UpdateSukuna(float dt, ShinjukuInput input, float camYaw)
        {
            // Cannot perform ANY action during Unlimited Void 10s overload, Cursed Speech freeze, or Larue Hardcore 0.6s stagger!
            if (playerStunT > 0f || yutaStunSukunaT > 0f || larueStaggerT > 0f)
            {
                sukunaVx = 0f; sukunaVz = 0f;
                return;
            }

            // Rika double-arm grab: press [Shift] to break free immediately!
            if (sukunaGrabbedT > 0f)
            {
                sukunaVx = 0f; sukunaVz = 0f;
                if (input.dash)
                {
                    sukunaGrabbedT = 0f;
                    sukunaInvulnT = 0.45f;
                    cdDash = 0.65f;
                    Emit("feedback", "挣脱特级怨灵·里香束缚！", sukunaX, sukunaY + 1.5f, sukunaZ, 0f, 0f);
                    Emit("sfx", "dash", sukunaX, sukunaY, sukunaZ, 1.2f, 0f);
                }
                return;
            }

            // X — Hollow Wicker Basket (弥虚葛笼), usable in Round 4, Round 10, and Round 12 domains!
            if (input.hwb && (phase == ShinjukuPhase.YutaYujiBattle || phase == ShinjukuPhase.YujoBattle || phase == ShinjukuPhase.YujiDomainBattle || phase == ShinjukuPhase.FinaleLastStand))
            {
                if (phase == ShinjukuPhase.FinaleLastStand || r12HwbShattered)
                {
                    if (_lockWarnCd <= 0f)
                    {
                        _lockWarnCd = 0.70f;
                        Emit("feedback", "弥虚葛笼已被野蔷薇「共鸣」粉碎，无法再展开！", sukunaX, sukunaY + 1.4f, sukunaZ, 0f, 0f);
                        Emit("sfx", "blip", sukunaX, sukunaY, sukunaZ, 0.75f, 0f);
                    }
                }
                else if (!hwbActive && cdHwb <= 0f)
                {
                    hwbActive = true;
                    hwbT = phase == ShinjukuPhase.YujiDomainBattle ? R12_HWB_DUR : HWB_DURATION;
                    cdHwb = phase == ShinjukuPhase.YujiDomainBattle ? 6.0f : HWB_CD;
                    hwbDurability = HWB_MAX_DURABILITY;
                    sukunaAtkAnimT = 0.30f;
                    Emit("hwb_open", "弥虚葛笼", sukunaX, sukunaY + 1.2f, sukunaZ, hwbT, 0f);
                    Emit("sfx", "formup", sukunaX, sukunaY + 1.2f, sukunaZ, 1.15f, 0f);
                }
                else if (hwbActive)
                {
                    Emit("feedback", "「弥虚葛笼」已维持中（剩余 " + hwbT.ToString("F1") + "s）", sukunaX, sukunaY + 1.4f, sukunaZ, 0f, 0f);
                }
                else if (_lockWarnCd <= 0f)
                {
                    _lockWarnCd = 0.65f;
                    Emit("feedback", "「弥虚葛笼」冷却中（" + cdHwb.ToString("F1") + "s）", sukunaX, sukunaY + 1.4f, sukunaZ, 0f, 0f);
                }
            }

            // [Z] World Slash 2-second chant: CANNOT move/act, AND STILL TAKES DAMAGE!
            if (worldSlashChantT > 0f)
            {
                sukunaVx = 0f; sukunaVz = 0f;
                sukunaYaw = (float)Math.Atan2(ActiveEnemyX() - sukunaX, ActiveEnemyZ() - sukunaZ);
                worldSlashChantT -= dt;
                if (worldSlashChantT <= 0f)
                {
                    worldSlashChantT = 0f;
                    float enemyMaxHp = ActiveEnemyMaxHp();
                    float dmg = enemyMaxHp * 0.10f * (paralyzeT > 0f ? 0.50f : 1.0f);
                    flashWhite = 0.75f;
                    shake = 1.35f;
                    sukunaAtkAnimT = 0.55f;
                    sukunaAtkKind = "world_slash_z";
                    Emit("world_slash_z_fire", "世界斩", ActiveEnemyX(), 1.5f, ActiveEnemyZ(), sukunaYaw, 0f);
                    Emit("sfx", "jjk_world_slash", sukunaX, 1.5f, sukunaZ, 1.05f, 0f);
                    DamageActiveEnemy(dmg, "世界斩");
                }
                return;
            }

            // Exact LH movement formula matching CombatEngine.cs lines 587-596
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

            // Round 11: Reverse-light Ladder Climb Strike when pressing Shift or RMB inside Jacob's Ladder!
            if (phase == ShinjukuPhase.AngelBattle && angelAlive && angelGroundedT <= 0f
                && (angelLadderActiveT > 0f || (angelLadderWarnT > 0f && angelLadderWarnT <= 0.65f))
                && (input.dash || input.cleave)
                && GameMath.Hypot(sukunaX - angelLadderX, sukunaZ - angelLadderZ) <= 5.4f)
            {
                TriggerAngelClimbStrike();
                return;
            }

            // Dash (Shift)
            if (input.dash && cdDash <= 0f && megumiTrapT <= 0f)
            {
                cdDash = 0.65f;
                sukunaDashT = SUKUNA_DASH_DURATION;
                sukunaInvulnT = 0.44f;
                if (hasMv) sukunaDashYaw = (float)Math.Atan2(mvX, mvZ);
                else if (input.fpsMode) sukunaDashYaw = aimYaw;
                else sukunaDashYaw = sukunaYaw;
                sukunaHasDashYaw = true;
                Emit("sfx", "dash", sukunaX, sukunaY, sukunaZ, 1.15f, 0f);
            }

            if (sukunaDashT > 0f)
            {
                sukunaDashT -= dt;
                float spd = SUKUNA_DASH_SPEED;
                sukunaVx = (float)Math.Sin(sukunaDashYaw) * spd;
                sukunaVz = (float)Math.Cos(sukunaDashYaw) * spd;
                if (input.fpsMode) sukunaYaw = aimYaw;
                else sukunaYaw = sukunaDashYaw;
            }
            else
            {
                float spd = SUKUNA_MOVE_SPEED;
                if (phase == ShinjukuPhase.YujiDomainBattle && hwbActive) spd *= 0.85f;
                if (megumiTrapT > 0f) spd = 0f;
                sukunaVx = mvX * spd;
                sukunaVz = mvZ * spd;
                if (input.fpsMode) sukunaYaw = aimYaw;
                else if (lockOn) sukunaYaw = (float)Math.Atan2(ActiveEnemyX() - sukunaX, ActiveEnemyZ() - sukunaZ);
                else if (hasMv) sukunaYaw = (float)Math.Atan2(mvX, mvZ);
            }

            sukunaX += sukunaVx * dt;
            sukunaZ += sukunaVz * dt;
            ClampToArena(ref sukunaX, ref sukunaZ, 0.7f);

            // Z — Heian Sukuna World Slash (2s helpless chant, 10% enemy MaxHP damage!)
            if (input.worldSlashZ)
            {
                if (!heianForm)
                {
                    if (_lockWarnCd <= 0f)
                    {
                        _lockWarnCd = 0.75f;
                        Emit("feedback", "需切换至两面四手原身才能发动 [Z] 世界斩", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                        Emit("sfx", "blip", sukunaX, sukunaY, sukunaZ, 0.8f, 0f);
                    }
                }
                else if (hwbActive)
                {
                    if (_lockWarnCd <= 0f)
                    {
                        _lockWarnCd = 0.75f;
                        Emit("feedback", "维持「弥虚葛笼」结印中，无法发动「灶开」与「世界斩」", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                        Emit("sfx", "blip", sukunaX, sukunaY, sukunaZ, 0.8f, 0f);
                    }
                }
                else if (confiscatedSkill == 2 && confiscatedT > 0f)
                {
                    if (_lockWarnCd <= 0f)
                    {
                        _lockWarnCd = 0.75f;
                        Emit("feedback", "⚖️ [Z] 世界斩已被日车没收！剩余 " + (int)Math.Ceiling(confiscatedT) + "s", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                        Emit("sfx", "blip", sukunaX, sukunaY, sukunaZ, 0.8f, 0f);
                    }
                }
                else if (cdWorldSlashZ <= 0f)
                {
                    if (sukunaCe < WORLD_SLASH_Z_CE_COST)
                    {
                        if (_lockWarnCd <= 0f)
                        {
                            _lockWarnCd = 0.75f;
                            Emit("feedback", "咒力不足！发动 [Z] 世界斩需消耗 200 点咒力", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                            Emit("sfx", "blip", sukunaX, sukunaY, sukunaZ, 0.8f, 0f);
                        }
                    }
                    else
                    {
                        sukunaCe = Math.Max(0f, sukunaCe - WORLD_SLASH_Z_CE_COST);
                        worldSlashChantT = WORLD_SLASH_Z_CHANT;
                        cdWorldSlashZ = WORLD_SLASH_Z_CD;
                        sukunaVx = 0f; sukunaVz = 0f;
                        SetSubtitle("「龙鳞、反发、成双之流星……」（世界斩吟唱 2 秒！）", 2.0f, 4f);
                        Emit("world_slash_z_chant", "", sukunaX, sukunaY + 1.5f, sukunaZ, WORLD_SLASH_Z_CHANT, 0f);
                        Emit("sfx", "jjk_domain", sukunaX, sukunaY, sukunaZ, 1.3f, 0f);
                        return;
                    }
                }
            }

            // Fuga charge release
            if (fugaChargeT > 0f)
            {
                fugaChargeT -= dt;
                if (fugaChargeT <= 0f)
                {
                    float ax, az;
                    ComputeAimDir(camYaw, out ax, out az);
                    float yaw = (float)Math.Atan2(ax, az);
                    ShinjukuSlash arrow = new ShinjukuSlash();
                    arrow.id = _nextId++;
                    arrow.type = "fuga_arrow";
                    arrow.x = sukunaX + ax * 1.4f;
                    arrow.y = sukunaY + 1.4f;
                    arrow.z = sukunaZ + az * 1.4f;
                    arrow.vx = ax * 52f;
                    arrow.vz = az * 52f;
                    arrow.yaw = yaw;
                    arrow.r = 1.6f;
                    arrow.dmg = FUGA_DMG * SukunaOutgoingMult();
                    arrow.life = 1.4f;
                    slashes.Add(arrow);
                    sukunaAtkAnimT = 0.4f;
                    sukunaAtkKind = "fuga_release";
                    Emit("fuga_launch", "", arrow.x, arrow.y, arrow.z, yaw, 0f);
                    Emit("sfx", "jjk_fuga", arrow.x, arrow.y, arrow.z, 1.0f, 0f);
                    shake = Math.Max(shake, 0.45f);
                }
            }

            // Left Click — 「解」 (locked while maintaining Malevolent Shrine handsign!)
            if (input.dismantle && cdDismantle <= 0f && fugaChargeT <= 0f)
            {
                if (shrineActive)
                {
                    if (_shrineSealWarnCd <= 0f)
                    {
                        _shrineSealWarnCd = 0.85f;
                        Emit("feedback", "伏魔御厨子维持结印中，无法发动「解」与「捌」", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                        Emit("sfx", "blip", sukunaX, sukunaY, sukunaZ, 0.8f, 0f);
                    }
                }
                else
                {
                    cdDismantle = 0.28f;
                    GainSukunaCe(CE_GAIN_SLASH);
                    float ax, az;
                    ComputeAimDir(camYaw, out ax, out az);
                    float yaw = (float)Math.Atan2(ax, az);
                    sukunaYaw = yaw;
                    ShinjukuSlash sl = new ShinjukuSlash();
                    sl.id = _nextId++;
                    sl.type = "dismantle";
                    sl.x = sukunaX + ax * 1.2f;
                    sl.y = sukunaY + 1.35f;
                    sl.z = sukunaZ + az * 1.2f;
                    sl.vx = ax * SUKUNA_DISMANTLE_SPEED;
                    sl.vz = az * SUKUNA_DISMANTLE_SPEED;
                    sl.yaw = yaw;
                    sl.r = SUKUNA_DISMANTLE_RADIUS;
                    sl.dmg = SUKUNA_DISMANTLE_DMG * SukunaOutgoingMult();
                    sl.life = SUKUNA_DISMANTLE_LIFE;
                    slashes.Add(sl);
                    sukunaAtkAnimT = 0.24f;
                    sukunaAtkKind = "dismantle";
                    Emit("dismantle_cast", "", sl.x, sl.y, sl.z, yaw, 0f);
                    Emit("sfx", "jjk_slash", sl.x, sl.y, sl.z, 1.15f, 0f);
                }
            }

            // Right Click — 「捌」 (close contact only, 2x 解; locked while maintaining Shrine handsign!)
            if (input.cleave && cdCleave <= 0f && fugaChargeT <= 0f)
            {
                if (shrineActive)
                {
                    if (_shrineSealWarnCd <= 0f)
                    {
                        _shrineSealWarnCd = 0.85f;
                        Emit("feedback", "伏魔御厨子维持结印中，无法发动「解」与「捌」", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                        Emit("sfx", "blip", sukunaX, sukunaY, sukunaZ, 0.8f, 0f);
                    }
                }
                else
                {
                    float d = DistSukunaGojo();
                    int cleaveTarget = -1; // -1 active, 0 yuji, 1 higuruma, 2 yuta
                    if (phase == ShinjukuPhase.YujiHigurumaBattle)
                    {
                        float dy = yujiAlive ? GameMath.Hypot(yujiX - sukunaX, yujiZ - sukunaZ) : 999f;
                        float dh = higurumaAlive ? GameMath.Hypot(higuX - sukunaX, higuZ - sukunaZ) : 999f;
                        if (d <= CLEAVE_RANGE) { cleaveTarget = (r3LockTarget == 1 && higurumaAlive) ? 1 : (yujiAlive ? 0 : 1); }
                        else if (dh <= CLEAVE_RANGE) { d = dh; cleaveTarget = 1; }
                        else if (dy <= CLEAVE_RANGE) { d = dy; cleaveTarget = 0; }
                    }
                    else if (phase == ShinjukuPhase.YutaYujiBattle)
                    {
                        float dy = yujiAlive ? GameMath.Hypot(yujiX - sukunaX, yujiZ - sukunaZ) : 999f;
                        float dyu = yutaAlive ? GameMath.Hypot(yutaX - sukunaX, yutaZ - sukunaZ) : 999f;
                        if (d <= CLEAVE_RANGE) { cleaveTarget = (r4LockTarget == 1 && yutaAlive) ? 2 : (yujiAlive ? 0 : 2); }
                        else if (dyu <= CLEAVE_RANGE) { d = dyu; cleaveTarget = 2; }
                        else if (dy <= CLEAVE_RANGE) { d = dy; cleaveTarget = 0; }
                    }
                    else if (phase == ShinjukuPhase.MiguelLarueBattle)
                    {
                        float dm = miguelAlive ? GameMath.Hypot(miguelX - sukunaX, miguelZ - sukunaZ) : 999f;
                        float dl = larueAlive ? GameMath.Hypot(larueX - sukunaX, larueZ - sukunaZ) : 999f;
                        if (d <= CLEAVE_RANGE) { cleaveTarget = (r7LockTarget == 1 && larueAlive) ? 4 : (miguelAlive ? 3 : 4); }
                        else if (dl <= CLEAVE_RANGE) { d = dl; cleaveTarget = 4; }
                        else if (dm <= CLEAVE_RANGE) { d = dm; cleaveTarget = 3; }
                    }
                    else if (phase == ShinjukuPhase.AwakenedYujiBattle)
                    {
                        float dy = yujiAlive ? GameMath.Hypot(yujiX - sukunaX, yujiZ - sukunaZ) : 999f;
                        float dc = chosoAlive ? GameMath.Hypot(chosoX - sukunaX, chosoZ - sukunaZ) : 999f;
                        if (d <= CLEAVE_RANGE) { cleaveTarget = (r8LockTarget == 1 && chosoAlive) ? 5 : (yujiAlive ? 0 : 5); }
                        else if (dc <= CLEAVE_RANGE) { d = dc; cleaveTarget = 5; }
                        else if (dy <= CLEAVE_RANGE) { d = dy; cleaveTarget = 0; }
                    }
                    else if (phase == ShinjukuPhase.TodoYujiBattle)
                    {
                        float dy = yujiAlive ? GameMath.Hypot(yujiX - sukunaX, yujiZ - sukunaZ) : 999f;
                        float dt0 = todoAlive ? GameMath.Hypot(todoX - sukunaX, todoZ - sukunaZ) : 999f;
                        if (d <= CLEAVE_RANGE) { cleaveTarget = (r9LockTarget == 1 && todoAlive) ? 6 : (yujiAlive ? 0 : 6); }
                        else if (dt0 <= CLEAVE_RANGE) { d = dt0; cleaveTarget = 6; }
                        else if (dy <= CLEAVE_RANGE) { d = dy; cleaveTarget = 0; }
                    }
                    else if (phase == ShinjukuPhase.AngelBattle)
                    {
                        float da = (angelAlive && angelGroundedT > 0f) ? GameMath.Hypot(angelX - sukunaX, angelZ - sukunaZ) : 999f;
                        float dy = yujiAlive ? GameMath.Hypot(yujiX - sukunaX, yujiZ - sukunaZ) : 999f;
                        float dt0 = todoAlive ? GameMath.Hypot(todoX - sukunaX, todoZ - sukunaZ) : 999f;
                        if (r11LockTarget == 0 && da <= CLEAVE_RANGE) { d = da; cleaveTarget = 7; }
                        else if (r11LockTarget == 1 && dy <= CLEAVE_RANGE) { d = dy; cleaveTarget = 0; }
                        else if (r11LockTarget == 2 && dt0 <= CLEAVE_RANGE) { d = dt0; cleaveTarget = 6; }
                        else if (da <= CLEAVE_RANGE) { d = da; cleaveTarget = 7; }
                        else if (dy <= CLEAVE_RANGE) { d = dy; cleaveTarget = 0; }
                        else if (dt0 <= CLEAVE_RANGE) { d = dt0; cleaveTarget = 6; }
                        else d = 999f;
                    }
                    if (d > CLEAVE_RANGE)
                    {
                        if (_cleaveWarnCd <= 0f)
                        {
                            _cleaveWarnCd = 0.55f;
                            string msg = (phase == ShinjukuPhase.AngelBattle && r11LockTarget == 0 && angelGroundedT <= 0f)
                                ? "天使在高空！光柱内按 [Shift/右键] 逆光攀梯将其击落！"
                                : "需近身接触目标才能发动「捌」";
                            Emit("feedback", msg, sukunaX, sukunaY, sukunaZ, 0f, 0f);
                            Emit("sfx", "blip", sukunaX, sukunaY, sukunaZ, 0.8f, 0f);
                        }
                    }
                    else
                    {
                        cdCleave = 0.55f;
                        GainSukunaCe(CE_GAIN_SLASH);
                        sukunaAtkAnimT = 0.34f;
                        sukunaAtkKind = "cleave";
                        float ex = cleaveTarget == 0 ? yujiX : (cleaveTarget == 1 ? higuX : (cleaveTarget == 2 ? yutaX : (cleaveTarget == 3 ? miguelX : (cleaveTarget == 4 ? larueX : (cleaveTarget == 5 ? chosoX : (cleaveTarget == 6 ? todoX : (cleaveTarget == 7 ? angelX : ActiveEnemyX())))))));
                        float ez = cleaveTarget == 0 ? yujiZ : (cleaveTarget == 1 ? higuZ : (cleaveTarget == 2 ? yutaZ : (cleaveTarget == 3 ? miguelZ : (cleaveTarget == 4 ? larueZ : (cleaveTarget == 5 ? chosoZ : (cleaveTarget == 6 ? todoZ : (cleaveTarget == 7 ? angelZ : ActiveEnemyZ())))))));
                        sukunaYaw = (float)Math.Atan2(ex - sukunaX, ez - sukunaZ);
                        Emit("cleave_hit", "", ex, 1.35f, ez, sukunaYaw, 0f);
                        Emit("sfx", "jjk_slash", ex, 0f, ez, 0.78f, 0f);
                        if (cleaveTarget == 0) DamageYuji(CLEAVE_DMG * SukunaOutgoingMult(), "捌");
                        else if (cleaveTarget == 1) DamageHiguruma(CLEAVE_DMG * SukunaOutgoingMult(), "捌");
                        else if (cleaveTarget == 2) DamageYuta(CLEAVE_DMG * SukunaOutgoingMult(), "捌");
                        else if (cleaveTarget == 3) DamageMiguel(CLEAVE_DMG * SukunaOutgoingMult(), "捌");
                        else if (cleaveTarget == 4) DamageLarue(CLEAVE_DMG * SukunaOutgoingMult(), "捌");
                        else if (cleaveTarget == 5) DamageChoso(CLEAVE_DMG * SukunaOutgoingMult(), "捌");
                        else if (cleaveTarget == 6) DamageTodo(CLEAVE_DMG * SukunaOutgoingMult(), "捌");
                        else if (cleaveTarget == 7) DamageAngel(CLEAVE_DMG * SukunaOutgoingMult(), "捌");
                        else DamageActiveEnemy(CLEAVE_DMG * SukunaOutgoingMult(), "捌");
                    }
                }
            }

            // E — 灶「开」 (5x 解)
            if (input.fuga && cdFuga <= 0f && fugaChargeT <= 0f)
            {
                if (hwbActive)
                {
                    if (_lockWarnCd <= 0f)
                    {
                        _lockWarnCd = 0.75f;
                        Emit("feedback", "维持「弥虚葛笼」结印中，无法发动「灶开」与「世界斩」", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                        Emit("sfx", "blip", sukunaX, sukunaY, sukunaZ, 0.8f, 0f);
                    }
                }
                else if (confiscatedSkill == 1 && confiscatedT > 0f)
                {
                    if (_lockWarnCd <= 0f)
                    {
                        _lockWarnCd = 0.75f;
                        Emit("feedback", "⚖️ [E] 灶「开」已被日车没收！剩余 " + (int)Math.Ceiling(confiscatedT) + "s", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                        Emit("sfx", "blip", sukunaX, sukunaY, sukunaZ, 0.8f, 0f);
                    }
                }
                else if (sukunaCe < FUGA_CE_COST)
                {
                    if (_lockWarnCd <= 0f)
                    {
                        _lockWarnCd = 0.75f;
                        Emit("feedback", "咒力不足！发动灶「开」需消耗 100 点咒力", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                        Emit("sfx", "blip", sukunaX, sukunaY, sukunaZ, 0.8f, 0f);
                    }
                }
                else
                {
                sukunaCe = Math.Max(0f, sukunaCe - FUGA_CE_COST);
                cdFuga = 9.0f;
                fugaChargeT = 0.55f;
                ComputeAimDir(camYaw, out fugaAimX, out fugaAimZ);
                sukunaYaw = (float)Math.Atan2(fugaAimX, fugaAimZ);
                sukunaAtkAnimT = 0.65f;
                sukunaAtkKind = "fuga_charge";
                SetSubtitle("「开」", 1.8f, 0f);
                Emit("fuga_charge", "「开」", sukunaX, sukunaY + 1.5f, sukunaZ, sukunaYaw, 0f);
                Emit("sfx", "changsha_fire", sukunaX, sukunaY, sukunaZ, 1.05f, 0f);
                }
            }

            // Q — 伏魔御厨子 (10s domain, 0.1s ticks: 1x 解 for 0..5s, 2x 解 for 5..10s)
            if (input.domain && cdDomain <= 0f)
            {
                if (shrineDisabled)
                {
                    if (_lockWarnCd <= 0f)
                    {
                        _lockWarnCd = 0.75f;
                        Emit("feedback", "脑部受损，打出「黑闪」后可解锁「伏魔御厨子」", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                        Emit("sfx", "blip", sukunaX, sukunaY, sukunaZ, 0.8f, 0f);
                    }
                }
                else if (sukunaCe < SHRINE_OPEN_MIN_CE)
                {
                    if (_lockWarnCd <= 0f)
                    {
                        _lockWarnCd = 0.75f;
                        Emit("feedback", "咒力不足！需满 1000 点才能展开「伏魔御厨子」（当前 " + (int)Math.Floor(sukunaCe) + "）", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                        Emit("sfx", "blip", sukunaX, sukunaY, sukunaZ, 0.8f, 0f);
                    }
                }
                else
                {
                cdDomain = 22.0f;
                shrineActive = true;
                gojoFallingBlossom = false;
                shrineElapsed = 0f;
                shrineTickAcc = 0f;
                sukunaAtkAnimT = 0.8f;
                sukunaAtkKind = "domain";
                SetSubtitle("「领域展开 · 伏魔御厨子」", 3.2f, 4f);
                Emit("shrine_open", "伏魔御厨子", 0f, 0f, 0f, 0f, ARENA_RADIUS);
                Emit("sfx", "jjk_domain", 0f, 0f, 0f, 0.9f, 0f);
                shake = Math.Max(shake, 0.9f);
                flashRed = 0.45f;

                if (uvClashActive)
                {
                    uvClashActive = false;
                    uvActive = false;
                    Emit("domain_clash_win", "领域对抗成功！「伏魔御厨子」粉碎了「无量空处」！", 0f, 0f, 0f, 0f, 0f);
                    SetSubtitle("领域对抗成功！伏魔御厨子压制了无量空处！", 3.2f, 4f);
                    flashWhite = 0.6f;
                }
                if (phase == ShinjukuPhase.YutaYujiBattle && yutaDomainOpen)
                {
                    yutaDomainSuppressT = 10.0f;
                    jacobChargeT = 0f;
                    hwbActive = false;
                    hwbT = 0f;
                    Emit("yuta_domain_clash", "伏魔御厨子压制「真赝相爱」！中断雅各布天梯 10s！", 0f, 0f, 0f, 10f, 0f);
                    SetSubtitle("领域压制！「伏魔御厨子」中断了「雅各布天梯」！", 3.0f, 4f);
                    flashWhite = 0.5f;
                }
                if (phase == ShinjukuPhase.MiguelLarueBattle && miguelAlive && miguelPrayerActive)
                {
                    miguelPrayerActive = false;
                    miguelPrayerT = 0f;
                    miguelPrayerCd = MIGUEL_PRAYER_CD;
                    miguelStunT = 2.5f;
                    Emit("miguel_domain_panic", "米格尔：「喂！约好了宿傩开不出领域的吧？！」", miguelX, 1.6f, miguelZ, 2.5f, 0f);
                    SetSubtitle("米格尔：「喂！不是说好宿傩开不出领域吗？！」（祈祷歌中断 · 易伤 +30%）", 3.2f, 0f);
                    flashWhite = 0.45f;
                }
                if ((phase == ShinjukuPhase.AwakenedYujiBattle || phase == ShinjukuPhase.TodoYujiBattle) && sukunaOutput < 1.0f)
                {
                    sukunaOutput = 1.0f;
                    Emit("feedback", "伏魔御厨子展开！咒力出力压回 100%！", sukunaX, sukunaY + 1.8f, sukunaZ, 1.0f, 0f);
                }
                if (phase == ShinjukuPhase.TodoYujiBattle)
                    todoSwapCd = Math.Max(todoSwapCd, 1.5f);
                if (phase == ShinjukuPhase.YujoBattle && yujoClashWarnT > 0f)
                {
                    yujoClashWarnT = 0f;
                    yujoClashActiveT = YUJO_CLASH_ACTIVE;
                    yujoClashDmgAcc = 0f;
                    yujoDomainActive = true;
                    flashWhite = 0.55f;
                    shake = 0.95f;
                    SetSubtitle("篮球领域对拼开始！6 秒内猛攻打碎缩壳结界即可触发术式熔断！", 3.2f, 4f);
                    Emit("yujo_domain_clash_start", "领域对拼！击碎缩壳无量空处！", 0f, 1.8f, 0f, YUJO_CLASH_ACTIVE, 0f);
                }
                }
            }

            // C — 十种影法术 (Summon Mahoraga & Agito)
            if (input.tenShadows && cdTenShadows <= 0f)
            {
                if (heianForm)
                {
                    // Ten Shadows slot removed in Heian form
                }
                else if (tenShadowsDestroyed)
                {
                    if (_lockWarnCd <= 0f)
                    {
                        _lockWarnCd = 0.75f;
                        Emit("feedback", "魔虚罗与嵌合兽·颚吐均已阵亡，无法再次召唤", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                        Emit("sfx", "blip", sukunaX, sukunaY, sukunaZ, 0.8f, 0f);
                    }
                }
                else if (mahoAlive && agitoAlive)
                {
                    Emit("feedback", "魔虚罗与嵌合兽·颚吐已在场作战", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                    Emit("sfx", "blip", sukunaX, sukunaY, sukunaZ, 0.85f, 0f);
                }
                else
                {
                    cdTenShadows = 14.0f;
                    mahoAlive = true;
                    mahoHp = mahoMaxHp;
                    mahoX = sukunaX - 2.6f; mahoY = 0f; mahoZ = sukunaZ + 1.0f;
                    mahoAtkCd = 0.6f;

                    agitoAlive = true;
                    agitoHp = agitoMaxHp;
                    agitoX = sukunaX + 2.8f; agitoY = 0f; agitoZ = sukunaZ + 1.2f;
                    agitoAtkCd = 0.7f;
                    agitoDashCd = 1.6f;

                    adaptBarVisible = true;
                    sukunaAtkAnimT = 0.55f;
                    sukunaAtkKind = "summon";
                    SetSubtitle("「布瑠部、由良由良」—— 魔虚罗 & 嵌合兽·颚吐 现身！", 3.0f, 0f);
                    Emit("ten_shadows_summon", "", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                    Emit("sfx", "jjk_wheel", mahoX, 2.5f, mahoZ, 1.0f, 0f);
                }
            }

            // F — 反转术式 (+50% HP)
            if (input.rct && cdRct <= 0f)
            {
                if (woundedMeguna)
                {
                    if (_lockWarnCd <= 0f)
                    {
                        _lockWarnCd = 0.75f;
                        Emit("feedback", "战损极限状态（1%血），无法回血！", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                        Emit("sfx", "blip", sukunaX, sukunaY, sukunaZ, 0.8f, 0f);
                    }
                }
                else if (finaleLocked1Pct)
                {
                    Emit("feedback", "已濒临极限！请释放「龙鳞、反发、成双之流星」！", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                }
                else if (sukunaCe < RCT_CE_COST)
                {
                    if (_lockWarnCd <= 0f)
                    {
                        _lockWarnCd = 0.75f;
                        Emit("feedback", "咒力不足！反转术式需 ≥ 300 点咒力（当前 " + (int)Math.Floor(sukunaCe) + "）", sukunaX, sukunaY, sukunaZ, 0f, 0f);
                        Emit("sfx", "blip", sukunaX, sukunaY, sukunaZ, 0.8f, 0f);
                    }
                }
                else
                {
                    sukunaCe = Math.Max(0f, sukunaCe - RCT_CE_COST);
                    cdRct = 12.0f;
                    float pct = sukunaHeartWound ? 0.25f : 0.50f;
                    float heal = sukunaMaxHp * pct;
                    sukunaHp = Math.Min(sukunaMaxHp, sukunaHp + heal);
                    string rctLbl = sukunaHeartWound ? ("反转术式(失心泵血) +" + ((int)heal)) : ("反转术式 +" + ((int)heal));
                    Emit("rct_heal", rctLbl, sukunaX, sukunaY + 1.4f, sukunaZ, heal, 0f);
                    Emit("sfx", "heal", sukunaX, sukunaY, sukunaZ, 1.05f, 0f);
                }
            }
        }

        private void UpdateShrine(float dt)
        {
            if (!shrineActive) return;
            sukunaCe = Math.Max(0f, sukunaCe - SHRINE_CE_DRAIN_PER_SEC * dt);
            if (sukunaCe <= 0f)
            {
                shrineActive = false;
                gojoFallingBlossom = false;
                Emit("shrine_close", "", 0f, 0f, 0f, 0f, 0f);
                Emit("feedback", "咒力耗尽，「伏魔御厨子」强制解除！", sukunaX, sukunaY + 1.5f, sukunaZ, 0f, 0f);
                return;
            }
            shrineElapsed += dt;
            shrineTickAcc += dt;

            // At 3.0s of Malevolent Shrine, Gojo triggers 「落花之情」 (immune to Shrine slashes!)
            if (phase == ShinjukuPhase.Battle && shrineElapsed >= 3.0f && !gojoFallingBlossom)
            {
                gojoFallingBlossom = true;
                SetSubtitle("「落花之情」", 3.2f, 1f);
                Emit("falling_blossom_open", "「落花之情」—— 免疫伏魔御厨子斩击！", gojoX, gojoY + 1.4f, gojoZ, 0f, 4.5f);
                Emit("sfx", "jjk_infinity", gojoX, gojoY + 1.4f, gojoZ, 1.2f, 0f);
            }

            // Exact 0.1s ticks: 1x 解 for first 5s, 2x 解 after 5s!
            while (shrineTickAcc >= 0.09999f)
            {
                shrineTickAcc -= 0.1f;
                float dmg = shrineElapsed >= 5.0f ? (DISMANTLE_DMG * 2f) : DISMANTLE_DMG;
                string tag = shrineElapsed >= 5.0f ? "御厨子·捌" : "御厨子·解";
                Emit("shrine_tick", tag, ActiveEnemyX(), 1.3f, ActiveEnemyZ(), dmg, ARENA_RADIUS);
                if (phase == ShinjukuPhase.YujiHigurumaBattle)
                {
                    if (yujiAlive) DamageYuji(dmg, tag);
                    if (higurumaAlive) DamageHiguruma(dmg, tag);
                }
                else if (phase == ShinjukuPhase.YutaYujiBattle)
                {
                    if (yujiAlive) DamageYuji(dmg, tag);
                    if (yutaAlive) DamageYuta(dmg, tag);
                }
                else if (phase == ShinjukuPhase.MiguelLarueBattle)
                {
                    if (miguelAlive) DamageMiguel(dmg, tag);
                    if (larueAlive) DamageLarue(dmg, tag);
                }
                else if (phase == ShinjukuPhase.AwakenedYujiBattle)
                {
                    if (yujiAlive) DamageYuji(dmg, tag);
                    if (chosoAlive) DamageChoso(dmg, tag);
                }
                else if (phase == ShinjukuPhase.TodoYujiBattle)
                {
                    if (yujiAlive) DamageYuji(dmg, tag);
                    if (todoAlive) DamageTodo(dmg, tag);
                }
                else if (phase == ShinjukuPhase.AngelBattle)
                {
                    if (angelAlive) DamageAngel(dmg, tag);
                    if (yujiAlive) DamageYuji(dmg, tag);
                    if (todoAlive) DamageTodo(dmg, tag);
                }
                else
                {
                    DamageActiveEnemy(dmg, tag);
                }
                if (shrineElapsed >= 10.0f) break;
            }

            if (shrineElapsed >= 10.0f)
            {
                shrineActive = false;
                gojoFallingBlossom = false;
                Emit("shrine_close", "", 0f, 0f, 0f, 0f, 0f);
            }
        }

        private void UpdateShikigami(float dt)
        {
            if (mahoAlive)
            {
                // 10% max HP / sec regen
                mahoHp = Math.Min(mahoMaxHp, mahoHp + mahoMaxHp * 0.10f * dt);

                // Adaptation +3% / sec
                if (adaptProgress < 100f)
                {
                    adaptProgress = Math.Min(100f, adaptProgress + (assistMode ? 4.5f : 3.0f) * dt);
                    int step = (int)Math.Floor(adaptProgress / 12.5f);
                    if (step > 8) step = 8;
                    if (step > adaptWheelStep)
                    {
                        adaptWheelStep = step;
                        Emit("wheel_turn", "", mahoX, mahoY + 3.8f, mahoZ, adaptWheelStep, adaptProgress);
                        Emit("sfx", "jjk_wheel", mahoX, mahoY + 3.5f, mahoZ, 1.0f + step * 0.04f, 0f);
                    }
                    if (adaptProgress >= 100f && infinityActive)
                    {
                        infinityActive = false;
                        flashWhite = 0.7f;
                        shake = 0.9f;
                        SetSubtitle("魔虚罗适应完成！五条悟「无下限」已解除！", 4.0f, 0f);
                        Emit("adapt_complete", "魔虚罗适应完成！无下限已解除！", gojoX, gojoY + 1.5f, gojoZ, 0f, 0f);
                        Emit("sfx", "formup", mahoX, mahoY + 2f, mahoZ, 1.1f, 0f);
                    }
                }

                // Chase & slash Gojo with Sword of Extermination
                float dx = gojoX - mahoX, dz = gojoZ - mahoZ;
                float dist = GameMath.Hypot(dx, dz);
                if (dist > 0.05f) mahoYaw = (float)Math.Atan2(dx, dz);
                if (dist > 2.7f)
                {
                    float spd = 9.0f;
                    mahoX += (dx / dist) * spd * dt;
                    mahoZ += (dz / dist) * spd * dt;
                    ClampToArena(ref mahoX, ref mahoZ, 1.0f);
                }
                mahoAtkCd -= dt;
                mahoAnimT = Math.Max(0f, mahoAnimT - dt);
                if (dist <= 3.3f && mahoAtkCd <= 0f)
                {
                    mahoAtkCd = 1.15f;
                    mahoAnimT = 0.42f;
                    Emit("maho_slash", "", gojoX, gojoY + 1.4f, gojoZ, mahoYaw, 0f);
                    Emit("sfx", "jjk_slash", mahoX, mahoY + 1.4f, mahoZ, 0.92f, 0f);
                    DamageGojo(DISMANTLE_DMG, "退魔之剑");
                }
            }

            if (agitoAlive)
            {
                // Agito self-regen 5% / sec + heals Sukuna 1% / sec (unless locked at 1%)
                agitoHp = Math.Min(agitoMaxHp, agitoHp + agitoMaxHp * 0.05f * dt);
                if (!finaleLocked1Pct && sukunaHp > 0f && sukunaHp < SUKUNA_MAX_HP)
                {
                    sukunaHp = Math.Min(SUKUNA_MAX_HP, sukunaHp + SUKUNA_MAX_HP * 0.01f * dt);
                }

                // High-mobility flanking orbit + periodic blink-dash
                agitoOrbitA += dt * 1.65f;
                float desiredX = gojoX + (float)Math.Cos(agitoOrbitA) * 7.8f;
                float desiredZ = gojoZ + (float)Math.Sin(agitoOrbitA) * 7.8f;
                ClampToArena(ref desiredX, ref desiredZ, 1.0f);
                float dx = desiredX - agitoX, dz = desiredZ - agitoZ;
                float dist = GameMath.Hypot(dx, dz);
                agitoDashCd -= dt;
                if (agitoDashCd <= 0f)
                {
                    agitoDashCd = 2.6f;
                    agitoX = desiredX; agitoZ = desiredZ;
                    Emit("agito_dash", "", agitoX, agitoY + 1.2f, agitoZ, 0f, 0f);
                }
                else if (dist > 0.1f)
                {
                    float spd = 12.0f;
                    float step = Math.Min(dist, spd * dt);
                    agitoX += (dx / dist) * step;
                    agitoZ += (dz / dist) * step;
                    ClampToArena(ref agitoX, ref agitoZ, 1.0f);
                }
                agitoYaw = (float)Math.Atan2(gojoX - agitoX, gojoZ - agitoZ);

                // Lightning strike dealing 解 damage
                agitoAtkCd -= dt;
                agitoAnimT = Math.Max(0f, agitoAnimT - dt);
                float gDist = GameMath.Hypot(gojoX - agitoX, gojoZ - agitoZ);
                if (gDist <= 16.5f && agitoAtkCd <= 0f)
                {
                    agitoAtkCd = 1.25f;
                    agitoAnimT = 0.35f;
                    EmitLine("agito_lightning", agitoX, agitoY + 1.9f, agitoZ, gojoX, gojoY + 1.3f, gojoZ, DISMANTLE_DMG);
                    Emit("sfx", "lightning", gojoX, gojoY + 1.3f, gojoZ, 1.1f, 0f);
                    DamageGojo(DISMANTLE_DMG, "颚吐·雷击");
                }
            }
        }

        private bool RollBlackFlash()
        {
            float ch = blackFlashChanceOverride >= 0f ? blackFlashChanceOverride : BLACK_FLASH_CHANCE;
            return ch > 0f && _rng.NextDouble() < ch;
        }

        private bool CanTriggerSukunaBlackFlash(string source)
        {
            if (!string.IsNullOrEmpty(source) && (source.StartsWith("御厨子") || source.StartsWith("伏魔御厨子")))
                return false;
            return RollBlackFlash();
        }

        public void DamageActiveEnemy(float amount, string source)
        {
            if (phase == ShinjukuPhase.KashimoBattle) DamageKashimo(amount, source);
            else if (phase == ShinjukuPhase.YujiHigurumaBattle)
            {
                if (r3LockTarget == 1 && higurumaAlive) DamageHiguruma(amount, source);
                else if (yujiAlive) DamageYuji(amount, source);
                else if (higurumaAlive) DamageHiguruma(amount, source);
            }
            else if (phase == ShinjukuPhase.YutaYujiBattle)
            {
                if (r4LockTarget == 1 && yutaAlive) DamageYuta(amount, source);
                else if (yujiAlive) DamageYuji(amount, source);
                else if (yutaAlive) DamageYuta(amount, source);
            }
            else if (phase == ShinjukuPhase.MakiBattle) DamageMaki(amount, source);
            else if (phase == ShinjukuPhase.KusakabeBattle) DamageKusakabe(amount, source);
            else if (phase == ShinjukuPhase.MiguelLarueBattle)
            {
                if (larueHeartPullT > 0f && larueAlive) DamageLarue(amount, source);
                else if (r7LockTarget == 1 && larueAlive) DamageLarue(amount, source);
                else if (miguelAlive) DamageMiguel(amount, source);
                else if (larueAlive) DamageLarue(amount, source);
            }
            else if (phase == ShinjukuPhase.AwakenedYujiBattle)
            {
                if (r8LockTarget == 1 && chosoAlive) DamageChoso(amount, source);
                else if (yujiAlive) DamageYuji(amount, source);
                else if (chosoAlive) DamageChoso(amount, source);
            }
            else if (phase == ShinjukuPhase.TodoYujiBattle)
            {
                if (r9LockTarget == 1 && todoAlive) DamageTodo(amount, source);
                else if (yujiAlive) DamageYuji(amount, source);
                else if (todoAlive) DamageTodo(amount, source);
            }
            else if (phase == ShinjukuPhase.YujoBattle)
            {
                DamageYujo(amount, source);
            }
            else if (phase == ShinjukuPhase.AngelBattle)
            {
                if (r11LockTarget == 1 && yujiAlive) DamageYuji(amount, source);
                else if (r11LockTarget == 2 && todoAlive) DamageTodo(amount, source);
                else if (angelAlive) DamageAngel(amount, source);
                else if (yujiAlive) DamageYuji(amount, source);
                else if (todoAlive) DamageTodo(amount, source);
            }
            else if (phase == ShinjukuPhase.YujiDomainBattle || phase == ShinjukuPhase.FinaleLastStand)
            {
                DamageYuji(amount, source);
            }
            else DamageGojo(amount, source);
        }

        private void ApplySukunaBlackFlashBonus(ref float amount, ref string source, float fxX, float fxY, float fxZ)
        {
            amount *= 2.0f;
            sukunaCe = sukunaMaxCe;
            if (!woundedMeguna && !finaleLocked1Pct)
                sukunaHp = Math.Min(sukunaMaxHp, sukunaHp + sukunaMaxHp * 0.20f);
            bool restoredOut = false;
            if ((r3Active || r4Active || r5Active || r6Active || r7Active || r8Active || r9Active) && sukunaOutput < 1.0f)
            {
                sukunaOutput = 1.0f;
                restoredOut = true;
            }
            if (sukunaHeartWound)
            {
                sukunaHeartWound = false;
                Emit("feedback", "黑闪修复心跳节奏！[F] 反转术式恢复至 50%！", sukunaX, sukunaY + 1.8f, sukunaZ, 0f, 0f);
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
            string sub = "「黑 闪」！！";
            if (unlockedShrine) sub = "「黑 闪」！！大脑回路修复，已解锁「伏魔御厨子」！";
            else if (restoredOut) sub = "「黑 闪」！！宿傩咒力出力瞬间恢复至 100%！";
            SetSubtitle(sub, (unlockedShrine || restoredOut) ? 2.6f : 1.6f, 4f);
            Emit("black_flash", "宿傩·黑闪", fxX, fxY + 1.5f, fxZ, amount, 0f);
            Emit("sfx", "jjk_black_flash", fxX, fxY + 1.5f, fxZ, 1.0f, 0f);
            source = "黑闪·" + source;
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

        private static float DistPointToSegment(float px, float pz, float ax, float az, float bx, float bz)
        {
            float abx = bx - ax, abz = bz - az;
            float lenSq = abx * abx + abz * abz;
            if (lenSq < 0.0001f) return GameMath.Hypot(px - ax, pz - az);
            float t = ((px - ax) * abx + (pz - az) * abz) / lenSq;
            if (t < 0f) t = 0f;
            else if (t > 1f) t = 1f;
            return GameMath.Hypot(px - (ax + abx * t), pz - (az + abz * t));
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

            if (assistMode) amount *= 0.5f;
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
            if (assistMode) amount *= 0.5f;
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
            if (assistMode) amount *= 0.5f;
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

            if (assistMode) amount *= 0.5f;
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
            if (assistMode) amount *= 0.5f;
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
                    bool angelDefeat = phase == ShinjukuPhase.AngelBattle;
                    phase = ShinjukuPhase.Defeat;
                    phaseT = 0f;
                    Emit("defeat", angelDefeat ? "宿傩败于雅各布天梯与虎杖东堂联手……" : "宿傩败于「神秘农家乐」……", sukunaX, sukunaY, sukunaZ, 0f, 0f);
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

        public void DamageSukunaFromR10(float amount, string source)
        {
            if (phase != ShinjukuPhase.YujoBattle || amount <= 0f) return;
            if (sukunaInvulnT > 0f) return;
            if (assistMode) amount *= 0.5f;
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

            if (assistMode) amount *= 0.5f;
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

            if (assistMode) amount *= 0.5f;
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

        // Damage callbacks can clear the entire projectile list when a hit
        // triggers a finisher. Never erase another projectile at a stale index.
        private bool ConsumeSlash(int index, ShinjukuSlash current)
        {
            if (index >= slashes.Count || slashes[index] != current) return false;
            slashes.RemoveAt(index);
            return true;
        }

        private void UpdateSlashes(float dt)
        {
            for (int i = slashes.Count - 1; i >= 0; i--)
            {
                ShinjukuSlash sl = slashes[i];
                sl.x += sl.vx * dt;
                sl.z += sl.vz * dt;
                sl.life -= dt;

                // Ruin pillar intersection -> building cut sparks (or Fuga detonation!)
                bool hitPillar = false;
                for (int p = 0; p < pillars.Count; p++)
                {
                    ShinjukuRuinPillar pl = pillars[p];
                    if (GameMath.Hypot(sl.x - pl.x, sl.z - pl.z) <= pl.r + sl.r * 0.5f)
                    {
                        hitPillar = true;
                        break;
                    }
                }
                if (hitPillar)
                {
                    if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                    else Emit("building_cut", "", sl.x, sl.y, sl.z, sl.yaw, 0f);
                    if (!ConsumeSlash(i, sl)) return;
                    continue;
                }

                // Active enemy intersection (Gojo / Kashimo / Round 3 & 4 Dual Bosses)
                if (phase == ShinjukuPhase.YujiHigurumaBattle)
                {
                    if (yujiAlive && GameMath.Hypot(sl.x - yujiX, sl.z - yujiZ) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageYuji(sl.dmg, "解");
                        if (!ConsumeSlash(i, sl)) return;
                        continue;
                    }
                    if (higurumaAlive && GameMath.Hypot(sl.x - higuX, sl.z - higuZ) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageHiguruma(sl.dmg, "解");
                        if (!ConsumeSlash(i, sl)) return;
                        continue;
                    }
                }
                else if (phase == ShinjukuPhase.YutaYujiBattle)
                {
                    if (yujiAlive && GameMath.Hypot(sl.x - yujiX, sl.z - yujiZ) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageYuji(sl.dmg, "解");
                        if (!ConsumeSlash(i, sl)) return;
                        continue;
                    }
                    if (yutaAlive && GameMath.Hypot(sl.x - yutaX, sl.z - yutaZ) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageYuta(sl.dmg, "解");
                        if (!ConsumeSlash(i, sl)) return;
                        continue;
                    }
                }
                else if (phase == ShinjukuPhase.MakiBattle)
                {
                    if (makiAlive && GameMath.Hypot(sl.x - makiX, sl.z - makiZ) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else
                        {
                            float castDist = GameMath.Hypot(sukunaX - makiX, sukunaZ - makiZ);
                            if (sl.type == "dismantle" && castDist > MAKI_PARRY_DIST)
                            {
                                makiRangedDismantleHits++;
                                if (makiRangedDismantleHits % MAKI_PARRY_EVERY == 0)
                                {
                                    makiX += 3.2f * _makiStrafeDir;
                                    ClampToArena(ref makiX, ref makiZ, 0.9f);
                                    Emit("maki_parry_dismantle", "看穿斩击！", makiX, 1.5f, makiZ, makiYaw, 0f);
                                    Emit("sfx", "block", makiX, 1.4f, makiZ, 1.25f, 0f);
                                    if (!ConsumeSlash(i, sl)) return;
                                    continue;
                                }
                            }
                            DamageMaki(sl.dmg, "解");
                        }
                        if (!ConsumeSlash(i, sl)) return;
                        continue;
                    }
                }
                else if (phase == ShinjukuPhase.KusakabeBattle)
                {
                    if (sl.type == "dismantle" && kusaSimpleDomainActive && kusaDomainBrokenT <= 0f
                        && kusaInterceptCd <= 0f && kusaInterceptRecoveryT <= 0f
                        && GameMath.Hypot(sl.x - kusaX, sl.z - kusaZ) <= kusaSimpleDomainR)
                    {
                        kusaInterceptCd = 2.2f;
                        kusaInterceptRecoveryT = 0.80f;
                        kusaAnimT = 0.32f;
                        Emit("kusa_auto_intercept", "简易领域·迎击弹开！", kusaX, 1.5f, kusaZ, kusaYaw, 0f);
                        Emit("sfx", "block", kusaX, 1.4f, kusaZ, 1.3f, 0f);
                        if (!ConsumeSlash(i, sl)) return;
                        continue;
                    }
                    if (kusaAlive && GameMath.Hypot(sl.x - kusaX, sl.z - kusaZ) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageKusakabe(sl.dmg, "解");
                        if (!ConsumeSlash(i, sl)) return;
                        continue;
                    }
                }
                else if (phase == ShinjukuPhase.MiguelLarueBattle)
                {
                    if (miguelAlive && GameMath.Hypot(sl.x - miguelX, sl.z - miguelZ) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else
                        {
                            float castDist = GameMath.Hypot(sukunaX - miguelX, sukunaZ - miguelZ);
                            if (sl.type == "dismantle" && miguelPrayerActive && miguelStunT <= 0f && castDist > 6.0f)
                            {
                                miguelDismantleEvadeCount++;
                                if (miguelDismantleEvadeCount % 2 == 0)
                                {
                                    miguelX += 2.4f * _miguelStrafeDir;
                                    ClampToArena(ref miguelX, ref miguelZ, 0.9f);
                                    Emit("miguel_dance_dodge", "祈祷歌 · 舞步回避！", miguelX, 1.5f, miguelZ, miguelYaw, 0f);
                                    Emit("sfx", "dash", miguelX, 1.2f, miguelZ, 1.25f, 0f);
                                    if (!ConsumeSlash(i, sl)) return;
                                    continue;
                                }
                            }
                            DamageMiguel(sl.dmg, "解");
                        }
                        if (!ConsumeSlash(i, sl)) return;
                        continue;
                    }
                    if (larueAlive && GameMath.Hypot(sl.x - larueX, sl.z - larueZ) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageLarue(sl.dmg, "解");
                        if (!ConsumeSlash(i, sl)) return;
                        continue;
                    }
                }
                else if (phase == ShinjukuPhase.AwakenedYujiBattle)
                {
                    if (yujiAlive && GameMath.Hypot(sl.x - yujiX, sl.z - yujiZ) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageYuji(sl.dmg, "解");
                        if (!ConsumeSlash(i, sl)) return;
                        continue;
                    }
                    if (chosoAlive && GameMath.Hypot(sl.x - chosoX, sl.z - chosoZ) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageChoso(sl.dmg, "解");
                        if (!ConsumeSlash(i, sl)) return;
                        continue;
                    }
                }
                else if (phase == ShinjukuPhase.TodoYujiBattle)
                {
                    // Reactive Boogie Woogie Cursed Rock swap against incoming slash/arrow!
                    if (todoAlive && todoSwapCd <= 0.65f && sukunaAdaptedTodoT <= 0f)
                    {
                        if (yujiAlive && GameMath.Hypot(sl.x - yujiX, sl.z - yujiZ) <= 3.4f)
                        {
                            float tx = yujiX, tz = yujiZ;
                            yujiX = todoRockX[0]; yujiZ = todoRockZ[0];
                            todoRockX[0] = tx; todoRockZ[0] = tz;
                            todoSwapCd = TODO_SWAP_CD_HARDCORE;
                            RegisterTodoSwap("todo_projectile_dodge", "不义游戏 · 咒力石换位闪避！", yujiX, yujiZ);
                            if (!ConsumeSlash(i, sl)) return;
                            continue;
                        }
                        if (todoAlive && GameMath.Hypot(sl.x - todoX, sl.z - todoZ) <= 3.4f)
                        {
                            float tx = todoX, tz = todoZ;
                            todoX = todoRockX[0]; todoZ = todoRockZ[0];
                            todoRockX[0] = tx; todoRockZ[0] = tz;
                            todoSwapCd = TODO_SWAP_CD_HARDCORE;
                            RegisterTodoSwap("todo_projectile_dodge", "不义游戏 · 咒力石换位闪避！", todoX, todoZ);
                            if (!ConsumeSlash(i, sl)) return;
                            continue;
                        }
                    }
                    if (yujiAlive && GameMath.Hypot(sl.x - yujiX, sl.z - yujiZ) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageYuji(sl.dmg, "解");
                        if (!ConsumeSlash(i, sl)) return;
                        continue;
                    }
                    if (todoAlive && GameMath.Hypot(sl.x - todoX, sl.z - todoZ) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageTodo(sl.dmg, "解");
                        if (!ConsumeSlash(i, sl)) return;
                        continue;
                    }
                }
                else if (phase == ShinjukuPhase.YujoBattle)
                {
                    if (yujoAlive && GameMath.Hypot(sl.x - yujoX, sl.z - yujoZ) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageYujo(sl.dmg, "解");
                        if (!ConsumeSlash(i, sl)) return;
                        continue;
                    }
                }
                else if (phase == ShinjukuPhase.AngelBattle)
                {
                    if (angelAlive && GameMath.Hypot(sl.x - angelX, sl.z - angelZ) <= sl.r + 1.4f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageAngel(sl.dmg, "解");
                        if (!ConsumeSlash(i, sl)) return;
                        continue;
                    }
                    if (yujiAlive && GameMath.Hypot(sl.x - yujiX, sl.z - yujiZ) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageYuji(sl.dmg, "解");
                        if (!ConsumeSlash(i, sl)) return;
                        continue;
                    }
                    if (todoAlive && GameMath.Hypot(sl.x - todoX, sl.z - todoZ) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageTodo(sl.dmg, "解");
                        if (!ConsumeSlash(i, sl)) return;
                        continue;
                    }
                }
                else if (phase == ShinjukuPhase.YujiDomainBattle || phase == ShinjukuPhase.FinaleLastStand)
                {
                    if (yujiAlive && GameMath.Hypot(sl.x - yujiX, sl.z - yujiZ) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageYuji(sl.dmg, "解");
                        if (!ConsumeSlash(i, sl)) return;
                        continue;
                    }
                }
                else
                {
                    float ex = ActiveEnemyX(), ez = ActiveEnemyZ();
                    if (GameMath.Hypot(sl.x - ex, sl.z - ez) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageActiveEnemy(sl.dmg, "解");
                        if (!ConsumeSlash(i, sl)) return;
                        continue;
                    }
                }

                if (sl.life <= 0f || GameMath.Hypot(sl.x, sl.z) > ARENA_RADIUS + 4f)
                {
                    if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                    if (!ConsumeSlash(i, sl)) return;
                }
            }
        }

        private void DetonateFuga(float x, float y, float z)
        {
            Emit("fuga_explode", "灶「开」", x, y, z, FUGA_DMG, FUGA_RADIUS);
            Emit("sfx", "explode", x, y, z, 0.72f, 0f);
            shake = Math.Max(shake, 1.05f);
            flashRed = Math.Max(flashRed, 0.35f);
            if (phase == ShinjukuPhase.YujiHigurumaBattle)
            {
                if (yujiAlive && GameMath.Hypot(yujiX - x, yujiZ - z) <= FUGA_RADIUS + 1.0f)
                    DamageYuji(FUGA_DMG * SukunaOutgoingMult(), "灶「开」");
                if (higurumaAlive && GameMath.Hypot(higuX - x, higuZ - z) <= FUGA_RADIUS + 1.0f)
                    DamageHiguruma(FUGA_DMG * SukunaOutgoingMult(), "灶「开」");
            }
            else if (phase == ShinjukuPhase.YutaYujiBattle)
            {
                if (yujiAlive && GameMath.Hypot(yujiX - x, yujiZ - z) <= FUGA_RADIUS + 1.0f)
                    DamageYuji(FUGA_DMG * SukunaOutgoingMult(), "灶「开」");
                if (yutaAlive && GameMath.Hypot(yutaX - x, yutaZ - z) <= FUGA_RADIUS + 1.0f)
                    DamageYuta(FUGA_DMG * SukunaOutgoingMult(), "灶「开」");
            }
            else if (phase == ShinjukuPhase.MiguelLarueBattle)
            {
                if (miguelAlive && GameMath.Hypot(miguelX - x, miguelZ - z) <= FUGA_RADIUS + 1.0f)
                    DamageMiguel(FUGA_DMG * SukunaOutgoingMult(), "灶「开」");
                if (larueAlive && GameMath.Hypot(larueX - x, larueZ - z) <= FUGA_RADIUS + 1.0f)
                    DamageLarue(FUGA_DMG * SukunaOutgoingMult(), "灶「开」");
            }
            else if (phase == ShinjukuPhase.AwakenedYujiBattle)
            {
                if (yujiAlive && GameMath.Hypot(yujiX - x, yujiZ - z) <= FUGA_RADIUS + 1.0f)
                    DamageYuji(FUGA_DMG * SukunaOutgoingMult(), "灶「开」");
                if (chosoAlive && GameMath.Hypot(chosoX - x, chosoZ - z) <= FUGA_RADIUS + 1.0f)
                    DamageChoso(FUGA_DMG * SukunaOutgoingMult(), "灶「开」");
            }
            else if (phase == ShinjukuPhase.TodoYujiBattle)
            {
                if (yujiAlive && GameMath.Hypot(yujiX - x, yujiZ - z) <= FUGA_RADIUS + 1.0f)
                    DamageYuji(FUGA_DMG * SukunaOutgoingMult(), "灶「开」");
                if (todoAlive && GameMath.Hypot(todoX - x, todoZ - z) <= FUGA_RADIUS + 1.0f)
                    DamageTodo(FUGA_DMG * SukunaOutgoingMult(), "灶「开」");
            }
            else if (phase == ShinjukuPhase.AngelBattle)
            {
                if (angelAlive && GameMath.Hypot(angelX - x, angelZ - z) <= FUGA_RADIUS + 1.5f)
                    DamageAngel(FUGA_DMG * SukunaOutgoingMult(), "灶「开」");
                if (yujiAlive && GameMath.Hypot(yujiX - x, yujiZ - z) <= FUGA_RADIUS + 1.0f)
                    DamageYuji(FUGA_DMG * SukunaOutgoingMult(), "灶「开」");
                if (todoAlive && GameMath.Hypot(todoX - x, todoZ - z) <= FUGA_RADIUS + 1.0f)
                    DamageTodo(FUGA_DMG * SukunaOutgoingMult(), "灶「开」");
            }
            else if (phase == ShinjukuPhase.YujiDomainBattle || phase == ShinjukuPhase.FinaleLastStand)
            {
                if (yujiAlive && GameMath.Hypot(yujiX - x, yujiZ - z) <= FUGA_RADIUS + 1.0f)
                    DamageYuji(FUGA_DMG * SukunaOutgoingMult(), "灶「开」");
            }
            else if (GameMath.Hypot(ActiveEnemyX() - x, ActiveEnemyZ() - z) <= FUGA_RADIUS + 1.0f)
            {
                DamageActiveEnemy(FUGA_DMG * SukunaOutgoingMult(), "灶「开」");
            }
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

        public void DamageSukuna(float amount, string source, bool isLightning = false)
        {
            if ((phase != ShinjukuPhase.Battle && phase != ShinjukuPhase.KashimoBattle && phase != ShinjukuPhase.YujoBattle) || amount <= 0f) return;
            if (sukunaInvulnT > 0f || finaleLocked1Pct) return;
            if (phase == ShinjukuPhase.YujoBattle)
            {
                DamageSukunaFromR10(amount, source);
                return;
            }
            if (paralyzeT > 0f) amount *= 1.30f; // +30% damage taken while paralyzed!
            if (isLightning)
            {
                lightningStacks++;
                if (lightningStacks >= LIGHTNING_STACKS_MAX)
                {
                    lightningStacks = 0;
                    paralyzeT = PARALYZE_DURATION;
                    Emit("paralyze_start", "麻痹状态！-50%攻 / +30%易伤 (10s)", sukunaX, sukunaY + 1.6f, sukunaZ, PARALYZE_DURATION, 0f);
                    Emit("sfx", "lightning", sukunaX, sukunaY + 1.2f, sukunaZ, 0.85f, 0f);
                }
            }
            if (RollBlackFlash())
            {
                amount *= 2.0f;
                if (phase == ShinjukuPhase.KashimoBattle)
                    kashimoHp = Math.Min(KASHIMO_MAX_HP, kashimoHp + KASHIMO_MAX_HP * 0.20f);
                else
                    gojoHp = Math.Min(GOJO_MAX_HP, gojoHp + GOJO_MAX_HP * 0.20f);
                flashRed = Math.Max(flashRed, 0.80f);
                shake = Math.Max(shake, 1.35f);
                SetSubtitle((phase == ShinjukuPhase.KashimoBattle ? "鹿紫云一" : "五条悟") + "「黑 闪」！！", 1.6f, 4f);
                Emit("black_flash", (phase == ShinjukuPhase.KashimoBattle ? "鹿紫云一" : "五条悟") + "·黑闪", sukunaX, sukunaY + 1.5f, sukunaZ, amount, 0f);
                Emit("sfx", "jjk_black_flash", sukunaX, sukunaY + 1.5f, sukunaZ, 0.92f, 0f);
                source = "黑闪·" + source;
            }
            if (assistMode) amount *= 0.5f;
            sukunaHp = Math.Max(0f, sukunaHp - amount);
            sukunaHitFlashT = 0.18f;
            flashRed = Math.Max(flashRed, 0.38f);
            shake = Math.Max(shake, 0.45f);
            Emit("sukuna_dmg", source, sukunaX, sukunaY + 2.0f, sukunaZ, amount, 0f);
            Emit("sfx", "hurt", sukunaX, sukunaY, sukunaZ, 0.95f, 0f);
            if (sukunaHp <= 0f)
            {
                if (phase == ShinjukuPhase.KashimoBattle && !heianForm)
                {
                    // Trigger 「原身，启动！」: True-Form Heian Sukuna!
                    phase = ShinjukuPhase.HeianTransform;
                    phaseT = 0f;
                    heianForm = true;
                    woundedMeguna = false;
                    damageMult = 2.0f;
                    paralyzeT = 0f;
                    lightningStacks = 0;
                    playerStunT = 0f;
                    worldSlashChantT = 0f;
                    finaleLocked1Pct = false;
                    sukunaMaxHp = SUKUNA_MAX_HP * 2.0f;
                    sukunaHp = sukunaMaxHp;
                    sukunaMaxCe = SUKUNA_MAX_CE;
                    sukunaCe = SUKUNA_MAX_CE;
                    sukunaCeLag = SUKUNA_MAX_CE;
                    sukunaHpLag = sukunaMaxHp;
                    cdRct = 0f; cdWorldSlashZ = 0f; cdFuga = 0f; cdDismantle = 0f; cdCleave = 0f;
                    flashRed = 0.85f;
                    flashWhite = 0.75f;
                    shake = 1.6f;
                    SetSubtitle("「原身，启动！」", 3.2f, 4f);
                    Emit("heian_transform", "原身，启动！", sukunaX, sukunaY + 1.5f, sukunaZ, 0f, 0f);
                    Emit("sfx", "jjk_domain", sukunaX, sukunaY, sukunaZ, 1.1f, 0f);
                    return;
                }
                phase = ShinjukuPhase.Defeat;
                phaseT = 0f;
                Emit("defeat", kashimoActive ? "原身宿傩败于雷神鹿紫云一……" : "宿傩败北……", sukunaX, sukunaY, sukunaZ, 0f, 0f);
            }
        }

        private void SeparateBodies(ref float ax, ref float az, ref float bx, ref float bz, float minDist)
        {
            float dx = bx - ax;
            float dz = bz - az;
            float d = GameMath.Hypot(dx, dz);
            if (d >= minDist) return;
            float nx, nz;
            if (d < 0.001f) { nx = 0f; nz = -1f; d = 0f; }
            else { nx = dx / d; nz = dz / d; }
            float push = (minDist - d) * 0.5f;
            ax -= nx * push;
            az -= nz * push;
            bx += nx * push;
            bz += nz * push;
            ClampToArena(ref ax, ref az, 0.7f);
            ClampToArena(ref bx, ref bz, 0.9f);
        }

        private void ClampToArena(ref float x, ref float z, float pad)
        {
            float d = GameMath.Hypot(x, z);
            float maxR = ARENA_RADIUS - pad;
            if (d > maxR && d > 0.01f)
            {
                x = (x / d) * maxR;
                z = (z / d) * maxR;
            }
        }
    }
}
