using System;
namespace Night
{
    sealed partial class Game
    {
        int exhibit, poseMode;
        float spin = -.54f, zoom;
        bool turning = true;
        static readonly string[] Moves = { "待机", "疾行", "挥击", "结印", "闪避" };
        static readonly string[] Arms = { "徒手", "长刀", "长枪", "战锤", "法杖", "重拳", "大剑", "长戟" };
        static readonly string[] Origins ={
            "玩家    /    近战与远程","第 01 战    /    护盾","第 02 战    /    电荷",
            "多场战斗    /    近身连击","第 03 战    /    审判","第 04 战    /    领域压制",
            "第 05 战    /    隐身突袭","第 06 战    /    拦截反击","第 07 战    /    近战强化",
            "第 07 战    /    牵引","第 08 战    /    穿透射击","第 09、11 战    /    换位",
            "第 10 战    /    复制","第 11 战    /    高空光柱","召唤伙伴    /    支援",
            "召唤伙伴    /    护盾适应","第 04 战    /    抓取"
        };
        bool GalleryButton(float x, float y, float w, string text, bool active = false)
        {
            bool over = ui.Over(x, y, w, 39);
            ui.SlashBox(x, y, w, 39, 7, over ? Hot : active ? 0x883028 : 0x242938);
            ui.Text(x + w * .5f, y + 18, text, 15, Cream, 1);
            if (over && click)
            {
                sound.Play("select");
                return true;
            }
            return false;
        }
        void Browse(int delta)
        {
            exhibit = (exhibit + delta + Suit.All.Length) % Suit.All.Length;
            spin = -.54f;
            sound.Play("select", 1.1f);
        }
        void DrawGalleryActor()
        {
            float dt = Entry.Headless ? 0 : Math.Min(.1f, R.GetFrameTime());
            if (Controls.Held(0) && ui.Over(473, 67, 755, 553))
            {
                if (!Entry.Headless)
                    spin += R.GetMouseDelta().x * .009f;
                turning = false;
            }
            if (turning)
                spin += dt * .41f;
            if (!Entry.Headless)
                zoom = F.Clamp(zoom + R.GetMouseWheelMove() * .12f, 0, 1);
            float t = menuTime, beat = t % 1.48f;
            Role id = (Role)exhibit;
            Suit suit = Suit.All[exhibit];
            float size = suit.Scale;
            float lens = 37 - zoom * 18;
            V look = new V(-.83f + .442f * zoom, (1.12f + .32f * zoom) * size, 0);
            Camera cam = new Camera(new V(.09f, (1.34f + .1f * zoom) * size, 4.47f * size), look, lens);
            stage.Begin(cam, t, true, 1, true, false, 0, opt.Quality);
            Effects.Shadow(V.Zero, .96f * size);
            var p = new Motion { yaw = spin, menu = poseMode == 0 && id == Role.Ronin, phase = t * 11.5f };
            if (poseMode == 1)
                p.run = 1;
            if (poseMode == 2)
                p.attack = F.Sin(F.Pi * F.Sat(beat / .59f));
            if (poseMode == 3)
                p.cast = .76f + .24f * F.Sin(t * 3.8f);
            if (poseMode == 4)
                p.dash = F.Sin(F.Pi * F.Sat(beat / .64f));
            Model(id).Draw(stage, p, t);
            stage.End();
        }
        void Gallery()
        {
            if (Press(262) || Press('D'))
                Browse(1);
            if (Press(263) || Press('A'))
                Browse(-1);
            if (Press(32))
                poseMode = (poseMode + 1) % Moves.Length;
            if (Press(265) || Press('='))
                zoom = F.Sat(zoom + .15f);
            if (Press(264) || Press('-'))
                zoom = F.Sat(zoom - .15f);
            ui.Fade(-ui.ox / ui.scale, -ui.oy / ui.scale, 742 + ui.ox / ui.scale, ui.height / ui.scale, new Col(0x090b15, 255), new Col(0x080914, 0));
            ui.Fade(-ui.ox / ui.scale, 573, ui.width / ui.scale, 147 + ui.oy / ui.scale, new Col(0x080914, 0), new Col(0x070812, 252), true);
            Suit suit = Suit.All[exhibit];
            Seal(77, 72, 17, Sun);
            ui.Text(110, 71, "角色图鉴     /     " + (exhibit + 1).ToString("00") + "  /  " + Suit.All.Length, 17, Sun, 0, 2);
            ui.Text(61, 186, suit.Name, 54, Cream, 0, 6);
            ui.Text(64, 252, Origins[exhibit], 18, Cream);
            ui.Rect(64, 296, 317, 1, new Col(0xffffff, 76));
            ui.Text(65, 333, "武器", 16, Muted);
            ui.Text(161, 333, Arms[(int)suit.Weapon], 17, Cream);
            ui.Text(65, 386, "配色", 16, Muted);
            int[] colors = { suit.Base, suit.Plate, suit.Trim, suit.Sash, suit.Fire };
            for (int i = 0; i < 5; i++)
            {
                ui.SlashBox(161 + 42 * i, 373, 36, 27, 6, new Col(0xffffff, 88));
                ui.SlashBox(162 + 42 * i, 374, 34, 25, 6, colors[i]);
            }
            ui.Text(65, 444, "动作", 16, Muted);
            for (int i = 0; i < Moves.Length; i++)
                if (GalleryButton(61 + i * 72, 476, 68, Moves[i], i == poseMode))
                    poseMode = i;
            if (GalleryButton(62, 557, 140, "A    上一位"))
                Browse(-1);
            if (GalleryButton(212, 557, 140, "下一位    D"))
                Browse(1);
            if (GalleryButton(856, 642, 162, turning ? "暂停旋转" : "自动旋转", turning))
                turning = !turning;
            if (GalleryButton(1033, 642, 159, "Esc    返回"))
                Return();
            ui.Text(64, 659, "鼠标拖动旋转      滚轮缩放      空格切换动作", 15, Cream);
        }
    }
}
