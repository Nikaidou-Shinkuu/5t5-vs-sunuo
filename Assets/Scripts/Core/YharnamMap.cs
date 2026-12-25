// Pure C# topology & 4-elevation heightfield for the 11-district Bloodborne-inspired Yharnam map.
// Zero UnityEngine dependency. Exact 1:1 parity with js3d/yharnam_map.js.
using System;
using System.Collections.Generic;

namespace WarGod.Core
{
    public class YharnamDistrict
    {
        public string id, name, sub, music;
        public float minX, maxX, minZ, maxZ;
        public float tpX, tpZ, tpYaw;
    }

    public class ObsBox
    {
        public float minX, maxX, minZ, maxZ;
        public string tag;
        public ObsBox(float x0, float x1, float z0, float z1, string t = "wall")
        {
            minX = x0; maxX = x1; minZ = z0; maxZ = z1; tag = t;
        }
    }

    public class YharnamGateDef : ObsBox
    {
        public string id, name, unlockSide, lockMsg;
        public float x, z, unlockThreshold;
        public YharnamGateDef(string id, string name, float x0, float x1, float z0, float z1, float cx, float cz, string side, float thresh, string msg)
            : base(x0, x1, z0, z1, "gate")
        {
            this.id = id; this.name = name; x = cx; z = cz;
            unlockSide = side; unlockThreshold = thresh; lockMsg = msg;
        }
    }

    public class YharnamRelicDef
    {
        public string id, name, kind, label;
        public float x, z;
        public int color;
        public YharnamRelicDef(string id, string name, float x, float z, string kind, string label, int color)
        {
            this.id = id; this.name = name; this.x = x; this.z = z;
            this.kind = kind; this.label = label; this.color = color;
        }
    }

    public class YharnamEnemySpawn
    {
        public string type, affix, bossTitle;
        public float x, z, aggro, hpMult, dmgMult;
        public bool elite, boss;
        public YharnamEnemySpawn(string type, float x, float z, float aggro, float hpM, float dmgM, bool elite = false, string affix = null, bool boss = false, string bossTitle = null)
        {
            this.type = type; this.x = x; this.z = z; this.aggro = aggro;
            hpMult = hpM; dmgMult = dmgM; this.elite = elite; this.affix = affix;
            this.boss = boss; this.bossTitle = bossTitle;
        }
    }

    public class YharnamCrateSpawn
    {
        public float x, z;
        public string kind;
        public YharnamCrateSpawn(float x, float z, string k) { this.x = x; this.z = z; kind = k; }
    }

    public class YharnamLightAnchor
    {
        public float x, y, z, intensity, distance;
        public int color;
        public YharnamLightAnchor(float x, float y, float z, int c, float intensity, float dist)
        {
            this.x = x; this.y = y; this.z = z; color = c; this.intensity = intensity; distance = dist;
        }
    }

    public struct CollisionResult
    {
        public bool hit;
        public float nx;
        public float nz;
    }

    public static class YharnamMap
    {
        public const float MIN_X = -108f;
        public const float MAX_X = 108f;
        public const float MIN_Z = -212f;
        public const float MAX_Z = 32f;

        public const float SPAWN_X = 0f;
        public const float SPAWN_Z = 18f;
        public const float SPAWN_YAW = GameMath.PI;

        public const float LANTERN_X = 5.2f;
        public const float LANTERN_Z = 15f;

