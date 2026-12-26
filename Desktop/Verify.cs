using System;
using System.Diagnostics;
using System.IO;
using WarGod.Core;
using Phase = WarGod.Core.ShinjukuPhase;

namespace Night
{
    sealed partial class Game
    {
        void Sample(string file)
        {
            for (int i = 0; i < 3; i++)
            {
                ui.Begin();
                sound.Update(1f / 60, !menu, false, opt);
                Paint(i == 2 ? file : null);
            }
        }
        static void Check(bool value, string message)
        {
            if (!value)
                throw new InvalidOperationException(message);
        }
        void Act(int key = -1, int button = -1, float x = -1, float y = -1, bool focus = true)
        {
            Controls.testKey = key;
            Controls.testButton = button;
            Controls.testFocus = focus;
            Controls.point = new Vec(x, y);
            Frame(1f / 60);
            Controls.testKey = Controls.testButton = -1;
            Controls.testFocus = true;
        }

        void VerifyInteraction()
        {
            Switch(Page.Title);
            Act('S');
            Check(selected == 1, "Keyboard menu down");
            Act(257);
            Check(page == Page.Chapters, "Open chapter selector");
            Act(262);
            Act(264);
            Check(selected == 5, "Chapter grid navigation");
            Act(257);
            Check(round == 6 && play && progress.Practice, "Start practice");
            Act(256);
            Check(page == Page.Pause, "Escape pause");
            Act(256);
            Check(play, "Escape resume");
            Act(-1, -1, -1, -1, false);
            Check(page == Page.Pause, "Focus pause");
            Act(256);
            for (int t = 0; t < 400 && !ShinjukuRounds.IsBattle(e.phase); t++)
                Simulate(ShinjukuSteps.Step, new ShinjukuInput(), 0);
            Act();
            Act('V');
            Check(firstPerson, "First person");
            Sample("firstperson");
            Act(86);
            Check(!firstPerson, "Third person");
            Act(-1, 0);
            Check(e.cdDismantle > 0, "Mouse fire");
            Act('P');
            Check(page == Page.Pause, "Pause shortcut");
            Act(-1, 0, 179, 528);
            Check(page == Page.Title, "Return via mouse");
            Act(-1, 0, 167, 409);
            Check(page == Page.Guide, "Guide via mouse");
            Act(256);
            Act(-1, 0, 173, 467);
            Check(page == Page.Settings, "Settings via mouse");
            Act(262);
            Check(opt.Assist, "Enable assist");
            Act(-1, 0, 465, 360);
            Check(opt.Bgm == 45, "Slider adjustment");
            Act(-1, 0, 655, 487);
            Check(page == Page.Keys, "Open key editor");
            Act(257);
            Act('S');
            Check(opt.Name(Key.Front) == "S" && opt.Name(Key.Back) == "W", "Swap keys on collision");
            Act(257);
            Act('W');
            Act(256);
            Act(256);
            Check(page == Page.Title, "Return to title");
            Act(257);
            Check(play && !progress.Practice && progress.SavedRound == 1 && e.assistMode, "Start campaign");
            Act(32);
            Check(e.phase == Phase.OpeningCharge, "Intro skip");
            Enter(6, false);
            Enter(12, true);
            Check(progress.SavedRound == 6, "Practice isolation");
            string folder = Path.GetDirectoryName(opt.FileName);
            var reloaded = new Options(folder);
            Check(reloaded.Progress.SavedRound == 6 && reloaded.Assist && reloaded.Bgm == 45, "Reload saved settings");
            Check(reloaded.Save(), "Write backup");
            File.WriteAllText(opt.FileName, "schema=1");
            Check(new Options(folder).Progress.SavedRound == 6, "Recover previous valid save after truncation");
            opt.Save();
            Switch(Page.Title);
            Act(257);
            Check(play && round == 6 && !progress.Practice, "Continue from save");
            Switch(Page.Title);
            Act('S');
            Act(257);
            Check(page == Page.Confirm, "Protect progress");
            Act(256);
            Check(page == Page.Title && progress.SavedRound == 6, "Cancel new run");
            Act(256);
            Check(page == Page.Exit, "Exit prompt");
            Act(256);
            Act('G');
            Act('D');
            Act(32);
            Act(265);
            Check(page == Page.Gallery && exhibit == 1 && poseMode == 1 && zoom > 0, "Inspect models");
            Act(256);
            Check(page == Page.Title, "Leave gallery");
            Entry.Log("PASS keyboard/mouse, chapter grid, first person, remap, pause/focus, save/recovery, confirmation");
        }
        public void Verify(string choice)
        {
            Entry.Log("QA " + choice);
#if VALIDATION
            if (choice.StartsWith("run", StringComparison.Ordinal))
            {
                VerifyRun(choice);
                return;
            }
            if (choice == "reel")
            {
                Reel();
                return;
            }
            if (choice == "models")
            {
                using (var writer = new ModelWriter(Path.Combine(Entry.UserPath, "costumes.bin")))
                {
                    for (int i = 0; i < Suit.All.Length; ++i)
                        Model((Role)i).Export(writer, stage);
                }
                Entry.Log("PASS model export");
                return;
            }
#endif
            menuTime = 2.4f;
            opt.Quality = 2;
            Sample("title");
            if (choice == "scene")
                return;
            if (choice == "layout" || choice == "all")
            {
                foreach (int width in new[] { 800, 1024, 1920, 1680 })
                {
                    int height = width == 1024 ? 768 : width == 1680 ? 720 : width * 9 / 16;
                    R.SetWindowSize(width, height);
                    Sample("title-" + width);
                    Check(R.GetScreenWidth() == width && R.GetScreenHeight() == height, "Window resize failed.");
                    Switch(Page.Guide);
                    Sample("guide-" + width);
                    Switch(Page.Title);
                    Enter(5, true);
                    for (int j = 0; j < 188; ++j)
                        Simulate(ShinjukuSteps.Step, new ShinjukuInput { dash = true }, 0);
                    Sample("arena-" + width);
                    Switch(Page.Title);
                }
                R.SetWindowSize(1280, 720);
                ui.Begin();
                Entry.Log("PASS 800x450 1024x768 1920x1080 1680x720");
                if (choice == "layout")
                    return;
            }
            if (choice == "gallery" || choice == "all")
            {
                Switch(Page.Gallery);
                for (int k = 0; k < Suit.All.Length; k++)
                {
                    exhibit = k;
                    poseMode = 0;
                    spin = -.48f;
                    zoom = k == 0 ? .79f : .02f;
                    if (k == 0 || k == 1 || k == 7 || k == 13 || choice == "gallery")
                        Sample("gallery" + k.ToString("00"));
                    else
                        Paint(null);
                }
                exhibit = 0;
                poseMode = 0;
                zoom = 0;
                Entry.Log("PASS drawing all " + Suit.All.Length + " costumes");
                if (choice == "gallery")
                    return;
                Switch(Page.Title);
            }
            if (choice == "controls")
            {
                VerifyInteraction();
                return;
            }
            Switch(Page.Chapters, 4);
            Sample("chapters");
            Switch(Page.Guide);
            Sample("guide");
            Switch(Page.Settings);
            Sample("settings");
            Switch(Page.Keys);
            Sample("bindings");
            Switch(Page.Title);
            int checkpoint = progress.SavedRound;
            for (int n = 1; n <= 12; n++)
            {
                Enter(n, true);
                yaw = 0;
                int ticks = 0;
                while (!ShinjukuRounds.IsBattle(e.phase) && ++ticks < 1600)
                {
                    if (n == 1 && ticks == 546)
                        Sample("dodge");
                    Simulate(ShinjukuSteps.Step, new ShinjukuInput { dash = e.phaseT > .77f || e.phase == Phase.OpeningDodge }, 0);
                }
                Check(ticks < 1600 && round == n, "Cannot enter " + n);
                int combat = 0;
                while (combat < 150 && play && !awaitingTrial)
                {
                    var frame = new ShinjukuInput
                    {
                        up = e.DistSukunaGojo() > 5,
                        tenShadows = n == 1 && combat == 3,
                        dismantle = combat > 30,
                        hwb = n == 12 && combat == 10,
                        domain = n == 6 && combat == 70
                    };
                    yaw = F.Atan(e.sukunaX - e.ActiveEnemyX(), e.sukunaZ - e.ActiveEnemyZ());
                    Simulate(ShinjukuSteps.Step, frame, yaw);
                    combat++;
                }
                Check(progress.SavedRound == checkpoint, "Practice rewrote save.");
                Sample("round" + n.ToString("00"));
                if (n == 3 || n == 11)
                {
                    int tries = 0;
                    while (play && !awaitingTrial && e.angelLadderWarnT <= 0 && tries++ < 900)
                    {
                        Simulate(ShinjukuSteps.Step, new ShinjukuInput { dash = true }, yaw);
                    }
                    if (awaitingTrial || e.angelLadderWarnT > 0)
                        Sample(n == 3 ? "trial" : "pillar");
                }
                if (n == 1)
                {
                    Switch(Page.Pause);
                    float at = e.realT;
                    Sample("pause");
                    Check(at == e.realT, "Pause advanced the clock");
                    Restart();
                    Check(e.phase == Phase.IntroBlack && round == 1, "Wrong restart phase");
                }
            }
            Enter(5, true);
            for (int i = 0; i < 3800 && play; i++)
                Simulate(ShinjukuSteps.Step, new ShinjukuInput(), 0);
            Check(e.phase == Phase.Defeat && page == Page.Result, "Defeat screen not reached");
            Sample("defeat");
            Restart();
            Check(round == 5 && e.phase == Phase.MakiAmbush, "Restart lost current round");
            if (choice == "all" || choice == "bench")
            {
                Enter(4, true);
                for (int i = 0; i < 390; i++)
                    Simulate(ShinjukuSteps.Step, new ShinjukuInput(), 0);
                opt.Quality = 1;
                for (int i = 0; i < 18; i++)
                    Paint(null);
                var watch = Stopwatch.StartNew();
                for (int i = 0; i < 240; i++)
                {
                    ui.Begin();
                    sound.Update(1f / 60, true, false, opt);
                    Simulate(ShinjukuSteps.Step, new ShinjukuInput { dismantle = true, up = i < 60, dash = i == 60 }, 0);
                    Paint(null);
                }
                watch.Stop();
                Entry.Log("Drawn 240 frames at quality 1, ms=" + watch.ElapsedMilliseconds + " fps=" +
                    (240000.0 / watch.Elapsed.TotalMilliseconds).ToString("F1"));
            }
            Entry.Log("PASS menus + 12 practice entries + pause + defeat + retry");
            VerifyInteraction();
        }
    }
}
