#if VALIDATION
using System;
using System.IO;
using System.Diagnostics;
using System.Runtime.InteropServices;
using WarGod.Core;
using Phase = WarGod.Core.ShinjukuPhase;

namespace Night
{
    sealed partial class Game
    {
        void VerifyRun(string choice)
        {
            bool easy = choice.Contains("easy"), wait = choice.Contains("wait");
            int step = choice.Contains("fast") ? 60 : 2;
            opt.Assist = easy;
            Enter(1, false);
            int steps = 0, draws = 0;
            var timer = Stopwatch.StartNew();
            while (play && steps < 72000)
            {
                var moves = ShinjukuCampaignTest.Input(e, wait);
                float targetAngle = F.Atan(e.sukunaX - e.ActiveEnemyX(), e.sukunaZ - e.ActiveEnemyZ());
                Simulate(ShinjukuSteps.Step, moves, targetAngle);
                yaw += GameMath.AngleDiff(yaw, targetAngle) * .28f;
                steps++;
                if (steps % step == 0)
                {
                    sound.Update(step * ShinjukuSteps.Step, true, false, opt);
                    ui.Begin();
                    Paint(null);
                    draws++;
                }
            }
            timer.Stop();
            Sample("end-" + choice);
            Entry.Log("Run " + choice + " result=" + e.phase + " ending=" + e.finaleEndingKind + " ticks=" + steps +
                " frames=" + draws + " wallMs=" + timer.ElapsedMilliseconds);
            Check(e.phase == Phase.Victory && e.finaleEndingKind == (wait ? 1 : 2) && round == 12, "Full client did not reach expected ending.");
            var next = new Options(Path.GetDirectoryName(opt.FileName));
            Check(next.Progress.SavedRound == 12 && next.Progress.Endings == e.finaleEndingKind, "Ending not persisted.");
            Entry.Log("PASS full client " + choice);
        }

        FileStream recording;
        byte[] rgba;
        int recorded;
        void RecordFrame()
        {
            R.rlDrawRenderBatchActive();
            int w = R.GetRenderWidth(), h = R.GetRenderHeight();
            Check(w == 1280 && h == 720, "Expected 720p capture");
            if (rgba == null)
                rgba = new byte[w * h * 4];
            IntPtr ptr = R.rlReadScreenPixels(w, h);
            try
            {
                Marshal.Copy(ptr, rgba, 0, rgba.Length);
                recording.Write(rgba, 0, rgba.Length);
            }
            finally { R.MemFree(ptr); }
            recorded++;
        }
        void FilmFrame()
        {
            ui.Begin();
            time += 1f / 30;
            menuTime += 1f / 30;
            sound.Update(1f / 30, !menu, false, opt);
            Paint(null);
        }
        void FilmBattle(int n, int length, int preroll = 0, bool fps = false)
        {
            sound.at = -1;
            Enter(n, true);
            firstPerson = fps;
            int wait = 0;
            if (n != 0 && preroll < 0)
            {
                while (e.phase != Phase.OpeningCharge && wait++ < 680)
                    Simulate(ShinjukuSteps.Step, new ShinjukuInput(), 0);
            }
            else
            {
                while (!ShinjukuRounds.IsBattle(e.phase) && wait++ < 1600)
                    Simulate(ShinjukuSteps.Step, new ShinjukuInput { dash = e.phaseT > .8f, skipCutscene = true }, 0);
            }
            Entry.Log("Reel " + recorded + " chapter=" + n + " " + e.phase);
            int first = -Math.Max(0, preroll);
            for (int tick = first; tick < length * 2; tick++)
            {
                if (tick >= 0)
                    sound.at = recorded * 1470 + (tick % 2) * 735;
                float d = e.DistSukunaGojo();
                ShinjukuInput a = new ShinjukuInput();
                if (preroll < 0)
                {
                    a.dash = e.phase == Phase.OpeningDodge && e.phaseT > .44f;
                }
                else
                {
                    a.fpsMode = fps;
                    a.dismantle = tick >= 10;
                    a.up = d > (n == 1 ? 4.3f : 3.1f);
                    a.cleave = d < 4.18f && tick % 37 == 0;
                    a.left = (tick > 46 && tick < 119) && d < 6;
                    if (n == 1)
                    {
                        a.tenShadows = tick == 12;
                        a.up = false;
                        a.dash = tick == 127;
                    }
                    if (n == 4)
                    {
                        a.fuga = tick == 18;
                        a.dash = tick == 36;
                    }
                    if (n == 6)
                    {
                        a.domain = tick == 51;
                        a.up = d > 6;
                        a.left = tick > 51;
                    }
                    if (n == 9)
                    {
                        a.dash = tick == 48;
                        a.left = false;
                    }
                    if (n == 11)
                    {
                        a.left = false;
                        a.up = false;
                        a.dash = e.angelLadderWarnT > 0 && e.angelLadderWarnT <= .51f;
                        a.dismantle = tick > 66;
                    }
                    if (n == 12)
                    {
                        a.hwb = tick == 42;
                        a.dash = tick == 106;
                    }
                }
                float aim = F.Atan(e.sukunaX - e.ActiveEnemyX(), e.sukunaZ - e.ActiveEnemyZ());
                yaw += GameMath.AngleDiff(yaw, aim) * .175f;
                Simulate(ShinjukuSteps.Step, a, yaw);
                if (tick >= 0 && tick % 2 == 1)
                    FilmFrame();
            }
        }
        void Reel()
        {
            opt.Quality = 2;
            sound.timeline = new float[44100 * 45];
            menuTime = 2.31f;
            using (recording = File.Create(Path.Combine(Entry.UserPath, "preview.rgba")))
            {
                for (int i = 0; i < 78; i++)
                    FilmFrame();
                Switch(Page.Gallery);
                exhibit = 13;
                zoom = .12f;
                for (int i = 0; i < 59; i++)
                {
                    spin = -.85f + i * .022f;
                    FilmFrame();
                }
                FilmBattle(1, 64, -1);
                FilmBattle(1, 109);
                FilmBattle(4, 108);
                FilmBattle(6, 90, 45, true);
                FilmBattle(9, 102, 24);
                FilmBattle(11, 140, 180);
                FilmBattle(12, 106);
                Switch(Page.Title);
                for (int i = 0; i < 54; ++i)
                    FilmFrame();
            }
            recording = null;
            sound.WriteEffects(Path.Combine(Entry.UserPath, "preview.s16"), recorded);
            sound.at = -1;
            Entry.Log("Recorded " + recorded + " frames at 30fps.");
        }
    }
}
#endif
