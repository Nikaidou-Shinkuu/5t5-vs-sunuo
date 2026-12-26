// Multi-channel Unity AudioManager with highest-priority preloaded Death BGM,
// Lecturer BGM, Boss BGM, procedural PCM SFX (combo pitch scaling), ambient bed & 3 volume sliders.
using System.Collections.Generic;
using UnityEngine;

namespace WarGod.Runtime
{
    public class AudioGainFilter : MonoBehaviour
    {
        public float gain = 1f;

        private void OnAudioFilterRead(float[] data, int channels)
        {
            float g = gain;
            if (g <= 1.001f) return;
            for (int i = 0; i < data.Length; i++)
            {
                float s = data[i] * g;
                float a = s >= 0f ? s : -s;
                if (a > 0.78f)
                {
                    float excess = a - 0.78f;
                    float shaped = 0.78f + (0.20f * excess) / (0.20f + excess);
                    s = s >= 0f ? shaped : -shaped;
                }
                data[i] = s;
            }
        }
    }

    public class AudioManager : MonoBehaviour
    {
        private AudioSource _bgmSource;
        private AudioGainFilter _bgmGain;
        private AudioSource _deathSource;
        private AudioSource _ambSource;
        private AudioSource[] _sfxPool;
        private AudioSource[] _sfx3dPool;
        private int _sfxCursor, _sfx3dCursor;

        private AudioClip _lecturerClip, _bossClip, _deathClip, _exploreClip;
        private readonly Dictionary<string, AudioClip> _sfxClips = new Dictionary<string, AudioClip>();

        public bool musicOn = true;
        public float volMaster = 1f, volBgm = 1f, volSfx = 1f;
        public bool isDeathPlaying;
        private string _activeSong = "";
        private string _ambZone = "none";

        private static readonly HashSet<string> BossSongs = new HashSet<string> { "boss", "butcher", "priest", "endless_boss", "shinjuku_boss" };

        public void Init()
        {
            volMaster = Mathf.Clamp01(PlayerPrefs.GetFloat("wgb_vol_master", 1f));
            volBgm = Mathf.Clamp01(PlayerPrefs.GetFloat("wgb_vol_bgm", 1f));
            volSfx = Mathf.Clamp01(PlayerPrefs.GetFloat("wgb_vol_sfx", 1f));

            GameObject bgmGo = new GameObject("BgmChannel");
            bgmGo.transform.SetParent(transform, false);
            _bgmSource = bgmGo.AddComponent<AudioSource>();
            _bgmSource.loop = true; _bgmSource.playOnAwake = false; _bgmSource.spatialBlend = 0f;
            _bgmGain = bgmGo.AddComponent<AudioGainFilter>();

            _deathSource = gameObject.AddComponent<AudioSource>();
            _deathSource.loop = false; _deathSource.playOnAwake = false; _deathSource.spatialBlend = 0f; _deathSource.priority = 0;

            _ambSource = gameObject.AddComponent<AudioSource>();
            _ambSource.loop = true; _ambSource.playOnAwake = false; _ambSource.spatialBlend = 0f;
            _ambSource.clip = MakeNoiseClip("amb", 2.0f, 0.25f);

            _sfxPool = new AudioSource[8];
            for (int i = 0; i < _sfxPool.Length; i++)
            {
                AudioSource s = gameObject.AddComponent<AudioSource>();
                s.playOnAwake = false; s.spatialBlend = 0f;
                _sfxPool[i] = s;
            }

            _sfx3dPool = new AudioSource[8];
            for (int i = 0; i < _sfx3dPool.Length; i++)
            {
                GameObject sGo = new GameObject("Sfx3D_" + i);
                sGo.transform.SetParent(transform, false);
                AudioSource s = sGo.AddComponent<AudioSource>();
                s.playOnAwake = false; s.spatialBlend = 0.85f;
                s.minDistance = 4f; s.maxDistance = 36f;
                s.rolloffMode = AudioRolloffMode.Logarithmic;
                _sfx3dPool[i] = s;
            }

            _lecturerClip = Resources.Load<AudioClip>("Audio/lecturer_bgm");
            _bossClip = Resources.Load<AudioClip>("Audio/night_arena");
            if (_bossClip == null) _bossClip = Resources.Load<AudioClip>("Audio/boss_bgm");
            _deathClip = Resources.Load<AudioClip>("Audio/death_bgm");
            _exploreClip = Resources.Load<AudioClip>("Audio/night_menu");
            if (_exploreClip == null) _exploreClip = MakeGothicExploreClip();
            BuildProceduralSfx();
            ApplyMix();
        }

