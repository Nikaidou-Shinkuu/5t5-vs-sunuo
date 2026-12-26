using System;

namespace Night
{
    struct Motion
    {
        public V position;
        public float yaw, run, attack, hurt, cast, dash, phase, scale;
        public bool menu;
    }

    sealed partial class Fighter
    {
        readonly M[] footFrames = new M[4];
        public void FirstPerson(Stage scene, WarGod.Core.ShinjukuEngine e)
        {
            V right = scene.right, up = scene.up, forward = scene.forward;
            float motion = F.Sin(F.Sat(e.sukunaAtkAnimT / .31f) * F.Pi);
            float lifting = e.hwbActive || e.shrineActive || e.worldSlashChantT > 0 ? .046f : 0;
            float bob = .013f * F.Sin(e.realT * 8.2f) * F.Sat(WarGod.Core.GameMath.Hypot(e.sukunaVx, e.sukunaVz) / 6);
            for (int i = -1; i <= 1; i += 2)
            {
                V wrist = scene.camera.eye + right * (i * (.288f - motion * .058f)) +
                    up * (-.189f + bob + lifting + .03f * motion) + forward * (.509f + .122f * motion);
                V elbow = scene.camera.eye + right * (.441f * i) + forward * .12f - up * .417f;
                V foreAxis = (elbow - wrist).Unit(), foreRight = V.Cross(foreAxis, up).Unit();
                M fore = new M(foreRight, foreAxis * ((elbow - wrist).Length() / .34f), V.Cross(foreRight, foreAxis), elbow);
                glove.Draw(scene.Material, fore * M.Y(i * .43f));
                if (i == 1 && blade != null)
                {
                    V along = (forward * .91f + up * (.68f + .22f * motion) + right * (.21f - .92f * motion)).Unit();
                    V across = V.Cross(along, forward).Unit();
                    blade.Draw(scene.Material, new M(across, along, V.Cross(across, along), wrist));
                }
            }
        }

