using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.IO;

namespace Night
{
    sealed class Mixer : IDisposable
    {
        sealed class Track : IDisposable
        {
            GCHandle pin;
            Music music;
            bool valid;
            public Track(string id)
            {
                using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(id))
                using (var reader = new BinaryReader(stream))
                {
                    byte[] bytes = reader.ReadBytes((int)stream.Length);
                    pin = GCHandle.Alloc(bytes, GCHandleType.Pinned);
                    music = R.LoadMusicStreamFromMemory(".ogg", pin.AddrOfPinnedObject(), bytes.Length);
                    valid = R.IsMusicValid(music);
                    if (!valid)
                        throw new InvalidDataException("Music decode " + id);
                    music.loop = 1;
                    R.SetMusicVolume(music, 0);
                    R.PlayMusicStream(music);
                }
            }
            public void Update(float gain)
            {
                R.SetMusicVolume(music, gain);
                R.UpdateMusicStream(music);
            }
            public void Dispose()
            {
                if (valid)
                {
                    R.StopMusicStream(music);
                    R.UnloadMusicStream(music);
                    valid = false;
                }
                if (pin.IsAllocated)
                    pin.Free();
            }
        }
        Track menu, arena;
        bool active;
        float mix, volume;
        readonly Dictionary<string, Sound> sfx = new Dictionary<string, Sound>();
        readonly Random rnd = new Random(45);

#if VALIDATION
        readonly Dictionary<string, short[]> pcm = new Dictionary<string, short[]>();
        public float[] timeline;
        public int at = -1;
        public void WriteEffects(string path, int frames)
        {
            using (var file = new BinaryWriter(File.Create(path)))
                for (int i = 0; i < frames * 1470; i++)
                    file.Write((short)(Math.Tanh(timeline[i]) * 29500));
        }
#endif

        public Mixer()
        {
            try
            {
                R.InitAudioDevice();
                active = R.IsAudioDeviceReady();
                if (!active)
                {
                    Entry.Log("No audio output. Continuing silently.");
                    return;
                }
                menu = new Track("night_menu.ogg");
                arena = new Track("night_arena.ogg");
                // Per-event transients, impacts, swishes and interface clicks.
                Effect("select", .058f, 1220, 850, .09f, .22f);
                Effect("accept", .16f, 380, 95, .36f, .38f);
                Effect("blip", .078f, 610, 410, .10f, .23f);
                Effect("dash", .25f, 170, 40, .96f, .42f);
                Effect("jjk_slash", .17f, 1850, 195, .86f, .52f);
                Effect("jjk_world_slash", .87f, 1730, 52, .63f, .70f);
                Effect("hit", .19f, 174, 45, .56f, .63f);
                Effect("heavyhit", .36f, 149, 32, .43f, .72f);
                Effect("hurt", .23f, 235, 64, .27f, .62f);
                Effect("block", .23f, 1810, 1265, .29f, .43f);
                Effect("explode", .85f, 100, 34, .71f, .71f);
                Effect("heal", .46f, 560, 1680, .075f, .19f);
                Effect("jjk_domain", 1.03f, 162, 34, .26f, .69f);
                Effect("jjk_wheel", .48f, 1320, 885, .35f, .29f);
                Effect("jjk_fuga", .66f, 496, 62, .79f, .68f);
                Effect("jjk_black_flash", .65f, 211, 38, .55f, .72f);
                Effect("jjk_blue", .45f, 177, 520, .28f, .27f);
                Effect("lightning", .39f, 1100, 81, .84f, .46f);
                Entry.Log("Sound ready, " + sfx.Count + " effects, 2 streams.");
            }
            catch (Exception e) { Entry.Log("Audio unavailable " + e.Message); Dispose(); }
        }
        void Effect(string id, float seconds, float f0, float f1, float noise, float gain)
        {
            const int rate = 44100;
            int n = (int)(seconds * rate);
            var samples = new short[n];
            float phase = 0, lp = 0;
            for (int i = 0; i < n; i++)
            {
                float u = i / (float)n, envelope = F.Sat(i / (.004f * rate)) * (float)Math.Pow(1 - u, 2.35f);
                float hz = f1 + (f0 - f1) * (float)Math.Exp(-6 * u);
                phase += F.Tau * hz / rate;
                lp = F.Mix(lp, rnd.Random(-1, 1), .07f + .25f * (1 - u));
                float sound = (F.Sin(phase) + .26f * F.Sin(2.04f * phase)) * (1 - noise) + lp * noise * 2.15f;
                samples[i] = (short)(F.Clamp(sound * envelope * gain, -.93f, .93f) * 32767);
            }
#if VALIDATION
            pcm[id] = samples;
#endif
            var pin = GCHandle.Alloc(samples, GCHandleType.Pinned);
            try
            {
                var sound = R.LoadSoundFromWave(new Wave { frames = (uint)n, sampleRate = rate, bits = 16, channels = 1, data = pin.AddrOfPinnedObject() });
                if (R.IsSoundValid(sound))
                    sfx[id] = sound;
            }
            finally { pin.Free(); }
        }
        public void Update(float dt, bool fighting, bool dim, Options options)
        {
            if (!active)
                return;
            mix = F.Mix(mix, fighting ? 1 : 0, F.Damp(dt, 4));
            float gain = Entry.Headless ? 0 : options.Master * .01f;
            volume = gain * options.Sfx * .01f;
            float music = gain * options.Bgm * .01f * (dim ? .37f : 1);
            menu.Update((1 - mix) * music * .95f);
            arena.Update(mix * music * .74f);
        }
        public void Play(string id, float pitch = 1)
        {
            if (!active || string.IsNullOrEmpty(id))
                return;
            Sound sound;
            if (!sfx.TryGetValue(id, out sound))
            {
                string key;
                switch (id)
                {
                    case "perfect_dodge":
                    case "magic":
                    case "formup":
                        key = "heal";
                        break;
                    case "dark":
                    case "jjk_purple":
                        key = "jjk_domain";
                        break;
                    case "changsha_fire":
                    case "jjk_red":
                        key = "jjk_fuga";
                        break;
                    case "lock_on":
                    case "jjk_infinity":
                        key = "blip";
                        break;
                    default:
                        key = "hit";
                        break;
                }
                if (!sfx.TryGetValue(key, out sound))
                    return;
                id = key;
            }
#if VALIDATION
            if (at >= 0 && timeline != null)
            {
                short[] clip = pcm[id];
                for (int k = 0; at + k < timeline.Length && k * pitch < clip.Length; k++)
                    timeline[at + k] += clip[(int)(k * pitch)] / 32768f;
            }
#endif
            R.SetSoundVolume(sound, volume);
            R.SetSoundPitch(sound, F.Clamp(pitch, .55f, 1.88f));
            R.PlaySound(sound);
        }
        public void Dispose()
        {
            if (!active)
                return;
            if (menu != null)
                menu.Dispose();
            if (arena != null)
                arena.Dispose();
            foreach (var snd in sfx.Values)
                R.UnloadSound(snd);
            R.CloseAudioDevice();
            active = false;
        }
    }
}
