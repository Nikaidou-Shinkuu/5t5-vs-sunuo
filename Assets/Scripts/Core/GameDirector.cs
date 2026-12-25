// Pure C# GameDirector state machine: Endless Roguelike, 5-Chapter Story, 11-District Yharnam Test Mode.
// Zero UnityEngine dependency. Compatible with C# 5.0 (.NET 4.0) & Unity 2022.3 LTS.
using System;
using System.Collections.Generic;

namespace WarGod.Core
{
    public class AudioRequest
    {
        public string music, sfx;
        public float pitch = 1f;
        public bool deathMusic, forceDeath = true, stopDeath;
    }

    public class SceneLoadRequest
    {
        public string mode, biomeId, theme;
        public float len;
    }

    public class BannerState
    {
        public string text, sub, color;
        public float t, dur;
    }

    public class BlessingChoice
    {
        public BlessingDef def;
        public int currentStack, nextStack;
        public SynergyDef readySynergy;
    }

    public class EndlessEventEntity
    {
        public int id;
        public string kind, name, desc;
        public float x, y, z, radius = 2.3f, charge, chargeTime = 0.85f, t;
        public bool used;
    }

    public class SummaryState
    {
        public string mode, rankLetter, rankTitle, rankColor;
        public int wave, age, form, kills, maxCombo, deaths, blessingsChosen, score, earnedEchoes;
        public float time;
        public bool isBest;
        public Dictionary<string, int> blessings = new Dictionary<string, int>();
    }

    public class GameDirector
    {
        public string scene = "title", mode = "endless";
        public int diffIdx = 1;
        public DiffDef diff = GameConfig.DIFFS[1];
        public bool paused, blessed, godMode, cutscene, autoWalk, lecturerBgmActive;
        public float time, realT, camYawRequest;
        public bool hasCamYawRequest;
        public int kills, stageIdx;
        public StageDef stage;
        public string baseMusic = "title";

        public CombatEngine combat = new CombatEngine();
        public List<AudioRequest> audioRequests = new List<AudioRequest>();
        public SceneLoadRequest sceneLoadRequest;
        public BannerState banner;
        public string tipText;
        public float tipTimer;
        public SummaryState summary;

        // Endless state
        public int endlessWave = 1, endlessBiomeIdx, endlessKillProgress, endlessKillTarget = GameConst.ENDLESS_BLESSING_KILLS;
        public int endlessPendingBlessings, endlessBlessingsChosen, endlessRerolls = GameConst.REROLLS_START, endlessScore;
        public bool endlessIsBossWave;
        public float endlessWaveRestT;
        public string endlessWaveMod = "", endlessWaveModLabel = "";
        public List<EndlessEventEntity> endlessEvents = new List<EndlessEventEntity>();
        private int _nextEvId = 1;
        public List<string> endlessSpawnQ = new List<string>();
        public BiomeDef endlessBiome = GameConfig.BIOMES[0];

        // Soulslike Ceremony Banner
        public string ceremonyTitle = "", ceremonySub = "";
        public int ceremonyStyle; // 1 = death, 2 = bossKill
        public float ceremonyT, ceremonyDur;

        // Meta-progression
        public MetaUpgradeState meta = new MetaUpgradeState();
        public Action<int> onEarnEchoes;
        public int lastEarnedEchoes;

        // Blessing Draft
        public bool draftActive;
        public string draftQuote = "";
        public List<BlessingChoice> draftChoices = new List<BlessingChoice>();
        public bool claudePresent;
        public float claudeT;

        // Dialog
        public bool dialogActive;
        public DialogLine[] dialogLines;
        public int dialogIdx;
        public float dialogShown;
        private Action _dialogCb;

        // Yharnam state
        public string yhDistrictId = "clinic_plaza", yhDistrictName = YharnamMap.DISTRICTS[0].name;
        public int yhBossesKilled, yhTotalBosses = 4;
        public HashSet<string> yhOpenGates = new HashSet<string>();
        public HashSet<string> yhCollectedRelics = new HashSet<string>();
        public bool yhPurified;
        private float _lanternCd, _gateHintCd;

        // Best records
        public int bestEndlessScore, bestStoryScore;

        public GameDirector()
        {
            combat.onKill = HandleKill;
            combat.onBossDefeated = HandleBossDefeated;
            combat.onBossEngaged = HandleBossEngaged;
            combat.onPlayerDied = HandlePlayerDied;
            combat.onPlayerGameOver = HandleEndlessGameOver;
            combat.onFormUp = delegate (string title, string sub, string color) { ShowBanner(title, sub, color, 2.8f); };
        }

        private void HandlePlayerDied()
        {
            ceremonyTitle = "战 神 陨 落";
            ceremonySub = "YOU DIED";
            ceremonyStyle = 1; ceremonyDur = 2.6f; ceremonyT = 2.6f;
            audioRequests.Add(new AudioRequest { deathMusic = true, forceDeath = true });
        }