        public static readonly YharnamDistrict[] DISTRICTS = new YharnamDistrict[]
        {
            new YharnamDistrict { id = "clinic_plaza",      name = "亚楠中心 · 提灯高台与吉尔伯特窗",       sub = "约瑟夫卡诊所外庭 · 靠近信使提灯自动回满生命与血瓶", minX = -24,  maxX = 24,  minZ = -6,   maxZ = 32,   tpX = 0,   tpZ = 18,   tpYaw = GameMath.PI, music = "yharnam" },
            new YharnamDistrict { id = "lower_gate_alley",  name = "东侧铁门暗巷 · 暗渠下行入口",             sub = "窄巷通向 -3.6m 深层瘟疫下水道南阶",               minX = 24,   maxX = 48,  minZ = -10,  maxZ = 12,   tpX = 32,  tpZ = 2,    tpYaw = GameMath.PI, music = "street" },
            new YharnamDistrict { id = "kennel_yard",       name = "亚楠猎犬兽栏庭院（西下区）",              sub = "生锈铁笼与血斑犬舍 · 联通提灯广场与枯血喷泉",     minX = -62,  maxX = -24, minZ = -14,  maxZ = 20,   tpX = -34, tpZ = 4,    tpYaw = GameMath.PI * 0.5f, music = "street" },
            new YharnamDistrict { id = "bonfire_boulevard", name = "亚楠中央大道 · 焚兽十字篝火",             sub = "双侧 +2.4m 高架石廊夹峙巨型火刑柱与十字高台",     minX = -28,  maxX = 28,  minZ = -58,  maxZ = -6,   tpX = 0,   tpZ = -18,  tpYaw = GameMath.PI, music = "yharnam" },
            new YharnamDistrict { id = "fountain_plaza",    name = "枯血喷泉广场 · 暗屋捷径门厅",             sub = "重锤巨汉镇守广场 · 北入暗屋长阶直登亚楠大桥",     minX = -46,  maxX = -28, minZ = -58,  maxZ = -14,  tpX = -36, tpZ = -24,  tpYaw = GameMath.PI, music = "street" },
            new YharnamDistrict { id = "dark_house",        name = "亚楠暗屋（双层捷径屋）",                  sub = "沿昏暗木石阶由 0m 攀升至 +4.2m 亚楠大桥西门！",   minX = -46,  maxX = -13, minZ = -84,  maxZ = -58,  tpX = -37, tpZ = -61,  tpYaw = GameMath.PI, music = "crypt" },
            new YharnamDistrict { id = "aqueduct_overlook", name = "高架暗渠俯瞰长廊（+2.4m）",               sub = "西临大桥深渊，东俯视 -3.6m 瘟疫毒河 · 北接大教堂", minX = 13,   maxX = 36,  minZ = -130, maxZ = -58,  tpX = 24,  tpZ = -68,  tpYaw = GameMath.PI, music = "street" },
            new YharnamDistrict { id = "plague_sewer",      name = "亚楠深层地下水道与暗渠（-3.6m 下层）",    sub = "幽绿毒雾河道 · 北端 20m 捷径长阶直登 +4.2m 大教堂", minX = 36,   maxX = 98,  minZ = -142, maxZ = -10,  tpX = 52,  tpZ = -28,  tpYaw = GameMath.PI, music = "crypt" },
            new YharnamDistrict { id = "oedon_graveyard",   name = "奥顿血月墓园与修道院高台（西区）",        sub = "下墓园 0m -> 小教堂祭台 +2.4m -> 西廊桥 +4.2m",   minX = -104, maxX = -46, minZ = -112, maxZ = -16,  tpX = -58, tpZ = -36,  tpYaw = GameMath.PI, music = "graveyard" },
            new YharnamDistrict { id = "great_bridge",      name = "亚楠高架大桥（+4.2m）",                   sub = "62 米哥特双拱石桥 · 圣职员巨兽盘踞桥头",          minX = -13,  maxX = 13,  minZ = -130, maxZ = -58,  tpX = 0,   tpZ = -72,  tpYaw = GameMath.PI, music = "street" },
            new YharnamDistrict { id = "grand_cathedral",   name = "星辰大教堂广场与血月祭坛（+4.2m -> +6.4m）", sub = "74 米双钟塔与玫瑰花窗 · 寄生死骑与血肉古神决战地", minX = -46,  maxX = 46,  minZ = -212, maxZ = -130, tpX = 0,   tpZ = -136, tpYaw = GameMath.PI, music = "cathedral" },
        };

