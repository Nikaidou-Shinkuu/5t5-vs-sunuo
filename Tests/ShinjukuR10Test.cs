// Strict C# 5.0 headless simulation test suite for Round 10: Yuta Okkotsu in Gojo's Body (骨条悟 / Yujo)
// Verifies Option 1B (Hardcore Infinity), Option 2B (Guaranteed Recorder & Purple), Domain Clash, and dual win paths.
using System;
using System.Collections.Generic;
using WarGod.Core;

public static class ShinjukuR10Test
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
            Console.WriteLine("SHINJUKU_R10_TEST_PASS");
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
        ShinjukuEngine e = new ShinjukuEngine();
        e.blackFlashChanceOverride = 0f;

        // 1. Direct preview entry initializes Round 10 cleanly
        e.StartYujoPreview();
        Assert(e.phase == ShinjukuPhase.YujoBattle, "preview enters YujoBattle");
        Assert(e.r10Active && e.yujoAlive && e.heianForm, "R10 flags active");
        Assert(Math.Abs(e.yujoHp - ShinjukuEngine.YUJO_MAX_HP) < 0.1f, "Yujo HP 24000");
        Assert(Math.Abs(e.sukunaCe - ShinjukuEngine.SUKUNA_MAX_CE) < 0.1f, "CE full 1000");
        Assert(e.yujoDomainActive && e.yujoBurnoutT <= 0f, "Basketball domain & Infinity active");
        e.DrainEvents();

        // 2. Option 1B: Hardcore Canon Infinity blocks Dismantle/Fuga (0 dmg), Cleave/Shrine/WorldSlash bypass
        e.sukunaCe = 400f;
        ShinjukuInput inp = new ShinjukuInput();
        inp.dismantle = true;
        e.Update(0.016f, inp, 0f);
        Assert(e.sukunaCe >= 424f && e.sukunaCe <= 426f, "Dismantle grants +25 CE even against Infinity");
        e.DrainEvents();
        e.DamageYujo(200f, "解");
        e.DamageYujo(500f, "灶「开」");
        List<ShinjukuEvent> evs = e.DrainEvents();
        Assert(Math.Abs(e.yujoHp - ShinjukuEngine.YUJO_MAX_HP) < 0.1f, "1B: Dismantle & Fuga deal 0 dmg");
        Assert(HasEvent(evs, "yujo_infinity_block"), "1B: emits yujo_infinity_block");

        e.DamageYujo(400f, "捌");
        Assert(e.yujoHp < ShinjukuEngine.YUJO_MAX_HP, "1B: Cleave bypasses Infinity");
        float afterCleave = e.yujoHp;
        e.DamageYujo(300f, "御厨子·解");
        Assert(e.yujoHp < afterCleave, "1B: Shrine bypasses Infinity");
        float afterShrine = e.yujoHp;
        e.DamageYujo(500f, "世界斩");
        Assert(e.yujoHp < afterShrine, "1B: World Slash bypasses Infinity");

        // 3. Basketball Domain Clash: [Q] opens clash, 1400 dmg shatters domain -> 5s burnout & 130% Dismantle!
        e.StartYujoPreview();
        e.yujoClashWarnT = 4.0f;
        e.sukunaCe = 1000f;
        e.DrainEvents();
        inp = new ShinjukuInput();
        inp.domain = true;
        e.Update(0.016f, inp, 0f);
        evs = e.DrainEvents();
        Assert(e.yujoClashActiveT > 0f && e.shrineActive, "[Q] opens domain clash");
        Assert(HasEvent(evs, "yujo_domain_clash_start"), "emits yujo_domain_clash_start");

        e.DamageYujo(ShinjukuEngine.YUJO_CLASH_BREAK_DMG + 50f, "捌");
        evs = e.DrainEvents();
        Assert(e.yujoBurnoutT >= 4.9f && e.yujoStunT >= 2.9f && !e.yujoDomainActive, "clash shattered -> 5s burnout");
        Assert(HasEvent(evs, "yujo_domain_shatter"), "emits yujo_domain_shatter");

        float hpBeforeBurnoutDismantle = e.yujoHp;
        e.DamageYujo(100f, "解");
        Assert(Math.Abs((hpBeforeBurnoutDismantle - e.yujoHp) - 130f) < 1f, "Dismantle hits for 130% during burnout");

        // 4. [X] Hollow Wicker Basket protects against un-clashed UV sure-hit; unblocked applies 4.5s stun + 220 dmg
        e.StartYujoPreview();
        e.yujoClashWarnT = 0.01f;
        ShinjukuInput hwbInp = new ShinjukuInput();
        hwbInp.hwb = true;
        e.Update(0.02f, hwbInp, 0f);
        Assert(e.playerStunT <= 0f && e.hwbDurability < 100f, "HWB blocks UV stun");

        e.StartYujoPreview();
        e.yujoClashWarnT = 0.01f;
        e.hwbActive = false;
        float hpBeforeUv = e.sukunaHp;
        e.Update(0.02f, new ShinjukuInput(), 0f);
        Assert(e.playerStunT >= 4.4f && (hpBeforeUv - e.sukunaHp) >= 219f, "unblocked UV stuns 4.5s and deals 220 dmg");

        // 5. Option 2B: Guaranteed 35% HP Inumaki Recorder + Hollow Purple sequence (non-lethal min 10% HP!)
        e.StartYujoPreview();
        e.sukunaHp = 200f; // Low HP test -> must NOT kill Sukuna (floor = 100f = 10% max HP!)
        e.DrainEvents();
        e.DamageYujo(ShinjukuEngine.YUJO_MAX_HP * 0.66f, "捌");
        evs = e.DrainEvents();
        Assert(e.phase == ShinjukuPhase.YujoPurpleClimax, "enters YujoPurpleClimax at <= 35% HP");
        Assert(HasEvent(evs, "yujo_recorder_freeze"), "emits yujo_recorder_freeze");

        bool sawChant = false, sawBoom = false;
        float hpAtBoom = -1f;
        for (int f = 0; f < 280; f++)
        {
            e.Update(0.016f, new ShinjukuInput(), 0f);
            List<ShinjukuEvent> stepEvs = e.DrainEvents();
            if (HasEvent(stepEvs, "yujo_purple_chant")) sawChant = true;
            if (HasEvent(stepEvs, "yujo_purple_detonate")) { sawBoom = true; hpAtBoom = e.sukunaHp; }
        }
        Assert(sawChant && sawBoom, "2B sequence emits chant and detonate");
        Assert(e.phase == ShinjukuPhase.YujoBattle, "returns to YujoBattle after climax");
        Assert(Math.Abs(hpAtBoom - e.sukunaMaxHp * 0.10f) < 1f, "2B Purple clamps Sukuna HP to >= 10% non-lethal");
        Assert(e.yujoBurnoutT >= 11.5f && !e.yujoDomainActive, "post-Purple domain shattered & 12s burnout");

        // 6a. Win path 1: defeat Yujo <= 8% HP after Purple -> YujoCollapseOutro -> Round 11 AngelIntro
        e.DamageYujo(e.yujoHp, "捌");
        Assert(e.phase == ShinjukuPhase.YujoCollapseOutro, "enters YujoCollapseOutro on HP defeat");
        for (int f = 0; f < 380; f++) e.Update(0.016f, new ShinjukuInput(), 0f);
        Assert(e.phase == ShinjukuPhase.AngelIntro, "seamlessly advances to Round 11 AngelIntro after R10 collapse outro");

        // 6b. Win path 2: Copy timer expiry (120s) -> YujoCollapseOutro -> Victory
        e.StartYujoPreview();
        e.yujoCopyTimer = 0.02f;
        e.Update(0.03f, new ShinjukuInput(), 0f);
        Assert(e.phase == ShinjukuPhase.YujoCollapseOutro, "enters YujoCollapseOutro on copy timer expiry");

        // 7. Seamless transition from R9 YujoTeaserOutro -> YujoBattle
        e.StartTodoYujiPreview();
        e.phase = ShinjukuPhase.YujoTeaserOutro;
        e.yujoOutroT = 6.95f;
        e.yujoOutroStage = 2;
        e.Update(0.10f, new ShinjukuInput(), 0f);
        Assert(e.phase == ShinjukuPhase.YujoBattle, "R9 YujoTeaserOutro seamlessly transitions into Round 10 YujoBattle");
    }
}
