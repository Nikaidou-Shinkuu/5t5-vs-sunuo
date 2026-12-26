using System;
using System.Collections.Generic;
using System.IO;
using WarGod.Core;
using Phase = WarGod.Core.ShinjukuPhase;

namespace Night
{
    enum Page
    {
        Title, Gallery, Chapters, Confirm, Settings, Keys, Guide, Fight, Pause, Result, Exit
    }

    sealed partial class Game : IDisposable
    {
        readonly Options opt;
        readonly Mixer sound;
        readonly Ink ui;
        readonly Stage stage;
        readonly ShinjukuEngine e = new ShinjukuEngine();
        readonly ShinjukuInput input = new ShinjukuInput();
        readonly ShinjukuSteps clock = new ShinjukuSteps();
        readonly Dictionary<Role, Fighter> models = new Dictionary<Role, Fighter>();
        readonly Effects fx = new Effects();
        readonly List<ShinjukuEvent> events = new List<ShinjukuEvent>(24);
        ShinjukuProgress progress
        {
            get
            {
                return opt.Progress;
            }
        }
        int round
        {
            get
            {
                return progress.Round;
            }
        }
        Page page = Page.Title, back = Page.Title;
        int selected, rebinding = -1;
        float time, menuTime, yaw, pitch, chapterTime, heroStride, toastTime, holdTimer;
        bool locked, firstPerson, ignoreFrame, exit, mouseMode;
        string toast = "";
        float lastMouseX, lastMouseY;
        V player
        {
            get
            {
                return new V(-e.sukunaX, e.sukunaY, e.sukunaZ);
            }
        }
        V target
        {
            get
            {
                return new V(-e.ActiveEnemyX(), round == 11 && e.r11LockTarget == 0 ? e.angelY : 0, e.ActiveEnemyZ());
            }
        }
        bool awaitingTrial
        {
            get
            {
                return e.phase == Phase.DeadlySentencing && e.trialChoice < 0;
            }
        }
        bool play
        {
            get
            {
                return page == Page.Fight;
            }
        }
        bool menu
        {
            get
            {
                return page == Page.Title || page == Page.Gallery || page == Page.Exit || page == Page.Confirm ||
            ((page == Page.Guide || page == Page.Settings || page == Page.Keys || page == Page.Chapters) && back == Page.Title);
            }
        }