        public void RequestMusic(string name)
        {
            if (name != "dongnan_2x" && name != "death") baseMusic = name;
            if (name == "title" || name == "ending" || name == "claude" || name == "death")
            {
                lecturerBgmActive = false;
                audioRequests.Add(new AudioRequest { music = name });
                return;
            }
            if (lecturerBgmActive && name != "dongnan_2x") return;
            audioRequests.Add(new AudioRequest { music = name });
        }

        public void RequestSfx(string name, float p = 1f) { audioRequests.Add(new AudioRequest { sfx = name, pitch = p }); }

        public List<AudioRequest> DrainAudio()
        {
            if (audioRequests.Count == 0) return null;
            List<AudioRequest> copy = new List<AudioRequest>(audioRequests);
            audioRequests.Clear();
            return copy;
        }

        public SceneLoadRequest ConsumeSceneLoad()
        {
            SceneLoadRequest r = sceneLoadRequest;
            sceneLoadRequest = null;
            return r;
        }

        public bool ConsumeCamYaw(out float yaw)
        {
            if (!hasCamYawRequest) { yaw = 0f; return false; }
            hasCamYawRequest = false;
            yaw = camYawRequest;
            return true;
        }

        public void ShowBanner(string text, string sub = "", string color = "#ffd880", float dur = 2.8f)
        {
            banner = new BannerState { text = text, sub = sub, color = color, t = 0f, dur = dur };
        }

        public void ShowTip(string text, float dur = 6.5f) { tipText = text; tipTimer = dur; }

        public void StartEndless(int dIdx)
        {
            diffIdx = GameMath.ClampInt(dIdx, 0, GameConfig.DIFFS.Length - 1);
            diff = GameConfig.DIFFS[diffIdx];
            mode = "endless"; scene = "endless"; paused = false; time = 0f; kills = 0; blessed = true;
            cutscene = false; autoWalk = false; summary = null; dialogActive = false; draftActive = false; claudePresent = false;
            lecturerBgmActive = false;

            endlessWave = 1; endlessBiomeIdx = 0; endlessBiome = GameConfig.BIOMES[0];
            endlessKillProgress = 0; endlessKillTarget = GameConst.ENDLESS_BLESSING_KILLS;
            endlessPendingBlessings = 0; endlessBlessingsChosen = 0; endlessRerolls = GameConst.REROLLS_START + (meta != null ? meta.rerollLv : 0); endlessScore = 0;
            endlessWaveRestT = 0f;
            endlessEvents.Clear();
            ceremonyT = 0f; lastEarnedEchoes = 0;

            combat.meta = meta ?? new MetaUpgradeState();
            combat.Reset("endless", diff, true, GameConst.ARENA_PLAY_RADIUS, 0, 0, 0, 0, null, null);
            combat.godMode = godMode; combat.blessed = true; combat.waveNum = 1;
            if (meta != null && meta.ageLv > 0)
            {
                combat.player.age += meta.ageLv * 4;
                combat.RecalcPlayerStats(combat.player);
                combat.player.hp = combat.player.maxHp; combat.player.hpLag = combat.player.maxHp;
            }
            QueueEndlessWave(1);
            sceneLoadRequest = new SceneLoadRequest { mode = "endless", biomeId = endlessBiome.id };
            audioRequests.Add(new AudioRequest { stopDeath = true });
            RequestMusic("endless");
            RequestSfx("bell");
            ShowBanner("无尽肉鸽 · 第 1 波", "每击杀 12 名敌兵触发 Gemini 娘三选一祝福！", "#ffd868", 3.4f);
            ShowTip("按 [X] 变形武器(巨剑/血刃) · [C] 召唤伙伴 · [G] 枪反 · [H] 血瓶 · [Tab] 锁定", 7.5f);
        }

