// Pure C# core configuration and data (zero UnityEngine dependency).
// Compatible with both .NET Framework 4.0 (C# 5.0) and Unity 2022.3 LTS (C# 9.0).
using System;
using System.Collections.Generic;

namespace WarGod.Core
{
    public static class GameMath
    {
        public const float PI = 3.14159265358979f;
        public const float TAU = 6.28318530717958f;
        private static readonly Random _rng = new Random();

        public static float Clamp(float v, float a, float b) { return v < a ? a : (v > b ? b : v); }
        public static int ClampInt(int v, int a, int b) { return v < a ? a : (v > b ? b : v); }
        public static float Lerp(float a, float b, float t) { return a + (b - a) * t; }
        public static float Rand(float a, float b) { return a + (float)_rng.NextDouble() * (b - a); }
        public static int RandInt(int a, int b) { return a + _rng.Next(Math.Max(1, b - a + 1)); }
        public static T Choose<T>(IList<T> arr) { return arr[_rng.Next(arr.Count)]; }
        public static float Hypot(float x, float z) { return (float)Math.Sqrt(x * x + z * z); }
        public static float DistXZ(float x1, float z1, float x2, float z2) { return Hypot(x1 - x2, z1 - z2); }
        public static float AngleDiff(float a, float b)
        {
            float d = b - a;
            while (d > PI) d -= TAU;
            while (d < -PI) d += TAU;
            return d;
        }
        public static float Clamp01(float t) { return t < 0f ? 0f : (t > 1f ? 1f : t); }
    }

    public sealed class MulberryRng
    {
        private uint _s;
        public MulberryRng(int seed) { _s = (uint)seed; }
        public float Next()
        {
            _s = unchecked(_s + 0x6D2B79F5u);
            uint t = _s;
            t = unchecked((t ^ (t >> 15)) * (1u | t));
            t = unchecked(t ^ (t + unchecked((t ^ (t >> 7)) * (61u | t))));
            return (t ^ (t >> 14)) / 4294967296f;
        }
    }

    public static class GameConst
    {
        public const float GRAV = -32f;
        public const float ARENA_RADIUS = 22f;
        public const float ARENA_PLAY_RADIUS = 21.1f;
        public const float STORY_Z_MIN = -5.2f;
        public const float STORY_Z_MAX = 5.2f;
        public const int ENDLESS_BLESSING_KILLS = 12;
        public const int REROLLS_START = 2;
        public const float SUMMON_DURATION = 38f;
        public const float SUMMON_CD_STORY = 55f;
        public const float SUMMON_CD_ENDLESS = 34f;
        public const int ENDLESS_HEARTS = 3;
        public const int MAX_ACTIVE_DOGS = 6;
    }

    public class HeroFormDef
    {
        public string id, name, unlockText;
        public int minAge;
        public float height, radius, swordLen, reach, jumpVel, moveSpeed;
    }

    public class MoveDef
    {
        public string name, key, next;
        public float dur, actStart, actEnd, mult, multi, kb, kby, stun, reach, arc, lunge, shake, hitstop, move, rage, cd, spawnAt;
        public bool hasAct, area, gb, heavy;
    }

    public class DiffDef
    {
        public string name;
        public float hp, dmg, spd, score;
        public int tokens;
    }

    public class SpeakerDef
    {
        public string id, name, color, tag, portrait;
    }

    public class EnemyDef
    {
        public string id, name, ai;
        public float hp, dmg, speed, radius, height, scale, range, windup, active, recover, cdMin, cdMax, kb, lunge, poise, keepMin, keepMax;
        public bool eliteAllowed, reassemble, light, block, hover, fly, boss;
        public int ageValue;
    }

    public class EliteAffixDef
    {
        public string id, label, color;
        public int hex;
        public float hpMult, spdMult, dmgMult, scaleMult, shieldRatio;
    }

    public class RarityMetaDef
    {
        public string label, color;
        public int weight;
    }

    public class BlessingDef
    {
        public string id, name, icon, category, rarity, color, desc, shortDesc;
        public int maxStack;
    }

    public class SynergyDef
    {
        public string id, name, icon, color, desc;
        public string[] req;
    }

    public class BiomeDef
    {
        public string id, name, sub, floorA, floorB, ambType;
        public int skyTop, skyBot, fogColor, accentHex, ambientLight, moonColor;
        public float fogDensity;
    }

    public class QualityPresetDef
    {
        public string id, name, desc, shadows, modelDetail;
        public int qualityIndex, shadowSize, dynamicLights;
        public bool bloom, envReflect, volumetric;
        public float particleMult;
    }

    public class DialogLine
    {
        public string who, text;
        public DialogLine(string w, string t) { who = w; text = t; }
    }

    public class StageDef
    {
        public string id, name, sub, theme, music;
        public float len;
        public float[] crates;
        public string bossType;
        public string bossTitle;
        public DialogLine[] intro;
        public DialogLine[] after;
    }

    public class RankDef
    {
        public int minScore;
        public string letter, title, color;
    }

    public class CameraPresetDef
    {
        public string id, name;
        public bool fps;
        public float offX, offY, offZ, lookY;
    }

    public class MetaUpgradeState
    {
        public const int MAX_LV = 5;
        public int atkLv, hpLv, vialLv, rerollLv, ageLv, echoLv;

