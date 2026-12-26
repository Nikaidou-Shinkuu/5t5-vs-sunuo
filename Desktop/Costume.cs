using System;

namespace Night
{
    // Original modular costumes. Each joint has its own local pivot. Positive Z
    // faces the opponent, metres are shared with the combat simulation.
    enum Role
    {
        Ronin, Frost, Volt, Brawler, Arbiter, Blades, Huntress, Captain, Drum, Binder, Alchemist, Guard, Eclipse, Herald, Hound, Sentinel, Revenant
    }
    enum Weapon
    {
        None, Saber, Spear, Gavel, Staff, Gauntlet, Greatsword, Halberd
    }
    sealed class Suit
    {
        public string Name;
        public int Base, Plate, Trim, Sash, Fire, Helm;
        public Weapon Weapon;
        public float Scale, Width;
        Suit(string name, int cloth, int plate, int trim, int sash, int glow, int helmet, Weapon weapon, float size = 1, float width = 1)
        {
            Name = name;
            Base = cloth;
            Plate = plate;
            Trim = trim;
            Sash = sash;
            Fire = glow;
            Helm = helmet;
            Weapon = weapon;
            Scale = size;
            Width = width;
        }
        public static readonly Suit[] All ={
            new Suit("夜行",0x121520,0x27303c,0xe8ae65,0xcb1b19,0xff672d,0,Weapon.Saber),
            new Suit("霜卫",0x18304e,0xc3d9e4,0x6bacc7,0x297ba8,0x4de9fc,1,Weapon.Staff,1.06f,.96f),
            new Suit("雷骑",0x1a1e37,0x5756af,0xc2b0fc,0x293c78,0x797eff,2,Weapon.Spear,1.05f),
            new Suit("赤拳",0x362631,0xa1322b,0xf0956b,0xcf3523,0xfb4c29,3,Weapon.Gauntlet,.99f,1.14f),
            new Suit("执衡",0x272335,0x4d4051,0xeec165,0x8a4933,0xffbd4b,4,Weapon.Gavel,1.04f),
            new Suit("双锋",0x092729,0x2b8889,0x8bf8da,0x136053,0x49ffdc,5,Weapon.Greatsword,1.01f,.93f),
            new Suit("绯刃",0x241429,0x9d2b52,0xf391ab,0xaf2957,0xfe489b,6,Weapon.Saber,.96f,.86f),
            new Suit("守门人",0x151a27,0x425572,0xd2b799,0x224169,0xffce7b,0,Weapon.Greatsword,1.08f,1.05f),
            new Suit("战鼓",0x2b1e21,0xb35a36,0xffc464,0x7c3230,0xffca67,4,Weapon.Gauntlet,1.08f,1.27f),
            new Suit("缚灵",0x2d1526,0x8f476c,0xe59589,0xac4180,0xff70be,6,Weapon.Staff,1.03f,.93f),
            new Suit("血铸",0x1e141d,0x692538,0xdbab89,0x8d1d2d,0xff2843,5,Weapon.Spear,1.04f),
            new Suit("铁掌",0x14212c,0x396777,0xc0e1e6,0x00939d,0x3bd9f2,3,Weapon.Gauntlet,1.13f,1.32f),
            new Suit("蚀月",0x211c36,0x8d7eb6,0xc9bfff,0x6244a2,0xc276ff,2,Weapon.Halberd,1.12f),
            new Suit("司光",0x795b46,0xfbf0cc,0xe4ae56,0xdd6c27,0xffd767,7,Weapon.Spear,1.02f,.91f),
            new Suit("铜兽",0x422417,0xbf813e,0xfddf88,0x603217,0xffda67,6,Weapon.Gauntlet,.88f,1.25f),
            new Suit("玄甲",0x233233,0x557170,0xf1c68c,0x926529,0xffc24f,4,Weapon.Halberd,1.27f,1.23f),
            new Suit("行刑者",0x211827,0x633761,0xb276b7,0x39214e,0xcf56fb,5,Weapon.None,1.4f,1.38f)
        };
    }

