// Pure C# 5.0 partial module of ShinjukuEngine: Sukuna movement, CE economy, Malevolent Shrine, Ten Shadows Shikigami, Black Flash & Slashes/Fuga.
// Zero UnityEngine dependencies; compiles cleanly with .NET Framework 4.0 csc.exe.
using System;
using System.Collections.Generic;

namespace WarGod.Core
{
    public partial class ShinjukuEngine
    {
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
            float m = damageMult;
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

            // [Z] World Slash 3-second chant: CANNOT move/act, AND STILL TAKES DAMAGE!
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

            // Z — Heian Sukuna World Slash (3s helpless chant, 10% enemy MaxHP damage!)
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
                    adaptProgress = Math.Min(100f, adaptProgress + 3.0f * dt);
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
                    slashes.RemoveAt(i);
                    continue;
                }

                // Active enemy intersection (Gojo / Kashimo / Round 3 & 4 Dual Bosses)
                if (phase == ShinjukuPhase.YujiHigurumaBattle)
                {
                    if (yujiAlive && GameMath.Hypot(sl.x - yujiX, sl.z - yujiZ) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageYuji(sl.dmg, "解");
                        slashes.RemoveAt(i);
                        continue;
                    }
                    if (higurumaAlive && GameMath.Hypot(sl.x - higuX, sl.z - higuZ) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageHiguruma(sl.dmg, "解");
                        slashes.RemoveAt(i);
                        continue;
                    }
                }
                else if (phase == ShinjukuPhase.YutaYujiBattle)
                {
                    if (yujiAlive && GameMath.Hypot(sl.x - yujiX, sl.z - yujiZ) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageYuji(sl.dmg, "解");
                        slashes.RemoveAt(i);
                        continue;
                    }
                    if (yutaAlive && GameMath.Hypot(sl.x - yutaX, sl.z - yutaZ) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageYuta(sl.dmg, "解");
                        slashes.RemoveAt(i);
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
                                    slashes.RemoveAt(i);
                                    continue;
                                }
                            }
                            DamageMaki(sl.dmg, "解");
                        }
                        slashes.RemoveAt(i);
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
                        slashes.RemoveAt(i);
                        continue;
                    }
                    if (kusaAlive && GameMath.Hypot(sl.x - kusaX, sl.z - kusaZ) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageKusakabe(sl.dmg, "解");
                        slashes.RemoveAt(i);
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
                                    slashes.RemoveAt(i);
                                    continue;
                                }
                            }
                            DamageMiguel(sl.dmg, "解");
                        }
                        slashes.RemoveAt(i);
                        continue;
                    }
                    if (larueAlive && GameMath.Hypot(sl.x - larueX, sl.z - larueZ) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageLarue(sl.dmg, "解");
                        slashes.RemoveAt(i);
                        continue;
                    }
                }
                else if (phase == ShinjukuPhase.AwakenedYujiBattle)
                {
                    if (yujiAlive && GameMath.Hypot(sl.x - yujiX, sl.z - yujiZ) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageYuji(sl.dmg, "解");
                        slashes.RemoveAt(i);
                        continue;
                    }
                    if (chosoAlive && GameMath.Hypot(sl.x - chosoX, sl.z - chosoZ) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageChoso(sl.dmg, "解");
                        slashes.RemoveAt(i);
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
                            slashes.RemoveAt(i);
                            continue;
                        }
                        if (todoAlive && GameMath.Hypot(sl.x - todoX, sl.z - todoZ) <= 3.4f)
                        {
                            float tx = todoX, tz = todoZ;
                            todoX = todoRockX[0]; todoZ = todoRockZ[0];
                            todoRockX[0] = tx; todoRockZ[0] = tz;
                            todoSwapCd = TODO_SWAP_CD_HARDCORE;
                            RegisterTodoSwap("todo_projectile_dodge", "不义游戏 · 咒力石换位闪避！", todoX, todoZ);
                            slashes.RemoveAt(i);
                            continue;
                        }
                    }
                    if (yujiAlive && GameMath.Hypot(sl.x - yujiX, sl.z - yujiZ) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageYuji(sl.dmg, "解");
                        slashes.RemoveAt(i);
                        continue;
                    }
                    if (todoAlive && GameMath.Hypot(sl.x - todoX, sl.z - todoZ) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageTodo(sl.dmg, "解");
                        slashes.RemoveAt(i);
                        continue;
                    }
                }
                else if (phase == ShinjukuPhase.YujoBattle)
                {
                    if (yujoAlive && GameMath.Hypot(sl.x - yujoX, sl.z - yujoZ) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageYujo(sl.dmg, "解");
                        slashes.RemoveAt(i);
                        continue;
                    }
                }
                else if (phase == ShinjukuPhase.AngelBattle)
                {
                    if (angelAlive && GameMath.Hypot(sl.x - angelX, sl.z - angelZ) <= sl.r + 1.4f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageAngel(sl.dmg, "解");
                        slashes.RemoveAt(i);
                        continue;
                    }
                    if (yujiAlive && GameMath.Hypot(sl.x - yujiX, sl.z - yujiZ) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageYuji(sl.dmg, "解");
                        slashes.RemoveAt(i);
                        continue;
                    }
                    if (todoAlive && GameMath.Hypot(sl.x - todoX, sl.z - todoZ) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageTodo(sl.dmg, "解");
                        slashes.RemoveAt(i);
                        continue;
                    }
                }
                else if (phase == ShinjukuPhase.YujiDomainBattle || phase == ShinjukuPhase.FinaleLastStand)
                {
                    if (yujiAlive && GameMath.Hypot(sl.x - yujiX, sl.z - yujiZ) <= sl.r + 1.15f)
                    {
                        if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                        else DamageYuji(sl.dmg, "解");
                        slashes.RemoveAt(i);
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
                        slashes.RemoveAt(i);
                        continue;
                    }
                }

                if (sl.life <= 0f || GameMath.Hypot(sl.x, sl.z) > ARENA_RADIUS + 4f)
                {
                    if (sl.type == "fuga_arrow") DetonateFuga(sl.x, sl.y, sl.z);
                    slashes.RemoveAt(i);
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

    }
}