        public static int GetCost(int lv)
        {
            if (lv >= MAX_LV) return 0;
            return 120 + lv * 140;
        }
    }

    public static class GameConfig
    {
        public static readonly HeroFormDef[] FORMS = new HeroFormDef[]
        {
            new HeroFormDef { id = "baby", name = "婴儿", minAge = 0, height = 1.15f, radius = 0.48f, swordLen = 2.25f, reach = 2.85f, jumpVel = 12.8f, moveSpeed = 7.4f, unlockText = "" },
            new HeroFormDef { id = "child", name = "幼年", minAge = 8, height = 1.48f, radius = 0.54f, swordLen = 2.60f, reach = 3.20f, jumpVel = 13.4f, moveSpeed = 8.0f, unlockText = "解锁技能：升龙斩 [I]" },
            new HeroFormDef { id = "teen", name = "少年", minAge = 20, height = 1.78f, radius = 0.60f, swordLen = 2.95f, reach = 3.55f, jumpVel = 14.0f, moveSpeed = 8.6f, unlockText = "解锁技能：裂空剑气 [O]" },
            new HeroFormDef { id = "knight", name = "披甲剑士", minAge = 40, height = 2.10f, radius = 0.68f, swordLen = 3.35f, reach = 4.05f, jumpVel = 14.5f, moveSpeed = 9.2f, unlockText = "解锁：第四段连斩 · 重甲减伤 20%" },
        };

        public static readonly float[] STAGE_MULT = new float[] { 1.0f, 1.08f, 1.16f, 1.24f, 1.35f };

        public static readonly Dictionary<string, MoveDef> MOVES = new Dictionary<string, MoveDef>
        {
            { "light1", new MoveDef { name = "light1", dur = 0.34f, hasAct = true, actStart = 0.08f, actEnd = 0.20f, mult = 1.0f, kb = 4.8f, kby = 2.0f, stun = 0.34f, reach = 1.02f, arc = 1.25f, next = "light2", rage = 5f } },
            { "light2", new MoveDef { name = "light2", dur = 0.34f, hasAct = true, actStart = 0.08f, actEnd = 0.20f, mult = 1.15f, kb = 5.5f, kby = 2.4f, stun = 0.34f, reach = 1.08f, arc = 1.32f, next = "light3", rage = 6f } },
            { "light3", new MoveDef { name = "light3", dur = 0.48f, hasAct = true, actStart = 0.13f, actEnd = 0.27f, mult = 1.65f, kb = 10.5f, kby = 6.2f, stun = 0.55f, reach = 1.20f, arc = 1.35f, next = "light4", lunge = 7.5f, shake = 0.38f, rage = 8f } },
            { "light4", new MoveDef { name = "light4", dur = 0.60f, hasAct = true, actStart = 0.12f, actEnd = 0.44f, mult = 0.95f, multi = 0.12f, kb = 11.2f, kby = 8.2f, stun = 0.60f, reach = 1.28f, arc = GameMath.PI, area = true, shake = 0.50f, rage = 5f, move = 0.40f } },
            { "air",    new MoveDef { name = "air",    dur = 0.42f, hasAct = true, actStart = 0.05f, actEnd = 0.30f, mult = 1.20f, multi = 0.13f, kb = 5.2f, kby = 4.0f, stun = 0.40f, reach = 1.12f, arc = 1.45f, rage = 5f } },
            { "heavy",  new MoveDef { name = "heavy",  dur = 0.74f, hasAct = true, actStart = 0.34f, actEnd = 0.48f, mult = 2.65f, kb = 13.5f, kby = 9.0f, stun = 0.85f, reach = 1.30f, arc = 1.50f, gb = true, heavy = true, shake = 0.80f, hitstop = 0.09f, rage = 12f } },
            { "whirl",  new MoveDef { name = "whirl",  key = "U", cd = 6.5f, dur = 0.90f, hasAct = true, actStart = 0.06f, actEnd = 0.84f, mult = 0.55f, multi = 0.13f, kb = 6.2f, kby = 3.0f, stun = 0.32f, reach = 1.35f, arc = GameMath.PI, area = true, move = 0.60f, rage = 3f } },
            { "rise",   new MoveDef { name = "rise",   key = "I", cd = 5.0f, dur = 0.60f, hasAct = true, actStart = 0.04f, actEnd = 0.32f, mult = 2.0f, kb = 4.5f, kby = 13.5f, stun = 1.0f, reach = 1.15f, arc = 1.45f, gb = true, shake = 0.50f, rage = 9f } },
            { "wave",   new MoveDef { name = "wave",   key = "O", cd = 3.8f, dur = 0.48f, hasAct = false, spawnAt = 0.16f, rage = 5f } },
            { "ult",    new MoveDef { name = "ult",    dur = 1.25f, hasAct = false, spawnAt = 0.64f } },
        };

        public static readonly DiffDef[] DIFFS = new DiffDef[]
        {
            new DiffDef { name = "简单", hp = 0.75f, dmg = 0.62f, tokens = 2, spd = 0.92f, score = 0.75f },
            new DiffDef { name = "普通", hp = 1.00f, dmg = 1.00f, tokens = 3, spd = 1.00f, score = 1.00f },
            new DiffDef { name = "困难", hp = 1.28f, dmg = 1.35f, tokens = 4, spd = 1.10f, score = 1.35f },
            new DiffDef { name = "噩梦", hp = 1.65f, dmg = 1.80f, tokens = 5, spd = 1.20f, score = 1.75f },
        };

