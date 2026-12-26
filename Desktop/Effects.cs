using System;
using System.Collections.Generic;
using WarGod.Core;
using Phase = WarGod.Core.ShinjukuPhase;

namespace Night
{
    sealed class Effects
    {
        struct Burst
        {
            public V at;
            public float time, duration, size;
            public int color, kind, amount, id;
            public string source;
        }
        readonly List<Burst> effects = new List<Burst>(64);
        int serial;
        public void Clear()
        {
            effects.Clear();
        }
        public void Advance(float dt)
        {
            for (int i = effects.Count - 1; i >= 0; i--)
            {
                Burst b = effects[i];
                b.time += dt;
                if (b.time >= b.duration)
                    effects.RemoveAt(i);
                else
                    effects[i] = b;
            }
        }
        public void Add(ShinjukuEvent ev)
        {
            Burst b = new Burst { at = new V(-ev.x, ev.y, ev.z), duration = .37f, size = 1.1f, color = 0xffd379, id = serial++ };
            if (ev.type.EndsWith("_dmg", StringComparison.Ordinal))
            {
                b.source = ev.type;
                // Group rapid ticks on the same target instead of drawing numbers
                // through one another. Preserve distinct bursts of damage.
                for (int i = effects.Count - 1; i >= 0; --i)
                {
                    var prior = effects[i];
                    if (prior.source == b.source && prior.time < .23f && prior.amount > 0)
                    {
                        prior.amount += (int)Math.Round(ev.value);
                        prior.at = b.at - V.Up * .86f;
                        prior.time = .055f;
                        effects[i] = prior;
                        return;
                    }
                }
                b.amount = (int)Math.Round(ev.value);
                b.color = ev.type == "sukuna_dmg" ? 0xff4f4c : 0xffe198;
                b.at.y -= .86f;
                b.duration = .6f;
                b.size = .87f;
            }
            else
                switch (ev.type)
                {
                    case "dismantle_cast":
                    case "cleave_hit":
                    case "kusa_katana_slash":
                    case "yuta_katana_slash":
                    case "maki_ssk_slash":
                    case "maho_slash":
                        b.kind = 1;
                        b.duration = .24f;
                        b.color = ev.type == "dismantle_cast" ? 0xffecae : 0xf9553c;
                        break;
                    case "world_slash_z_fire":
                    case "world_slash_cut":
                    case "kusa_x_slash_kill":
                        b.kind = 2;
                        b.size = 4.2f;
                        b.duration = .63f;
                        b.color = 0x9de9ff;
                        break;
                    case "black_flash":
                    case "yujo_purple_detonate":
                        b.kind = 3;
                        b.size = 3.55f;
                        b.duration = .54f;
                        b.color = 0xff2351;
                        break;
                    case "fuga_explode":
                    case "fuga_detonate":
                    case "fuga_furnace_pillar":
                        b.kind = 3;
                        b.size = 6;
                        b.duration = .66f;
                        b.color = 0xff7626;
                        break;
                    case "gojo_land":
                    case "heian_transform":
                    case "angel_climb_strike":
                    case "opening_dodged":
                        b.kind = 3;
                        b.size = 2.4f;
                        b.duration = .74f;
                        b.color = 0xffce83;
                        break;
                    case "todo_swap":
                    case "todo_projectile_dodge":
                    case "adapt_complete":
                        b.kind = 3;
                        b.size = 2.5f;
                        b.color = 0x64f5e2;
                        break;
                    case "building_cut":
                    case "maki_parry_dismantle":
                    case "hwb_hit":
                        break;
                    default:
                        return;
                }
            if (effects.Count >= 72)
                effects.RemoveAt(0);
            effects.Add(b);
        }
        static void Dot(V p, Col c)
        {
            R.rlColor4ub(c.r, c.g, c.b, c.a);
            R.rlVertex3f(p.x, p.y, p.z);
        }
        static void Quad(V a, V b, V c, V d, Col front, Col back)
        {
            Dot(a, front);
            Dot(b, front);
            Dot(c, back);
            Dot(a, front);
            Dot(c, back);
            Dot(d, back);
        }
        static void Circle(V center, V x, V z, float r, float w, Col color, float span = F.Tau, float start = 0)
        {
            int count = span < 5 ? 19 : 48;
            V prev = x * F.Cos(start) + z * F.Sin(start);
            for (int i = 1; i <= count; i++)
            {
                float a = start + span * i / count;
                V dir = x * F.Cos(a) + z * F.Sin(a);
                float width = span < 5 ? w * F.Sin(F.Pi * i / (count + .5f)) : w;
                Quad(center + prev * r, center + dir * r, center + dir * (r - width), center + prev * (r - width), color, color);
                prev = dir;
            }
        }
        static void Disc(V p, float r, Col center, Col edge)
        {
            V prev = V.Heading(0) * r;
            for (int i = 1; i <= 38; i++)
            {
                V next = V.Heading(i * F.Tau / 38) * r;
                Dot(p, center);
                Dot(p + prev, edge);
                Dot(p + next, edge);
                prev = next;
            }
        }
        static void Telegraph(V p, float radius, int hue, float t)
        {
            p.y = .026f;
            Disc(p, radius, new Col(hue, 26), new Col(hue, 95));
            Circle(p, V.Right, V.Front, radius, .089f, new Col(hue, 228));
            Circle(p, V.Right, V.Front, radius * (.77f + .17f * F.Sin(t * 9)), .035f, new Col(0xfff3ba, 165));
        }
        public static void Shadow(V pos, float radius)
        {
            float y = pos.y;
            pos.y = .015f;
            radius *= 1 + Math.Min(1, y * .17f);
            R.rlBegin(4);
            Disc(pos, radius, new Col(0x050612, y > .18f ? 85 : 207), new Col(0x050612, 0));
            R.rlEnd();
            R.rlDrawRenderBatchActive();
        }
        static void Beam(V start, V end, float radius, Col tint)
        {
            V axis = (end - start).Unit();
            V x = V.Cross(axis, Math.Abs(axis.y) > .99f ? V.Right : V.Up).Unit() * radius, z = V.Cross(x, axis) * radius;
            Quad(start - x, start + x, end + x, end - x, tint, tint);
            Quad(start - z, start + z, end + z, end - z, tint, tint);
        }
        static void Pillar(V pos, float r, int color, float t)
        {
            pos.y = .05f;
            for (int i = 0; i < 18; i++)
            {
                V offset = V.Heading(F.Tau * i / 18 + t * .92f) * r;
                V foot = pos + offset;
                Beam(foot, foot + V.Up * (5 + 4 * F.Sin(i * 9 + t * 6)), .065f, new Col(color, 157));
                Quad(foot, foot + offset * .2f, foot + offset * .2f + V.Up * 11, foot + V.Up * 11, new Col(color, 135), new Col(color, 0));
            }
            for (int k = 0; k < 4; k++)
                Circle(pos + V.Up * ((t * 2 + k * .8f) % 3.2f), V.Right, V.Front, r, .047f, new Col(color, 186));
        }
        static void Orb(Stage stage, V p, float r, int color, float t)
        {
            R.DrawSphereEx(p, r * .71f, 9, 14, new Col(color, 212));
            R.DrawSphereEx(p, r * .51f, 8, 10, new Col(0xfff9ef, 247));
            R.rlBegin(4);
            for (int j = 0; j < 5; j++)
            {
                float angle = j * .683f + t;
                V a = stage.right * F.Cos(angle) + stage.up * F.Sin(angle);
                V b = V.Cross(a, stage.forward) * .43f + stage.forward * .903f;
                Circle(p, a, b, r * (1.02f + j * .088f), .064f * r, new Col(j % 2 == 0 ? color : 0xf8faff, 199), 4.72f, t * 4.6f + j);
            }
            R.rlEnd();
        }
        static void WarnLine(float x, float z, float x2, float z2, float width)
        {
            V start = new V(-x, .08f, z), end = new V(-x2, .08f, z2);
            V side = V.Cross((end - start).Unit(), V.Up) * width;
            Quad(start - side, start + side, end + side, end - side, new Col(0xff372c, 66), new Col(0xff6931, 119));
            Beam(start, end, .039f, new Col(0xffdfaf, 232));
        }
        public void Draw(Stage stage, ShinjukuEngine e, V player, V enemy, float t, bool calm)
        {
            R.rlDrawRenderBatchActive();
            R.rlDisableDepthMask();
            R.rlBegin(4);
            if (e.kusaSimpleDomainActive && e.r6Active)
                Telegraph(new V(-e.kusaX, 0, e.kusaZ), e.kusaSimpleDomainR, 0x73cfee, t);
            if (e.miguelPrayerActive && e.r7Active)
                Telegraph(new V(-e.miguelX, 0, e.miguelZ), ShinjukuEngine.MIGUEL_PRAYER_RADIUS, 0xffb457, t);
            if (e.r12ShadowWarnT > 0 || e.megumiTrapT > 0)
                Telegraph(new V(-e.r12ShadowX, 0, e.r12ShadowZ), ShinjukuEngine.R12_SHADOW_PUDDLE_RADIUS, 0xa361ff, t);
            if (e.r12FinalBfTeleT > 0)
                Telegraph(new V(-e.r12FinalBfTargetX, 0, e.r12FinalBfTargetZ), 3.6f, 0xff2d54, t);
            if (e.angelLadderActiveT > 0 || e.angelLadderWarnT > 0)
            {
                var p = new V(-e.angelLadderX, 0, e.angelLadderZ);
                Telegraph(p, ShinjukuEngine.ANGEL_LADDER_RADIUS, 0xff662c, t);
                Circle(p + V.Up * .065f, V.Right, V.Front, 5.4f, .135f, 0xffeb86);
                if (e.angelLadderActiveT > 0)
                    Pillar(p, 4.81f, 0xffd55f, t);
            }
            if (e.chosoSupernovaTeleT > 0)
                Telegraph(new V(-e.chosoSupernovaX, 0, e.chosoSupernovaZ), 5.5f, 0xff3b45, t);
            if (e.rikaGrabTeleT > 0)
                Telegraph(new V(-e.rikaGrabX, 0, e.rikaGrabZ), 3.8f, 0xe041f3, t);
            if (e.larueHandTeleT > 0)
                Telegraph(new V(-e.larueHandX, 0, e.larueHandZ), 3.8f, 0xfb4b71, t);
            if (e.yutaShikigamiRingT > 0)
                Telegraph(new V(-e.yutaShikigamiX, 0, e.yutaShikigamiZ), 4.4f, 0x44e3e4, t);
            if (e.yutaSpeechTeleT > 0)
                Telegraph(new V(-e.yutaSpeechX, 0, e.yutaSpeechZ), 5.5f, 0xff424e, t);
            if (e.bloodBurstT > 0)
                Telegraph(new V(-e.bloodBurstX, 0, e.bloodBurstZ), 3.8f, 0xf43741, t);
            if (e.yujiScissorTeleT > 0)
                WarnLine(e.yujiScissorX, e.yujiScissorZ, e.yujiScissorX + 9.5f * F.Sin(e.yujiScissorYaw), e.yujiScissorZ + 9.5f * F.Cos(e.yujiScissorYaw), 2.2f);
            if (e.higuSwordTeleT > 0)
                Telegraph(new V(-e.higuSwordTargetX, 0, e.higuSwordTargetZ), 4.2f, 0xff231b, t);
            if (e.makiIaiTeleT > 0)
                WarnLine(e.makiIaiStartX, e.makiIaiStartZ, e.makiIaiTargetX, e.makiIaiTargetZ, 2.3f);
            if (e.chosoBeamTeleT > 0)
                WarnLine(e.chosoX, e.chosoZ, e.chosoBeamTargetX, e.chosoBeamTargetZ, 1.6f);
            if (e.yujiBeamTeleT > 0)
                WarnLine(e.yujiX, e.yujiZ, e.yujiBeamTargetX, e.yujiBeamTargetZ, 1.35f);
            if (e.yutaBeamTeleT > 0)
                WarnLine(e.yutaX, e.yutaZ, e.yutaBeamTargetX, e.yutaBeamTargetZ, 1.8f);
            if (e.todoSwapTeleT > 0)
                Telegraph(new V(-e.todoX, 0, e.todoZ), 2.31f, 0x35f7fe, t);
            if (e.hwbActive)
            {
                Pillar(player, 1.29f, 0xffbc4c, t);
                Circle(player + V.Up * 1.14f, V.Right, V.Up, 1.44f, .023f, 0xffedab);
            }
            if (e.phase == Phase.FugaFurnaceClimax)
                Pillar(enemy, 3.48f, 0xff5e0d, t * 2);
            if (e.HasBarrier())
                Circle(enemy + V.Up * 1.21f, stage.right, stage.up, 1.33f, .021f, new Col(0x7fdaff, 188));
            if (e.worldSlashChantT > 0 || e.shrineActive)
                for (int i = 0; i < 3; i++)
                    Circle(player + V.Up * (.18f + i * .36f), V.Right, V.Front, 1.5f + i * .31f, .047f, 0xff6432, 4.6f, t * 4 + i);
            if (e.sukunaDashT > 0)
            {
                V dir = new V(-e.sukunaVx, 0, e.sukunaVz).Unit();
                for (int i = 0; i < 9; i++)
                {
                    V p = player + V.Up * (.19f + i * .17f) + stage.right * (.19f * F.Sin(i * 4.24f));
                    Beam(p, p - dir * (.5f + 1.86f * e.sukunaDashT * F.Cos(i) + 1.6f), .016f, new Col(0xfef2aa, 172));
                }
            }
            for (int j = 0; j < e.slashes.Count; j++)
            {
                var a = e.slashes[j];
                V p = new V(-a.x, a.y, a.z);
                V dir = new V(-a.vx, 0, a.vz).Unit();
                V side = V.Cross(dir, V.Up);
                bool fire = a.type == "fuga_arrow";
                Beam(p, p - dir * (fire ? 3 : 1.5f), fire ? .14f : .036f, fire ? 0xff7c22 : 0xffdb95);
                Circle(p - dir * a.r * 1.4f, dir, (side + V.Up * .24f).Unit(), a.r * 1.63f, .095f, fire ? 0xff8c33 : 0xe3faff, 2.46f, -1.23f);
            }
            foreach (Burst b in effects)
            {
                float u = b.time / b.duration;
                V p = b.at;
                Col c = new Col(b.color, (int)(255 * (1 - u)));
                if (b.kind == 1 || b.kind == 2)
                {
                    V side = stage.right + V.Up * (b.id % 2 == 0 ? -.35f : .36f);
                    if (b.kind == 1)
                    {
                        Circle(p, side, stage.up, b.size * (.88f + u), .133f * (1 - u), c, 3.18f, -1.48f + 3 * u);
                    }
                    else
                    {
                        Beam(p - side * 9, p + side * 9, .16f * (1 - u), c);
                        Beam(p - side * 9, p + side * 9, .046f * (1 - u), 0xffffff);
                    }
                }
                if (b.kind == 3)
                    Circle(p, V.Right, V.Front, b.size * F.Smooth(u), .089f, c);
                int n = calm ? 3 : (b.kind >= 2 ? 24 : 9);
                for (int j = 0; j < n; j++)
                {
                    V dir = (V.Heading(j * 5.236f + b.id * 1.456f) + V.Up * (F.Sin(j * 4.25f + b.id) * 1.25f + .59f)).Unit();
                    V tip = p + dir * (b.size * (.18f + u * 1.38f)) - V.Up * (u * u * 1.47f);
                    Beam(tip, tip - dir * (.36f * b.size * (1 - u)), .025f * (1 - u), c);
                }
            }
            R.rlEnd();
            foreach (var orb in e.orbs)
            {
                int color = orb.type.Contains("blue") ? 0x2d86ff : orb.type == "lightning_orb" ? 0xba92ff : 0xff3d45;
                Orb(stage, new V(-orb.x, orb.y, orb.z), orb.r, color, t);
            }
            if (e.openingPurpleActive)
                Orb(stage, new V(0, 1.8f, e.openingPurpleZ), 4.1f, 0x9443f7, t);
            if (e.fugaChargeT > 0)
                Orb(stage, player + V.Up * 1.48f + stage.forward * .62f, .48f, 0xff742e, t);
            if (e.phase == Phase.YujoPurpleClimax)
                Orb(stage, enemy + V.Up * 2, Math.Min(2, .56f + t % 1.4f), 0xbb54ff, t);
            R.rlDrawRenderBatchActive();
            R.rlEnableDepthMask();
        }
        public void Numbers(Ink ui, Stage stage)
        {
            foreach (Burst b in effects)
            {
                if (b.amount <= 0)
                    continue;
                Vec point;
                float u = b.time / b.duration;
                if (!stage.Project(b.at + V.Up * (1.04f + u * .94f), out point))
                    continue;
                float side = b.source == "sukuna_dmg" ? -1 : 1;
                float x = (point.x - ui.ox) / ui.scale + side * (56 + 16 * F.Sin(b.id * 4.83f)), y = (point.y - ui.oy) / ui.scale;
                if (y < 130 || y > 566)
                    continue;
                int a = (int)(255 * F.Sat((1 - u) * 2.3f));
                string label = b.amount.ToString();
                float size = b.amount >= 500 ? 26 : 18;
                ui.Text(x + 1, y + 2, label, size, new Col(0x0a0d19, a), 1);
                ui.Text(x, y, label, size, new Col(b.color, a), 1);
            }
        }
    }
    static class CombatView
    {
        public static bool HasBarrier(this ShinjukuEngine e)
        {
            return e.phase == Phase.Battle && e.infinityActive || e.phase == Phase.YujoBattle && e.yujoBurnoutT <= 0 && e.yujoStunT <= 0;
        }
    }
}