        public static float GetGroundY(float x, float z)
        {
            if (z <= -130f && x >= -46f && x <= 46f)
            {
                if (z <= -190f) return 6.4f;
                if (z <= -178f) return 4.2f + GameMath.Clamp01((-178f - z) / 12f) * 2.2f;
                return 4.2f;
            }
            if (x >= -13f && x <= 13f && z <= -58f && z >= -130f)
            {
                if (z >= -68f) return 2.4f + GameMath.Clamp01((-58f - z) / 10f) * 1.8f;
                return 4.2f;
            }
            if (x >= -46f && x < -13f && z <= -100f && z >= -112f)
            {
                if (x >= -36f) return 4.2f;
                return 2.4f + GameMath.Clamp01((x + 46f) / 10f) * 1.8f;
            }
            if (x >= -46f && x < -13f && z <= -58f && z >= -84f)
            {
                if (z <= -70f) return 4.2f;
                if (x <= -28f) return GameMath.Clamp01((-58f - z) / 12f) * 4.2f;
                return 2.4f;
            }
            if (x > 13f && x <= 36f && z <= -58f && z >= -130f)
            {
                if (z <= -118f) return 2.4f + GameMath.Clamp01((-118f - z) / 12f) * 1.8f;
                return 2.4f;
            }
            if (x >= 36f && x <= 98f && z <= -10f && z >= -142f)
            {
                if (z >= -22f) return -3.6f * GameMath.Clamp01((-10f - z) / 12f);
                if (z <= -138f) return 4.2f;
                if (z <= -118f) return -3.6f + GameMath.Clamp01((-118f - z) / 20f) * 7.8f;
                return -3.6f;
            }
            if (x >= -104f && x <= -46f && z <= -16f && z >= -112f)
            {
                if (z <= -86f) return 2.4f;
                if (z <= -76f) return GameMath.Clamp01((-76f - z) / 10f) * 2.4f;
                return 0f;
            }
            if (z <= -16f && z >= -58f && x >= -28f && x <= 28f)
            {
                if (z <= -50f) return 2.4f;
                if (x >= -13f && x <= 13f && z <= -44f) return GameMath.Clamp01((-44f - z) / 6f) * 2.4f;
                if (x < -13f || x > 13f)
                {
                    if (z >= -24f) return GameMath.Clamp01((-16f - z) / 8f) * 2.4f;
                    return 2.4f;
                }
            }
            return 0f;
        }

        public static readonly ObsBox[] OBSTACLES = new ObsBox[]
        {
            new ObsBox(-112, -104, -214, 34),
            new ObsBox(104, 112, -214, 34),
            new ObsBox(-112, 112, 29, 36),
            new ObsBox(-112, 112, -216, -206),
            new ObsBox(-24, -14, 12, 30),
            new ObsBox(14, 24, 12, 30),
            new ObsBox(-24, -21, -14, -2),
            new ObsBox(21, 24, -10, -2),
            new ObsBox(48, 108, -10, 32),
            new ObsBox(24, 36, -16, -10),
            new ObsBox(-108, -62, -16, 32),
            new ObsBox(-62, -24, 19, 30),
            new ObsBox(-55, -49, 2, 6),
            new ObsBox(-41, -35, -8, -4),
            new ObsBox(-62, -46, -16, -13),
            new ObsBox(-1.9f, 1.9f, -37.2f, -33.4f, "bonfire"),
            new ObsBox(-13.8f, -12.4f, -44, -24, "rail"),
            new ObsBox(12.4f, 13.8f, -44, -24, "rail"),
            new ObsBox(-28.6f, -27.4f, -50, -22, "rail"),
            new ObsBox(27.4f, 28.6f, -58, -16, "rail"),
            new ObsBox(-39.2f, -34.8f, -39.2f, -34.8f, "fountain"),
            new ObsBox(-28.8f, -27.4f, -70, -58),
            new ObsBox(-28.8f, -12.8f, -70.6f, -69.2f, "rail"),
            new ObsBox(-46.8f, -45.4f, -84, -58),
            new ObsBox(-45.4f, -28.0f, -84.6f, -83.2f, "rail"),
            new ObsBox(-104, -98, -112, -16),
            new ObsBox(-104, -46, -116, -111),
            new ObsBox(-46.6f, -45.4f, -100, -84),
            new ObsBox(-86, -82, -96, -92, "pillar"),
            new ObsBox(-62, -58, -96, -92, "pillar"),
            new ObsBox(-72, -68, -44, -40, "tomb"),
            new ObsBox(-88, -84, -58, -54, "tomb"),
            new ObsBox(-56, -52, -52, -48, "tomb"),
            new ObsBox(-46, -13, -112.8f, -111.4f, "rail"),
            new ObsBox(-46, -13, -100.6f, -99.2f, "rail"),
            new ObsBox(-46, -13, -99.2f, -84.6f),
            new ObsBox(35.2f, 36.8f, -130, -58, "rail"),
            new ObsBox(27.4f, 36.0f, -59.2f, -57.8f, "rail"),
            new ObsBox(12.2f, 13.8f, -130, -68, "rail"),
            new ObsBox(-13.8f, -12.2f, -130, -112, "rail"),
            new ObsBox(-13.8f, -12.2f, -100, -84, "rail"),
            new ObsBox(-13.8f, -12.2f, -70, -68, "rail"),
            new ObsBox(98, 108, -144, -8),
            new ObsBox(46, 98, -146, -140),
            new ObsBox(61, 64, -56, -52, "pillar"),
            new ObsBox(61, 64, -92, -88, "pillar"),
            new ObsBox(-108, -46, -212, -112),
            new ObsBox(46, 108, -212, -142),
            new ObsBox(-46, -13, -130.6f, -129.0f, "rail"),
            new ObsBox(-24, -20, -156, -152, "pillar"),
            new ObsBox(20, 24, -156, -152, "pillar"),
            new ObsBox(-24, -20, -172, -168, "pillar"),
            new ObsBox(20, 24, -172, -168, "pillar"),
            new ObsBox(-32, 32, -212, -204),
        };