        public static readonly Dictionary<string, SpeakerDef> SPEAKERS = new Dictionary<string, SpeakerDef>
        {
            { "hero",     new SpeakerDef { id = "hero",     name = "阿瑞克",       color = "#ffd040", tag = "襁褓战神", portrait = "hero" } },
            { "narr",     new SpeakerDef { id = "narr",     name = "",             color = "#d8c8b0", tag = "",         portrait = "narr" } },
            { "sys",      new SpeakerDef { id = "sys",      name = "系统提示",     color = "#80d8ff", tag = "提示",     portrait = "sys" } },
            { "acolyte",  new SpeakerDef { id = "acolyte",  name = "邪教侍僧",     color = "#ff7070", tag = "教团",     portrait = "acolyte" } },
            { "elder",    new SpeakerDef { id = "elder",    name = "仪式长老",     color = "#e0c050", tag = "教团",     portrait = "elder" } },
            { "butcher",  new SpeakerDef { id = "butcher",  name = "屠夫·格罗姆",  color = "#e0a060", tag = "首领",     portrait = "butcher" } },
            { "keeper",   new SpeakerDef { id = "keeper",   name = "守墓老人",     color = "#c8c8d0", tag = "NPC",      portrait = "keeper" } },
            { "claude",   new SpeakerDef { id = "claude",   name = "Claude娘",     color = "#ff9a70", tag = "云端彩蛋", portrait = "claude" } },
            { "wangwang", new SpeakerDef { id = "wangwang", name = "汪汪警卫",     color = "#60c8ff", tag = "召唤伙伴", portrait = "wangwang" } },
            { "lecturer", new SpeakerDef { id = "lecturer", name = "讲解师",       color = "#78e068", tag = "召唤伙伴", portrait = "lecturer" } },
            { "priest",   new SpeakerDef { id = "priest",   name = "大祭司·维克多", color = "#ffe080", tag = "首领",     portrait = "priest" } },
            { "mother",   new SpeakerDef { id = "mother",   name = "圣母·伊莎贝拉", color = "#ff6080", tag = "终极首领", portrait = "mother" } },
        };

        public static readonly string[] CLAUDE_LINES = new string[]
        {
            "嗨，我是从云端降临的 Claude娘！",
            "送你两位超强伙伴：汪汪警卫 与 绿军装光头讲解师！",
            "汪汪警卫能召唤含剑狗冲锋，讲解师会释放「长沙火」与「黄河水」！",
            "水火交汇还能引爆「水火蒸腾」！按下 [C] 即可召唤他们参战～",
        };

        public static readonly string[] ENDLESS_BLESSING_QUOTES = new string[]
        {
            "击杀达标啦！Gemini 与 Claude娘为你准备了三份祝福～",
            "闻到「长沙火」和「黄河水」的味道了！选一份新祝福让战场更炸裂吧～",
            "双星启示已降临！凑齐对应祝福还能觉醒隐藏【羁绊】哦！",
            "又变强了一大截！记得善用 [G] 枪反破防与 [H] 血瓶续航！",
        };

