using System;
using WarGod.Core;
using Phase = WarGod.Core.ShinjukuPhase;

namespace Night
{
    sealed partial class Game
    {
        struct Actor
        {
            public Role role;
            public Motion pose;
            public float hp, max;
            public bool ally, focus, hidden;
        }
        readonly Actor[] actors = new Actor[8];
        readonly V[] lastPos = new V[24];
        readonly bool[] known = new bool[24];
        readonly float[] speed = new float[24], stride = new float[24];
        int count;
        void ClearMotion()
        {
            Array.Clear(known, 0, known.Length);
            Array.Clear(speed, 0, speed.Length);
        }
        void ActorAt(Role role, float x, float y, float z, float ry, float attack, float hurt, float life, float maxLife,
            float cast = 0, bool friendly = false, bool hidden = false)
        {
            int k = (int)role;
            V p = new V(-x, y, z);
            Motion pose = new Motion();
            pose.position = p;
            pose.yaw = -ry;
            pose.hurt = F.Sat(hurt / .18f);
            pose.cast = cast;
            pose.attack = F.Sin(F.Sat(attack / .43f) * F.Pi);
            if (known[k] && poseDelta > 0)
            {
                float velocity = (p - lastPos[k]).Length() / poseDelta;
                if (velocity > 30)
                    velocity = 0;
                speed[k] = F.Mix(speed[k], velocity, F.Damp(poseDelta, 12));
                stride[k] += poseDelta * velocity * 1.8f;
            }
            pose.phase = stride[k];
            pose.run = F.Sat(speed[k] * .17f);
            known[k] = true;
            lastPos[k] = p;
            bool focus = !friendly && Math.Abs(x - e.ActiveEnemyX()) < .001f && Math.Abs(z - e.ActiveEnemyZ()) < .001f;
            actors[count++] = new Actor { role = role, pose = pose, hp = life, max = maxLife, ally = friendly, focus = focus, hidden = hidden };
        }
        float poseDelta, airView;
        void UpdateActors(float dt)
        {
            count = 0;
            poseDelta = dt;
            float goal = round == 11 && e.angelAlive && e.r11LockTarget == 0 ? F.Sat(e.angelY / 5.6f) : 0f;
            airView = dt == 0 ? goal : F.Mix(airView, goal, F.Damp(dt, 8));
            if ((round == 1 || e.phase == Phase.WorldSlash) && !e.gojoBisected)
                ActorAt(Role.Frost, e.gojoX, e.gojoY, e.gojoZ, e.gojoYaw, e.gojoMeleeWindupT, e.gojoHitFlashT, e.gojoHp, e.gojoMaxHp, e.uvActive ? 1 : 0);
            if (round == 2 && e.phase != Phase.WorldSlash)
                ActorAt(Role.Volt, e.kashimoX, e.kashimoY, e.kashimoZ, e.kashimoYaw, e.kashimoAnimT, 0, e.kashimoHp, e.kashimoMaxHp, e.kashimoSpitAnimT > 0 ? 1 : 0);
            if (e.yujiAlive && (round == 3 || round == 4 || round == 8 || round == 9 || round == 11 || round == 12))
                ActorAt(Role.Brawler, e.yujiX, e.yujiY, e.yujiZ, e.yujiYaw, e.yujiAnimT, e.yujiHitFlashT, e.yujiHp, e.yujiMaxHp, e.yujiBeamTeleT > 0 ? 1 : 0);
            if (round == 3 && e.higurumaAlive)
                ActorAt(Role.Arbiter, e.higuX, e.higuY, e.higuZ, e.higuYaw, e.higuAnimT, e.higuHitFlashT, e.higuHp, e.higuMaxHp, e.higuSwordTeleT > 0 ? 1 : 0);
            if (round == 4 && e.yutaAlive)
                ActorAt(Role.Blades, e.yutaX, e.yutaY, e.yutaZ, e.yutaYaw, e.yutaAnimT, e.yutaHitFlashT, e.yutaHp, e.yutaMaxHp, e.jacobChargeT > 0 ? 1 : 0);
            if (round == 4 && e.rikaActive)
                ActorAt(Role.Revenant, e.rikaX, e.rikaY, e.rikaZ, e.rikaYaw, e.rikaAnimT, 0, 0, 0);
            if (round == 5 && e.makiAlive)
                ActorAt(Role.Huntress, e.makiX, e.makiY, e.makiZ, e.makiYaw, e.makiAnimT, e.makiHitFlashT, e.makiHp, e.makiMaxHp, 0, false, e.makiStealthT > 0);
            if (round == 6 && e.kusaAlive)
                ActorAt(Role.Captain, e.kusaX, e.kusaY, e.kusaZ, e.kusaYaw, e.kusaAnimT, e.kusaHitFlashT, e.kusaHp, e.kusaMaxHp, e.kusaEveningMoonTeleT > 0 ? 1 : 0);
            if (round == 7 && e.miguelAlive)
                ActorAt(Role.Drum, e.miguelX, e.miguelY, e.miguelZ, e.miguelYaw, e.miguelAnimT, e.miguelHitFlashT, e.miguelHp, e.miguelMaxHp);
            if (round == 7 && e.larueAlive)
                ActorAt(Role.Binder, e.larueX, e.larueY, e.larueZ, e.larueYaw, e.larueAnimT, e.larueHitFlashT, e.larueHp, e.larueMaxHp, e.larueHandTeleT > 0 ? 1 : 0);
            if (round == 8 && e.chosoAlive)
                ActorAt(Role.Alchemist, e.chosoX, e.chosoY, e.chosoZ, e.chosoYaw, e.chosoAnimT, e.chosoHitFlashT, e.chosoHp, e.chosoMaxHp, e.chosoBeamTeleT > 0 ? 1 : 0);
            if ((round == 9 || round == 11) && e.todoAlive)
                ActorAt(Role.Guard, e.todoX, e.todoY, e.todoZ, e.todoYaw, e.todoAnimT, e.todoHitFlashT, e.todoHp, e.todoMaxHp, e.todoSwapTeleT > 0 ? 1 : 0);
            if (round == 10)
                ActorAt(Role.Eclipse, e.yujoX, 0, e.yujoZ, e.yujoYaw, e.yujoAnimT, e.yujoHitFlashT, e.yujoHp, e.yujoMaxHp, e.yujoClashWarnT > 0 ? 1 : 0);
            if (round == 11 && e.angelAlive)
                ActorAt(Role.Herald, e.angelX, e.angelY, e.angelZ, e.angelYaw, e.angelAnimT, e.angelHitFlashT, e.angelHp, e.angelMaxHp, e.angelLadderWarnT > 0 ? 1 : 0);
            if (e.mahoAlive)
                ActorAt(Role.Sentinel, e.mahoX, e.mahoY, e.mahoZ, e.mahoYaw, e.mahoAnimT, 0, e.mahoHp, e.mahoMaxHp, 0, true);
            if (e.agitoAlive)
                ActorAt(Role.Hound, e.agitoX, e.agitoY, e.agitoZ, e.agitoYaw, e.agitoAnimT, 0, e.agitoHp, e.agitoMaxHp, 0, true);
        }
        Camera CameraForFight()
        {
            V at = player, foe = target;
            float t = e.phaseT;
            if (e.phase == Phase.IntroBlack || e.phase == Phase.IntroOrbit)
            {
                float a = e.phase == Phase.IntroBlack ? 1.35f : .87f * F.Cos(e.orbitAngle * .5f) + 1.63f;
                return new Camera(at + V.Heading(a) * 3.4f + V.Up * (1.23f + .2f * F.Sin(t)), at + V.Up * 1.11f, 42);
            }
            if (e.phase == Phase.OpeningDodge || e.phase == Phase.OpeningCharge || e.phase == Phase.RuinTransition)
                return new Camera(new V(2.73f, 2.06f, 4.6f), new V(0, 1.17f, -2.7f), 57);
            if (e.phase == Phase.KashimoIntro)
            {
                V p = new V(-e.kashimoX, e.kashimoY, e.kashimoZ);
                return new Camera(p + new V(3, 1, 4.8f), p + V.Up * .93f, 44);
            }
            if (e.phase == Phase.GojoLanding)
                return new Camera(foe + new V(-2.4f, 1.27f, 3.6f + t), foe + V.Up * .93f, 43);
            if (e.phase == Phase.NobaraResonanceCutscene || e.phase == Phase.HeianTransform)
                return new Camera(at + V.Heading(-e.sukunaYaw + .69f - t * .32f) * 3.11f + V.Up * 1.36f, at + V.Up * 1.26f, 42);
            if (e.phase == Phase.CanonEndingOutro || e.phase == Phase.IfEndingOutro || e.phase == Phase.YujiDomainIntro)
                return new Camera(at + V.Heading(-e.sukunaYaw + 1.24f - t * .20f) * (4.26f + .3f * t) + V.Up * 1.1f, at + V.Up * 1.0f, 45);
            if (e.phase == Phase.MakiAmbush)
                return new Camera(at + new V(3.1f, 1.5f, 3.9f), at + V.Up * 1.08f, 46);
            if (e.phase == Phase.WorldSlash || e.phase == Phase.FugaFurnaceClimax || e.phase == Phase.YutaWorldSlashFinisher ||
               e.phase == Phase.MakiBlackFlashFinisher || e.phase == Phase.KusakabeXSlashFinisher ||
               e.phase == Phase.KashimoWaffleFinisher || e.phase == Phase.YujiReturnBlackFlash || e.phase == Phase.AngelClimbFinisher)
            {
                float d = Math.Min(16, (foe - at).Length());
                V mid = V.Mix(at, foe, .44f);
                return new Camera(mid + V.Heading(1.15f + t * .39f) * (4.4f + d * .71f) + V.Up * (2.5f + .12f * d), mid + V.Up * .94f, 55);
            }
            float aYaw = ShinjukuRounds.IsBattle(e.phase) || e.phase == Phase.Defeat || e.phase == Phase.Victory ?
                yaw : F.Atan(foe.x - at.x, at.z - foe.z);
            V direction = new V(F.Sin(aYaw), 0, -F.Cos(aYaw)), side = V.Cross(direction, V.Up);
            float shake = opt.Quiet ? 0 : Math.Min(e.shake, 1.25f) * .078f;
            V jolt = new V(F.Sin(e.realT * 113), F.Sin(e.realT * 148), F.Sin(e.realT * 94)) * shake;
            if (firstPerson && ShinjukuRounds.IsBattle(e.phase))
            {
                V from = at + V.Up * 1.58f + jolt;
                float rise = pitch + (e.lockOn ? F.Clamp((foe.y - .3f) / Math.Max(2, e.DistSukunaGojo()), -.35f, 1.85f) : 0);
                return new Camera(from, from + direction + V.Up * rise, 72);
            }
            float follow = F.Clamp((foe - at).Length() / 18, 0, 1);
            // Pull back for aerial targets, leaving both the player's feet and
            // the flying target clear of the bottom action bar and top banner.
            float shoulder = e.lockOn ? 1f : .07f;
            float lift = pitch * (e.lockOn ? .59f : 1);
            V eye = at - direction * (5.32f + follow * 1.17f + airView * 5.76f)
                + V.Up * (3.61f - lift * 3.2f + follow * .49f + airView * 1.52f) + side * (2.35f * shoulder) + jolt;
            V aim = at + direction * (1.6f + follow * .95f) + V.Up * (.98f + lift + airView * 2.47f) + side * (.67f * shoulder);
            return new Camera(eye, aim, 52 + F.Sat(e.sukunaDashT / .2f) * 4 + airView * 10);
        }
        void DrawTitleScene()
        {
            float t = menuTime;
            var cam = new Camera(new V(.045f * F.Sin(t * .45f), 1.17f, 3.82f), new V(-.95f, 1.06f, 0), 36);
            stage.Begin(cam, t, true, 1, true, false, 0, opt.Quality);
            Effects.Shadow(V.Zero, 1.01f);
            Model(Role.Ronin).Draw(stage, new Motion { menu = true, yaw = -.61f }, t);
            stage.End();
            Atmosphere(t, false);
        }
        void Atmosphere(float t, bool snow)
        {
            if (opt.Quiet)
                return;
            for (int j = 0; j < (snow ? 148 : 64); j++)
            {
                float k = .5f + .4f * F.Sin(j * 49.2f);
                float x = (j * 313.88f + 34 * t * k + F.Sin(t * .69f + j) * 28f) % 1340f - 25;
                float y = (790 + j * 170.43f + 42 * t * k) % 780f - 32;
                float b = F.Sat(.65f + .48f * F.Sin(t * 1.9f + j));
                if (snow)
                    ui.Disc(x, y, 1.83f * k, new Col(0xe4f8ff, (int)(217 * b)));
                else
                    ui.Line(x, 720 - y, x + 4.8f * k, 720 - y - 3 * k, 1.57f * k, new Col(0xff9962, (int)(204 * b)));
            }
        }
        void DrawArena()
        {
            var camera = CameraForFight();
            float t = e.realT;
            bool roof = !e.inRuins;
            stage.Begin(camera, t, false, round, roof, e.shrineActive || e.yutaDomainOpen, opt.Quiet ? 0 : e.shake, opt.Quality);
            Effects.Shadow(player, .80f);
            for (int i = 0; i < count; ++i)
                if (!actors[i].hidden)
                    Effects.Shadow(actors[i].pose.position, .85f);
            bool fps = firstPerson && ShinjukuRounds.IsBattle(e.phase);
            if (!fps)
            {
                Model(Role.Ronin).Draw(stage, new Motion
                {
                    position = player,
                    yaw = -e.sukunaYaw,
                    run = F.Sat(GameMath.Hypot(e.sukunaVx, e.sukunaVz) / 7.42f),
                    phase = heroStride,
                    attack = F.Sin(F.Sat(e.sukunaAtkAnimT / .33f) * F.Pi),
                    hurt = ShinjukuRounds.IsBattle(e.phase) ? e.sukunaHitFlashT / .18f : 0,
                    dash = e.sukunaDashT / .24f,
                    scale = e.heianForm ? 1.09f : 1,
                    cast = e.fugaChargeT > 0 || e.worldSlashChantT > 0 || e.shrineActive || e.hwbActive ? 1 : 0
                }, t);
            }
            for (int i = 0; i < count; i++)
            {
                Actor a = actors[i];
                if (!a.hidden && (a.pose.position - camera.eye).Length() < 118)
                    Model(a.role).Draw(stage, a.pose, t);
            }
            fx.Draw(stage, e, player, target, t, opt.Quiet);
            if (fps)
                Model(Role.Ronin).FirstPerson(stage, e);
            stage.End();
            if (round == 12)
                Atmosphere(t, true);
            if (!opt.Quiet)
            {
                if (e.flashRed > .02f)
                    ui.Veil(new Col(0xd51b27, (int)(e.flashRed * 66)));
                if (e.flashWhite > .02f)
                    ui.Veil(new Col(0xfff3de, (int)(e.flashWhite * 96)));
                if (e.flashPurple > .02f)
                    ui.Veil(new Col(0x8b2ade, (int)(e.flashPurple * 87)));
            }
        }
    }
}