        public static readonly YharnamGateDef[] GATES = new YharnamGateDef[]
        {
            new YharnamGateDef("kennel_clinic_gate", "兽栏铁门捷径", -24.2f, -22.8f, -2f, 12f, -23.5f, 5f, "west", -23.5f, "铁门从兽栏一侧反锁（经枯血喷泉绕行开启）"),
            new YharnamGateDef("alley_clinic_gate",  "东暗巷铁门捷径", 22.8f, 24.2f, -2f, 12f, 23.5f, 5f, "east", 23.5f, "暗渠铁门从东侧反锁（经高架暗渠/下水道绕回开启）"),
        };

        public static readonly YharnamRelicDef[] RELICS = new YharnamRelicDef[]
        {
            new YharnamRelicDef("relic_kennel",    "猎犬獠牙徽章", -48f, 4f,    "atk",      "+15% 攻击力", 0xff7838),
            new YharnamRelicDef("relic_fountain",  "枯血星辉瓶",   -37f, -46f,  "blessing", "触发 Gemini 娘三选一祝福", 0x78b8ff),
            new YharnamRelicDef("relic_darkhouse", "暗屋炼金瓶囊", -36f, -80f,  "vials",    "最大血瓶 +2 并回满", 0xff3860),
            new YharnamRelicDef("relic_aqueduct",  "高架长廊圣血", 24f,  -90f,  "hp",       "最大生命 +60 并回满", 0x70ff98),
            new YharnamRelicDef("relic_sewer",     "暗渠双星遗物", 78f,  -96f,  "blessing", "触发 Gemini 娘三选一祝福", 0x90a8ff),
            new YharnamRelicDef("relic_oedon",     "奥顿月影瞳石", -86f, -104f, "crit",     "+15% 暴击率 / +25% 暴伤", 0xffd048),
        };

