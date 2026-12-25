// Standalone strict C# 5.0 headless simulation tests for Sukuna Cursed Energy (CE) Bar, RCT cost & Shrine no-Black-Flash rule:
// - Max CE 1000
// - Shrine requires full 1000 CE to open; drains 150 CE/sec and auto-closes at 0
// - Fuga costs 100 CE; blocked below 100
// - Dismantle & Cleave each gain +25 CE (capped at 1000)
// - RCT [F] costs 300 CE; blocked below 300
// - World Slash [Z] chant 2.0s and costs 200 CE; blocked below 200
// - Malevolent Shrine damage NEVER triggers Black Flash (even at 100% chance!)
// - Non-Shrine Black Flash refills CE directly to 1000
using System;
using WarGod.Core;

public class ShinjukuCeTest
{
    private static void Assert(bool cond, string msg)
    {
        if (!cond) throw new Exception("ASSERT FAILED: " + msg);
    }

    public static void Main()
    {
        try { RunAll(); }
        catch (Exception ex) { Console.WriteLine("FAIL: " + ex.Message); Environment.Exit(1); }
    }

    private static void RunAll()
    {
        Console.WriteLine("=== 1. CE Constants, RCT 300 & 2.0s World Slash Chant ===");
        Assert(Math.Abs(ShinjukuEngine.SUKUNA_MAX_CE - 1000f) < 0.01f, "Max CE == 1000");
        Assert(Math.Abs(ShinjukuEngine.SHRINE_OPEN_MIN_CE - 1000f) < 0.01f, "Shrine min CE == 1000");
        Assert(Math.Abs(ShinjukuEngine.SHRINE_CE_DRAIN_PER_SEC - 150f) < 0.01f, "Shrine drain == 150/s");
        Assert(Math.Abs(ShinjukuEngine.FUGA_CE_COST - 100f) < 0.01f, "Fuga cost == 100");
        Assert(Math.Abs(ShinjukuEngine.CE_GAIN_SLASH - 25f) < 0.01f, "Dismantle/Cleave gain == 25");
        Assert(Math.Abs(ShinjukuEngine.RCT_CE_COST - 300f) < 0.01f, "RCT cost == 300");
        Assert(Math.Abs(ShinjukuEngine.WORLD_SLASH_Z_CE_COST - 200f) < 0.01f, "World Slash Z cost == 200");
        Assert(Math.Abs(ShinjukuEngine.WORLD_SLASH_Z_CHANT - 2.0f) < 0.01f, "World Slash Z chant == 2.0s");
        Console.WriteLine("PASS: Constants verified!");

        Console.WriteLine("=== 2. Skill Costs, Gains, RCT 300 & Shrine Drain/Auto-Close ===");
        ShinjukuEngine se = new ShinjukuEngine();
        se.blackFlashChanceOverride = 0f;
        se.StartKusakabePreview();
        for (int i = 0; i < 210; i++) { se.Update(1f / 60f, new ShinjukuInput(), 0f); if (se.phase == ShinjukuPhase.KusakabeBattle) break; }
        se.kusaAtkCd = 999f; se.kusaEveningMoonCd = 999f; se.kusaSimpleDomainActive = false; se.kusaSimpleDomainCd = 999f;
        Assert(Math.Abs(se.sukunaCe - 1000f) < 0.01f, "Starts at 1000 CE");

        // Shrine blocked below 1000 CE
        se.sukunaCe = 999f; se.cdDomain = 0f;
        se.Update(1f / 60f, new ShinjukuInput { domain = true }, 0f);
        Assert(!se.shrineActive, "Shrine MUST NOT open below 1000 CE");

        // Shrine opens at 1000 CE and drains 150/s until auto-close at 0
        se.sukunaCe = 1000f; se.cdDomain = 0f;
        se.Update(1f / 60f, new ShinjukuInput { domain = true }, 0f);
        Assert(se.shrineActive, "Shrine opened at exactly 1000 CE");
        for (int i = 0; i < 60; i++) se.Update(1f / 60f, new ShinjukuInput(), 0f);
        Assert(Math.Abs(se.sukunaCe - 850f) < 3.0f, "Shrine drained ~150 CE in 1s: " + se.sukunaCe);
        for (int i = 0; i < 400; i++) se.Update(1f / 60f, new ShinjukuInput(), 0f);
        Assert(!se.shrineActive && se.sukunaCe <= 0.01f, "Shrine auto-closed cleanly at 0 CE");

        // RCT [F] blocked below 300 CE, deducts 300 at >= 300
        se.sukunaHp = 400f; se.sukunaCe = 299f; se.cdRct = 0f;
        se.Update(1f / 60f, new ShinjukuInput { rct = true }, 0f);
        Assert(Math.Abs(se.sukunaHp - 400f) < 1f && Math.Abs(se.sukunaCe - 299f) < 0.01f, "RCT blocked below 300 CE");
        se.sukunaCe = 350f; se.cdRct = 0f;
        se.Update(1f / 60f, new ShinjukuInput { rct = true }, 0f);
        Assert(se.sukunaHp > 800f && Math.Abs(se.sukunaCe - 50f) < 0.5f, "RCT healed and deducted 300 CE: ce=" + se.sukunaCe);

        // Fuga blocked below 100, costs 100 at >= 100
        se.sukunaCe = 99f; se.cdFuga = 0f;
        se.Update(1f / 60f, new ShinjukuInput { fuga = true }, 0f);
        Assert(se.fugaChargeT <= 0f && Math.Abs(se.sukunaCe - 99f) < 0.01f, "Fuga blocked below 100 CE");
        se.sukunaCe = 200f; se.cdFuga = 0f;
        se.Update(1f / 60f, new ShinjukuInput { fuga = true }, 0f);
        Assert(se.fugaChargeT > 0f && Math.Abs(se.sukunaCe - 100f) < 0.01f, "Fuga deducted 100 CE");
        se.fugaChargeT = 0f;

        // Dismantle & Cleave each gain +25 CE
        se.sukunaCe = 100f; se.cdDismantle = 0f;
        se.Update(1f / 60f, new ShinjukuInput { dismantle = true }, 0f);
        Assert(Math.Abs(se.sukunaCe - 125f) < 0.01f, "Dismantle gained +25 CE: " + se.sukunaCe);

        se.sukunaX = se.kusaX; se.sukunaZ = se.kusaZ + 2.5f; se.cdCleave = 0f;
        se.Update(1f / 60f, new ShinjukuInput { cleave = true }, 0f);
        Assert(Math.Abs(se.sukunaCe - 150f) < 0.01f, "Cleave gained +25 CE: " + se.sukunaCe);

        // World Slash [Z] blocked below 200, starts 2.0s chant and deducts 200 CE
        se.sukunaCe = 199f; se.cdWorldSlashZ = 0f;
        se.Update(1f / 60f, new ShinjukuInput { worldSlashZ = true }, 0f);
        Assert(se.worldSlashChantT <= 0f, "World Slash Z blocked below 200 CE");
        se.sukunaCe = 350f; se.cdWorldSlashZ = 0f;
        se.Update(1f / 60f, new ShinjukuInput { worldSlashZ = true }, 0f);
        Assert(Math.Abs(se.worldSlashChantT - 2.0f) < 0.01f && Math.Abs(se.sukunaCe - 150f) < 0.01f,
            "World Slash Z started 2.0s chant & deducted 200 CE: chant=" + se.worldSlashChantT + " ce=" + se.sukunaCe);

        // Shrine damage MUST NOT trigger Black Flash even at 100% chance!
        se.worldSlashChantT = 0f; se.sukunaCe = 100f; se.blackFlashChanceOverride = 1.0f;
        float hp0 = se.kusaHp;
        se.DamageKusakabe(100f, "御厨子·解");
        Assert(Math.Abs((hp0 - se.kusaHp) - 100f) < 0.5f && Math.Abs(se.sukunaCe - 100f) < 0.01f,
            "Shrine damage NEVER triggers Black Flash (no 2x dmg & no CE refill): dmg=" + (hp0 - se.kusaHp) + " ce=" + se.sukunaCe);

        // Normal slash Black Flash refills CE directly to 1000!
        se.DamageKusakabe(100f, "解");
        Assert(Math.Abs(se.sukunaCe - 1000f) < 0.01f, "Normal Black Flash refilled CE to 1000");

        ShinjukuEngine sg = new ShinjukuEngine();
        sg.EnterBattleDirectlyForTest(); sg.infinityActive = false; sg.sukunaCe = 50f; sg.blackFlashChanceOverride = 1.0f;
        sg.DamageGojo(100f, "御厨子·捌");
        Assert(Math.Abs(sg.sukunaCe - 50f) < 0.01f, "Gojo Shrine tick NEVER triggers Black Flash");
        sg.DamageGojo(100f, "解");
        Assert(Math.Abs(sg.sukunaCe - 1000f) < 0.01f, "Gojo normal Black Flash refilled CE to 1000");

        Console.WriteLine("PASS: All CE bar, RCT 300, no-Shrine-BF & 2s World Slash rules verified!");
        Console.WriteLine("\nALL CURSED ENERGY SIMULATION TESTS PASSED!");
    }
}
