using System;
using WarGod.Core;
using Phase = WarGod.Core.ShinjukuPhase;

namespace Night
{
    sealed partial class Game
    {
        const int Cream = 0xfff2db, Sun = 0xffbd78, Hot = 0xe33a30, Muted = 0xb7b7c5, Panel = 0x111520, Aqua = 0x78dfeb;
        static readonly string[] Rounds ={"霜卫","雷骑","赤拳与执衡","双锋与赤拳","绯刃","守门人",
            "战鼓与缚灵","赤拳与血铸","赤拳与铁掌","蚀月","司光与援军","风雪尽头"};
        static readonly string[] Themes = { "冰障", "电荷", "裁决", "结界", "奇袭", "拦截", "牵引", "血盾", "换位", "对抗", "攀升", "终局" };
        static readonly string[] Tips ={
            "开场用 {D} 闪避，按 {C} 召唤伙伴破解护盾。留满能量，用 {Q} 对抗领域。",
            "横向闪过雷球，避免电荷叠满。变身后，按 {Z} 蓄力斩击。",
            "按 {T} 切换目标，审判时按 1、2、3 应答，留意直线突刺。",
            "结界内按 {X} 结印。被抓住后，按 {D} 立即挣脱。",
            "预警时按 {D} 躲开突袭。敌人会弹开远程攻击，近身后用右键。",
            "避开拦截范围，在敌人断刀时用右键和 {Z} 追击。",
            "按 {T} 转向缚灵，优先打断牵引。脱离控制后再蓄力。",
            "横移躲开光束和血爆，护盾消失后集中火力攻击赤拳。",
            "看清换位后再出手。有些预警是佯攻，保留闪避应对突袭。",
            "预留满能量对抗领域，在护盾熔断时攻击。撑过复制时限也能过关。",
            "走入金色光柱，倒计时不足 0.65 秒时按 {D} 或右键击落司光。",
            "用 {X} 抵御持续伤害。离开影潭，结印破碎后闪避最后的重拳。"
        };
        string Tip(int n)
        {
            return Tips[n - 1].Replace("{D}", opt.Name(Key.Dodge)).Replace("{C}", opt.Name(Key.Summon))
                .Replace("{Q}", opt.Name(Key.Field)).Replace("{Z}", opt.Name(Key.Slash))
                .Replace("{X}", opt.Name(Key.Shield)).Replace("{T}", opt.Name(Key.Lock));
        }
        static readonly string[] MainLabels = { "开始十二连战", "选择关卡", "操作指南", "游戏设置", "退出游戏" };
        static readonly string[] PauseLabels = { "继续战斗", "重试本战", "操作指南", "游戏设置", "切换练习关卡", "返回标题" };
        static readonly string[] SettingNames = { "游戏难度", "渲染精度", "画面模式", "减弱震动和闪光", "镜头灵敏度", "音乐音量", "效果音量", "总音量", "键盘设置", "反转垂直视角", "显示帧率" };
        const float L = 122;
        int Nav(int n, int cols = 1)
        {
            int old = selected;
            if (ignoreFrame)
                return old;
            if (Math.Abs(ui.mx - lastMouseX) + Math.Abs(ui.my - lastMouseY) > .2f || click)
                mouseMode = true;
            lastMouseX = ui.mx;
            lastMouseY = ui.my;
            int step = 0;
            if (Press(265) || Press('W'))
                step = -cols;
            if (Press(264) || Press('S'))
                step = cols;
            if (cols > 1)
            {
                if (Press(263) || Press('A'))
                    step = -1;
                if (Press(262) || Press('D'))
                    step = 1;
            }
            if (step != 0)
            {
                mouseMode = false;
                selected = (selected + step + n) % n;
                if (old != selected)
                    sound.Play("select", .87f + selected * .016f);
            }
            return selected;
        }
        bool Item(int id, float x, float y, float w, float h)
        {
            bool over = ui.Over(x, y, w, h);
            if (!ignoreFrame && mouseMode && over && selected != id)
            {
                selected = id;
                sound.Play("select", .9f + id * .012f);
            }
            if (selected == id && (ok || click && over))
            {
                sound.Play("accept");
                return true;
            }
            return false;
        }
        bool Row(int id, float x, float cy, float w, float h, string title, float size = 20)
        {
            bool chosen = Item(id, x, cy - h * .5f, w, h);
            bool active = id == selected;
            if (active)
            {
                ui.SlashBox(x - 10, cy - h * .5f, w + 10, h, 10, new Col(0xc92726, 236));
                ui.SlashBox(x - 10, cy - h * .5f, 14, h, 6, Sun);
                ui.Line(x + w - 34, cy - 6, x + w - 27, cy, 2, Cream);
                ui.Line(x + w - 27, cy, x + w - 34, cy + 6, 2, Cream);
            }
            else
            {
                ui.Fade(x, cy - h * .5f, w, h, new Col(0x10111d, 157), new Col(0x10111d, 4));
                ui.Diamond(x + 17, cy, 3, new Col(0xdbc4ad, 150));
            }
            ui.Text(x + (active ? 37 : 32), cy - 1, title, size, active ? 0xffffff : 0xe0dce1, 0, 2);
            return chosen;
        }
        void Seal(float x, float y, float r, int color)
        {
            ui.Arc(x, y, r, r * .07f, -84, 221, color);
            ui.Arc(x, y, r * .83f, r * .055f, 103, 322, color);
            ui.Line(x - r * .78f, y + r * .94f, x + r * .78f, y - r * .94f, r * .09f, color);
            ui.Diamond(x, y, r * .4f, color);
            ui.Diamond(x, y, r * .205f, 0x231521);
        }
        void TitleMenu()
        {
            ui.Fade(-ui.ox / ui.scale, -ui.oy / ui.scale, ui.ox / ui.scale + 856, ui.height / ui.scale, new Col(0x080a13, 254), new Col(0x080913, 0));
            ui.Fade(-ui.ox / ui.scale, 568, ui.width / ui.scale, 152 + ui.oy / ui.scale, new Col(0x080a13, 0), new Col(0x080912, 174), true);
            Seal(94, 59, 15, Sun);
            ui.Text(124, 58, "12.24   /   NIGHTFALL", 13, Sun, 0, 2.4f);
            ui.Text(73, 154, "新宿决战", 106, Cream, 0, -3, true);
            ui.Rect(81, 225, 55, 2, Hot);
            ui.Text(153, 224, "SHINJUKU   SHOWDOWN", 13, Sun, 0, 3.5f);
            if (GalleryButton(1060, 39, 154, "角色图鉴    G") || Press('G'))
            {
                Switch(Page.Gallery);
                return;
            }
            int save = progress.SavedRound;
            int count = save > 0 ? 6 : 5;
            Nav(count);
            for (int i = 0; i < count; i++)
            {
                int action = i - (save > 0 ? 1 : 0);
                string label = action < 0 ? "继续连战    /    " + save.ToString("00") : MainLabels[action];
                if (action == 0 && save > 0)
                    label = "重新开始";
                if (Row(i, 82, 301 + i * 54, 311, 45, label, 20))
                {
                    if (action == -1)
                        Enter(save, false);
                    if (action == 0)
                    {
                        if (save > 1)
                            Switch(Page.Confirm);
                        else
                            Enter(1, false);
                    }
                    if (action == 1)
                        Switch(Page.Chapters);
                    if (action == 2)
                        Switch(Page.Guide);
                    if (action == 3)
                        Switch(Page.Settings);
                    if (action == 4)
                        Switch(Page.Exit);
                    return;
                }
            }
            if (save != 0)
            {
                int n = progress.Endings;
                ui.Text(86, 627, "第 " + save + " 战   " + Rounds[save - 1] + "      /      结局 " + ((n & 1) + (n >> 1)) + " / 2", 14, Sun);
            }
            else
                ui.Text(86, 612, "每战开始时自动保存进度", 14, Muted, 0, 1);
            ui.Text(84, 675, "W / S  选择      Enter  确认      F11  全屏", 14, 0xdad6d8);
            ui.Text(1238, 677, "v1.1.0", 12, Muted, 2, 1.5f);
        }
        void Header(string name, string english, string hint)
        {
            ui.Veil(new Col(0x080a13, 228));
            Seal(91, 71, 17, Sun);
            ui.Text(L, 69, name, 31, Cream, 0, 3);
            ui.Text(1202, 69, english, 14, Sun, 2, 3);
            ui.Rect(78, 110, 1124, 1, new Col(0xf8d5a6, 93));
            ui.Rect(78, 108, 116, 3, Hot);
            ui.Text(78, 660, hint, 15, Muted);
            bool over = ui.Over(1038, 632, 166, 50);
            ui.SlashBox(1040, 634, 162, 48, 9, over ? Hot : 0x303541);
            ui.Text(1120, 656, "Esc    返回", 16, Cream, 1);
            if (over && click)
                Return();
        }
        void Chapters()
        {
            Header("关卡练习", "CHAPTER SELECT", "方向键选择关卡    /    Enter 开始练习    /    练习不覆盖连战存档");
            if (page != Page.Chapters)
                return;
            Nav(12, 4);
            for (int i = 0; i < 12; i++)
            {
                float x = 79 + i % 4 * 284, y = 142 + (i / 4) * 120;
                bool enter = Item(i, x, y, 270, 106), active = i == selected;
                ui.Rect(x, y, 270, 106, new Col(active ? 0xa82923 : 0x1c2230, 237));
                ui.Rect(x, y, 4, 106, active ? Sun : 0x49505f);
                ui.Text(x + 21, y + 27, (i + 1).ToString("00"), 16, active ? Cream : Sun, 0, 2);
                ui.Text(x + 247, y + 27, Themes[i], 14, active ? Cream : Muted, 2, 2);
                ui.Text(x + 21, y + 70, Rounds[i], 23, Cream, 0, 1);
                if (active)
                    ui.Diamond(x + 236, y + 71, 6, Sun);
                if (enter)
                {
                    Enter(i + 1, true);
                    return;
                }
            }
            ui.Text(81, 537, "作战提示", 16, Sun, 0, 2);
            ui.Fit(81, 579, Tip(selected + 1), 21, 1112, Cream);
        }
        void Guide()
        {
            Header("操作指南", "FIELD MANUAL", "锁定状态下镜头自动跟随。解除锁定后，移动鼠标控制方向。");
            if (page != Page.Guide)
                return;
            string[] labels = { "移动", "闪避", "远程斩击", "近身重击", "火矢", "展开领域", "召唤伙伴", "治疗", "蓄力斩", "结印", "切换锁定", "切换视角", "终结技", "跳过或加速过场", "暂停", "选择答复" };
            string[] keys ={opt.Name(Key.Front)+opt.Name(Key.Left)+opt.Name(Key.Back)+opt.Name(Key.Right),opt.Name(Key.Dodge),
                "左键 / "+opt.Name(Key.Shoot),"右键 / "+opt.Name(Key.Strike),opt.Name(Key.Fire),opt.Name(Key.Field),opt.Name(Key.Summon),opt.Name(Key.Recover),
                opt.Name(Key.Slash),opt.Name(Key.Shield),opt.Name(Key.Lock),opt.Name(Key.Camera),opt.Name(Key.Finish)+" / 空格","空格","Esc / P","1 / 2 / 3"};
            string[] notes ={"也可用方向键","配合方向键移动","可按住连发，能量 +25","距离 4.2 米内，能量 +25","消耗 100 能量","需满 1000 能量，持续消耗","首战适应敌方护盾","消耗 300 能量",
                "变身后可用，消耗 200","在第 4、10、12 战防御","多人战切换目标","第一 / 第三人称","首战倒计时结束后发动","出现加速提示时长按","切出窗口自动暂停","第 3 战审判时选用"};
            for (int i = 0; i < 16; i++)
            {
                float x = 78 + (i / 8) * 578, y = 151 + i % 8 * 57;
                ui.SlashBox(x, y - 17, 105, 35, 5, 0x313646);
                ui.Fit(x + 52, y - 1, keys[i], 16, 98, Cream, 1);
                ui.Fit(x + 124, y - 1, labels[i], 17, 152, Sun);
                ui.Fit(x + 287, y - 1, notes[i], 15, 251, 0xd0d3dd);
                ui.Rect(x, y + 28, 542, 1, new Col(0xd8dfea, 34));
            }
        }
        void Setting(int id, int step)
        {
            switch (id)
            {
                case 0:
                    opt.Assist = !opt.Assist;
                    e.assistMode = opt.Assist;
                    break;
                case 1:
                    opt.Quality = (opt.Quality + step + 3) % 3;
                    break;
                case 2:
                    Expand();
                    break;
                case 3:
                    opt.Quiet = !opt.Quiet;
                    break;
                case 4:
                    opt.Sensitivity = Math.Max(25, Math.Min(250, opt.Sensitivity + step * 5));
                    break;
                case 5:
                    opt.Bgm = Math.Max(0, Math.Min(100, opt.Bgm + step * 5));
                    break;
                case 6:
                    opt.Sfx = Math.Max(0, Math.Min(100, opt.Sfx + step * 5));
                    break;
                case 7:
                    opt.Master = Math.Max(0, Math.Min(100, opt.Master + step * 5));
                    break;
                case 8:
                    Switch(Page.Keys);
                    break;
                case 9:
                    opt.InvertY = !opt.InvertY;
                    break;
                case 10:
                    opt.ShowFps = !opt.ShowFps;
                    break;
            }
        }
        string Value(int i)
        {
            switch (i)
            {
                case 0:
                    return opt.Assist ? "辅助" : "标准";
                case 1:
                    return opt.Quality == 0 ? "节能" : opt.Quality == 1 ? "标准" : "精细";
                case 2:
                    return opt.Full ? "无边框全屏" : "窗口";
                case 3:
                    return opt.Quiet ? "开启" : "关闭";
                case 4:
                    return opt.Sensitivity + "%";
                case 5:
                    return opt.Bgm + "%";
                case 6:
                    return opt.Sfx + "%";
                case 7:
                    return opt.Master + "%";
                case 8:
                    return "修改按键";
                case 9:
                    return opt.InvertY ? "开启" : "关闭";
                default:
                    return opt.ShowFps ? "开启" : "关闭";
            }
        }
        void Settings()
        {
            Header("游戏设置", "OPTIONS", "上下选择    /    左右调整    /    可拖动进度条    /    返回时保存");
            if (page != Page.Settings)
                return;
            Nav(SettingNames.Length);
            for (int i = 0; i < SettingNames.Length; i++)
            {
                float y = 150 + 42 * i;
                bool choose = Item(i, 78, y - 18, 746, 38), active = selected == i;
                if (active)
                    ui.SlashBox(78, y - 18, 746, 38, 6, 0x852724);
                else
                    ui.Rect(85, y + 20, 732, 1, new Col(0xdfddee, 37));
                ui.Text(106, y - 1, SettingNames[i], 17, Cream);
                bool slider = i >= 4 && i <= 7;
                if (slider)
                {
                    int v = i == 4 ? opt.Sensitivity : i == 5 ? opt.Bgm : i == 6 ? opt.Sfx : opt.Master;
                    float ratio = i == 4 ? (v - 25) / 225f : v / 100f;
                    ui.Rect(347, y - 2, 261, 4, 0x424454);
                    ui.Rect(347, y - 2, 261 * ratio, 4, Sun);
                    ui.Diamond(347 + 261 * ratio, y, 7, Cream);
                    if (ui.Over(337, y - 18, 283, 36) && Controls.Held(0))
                    {
                        float u = F.Sat((ui.mx - 347) / 261f);
                        int target = i == 4 ? 25 + (int)Math.Round(u * 45) * 5 : (int)Math.Round(u * 20) * 5;
                        Setting(i, (target - v) / 5);
                        choose = false;
                    }
                }
                if (i != 8)
                {
                    ui.Text(645, y - 1, "<", 18, active ? Sun : Muted, 1);
                    ui.Text(788, y - 1, ">", 18, active ? Sun : Muted, 1);
                }
                ui.Text(717, y - 1, Value(i), 16, active ? Cream : Sun, 1);
                if (active && !ignoreFrame)
                {
                    int step = (Press(263) || Press('A')) ? -1 : (Press(262) || Press('D')) ? 1 : 0;
                    if (choose)
                        step = click && ui.mx < 697 ? -1 : 1;
                    if (step != 0)
                    {
                        Setting(i, step);
                        sound.Play("select");
                        if (page != Page.Settings)
                            return;
                    }
                }
            }
            ui.Rect(872, 139, 2, 424, new Col(Sun, 88));
            ui.Text(907, 164, "辅助模式", 19, Sun);
            ui.Text(907, 209, "常规受伤减少 50%", 16, Cream);
            ui.Text(907, 244, "基础攻击伤害提高 50%", 16, Cream);
            ui.Text(907, 279, "首战护盾适应速度提高 50%", 16, Cream);
            ui.Text(907, 360, "显示与操作", 19, Sun);
            ui.Text(907, 403, "F11  快速切换全屏", 16, Cream);
            ui.Text(907, 438, "精细模式使用超采样抗锯齿", 16, Cream);
            ui.Text(907, 473, "低帧率时可选节能模式", 16, Cream);
            ui.Text(907, 508, "按键冲突时交换绑定", 16, Cream);
        }
        void Keys()
        {
            Header("键盘设置", "KEY BINDINGS", "Enter 修改    /    允许字母、0、4 至 9、Shift、Tab、Ctrl 和 Alt    /    Esc 取消");
            if (page != Page.Keys)
                return;
            if (rebinding < 0)
                Nav(18, 2);
            else
            {
                int code = Controls.GetKey();
                if (code == 256)
                    rebinding = -1;
                else if (code != 0)
                {
                    if (code >= 344 && code <= 346)
                        code -= 4;
                    if (opt.Assign(rebinding, code))
                    {
                        sound.Play("accept");
                        rebinding = -1;
                    }
                    else
                        sound.Play("blip");
                }
                ignoreFrame = true;
            }
            for (int i = 0; i < 16; i++)
            {
                float x = 80 + (i % 2) * 570, y = 150 + i / 2 * 53;
                bool edit = rebinding < 0 && Item(i, x, y - 18, 548, 44);
                ui.SlashBox(x, y - 18, 548, 44, 6, i == selected ? 0x932823 : 0x202535);
                ui.Text(x + 27, y + 2, Options.Actions[i], 17, Cream);
                ui.Text(x + 519, y + 2, rebinding == i ? "请按键" : opt.Name((Key)i), 17, Sun, 2);
                if (edit)
                {
                    rebinding = i;
                    while (Controls.GetKey() != 0)
                    {
                    }
                }
            }
            if (rebinding < 0 && Row(16, 90, 591, 392, 43, "恢复默认按键", 16))
                opt.Keys = (int[])Options.Defaults.Clone();
            if (rebinding < 0 && Row(17, 659, 591, 393, 43, "保存并返回", 16))
                Return();
        }
        void Pause()
        {
            ui.Veil(new Col(0x070914, 191));
            ui.Fade(-ui.ox / ui.scale, -ui.oy / ui.scale, ui.ox / ui.scale + 775, ui.height / ui.scale, new Col(0x0a0d14, 254), new Col(0x0e0f16, 0));
            Seal(98, 83, 18, Sun);
            ui.Text(138, 83, progress.Practice ? "关卡练习   /   暂停" : "十二连战   /   暂停", 18, Sun, 0, 2);
            ui.Text(80, 155, round.ToString("00") + "   " + Rounds[round - 1], 39, Cream);
            Nav(PauseLabels.Length);
            for (int i = 0; i < PauseLabels.Length; i++)
            {
                if (Row(i, 89, 245 + i * 57, 336, 46, PauseLabels[i]))
                {
                    if (i == 0)
                        Switch(Page.Fight);
                    if (i == 1)
                        Restart();
                    if (i == 2)
                        Switch(Page.Guide);
                    if (i == 3)
                        Switch(Page.Settings);
                    if (i == 4)
                        Switch(Page.Chapters);
                    if (i == 5)
                        Switch(Page.Title);
                    return;
                }
            }
            ui.Text(85, 607, "本战提示", 16, Sun, 0, 3);
            ui.Fit(85, 652, Tip(round), 20, 1110, Cream);
        }
        void Dialog()
        {
            bool result = page == Page.Result, win = e.phase == Phase.Victory;
            bool quit = page == Page.Exit, newGame = page == Page.Confirm;
            ui.Veil(new Col(0x090b13, 209));
            Nav(2, 2);
            string heading = quit ? "退出游戏？" : newGame ? "从第一战重新开始？" :
                win ? (e.finaleEndingKind == 1 ? "终章   /   余烬" : "终章   /   破晓") : "挑战失败";
            ui.Text(640, 208, result ? "第 " + round + " 战   /   " + Rounds[round - 1] : "NIGHTFALL", 17, Sun, 1, 3);
            ui.Text(640, 283, heading, 48, Cream, 1, 3);
            string desc = quit ? "退出前会保存设置和连战进度。" : newGame ? "当前关卡存档将被覆盖。已经完成的结局会保留。" :
                win ? (progress.Practice ? "练习结束。连战记录保持不变。" : "已完成十二连战。重试终章可以体验另一种结局。") : Tip(round);
            ui.Fit(640, 362, desc, 20, 1030, 0xe0d9d8, 1);
            if (Row(0, 371, 458, 255, 54, result ? "重试本战" : "取消"))
            {
                if (result)
                    Restart();
                else
                    Return();
                return;
            }
            if (Row(1, 660, 458, 255, 54, result ? "返回标题" : quit ? "退出游戏" : "确认重开"))
            {
                if (result)
                    Switch(Page.Title);
                else if (quit)
                    exit = true;
                else
                    Enter(1, false);
            }
        }
        void Interfaces()
        {
            switch (page)
            {
                case Page.Title:
                    TitleMenu();
                    break;
                case Page.Gallery:
                    Gallery();
                    break;
                case Page.Guide:
                    Guide();
                    break;
                case Page.Chapters:
                    Chapters();
                    break;
                case Page.Settings:
                    Settings();
                    break;
                case Page.Keys:
                    Keys();
                    break;
                case Page.Pause:
                    Pause();
                    break;
                default:
                    Dialog();
                    break;
            }
        }
    }
}
