// Strict C# 5.0 headless simulation test suite for the Marvel Crossover Easter Egg (Round 13):
// Fat Spider-Man vs 250,000 HP Boss Sukuna (all inherited skills).
using System;
using System.Collections.Generic;
using WarGod.Core;

public static class ShinjukuMarvelTest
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
            RunAll();
            Console.WriteLine("SHINJUKU_MARVEL_TEST_PASS");
            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine("FAIL: " + ex.Message);
            return 1;
        }
    }

    private static void RunAll()
    {
        // 1. Phone cutscene progression & Space skip
        ShinjukuEngine e = new ShinjukuEngine();
        e.blackFlashChanceOverride = 0f;
        e.StartMarvelPreview();
        Assert(e.phase == ShinjukuPhase.MarvelPhoneCutscene && e.marvelActive, "Starts in MarvelPhoneCutscene");
        bool sawMsg = false, sawCut = false;
        for (int i = 0; i < 160; i++)
        {
            e.Update(0.05f, new ShinjukuInput(), 0f);
            List<ShinjukuEvent> evs = e.DrainEvents();
            if (evs != null)
            {
                for (int j = 0; j < evs.Count; j++)
                {
                    if (evs[j].type == "marvel_phone_msg" && evs[j].text == "我不行了，接下来靠你了") sawMsg = true;
                    if (evs[j].type == "marvel_phone_to_shinjuku") sawCut = true;
                }
            }
            if (e.phase == ShinjukuPhase.MarvelBattle) break;
        }
        Assert(sawMsg && sawCut, "Phone message and Shinjuku cut fired");
        Assert(e.phase == ShinjukuPhase.MarvelBattle, "Cutscene transitions to MarvelBattle");
        Assert(Math.Abs(e.bossSukunaMaxHp - ShinjukuEngine.GOJO_MAX_HP * 10f) < 0.1f, "Boss Sukuna HP is exact 10x Gojo (250,000)");
        Assert(Math.Abs(e.spideyMaxHp - ShinjukuEngine.SPIDEY_MAX_HP) < 0.1f, "Player Fat Spider-Man Max HP is 2,000");

        // Space skip check
        e.StartMarvelPreview();
        for (int i = 0; i < 14; i++) e.Update(0.05f, new ShinjukuInput(), 0f);
        e.Update(0.02f, new ShinjukuInput { skipCutscene = true }, 0f);
        Assert(e.phase == ShinjukuPhase.MarvelBattle, "Space skips phone cutscene cleanly");

        // 1b. Movement frame consistency with Sukuna (LH facing -Z at camYaw=0: W=-Z, D=-X, A=+X)
        float mx0 = e.spideyX, mz0 = e.spideyZ;
        e.Update(0.05f, new ShinjukuInput { right = true }, 0f);
        Assert(e.spideyX < mx0 - 0.1f, "D moves screen-right (-X) at camYaw=0, matching Sukuna");
        mx0 = e.spideyX;
        e.Update(0.05f, new ShinjukuInput { left = true }, 0f);
        Assert(e.spideyX > mx0 + 0.1f, "A moves screen-left (+X) at camYaw=0, matching Sukuna");
        mz0 = e.spideyZ;
        e.Update(0.05f, new ShinjukuInput { up = true }, 0f);
        Assert(e.spideyZ < mz0 - 0.1f, "W moves forward (-Z) at camYaw=0");
        // Reset position before melee checks
        e.spideyX = 0f; e.spideyZ = 5f;

        // 2. [LMB] 红肠 melee & 10th swing fires white spider-web attaching 3s!
        e.bossSukunaX = e.spideyX;
        e.bossSukunaZ = e.spideyZ - 3.0f;
        e.bossSukunaDismantleCd = 99f; e.bossSukunaCleaveCd = 99f; e.bossSukunaShrineCd = 99f;
        e.bossSukunaFugaCd = 99f; e.bossSukunaWorldSlashCd = 99f; e.bossSukunaTenShadowsCd = 99f;
        float hp0 = e.bossSukunaHp;
        bool sawBonusWeb = false;
        for (int swing = 1; swing <= 10; swing++)
        {
            e.cdSausage = 0f;
            e.Update(0.02f, new ShinjukuInput { dismantle = true }, 0f);
            if (HasEvent(e.DrainEvents(), "marvel_sausage_10_web")) sawBonusWeb = true;
        }
        Assert(e.bossSukunaHp < hp0 - 6000f, "10 sausage swings dealt melee damage");
        Assert(sawBonusWeb && e.spideySausageCount == 10, "10th sausage attack fires bonus spider-web");
        for (int i = 0; i < 15; i++) e.Update(0.02f, new ShinjukuInput(), 0f);
        Assert(e.marvelSukunaWebT >= 2.6f, "Bonus spider-web attached for ~3s");

        // 3. [RMB] 蜘蛛丝 damages & slows
        e.cdSpideyWeb = 0f; e.marvelSukunaWebT = 0f;
        float hpWeb0 = e.bossSukunaHp;
        e.Update(0.02f, new ShinjukuInput { cleave = true }, 0f);
        for (int i = 0; i < 20; i++) e.Update(0.02f, new ShinjukuInput(), 0f);
        Assert(e.bossSukunaHp < hpWeb0 && e.marvelSukunaWebT > 2.5f, "RMB web damages and attaches slow");

        // 4. [E] 砸口 white-sock raccoons charge & hit
        e.cdZakou = 0f;
        float hpZak0 = e.bossSukunaHp;
        e.Update(0.02f, new ShinjukuInput { fuga = true }, 0f);
        Assert(e.marvelRaccoons.Count == ShinjukuEngine.ZAKOU_COUNT, "Spawns 6 white-sock raccoons");
        bool sawZakHit = false;
        for (int i = 0; i < 60; i++)
        {
            e.Update(0.02f, new ShinjukuInput(), 0f);
            if (HasEvent(e.DrainEvents(), "marvel_zakou_hit")) sawZakHit = true;
        }
        Assert(sawZakHit && e.bossSukunaHp < hpZak0 - 5000f, "Raccoons charge and deal damage shouting 砸口!");

        // 5. [C] 蚁人去哪里了 roots 5s with DoT, then Ant-Man pops out and vanishes
        e.cdAntMan = 0f;
        float hpAnt0 = e.bossSukunaHp;
        float bx0 = e.bossSukunaX, bz0 = e.bossSukunaZ;
        e.Update(0.02f, new ShinjukuInput { tenShadows = true }, 0f);
        Assert(e.marvelAntManT > 4.9f, "Ant-Man roots Boss Sukuna for 5s");
        bool sawAntPop = false, sawAntVanish = false;
        for (int i = 0; i < 145; i++)
        {
            e.Update(0.05f, new ShinjukuInput(), 0f);
            if (i < 90)
                Assert(Math.Abs(e.bossSukunaX - bx0) < 0.01f && Math.Abs(e.bossSukunaZ - bz0) < 0.01f, "Boss Sukuna stays rooted during Ant-Man 5s");
            List<ShinjukuEvent> evs = e.DrainEvents();
            if (HasEvent(evs, "marvel_antman_appear")) sawAntPop = true;
            if (HasEvent(evs, "marvel_antman_vanish")) sawAntVanish = true;
        }
        Assert(sawAntPop && sawAntVanish, "Ant-Man popped out after 5s and vanished");
        Assert(e.bossSukunaHp < hpAnt0 - 9000f, "Ant-Man dealt continuous DoT + pop burst damage");

        // 6. [F] MJ! summons Spider-Man ally for 5s & continuously heals 50% Max HP
        e.cdMj = 0f;
        e.spideyHp = 600f;
        float hpMj0 = e.bossSukunaHp;
        e.Update(0.02f, new ShinjukuInput { rct = true }, 0f);
        Assert(e.mjSpideyAlive, "MJ! summoned Spider-Man ally");
        for (int i = 0; i < 110; i++) e.Update(0.05f, new ShinjukuInput(), 0f);
        Assert(!e.mjSpideyAlive, "MJ Spider-Man departed after 5s");
        Assert(Math.Abs(e.spideyHp - 1600f) < 35f, "MJ! healed ~50% Max HP (+1000)");
        Assert(e.bossSukunaHp < hpMj0, "MJ Spider-Man damaged Boss Sukuna");

        // 7. [Q] 流逝凄惨庭: fails above 50% HP; succeeds <= 50%, clashes Shrine, 10s Restaurant + Clown + Dog Guard + Narrator,
        //    30s poison (50 HP / 0.1s), and permanent Shrine seal after 10s even on Black Flash!
        e.spideyHp = e.spideyMaxHp;
        e.cdMarvelUlt = 0f;
        e.Update(0.02f, new ShinjukuInput { domain = true }, 0f);
        Assert(!e.marvelDomainActive, "Ult Q blocked when HP > 50%");

        e.spideyHp = 900f; // <= 50%
        e.bossSukunaShrineActive = true;
        e.bossSukunaShrineT = 6.0f;
        e.bossSukunaShrineCd = 99f;
        e.DrainEvents();
        e.Update(0.02f, new ShinjukuInput { domain = true }, 0f);
        List<ShinjukuEvent> ultEvs = e.DrainEvents();
        Assert(e.marvelDomainActive && e.spideyClownForm && e.marvelPoopFaceActive, "Ult Q activates 67 Restaurant, Clown & poop face");
        Assert(e.dogGuardAlive && e.narratorAlive, "Ult Q summons Dog Guard & bald military Narrator");
        Assert(!e.bossSukunaShrineActive && HasEvent(ultEvs, "marvel_domain_clash"), "Ult Q clashes and removes Boss Shrine");
        Assert(e.marvelPoisonT > 29.5f, "Inflicts 30s poison");

        // Measure 1.0s of pure poison + summon ticks (verify exact 50/0.1s poison drain rate!)
        e.dogGuardAlive = false; e.narratorAlive = false; // isolate poison tick rate precisely
        float pHp0 = e.bossSukunaHp;
        for (int i = 0; i < 20; i++) e.Update(0.05f, new ShinjukuInput(), 0f);
        float pLost = pHp0 - e.bossSukunaHp;
        Assert(pLost >= 450f && pLost <= 550f, "Poison drains ~500 HP/sec (50 per 0.1s), actual=" + pLost);
        e.dogGuardAlive = true; e.narratorAlive = true;

        // Finish remaining ~9s of 10s domain
        for (int i = 0; i < 200; i++) e.Update(0.05f, new ShinjukuInput(), 0f);
        Assert(!e.marvelDomainActive && !e.spideyClownForm && !e.dogGuardAlive && !e.narratorAlive && !e.marvelPoopFaceActive,
            "After 10s domain ends, visuals & summons disappear");
        Assert(e.marvelPoisonT > 18f, "30s poison continues after 10s domain ends");
        Assert(e.bossSukunaShrinePermDisabled && e.bossSukunaShrineSealReason == "宿傩无法吃完67餐厅的所有食物，受到了惩罚",
            "Boss Shrine permanently sealed with exact 67 Restaurant reason");

        // Verify Black Flash cannot restore Shrine!
        e.blackFlashChanceOverride = 1.0f;
        e.bossSukunaCleaveCd = 0f;
        e.bossSukunaShrineCd = 0f;
        e.bossSukunaX = e.spideyX;
        e.bossSukunaZ = e.spideyZ - 2.5f;
        e.DrainEvents();
        e.Update(0.02f, new ShinjukuInput(), 0f);
        Assert(e.bossSukunaShrinePermDisabled && !e.bossSukunaShrineActive, "Even Black Flash cannot restore sealed Shrine");

        // 8. 5% HP Finisher -> "宿傩的爸爸是宿建国！" -> "我不跟你们玩了" -> 宿坨 -> Victory
        e.DrainEvents();
        e.DamageBossSukuna(e.bossSukunaHp - 10000f, "红肠重击", false);
        Assert(e.phase == ShinjukuPhase.MarvelFinisherOutro, "Triggers MarvelFinisherOutro at <= 5% HP");
        bool sawShout = false, sawSludge = false;
        for (int i = 0; i < 160; i++)
        {
            List<ShinjukuEvent> fevs = e.DrainEvents();
            if (fevs != null)
            {
                for (int j = 0; j < fevs.Count; j++)
                {
                    if (fevs[j].type == "marvel_finisher_shout" && fevs[j].text.Contains("宿傩的爸爸是宿建国")) sawShout = true;
                    if (fevs[j].type == "marvel_sukuna_sludge" && fevs[j].text.Contains("我不跟你们玩了")) sawSludge = true;
                }
            }
            if (e.phase == ShinjukuPhase.Victory) break;
            e.Update(0.05f, new ShinjukuInput(), 0f);
        }
        Assert(sawShout && sawSludge && e.bossSukunaSludgeForm, "Finisher shout, cry & sludge form fired");
        Assert(e.phase == ShinjukuPhase.Victory && e.finaleEndingKind == 3, "Reaches Marvel Crossover Victory");
    }
}