        private void QueueEndlessWave(int w)
        {
            endlessWave = w; combat.waveNum = w;
            endlessIsBossWave = (w % 5 == 0);
            endlessWaveMod = ""; endlessWaveModLabel = "";
            if (w >= 2 && !endlessIsBossWave)
            {
                float r = GameMath.Rand(0f, 1f);
                if (r < 0.25f) { endlessWaveMod = "swift_tide"; endlessWaveModLabel = "【迅捷狂潮】"; }
                else if (r < 0.48f) { endlessWaveMod = "milk_rain"; endlessWaveModLabel = "【圣奶丰收】"; }
                else if (r < 0.68f) { endlessWaveMod = "elite_surge"; endlessWaveModLabel = "【精英来袭】"; }
            }
            endlessSpawnQ.Clear();
            string[] pool = w <= 2 ? new string[] { "acolyte", "ghoul", "rat" }
                : (w <= 4 ? new string[] { "acolyte", "ghoul", "skeleton", "doctor", "archerE", "rat" }
                : new string[] { "skeleton", "zealot", "knight", "archerE", "necro", "assassin", "spitter", "juggernaut" });
            int count = Math.Min(26, 8 + w * 2);
            for (int i = 0; i < count; i++) endlessSpawnQ.Add(GameMath.Choose(pool));
            if (endlessIsBossWave)
            {
                string bType = w % 15 == 0 ? "dreadknight" : (w % 10 == 0 ? "priest" : "butcher");
                endlessSpawnQ.Add(bType);
            }
            if (w >= 2 && w % 2 == 0)
            {
                bool altar = GameMath.Rand(0f, 1f) < 0.5f;
                float ex = altar ? 0f : 6.8f;
                float ez = altar ? -6.8f : 0f;
                endlessEvents.Add(new EndlessEventEntity
                {
                    id = _nextEvId++,
                    kind = altar ? "blood_altar" : "cursed_chest",
                    name = altar ? "血月祭坛" : "诅咒宝箱",
                    desc = altar ? "献祭 25% 当前生命换取祝福" : "刷新+1 / 血瓶+2 / 怒气+50（召唤精英守卫）",
                    x = ex, y = 0f, z = ez, radius = 2.4f, chargeTime = 0.85f
                });
            }
        }

        public void StartStory(int dIdx)
        {
            diffIdx = GameMath.ClampInt(dIdx, 0, GameConfig.DIFFS.Length - 1);
            diff = GameConfig.DIFFS[diffIdx];
            mode = "story"; scene = "story"; paused = false; time = 0f; kills = 0; blessed = false;
            summary = null; draftActive = false; claudePresent = false; lecturerBgmActive = false;
            stageIdx = 0; LoadStoryStage(0);
        }

        private void LoadStoryStage(int idx)
        {
            stageIdx = idx; stage = GameConfig.STAGES[idx];
            if (idx >= 2) blessed = true;
            combat.Reset("story", diff, false, 0f, 1f, stage.len - 1f, GameConst.STORY_Z_MIN, GameConst.STORY_Z_MAX, null, null);
            combat.godMode = godMode; combat.blessed = blessed; combat.stageIdx = idx;
            for (int i = 0; i < stage.crates.Length; i++) combat.SpawnBreakable(stage.crates[i], i % 2 == 0 ? -2f : 2f, i % 2 == 0 ? "crate" : "barrel");
            string[] types = new string[] { "acolyte", "ghoul", "skeleton", "knight" };
            for (int i = 0; i < 6; i++) combat.SpawnEnemy(types[i % types.Length], 18f + i * 8f, GameMath.Rand(-3f, 3f), true);
            if (stage.bossType != null) combat.SpawnEnemy(stage.bossType, stage.len - 12f, 0f, true, false, null, 1f, 1f, 22f, stage.bossTitle, true);
            sceneLoadRequest = new SceneLoadRequest { mode = "story", theme = stage.theme, len = stage.len };
            audioRequests.Add(new AudioRequest { stopDeath = true });
            RequestMusic(stage.music);
            ShowBanner(stage.name, stage.sub, "#ffd880", 3.2f);
            if (stage.intro != null && stage.intro.Length > 0) StartDialog(stage.intro, null);
        }

        public void StartYharnamTest(int dIdx)
        {
            diffIdx = GameMath.ClampInt(dIdx, 0, GameConfig.DIFFS.Length - 1);
            diff = GameConfig.DIFFS[diffIdx];
            mode = "yharnam"; scene = "yharnam"; paused = false; time = 0f; kills = 0; blessed = true;
            cutscene = false; autoWalk = false; summary = null; dialogActive = false; draftActive = false; claudePresent = false;
            lecturerBgmActive = false;

            yhOpenGates.Clear(); yhCollectedRelics.Clear(); yhPurified = false; yhBossesKilled = 0;
            _lanternCd = 0f; _gateHintCd = 0f; ceremonyT = 0f; lastEarnedEchoes = 0;
            combat.meta = meta ?? new MetaUpgradeState();
            combat.Reset("yharnam", diff, false, 0f, YharnamMap.MIN_X, YharnamMap.MAX_X, YharnamMap.MIN_Z, YharnamMap.MAX_Z, BuildYharnamObstacles(), YharnamMap.GetGroundY);
            combat.godMode = godMode; combat.blessed = true;

            PlayerState p = combat.player;
            p.x = YharnamMap.SPAWN_X; p.z = YharnamMap.SPAWN_Z; p.y = YharnamMap.GetGroundY(p.x, p.z); p.yaw = YharnamMap.SPAWN_YAW;
            p.age = 24; combat.RecalcPlayerStats(p); p.hp = p.maxHp; p.hpLag = p.maxHp;

            yhDistrictId = "clinic_plaza"; yhDistrictName = YharnamMap.DISTRICTS[0].name;
            PopulateYharnam();
            sceneLoadRequest = new SceneLoadRequest { mode = "yharnam" };
            camYawRequest = 0f; hasCamYawRequest = true;
            audioRequests.Add(new AudioRequest { stopDeath = true });
            RequestMusic("yharnam"); RequestSfx("bell");
            ShowBanner("亚楠中心 · 4层立体大地图", "11 大互通街区 · 30 强敌 & 4 恐怖血肉首领 · 单向捷径门与遗物探索！", "#e8c498", 4.0f);
            ShowTip("按 [G] 枪反破防 · [H] 血瓶 · [Tab/中键] 锁定 · [V] 第一人称 · [C] 召唤伙伴", 8.0f);
        }