        public static readonly Dictionary<string, EnemyDef> EDEFS = new Dictionary<string, EnemyDef>
        {
            { "acolyte",     new EnemyDef { id = "acolyte",     name = "邪教侍僧",            hp = 56,   dmg = 10, speed = 4.1f, radius = 0.52f, height = 1.78f, scale = 1.00f, ai = "melee",       range = 1.9f,  windup = 0.44f, active = 0.16f, recover = 0.58f, cdMin = 0.8f,  cdMax = 1.6f, kb = 5.5f,  lunge = 4.2f, eliteAllowed = true } },
            { "ghoul",       new EnemyDef { id = "ghoul",       name = "瘟疫行尸",            hp = 82,   dmg = 12, speed = 2.8f, radius = 0.54f, height = 1.72f, scale = 1.00f, ai = "melee",       range = 1.85f, windup = 0.62f, active = 0.20f, recover = 0.68f, cdMin = 1.0f,  cdMax = 1.8f, kb = 4.8f,  lunge = 6.8f, eliteAllowed = true } },
            { "skeleton",    new EnemyDef { id = "skeleton",    name = "复生骸骨",            hp = 72,   dmg = 13, speed = 4.2f, radius = 0.50f, height = 1.76f, scale = 1.00f, ai = "melee",       range = 2.1f,  windup = 0.46f, active = 0.16f, recover = 0.55f, cdMin = 0.8f,  cdMax = 1.5f, kb = 5.5f,  lunge = 4.8f, reassemble = true, eliteAllowed = true } },
            { "doctor",      new EnemyDef { id = "doctor",      name = "鸟嘴医生",            hp = 64,   dmg = 13, speed = 3.6f, radius = 0.52f, height = 1.86f, scale = 1.00f, ai = "ranged",      keepMin = 7.5f, keepMax = 12.5f, windup = 0.60f, active = 0.20f, recover = 0.50f, cdMin = 2.1f, cdMax = 3.0f, kb = 4.0f, eliteAllowed = true } },
            { "rat",         new EnemyDef { id = "rat",         name = "瘟疫鼠",              hp = 26,   dmg = 7,  speed = 6.4f, radius = 0.45f, height = 0.68f, scale = 1.00f, ai = "rat",         range = 3.1f,  windup = 0.32f, active = 0.25f, recover = 0.48f, cdMin = 0.6f,  cdMax = 1.3f, kb = 3.8f,  light = true } },
            { "zealot",      new EnemyDef { id = "zealot",      name = "狂信徒",              hp = 175,  dmg = 20, speed = 3.5f, radius = 0.72f, height = 2.35f, scale = 1.28f, ai = "charger",     range = 2.7f,  windup = 0.68f, active = 0.20f, recover = 0.78f, cdMin = 1.3f,  cdMax = 2.2f, kb = 9.5f,  poise = 0.22f, eliteAllowed = true } },
            { "bomber",      new EnemyDef { id = "bomber",      name = "献祭者",              hp = 44,   dmg = 32, speed = 5.8f, radius = 0.52f, height = 1.74f, scale = 1.00f, ai = "bomber",      range = 2.3f,  windup = 0.75f, active = 0.10f, recover = 0.20f, cdMin = 0.5f,  cdMax = 0.8f, kb = 9.0f } },
            { "knight",      new EnemyDef { id = "knight",      name = "邪教骑士",            hp = 155,  dmg = 18, speed = 3.0f, radius = 0.64f, height = 2.05f, scale = 1.08f, ai = "shield",      range = 2.35f, windup = 0.55f, active = 0.16f, recover = 0.80f, cdMin = 1.0f,  cdMax = 1.8f, kb = 8.2f,  block = true, poise = 0.28f, eliteAllowed = true } },
            { "warlock",     new EnemyDef { id = "warlock",     name = "深渊术士",            hp = 88,   dmg = 15, speed = 3.1f, radius = 0.54f, height = 1.92f, scale = 1.00f, ai = "caster",      keepMin = 8.5f, keepMax = 14.5f, windup = 0.74f, active = 0.20f, recover = 0.60f, cdMin = 2.2f, cdMax = 3.2f, kb = 5.0f, hover = true, eliteAllowed = true } },
            { "bat",         new EnemyDef { id = "bat",         name = "血蝠",                hp = 40,   dmg = 11, speed = 5.8f, radius = 0.48f, height = 0.85f, scale = 1.15f, ai = "flyer",       range = 8.5f,  windup = 0.45f, active = 0.65f, recover = 0.75f, cdMin = 1.4f,  cdMax = 2.4f, kb = 5.0f,  fly = true, light = true } },
            { "archerE",     new EnemyDef { id = "archerE",     name = "瘟疫弩手",            hp = 74,   dmg = 16, speed = 3.8f, radius = 0.52f, height = 1.82f, scale = 1.00f, ai = "crossbow",    keepMin = 9.0f, keepMax = 15.0f, windup = 0.72f, active = 0.15f, recover = 0.55f, cdMin = 2.0f, cdMax = 2.9f, kb = 5.5f, eliteAllowed = true } },
            { "necro",       new EnemyDef { id = "necro",       name = "寒霜死灵师",          hp = 118,  dmg = 16, speed = 2.9f, radius = 0.56f, height = 1.98f, scale = 1.06f, ai = "necro",       keepMin = 8.0f, keepMax = 14.0f, windup = 0.80f, active = 0.20f, recover = 0.65f, cdMin = 2.5f, cdMax = 3.6f, kb = 5.2f, hover = true, eliteAllowed = true } },
            { "juggernaut",  new EnemyDef { id = "juggernaut",  name = "铁甲巨锤兵",          hp = 280,  dmg = 26, speed = 2.5f, radius = 0.92f, height = 2.65f, scale = 1.45f, ai = "juggernaut",  range = 3.1f,  windup = 0.82f, active = 0.22f, recover = 0.95f, cdMin = 1.5f,  cdMax = 2.4f, kb = 12.0f, poise = 0.32f, eliteAllowed = true } },
            { "assassin",    new EnemyDef { id = "assassin",    name = "暗影刺客",            hp = 92,   dmg = 19, speed = 6.6f, radius = 0.48f, height = 1.72f, scale = 0.98f, ai = "assassin",    range = 2.2f,  windup = 0.36f, active = 0.18f, recover = 0.48f, cdMin = 1.1f,  cdMax = 1.8f, kb = 6.2f,  eliteAllowed = true } },
            { "spitter",     new EnemyDef { id = "spitter",     name = "瘟疫迫击兽",          hp = 135,  dmg = 18, speed = 2.4f, radius = 0.78f, height = 1.35f, scale = 1.15f, ai = "spitter",     keepMin = 9.5f, keepMax = 16.0f, windup = 0.88f, active = 0.20f, recover = 0.75f, cdMin = 2.6f, cdMax = 3.6f, kb = 5.8f, eliteAllowed = true } },
            { "butcher",     new EnemyDef { id = "butcher",     name = "屠夫·格罗姆",         hp = 920,  dmg = 21, speed = 3.6f, radius = 1.05f, height = 2.85f, scale = 1.50f, ai = "butcher",     range = 3.6f,  windup = 0.55f, active = 0.25f, recover = 0.80f, cdMin = 0.9f,  cdMax = 1.4f, kb = 11.0f, boss = true, ageValue = 3, poise = 0.08f } },
            { "priest",      new EnemyDef { id = "priest",      name = "大祭司·维克多",       hp = 1050, dmg = 19, speed = 3.4f, radius = 0.76f, height = 2.55f, scale = 1.26f, ai = "priest",      range = 12.0f, windup = 0.65f, active = 0.25f, recover = 0.80f, cdMin = 1.0f,  cdMax = 1.5f, kb = 8.5f,  boss = true, ageValue = 3, poise = 0.08f, hover = true } },
            { "mother",      new EnemyDef { id = "mother",      name = "瘟疫圣母·伊莎贝拉",   hp = 1550, dmg = 21, speed = 4.1f, radius = 0.84f, height = 2.80f, scale = 1.35f, ai = "mother",      range = 6.0f,  windup = 0.55f, active = 0.25f, recover = 0.75f, cdMin = 0.8f,  cdMax = 1.3f, kb = 9.5f,  boss = true, ageValue = 5, poise = 0.07f, hover = true } },
            { "dreadknight", new EnemyDef { id = "dreadknight", name = "深渊血骑士·阿撒托斯", hp = 1750, dmg = 25, speed = 5.1f, radius = 1.08f, height = 3.05f, scale = 1.55f, ai = "dreadknight", range = 4.2f,  windup = 0.50f, active = 0.24f, recover = 0.70f, cdMin = 0.85f, cdMax = 1.35f, kb = 12.5f, boss = true, ageValue = 5, poise = 0.08f } },
        };

