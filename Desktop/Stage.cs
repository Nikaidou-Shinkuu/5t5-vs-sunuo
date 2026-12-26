using System;
using WarGod.Core;

namespace Night
{
    sealed class Stage : IDisposable
    {
        readonly ProgramFx sky = new ProgramFx(null, "sky.glsl");
        readonly ProgramFx world = new ProgramFx("world.vert.glsl", "world.frag.glsl");
        readonly ProgramFx post = new ProgramFx(null, "resolve.glsl");
        readonly Part blocks, plaza, terrace, ground, spires;
        Mat mat = R.LoadMaterialDefault();
        Shader original;
        Target buffer;
        public Camera camera;
        public V right, up, forward;
        int screenW, screenH;
        float time, impact, lens;
        bool title;
        public Mat Material
        {
            get
            {
                return mat;
            }
        }
        public Stage(ShinjukuEngine e)
        {
            original = mat.shader;
            mat.shader = world.shader;
            blocks = City();
            ground = Ground();
            terrace = Rooftop();
            plaza = Plaza(e);
            spires = Fence();
        }
        Part Ground()
        {
            var g = new Shape();
            g.Quad(new V(-90, 0, -90), new V(-90, 0, 90), new V(90, 0, 90), new V(90, 0, -90), 0x26364A);
            return g.Build();
        }
        static Part City()
        {
            var g = new Shape();
            var random = new Random(6847);
            int[] paint = { 0x223149, 0x1a2941, 0x2d3c59, 0x253548, 0x141c30, 0x253451 };
            int[] lights = { 0xffb68f, 0x8dc5e4, 0x8bcfff, 0x9ab5d7, 0xea7963, 0x61a9dd };
            for (int layer = 0; layer < 3; layer++)
            {
                int count = layer == 0 ? 26 : layer == 1 ? 40 : 55;
                for (int i = 0; i < count; i++)
                {
                    float angle = i * F.Tau / count + layer * .257f;
                    float r = 47 + layer * 29 + random.Random(0, 12);
                    float height = random.Random(6, 23) + layer * random.Random(1, 12);
                    if (i % 6 == 0)
                        height *= 1.52f;
                    float width = random.Random(6, 12), depth = random.Random(5, 11);
                    float top = height;
                    g.frame = M.Y(angle) * M.At(0, 0, -r);
                    int wall = paint[random.Next(paint.Length)];
                    g.Box(0, top * .5f - 3, 0, width, top + 6, depth, wall);
                    g.Box(0, top + .11f, 0, width + .17f, .23f, depth + .17f, 0x38425b);
                    g.Box(-.5f, top + .75f, 0, width * .56f, 1.4f, depth * .48f, wall);
                    if (i % 3 != 1)
                    {
                        g.Pipe(new V(0, top, 0), new V(0, top + 4, 0), .12f, .032f, 0x253043, 5);
                        g.Box(0, top + 4.05f, 0, .17f, .23f, .17f, 0xec392e, 220);
                    }
                    int win = lights[random.Next(lights.Length)];
                    if (layer == 2)
                        continue;
                    int cols = (int)width;
                    for (int k = 0; k < top / 1.38f; k++)
                    {
                        float yy = top - .8f - k * 1.38f;
                        bool stripe = random.Next(9) == 0;
                        int hue = random.Next(10) > 1 ? win : lights[random.Next(lights.Length)];
                        for (int j = 0; j < cols; j++)
                        {
                            if (!stripe && random.Next(10) < 6)
                                continue;
                            float xx = width * ((j + .5f) / cols - .5f);
                            float w = width / cols * .34f, v = stripe ? .11f : .235f, z = depth * .5f + .006f;
                            g.Quad(new V(xx - w, yy - v, z), new V(xx + w, yy - v, z), new V(xx + w, yy + v, z), new V(xx - w, yy + v, z),
                                hue, random.Next(95, 225));
                        }
                    }
                    if (i % 5 == 0)
                    {
                        float cx = width * .35f, cy = top * .65f, cz = depth * .5f + .14f;
                        int accent = i % 2 == 1 ? 0xe83652 : 0x1bc6e1;
                        g.Box(cx, cy, cz, 1.7f, 6.7f, .18f, 0x161a2d);
                        g.Box(cx - .8f, cy, cz + .1f, .085f, 6.6f, .055f, accent, 242);
                        for (int a = 0; a < 4; a++)
                        {
                            g.Box(cx, cy - 2.2f + a * 1.45f, cz + .102f, 1.05f, .74f, .045f, accent, 160);
                            g.Box(cx, cy - 2.2f + a * 1.45f, cz + .133f, .62f, .42f, .066f, 0x192d3a);
                        }
                    }
                }
            }
            // An open lattice communications mast.
            g.frame = M.At(-16, 0, -54);
            for (int i = 0; i < 9; i++)
            {
                float a = 5.2f - i * .5f, b = a - .5f, y = i * 4.4f;
                for (int j = -1; j <= 1; j += 2)
                {
                    int col = i % 2 == 0 ? 0xda4a32 : 0xc3c9d1;
                    g.Pipe(new V(j * a, y, 0), new V(j * b, y + 4.4f, 0), .26f, .22f, col, 5, 110);
                    g.Pipe(new V(j * a, y, 0), new V(-j * b, y + 4.4f, 0), .105f, .095f, col, 4, 95);
                }
                g.Box(0, y, 0, a * 2 + .4f, .28f, .5f, 0xe69575, 110);
            }
            g.Box(0, 30, 0, 6.5f, 1.6f, 3, 0xff8661, 190);
            g.Pipe(new V(0, 39, 0), new V(0, 48, 0), .56f, .06f, 0xf4583a, 6, 215);
            return g.Build();
        }
        static Part Rooftop()
        {
            var g = new Shape();
            for (int side = 0; side < 4; side++)
            {
                g.frame = M.Y(side * F.Pi / 2);
                g.Box(0, .1f, -6, 12, .20f, .3f, 0x263144);
                for (int j = -6; j <= 6; j++)
                    g.Box(j, .63f, -6, .055f, 1.05f, .055f, 0x435876);
                for (int i = 0; i < 3; ++i)
                    g.Box(0, .33f + i * .407f, -6, 12, .043f, .05f, 0x516781);
                g.Box(0, .12f, -5.82f, 12, .035f, .03f, 0xff5a3c, 182);
                g.Box(0, .003f, -5.16f, 11, .005f, .042f, 0xf9c278, 87);
            }
            return g.Build();
        }
        static Part Fence()
        {
            var g = new Shape();
            for (int i = 0; i < 72; i++)
            {
                g.frame = M.Y(i * F.Tau / 72) * M.At(0, 0, -31);
                g.Box(0, .75f, 0, .16f, 1.5f, .16f, 0x767b8a);
                g.Box(0, .65f, 0, 2.75f, .12f, .12f, 0x757e88);
                g.Box(0, 1.05f, 0, 2.75f, .12f, .12f, 0x757e88);
                g.Box(0, 1.15f, 0, 2.75f, .085f, .15f, 0xd5e3ed, 50);
            }
            var rng = new Random(1024);
            for (int j = 0; j < 78; j++)
            {
                float a = F.Tau * j / 78;
                float radius = rng.Random(39, 65);
                float height = rng.Random(3, 10);
                g.frame = M.Y(a) * M.At(0, 0, -radius);
                g.Pipe(V.Zero, V.Up * (height * .84f), .29f, .154f, 0x3b4350, 6);
                for (int k = 0; k < 4; k++)
                {
                    float y = height * (.21f + k * .164f), r = height * (.26f - k * .033f);
                    g.Pipe(V.Up * y, V.Up * (y + .35f * height), r, .024f, 0x224054, 8);
                    g.Pipe(V.Up * (y + .13f * height), V.Up * (y + .38f * height), r * .73f, .016f, 0xbacbdd, 8);
                }
            }
            for (int j = 0; j < 30; j++)
            {
                float a = F.Tau * j / 30;
                g.frame = M.Y(a) * M.At(0, 0, -rng.Random(66, 80));
                float h = rng.Random(9, 25);
                g.Pipe(V.Zero, V.Up * h, 21, .64f, 0x53667c, 8);
                g.Pipe(V.Up * (.59f * h), V.Up * (h + .63f), 9.52f, .12f, 0xa9c9dd, 8);
            }
            for (int j = 0; j < 12; j++)
            {
                g.frame = M.Y(F.Tau * j / 12) * M.At(0, 0, -30.88f);
                g.Box(0, 1.21f, .08f, .108f, 2.43f, .108f, 0x513c3f);
                g.Box(0, 2.64f, .08f, .4f, .56f, .4f, 0xffbd79, 217);
                g.Box(0, 2.94f, .08f, .59f, .066f, .59f, 0x69382c);
                g.Box(0, 3.01f, .08f, .56f, .116f, .56f, 0xe3e8ff, 58);
            }
            return g.Build();
        }
        static Part Plaza(ShinjukuEngine e)
        {
            var g = new Shape();
            Random rng = new Random(951);
            foreach (var pillar in e.pillars)
            {
                float r = pillar.r;
                g.frame = M.At(pillar.x, 0, pillar.z) * M.Y(rng.Random(-.55f, .55f));
                g.Loft(0x36405a, 7, 0, new Band(0, r, r), new Band(.32f, r * .97f, r * .97f), new Band(.47f, r * .8f, r * .78f));
                for (int j = 0; j < 7; j++)
                {
                    float a = F.Tau * j / 7;
                    float h = rng.Random(.47f, 1.5f), x = F.Sin(a) * .97f, z = F.Cos(a) * .98f;
                    g.Box(x, h * .5f + .36f, z, 1.1f, h, .92f, 0x46516b);
                    g.Box(x, h + .36f, z, 1.06f, .035f, .93f, 0x75849a);
                    if (j % 3 == 0)
                        g.Pipe(new V(x, h + .35f, z), new V(x + .21f, h + 1.1f, z + .11f), .034f, .033f, 0x9b6354, 5);
                }
                g.Ring(new V(0, .10f, 0), r + .04f, .024f, 0xec9566, 186, 30);
            }
            for (int i = 0; i < 58; i++)
            {
                g.frame = M.Y(i * F.Tau / 58) * M.At(0, 0, -31.6f);
                g.Box(0, .36f, 0, 3.365f, .72f, 1, 0x303d54);
                g.Box(0, .62f, .51f, 2.73f, .054f, .03f, i % 4 == 0 ? 0xfab466 : 0x5ec8ec, 215);
                for (int j = 0; j < 4; j++)
                {
                    float h = rng.Random(.3f, 1.6f);
                    g.Box(rng.Random(-2, 2), h * .5f, rng.Random(-7, -1), 1.3f, h, 1.4f, 0x293247);
                }
                if (i % 5 == 0)
                {
                    g.Box(0, 2.72f, -.9f, .13f, 5.44f, .13f, 0x5e6579);
                    g.Box(0, 5.52f, .02f, .14f, .18f, 2.24f, 0x60788a);
                    g.Box(0, 5.40f, .84f, .56f, .112f, 1.09f, 0xfad69d, 255);
                }
            }
            return g.Build();
        }
        public void Begin(Camera cam, float clock, bool menu, int chapter, bool roof, bool domain, float flash, int quality)
        {
            time = clock;
            title = menu;
            camera = cam;
            impact = flash;
            screenW = R.GetScreenWidth();
            screenH = R.GetScreenHeight();
            forward = (cam.target - cam.eye).Unit();
            right = V.Cross(forward, cam.up).Unit();
            up = V.Cross(right, forward);
            lens = (float)Math.Tan(cam.fov * .5f * F.Rad);
            float scale = quality == 0 ? .72f : quality == 2 ? 1.4f : 1;
            scale = Math.Min(scale, 2600f / Math.Max(1, screenW));
            int w = Math.Max(32, (int)(screenW * scale)), h = Math.Max(32, (int)(screenH * scale));
            if (buffer.tex.w != w || buffer.tex.h != h)
            {
                if (buffer.id != 0)
                    R.UnloadRenderTexture(buffer);
                buffer = R.LoadRenderTexture(w, h);
                R.SetTextureFilter(buffer.tex, 1);
            }
            V mist = menu ? new V(.43f, .15f, .19f) : chapter == 12 ? new V(.49f, .6f, .73f) :
                domain ? new V(.50f, .06f, .12f) : new V(.18f, .29f, .47f);
            if (!menu && !domain && chapter != 12)
            {
                if (chapter == 2 || chapter == 10)
                    mist = new V(.265f, .198f, .47f);
                if (chapter == 3 || chapter == 6)
                    mist = new V(.21f, .30f, .42f);
                if (chapter == 5 || chapter == 8)
                    mist = new V(.42f, .162f, .21f);
                if (chapter == 7 || chapter == 11)
                    mist = new V(.288f, .245f, .39f);
            }
            V edge = menu ? new V(1, .20f, .079f) : domain ? new V(1, .08f, .055f) : new V(.44f, .61f, 1);
            float heading = F.Atan(forward.x, -forward.z);
            V moon = menu ? new V(.701f, .612f, .299f) :
                new V(.72f - heading * .78f, .73f - forward.y * .84f, Math.Abs(heading) > 1.4f ? -1 : .104f);
            R.BeginTextureMode(buffer);
            R.ClearBackground(0x101829);
            sky.Set("clockTime", time);
            sky.Set("title", menu ? 1 : 0);
            sky.Set("mist", mist);
            sky.Set("accent", edge);
            sky.Set("moon", moon);
            sky.Set("viewport", new V(w, h, heading * .8f));
            R.BeginShaderMode(sky.shader);
            R.DrawRectangleRec(new Rect(0, 0, w, h), 0xffffff);
            R.EndShaderMode();
            R.BeginMode3D(camera);
            R.rlDisableBackfaceCulling();
            world.Set("clockTime", time);
            world.Set("eye", cam.eye);
            world.Set("mist", mist);
            world.Set("winter", chapter == 12 ? 1 : 0);
            world.Set("edgeColor", edge);
            world.Set("shrine", domain ? 1 : 0);
            world.Set("objectKind", 0);
            if (chapter != 12)
                blocks.Draw(mat, menu ? M.At(0, -22, 0) * M.Scale(1, .64f, 1) : M.At(0, -6, 0) * M.Scale(1, .73f, 1));
            if (chapter == 12)
                spires.Draw(mat, M.Id);
            else if (roof)
                terrace.Draw(mat, M.Id);
            else
                plaza.Draw(mat, M.Id);
            world.Set("objectKind", 1);
            ground.Draw(mat, roof ? M.Scale(.067f, 1, .067f) : M.Id);
            world.Set("objectKind", 2);
            world.Set("struck", 0f);
        }
        public void Flash(float amount)
        {
            world.Set("struck", amount);
        }
        public bool Project(V pos, out Vec result)
        {
            V d = pos - camera.eye;
            float z = V.Dot(d, forward);
            float k = screenH * .5f / (Math.Max(.05f, z) * lens);
            result = new Vec(screenW * .5f + k * V.Dot(d, right), screenH * .5f - k * V.Dot(d, up));
            return z > .06f;
        }
        public void End()
        {
            R.rlDrawRenderBatchActive();
            R.rlEnableBackfaceCulling();
            R.EndMode3D();
            R.EndTextureMode();
            post.Set("clockTime", time);
            post.Set("impact", F.Sat(impact));
            post.Set("title", title ? 1 : 0);
            post.Set("viewport", new V(buffer.tex.w, buffer.tex.h, 0));
            R.BeginShaderMode(post.shader);
            R.DrawTexturePro(buffer.tex, new Rect(0, 0, buffer.tex.w, -buffer.tex.h), new Rect(0, 0, screenW, screenH), new Vec(), 0, 0xffffff);
            R.EndShaderMode();
        }
        public void Dispose()
        {
            if (buffer.id != 0)
                R.UnloadRenderTexture(buffer);
            blocks.Dispose();
            ground.Dispose();
            terrace.Dispose();
            spires.Dispose();
            plaza.Dispose();
            mat.shader = original;
            R.UnloadMaterial(mat);
            sky.Dispose();
            world.Dispose();
            post.Dispose();
        }
    }
}