        // 30 sparse high-intensity enemies (26 mobs/elites + 4 horror bosses)
        public static readonly YharnamEnemySpawn[] ENEMIES = new YharnamEnemySpawn[]
        {
            new YharnamEnemySpawn("ghoul",       -9,  5,    16, 2.2f, 1.45f),
            new YharnamEnemySpawn("acolyte",      9,  3,    16, 2.2f, 1.45f),
            new YharnamEnemySpawn("assassin",    34,  0,    16, 2.2f, 1.45f),
            new YharnamEnemySpawn("rat",        -38,  8,    17, 2.2f, 1.45f),
            new YharnamEnemySpawn("rat",        -52, -2,    17, 2.2f, 1.45f),
            new YharnamEnemySpawn("zealot",     -48, 12,    17, 2.2f, 1.45f),
            new YharnamEnemySpawn("ghoul",       -6, -24,   18, 2.2f, 1.45f),
            new YharnamEnemySpawn("acolyte",      7, -28,   18, 2.2f, 1.45f),
            new YharnamEnemySpawn("zealot",       0, -39,   19, 2.2f, 1.45f),
            new YharnamEnemySpawn("archerE",    -20, -34,   20, 2.2f, 1.45f),
            new YharnamEnemySpawn("juggernaut", -36, -34,   18, 2.6f, 1.55f, true, "shielded"),
            new YharnamEnemySpawn("archerE",    -32, -49,   19, 2.2f, 1.45f),
            new YharnamEnemySpawn("assassin",   -37, -64,   16, 2.2f, 1.45f),
            new YharnamEnemySpawn("knight",     -36, -77,   18, 2.6f, 1.55f, true, "flame"),
            new YharnamEnemySpawn("archerE",     24, -76,   20, 2.2f, 1.45f),
            new YharnamEnemySpawn("knight",      24, -104,  20, 2.6f, 1.55f, true, "swift"),
            new YharnamEnemySpawn("doctor",      50, -36,   18, 2.2f, 1.45f),
            new YharnamEnemySpawn("spitter",     74, -56,   19, 2.2f, 1.45f),
            new YharnamEnemySpawn("juggernaut",  56, -86,   19, 2.6f, 1.55f, true, "vampiric"),
            new YharnamEnemySpawn("bomber",      68, -110,  19, 2.2f, 1.45f),
            new YharnamEnemySpawn("skeleton",   -62, -32,   18, 2.2f, 1.45f),
            new YharnamEnemySpawn("bat",        -82, -52,   19, 2.2f, 1.45f),
            new YharnamEnemySpawn("necro",      -66, -68,   19, 2.2f, 1.45f),
            new YharnamEnemySpawn("priest",     -74, -98,   26, 2.5f, 1.50f, false, null, true, "大祭司·维克多（奥顿血肉教皇）"),
            new YharnamEnemySpawn("knight",       0, -86,   20, 2.6f, 1.55f, true, "flame"),
            new YharnamEnemySpawn("butcher",      0, -118,  27, 2.5f, 1.50f, false, null, true, "屠夫·格罗姆（大桥圣职员血肉巨兽）"),
            new YharnamEnemySpawn("knight",       0, -144,  20, 2.2f, 1.45f),
            new YharnamEnemySpawn("warlock",     26, -152,  20, 2.2f, 1.45f),
            new YharnamEnemySpawn("dreadknight",-12, -160,  28, 2.5f, 1.50f, false, null, true, "恐惧死骑（大教堂血肉寄生骑士长）"),
            new YharnamEnemySpawn("mother",       0, -198,  29, 2.5f, 1.50f, false, null, true, "圣母·伊莎贝拉（血月星辰血肉古神）"),
        };

        public static readonly YharnamCrateSpawn[] CRATES = new YharnamCrateSpawn[]
        {
            new YharnamCrateSpawn(-12, 10, "crate"), new YharnamCrateSpawn(12, 9, "barrel"),
            new YharnamCrateSpawn(31, 6, "barrel"),  new YharnamCrateSpawn(-46, 14, "crate"),
            new YharnamCrateSpawn(-56, -4, "barrel"),new YharnamCrateSpawn(-21, -26, "crate"),
            new YharnamCrateSpawn(21, -26, "barrel"),new YharnamCrateSpawn(-32, -42, "crate"),
            new YharnamCrateSpawn(-41, -72, "barrel"),new YharnamCrateSpawn(22, -88, "crate"),
            new YharnamCrateSpawn(48, -26, "barrel"),new YharnamCrateSpawn(82, -64, "crate"),
            new YharnamCrateSpawn(76, -102, "barrel"),new YharnamCrateSpawn(-64, -24, "crate"),
            new YharnamCrateSpawn(-90, -74, "barrel"),new YharnamCrateSpawn(-9, -78, "crate"),
            new YharnamCrateSpawn(9, -98, "barrel"), new YharnamCrateSpawn(-32, -140, "crate"),
            new YharnamCrateSpawn(32, -140, "barrel"),new YharnamCrateSpawn(-28, -192, "crate"),
            new YharnamCrateSpawn(28, -192, "barrel"),
        };

