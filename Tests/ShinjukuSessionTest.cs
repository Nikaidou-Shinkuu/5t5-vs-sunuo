using System;
using WarGod.Core;

public static class ShinjukuSessionTest
{
    static void Check(bool b, string msg) { if (!b) throw new Exception(msg); }

    public static void Main()
    {
        var e = new ShinjukuEngine();
        var p = new ShinjukuProgress(99, -1);
        Check(p.SavedRound == 0 && p.Endings == 0, "Invalid save fallback");
        Check(p.Begin(1, false) && !p.Observe(e), "Save once at start");
        e.Update(1f / 60, new ShinjukuInput { skipCutscene = true }, 0);
        Check(e.phase == ShinjukuPhase.OpeningCharge && e.phaseT == 0, "Opening skipped the dodge warning");
        for (int i = 0; i < 54; ++i) e.Update(1f / 60, new ShinjukuInput { skipCutscene = true }, 0);
        Check(e.phase == ShinjukuPhase.OpeningDodge && !e.openingDodged, "Skip is not an auto-dodge");
        e.Update(1f / 60, new ShinjukuInput { dash = true }, 0);
        Check(e.openingDodged, "Dodge still works after skip");

        for (int n = 1; n <= 12; ++n)
        {
            ShinjukuRounds.Start(e, n);
            p.Begin(n, false);
            Check(!p.Observe(e) && p.SavedRound == n && p.Round == n, "Wrong entry " + n);
            for (int i = 0; i < 1200 && !ShinjukuRounds.IsBattle(e.phase); ++i)
            {
                e.Update(ShinjukuSteps.Step, new ShinjukuInput(), 0);
                Check(!p.Observe(e) && p.Round == n, "Wrong intro " + n);
            }
            Check(ShinjukuRounds.IsBattle(e.phase), "Stuck in intro " + n);
            e.phase = ShinjukuPhase.Defeat;
            Check(!p.Observe(e) && p.Round == n, "Defeat lost checkpoint " + n);
            ShinjukuRounds.Start(e, p.Round);
            Check(!p.Observe(e) && p.Round == n && e.sukunaHp > 0, "Retry " + n);
        }
        p.Begin(6, false);
        ShinjukuRounds.Start(e, 7);
        Check(p.Observe(e) && p.SavedRound == 7 && !p.Observe(e), "Advance campaign once");
        for (int n = 1; n <= 12; ++n)
        {
            ShinjukuRounds.Start(e, n);
            Check(!p.Begin(n, true) && !p.Observe(e) && p.Round == n && p.SavedRound == 7, "Practice isolation " + n);
        }
        e.phase = ShinjukuPhase.Victory; e.finaleEndingKind = 2;
        Check(!p.Observe(e) && p.Endings == 0, "Practice affects endings");
        p.Begin(12, false);
        Check(p.Observe(e) && p.Endings == 2 && !p.Observe(e), "IF ending");
        e.finaleEndingKind = 1;
        Check(p.Observe(e) && p.Endings == 3 && !p.Observe(e), "Both endings");
        foreach (int fps in new int[] { 10, 30, 60, 90, 120, 144, 240 })
        {
            var steps = new ShinjukuSteps();
            e.Reset(); e.EnterBattleDirectlyForTest();
            int ticks = 0, toggles = 0;
            for (int i = 0; i < fps; ++i)
            {
                var frame = new ShinjukuInput { lockOn = i == 0, tenShadows = i == 0 };
                steps.Queue(1f / fps, frame);
                bool lastLock = e.lockOn;
                while (steps.Tick(e, frame, 0))
                {
                    ++ticks;
                    if (lastLock != e.lockOn) ++toggles;
                    lastLock = e.lockOn;
                }
            }
            Check(ticks == 60 && toggles == 1 && !e.lockOn && e.cdTenShadows > 0,
                "Input lost/replayed at " + fps + " FPS. Ticks=" + ticks + " toggles=" + toggles);
        }
        var clock = new ShinjukuSteps();
        var empty = new ShinjukuInput();
        e.Reset(); e.EnterBattleDirectlyForTest();
        clock.Queue(0.006f, new ShinjukuInput { lockOn = true, tenShadows = true });
        clock.Clear();
        clock.Queue(1f / 60, empty); clock.Tick(e, empty, 0);
        Check(e.lockOn && e.cdTenShadows == 0, "Input leaked through pause");
        Console.WriteLine("PASS session: all 12 entry points, retries, campaign, endings, skip, 10-240 Hz");
    }
}
