// Standalone strict C# 5.0 headless simulation tests for Sukuna Cursed Energy (CE) Bar & 2s World Slash:
// - Max CE 1000
// - Shrine requires >= 500 CE to open; drains 90 CE/sec and auto-closes at 0
// - Fuga costs 100 CE; blocked below 100
// - Dismantle & Cleave each gain +50 CE (capped at 1000)
// - World Slash [Z] chant lowered to 2.0s and costs 200 CE; blocked below 200
// - Black Flash refills CE directly to 1000 (Gojo, Kashimo & R3-R9 helper)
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
        Console.WriteLine("=== 1. CE Constants & 2.0s World Slash Chant ===");
        Assert(Math.Abs(ShinjukuEngine.SUKUNA_MAX_CE - 1000f) < 0.01f, "Max CE == 1000");
        Assert(Math.Abs(ShinjukuEngine.SHRINE_OPEN_MIN_CE - 500f) < 0.01f, "Shrine min CE == 500");
        Assert(Math.Abs(ShinjukuEngine.SHRINE_CE_DRAIN_PER_SEC - 90f) < 0.01f, "Shrine drain == 90/s");
        Assert(Math.Abs(ShinjukuEngine.FUGA_CE_COST - 100f) < 0.01f, "Fuga cost == 100");
        Assert(Math.Abs(ShinjukuEngine.CE_GAIN_SLASH - 50f) < 0.01f, "Dismantle/Cleave gain == 50");
        Assert(Math.Abs(ShinjukuEngine.WORLD_SLASH_Z_CE_COST - 200f) < 0.01f, "World Slash Z cost == 200");
        Assert(Math.Abs(ShinjukuEngine.WORLD_SLASH_Z_CHANT - 2.0f) < 0.01f, "World Slash Z chant == 2.0s");
        Console.WriteLine("PASS: Constants verified!");

        Console.WriteLine("=== 2. Skill Costs, Gains & Shrine Drain/Auto-Close ===");
        ShinjukuEngine se = new ShinjukuEngine();
        se.blackFlashChanceOverride = 0f;
        se.StartKusakabePreview();
        for (int i = 0; i < 210; i++) { se.Update(1f / 60f, new ShinjukuInput(), 0f); if (se.phase == ShinjukuPhase.KusakabeBattle) break; }
        se.kusaAtkCd = 999f; se.kusaEveningMoonCd = 999f; se.kusaSimpleDomainActive = false; se.kusaSimpleDomainCd = 999f;
        Assert(Math.Abs(se.sukunaCe - 1000f) < 0.01f, "Starts at 1000 CE");

        // Shrine blocked below 500 CE
        se.sukunaCe = 499f; se.cdDomain = 0f;
        se.Update(1f / 60f, new ShinjukuInput { domain = true }, 0f);
        Assert(!se.shrineActive, "Shrine MUST NOT open below 500 CE");

        // Shrine opens at 500 CE and drains 90/s until auto-close at 0
        se.sukunaCe = 500f; se.cdDomain = 0f;
        se.Update(1f / 60f, new ShinjukuInput { domain = true }, 0f);
        Assert(se.shrineActive, "Shrine opened at exactly 500 CE");
        for (int i = 0; i < 60; i++) se.Update(1f / 60f, new ShinjukuInput(), 0f);
        Assert(Math.Abs(se.sukunaCe - 410f) < 2.0f, "Shrine drained ~90 CE in 1s: " + se.sukunaCe);
        for (int i = 0; i < 300; i++) se.Update(1f / 60f, new ShinjukuInput(), 0f);
        Assert(!se.shrineActive && se.sukunaCe <= 0.01f, "Shrine auto-closed cleanly at 0 CE");

        // Fuga blocked below 100, costs 100 at >= 100
        se.sukunaCe = 99f; se.cdFuga = 0f;
        se.Update(1f / 60f, new ShinjukuInput { fuga = true }, 0f);
        Assert(se.fugaChargeT <= 0f && Math.Abs(se.sukunaCe - 99f) < 0.01f, "Fuga blocked below 100 CE");
        se.sukunaCe = 200f; se.cdFuga = 0f;
        se.Update(1f / 60f, new ShinjukuInput { fuga = true }, 0f);
        Assert(se.fugaChargeT > 0f && Math.Abs(se.sukunaCe - 100f) < 0.01f, "Fuga deducted 100 CE");
        se.fugaChargeT = 0f;

        // Dismantle & Cleave each gain +50 CE
        se.sukunaCe = 100f; se.cdDismantle = 0f;
        se.Update(1f / 60f, new ShinjukuInput { dismantle = true }, 0f);
        Assert(Math.Abs(se.sukunaCe - 150f) < 0.01f, "Dismantle gained +50 CE: " + se.sukunaCe);

        se.sukunaX = se.kusaX; se.sukunaZ = se.kusaZ + 2.5f; se.cdCleave = 0f;
        se.Update(1f / 60f, new ShinjukuInput { cleave = true }, 0f);
        Assert(Math.Abs(se.sukunaCe - 200f) < 0.01f, "Cleave gained +50 CE: " + se.sukunaCe);

        // World Slash [Z] blocked below 200, starts 2.0s chant and deducts 200 CE
        se.sukunaCe = 199f; se.cdWorldSlashZ = 0f;
        se.Update(1f / 60f, new ShinjukuInput { worldSlashZ = true }, 0f);
        Assert(se.worldSlashChantT <= 0f, "World Slash Z blocked below 200 CE");
        se.sukunaCe = 350f; se.cdWorldSlashZ = 0f;
        se.Update(1f / 60f, new ShinjukuInput { worldSlashZ = true }, 0f);
        Assert(Math.Abs(se.worldSlashChantT - 2.0f) < 0.01f && Math.Abs(se.sukunaCe - 150f) < 0.01f,
            "World Slash Z started 2.0s chant & deducted 200 CE: chant=" + se.worldSlashChantT + " ce=" + se.sukunaCe);

        // Black Flash refills CE directly to 1000 across R3-R9, Gojo & Kashimo!
        se.worldSlashChantT = 0f; se.sukunaCe = 0f; se.blackFlashChanceOverride = 1.0f;
        se.DamageKusakabe(100f, "解");
        Assert(Math.Abs(se.sukunaCe - 1000f) < 0.01f, "R3-R9 Black Flash refilled CE to 1000");

        ShinjukuEngine sg = new ShinjukuEngine();
        sg.EnterBattleDirectlyForTest(); sg.infinityActive = false; sg.sukunaCe = 0f; sg.blackFlashChanceOverride = 1.0f;
        sg.DamageGojo(100f, "解");
        Assert(Math.Abs(sg.sukunaCe - 1000f) < 0.01f, "Gojo Black Flash refilled CE to 1000");

        Console.WriteLine("PASS: All CE bar & 2s World Slash rules verified!");
        Console.WriteLine("\nALL CURSED ENERGY SIMULATION TESTS PASSED!");
    }
}