        private List<ObsBox> BuildYharnamObstacles()
        {
            List<ObsBox> list = new List<ObsBox>(YharnamMap.OBSTACLES);
            for (int i = 0; i < YharnamMap.GATES.Length; i++)
                if (!yhOpenGates.Contains(YharnamMap.GATES[i].id)) list.Add(YharnamMap.GATES[i]);
            return list;
        }

        private void PopulateYharnam()
        {
            combat.enemies.Clear(); combat.projs.Clear(); combat.hazards.Clear();
            combat.pickups.Clear(); combat.breakables.Clear(); combat.boss = null; combat.lockTarget = null;
            for (int i = 0; i < YharnamMap.ENEMIES.Length; i++)
            {
                YharnamEnemySpawn s = YharnamMap.ENEMIES[i];
                combat.SpawnEnemy(s.type, s.x, s.z, true, s.elite, s.affix, s.hpMult, s.dmgMult, s.aggro, s.bossTitle, true);
            }
            for (int i = 0; i < YharnamMap.CRATES.Length; i++)
                combat.SpawnBreakable(YharnamMap.CRATES[i].x, YharnamMap.CRATES[i].z, YharnamMap.CRATES[i].kind);
        }

        public bool TeleportYharnam(string districtId)
        {
            if (mode != "yharnam") return false;
            YharnamDistrict d = null;
            for (int i = 0; i < YharnamMap.DISTRICTS.Length; i++)
                if (YharnamMap.DISTRICTS[i].id == districtId) { d = YharnamMap.DISTRICTS[i]; break; }
            if (d == null) return false;
            combat.DeaggroAllYharnam();
            PlayerState p = combat.player;
            p.x = d.tpX; p.z = d.tpZ; p.y = YharnamMap.GetGroundY(p.x, p.z); p.vx = p.vy = p.vz = 0f; p.yaw = d.tpYaw;
            for (int i = 0; i < combat.allies.Count; i++)
            {
                AllyEntity a = combat.allies[i];
                a.x = p.x + (a.kind == "wangwang" ? -2f : 2f); a.z = p.z + 1.5f;
                combat.ClampPos(ref a.x, ref a.z, 0.8f); a.y = YharnamMap.GetGroundY(a.x, a.z);
            }
            camYawRequest = d.tpYaw - GameMath.PI; hasCamYawRequest = true;
            yhDistrictId = d.id; yhDistrictName = d.name; paused = false;
            RequestMusic(d.music ?? "yharnam"); RequestSfx("portal");
            ShowBanner(d.name, d.sub, "#e8c498", 2.8f);
            return true;
        }

        public bool ResetYharnamEntities()
        {
            if (mode != "yharnam") return false;
            yhBossesKilled = 0; yhOpenGates.Clear(); yhCollectedRelics.Clear(); yhPurified = false;
            combat.obstacles = BuildYharnamObstacles();
            PopulateYharnam();
            combat.player.hp = combat.player.maxHp; combat.player.vials = combat.player.maxVials;
            combat.player.rage = 100f; combat.player.cdC = 0f; paused = false;
            RequestSfx("bell");
            ShowBanner("亚楠狩猎之夜 · 全图重置", "全城 30 名高强度敌人与 4 大血肉首领已重新苏醒！", "#ffd060", 2.6f);
            return true;
        }

        public bool TriggerTestBlessing()
        {
            if (mode != "yharnam" && mode != "endless") return false;
            paused = false; OpenBlessingDraft(); return true;
        }

        public void ReturnToTitle()
        {
            scene = "title"; paused = false; dialogActive = false; draftActive = false; claudePresent = false; lecturerBgmActive = false;
            audioRequests.Add(new AudioRequest { stopDeath = true });
            RequestMusic("title");
        }

        public void TogglePause()
        {
            if (scene != "story" && scene != "endless" && scene != "yharnam") return;
            if (draftActive || dialogActive) return;
            paused = !paused; RequestSfx("select");
        }