        public static readonly Dictionary<string, EliteAffixDef> ELITE_AFFIXES = new Dictionary<string, EliteAffixDef>
        {
            { "swift",    new EliteAffixDef { id = "swift",    label = "【迅捷】", color = "#50e8ff", hex = 0x50e8ff, hpMult = 1.45f, spdMult = 1.42f, dmgMult = 1.15f, scaleMult = 1.06f, shieldRatio = 0f } },
            { "shielded", new EliteAffixDef { id = "shielded", label = "【护盾】", color = "#7898ff", hex = 0x7898ff, hpMult = 1.55f, spdMult = 1.00f, dmgMult = 1.15f, scaleMult = 1.12f, shieldRatio = 0.45f } },
            { "flame",    new EliteAffixDef { id = "flame",    label = "【烈焰】", color = "#ff6828", hex = 0xff6828, hpMult = 1.65f, spdMult = 1.08f, dmgMult = 1.30f, scaleMult = 1.14f, shieldRatio = 0f } },
            { "giant",    new EliteAffixDef { id = "giant",    label = "【巨化】", color = "#ffd040", hex = 0xffd040, hpMult = 2.15f, spdMult = 0.90f, dmgMult = 1.35f, scaleMult = 1.32f, shieldRatio = 0f } },
            { "vampiric", new EliteAffixDef { id = "vampiric", label = "【嗜血】", color = "#ff3878", hex = 0xff3878, hpMult = 1.60f, spdMult = 1.15f, dmgMult = 1.25f, scaleMult = 1.12f, shieldRatio = 0f } },
        };
        public static readonly string[] ELITE_AFFIX_KEYS = new string[] { "swift", "shielded", "flame", "giant", "vampiric" };

        public static readonly Dictionary<string, RarityMetaDef> RARITY_META = new Dictionary<string, RarityMetaDef>
        {
            { "common",    new RarityMetaDef { label = "普通", color = "#78b8ff", weight = 44 } },
            { "rare",      new RarityMetaDef { label = "稀有", color = "#ffd050", weight = 32 } },
            { "epic",      new RarityMetaDef { label = "史诗", color = "#c478ff", weight = 17 } },
            { "legendary", new RarityMetaDef { label = "传说", color = "#ff5848", weight = 7 } },
        };

