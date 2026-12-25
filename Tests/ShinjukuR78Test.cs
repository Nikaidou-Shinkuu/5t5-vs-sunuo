// Standalone strict C# 5.0 headless simulation tests for:
// - Global Sukuna nerf (HP -50%, Move/Dash/Dismantle speed -30%, Dismantle radius & range -30%)
// - Round 7: Miguel & Larue (Hardcore 1B: 0.6s stagger, Prayer Song, Domain panic, Ch. 256 transition)
// - Round 8: Awakened Yuji & Choso (7x BF, Scissor Dismantle, Supernova, Blood Shield, Ch. 258-259 Climax)
using System;
using WarGod.Core;

public class ShinjukuR78Test
{
    private static void Assert(bool cond, string msg)
    {
        if (!cond) throw new Exception("ASSERT FAILED: " + msg);
    }

    public static void Main()
    {
        Console.WriteLine("=== 1. Global Sukuna Balance Nerf (HP-50%, Move/Dash-30%, Dismantle Speed/Width/Range-30%) ===");
        {
            Assert(Math.Abs(ShinjukuEngine.SUKUNA_MAX_HP - 500f) < 0.01f, "SUKUNA_MAX_HP == 500");
            Assert(Math.Abs(ShinjukuEngine.SUKUNA_MOVE_SPEED - 7.42f) < 0.01f, "SUKUNA_MOVE_SPEED == 7.42");
            Assert(Math.Abs(ShinjukuEngine.SUKUNA_DASH_SPEED - 25.2f) < 0.01f, "SUKUNA_DASH_SPEED == 25.2");
            Assert(Math.Abs(ShinjukuEngine.SUKUNA_DISMANTLE_SPEED - 32.2f) < 0.01f, "SUKUNA_DISMANTLE_SPEED == 32.2");
            Assert(Math.Abs(ShinjukuEngine.SUKUNA_DISMANTLE_RADIUS - 0.805f) < 0.005f, "SUKUNA_DISMANTLE_RADIUS == 0.805");
            Console.WriteLine("PASS: Balance constants exact!");
        }

        Console.WriteLine("=== 2. Round 7: Miguel Prayer Song, Domain Interrupt, Larue Hardcore 0.6s Stagger & Ch. 256 Transition ===");
        {
            ShinjukuEngine se = new ShinjukuEngine();
            se.blackFlashChanceOverride = 0f;
            se.StartMiguelLaruePreview();
            for (int i = 0; i < 200; i++) { se.Update(1f / 60f, new ShinjukuInput(), 0f); if (se.phase == ShinjukuPhase.MiguelLarueBattle) break; }
            Assert(se.phase == ShinjukuPhase.MiguelLarueBattle && se.miguelAlive && se.larueAlive, "Entered R7 Miguel & Larue battle");

            // Trigger Miguel Prayer Song
            se.miguelPrayerCd = 0f; se.larueHeartCd = 999f; se.larueAtkCd = 999f; se.miguelAtkCd = 999f;
            se.Update(1f / 60f, new ShinjukuInput(), 0f);
            Assert(se.miguelPrayerActive, "Miguel Prayer Song activated");

            // Every 2nd ranged Dismantle (> 6m) is dance-dodged!
            se.sukunaX = 0f; se.sukunaZ = 10f; se.miguelX = 0f; se.miguelZ = 0f;
            int dodges = 0;
            for (int shot = 0; shot < 2; shot++)
            {
                se.slashes.Clear();
                ShinjukuSlash sl = new ShinjukuSlash();
                sl.id = 100 + shot; sl.type = "dismantle"; sl.x = se.miguelX; sl.y = 1.35f; sl.z = se.miguelZ + 0.3f;
                sl.vx = 0f; sl.vz = -10f; sl.r = 0.805f; sl.dmg = 160f; sl.life = 0.4f;
                se.slashes.Add(sl);
                se.Update(1f / 60f, new ShinjukuInput(), 0f);
                var evs = se.DrainEvents();
                if (evs != null)
                    for (int k = 0; k < evs.Count; k++)
                        if (evs[k].type == "miguel_dance_dodge") dodges++;
            }
            Assert(dodges == 1, "Prayer Song dance-dodged 2nd ranged Dismantle: " + dodges);

            // Casting [Q] Malevolent Shrine interrupts Prayer Song -> 2.5s stun & +30% vuln!
            se.cdDomain = 0f;
            se.Update(1f / 60f, new ShinjukuInput { domain = true }, 0f);
            Assert(!se.miguelPrayerActive && se.miguelStunT >= 2.4f, "Domain interrupted Miguel Prayer Song for 2.5s stun");
            float mhp0 = se.miguelHp;
            se.DamageMiguel(100f, "捌");
            Assert(Math.Abs((mhp0 - se.miguelHp) - 130f) < 0.5f, "Stunned Miguel took +30% vuln: " + (mhp0 - se.miguelHp));

            // Hardcore 1B: Larue Heart Catch triggers 0.60s stagger + 2.0s forced lock!
            se.larueHeartCd = 0f; se.larueHeartPullT = 0f; se.shrineActive = false;
            se.Update(1f / 60f, new ShinjukuInput(), 0f);
            Assert(se.larueHeartPullT >= 1.9f && se.larueStaggerT >= 0.55f && se.r7LockTarget == 1,
                "Larue Heart Catch applied Hardcore 0.6s stagger & 2.0s forced lock");
            // Verify player cannot move during 0.6s stagger
            float sx0 = se.sukunaX, sz0 = se.sukunaZ;
            se.Update(1f / 60f, new ShinjukuInput { up = true, right = true }, 0f);
            Assert(Math.Abs(se.sukunaX - sx0) < 0.001f && Math.Abs(se.sukunaZ - sz0) < 0.001f, "Stagger blocked Sukuna movement");

            // Drop Miguel <= 18% -> Ch. 256 Yuji Return Black Flash -> Round 8 Awakened Yuji & Choso!
            se.DamageMiguel(se.miguelHp, "灶「开」");
            Assert(se.phase == ShinjukuPhase.YujiReturnBlackFlash, "Miguel <= 18% triggered Ch. 256 Black Flash transition");
            for (int i = 0; i < 230; i++) se.Update(1f / 60f, new ShinjukuInput(), 0f);
            Assert(se.phase == ShinjukuPhase.AwakenedYujiBattle && se.r8Active && se.yujiAlive && se.chosoAlive && se.yujiAwakenBfStacks == 1,
                "Ch. 256 transition entered Round 8 with Yuji BF stack 1/7 & Choso alive");
            Console.WriteLine("PASS: Round 7 Miguel & Larue (Hardcore 1B) + Ch. 256 transition verified!");
        }

        Console.WriteLine("=== 3. Round 8: Awakened Yuji BF Stacks, Choso Blood Shield & Auto Ch. 258-259 Fuga Climax ===");
        {
            ShinjukuEngine se = new ShinjukuEngine();
            se.StartAwakenedYujiPreview();
            Assert(se.phase == ShinjukuPhase.AwakenedYujiBattle && se.yujiAwakenBfStacks == 1, "Entered Round 8");

            // Force Yuji Black Flash -> increments stack & drops Sukuna output by 8%
            se.blackFlashChanceOverride = 1.0f;
            float out0 = se.sukunaOutput;
            se.DamageSukunaFromR8(50f, "觉醒虎杖·重击", true, ShinjukuEngine.R8_YUJI_BF_CHANCE);
            Assert(se.yujiAwakenBfStacks == 2 && Math.Abs((out0 - se.sukunaOutput) - 0.08f) < 0.005f,
                "Yuji BF stacked to 2/7 & dropped Sukuna output by 8%: " + se.yujiAwakenBfStacks + " / " + se.sukunaOutput);

            // Choso Brother's Blood Shield triggers at <= 70% Yuji HP -> -35% damage reduction!
            se.blackFlashChanceOverride = 0f;
            se.DamageYuji(ShinjukuEngine.R8_YUJI_MAX_HP * 0.35f, "捌");
            Assert(se.chosoShield70Done && se.yujiBloodShieldT >= 3.9f, "Choso Blood Shield triggered at 70% Yuji HP");
            float yhp0 = se.yujiHp;
            se.DamageYuji(1000f, "捌");
            Assert(Math.Abs((yhp0 - se.yujiHp) - 650f) < 1f, "Blood Shield reduced incoming damage by 35%: " + (yhp0 - se.yujiHp));

            // Dropping Yuji <= 20% auto-triggers Ch. 258-259 Fuga Furnace Climax -> Round 9 Todo rescue!
            se.yujiBloodShieldT = 0f;
            se.DamageYuji(se.yujiHp, "灶「开」");
            Assert(se.phase == ShinjukuPhase.FugaFurnaceClimax && se.shrineActive, "Yuji <= 20% auto-triggered Ch. 258-259 Climax");
            for (int i = 0; i < 460; i++) se.Update(1f / 60f, new ShinjukuInput(), 0f);
            Assert(se.phase == ShinjukuPhase.TodoYujiIntro && !se.chosoAlive && se.r9Active && se.todoAlive,
                "Fuga Furnace Climax sacrificed Choso & transitioned cleanly into Round 9 Todo rescue!");
            Console.WriteLine("PASS: Round 8 Awakened Yuji, Choso Blood Shield & Auto Fuga Climax -> R9 verified!");
        }

        Console.WriteLine("\nALL R7 & R8 STANDALONE SIMULATION TESTS PASSED!");
    }
}