        private void Update()
        {
            if (isDeathPlaying && !_deathSource.isPlaying && !AudioListener.pause)
            {
                isDeathPlaying = false;
                ApplySongRouting(_activeSong, false);
                ApplyMix();
            }
        }

        public void SetVolumes(float master, float bgm, float sfx)
        {
            volMaster = Mathf.Clamp01(master);
            volBgm = Mathf.Clamp01(bgm);
            volSfx = Mathf.Clamp01(sfx);
            PlayerPrefs.SetFloat("wgb_vol_master", volMaster);
            PlayerPrefs.SetFloat("wgb_vol_bgm", volBgm);
            PlayerPrefs.SetFloat("wgb_vol_sfx", volSfx);
            ApplyMix();
        }

        public void ToggleMusic() { musicOn = !musicOn; ApplyMix(); }

        public void SetAmbientZone(string zone)
        {
            string z = zone ?? "none";
            if (z == _ambZone) return;
            _ambZone = z;
            if (z == "none") _ambSource.Stop();
            else if (!_ambSource.isPlaying) _ambSource.Play();
            ApplyMix();
        }

        public void PlayMusic(string songName, bool restart = true)
        {
            if (string.IsNullOrEmpty(songName)) return;
            if (songName == "death") { PlayDeathMusic(false); return; }
            if (songName == "title" && isDeathPlaying) StopDeathMusic();
            _activeSong = songName;
            if (isDeathPlaying) return; // Death BGM ALWAYS highest priority!
            ApplySongRouting(songName, restart);
            ApplyMix();
        }

        public void PlayDeathMusic(bool forceRestart = true)
        {
            if (_deathClip == null || !musicOn)
            {
                PlaySfx("die");
                return;
            }
            if (!forceRestart && isDeathPlaying) return;
            isDeathPlaying = true;
            _bgmSource.Pause();
            if (_deathClip != null)
            {
                _deathSource.Stop();
                _deathSource.clip = _deathClip;
                _deathSource.time = 0f;
                if (musicOn) _deathSource.Play();
            }
            ApplyMix();
        }

        public void StopDeathMusic()
        {
            isDeathPlaying = false;
            _deathSource.Stop();
            if (_deathSource.clip != null) _deathSource.time = 0f;
            if (!string.IsNullOrEmpty(_activeSong)) ApplySongRouting(_activeSong, false);
            ApplyMix();
        }

        private void ApplySongRouting(string songName, bool restart)
        {
            AudioClip want = null;
            if (songName == "dongnan_2x") want = _lecturerClip;
            else if (BossSongs.Contains(songName)) want = _bossClip;
            else want = _exploreClip;

            if (want == null) { _bgmSource.Stop(); return; }
            bool changed = _bgmSource.clip != want;
            if (changed) _bgmSource.clip = want;
            if (restart || changed) _bgmSource.time = 0f;
            if (musicOn && !isDeathPlaying && !_bgmSource.isPlaying) _bgmSource.Play();
        }

        private void ApplyMix()
        {
            AudioListener.volume = Mathf.Clamp01(volMaster);
            if (_bgmSource != null)
            {
                if (!musicOn || isDeathPlaying)
                {
                    _bgmSource.volume = 0f;
                    if (_bgmGain != null) _bgmGain.gain = 1f;
                }
                else if (_activeSong == "shinjuku_boss")
                {
                    float eff = 0.75f * volBgm;
                    _bgmSource.volume = Mathf.Clamp01(eff);
                    if (_bgmGain != null) _bgmGain.gain = eff > 1f ? Mathf.Min(eff, 3.4f) : 1f;
                }
                else if (BossSongs.Contains(_activeSong))
                {
                    float eff = 1.55f * volBgm;
                    _bgmSource.volume = Mathf.Clamp01(eff);
                    if (_bgmGain != null) _bgmGain.gain = eff > 1f ? Mathf.Min(eff, 2.2f) : 1f;
                }
                else if (_activeSong == "dongnan_2x")
                {
                    _bgmSource.volume = Mathf.Clamp01(0.52f * volBgm);
                    if (_bgmGain != null) _bgmGain.gain = 1f;
                }
                else
                {
                    _bgmSource.volume = Mathf.Clamp01(0.36f * volBgm);
                    if (_bgmGain != null) _bgmGain.gain = 1f;
                }
            }
            if (_deathSource != null) _deathSource.volume = (!musicOn || !isDeathPlaying) ? 0f : Mathf.Clamp01(1.0f * volBgm);
            if (_ambSource != null)
            {
                float target = (isDeathPlaying || _ambZone == "none") ? 0f : (_ambZone == "bonfire" ? 0.22f : (_ambZone == "sewer" ? 0.16f : 0.10f));
                _ambSource.volume = Mathf.Clamp01(target * volSfx);
            }
        }

