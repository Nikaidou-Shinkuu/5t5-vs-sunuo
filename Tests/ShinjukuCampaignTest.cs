// Full playthroughs from Reset using only ordinary input, aiming, trial choice
// and the optional assist setting. No HP edits, phase injection or damage calls.
using System;
using WarGod.Core;

public static class ShinjukuCampaignTest
{
    public static ShinjukuInput Input(ShinjukuEngine e, bool holdAtFinale)
    {
        var a = new ShinjukuInput();
        if (holdAtFinale && e.phase == ShinjukuPhase.FinaleLastStand) return a;
        a.skipCutscene = true;
        a.worldSlash = e.worldSlashUnlocked;
        if (!ShinjukuRounds.IsBattle(e.phase))
        {
            a.dash = e.phaseT > 0.75f || e.phase == ShinjukuPhase.OpeningDodge;
            if (e.phase == ShinjukuPhase.DeadlySentencing) e.SubmitTrialChoice(1);
            return a;
        }
        float d = e.DistSukunaGojo();
        a.dismantle = true;
        a.cleave = d < 4.12f;
        a.tenShadows = !e.tenShadowsDestroyed && !(e.mahoAlive && e.agitoAlive);
        a.rct = e.sukunaHp < e.sukunaMaxHp * .52f && e.sukunaCe >= 300;
        a.hwb = !e.hwbActive && (e.r12Active || e.yutaDomainOpen);
        a.domain = e.cdDomain <= 0 && e.sukunaCe >= 1000 &&
            (e.uvActive || e.yujoClashWarnT > 0 || !e.r10Active && (!e.infinityActive || e.phase != ShinjukuPhase.Battle));
        a.worldSlashZ = e.cdWorldSlashZ <= 0 && e.heianForm && e.sukunaCe >= 470 &&
            e.sukunaHp > 300 && !a.domain && !a.rct && !e.r10Active;
        a.fuga = e.cdFuga <= 0 && e.sukunaCe >= 450 && !e.infinityActive && !a.domain && !a.worldSlashZ && !a.rct;
        if (e.r11Active && e.angelGroundedT <= 0 && e.angelLadderWarnT > 0)
        {
            a.dash = e.angelLadderWarnT < .47f;
            return a;
        }
        a.dash = true;
        a.up = d > 2.78f;
        if (e.phase == ShinjukuPhase.Battle)
        {
            if (e.infinityActive) { a.up = d > 14; a.left = true; }
            if (!e.assistMode)
            {
                // Save the full energy bar for the clash at the two health thresholds.
                a.domain = e.uvClashActive && e.sukunaCe >= 1000;
                a.fuga = false;
                a.rct = e.sukunaHp < e.sukunaMaxHp * .4f && e.sukunaCe >= 300 && !e.uvActive;
            }
        }
        return a;
    }

    public static void Run(bool assist, int ending)
    {
        var e = new ShinjukuEngine { assistMode = assist };
        var checkpoint = new ShinjukuProgress(0, 0);
        checkpoint.Begin(1, false);
        int tick = 0;
        int round = 1;
        while (tick < 60 * 1200 && e.phase != ShinjukuPhase.Victory && e.phase != ShinjukuPhase.Defeat)
        {
            ++tick;
            float yaw = (float)Math.Atan2(e.sukunaX - e.ActiveEnemyX(), e.sukunaZ - e.ActiveEnemyZ());
            e.Update(1f / 60, Input(e, ending == 1), yaw);
            e.DrainEvents();
            checkpoint.Observe(e);
            if (checkpoint.SavedRound != round)
            {
                if (checkpoint.SavedRound != ++round) throw new Exception("Skipped chapter");
            }
            if (float.IsNaN(e.sukunaX + e.sukunaZ + e.sukunaHp + e.sukunaCe) ||
                e.sukunaHp < 0 || e.sukunaCe < 0 || e.sukunaCe > 1000.01f)
                throw new Exception("Invalid state in " + e.phase);
        }
        if (round != 12 || e.phase != ShinjukuPhase.Victory || checkpoint.Endings != ending)
            throw new Exception("Campaign stalled on round " + round + " at " + e.phase + ", ending " + e.finaleEndingKind);
        Console.WriteLine("PASS 12 rounds, assist=" + assist + ", ending=" + ending + ", ticks=" + tick);
    }

    public static void Main()
    {
        Run(false, 2);
        Run(false, 1);
        Run(true, 2);
        Run(true, 1);
    }
}
