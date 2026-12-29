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
        IfEndingOutro = 46,
        MarvelPhoneCutscene = 47,
        MarvelBattle = 48,
        MarvelFinisherOutro = 49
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
        public bool skipCutscene;   // Space to skip YujiDomainIntro (3B)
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

    public partial class ShinjukuEngine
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

            ResetMarvelFields();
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

        public List<ShinjukuEvent> DrainEvents()
        {
            if (_events.Count == 0) return null;
            List<ShinjukuEvent> copy = new List<ShinjukuEvent>(_events);
            _events.Clear();
            return copy;
        }

        public float DistSukunaGojo()
        {
            if (IsMarvelPhase())
                return GameMath.Hypot(bossSukunaX - spideyX, bossSukunaZ - spideyZ);
            return GameMath.Hypot(ActiveEnemyX() - sukunaX, ActiveEnemyZ() - sukunaZ);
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
            marvelActive = false; marvelDomainActive = false; spideyClownForm = false;
            dogGuardAlive = false; narratorAlive = false; mjSpideyAlive = false;
            bossSukunaShrineActive = false; bossSukunaShrinePermDisabled = false;
            marvelPoopFaceActive = false; marvelPoisonT = 0f;
            marvelAntManT = 0f; marvelAntManAppearT = 0f; marvelSukunaWebT = 0f;
            marvelRaccoons.Clear(); marvelWebShots.Clear();
            orbs.Clear(); slashes.Clear();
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
            if (IsMarvelPhase()) return bossSukunaX;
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
            if (IsMarvelPhase()) return bossSukunaZ;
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
            if (IsMarvelPhase()) return bossSukunaMaxHp;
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
            if (phase == ShinjukuPhase.MarvelPhoneCutscene)
            {
                UpdateMarvelPhoneCutscene(dt, input);
                return;
            }
            if (phase == ShinjukuPhase.MarvelBattle)
            {
                UpdateMarvelBattle(dt, input, camYaw);
                return;
            }
            if (phase == ShinjukuPhase.MarvelFinisherOutro)
            {
                UpdateMarvelFinisherOutro(dt);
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
            UpdateSlashes(dt);
            UpdateOrbs(dt);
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