        public static readonly YharnamLightAnchor[] LIGHTS = new YharnamLightAnchor[]
        {
            new YharnamLightAnchor(5.2f, 2.8f, 15f,    0x70f0ff, 3.2f, 18f),
            new YharnamLightAnchor(-14f, 3.4f, 14f,    0xff3b28, 3.5f, 18f),
            new YharnamLightAnchor(0f,   4.8f, -35f,   0xff5418, 6.0f, 34f),
            new YharnamLightAnchor(-20f, 5.8f, -34f,   0xffa448, 2.8f, 22f),
            new YharnamLightAnchor(20f,  5.8f, -34f,   0xffa448, 2.8f, 22f),
            new YharnamLightAnchor(-37f, 4.2f, -37f,   0xff6840, 3.0f, 22f),
            new YharnamLightAnchor(52f,  1.2f, -42f,   0x64f060, 4.0f, 26f),
            new YharnamLightAnchor(74f,  1.2f, -84f,   0x64f060, 4.0f, 26f),
            new YharnamLightAnchor(-74f, 7.0f, -98f,   0x80a8ff, 4.2f, 28f),
            new YharnamLightAnchor(0f,   8.8f, -112f,  0xff5a28, 4.5f, 28f),
            new YharnamLightAnchor(0f,   14.0f,-198f,  0xff2848, 6.5f, 40f),
        };

        public static YharnamDistrict GetDistrict(float x, float z)
        {
            for (int i = 0; i < DISTRICTS.Length; i++)
            {
                YharnamDistrict d = DISTRICTS[i];
                if (x >= d.minX && x <= d.maxX && z >= d.minZ && z <= d.maxZ) return d;
            }
            return DISTRICTS[3];
        }

        public static CollisionResult ResolveCircleObstacles(ref float x, ref float z, float r, IList<ObsBox> obstacles)
        {
            CollisionResult res = new CollisionResult { hit = false, nx = 0f, nz = 0f };
            if (obstacles == null || obstacles.Count == 0) return res;
            float accNx = 0f, accNz = 0f;
            for (int i = 0; i < obstacles.Count; i++)
            {
                ObsBox b = obstacles[i];
                float cx = x < b.minX ? b.minX : (x > b.maxX ? b.maxX : x);
                float cz = z < b.minZ ? b.minZ : (z > b.maxZ ? b.maxZ : z);
                float dx = x - cx, dz = z - cz;
                float d2 = dx * dx + dz * dz;
                if (d2 < r * r)
                {
                    res.hit = true;
                    if (d2 > 1e-6f)
                    {
                        float d = (float)Math.Sqrt(d2);
                        float push = r - d;
                        float nx = dx / d, nz = dz / d;
                        x += nx * push; z += nz * push;
                        accNx += nx; accNz += nz;
                    }
                    else
                    {
                        float dl = Math.Abs(x - b.minX), dr = Math.Abs(b.maxX - x);
                        float dn = Math.Abs(z - b.minZ), ds = Math.Abs(b.maxZ - z);
                        float m = Math.Min(Math.Min(dl, dr), Math.Min(dn, ds));
                        if (m == dl) { x = b.minX - r; accNx -= 1f; }
                        else if (m == dr) { x = b.maxX + r; accNx += 1f; }
                        else if (m == dn) { z = b.minZ - r; accNz -= 1f; }
                        else { z = b.maxZ + r; accNz += 1f; }
                    }
                }
            }
            if (res.hit)
            {
                float len = GameMath.Hypot(accNx, accNz);
                if (len < 1e-5f) len = 1f;
                res.nx = accNx / len;
                res.nz = accNz / len;
            }
            return res;
        }
    }
}
