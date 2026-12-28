// Strict C# 5.0 headless simulation test suite for Rounds 1-4:
// - Round 1: Satoru Gojo (Infinity block, Unlimited Void threshold at 70% HP, World Slash transition)
// - Round 2: Hajime Kashimo (Mythical Beast Amber, True-Form Heian Sukuna transform, Waffle Finisher -> R3)
// - Round 3: Yuji Itadori & Hiromi Higuruma (Deadly Sentencing 3-choice trial, Confiscation, Executioner's Sword pass -> R4)
// - Round 4: Yuta Okkotsu & Yuji Itadori (Authentic Mutual Love domain, HWB [X], Ch. 251 World Slash bisecting Yuta -> Yuji -> R5 Maki)
using System;
using System.Collections.Generic;
using WarGod.Core;

public static class ShinjukuR1To4Test
{
    private static void Assert(bool cond, string msg)
    {
        if (!cond) throw new Exception("ASSERT_FAIL: " + msg);
    }

    private static bool HasEvent(List<ShinjukuEvent> evs, string evType)
    {
        if (evs == null) return false;
        for (int i = 0; i < evs.Count; i++)
            if (evs[i].type == evType) return true;
        return false;
    }

    public static int Main()
    {
        try
        {
            RunRound1Gojo();
            RunRound2KashimoAndHeian();
            RunRound3YujiHigurumaTrial();
            RunRound4YutaDomainToMaki();
            Console.WriteLine("ALL R1-R4 STANDALONE SIMULATION TESTS PASSED!");
            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine("FAIL: " + ex.Message);
            return 1;
        }
    }

    private static void RunRound1Gojo()
    {
        Console.WriteLine("=== 1. Round 1: Gojo Infinity Block & Unlimited Void Threshold ===");
        ShinjukuEngine e = new ShinjukuEngine();
        e.blackFlashChanceOverride = 0f;
        e.EnterBattleDirectlyForTest();
        Assert(e.phase == ShinjukuPhase.Battle && e.infinityActive, "Round 1 starts in Battle with Gojo Infinity active");

        float hp0 = e.gojoHp;
        e.DrainEvents();
        e.DamageGojo(1200f, "解");
        List<ShinjukuEvent> evs = e.DrainEvents();
        Assert(Math.Abs(e.gojoHp - hp0) < 0.1f && HasEvent(evs, "infinity_block"), "Infinity blocks unadapted slash cleanly");

        e.infinityActive = false;
        e.DamageGojo(ShinjukuEngine.GOJO_MAX_HP * 0.35f, "魔虚罗·适应斩");
        Assert(e.uv70Done && Math.Abs(e.gojoHp - ShinjukuEngine.GOJO_MAX_HP * 0.70f) < 1f,
            "Gojo clamps at 70% HP and triggers first Unlimited Void");
        Console.WriteLine("PASS: Round 1 Gojo Infinity & 70% UV verified!");
    }

    private static void RunRound2KashimoAndHeian()
    {
        Console.WriteLine("=== 2. Round 2: Kashimo MBA, Heian Transform & Waffle Finisher -> R3 ===");
        ShinjukuEngine e = new ShinjukuEngine();
        e.blackFlashChanceOverride = 0f;
        e.StartKashimoGauntletPreview();
        for (int i = 0; i < 650; i++)
        {
            e.Update(0.02f, new ShinjukuInput(), 0f);
            if (e.phase == ShinjukuPhase.KashimoBattle) break;
        }
        Assert(e.phase == ShinjukuPhase.KashimoBattle && e.mbaActive && !e.heianForm,
            "Transitions from Gojo World Slash into Kashimo MBA Battle");

        for (int i = 0; i < 600; i++)
        {
            e.kashimoX = e.sukunaX;
            e.kashimoZ = e.sukunaZ - 1.2f;
            e.Update(0.02f, new ShinjukuInput(), 0f);
            if (e.heianForm) break;
        }
        Assert(e.heianForm && Math.Abs(e.sukunaMaxHp - ShinjukuEngine.SUKUNA_MAX_HP * 2.0f) < 1f,
            "Heian Transform doubles Sukuna Max HP to 1000 and restores True Form");
        for (int i = 0; i < 200; i++)
        {
            e.Update(0.02f, new ShinjukuInput(), 0f);
            if (e.phase == ShinjukuPhase.KashimoBattle) break;
        }
        Assert(e.phase == ShinjukuPhase.KashimoBattle, "Returns to KashimoBattle after HeianTransform");

        e.DamageKashimo(ShinjukuEngine.KASHIMO_MAX_HP, "捌");
        Assert(e.phase == ShinjukuPhase.KashimoWaffleFinisher, "Enters KashimoWaffleFinisher at <= 1% HP");
        for (int i = 0; i < 240; i++)
        {
            e.Update(0.02f, new ShinjukuInput(), 0f);
            if (e.phase == ShinjukuPhase.YujiHigurumaIntro) break;
        }
        Assert(e.phase == ShinjukuPhase.YujiHigurumaIntro && e.r3Active, "Waffle Finisher transitions seamlessly into Round 3");
        Console.WriteLine("PASS: Round 2 Kashimo, Heian Transform & R3 transition verified!");
    }