        public void Update(float dt, CombatInput input, float camYaw)
        {
            realT += dt;
            if (ceremonyT > 0f) ceremonyT = Math.Max(0f, ceremonyT - dt);
            if (banner != null) { banner.t += dt; if (banner.t >= banner.dur) banner = null; }
            if (tipTimer > 0f) { tipTimer -= dt; if (tipTimer <= 0f) tipText = null; }
            if (dialogActive) { if (dialogLines != null && dialogIdx < dialogLines.Length) dialogShown = Math.Min(dialogLines[dialogIdx].text.Length, dialogShown + dt * 36f); return; }
            if (draftActive) { claudeT += dt; return; }
            if (paused || scene == "title" || scene == "ending" || scene == "endless_over") return;

            time += dt;
            combat.godMode = godMode;
            combat.Update(dt, input, camYaw, cutscene, autoWalk);

            if (mode == "endless") UpdateEndless(dt);
            else if (mode == "yharnam") UpdateYharnam(dt);
            else if (mode == "story") UpdateStory();
            SyncLecturerBgm();
        }

        private void UpdateEndless(float dt)
        {
            if (endlessPendingBlessings > 0 && !draftActive && combat.player.state != "dead") { endlessPendingBlessings--; OpenBlessingDraft(); return; }
            for (int i = endlessEvents.Count - 1; i >= 0; i--)
            {
                EndlessEventEntity ev = endlessEvents[i];
                if (ev.used) { endlessEvents.RemoveAt(i); continue; }
                ev.t += dt;
                if (combat.player.state != "dead" && GameMath.DistXZ(combat.player.x, combat.player.z, ev.x, ev.z) <= ev.radius)
                {
                    ev.charge += dt / Math.Max(0.2f, ev.chargeTime);
                    if (ev.charge >= 1f)
                    {
                        ev.used = true;
                        PlayerState p = combat.player;
                        if (ev.kind == "blood_altar")
                        {
                            float cost = Math.Max(0f, p.hp * 0.25f);
                            p.hp = Math.Max(1f, p.hp - cost);
                            RequestSfx("magic");
                            combat.Emit(new CombatEvent { type = "ring", x = ev.x, y = ev.y, z = ev.z, radius = 5.5f, color = 0xff3858 });
                            combat.FloatText(p.x, p.y + p.height + 1.0f, p.z, "血月祭祀完成！", "#ff7088", 24, 1.5f);
                            OpenBlessingDraft();
                        }
                        else
                        {
                            endlessRerolls++;
                            p.vials = Math.Min(p.maxVials, p.vials + 2);
                            p.rage = Math.Min(100f, p.rage + 50f);
                            RequestSfx("blessing_appear");
                            combat.Emit(new CombatEvent { type = "formup", x = ev.x, y = ev.y, z = ev.z, radius = 5.5f, color = 0xffd040 });
                            combat.FloatText(p.x, p.y + p.height + 1.0f, p.z, "诅咒宝箱：刷新+1 血瓶+2 怒气+50！", "#ffe060", 23, 1.8f);
                            combat.SpawnEnemy("knight", ev.x + 2.8f, ev.z + 2.8f, true, true, GameMath.Choose(GameConfig.ELITE_AFFIX_KEYS));
                        }
                        endlessEvents.RemoveAt(i);
                    }
                }
                else ev.charge = Math.Max(0f, ev.charge - dt * 0.9f);
            }
            if (endlessSpawnQ.Count > 0 && combat.enemies.Count < 14)
            {
                string type = endlessSpawnQ[0]; endlessSpawnQ.RemoveAt(0);
                float ang = GameMath.Rand(0f, GameMath.TAU), dist = GameMath.Rand(10f, 18f);
                float eliteChance = endlessWaveMod == "elite_surge" ? 0.55f : 0.18f;
                bool elite = (endlessWave >= 3 || endlessWaveMod == "elite_surge") && GameMath.Rand(0f, 1f) < eliteChance && GameConfig.EDEFS[type].eliteAllowed;
                string af = elite ? GameMath.Choose(GameConfig.ELITE_AFFIX_KEYS) : null;
                EnemyEntity spawned = combat.SpawnEnemy(type, (float)Math.Cos(ang) * dist, (float)Math.Sin(ang) * dist, false, elite, af);
                if (spawned != null && endlessWaveMod == "swift_tide") spawned.speed *= 1.25f;
            }
            else if (endlessSpawnQ.Count == 0 && combat.enemies.Count == 0)
            {
                endlessWaveRestT += dt;
                if (endlessWaveRestT >= 1.6f)
                {
                    endlessWaveRestT = 0f;
                    int nextW = endlessWave + 1;
                    if (endlessIsBossWave)
                    {
                        endlessBiomeIdx = (endlessBiomeIdx + 1) % GameConfig.BIOMES.Length;
                        endlessBiome = GameConfig.BIOMES[endlessBiomeIdx];
                        sceneLoadRequest = new SceneLoadRequest { mode = "endless_biome", biomeId = endlessBiome.id };
                        RequestMusic("endless");
                    }
                    QueueEndlessWave(nextW);
                    string sub = string.IsNullOrEmpty(endlessWaveModLabel) ? endlessBiome.name : (endlessWaveModLabel + " · " + endlessBiome.name);
                    ShowBanner("无尽肉鸽 · 第 " + nextW + " 波", sub, "#ffd868", 2.8f);
                }
            }
        }

