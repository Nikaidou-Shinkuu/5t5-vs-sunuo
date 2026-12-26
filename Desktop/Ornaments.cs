using System;

namespace Night
{
    sealed partial class Fighter
    {
        // A recognisable silhouette at fighting distance: each loadout has a different
        // counterweight, crest, instrument or weapon rack attached to the upper body.
        Part Equipment()
        {
            Shape g = new Shape();
            switch (role)
            {
                case Role.Ronin:
                    // An angled lacquer scabbard, bronze fittings and two cords.
                    V a = new V(-.38f, .5f, -.195f), b = new V(.473f, -.36f, -.195f);
                    g.Pipe(a, b, .039f, .029f, Black, 9);
                    for (int i = 0; i < 4; i++)
                    {
                        float u = i == 3 ? .97f : i * .079f;
                        g.Pipe(V.Mix(a, b, u), V.Mix(a, b, u + .026f), .042f, .042f, s.Trim, 8, 60);
                    }
                    for (int i = 0; i < 2; i++)
                        g.Pipe(V.Mix(a, b, .19f + i * .052f), V.Mix(a, b, .215f + i * .052f), .04f, .04f, s.Sash);
                    break;
                case Role.Drum:
                    g.frame = M.At(0, .29f, -.38f) * M.X(F.Pi * .5f);
                    g.Loft(0x6f2a1b, 24, 0, new Band(-.19f, .369f, .369f), new Band(0, .414f, .414f), new Band(.19f, .369f, .369f));
                    g.Pipe(V.Up * (-.201f), V.Up * (-.19f), .367f, .367f, 0xffe7b2, 24);
                    g.Ring(V.Up * (-.206f), .349f, .03f, s.Trim, 45);
                    for (int j = 0; j < 18; j++)
                    {
                        g.frame = M.At(0, .29f, -.38f) * M.X(F.Pi * .5f) * M.Y(F.Tau * j / 18);
                        g.Pipe(new V(0, -.19f, .375f), new V(.079f, 0, .409f), .01f, .01f, Black, 5);
                        g.Pipe(new V(.079f, 0, .409f), new V(0, .19f, .375f), .01f, .01f, Black, 5);
                        g.Dome(new V(0, -.211f, .32f), .015f, .018f, .015f, s.Trim, 6, 78);
                    }
                    break;
                case Role.Arbiter:
                    g.Pipe(new V(-.54f, .606f, -.2f), new V(.54f, .606f, -.2f), .018f, .018f, s.Trim, 6);
                    g.Pipe(new V(0, .23f, -.2f), new V(0, .8f, -.2f), .023f, .014f, s.Plate, 6);
                    for (int i = -1; i <= 1; i += 2)
                    {
                        V mid = new V(.536f * i, .607f, -.2f);
                        g.Dome(mid, .038f, .038f, .038f, s.Fire, 8, 180);
                        for (int k = -1; k <= 1; k += 2)
                            g.Pipe(mid, mid + new V(.128f * k, -.365f, 0), .007f, .007f, s.Trim, 5);
                        g.Pipe(mid - V.Up * .437f, mid - V.Up * .365f, .04f, .137f, s.Trim, 12);
                    }
                    break;
                case Role.Blades:
                case Role.Captain:
                    int qty = role == Role.Blades ? 5 : 3;
                    for (int i = 0; i < qty; i++)
                    {
                        float v = i / (float)(qty - 1) - .5f;
                        g.frame = M.At(0, .125f, -.226f) * M.Z(v * (role == Role.Blades ? 2.40f : 1.81f));
                        g.Box(0, .28f, 0, .049f, .935f, .053f, s.Base);
                        g.Box(0, .710f, 0, .139f, .023f, .092f, s.Trim, 48);
                        g.Box(0, .825f, 0, .034f, .212f, .035f, s.Plate);
                        for (int k = 0; k < 4; k++)
                            g.Ring(V.Up * (.76f + .045f * k), .021f, .005f, s.Fire, 130, 8);
                    }
                    break;
                case Role.Huntress:
                case Role.Volt:
                    for (int i = -1; i <= 1; i += 2)
                    {
                        g.frame = M.At(.23f * i, .367f, -.181f) * M.Z(-i * .21f);
                        g.Loft(s.Plate, 6, 0, new Band(-.55f, .041f, .043f), new Band(-.164f, .121f, .105f),
                            new Band(.016f, .112f, .092f), new Band(.348f, .058f, .067f), new Band(.58f, .003f, .006f));
                        for (int j = 0; j < 5; ++j)
                            g.Box(0, j * .053f - .186f, .089f, .119f, .018f, .032f, s.Fire, 189);
                        if (role == Role.Volt)
                        {
                            for (int j = 0; j < 4; j++)
                                g.Ring(V.Up * (.14f + j * .061f), .138f - j * .009f, .014f, s.Trim, 122, 14);
                        }
                    }
                    break;
                case Role.Herald:
                case Role.Frost:
                case Role.Eclipse:
                    int blades = role == Role.Frost ? 3 : 6;
                    for (int i = -1; i <= 1; i += 2)
                    {
                        for (int j = 0; j < blades; j++)
                        {
                            float k = j / (float)blades;
                            float height = (role == Role.Herald ? 1.14f : .71f) * (1 - k * .36f);
                            float angle = role == Role.Herald ? 1.3f + k * 1.28f : role == Role.Eclipse ? .65f + k * 1.54f : .49f + k * .64f;
                            g.frame = M.At(.144f * i, .33f, -.27f - .011f * j) * M.Z(-i * angle);
                            g.Loft(j % 2 == 0 ? s.Plate : F.Blend(s.Plate, s.Base, .27f), 4, 0,
                                new Band(0, .032f, .033f), new Band(height * .48f, .086f, .056f),
                                new Band(height - .12f, .045f, .022f), new Band(height, .003f, .002f, .046f, .083f * i));
                            g.Pipe(new V(0, height * .2f, .044f), new V(.078f * i, height, .049f), .013f, .002f, s.Fire, 5, 176);
                        }
                    }
                    break;
                case Role.Alchemist:
                    for (int i = -1; i <= 1; i += 2)
                    {
                        g.frame = M.At(.263f * i, .355f, -.218f) * M.Z(-i * .37f);
                        g.Loft(0x841935, 12, 80, new Band(-.486f, .091f, .091f), new Band(-.43f, .125f, .125f),
                            new Band(.206f, .125f, .125f), new Band(.258f, .071f, .071f));
                        for (int j = 0; j < 3; ++j)
                            g.Ring(V.Up * (-.39f + j * .282f), .125f, .021f, s.Trim, 30, 12);
                        g.Pipe(V.Up * .24f, V.Up * .364f, .063f, .043f, Black, 8);
                        g.Pipe(V.Up * .34f, new V(-.27f * i, .17f, .02f), .02f, .02f, s.Fire, 6, 134);
                    }
                    break;
                case Role.Binder:
                case Role.Revenant:
                    for (int i = -1; i <= 1; i += 2)
                    {
                        V shoulder = new V(.158f * i, .261f, -.22f);
                        V elbow = new V(.452f * i, .66f, -.33f);
                        V wrist = new V(.588f * i, .554f, .061f);
                        g.Pipe(shoulder, elbow, .081f, .073f, s.Plate);
                        g.Dome(elbow, .094f, .094f, .094f, s.Trim, 8);
                        g.Pipe(elbow, wrist, .086f, .045f, Black);
                        g.Dome(wrist, .085f, .082f, .101f, s.Plate, 8);
                        for (int j = -1; j <= 1; j++)
                        {
                            V claw = wrist + new V(.078f * j, .045f, .148f);
                            g.Pipe(wrist, claw, .034f, .02f, s.Trim, 6);
                            g.Pipe(claw, claw + new V(-.027f * j, -.108f, .068f), .019f, .003f, s.Fire, 5, 163);
                        }
                    }
                    break;
                case Role.Sentinel:
                case Role.Guard:
                    g.frame = M.At(.325f, .122f, -.258f) * M.Z(-.29f);
                    g.Loft(s.Plate, 6, 0, new Band(-.56f, .041f, .034f), new Band(-.28f, .266f, .075f),
                        new Band(.33f, .266f, .077f), new Band(.465f, .119f, .043f));
                    g.Box(0, .018f, -.079f, .05f, .81f, .039f, s.Trim, 62);
                    for (int j = 0; j < 4; j++)
                        g.Box(0, -.16f + j * .128f, -.098f, .399f, .031f, .03f, s.Fire, 120);
                    break;
                case Role.Brawler:
                case Role.Hound:
                    for (int i = -1; i <= 1; i += 2)
                    {
                        g.frame = M.At(.294f * i, .425f, -.021f) * M.Z(-i * .6f);
                        for (int j = 0; j < 4; j++)
                            g.Pipe(new V(0, -.04f, -.145f + j * .077f), new V(.082f * i, .182f - j * .021f, -.201f + j * .094f), .058f, .001f, s.Trim, 7, 36);
                    }
                    break;
            }
            return g.Vertices == 0 ? null : g.Build();
        }
    }
}