    private static void RunRound3YujiHigurumaTrial()
    {
        Console.WriteLine("=== 3. Round 3: Deadly Sentencing 3-Choice Trial, Confiscation & Sword Pass ===");
        ShinjukuEngine e = new ShinjukuEngine();
        e.blackFlashChanceOverride = 0f;
        e.StartYujiHigurumaPreview();
        for (int i = 0; i < 400; i++)
        {
            e.Update(0.02f, new ShinjukuInput(), 0f);
            if (e.phase == ShinjukuPhase.DeadlySentencing) break;
        }
        Assert(e.phase == ShinjukuPhase.DeadlySentencing, "Enters DeadlySentencing courtroom phase");

        e.SubmitTrialChoice(0);
        Assert(e.trialChoice == 0 && e.confiscatedT > 15f && e.higuExecSwordActive && e.trialDmgBuffT > 0f,
            "Choice 0 grants damage buff, confiscates skill for 18s, and activates Executioner's Sword");
        for (int i = 0; i < 200; i++)
        {
            e.Update(0.02f, new ShinjukuInput(), 0f);
            if (e.phase == ShinjukuPhase.YujiHigurumaBattle) break;
        }
        Assert(e.phase == ShinjukuPhase.YujiHigurumaBattle, "Returns to YujiHigurumaBattle after verdict");

        e.yujiHp = ShinjukuEngine.YUJI_MAX_HP * 0.25f;
        e.higuAwakenedDone = true;
        e.DamageHiguruma(e.higuHp + 500f, "捌");
        Assert(e.phase == ShinjukuPhase.HigurumaPassSword, "Defeating Higuruma with Executioner's Sword triggers HigurumaPassSword");
        for (int i = 0; i < 200; i++)
        {
            e.Update(0.02f, new ShinjukuInput { dash = (i == 20) }, 0f);
            if (e.phase == ShinjukuPhase.YutaYujiIntro) break;
        }
        Assert(e.phase == ShinjukuPhase.YutaYujiIntro, "Sword pass at low Yuji HP transitions cleanly to Round 4 Yuta rescue");
        Console.WriteLine("PASS: Round 3 Courtroom Trial, Confiscation & R4 rescue verified!");
    }

    private static void RunRound4YutaDomainToMaki()
    {
        Console.WriteLine("=== 4. Round 4: Yuta Domain HWB [X] & Ch. 251 World Slash -> Yuji -> Round 5 Maki ===");
        ShinjukuEngine e = new ShinjukuEngine();
        e.blackFlashChanceOverride = 0f;
        e.StartYutaYujiPreview();
        for (int i = 0; i < 300; i++)
        {
            e.Update(0.02f, new ShinjukuInput(), 0f);
            if (e.phase == ShinjukuPhase.YutaYujiBattle) break;
        }
        Assert(e.phase == ShinjukuPhase.YutaYujiBattle && e.yutaAlive && e.yujiAlive, "Enters YutaYujiBattle cleanly");

        e.Update(0.016f, new ShinjukuInput { hwb = true }, 0f);
        Assert(e.hwbActive, "Hollow Wicker Basket [X] activates inside Yuta's Domain");

        e.DamageYuta(ShinjukuEngine.YUTA_MAX_HP, "捌");
        Assert(e.phase == ShinjukuPhase.YutaWorldSlashFinisher && !e.hwbActive,
            "Pressing Yuta to <= 10% HP drops HWB and triggers Ch. 251 World Slash Finisher");
        for (int i = 0; i < 240; i++)
        {
            e.Update(1f / 60f, new ShinjukuInput(), 0f);
        }
        Assert(e.phase == ShinjukuPhase.YutaYujiBattle && !e.yutaAlive && e.yujiAlive,
            "Ch. 251 World Slash bisects Yuta and resumes duel against Yuji");
        e.DamageYuji(99999f, "解");
        Assert(e.phase == ShinjukuPhase.MakiAmbush && e.r5Active && e.makiAlive,
            "Finishing Yuji after Yuta falls triggers Round 5 MakiAmbush");
        Console.WriteLine("PASS: Round 4 HWB & Ch. 251 Finisher -> R5 Maki verified!");
    }
}