        private void UpdateYharnam(float dt)
        {
            PlayerState p = combat.player;
            _lanternCd = Math.Max(0f, _lanternCd - dt);
            if (_lanternCd <= 0f && p.state != "dead" && (p.hp < p.maxHp || p.vials < p.maxVials) && GameMath.DistXZ(p.x, p.z, YharnamMap.LANTERN_X, YharnamMap.LANTERN_Z) < 3.4f)
            {
                _lanternCd = 10f; p.hp = p.maxHp; p.hpLag = p.maxHp; p.rallyPool = 0f; p.rallyT = 0f; p.vials = p.maxVials;
                RequestSfx("heal"); combat.Emit(new CombatEvent { type = "heal", x = p.x, y = p.y, z = p.z });
                combat.FloatText(p.x, p.y + p.height + 1.1f, p.z, "信使提灯庇护 · 生命与血瓶已补满！", "#78f4ff", 24, 1.8f);
            }
            _gateHintCd = Math.Max(0f, _gateHintCd - dt);
            for (int i = 0; i < YharnamMap.GATES.Length; i++)
            {
                YharnamGateDef g = YharnamMap.GATES[i];
                if (yhOpenGates.Contains(g.id) || p.z < g.minZ - 0.8f || p.z > g.maxZ + 0.8f) continue;
                float dx = Math.Abs(p.x - g.x);
                if (dx < 3.2f)
                {
                    bool canOpen = g.unlockSide == "west" ? p.x < g.unlockThreshold : p.x > g.unlockThreshold;
                    if (canOpen)
                    {
                        yhOpenGates.Add(g.id); combat.obstacles = BuildYharnamObstacles();
                        RequestSfx("gate_open"); combat.Emit(new CombatEvent { type = "ring", x = g.x, y = p.y, z = g.z, radius = 5f, color = 0x78f4ff });
                        ShowBanner(g.name + "已开启！", "永久贯通提灯广场！", "#78f4ff", 3.2f);
                    }
                    else if (_gateHintCd <= 0f && dx < 2.6f) { _gateHintCd = 3.5f; RequestSfx("block"); ShowTip(g.lockMsg, 3.8f); }
                }
            }
            for (int i = 0; i < YharnamMap.RELICS.Length; i++)
            {
                YharnamRelicDef r = YharnamMap.RELICS[i];
                if (yhCollectedRelics.Contains(r.id)) continue;
                if (GameMath.DistXZ(p.x, p.z, r.x, r.z) < 2.4f && Math.Abs(p.y - YharnamMap.GetGroundY(r.x, r.z)) < 2.6f)
                {
                    yhCollectedRelics.Add(r.id); RequestSfx("blessing_appear");
                    combat.Emit(new CombatEvent { type = "formup", x = r.x, y = p.y, z = r.z, radius = 4.5f, color = r.color });
                    if (r.kind == "atk") { p.relicAtk += 0.15f; combat.RecalcPlayerStats(p); }
                    else if (r.kind == "hp") { p.relicHp += 60f; combat.RecalcPlayerStats(p); p.hp = p.maxHp; p.hpLag = p.maxHp; }
                    else if (r.kind == "vials") { p.maxVials += 2; p.vials = p.maxVials; }
                    else if (r.kind == "crit") { p.relicCrit += 0.15f; p.relicCritDmg += 0.25f; combat.RecalcPlayerStats(p); }
                    else if (r.kind == "blessing" && !draftActive) OpenBlessingDraft();
                    ShowBanner("发现遗物：" + r.name, r.label, "#ffe070", 3.0f);
                }
            }
            YharnamDistrict d = YharnamMap.GetDistrict(p.x, p.z);
            if (d != null && d.id != yhDistrictId)
            {
                yhDistrictId = d.id; yhDistrictName = d.name;
                ShowBanner(d.name, d.sub, "#e8c498", 2.8f);
                if (combat.boss == null || !combat.boss.alive) RequestMusic(d.music ?? "yharnam");
            }
            if (combat.boss != null && !combat.boss.alive) combat.boss = combat.enemies.Find(delegate (EnemyEntity e) { return e.alive && e.boss && e.engaged; });
        }