        public static readonly BlessingDef[] BLESSINGS = new BlessingDef[]
        {
            new BlessingDef { id = "tempered_edge",      name = "巨剑淬火",   icon = "⚔", category = "stat",    rarity = "common",    maxStack = 6, color = "#ff9040", desc = "所有攻击伤害 +22%，巨剑闪耀炽热锋芒。", shortDesc = "攻击 +22%" },
            new BlessingDef { id = "titan_vitality",     name = "泰坦之躯",   icon = "♥", category = "stat",    rarity = "common",    maxStack = 6, color = "#ff5068", desc = "最大生命 +30%，并立即回复 35% 生命。", shortDesc = "生命 +30%" },
            new BlessingDef { id = "gale_diapers",       name = "疾风襁褓",   icon = "»", category = "stat",    rarity = "common",    maxStack = 5, color = "#60e8ff", desc = "移速与攻速 +14%，闪避冷却 -15%。", shortDesc = "移速/攻速 +14%" },
            new BlessingDef { id = "berserker_blood",    name = "狂战血脉",   icon = "!", category = "stat",    rarity = "rare",      maxStack = 5, color = "#ff4040", desc = "暴击率 +14%，暴击伤害 +35%。", shortDesc = "暴击 +14% / 爆伤 +35%" },
            new BlessingDef { id = "aegis_plating",      name = "不屈重甲",   icon = "◊", category = "stat",    rarity = "common",    maxStack = 5, color = "#80b8ff", desc = "减伤 +14%，击杀回复 4% 护盾。", shortDesc = "减伤 +14%" },
            new BlessingDef { id = "fury_core",          name = "怒涛之心",   icon = "*", category = "stat",    rarity = "rare",      maxStack = 4, color = "#ff7828", desc = "怒气获取 +35%，更快释放战神之怒。", shortDesc = "怒气 +35%" },
            new BlessingDef { id = "accelerated_growth", name = "岁岁平安",   icon = "+", category = "stat",    rarity = "rare",      maxStack = 4, color = "#ffe066", desc = "每 3 杀额外增加年龄，更快进化披甲剑士。", shortDesc = "成长加速" },
            new BlessingDef { id = "vampiric_blade",     name = "嗜血剑锋",   icon = "V", category = "passive", rarity = "rare",      maxStack = 4, color = "#e03060", desc = "造成伤害的 8% 转化为自身生命。", shortDesc = "吸血 8%" },
            new BlessingDef { id = "chain_lightning",    name = "九霄雷链",   icon = "Z", category = "passive", rarity = "epic",      maxStack = 4, color = "#78d8ff", desc = "攻击有概率触发弹射雷链。", shortDesc = "连锁闪电" },
            new BlessingDef { id = "spirit_swords",      name = "护体飞剑",   icon = "†", category = "passive", rarity = "epic",      maxStack = 4, color = "#70ffe0", desc = "召唤环绕飞剑自动切割近身敌军。", shortDesc = "环绕飞剑" },
            new BlessingDef { id = "blazing_slash",      name = "烈焰剑气",   icon = "F", category = "passive", rarity = "rare",      maxStack = 4, color = "#ff6420", desc = "挥剑额外释放穿透火焰剑弧。", shortDesc = "火焰剑气" },
            new BlessingDef { id = "frost_nova",         name = "寒冰新星",   icon = "S", category = "passive", rarity = "rare",      maxStack = 4, color = "#88e8ff", desc = "闪避时原地引爆减速冰霜新星。", shortDesc = "闪避冰环" },
            new BlessingDef { id = "plague_detonation",  name = "尸爆瘟疫",   icon = "X", category = "passive", rarity = "epic",      maxStack = 4, color = "#88f040", desc = "击杀敌人引爆大范围瘟疫爆裂。", shortDesc = "击杀尸爆" },
            new BlessingDef { id = "meteor_strike",      name = "天罚陨星",   icon = "M", category = "passive", rarity = "legendary", maxStack = 4, color = "#ff4828", desc = "周期性召唤天罚陨星轰击敌群。", shortDesc = "周期陨石" },
            new BlessingDef { id = "vortex_pull",        name = "旋风真空",   icon = "O", category = "passive", rarity = "rare",      maxStack = 3, color = "#a888ff", desc = "旋风斩强力吸附周围敌人。", shortDesc = "旋风聚怪" },
            new BlessingDef { id = "thorns_nova",        name = "反击圣盾",   icon = "R", category = "passive", rarity = "common",    maxStack = 4, color = "#ffe480", desc = "受击释放震波反击并击退敌人。", shortDesc = "受击反震" },
            new BlessingDef { id = "executioner",        name = "斩杀之锋",   icon = "K", category = "passive", rarity = "epic",      maxStack = 3, color = "#ff3048", desc = "对低血量目标伤害大幅提升。", shortDesc = "低血斩杀" },
            new BlessingDef { id = "phantom_echo",       name = "分身残影",   icon = "E", category = "passive", rarity = "legendary", maxStack = 3, color = "#ffd060", desc = "闪避在原地留下自爆残影。", shortDesc = "闪避残影" },
            new BlessingDef { id = "sword_dog_pack",     name = "剑犬军团",   icon = "D", category = "ally",    rarity = "rare",      maxStack = 4, color = "#60c8ff", desc = "汪汪警卫召唤更多更强的含剑狗。", shortDesc = "剑犬强化" },
            new BlessingDef { id = "alpha_blade_hound",  name = "剑圣犬王",   icon = "W", category = "ally",    rarity = "legendary", maxStack = 3, color = "#ffcc30", desc = "必出金色剑圣犬王，自带烈焰旋风。", shortDesc = "金色犬王" },
            new BlessingDef { id = "inferno_changsha",   name = "焚城长沙火", icon = "火", category = "ally",   rarity = "epic",      maxStack = 4, color = "#ff5820", desc = "讲解师「长沙火」范围 +45%，灼烧翻倍。", shortDesc = "长沙火强化" },
            new BlessingDef { id = "deluge_yellow_river",name = "滔天黄河水", icon = "水", category = "ally",   rarity = "epic",      maxStack = 4, color = "#38b8ff", desc = "讲解师「黄河水」化为三道并行巨浪并强减速。", shortDesc = "黄河水三浪" },
            new BlessingDef { id = "elemental_cataclysm",name = "水火双绝",   icon = "爆", category = "ally",   rarity = "legendary", maxStack = 3, color = "#ff88e0", desc = "水火蒸腾爆裂范围与爆伤大幅翻倍！", shortDesc = "水火蒸腾翻倍" },
            new BlessingDef { id = "eternal_comrades",   name = "铁血羁绊",   icon = "盟", category = "ally",   rarity = "epic",      maxStack = 3, color = "#78e878", desc = "召唤伙伴冷却 -30%、持续 +20s 并刷新冷却。", shortDesc = "伙伴冷却-30%" },
        };