        public void PlaySfx(string name, float pitch = 1f)
        {
            if (string.IsNullOrEmpty(name) || _sfxPool == null) return;
            if (!_sfxClips.TryGetValue(name, out AudioClip clip) || clip == null) return;
            AudioSource s = _sfxPool[_sfxCursor];
            _sfxCursor = (_sfxCursor + 1) % _sfxPool.Length;
            s.pitch = Mathf.Clamp(pitch, 0.65f, 1.75f);
            float duck = isDeathPlaying ? 0.40f : 1f;
            s.volume = 1f;
            s.PlayOneShot(clip, Mathf.Clamp(0.95f * volSfx * duck, 0f, 1.5f));
        }

        public void PlaySfx3D(string name, Vector3 worldPos, float pitch = 1f)
        {
            if (string.IsNullOrEmpty(name) || _sfx3dPool == null) return;
            if (!_sfxClips.TryGetValue(name, out AudioClip clip) || clip == null) return;
            AudioSource s = _sfx3dPool[_sfx3dCursor];
            _sfx3dCursor = (_sfx3dCursor + 1) % _sfx3dPool.Length;
            s.transform.position = worldPos;
            s.pitch = Mathf.Clamp(pitch, 0.65f, 1.75f);
            float duck = isDeathPlaying ? 0.35f : 1f;
            s.volume = 1f;
            s.PlayOneShot(clip, Mathf.Clamp(0.95f * volSfx * duck, 0f, 1.4f));
        }