        private void UpdateStory()
        {
            if (combat.enemies.Count == 0 && !dialogActive)
            {
                if (stageIdx + 1 < GameConfig.STAGES.Length) LoadStoryStage(stageIdx + 1);
                else
                {
                    int score = (int)(kills * 50 + combat.player.age * 30 * diff.score);
                    bool isBest = score > bestStoryScore; if (isBest) bestStoryScore = score;
                    RankDef rk = GameConfig.CalcRank(score);
                    summary = new SummaryState { mode = "story", age = combat.player.age, form = combat.player.form, kills = kills, maxCombo = combat.player.maxCombo, deaths = combat.player.deaths, time = time, score = score, rankLetter = rk.letter, rankTitle = rk.title, rankColor = rk.color, isBest = isBest };
                    scene = "ending"; RequestMusic("ending");
                }
            }
        }

        private void SyncLecturerBgm()
        {
            bool inBattle = scene == "story" || scene == "endless" || scene == "yharnam";
            bool hasLect = inBattle && !claudePresent && combat.allies.Exists(delegate (AllyEntity a) { return a.kind == "lecturer" && !a.dead && a.life > 0f; });
            if (hasLect && !lecturerBgmActive) { lecturerBgmActive = true; audioRequests.Add(new AudioRequest { music = "dongnan_2x" }); ShowTip("讲解师登场！专属战歌响起！", 4.5f); }
            else if (!hasLect && lecturerBgmActive) { lecturerBgmActive = false; if (inBattle) audioRequests.Add(new AudioRequest { music = baseMusic }); }
        }

        private void HandleKill(EnemyEntity e, bool byPlayer)
        {
            if (!byPlayer) return;
            kills++;
            if (mode == "endless")
            {
                if (endlessWaveMod == "milk_rain" && GameMath.Rand(0f, 1f) < 0.35f)
                    combat.pickups.Add(new PickupEntity { id = 90000 + kills, kind = "milk", x = e.x, y = e.y + 0.6f, z = e.z, vy = 6.2f });
                endlessKillProgress++;
                if (endlessKillProgress >= endlessKillTarget) { endlessKillProgress -= endlessKillTarget; endlessPendingBlessings++; }
                endlessScore = (int)((kills * 60 + endlessWave * 220 + combat.player.maxCombo * 12) * diff.score);
            }
        }

        private void HandleBossEngaged(EnemyEntity e)
        {
            if (mode != "yharnam") return;
            RequestSfx("roar");
            RequestMusic(e.type == "butcher" ? "butcher" : (e.type == "priest" ? "priest" : "boss"));
            ShowBanner(e.bossTitle, "— 亚 楠 区 域 首 领 —", "#ff5260", 3.2f);
        }

        public void HandleBossDefeated(EnemyEntity e)
        {
            combat.slowT = 1.25f; combat.flashWhite = 0.65f; combat.shake = 1.5f; RequestSfx("explode");
            ceremonyTitle = "首 领 伏 诛";
            ceremonySub = "PREY SLAUGHTERED · " + e.bossTitle;
            ceremonyStyle = 2; ceremonyDur = 3.0f; ceremonyT = 3.0f;
            int bossEcho = (int)(120 * (1f + (meta != null ? meta.echoLv * 0.2f : 0f)));
            lastEarnedEchoes += bossEcho;
            if (onEarnEchoes != null) onEarnEchoes(bossEcho);
            if (mode == "yharnam")
            {
                yhBossesKilled++;
                combat.boss = combat.enemies.Find(delegate (EnemyEntity x) { return x != e && x.alive && x.boss && x.engaged; });
                if (combat.boss == null) RequestMusic(YharnamMap.GetDistrict(combat.player.x, combat.player.z).music ?? "yharnam");
                if (yhBossesKilled >= yhTotalBosses && !yhPurified)
                {
                    yhPurified = true; sceneLoadRequest = new SceneLoadRequest { mode = "yharnam_purify" };
                    RequestSfx("formup"); RequestSfx("bell");
                    ShowBanner("猎人之夜终结 · 血月净化！", "四大恐怖血肉首领已尽数伏诛，晨曦重临亚楠！", "#ffe480", 5.0f);
                }
                else
                {
                    ShowBanner(string.Format("亚楠猎杀成功！（{0}/{1}）", yhBossesKilled, yhTotalBosses), e.bossTitle + " 已倒下 · 奖励彩蛋祝福！", "#ffd050", 3.2f);
                    OpenBlessingDraft();
                }
            }
            else { combat.boss = null; ShowBanner("首领击破！", e.def.name + " 已倒下", "#ffd050", 2.4f); }
        }