    sealed partial class Fighter : IDisposable
    {
        const int Black = 0x0b0f18, Steel = 0x46516a, Silver = 0xbec8d2;
        readonly Suit s;
        readonly Role role;
        readonly Part head, body, hip, arm, glove, boot, thigh, shoulder, blade, flap, scarf, tail;
        readonly Part crest, gear;
        public Fighter(Role id)
        {
            role = id;
            s = Suit.All[(int)id];
            head = Mask();
            body = Jacket();
            hip = Waist();
            gear = Equipment();
            arm = Sleeve();
            glove = Gauntlet();
            thigh = Leg();
            boot = Shin();
            shoulder = Shoulder();
            blade = Forge();
            flap = Skirt();
            scarf = Ribbon(false);
            tail = Ribbon(true);
            if (s.Helm == 1 || s.Helm == 7 || role == Role.Sentinel)
                crest = Halo();
        }
        public void Dispose()
        {
            foreach (Part p in new[] { head, body, hip, arm, glove, boot, thigh, shoulder, blade, flap, scarf, tail, crest, gear })
                if (p != null)
                    p.Dispose();
        }
        Part Mask()
        {
            var g = new Shape();
            g.Loft(Black, 16, 0, new Band(-.145f, .052f, .072f, .026f), new Band(-.078f, .118f, .122f),
                new Band(.052f, .145f, .14f), new Band(.135f, .12f, .119f, -.01f), new Band(.18f, .06f, .061f, -.01f));
            int mask = role == Role.Ronin ? 0xe5d2b4 : s.Plate;
            for (int k = -1; k <= 1; k += 2)
            {
                float t = k;
                // Hollow eye sockets and folded cheek plates.
                V nose = new V(0, -.013f, .174f), ridge = new V(.018f * t, .019f, .16f), outer = new V(.117f * t, .071f, .104f);
                V cheek = new V(.098f * t, -.054f, .121f), chin = new V(.022f * t, -.14f, .123f);
                g.Tri(nose, cheek, chin, mask);
                g.Tri(nose, new V(.11f * t, .032f, .107f), cheek, mask);
                g.Quad(chin, cheek, new V(.125f * t, -.012f, .02f), new V(.046f * t, -.15f, .057f), s.Plate);
                g.Tri(nose, ridge, new V(.012f * t, .077f, .149f), s.Trim);
                g.Quad(ridge, outer, new V(.122f * t, .123f, .062f), new V(0, .154f, .12f), mask);
                g.Quad(ridge, outer, new V(.113f * t, .028f, .12f), new V(.023f * t, -.003f, .155f), Black);
                g.Tri(new V(.021f * t, .007f, .166f), new V(.103f * t, .044f, .124f), new V(.052f * t, .002f, .155f), s.Fire, 255);
                g.Pipe(new V(.036f * t, -.013f, .157f), new V(.105f * t, .017f, .117f), .008f, .002f, s.Sash, 6, 68);
                g.Pipe(new V(.04f * t, -.132f, .115f), new V(.062f * t, -.045f, .166f), .017f, .001f, s.Trim, 6, 51);
                g.Pipe(new V(.137f * t, -.03f, -.006f), new V(.137f * t, -.153f, .008f), .007f, .006f, s.Trim, 6);
                g.Pipe(new V(.137f * t, -.108f, .008f), new V(.14f * t, -.227f, .003f), .015f, .004f, s.Sash, 5);
                g.Dome(new V(.135f * t, -.012f, 0), .019f, .03f, .03f, s.Trim, 8);
                if (s.Helm == 2 || s.Helm == 3 || s.Helm == 4 || s.Helm == 6)
                {
                    float r = s.Helm == 6 ? .33f : .22f;
                    V baseP = new V(.102f * t, .08f, .04f), mid = new V(t * r, .153f, .02f), tip = new V(t * (s.Helm == 3 ? r + .08f : r * .89f), s.Helm == 4 ? .41f : .274f, -.05f);
                    g.Pipe(baseP, mid, .055f, .032f, s.Plate, 7);
                    g.Pipe(mid, tip, .033f, .001f, s.Trim, 7, 60);
                    g.Pipe(V.Mix(baseP, mid, .25f), V.Mix(baseP, mid, .36f), .055f, .05f, s.Fire, 7, 185);
                }
            }
            g.Loft(Black, 8, 0, new Band(-.132f, .029f, .021f, .119f), new Band(-.07f, .072f, .026f, .136f), new Band(-.034f, .042f, .027f, .145f));
            for (int i = -2; i <= 2; i++)
                g.Box(i * .015f, -.08f, .161f - .007f * Math.Abs(i), .005f, .042f, .006f, s.Trim, 64);
            g.Pipe(new V(0, .043f, .151f), new V(0, .149f, .122f), .011f, .019f, s.Fire, 4, 225);
            if (s.Helm == 0)
            {
                // Lacquered travelling hat, copper ribs and a scalloped, layered brim.
                g.frame = M.At(0, .072f, 0) * M.X(.092f) * M.Z(-.063f);
                g.Loft(Black, 40, 0, new Band(0, .39f, .39f), new Band(.015f, .399f, .399f),
                    new Band(.108f, .168f, .168f), new Band(.183f, .068f, .068f), new Band(.195f, .038f, .038f));
                g.Ring(new V(0, .008f, 0), .397f, .0048f, s.Trim, 64, 48);
                g.Ring(new V(0, .034f, 0), .354f, .0028f, s.Sash, 120, 48);
                g.Ring(new V(0, .11f, 0), .168f, .008f, s.Sash, 42, 36);
                for (int j = 0; j < 24; ++j)
                {
                    V dir = V.Heading(j * F.Tau / 24);
                    g.Pipe(dir * .39f + V.Up * .016f, dir * .164f + V.Up * .112f, .0032f, .0029f, j % 4 == 0 ? s.Trim : Steel, 4);
                }
                g.Dome(new V(0, .191f, 0), .047f, .019f, .047f, s.Trim, 10, 46);
            }
            else
            {
                g.Loft(s.Plate, 12, 0, new Band(.066f, .167f, .16f, -.02f), new Band(.154f, .139f, .127f, -.023f), new Band(.196f, .069f, .08f, -.026f));
                for (int k = -1; k <= 1; k += 2)
                {
                    float h = s.Helm == 1 ? .18f : .13f;
                    g.Pipe(new V(k * .093f, .077f, .119f), new V(k * .21f, h, -.14f), .041f, .001f, s.Trim, 6, 54);
                    g.Pipe(new V(k * .155f, .094f, -.08f), new V(k * .186f, -.161f, -.139f), .046f, .015f, s.Plate, 6);
                }
                if (s.Helm == 5 || s.Helm == 1 || s.Helm == 6)
                    for (int a = 0; a < 7; a++)
                        g.Pipe(new V(.014f * (a - 3), .125f, -.02f),
                        new V(.055f * (a - 3), .35f - Math.Abs(a - 3) * .028f, -.21f), .042f, .003f, s.Sash, 6, 44);
            }
            return g.Build();
        }
        Part Jacket()
        {
            var g = new Shape();
            g.Loft(s.Base, 12, 0, new Band(-.04f, .156f, .126f), new Band(.11f, .149f, .113f),
                new Band(.255f, .196f, .128f), new Band(.385f, .233f, .149f), new Band(.443f, .172f, .099f), new Band(.477f, .08f, .081f));
            g.Loft(Black, 12, 0, new Band(.42f, .09f, .094f), new Band(.574f, .079f, .08f));
            for (int j = 0; j < 4; j++)
            {
                float w = .164f + j * .017f, d = .126f + j * .009f, y = .10f + j * .072f;
                g.Loft(j % 2 == 0 ? s.Plate : F.Blend(s.Plate, Black, .22f), 10, 0,
                    new Band(y, w + .014f, d + .01f), new Band(y + .071f, w, d), new Band(y + .082f, w - .009f, d - .01f));
                g.Loft(j == 3 ? s.Trim : Steel, 10, j == 3 ? 36 : 0, new Band(y, w + .015f, d + .012f), new Band(y + .006f, w + .015f, d + .012f));
            }
            for (int k = -1; k <= 1; k += 2)
            {
                float side = k;
                V a = new V(side * .181f, .436f, .094f), b = new V(side * .022f, .284f, .178f);
                g.Pipe(a, b, .035f, .027f, Black);
                g.Pipe(a + V.Front * .027f, b + V.Front * .027f, .008f, .007f, s.Trim, 6, 27);
                g.Pipe(new V(side * .182f, .412f, -.08f), new V(-side * .125f, .105f, -.119f), .024f, .024f, 0x573026, 6);
                for (int j = 0; j < 4; j++)
                    g.Dome(new V(k * (.109f + j * .015f), .13f + .07f * j, .113f + .006f * j), .012f, .012f, .012f, s.Trim, 6, 32);
            }
            g.frame = M.At(0, .296f, .194f) * M.Z(.785f);
            g.Box(0, 0, 0, .097f, .097f, .039f, s.Trim, 50);
            g.Box(0, 0, .022f, .072f, .072f, .025f, Black);
            g.Box(0, 0, .038f, .039f, .039f, .014f, s.Fire, 252);
            g.frame = M.At(0, .281f, -.168f) * M.X(F.Pi * .5f);
            g.Ring(V.Zero, .105f, .011f, s.Trim, 100, 24);
            for (int i = -1; i <= 1; i++)
                g.Box(i * .037f, 0, 0, .015f, .02f, .14f - Math.Abs(i) * .052f, s.Fire, 212);
            g.frame = M.At(0, .432f, 0) * M.Z(.112f);
            g.Loft(s.Sash, 14, 22, new Band(-.063f, .171f, .145f), new Band(-.019f, .213f, .175f),
                new Band(.053f, .18f, .155f), new Band(.089f, .145f, .131f));
            g.frame = M.At(0, .44f, 0) * M.Z(-.22f);
            g.Loft(F.Blend(s.Sash, 0xfa6449, .19f), 14, 9, new Band(-.013f, .212f, .167f), new Band(.018f, .217f, .165f), new Band(.052f, .179f, .152f));
            return g.Build();
        }
        Part Waist()
        {
            var g = new Shape();
            g.Loft(s.Base, 14, 0, new Band(-.151f, .209f, .134f), new Band(-.071f, .205f, .157f), new Band(.064f, .166f, .129f));
            g.Loft(0x39241e, 12, 0, new Band(-.04f, .199f, .16f), new Band(.045f, .189f, .155f));
            for (int j = -1; j <= 1; j++)
            {
                g.Ring(new V(0, .018f * j, 0), .185f, .013f, j == 0 ? s.Trim : s.Sash, 41, 24);
            }
            g.Box(0, 0, .18f, .136f, .092f, .037f, s.Trim);
            g.Box(0, 0, .206f, .105f, .066f, .02f, Black);
            g.Box(0, 0, .217f, .044f, .041f, .02f, s.Fire, 227);
            for (int k = -1; k <= 1; k += 2)
                g.Box(.191f * k, -.05f, -.071f, .085f, .139f, .13f, s.Plate);
            return g.Build();
        }
        Part Sleeve()
        {
            var g = new Shape();
            g.Loft(s.Base, 10, 0, new Band(-.321f, .069f, .071f), new Band(-.21f, .095f, .098f), new Band(-.18f, .091f, .09f),
                new Band(-.068f, .099f, .105f), new Band(.019f, .083f, .083f));
            for (int i = 0; i < 3; i++)
                g.Ring(V.Up * (-.197f - i * .033f), .083f - i * .006f, .012f, i == 0 ? s.Sash : Steel, 6, 12);
            return g.Build();
        }
        Part Shoulder()
        {
            var g = new Shape();
            for (int i = 0; i < 3; i++)
            {
                float y = .013f - i * .056f;
                g.Loft(i == 0 ? s.Plate : F.Blend(s.Plate, Black, i * .143f), 10, 0, new Band(y - .037f, .149f, .157f),
                    new Band(y + .018f, .134f, .137f), new Band(y + .054f, .087f, .094f));
                g.Loft(i == 0 ? s.Trim : Steel, 10, 34, new Band(y - .043f, .15f, .158f), new Band(y - .032f, .15f, .158f));
                for (int j = -1; j <= 1; j += 2)
                    g.Dome(new V(.047f * j, y, .143f), .007f, .009f, .009f, s.Trim, 6, 60);
            }
            if (s.Helm == 3 || s.Helm == 4)
                g.Pipe(V.Up * .025f, V.Up * .18f, .084f, .001f, s.Trim, 6);
            return g.Build();
        }
        Part Gauntlet()
        {
            var g = new Shape();
            float r = s.Weapon == Weapon.Gauntlet ? .119f : .077f;
            g.Loft(s.Plate, 9, 0, new Band(-.28f, .065f, .069f), new Band(-.238f, r, r), new Band(-.086f, r * 1.16f, r * 1.16f), new Band(-.03f, r, r), new Band(0, .066f, .066f));
            for (int i = 0; i < 3; i++)
            {
                g.Ring(V.Up * (-.068f - i * .079f), r * (1.15f - i * .072f), .011f, i == 2 ? s.Trim : Black, 0, 12);
                g.Box(0, -.095f - i * .047f, r * 1.09f, .048f, .012f, .01f, s.Fire, 224);
            }
            g.Dome(new V(0, -.312f, 0), .067f, .083f, .069f, Black, 10);
            for (int j = 0; j < 4; j++)
            {
                g.Box(0, -.345f, .047f - .028f * j, .11f, .052f, .026f, s.Plate);
                g.Box(0, -.333f, .047f - .028f * j, .113f, .013f, .02f, s.Trim, 35);
            }
            g.Dome(new V(.043f, -.31f, .055f), .026f, .051f, .025f, Black, 8);
            return g.Build();
        }
        Part Leg()
        {
            var g = new Shape();
            g.Loft(s.Base, 10, 0, new Band(-.465f, .077f, .079f), new Band(-.38f, .109f, .127f), new Band(-.31f, .108f, .1f),
                new Band(-.224f, .121f, .132f), new Band(-.068f, .128f, .139f), new Band(.016f, .097f, .103f));
            g.Loft(s.Plate, 10, 0, new Band(-.368f, .116f, .127f), new Band(-.31f, .118f, .132f));
            return g.Build();
        }
        Part Shin()
        {
            var g = new Shape();
            g.Loft(Black, 10, 0, new Band(-.403f, .063f, .082f), new Band(-.296f, .064f, .069f),
                new Band(-.124f, .085f, .097f, -.013f), new Band(.013f, .077f, .076f));
            for (int i = 0; i < 4; i++)
            {
                float y = -.123f - i * .055f;
                g.Loft(s.Plate, 9, 0, new Band(y - .044f, .09f - i * .004f, .104f - i * .006f),
                    new Band(y + .012f, .089f - i * .004f, .103f - i * .006f));
                g.Ring(V.Up * (y - .032f), .095f - i * .005f, .006f, i % 2 == 0 ? s.Trim : Black, 16, 12);
            }
            g.Dome(new V(0, 0, .052f), .099f, .113f, .069f, s.Plate, 10);
            g.Dome(new V(0, .006f, .106f), .041f, .044f, .022f, s.Trim, 8, 35);
            g.Loft(Black, 10, 0, new Band(-.46f, .086f, .154f, .065f), new Band(-.42f, .084f, .157f, .065f), new Band(-.366f, .075f, .117f, .034f), new Band(-.302f, .062f, .06f));
            g.Box(0, -.406f, .132f, .159f, .053f, .113f, s.Plate);
            g.Box(0, -.432f, .139f, .157f, .014f, .12f, s.Trim);
            return g.Build();
        }
        Part Skirt()
        {
            var g = new Shape();
            for (int i = 0; i < 5; i++)
            {
                float y = -.071f * i, d = .039f * i;
                g.Quad(new V(-.092f, y - .079f, d + .05f), new V(.092f, y - .079f, d + .05f), new V(.073f, y + .018f, d), new V(-.073f, y + .018f, d),
                    i % 2 == 0 ? s.Plate : F.Blend(s.Plate, Black, .31f));
                g.Box(0, y - .077f, d + .054f, .184f, .009f, .01f, i == 4 ? s.Trim : Black);
                g.Box(0, y - .052f, d + .039f, .017f, .046f, .017f, s.Sash, 43);
            }
            return g.Build();
        }
        Part Ribbon(bool torn)
        {
            var g = new Shape();
            float w = torn ? .07f : .088f;
            int col = F.Blend(s.Sash, 0xf84533, role == Role.Ronin ? .21f : 0f);
            V v0 = new V(0, w, .01f), v1 = new V(.272f, torn ? .042f : w, -.006f);
            V v2 = new V(.272f, -w, .014f), v3 = new V(0, -w, 0);
            V center = new V(.27f, 0, .032f);
            g.Quad(v0, v1, center, new V(0, 0, .036f), col, 42);
            g.Quad(new V(0, 0, .036f), center, v2, v3, s.Sash, 23);
            g.Pipe(v0, v1, .005f, .003f, s.Trim, 4, 74);
            if (torn)
            {
                g.Tri(v1, center, new V(.447f, .078f, .011f), col, 48);
                g.Tri(center, v2, new V(.36f, -.06f, .01f), s.Sash, 21);
            }
            return g.Build();
        }
        Part Halo()
        {
            var g = new Shape();
            for (int i = 0; i < 2; ++i)
                g.Ring(V.Zero, .51f + i * .035f, .008f, s.Trim, 184, 48);
            for (int j = 0; j < 12; j++)
            {
                g.frame = M.Y(F.Tau * j / 12);
                g.Pipe(V.Front * .462f, V.Front * (s.Helm == 7 ? .764f : .629f), .042f, .001f, s.Fire, 5, 245);
            }
            return g.Build();
        }
        Part Forge()
        {
            if (s.Weapon == Weapon.None || s.Weapon == Weapon.Gauntlet)
                return null;
            var g = new Shape();
            float start = s.Weapon == Weapon.Saber || s.Weapon == Weapon.Greatsword ? -.245f : -.91f;
            g.Pipe(V.Up * start, V.Up * .26f, .023f, .024f, Black, 10);
            for (int i = 0; i < 13; i++)
                g.Ring(V.Up * (-.203f + .03f * i), .025f, .005f, i % 3 == 0 ? s.Trim : s.Sash, 19, 8);
            g.Pipe(V.Up * (start - .026f), V.Up * start, .028f, .029f, s.Trim, 8, 60);
            if (s.Weapon == Weapon.Saber || s.Weapon == Weapon.Greatsword)
            {
                g.Pipe(V.Up * .167f, V.Up * .197f, .094f, .094f, s.Trim, 10, 25);
                g.Pipe(V.Up * .178f, V.Up * .186f, .099f, .099f, Black, 10);
                float width = s.Weapon == Weapon.Saber ? .043f : .089f;
                float len = s.Weapon == Weapon.Saber ? 1.15f : 1.34f;
                V a = new V(-width, .2f, 0), b = new V(width, .2f, 0), c = new V(width * .35f, len, 0), d = new V(-width * 1.14f, len - .12f, 0);
                g.Quad(a, b, c, d, Silver, 61);
                g.Tri(a, new V(.012f, .2f, .007f), d, Steel);
                g.Pipe(b, c, .005f, .002f, s.Fire, 5, 238);
                g.Pipe(a, d, .008f, .003f, s.Trim, 5, 100);
            }
            else
            {
                g.Pipe(V.Up * .192f, V.Up * .983f, .031f, .026f, s.Plate, 8);
                if (s.Weapon == Weapon.Gavel)
                {
                    g.Pipe(new V(-.25f, .905f, 0), new V(.25f, .905f, 0), .142f, .142f, s.Plate, 10);
                    for (int k = -1; k <= 1; k += 2)
                        g.Pipe(new V(.195f * k, .905f, 0), new V(.235f * k, .905f, 0), .153f, .153f, s.Trim, 10, 83);
                }
                else if (s.Weapon == Weapon.Staff)
                {
                    g.frame = M.At(0, 1, 0) * M.X(F.Pi / 2);
                    g.Ring(V.Zero, .153f, .016f, s.Trim, 75);
                    g.Dome(V.Zero, .089f, .086f, .089f, s.Fire, 12, 255);
                }
                else
                {
                    g.Pipe(V.Up * .952f, V.Up * 1.35f, .085f, .001f, s.Trim, 6, 150);
                    for (int k = -1; k <= 1; k += 2)
                        g.Pipe(V.Up * .878f, new V(.157f * k, 1.12f, 0), .044f, .003f, s.Fire, 6, 212);
                }
            }
            return g.Build();
        }
    }
}