        public static readonly Dictionary<string, BlessingDef> BLESSING_MAP = BuildBlessingMap();
        private static Dictionary<string, BlessingDef> BuildBlessingMap()
        {
            Dictionary<string, BlessingDef> m = new Dictionary<string, BlessingDef>();
            for (int i = 0; i < BLESSINGS.Length; i++) m[BLESSINGS[i].id] = BLESSINGS[i];
            return m;
        }

        public static readonly SynergyDef[] BLESSING_SYNERGIES = new SynergyDef[]
        {
            new SynergyDef { id = "steam_apocalypse", name = "蒸腾天灾", icon = "火水", req = new string[] { "inferno_changsha", "deluge_yellow_river" }, color = "#ff9048", desc = "水火蒸腾范围 +90%、伤害 +120% 并残留灼烧蒸汽！" },
            new SynergyDef { id = "blade_pack_storm", name = "万剑归犬", icon = "犬剑", req = new string[] { "alpha_blade_hound", "spirit_swords" }, color = "#78ffe8", desc = "含剑狗攻速 +60% 且暴击触发飞剑余波，额外获得 +1 护体飞剑！" },
            new SynergyDef { id = "thunder_flame",    name = "雷火天劫", icon = "雷火", req = new string[] { "chain_lightning", "blazing_slash" }, color = "#ffe058", desc = "烈焰剑气命中必触发连锁闪电！" },
            new SynergyDef { id = "crimson_frost",    name = "血霜永生", icon = "冰血", req = new string[] { "vampiric_blade", "frost_nova" }, color = "#98e8ff", desc = "攻击减速目标吸血 +4%（击杀 +10%）并引爆冰血震波！" },
            new SynergyDef { id = "immortal_wargod",  name = "不灭战神", icon = "重盾", req = new string[] { "titan_vitality", "aegis_plating" }, color = "#ffd870", desc = "每 4 秒自动回复护盾（最高 25%），持盾攻击力 +30%！" },
            new SynergyDef { id = "starfall_plague",  name = "陨星收割", icon = "陨疫", req = new string[] { "meteor_strike", "plague_detonation" }, color = "#ff6080", desc = "尸爆瘟疫引爆时额外召唤定点天罚陨星！" },
        };

        public static readonly BiomeDef[] BIOMES = new BiomeDef[]
        {
            new BiomeDef { id = "blood_plaza",       name = "血月斗兽场", sub = "猩红之夜 · 初始试炼", skyTop = 0x10050a, skyBot = 0x3c1018, fogColor = 0x20090e, fogDensity = 0.017f, floorA = "#3a2d2f", floorB = "#22181c", accentHex = 0xff5a28, ambientLight = 0x704850, moonColor = 0xe83b28, ambType = "ember" },
            new BiomeDef { id = "plague_mire",       name = "瘟疫毒雾场", sub = "灰钟镇瘴气蔓延",      skyTop = 0x091412, skyBot = 0x223828, fogColor = 0x14221a, fogDensity = 0.020f, floorA = "#2e382c", floorB = "#19201a", accentHex = 0x88e840, ambientLight = 0x567458, moonColor = 0x98d868, ambType = "spore" },
            new BiomeDef { id = "ashen_graveyard",   name = "苍白墓原阵", sub = "万骨苏醒 · 寒夜降临", skyTop = 0x0d0b1a, skyBot = 0x282644, fogColor = 0x18162a, fogDensity = 0.019f, floorA = "#32303c", floorB = "#1b1a24", accentHex = 0x70c8ff, ambientLight = 0x626888, moonColor = 0xe8e4d4, ambType = "mist" },
            new BiomeDef { id = "changsha_inferno",  name = "赤焰焦土阵", sub = "火光冲天 · 烈焰试炼", skyTop = 0x1c0806, skyBot = 0x682410, fogColor = 0x30100a, fogDensity = 0.017f, floorA = "#442c24", floorB = "#261410", accentHex = 0xff7820, ambientLight = 0x8a5438, moonColor = 0xff8030, ambType = "ember" },
            new BiomeDef { id = "abyssal_cathedral", name = "深渊圣殿阵", sub = "诸神注视 · 终极死斗", skyTop = 0x140410, skyBot = 0x460c24, fogColor = 0x220816, fogDensity = 0.018f, floorA = "#342430", floorB = "#180e18", accentHex = 0xe040a8, ambientLight = 0x784468, moonColor = 0xff2848, ambType = "dust" },
        };

        public static readonly CameraPresetDef[] CAMERA_PRESETS = new CameraPresetDef[]
        {
            new CameraPresetDef { id = "action", name = "标准动作",        fps = false, offX = 0f, offY = 8.2f,  offZ = 13.8f, lookY = 1.3f },
            new CameraPresetDef { id = "close",  name = "英雄近景",        fps = false, offX = 0f, offY = 4.4f,  offZ = 8.4f,  lookY = 1.5f },
            new CameraPresetDef { id = "wide",   name = "战场广角",        fps = false, offX = 0f, offY = 13.5f, offZ = 19.8f, lookY = 1.0f },
            new CameraPresetDef { id = "fps",    name = "第一人称 (键鼠)", fps = true,  offX = 0f, offY = 1.5f,  offZ = 0f,    lookY = 1.5f },
        };