        private void HandleEndlessGameOver()
        {
            bool isBest = endlessScore > bestEndlessScore; if (isBest) bestEndlessScore = endlessScore;
            int runEcho = (int)((endlessScore / 15 + kills * 4) * (1f + (meta != null ? meta.echoLv * 0.2f : 0f)));
            lastEarnedEchoes += runEcho;
            if (onEarnEchoes != null && runEcho > 0) onEarnEchoes(runEcho);
            RankDef rk = GameConfig.CalcRank(endlessScore);
            summary = new SummaryState
            {
                mode = "endless", wave = endlessWave, age = combat.player.age, form = combat.player.form,
                kills = kills, maxCombo = combat.player.maxCombo, deaths = combat.player.deaths,
                blessingsChosen = endlessBlessingsChosen, time = time, score = endlessScore, earnedEchoes = lastEarnedEchoes,
                rankLetter = rk.letter, rankTitle = rk.title, rankColor = rk.color, isBest = isBest,
                blessings = new Dictionary<string, int>(combat.player.blessings),
            };
            scene = "endless_over";
            audioRequests.Add(new AudioRequest { deathMusic = true, forceDeath = true });
        }

        private List<BlessingChoice> RollThree(HashSet<string> excludeIds)
        {
            List<BlessingDef> pool = new List<BlessingDef>();
            for (int i = 0; i < GameConfig.BLESSINGS.Length; i++)
            {
                BlessingDef b = GameConfig.BLESSINGS[i];
                if (combat.GetBlessingStack(b.id) < b.maxStack && (excludeIds == null || !excludeIds.Contains(b.id))) pool.Add(b);
            }
            if (pool.Count < 3) for (int i = 0; i < GameConfig.BLESSINGS.Length; i++) if (!pool.Contains(GameConfig.BLESSINGS[i]) && combat.GetBlessingStack(GameConfig.BLESSINGS[i].id) < GameConfig.BLESSINGS[i].maxStack) pool.Add(GameConfig.BLESSINGS[i]);

            List<BlessingChoice> picks = new List<BlessingChoice>();
            while (picks.Count < 3 && pool.Count > 0)
            {
                int idx = GameMath.RandInt(0, pool.Count - 1);
                BlessingDef b = pool[idx]; pool.RemoveAt(idx);
                int cur = combat.GetBlessingStack(b.id);
                SynergyDef synReady = null;
                for (int s = 0; s < GameConfig.BLESSING_SYNERGIES.Length; s++)
                {
                    SynergyDef sd = GameConfig.BLESSING_SYNERGIES[s];
                    if (combat.HasSynergy(sd.id)) continue;
                    bool contains = false, hasOther = false;
                    for (int r = 0; r < sd.req.Length; r++)
                    {
                        if (sd.req[r] == b.id) contains = true;
                        else if (combat.GetBlessingStack(sd.req[r]) > 0) hasOther = true;
                    }
                    if (contains && hasOther) { synReady = sd; break; }
                }
                picks.Add(new BlessingChoice { def = b, currentStack = cur, nextStack = cur + 1, readySynergy = synReady });
            }
            return picks;
        }

        private void OpenBlessingDraft()
        {
            draftActive = true; claudePresent = true; claudeT = 0f;
            draftQuote = GameMath.Choose(GameConfig.ENDLESS_BLESSING_QUOTES);
            draftChoices = RollThree(null);
            RequestSfx("blessing_appear");
        }

        public bool ChooseBlessing(int idx)
        {
            if (!draftActive || idx < 0 || idx >= draftChoices.Count) return false;
            BlessingChoice ch = draftChoices[idx];
            combat.ApplyBlessing(ch.def.id);
            endlessBlessingsChosen++;
            draftActive = false; claudePresent = false;
            return true;
        }

        public bool RerollBlessings()
        {
            if (!draftActive || endlessRerolls <= 0) return false;
            HashSet<string> prev = new HashSet<string>();
            for (int i = 0; i < draftChoices.Count; i++) prev.Add(draftChoices[i].def.id);
            endlessRerolls--;
            draftChoices = RollThree(prev);
            draftQuote = "换一批新的彩蛋祝福来咯！这次一定有你想要的～";
            RequestSfx("select");
            return true;
        }

        public void StartDialog(DialogLine[] lines, Action cb)
        {
            dialogLines = lines; dialogIdx = 0; dialogShown = 0f; _dialogCb = cb; dialogActive = lines != null && lines.Length > 0;
        }

        public void AdvanceDialog(bool skipAll)
        {
            if (!dialogActive) return;
            if (skipAll || dialogIdx + 1 >= dialogLines.Length) { dialogActive = false; Action cb = _dialogCb; _dialogCb = null; if (cb != null) cb(); return; }
            dialogIdx++; dialogShown = 0f; RequestSfx("blip");
        }
    }
}