        private void BuildProceduralSfx()
        {
            _sfxClips["swing"] = MakeMultiImpactClip("swing", 0.16f, 480f, 130f, 1800f, 0.24f, 0.18f);
            _sfxClips["hit"] = MakeMultiImpactClip("hit", 0.12f, 195f, 62f, 1450f, 0.48f, 0.26f);
            _sfxClips["heavyhit"] = MakeMultiImpactClip("heavyhit", 0.26f, 135f, 42f, 980f, 0.68f, 0.32f);
            _sfxClips["transform"] = MakeMultiImpactClip("transform", 0.24f, 760f, 1280f, 2400f, 0.36f, 0.38f);
            _sfxClips["step"] = MakeNoiseClip("step", 0.055f, 0.16f);
            _sfxClips["hurt"] = MakeToneClip("hurt", 0.14f, 320f, 110f, 0.4f, true);
            _sfxClips["die"] = MakeToneClip("die", 0.32f, 220f, 65f, 0.45f, true);
            _sfxClips["jump"] = MakeToneClip("jump", 0.09f, 260f, 520f, 0.22f, false);
            _sfxClips["dash"] = MakeNoiseClip("dash", 0.18f, 0.32f);
            _sfxClips["explode"] = MakeNoiseClip("explode", 0.48f, 0.6f);
            _sfxClips["bell"] = MakeToneClip("bell", 1.1f, 220f, 218f, 0.35f, false);
            _sfxClips["heal"] = MakeToneClip("heal", 0.38f, 523f, 1046f, 0.28f, false);
            _sfxClips["vial"] = MakeToneClip("vial", 0.32f, 587f, 1175f, 0.30f, false);
            _sfxClips["parry_flash"] = MakeToneClip("parry_flash", 0.12f, 920f, 280f, 0.42f, true);
            _sfxClips["parry_success"] = MakeMultiImpactClip("parry_success", 0.56f, 880f, 1320f, 2600f, 0.52f, 0.36f);
            _sfxClips["riposte"] = MakeMultiImpactClip("riposte", 0.46f, 118f, 38f, 1900f, 0.72f, 0.36f);
            _sfxClips["bark"] = MakeToneClip("bark", 0.16f, 440f, 640f, 0.35f, true);
            _sfxClips["changsha_fire"] = MakeNoiseClip("cf", 0.55f, 0.48f);
            _sfxClips["yellow_river"] = MakeNoiseClip("yr", 0.60f, 0.42f);
            _sfxClips["steam_burst"] = MakeNoiseClip("sb", 0.45f, 0.55f);
            _sfxClips["formup"] = MakeToneClip("formup", 0.65f, 330f, 990f, 0.35f, false);
            _sfxClips["gate_open"] = MakeToneClip("gate_open", 0.75f, 88f, 64f, 0.45f, true);
            _sfxClips["lock_on"] = MakeToneClip("lock_on", 0.04f, 1180f, 1080f, 0.2f, false);
            _sfxClips["select"] = MakeToneClip("select", 0.05f, 660f, 660f, 0.18f, false);
            _sfxClips["confirm"] = MakeToneClip("confirm", 0.12f, 520f, 780f, 0.22f, false);
            _sfxClips["block"] = MakeToneClip("block", 0.09f, 820f, 580f, 0.28f, false);
            _sfxClips["portal"] = MakeToneClip("portal", 0.45f, 220f, 660f, 0.26f, false);
            _sfxClips["roar"] = MakeToneClip("roar", 0.55f, 115f, 58f, 0.52f, true);
            _sfxClips["blessing_appear"] = MakeToneClip("ba", 0.48f, 440f, 880f, 0.25f, false);
            _sfxClips["blessing_pick"] = MakeToneClip("bp", 0.28f, 587f, 880f, 0.28f, false);
            _sfxClips["perfect_dodge"] = MakeToneClip("pd", 0.24f, 740f, 1480f, 0.32f, false);
            _sfxClips["frost"] = MakeToneClip("fr", 0.24f, 1200f, 880f, 0.22f, false);
            _sfxClips["lightning"] = MakeNoiseClip("lt", 0.15f, 0.38f);
            _sfxClips["meteor"] = MakeNoiseClip("mt", 0.42f, 0.52f);
            _sfxClips["ult"] = MakeToneClip("ult", 0.9f, 75f, 280f, 0.6f, true);
            _sfxClips["break"] = MakeNoiseClip("brk", 0.2f, 0.45f);
            _sfxClips["revive"] = MakeToneClip("rev", 0.5f, 330f, 880f, 0.32f, false);
            _sfxClips["ageup"] = MakeToneClip("au", 0.18f, 620f, 940f, 0.22f, false);
            _sfxClips["agedown"] = MakeToneClip("ad", 0.22f, 420f, 220f, 0.24f, false);
            _sfxClips["blip"] = MakeToneClip("blip", 0.03f, 480f, 520f, 0.12f, false);
            _sfxClips["magic"] = MakeToneClip("magic", 0.28f, 500f, 960f, 0.22f, false);
            _sfxClips["dark"] = MakeToneClip("dark", 0.3f, 180f, 90f, 0.28f, true);
            _sfxClips["arrow"] = MakeNoiseClip("arr", 0.08f, 0.25f);
            _sfxClips["throw"] = MakeNoiseClip("thr", 0.11f, 0.22f);
            _sfxClips["shield"] = MakeToneClip("shd", 0.2f, 780f, 1120f, 0.24f, false);

            // Jujutsu Kaisen Shinjuku Showdown SFX
            _sfxClips["jjk_wheel"] = MakeMultiImpactClip("jjk_wheel", 0.34f, 520f, 290f, 2150f, 0.42f, 0.48f);
            _sfxClips["jjk_slash"] = MakeMultiImpactClip("jjk_slash", 0.20f, 1480f, 280f, 3200f, 0.38f, 0.46f);
            _sfxClips["jjk_fuga"] = MakeMultiImpactClip("jjk_fuga", 0.65f, 160f, 48f, 920f, 0.72f, 0.30f);
            _sfxClips["jjk_domain"] = MakeMultiImpactClip("jjk_domain", 1.15f, 96f, 42f, 340f, 0.78f, 0.42f);
            _sfxClips["jjk_purple"] = MakeMultiImpactClip("jjk_purple", 0.90f, 180f, 52f, 640f, 0.76f, 0.36f);
            _sfxClips["jjk_world_slash"] = MakeMultiImpactClip("jjk_world_slash", 1.25f, 90f, 28f, 2800f, 0.85f, 0.50f);
            _sfxClips["jjk_infinity"] = MakeToneClip("jjk_infinity", 0.26f, 1420f, 980f, 0.30f, false);
            _sfxClips["jjk_black_flash"] = MakeMultiImpactClip("jjk_black_flash", 0.55f, 110f, 34f, 2900f, 0.88f, 0.52f);
        }