        public static readonly QualityPresetDef[] QUALITY_PRESETS = new QualityPresetDef[]
        {
            new QualityPresetDef { id = "low",    name = "极速", desc = "关闭实时阴影，集显稳帧", qualityIndex = 0, shadows = "none", shadowSize = 512,  modelDetail = "low",    bloom = false, envReflect = false, volumetric = false, dynamicLights = 0, particleMult = 0.45f },
            new QualityPresetDef { id = "medium", name = "标准", desc = "推荐默认：主角与首领实时阴影 + 标准 PBR", qualityIndex = 1, shadows = "key",  shadowSize = 1024, modelDetail = "medium", bloom = false, envReflect = false, volumetric = false, dynamicLights = 2, particleMult = 0.8f },
            new QualityPresetDef { id = "high",   name = "高清", desc = "全角色实时阴影 + 血月金属反射 + 4 动态光", qualityIndex = 2, shadows = "all",  shadowSize = 2048, modelDetail = "high",   bloom = false, envReflect = true,  volumetric = true,  dynamicLights = 4, particleMult = 1.15f },
            new QualityPresetDef { id = "ultra",  name = "极致", desc = "HDR Bloom + ACES 电影色调 + 全高精阴影与体积月晕", qualityIndex = 3, shadows = "all",  shadowSize = 4096, modelDetail = "ultra",  bloom = true,  envReflect = true,  volumetric = true,  dynamicLights = 4, particleMult = 1.5f },
        };

        public static readonly StageDef[] STAGES = new StageDef[]
        {
            new StageDef { id = "crypt",     name = "第一章 · 血池中的啼哭", sub = "灰钟镇 · 地下仪式厅", theme = "crypt",     music = "crypt",     len = 84f,  crates = new float[] { 20, 44, 62 }, bossType = null,      intro = new DialogLine[] { new DialogLine("hero", "哇——！（拔出比自己还大的巨剑）"), new DialogLine("sys", "击杀敌兵增加年龄并四段进化！") }, after = new DialogLine[0] },
            new StageDef { id = "street",    name = "第二章 · 瘟疫长街",     sub = "灰钟镇 · 下城区",     theme = "street",    music = "street",    len = 112f, crates = new float[] { 22, 52, 82 }, bossType = "butcher", bossTitle = "屠夫·格罗姆", intro = new DialogLine[] { new DialogLine("butcher", "新鲜的肉上门了……") }, after = new DialogLine[] { new DialogLine("hero", "谁才是猎物！") } },
            new StageDef { id = "graveyard", name = "第三章 · 无名墓园",     sub = "灰钟镇 · 北郊墓地",   theme = "graveyard", music = "graveyard", len = 112f, crates = new float[] { 24, 58, 86 }, bossType = null,      intro = new DialogLine[] { new DialogLine("claude", "嗨！我是 Claude娘，送你汪汪警卫与绿军装光头讲解师！按 [C] 召唤！") }, after = new DialogLine[0] },
            new StageDef { id = "square",    name = "第四章 · 圣火广场",     sub = "灰钟镇 · 大教堂前",   theme = "square",    music = "square",    len = 112f, crates = new float[] { 26, 56, 84 }, bossType = "priest",  bossTitle = "大祭司·维克多", intro = new DialogLine[] { new DialogLine("priest", "献上你的血肉！") }, after = new DialogLine[] { new DialogLine("hero", "伪神不过如此！") } },
            new StageDef { id = "cathedral", name = "终章 · 圣母大教堂",     sub = "灰钟镇 · 大教堂",     theme = "cathedral", music = "cathedral", len = 96f,  crates = new float[] { 24, 52 },     bossType = "mother",  bossTitle = "瘟疫圣母·伊莎贝拉", intro = new DialogLine[] { new DialogLine("mother", "回归血月吧，我的孩子……") }, after = new DialogLine[] { new DialogLine("hero", "天亮了，灰钟镇终于解脱了！") } },
        };

        public static readonly RankDef[] RANKS = new RankDef[]
        {
            new RankDef { minScore = 6000, letter = "S", title = "战神降世", color = "#ffd040" },
            new RankDef { minScore = 3600, letter = "A", title = "无双猎手", color = "#ff7840" },
            new RankDef { minScore = 2000, letter = "B", title = "浴血先锋", color = "#78c8ff" },
            new RankDef { minScore = 900,  letter = "C", title = "灰钟新锐", color = "#88f098" },
            new RankDef { minScore = 0,    letter = "D", title = "襁褓学徒", color = "#d0c8c0" },
        };

        public static int FormOf(int age)
        {
            for (int i = FORMS.Length - 1; i >= 0; i--)
                if (age >= FORMS[i].minAge) return i;
            return 0;
        }

        public static void EnemyTier(int age, out float hpMult, out float dmgMult)
        {
            int step = (Math.Max(0, age) / 8) * 8;
            hpMult = Math.Max(1f, 0.109f * (10 + step));
            dmgMult = (80f + 6f * step) / 80f;
        }

        public static RankDef CalcRank(int score)
        {
            for (int i = 0; i < RANKS.Length; i++)
                if (score >= RANKS[i].minScore) return RANKS[i];
            return RANKS[RANKS.Length - 1];
        }
    }
}