        public Game()
        {
            string folder = Entry.Headless ? Path.Combine(Entry.UserPath, "sandbox-" + Guid.NewGuid().ToString("N")) : Entry.UserPath;
            Directory.CreateDirectory(folder);
            opt = new Options(folder);
            ui = new Ink();
            sound = new Mixer();
            stage = new Stage(e);
            Model(Role.Ronin);
            if (opt.Full && !Entry.Headless)
                R.ToggleBorderlessWindowed();
            Entry.Log("Menu ready.");
        }
        Fighter Model(Role id)
        {
            Fighter model;
            if (!models.TryGetValue(id, out model))
                models.Add(id, model = new Fighter(id));
            return model;
        }
        void Pointer(bool capture)
        {
            if (locked == capture)
                return;
            if (!Entry.Headless)
            {
                if (capture)
                    R.DisableCursor();
                else
                    R.EnableCursor();
            }
            locked = capture;
            lastMouseX = ui.mx;
            lastMouseY = ui.my;
            ignoreFrame = true;
        }
        void Switch(Page next, int item = 0)
        {
            page = next;
            selected = item;
            rebinding = -1;
            mouseMode = false;
            ignoreFrame = true;
            if (next == Page.Title)
                back = Page.Title;
            if (next != Page.Fight)
                Pointer(false);
            if (next == Page.Pause || next == Page.Result || next == Page.Title)
                clock.Clear();
        }
        void Enter(int n, bool practice)
        {
            e.assistMode = opt.Assist;
            ShinjukuRounds.Start(e, n);
            if (progress.Begin(n, practice))
                opt.Save();
            yaw = 0;
            pitch = 0;
            firstPerson = false;
            heroStride = 0;
            chapterTime = 0;
            toastTime = 0;
            holdTimer = 0;
            clock.Clear();
            fx.Clear();
            ClearMotion();
            Switch(Page.Fight);
            back = Page.Pause;
            UpdateActors(0);
            Entry.Log("Start chapter " + n + " practice=" + practice + " assist=" + e.assistMode);
        }
        void Restart()
        {
            Enter(round, progress.Practice);
        }
        void Return()
        {
            if (page == Page.Settings || page == Page.Keys)
                opt.Save();
            switch (page)
            {
                case Page.Title:
                    Switch(Page.Exit);
                    break;
                case Page.Exit:
                case Page.Confirm:
                    Switch(Page.Title);
                    break;
                case Page.Pause:
                    Switch(Page.Fight);
                    break;
                case Page.Result:
                    Switch(Page.Title);
                    break;
                case Page.Keys:
                    Switch(Page.Settings, 8);
                    break;
                case Page.Fight:
                    Switch(Page.Pause);
                    break;
                default:
                    Switch(back);
                    break;
            }
        }
        void Expand()
        {
            opt.Full = !opt.Full;
            if (!Entry.Headless)
                R.ToggleBorderlessWindowed();
            opt.Save();
        }
        static bool Press(int key)
        {
            return Controls.Press(key);
        }
        static bool Down(int key)
        {
            return Controls.Down(key);
        }
        bool click
        {
            get
            {
                return !ignoreFrame && Controls.Click(0);
            }
        }
        bool ok
        {
            get
            {
                return !ignoreFrame && (Press(257) || Press(335) || Press(32));
            }
        }
        static bool CanFastForward(Phase phase)
        {
            switch (phase)
            {
                case Phase.WorldSlash:
                case Phase.KashimoIntro:
                case Phase.HeianTransform:
                case Phase.KashimoWaffleFinisher:
                case Phase.YujiHigurumaIntro:
                case Phase.YutaYujiIntro:
                case Phase.YutaWorldSlashFinisher:
                case Phase.MakiBlackFlashFinisher:
                case Phase.KusakabeIntro:
                case Phase.KusakabeXSlashFinisher:
                case Phase.MiguelLarueIntro:
                case Phase.YujiReturnBlackFlash:
                case Phase.FugaFurnaceClimax:
                case Phase.TodoYujiIntro:
                case Phase.YujoTeaserOutro:
                case Phase.YujoPurpleClimax:
                case Phase.YujoCollapseOutro:
                case Phase.AngelIntro:
                case Phase.AngelClimbFinisher:
                case Phase.NobaraResonanceCutscene:
                case Phase.CanonEndingOutro:
                case Phase.IfEndingOutro:
                case Phase.GojoLanding:
                    return true;
                default:
                    return false;
            }
        }
        void ReadFight(float dt)
        {
            if (!Controls.Focused || Press(256) || Press('P'))
            {
                Switch(Page.Pause);
                return;
            }
            if (awaitingTrial)
            {
                if (Press('1') || Press(321))
                    e.SubmitTrialChoice(0);
                if (Press('2') || Press(322))
                    e.SubmitTrialChoice(1);
                if (Press('3') || Press(323))
                    e.SubmitTrialChoice(2);
            }
            bool live = ShinjukuRounds.IsBattle(e.phase);
            Pointer(live && !e.worldSlashUnlocked);
            if (live && opt.Press(Key.Camera))
            {
                firstPerson = !firstPerson;
                pitch = 0;
            }
            if (live && locked && !ignoreFrame)
            {
                Vec delta = Entry.Headless ? new Vec() : R.GetMouseDelta();
                float sens = .000024f * opt.Sensitivity;
                if (!e.lockOn)
                    yaw += delta.x * sens;
                pitch = F.Clamp(pitch - delta.y * sens * (opt.InvertY ? -1 : 1), -.46f, .51f);
            }
            if (live && e.lockOn)
            {
                float to = F.Atan(e.sukunaX - e.ActiveEnemyX(), e.sukunaZ - e.ActiveEnemyZ());
                yaw += GameMath.AngleDiff(yaw, to) * F.Damp(dt, 18);
            }
            input.fpsMode = firstPerson;
            input.left = opt.Down(Key.Left) || Down(263);
            input.right = opt.Down(Key.Right) || Down(262);
            input.up = opt.Down(Key.Front) || Down(265);
            input.down = opt.Down(Key.Back) || Down(264);
            input.dash = opt.Down(Key.Dodge);
            input.dismantle = opt.Down(Key.Shoot) || (live && !ignoreFrame && locked && Controls.Held(0));
            input.cleave = opt.Press(Key.Strike) || (live && !ignoreFrame && locked && Controls.Click(1));
            input.fuga = opt.Press(Key.Fire);
            input.domain = opt.Press(Key.Field);
            input.tenShadows = opt.Press(Key.Summon);
            input.rct = opt.Press(Key.Recover);
            input.worldSlashZ = opt.Press(Key.Slash);
            input.hwb = opt.Press(Key.Shield);
            input.worldSlash = Press(32) || opt.Press(Key.Finish) || e.worldSlashUnlocked && click && ui.Over(449, 474, 382, 52);
            input.lockOn = opt.Press(Key.Lock);
            input.skipCutscene = Press(32);
            bool fast = CanFastForward(e.phase) && Down(32);
            holdTimer = fast ? holdTimer + dt : 0;
            Simulate(dt * (holdTimer > .14f ? 4 : 1), input, yaw);
        }
        void Simulate(float dt, ShinjukuInput frame, float angle)
        {
            clock.Queue(dt, frame);
            while (clock.Tick(e, frame, angle))
            {
                int previous = round;
                if (progress.Observe(e))
                    opt.Save();
                chapterTime += ShinjukuSteps.Step;
                if (previous != round)
                {
                    chapterTime = 0;
                    ClearMotion();
                    fx.Clear();
                    toastTime = 0;
                    Entry.Log("Reached chapter " + round);
                }
                if (e.phase == Phase.GojoLanding)
                    yaw = 0;
                fx.Advance(ShinjukuSteps.Step);
                toastTime = Math.Max(0, toastTime - ShinjukuSteps.Step);
                e.DrainEvents(events);
                foreach (ShinjukuEvent ev in events)
                    Event(ev);
                heroStride += ShinjukuSteps.Step * GameMath.Hypot(e.sukunaVx, e.sukunaVz) * 1.85f;
                if (e.phase == Phase.Defeat || e.phase == Phase.Victory)
                {
                    Switch(Page.Result);
                    break;
                }
            }
            UpdateActors(dt);
        }
        void Event(ShinjukuEvent ev)
        {
            if (ev.type == "sfx")
            {
                sound.Play(ev.text, ev.value > 0 ? ev.value : 1);
                return;
            }
            fx.Add(ev);
            switch (ev.type)
            {
                case "opening_dodged":
                    Toast("完美闪避");
                    break;
                case "opening_hit":
                    Toast("闪避失败   /   生命减半");
                    break;
                case "adapt_complete":
                    Toast("适应完成   /   护盾解除");
                    break;
                case "domain_clash_win":
                    Toast("领域对抗成功");
                    break;
                case "black_flash":
                    Toast("暴击");
                    break;
                case "todo_swap":
                    Toast("目标换位");
                    break;
                case "angel_climb_strike":
                    Toast("攀梯成功   /   目标破防");
                    break;
                case "feedback":
                    if (string.IsNullOrEmpty(ev.text) || e.shrineActive && ev.text.Contains("结印"))
                        break;
                    if (ev.text.Contains("咒力不足"))
                        Toast("能量不足");
                    else if (ev.text.Contains("冷却"))
                        Toast("技能冷却中");
                    else if (ev.text.Contains("结印"))
                        Toast("结印中，部分招式不可用");
                    else if (ev.text.Contains("原身"))
                        Toast("变身后解锁");
                    else if (ev.text.Contains("没收"))
                        Toast("技能被暂时封锁");
                    else if (ev.text.Contains("锁定"))
                        Toast(e.lockOn ? "已锁定" : "自由瞄准");
                    else if (ev.text.Contains("距离"))
                        Toast("靠近目标后再使用");
                    break;
            }
        }
        void Toast(string line)
        {
            toast = line;
            toastTime = 1.4f;
        }
        public void Run()
        {
            while (!exit && !R.WindowShouldClose())
            {
                float dt = F.Clamp(R.GetFrameTime(), .0001f, .1f);
                Frame(dt);
            }
            opt.Save();
        }
        void Frame(float dt)
        {
            ui.Begin();
            time += dt;
            ignoreFrame = false;
            if (menu)
                menuTime += dt;
            if (Press(300))
                Expand();
            if (play)
                ReadFight(dt);
            else if (rebinding < 0 && (Press(256) || page == Page.Pause && Press('P')))
                Return();
            sound.Update(dt, !menu && page != Page.Result, !Controls.Focused || page == Page.Pause, opt);
            Paint(null);
        }
        void Paint(string file)
        {
            R.BeginDrawing();
            R.ClearBackground(0x070a11);
            if (page == Page.Gallery)
                DrawGalleryActor();
            else if (menu)
                DrawTitleScene();
            else
                DrawArena();
            if (play)
                BattleHud();
            else
                Interfaces();
            if (opt.ShowFps)
                ui.Text(1260, 702, R.GetFPS() + " FPS", 12, 0xe4eff7, 2);
            if (opt.SaveError)
                ui.Text(640, 684, "存档写入失败，当前进度仅保存在内存中", 16, 0xff7659, 1);
            if (file != null)
            {
                R.rlDrawRenderBatchActive();
                Entry.Capture(Path.Combine(Entry.UserPath, file + ".png"));
            }
#if VALIDATION
            if (recording != null)
                RecordFrame();
#endif
            R.EndDrawing();
        }
        public void Dispose()
        {
            foreach (var model in models.Values)
                model.Dispose();
            stage.Dispose();
            sound.Dispose();
            ui.Dispose();
        }
    }
}
