// Strict C# 5.0 headless simulation test suite for the Finale Chapter (Rounds 11-12):
// - Round 11: Hana Kurusu / Angel (Jacob's Ladder, reverse-light climb strike, 264 four-arm restore)
// - Round 12: Yuji Domain "神秘农家乐" (3B skip intro, 4-arm HWB, Megumi shadow puddle,
//             Nobara Resonance cutscene shattering HWB & interrupting Shrine, Dual 2B endings)
using System;
using System.Collections.Generic;
using WarGod.Core;

public static class ShinjukuFinaleTest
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
            Console.WriteLine("SHINJUKU_FINALE_TEST_PASS");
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
        // 1. Round 11: Angel aerial duel, Jacob's Ladder, Reverse-Light Climb Strike & 264 four-arm restore
        ShinjukuEngine e = new ShinjukuEngine();
        e.blackFlashChanceOverride = 0f;
        e.StartAngelPreview();
        Assert(e.phase == ShinjukuPhase.AngelIntro && e.r11Active && e.angelAlive && e.yujiAlive && e.todoAlive,
            "Round 11 preview initializes Angel, Yuji & Todo");
        for (int i = 0; i < 220; i++) { e.Update(0.016f, new ShinjukuInput(), 0f); if (e.phase == ShinjukuPhase.AngelBattle) break; }
        Assert(e.phase == ShinjukuPhase.AngelBattle, "Transitions cleanly to AngelBattle");

        // Trigger Jacob's Ladder and perform Reverse-Light Climb Strike inside beam
        e.angelLadderActiveT = 3.0f;
        e.angelLadderX = e.sukunaX;
        e.angelLadderZ = e.sukunaZ;
        e.DrainEvents();
        float angelHp0 = e.angelHp;
        e.Update(0.016f, new ShinjukuInput { dash = true }, 0f);
        List<ShinjukuEvent> evs = e.DrainEvents();
        Assert(HasEvent(evs, "angel_climb_strike"), "Climb strike triggered inside Jacob's Ladder");
        Assert(e.angelGroundedT >= 4.0f && e.angelY <= 0.1f && e.angelLadderActiveT <= 0f, "Angel grounded & ladder interrupted");
        Assert(e.angelHp < angelHp0 - 1500f, "Climb strike dealt burst damage");

        // Press Angel to finisher threshold -> four-arm restore -> Round 12 YujiDomainIntro!
        e.sukunaHp = 400f; e.sukunaCe = 200f;
        e.DamageAngel(ShinjukuEngine.ANGEL_MAX_HP, "捌");
        Assert(e.phase == ShinjukuPhase.AngelClimbFinisher, "Enters AngelClimbFinisher at <= 15% HP");
        for (int i = 0; i < 310; i++) e.Update(0.016f, new ShinjukuInput(), 0f);
        Assert(e.phase == ShinjukuPhase.YujiDomainIntro, "Seamlessly enters Round 12 YujiDomainIntro");
        Assert(!e.r11SukunaWoundedArms && Math.Abs(e.sukunaHp - e.sukunaMaxHp) < 1f && Math.Abs(e.sukunaCe - 1000f) < 1f,
            "Sukuna restored to full HP & 1000 CE with 4 arms");

        // 2. Round 12: 3B intro skip with Space (after 0.35s guard)
        e.StartYujiDomainPreview();
        Assert(e.phase == ShinjukuPhase.YujiDomainIntro, "R12 preview starts in YujiDomainIntro");
        for (int i = 0; i < 10; i++) e.Update(0.05f, new ShinjukuInput(), 0f);
        e.Update(0.016f, new ShinjukuInput { skipCutscene = true }, 0f);
        Assert(e.phase == ShinjukuPhase.YujiDomainBattle, "Space skips 3B YujiDomainIntro cleanly");

        // 3. Four-arm HWB allows Dismantle while blocking sure-hit!
        e.Update(0.016f, new ShinjukuInput { hwb = true }, 0f);
        Assert(e.hwbActive, "HWB [X] opens inside 神秘农家乐");
        e.sukunaCe = 500f; e.cdDismantle = 0f;
        e.Update(0.016f, new ShinjukuInput { dismantle = true }, 0f);
        Assert(e.sukunaCe > 520f, "Four-arm HWB still permits Dismantle (+25 CE)");

        float hpBeforeSure = e.sukunaHp;
        float dur0 = e.hwbDurability;
        e.r12SureHitAcc = ShinjukuEngine.R12_SUREHIT_INTERVAL + 0.05f;
        e.Update(0.016f, new ShinjukuInput(), 0f);
        Assert(Math.Abs(e.sukunaHp - hpBeforeSure) < 1f && e.hwbDurability < dur0, "HWB blocked sure-hit & consumed durability");

        // 4. Megumi shadow puddle awakens at <= 65% HP and traps Sukuna if standing inside
        e.DamageYuji(ShinjukuEngine.R12_YUJI_MAX_HP * 0.40f, "捌");
        Assert(e.r12MegumiAwakened, "Megumi shadow puddle awakened at <= 65% Yuji HP");
        e.r12ShadowWarnT = 0.01f; e.r12ShadowX = e.sukunaX; e.r12ShadowZ = e.sukunaZ;
        e.Update(0.02f, new ShinjukuInput(), 0f);
        Assert(e.megumiTrapT >= 1.5f, "Shadow puddle trapped Sukuna");

        // 5. Nobara Resonance Cutscene at <= 25% HP shatters HWB & enters FinaleLastStand
        e.shrineActive = true; e.hwbActive = true;
        e.DamageYuji(ShinjukuEngine.R12_YUJI_MAX_HP * 0.40f, "捌");
        Assert(e.phase == ShinjukuPhase.NobaraResonanceCutscene, "Triggers NobaraResonanceCutscene at <= 25% HP");
        bool sawChamber = false, sawImpact = false;
        for (int i = 0; i < 260; i++)
        {
            e.Update(0.016f, new ShinjukuInput(), 0f);
            List<ShinjukuEvent> se = e.DrainEvents();
            if (HasEvent(se, "nobara_cutscene_start")) sawChamber = true;
            if (HasEvent(se, "nobara_resonance_impact")) sawImpact = true;
        }
        Assert(sawChamber && sawImpact, "Nobara 3D chamber cut & nail impact fired");
        Assert(e.phase == ShinjukuPhase.FinaleLastStand && e.r12HwbShattered && !e.shrineActive, "Shrine interrupted & HWB shattered into FinaleLastStand");

        // 6a. Dual Ending 1: Canon True Ending (Blobkuna) when Sukuna falls during FinaleLastStand
        e.DamageSukunaFromFinale(9999f, "虎杖·终极黑闪");
        Assert(e.phase == ShinjukuPhase.CanonEndingOutro && e.finaleEndingKind == 1, "Enters CanonEndingOutro (Blobkuna)");
        for (int i = 0; i < 420; i++) e.Update(0.016f, new ShinjukuInput(), 0f);
        Assert(e.phase == ShinjukuPhase.Victory && e.finaleEndingKind == 1, "Canon Ending reaches Victory with endingKind=1");

        // 6b. Dual Ending 2: IF Hidden Ending when player defeats Yuji during FinaleLastStand
        e.StartYujiDomainPreview();
        for (int i = 0; i < 10; i++) e.Update(0.05f, new ShinjukuInput(), 0f);
        e.Update(0.016f, new ShinjukuInput { skipCutscene = true }, 0f);
        e.DamageYuji(ShinjukuEngine.R12_YUJI_MAX_HP * 0.80f, "捌");
        for (int i = 0; i < 260; i++) e.Update(0.016f, new ShinjukuInput(), 0f);
        Assert(e.phase == ShinjukuPhase.FinaleLastStand, "Reached FinaleLastStand for IF ending test");
        e.DamageYuji(e.yujiHp, "捌");
        Assert(e.phase == ShinjukuPhase.IfEndingOutro && e.finaleEndingKind == 2, "Enters IfEndingOutro");
        for (int i = 0; i < 320; i++) e.Update(0.016f, new ShinjukuInput(), 0f);
        Assert(e.phase == ShinjukuPhase.MarvelPhoneCutscene && e.finaleEndingKind == 2, "IF Ending seamlessly triggers MarvelPhoneCutscene");
    }
}