        public void Draw(Stage scene, Motion p, float time)
        {
            float stride = p.phase, pace = F.Sat(p.run), attack = F.Sat(p.attack), cast = F.Sat(p.cast), dash = F.Sat(p.dash), hurt = F.Sat(p.hurt);
            float breath = F.Sin(time * 2.47f + (int)role), swing = F.Sin(stride) * pace;
            float lean = .08f + pace * .22f + dash * .56f + attack * .26f + cast * .04f - hurt * .36f;
            M basePose = M.At(p.position) * M.Y(p.yaw) * M.Scale(s.Scale * (p.scale > 0 ? p.scale : 1));
            Mat mat = scene.Material;
            scene.Flash(hurt * .77f);
            // Set the supporting foot on the ground using both joint chains.
            // During a dodge the small gap is intentional.
            float floor = 10f;
            var legs = footFrames;
            for (int foot = 0; foot < 2; foot++)
            {
                int side = foot * 2 - 1;
                float swingAngle = side * swing;
                float knee = .24f + .68f * Math.Max(0f, pace * F.Cos(stride) * side) + .38f * dash + attack * .41f;
                float back = .12f * side + .19f * dash * side;
                M thighPose = M.At(side * .116f, -.062f, 0) * M.Z(side * (.165f + .15f * attack + .28f * dash)) * M.X(-knee * .5f - swingAngle * .72f + back);
                M calfPose = thighPose * M.At(0, -.454f, 0) * M.X(knee) * M.Y(.15f * side);
                legs[foot * 2] = thighPose;
                legs[foot * 2 + 1] = calfPose;
                float toe = (calfPose * new V(0, -.46f, .202f)).y;
                float heel = (calfPose * new V(0, -.46f, -.07f)).y;
                floor = Math.Min(floor, Math.Min(toe, heel));
            }
            float support = -floor - .006f + .046f * dash;
            M center = basePose * M.At(0, support, 0);
            M waist = center * M.Y(.22f * swing + .19f - attack * .7f);
            M chest = center * M.X(lean) * M.Y(-.35f * swing + .42f - attack * 1.45f - cast * .39f) * M.Scale(s.Width, 1, 1);
            hip.Draw(mat, waist);
            body.Draw(mat, chest);
            if (gear != null)
                gear.Draw(mat, chest);
            M neck = chest * M.At(0, .598f, 0) * M.Y(.32f * swing - .37f + attack * .95f + (p.menu ? .24f * F.Sin(time * .66f) - .10f : 0)) * M.X(-lean * .48f - .076f + breath * .017f);
            head.Draw(mat, neck);
            if (crest != null)
                crest.Draw(mat, chest * M.At(0, .43f, -.245f) * M.X(F.Pi * .5f) * M.Y(time * .64f));
            for (int k = -1; k <= 1; k += 2)
            {
                float legSwing = k * swing;
                int index = k < 0 ? 0 : 2;
                thigh.Draw(mat, center * legs[index]);
                boot.Draw(mat, center * legs[index + 1]);
                for (int j = 0; j < 3; j++)
                {
                    float angle = k * (.53f + j * .958f);
                    M skirt = waist * M.Y(angle) * M.At(0, -.023f, .149f);
                    float motion = F.Cos(angle) * (-legSwing * .49f - pace * .19f) + .05f * F.Sin(time * 3 + j);
                    flap.Draw(mat, skirt * M.X(Math.Min(.22f, motion - .09f - attack * .13f)));
                }
                bool active = k == -1;
                float armSwing = .19f + swing * .72f * k - (active ? attack * 1.25f : attack * .32f) - cast * .94f;
                float elbow = .43f + .25f * pace + cast * .52f;
                float side = .201f + dash * .33f + (active ? attack * .85f : .22f * attack) + cast * .21f;
                if (p.menu)
                {
                    armSwing = active ? -.54f : .15f;
                    elbow = active ? 1.15f : .24f;
                    side = active ? .40f : .21f;
                }
                M upper = chest * M.At(.248f * k, .38f, 0) * M.Z(k * side) * M.X(armSwing + dash * .96f);
                shoulder.Draw(mat, upper * M.At(0, .014f, 0));
                arm.Draw(mat, upper);
                M lower = upper * M.At(0, -.307f, 0) * M.Y(-k * (cast * .71f + .21f)) * M.X(-elbow);
                glove.Draw(mat, s.Weapon == Weapon.Gauntlet ? lower * M.Scale(1.21f, 1.06f, 1.21f) : lower);
                if (active && blade != null)
                {
                    M grip = lower * M.At(0, -.341f, .01f);
                    if (p.menu)
                        blade.Draw(mat, M.At(grip.Pos) * M.Y(p.yaw + .40f) * M.Z(.53f) * M.X(.02f));
                    else if (s.Weapon == Weapon.Saber || s.Weapon == Weapon.Greatsword)
                        blade.Draw(mat, grip * M.Y(-.73f + attack * 1.2f) * M.X(2.03f + .84f * attack - .71f * dash) * M.Z(.083f));
                    else
                        blade.Draw(mat, grip * M.Z(.53f) * M.X(.08f + 1.92f * attack));
                }
            }
            // Two articulated fabric strips share a collar attachment but have
            // different lengths. The travelling wave lags along each strip.
            int ribbons = role == Role.Ronin || role == Role.Huntress || role == Role.Alchemist ? 2 : role == Role.Herald || role == Role.Sentinel || role == Role.Revenant ? 0 : 1;
            for (int j = 0; j < ribbons; j++)
            {
                M joint = chest * M.At(.066f, .471f, -.103f) * M.Y(.53f + pace * .74f + .17f * j) * M.Scale(j == 0 ? 1 : .78f, j == 0 ? 1 : .54f, 1);
                int links = role == Role.Ronin ? 6 - j : 4 - j;
                for (int k = 0; k < links; k++)
                {
                    float a = F.Sin(time * (p.menu ? 2.37f : 4.8f) - .69f * k + .73f * j);
                    float theta = (k == 0 ? (p.menu ? .10f : -.96f + .92f * pace) + .25f * j : 0) + a * .119f;
                    joint = joint * M.Z(theta) * M.Y(F.Sin(time * 2.1f - .43f * k) * .088f) * M.X(F.Sin(time * 2.38f + .55f * k) * .1f);
                    (k == links - 1 ? tail : scarf).Draw(mat, joint);
                    joint = joint * M.At(.266f, 0, 0);
                }
            }
            scene.Flash(0);
        }
    }
}