        private AudioClip MakeToneClip(string name, float dur, float f0, float f1, float vol, bool grit)
        {
            int sr = 22050, len = Mathf.Max(64, (int)(sr * dur));
            float[] data = new float[len];
            float phase = 0f;
            for (int i = 0; i < len; i++)
            {
                float t = i / (float)len;
                float f = Mathf.Lerp(f0, f1, t);
                phase += (f * 6.283185f) / sr;
                float env = (1f - t) * (1f - t * 0.4f);
                float sample = Mathf.Sin(phase) + (grit ? Random.Range(-0.35f, 0.35f) : 0f);
                float raw = sample * env * vol * 1.55f;
                float a = Mathf.Abs(raw);
                if (a > 0.72f)
                {
                    float ex = a - 0.72f;
                    raw = Mathf.Sign(raw) * (0.72f + (0.23f * ex) / (0.23f + ex));
                }
                data[i] = Mathf.Clamp(raw, -0.95f, 0.95f);
            }
            AudioClip clip = AudioClip.Create(name, len, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip MakeMultiImpactClip(string name, float dur, float f0, float f1, float metalFreq, float bodyVol, float metalVol)
        {
            int sr = 22050, len = Mathf.Max(64, (int)(sr * dur));
            float[] data = new float[len];
            float p1 = 0f, p2 = 0f;
            for (int i = 0; i < len; i++)
            {
                float t = i / (float)len;
                float f = Mathf.Lerp(f0, f1, t);
                p1 += (f * 6.283185f) / sr;
                p2 += (metalFreq * 6.283185f) / sr;
                float env = (1f - t) * (1f - t * 0.35f);
                float envM = Mathf.Exp(-t * 14f);
                float grit = Random.Range(-0.28f, 0.28f) * Mathf.Exp(-t * 9f);
                float raw = (Mathf.Sin(p1) * bodyVol * env + Mathf.Sin(p2) * metalVol * envM + grit * bodyVol * 0.6f) * 1.45f;
                float a = Mathf.Abs(raw);
                if (a > 0.72f)
                {
                    float ex = a - 0.72f;
                    raw = Mathf.Sign(raw) * (0.72f + (0.23f * ex) / (0.23f + ex));
                }
                data[i] = Mathf.Clamp(raw, -0.95f, 0.95f);
            }
            AudioClip clip = AudioClip.Create(name, len, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        // Seamless 12-second dark Gothic D-minor drone + subtle church bell ambiance for exploration & normal waves
        private AudioClip MakeGothicExploreClip()
        {
            int sr = 22050, durSec = 12, len = sr * durSec;
            float[] data = new float[len];
            float tau = 6.2831853f;
            // Exact integer-cycle frequencies over 12 seconds so looping is click-free
            float fD2 = 73.4167f, fA2 = 110.0f, fF3 = 174.6667f, fCs4 = 277.1667f, fD3 = 146.8333f;
            for (int i = 0; i < len; i++)
            {
                float t = i / (float)sr;
                float swell = 0.72f + 0.28f * Mathf.Sin(tau * t / 12f);
                float drone = Mathf.Sin(tau * fD2 * t) * 0.28f
                    + Mathf.Sin(tau * fA2 * t) * 0.16f
                    + Mathf.Sin(tau * fD3 * t) * 0.08f * swell
                    + Mathf.Sin(tau * fF3 * t) * 0.055f * (0.5f + 0.5f * Mathf.Sin(tau * t / 6f))
                    + Mathf.Sin(tau * fCs4 * t) * 0.025f * (0.5f - 0.5f * Mathf.Cos(tau * t / 12f));

                // Soft distant Gothic bell chime every 4 seconds (0s, 4s, 8s)
                float bt = t % 4f;
                float bellEnv = Mathf.Exp(-bt * 1.45f) * Mathf.Clamp01(bt * 28f);
                float bell = (Mathf.Sin(tau * 293.6667f * bt) * 0.09f + Mathf.Sin(tau * 587.3333f * bt) * 0.04f) * bellEnv;

                data[i] = Mathf.Clamp((drone + bell) * 0.85f, -0.9f, 0.9f);
            }
            AudioClip clip = AudioClip.Create("gothic_explore_bgm", len, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip MakeNoiseClip(string name, float dur, float vol)
        {
            int sr = 22050, len = Mathf.Max(64, (int)(sr * dur));
            float[] data = new float[len];
            float lp = 0f;
            for (int i = 0; i < len; i++)
            {
                float t = i / (float)len;
                float env = Mathf.Sin(Mathf.Min(1f, t * 8f) * 1.57f) * (1f - t);
                lp = Mathf.Lerp(lp, Random.Range(-1f, 1f), 0.35f);
                float raw = lp * env * vol * 1.55f;
                float a = Mathf.Abs(raw);
                if (a > 0.72f)
                {
                    float ex = a - 0.72f;
                    raw = Mathf.Sign(raw) * (0.72f + (0.23f * ex) / (0.23f + ex));
                }
                data[i] = Mathf.Clamp(raw, -0.95f, 0.95f);
            }
            AudioClip clip = AudioClip.Create(name, len, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
