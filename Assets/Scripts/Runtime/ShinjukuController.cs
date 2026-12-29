// Orchestrates the 《咒术回战》新宿决战 Easter Egg runtime experience:
// Rooftop 360° intro orbit + traffic animation, giant 200% Purple sphere, ruined battlefield,
// Sukuna/Gojo/Mahoraga/Agito/Malevolent Shrine 3D sync, Unlimited Void black sphere + black hole,
// lightning & RCT tether lines, slash rain, World-Cutting Slash, and safe cursor/audio handoff.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using WarGod.Core;

namespace WarGod.Runtime
{
    public partial class ShinjukuController : MonoBehaviour
    {
        public bool IsActive { get; private set; }
        public bool IsUnlimitedVoidActive => IsActive && _engine != null && _engine.uvActive;

        private Camera _cam;
        private AudioManager _audio;
        private VfxManager _vfx;
        private KeybindManager _kb;
        private Light _dirLight, _fillLight;
        private Font _uiFontCache;
        private Action _onExitToTitle;

        private ShinjukuEngine _engine;
        private ShinjukuUI _ui;
        private bool _paused, _isFps;
        private float _camYaw = GameMath.PI, _camPitch = -0.10f;
        private float _acc;
        private float _bufCleave;
        private float _infTxtCd, _invTxtCd, _shrineDmgTxtCd, _fbTxtCd;

        // 3D roots & rigs
        private GameObject _root;
        private ShinjukuRooftopView _rooftopView;
        private GameObject _ruinsRoot;
        private ShinjukuCharRig _sukunaRig, _heianRig, _gojoRig, _kashimoRig, _mahoRig, _agitoRig;
        private ShinjukuCharRig _yujiRig, _higuRig, _yutaRig, _rikaRig, _makiRig, _kusaRig;
        private ShinjukuCharRig _miguelRig, _larueRig, _chosoRig, _todoRig, _yujoRig;
        private GameObject _gojoCorpseGo, _waffleGridGo, _courtroomGo, _lockReticleGo, _waffleScarsGo;
        private GameObject _yutaDomainGo, _hwbSphereGo, _jacobPillarGo, _simpleDomainGo, _xSlashGo;
        private GameObject _larueHandGo, _scissorLineGo, _supernovaGo, _fugaPillarGo, _bloodDomeGo, _boogieRingGo;
        private GameObject _yujoDomainDomeGo, _inumakiRecorderGo, _yujoPurpleOrbGo;
        private ShinjukuCharRig _angelRig, _nobaraChamberRig;
        // Marvel Crossover Easter Egg (Round 13)
        private ShinjukuCharRig _fatSpideyRig, _clownSpideyRig, _mjSpideyRig, _dogGuardRig, _narratorRig, _antManRig;
        private Transform _fatSpideySausage, _clownSpideySausage;
        private readonly GameObject[] _raccoonPool = new GameObject[ShinjukuEngine.ZAKOU_COUNT];
        private GameObject _phoneRoomGo;
        private ShinjukuCharRig _phoneRoomSpidey;
        private Transform _phonePropPivot;
        private Light _phoneRoomLight;
        private GameObject _restaurant67Go, _poopFaceGo, _webWrapGo, _cryTearsGo;
        private readonly Dictionary<int, GameObject> _webShotViews = new Dictionary<int, GameObject>();
        private GameObject _nobaraChamberGo, _nobaraChamberFlashGo, _blobkunaGo;
        private GameObject _yujiDomainEnvGo, _megumiPuddleGo, _resonanceNailsGo, _jacobStonesGo;
        private Light _nobaraChamberSpot;
        private readonly GameObject[] _cursedRocks = new GameObject[3];
        private bool _showcaseMode;
        private float _jacobStrikeFlashT;
        private GameObject _fpHands;
        private float _mbaSparkCd;
        private GameObject _shrineGo;
        private Material _shrineRuneMat;
        private GameObject _openingPurpleOrb;
        private GameObject _uvSphereGo, _uvBlackHoleGo;
        private Material _uvSphereMat, _uvBlackHoleMat;
        private GameObject _worldSlashBladeGo;
        private LineRenderer _healTetherLr;

        private readonly Dictionary<int, GameObject> _orbViews = new Dictionary<int, GameObject>();
        private readonly Dictionary<int, string> _orbViewKinds = new Dictionary<int, string>();
        private readonly Dictionary<string, Stack<GameObject>> _orbPools = new Dictionary<string, Stack<GameObject>>();
        private const int MAX_ORB_POOL_PER_KIND = 12;
        private const int MAX_SLASH_POOL = 32;
        private const int MAX_BOLT_POOL = 32;
        private const int MAX_WEB_POOL = 24;
        private readonly Dictionary<int, GameObject> _slashViews = new Dictionary<int, GameObject>();
        private readonly Stack<GameObject> _slashPool = new Stack<GameObject>();
        private readonly Stack<GameObject> _webShotPool = new Stack<GameObject>();
        private readonly List<FxBolt> _tempBolts = new List<FxBolt>();
        private readonly Stack<FxBolt> _boltPool = new Stack<FxBolt>();
        private readonly HashSet<int> _aliveIdsScratch = new HashSet<int>();
        private readonly List<int> _deadIdsScratch = new List<int>();

        // Lazy per-chapter asset instantiation + idle pre-warming + quality tier shadow toggle
        private readonly bool[] _roundAssetsReady = new bool[15];
        private int _prewarmNextRound = 2;
        private int _prewarmFrameCounter;
        private string _qualityTier = "high";

        private class FxBolt
        {
            public GameObject go;
            public LineRenderer lr;
            public float t, dur;
        }

        // Saved previous lighting state to cleanly restore Title screen on exit
        private Color _savedFogCol, _savedAmbSky, _savedAmbEq, _savedAmbGr;
        private float _savedFogDens;
        private bool _savedFog;
        private Color _savedDirCol;
        private float _savedDirInt;

        // Local JSON clear records, shortest subjugation timers & ending badges
        private ShinjukuRecordStore _records;
        private bool _isFullGauntletRun;
        private int _activeRoundNum = 1;
        private float _roundBattleTimer;
        private float _gauntletBattleTimer;
        private readonly bool[] _roundRecorded = new bool[14];
        private bool _endStateRecorded;

        public void Init(Camera cam, AudioManager audio, VfxManager vfx, KeybindManager kb,
            Transform canvasTransform, Font font, Light dirLight, Light fillLight, Action onExitToTitle,
            ShinjukuRecordStore records = null)
        {
            _cam = cam;
            _audio = audio;
            _vfx = vfx;
            _kb = kb;
            _records = records;
            _dirLight = dirLight;
            _fillLight = fillLight;
            _onExitToTitle = onExitToTitle;
            _uiFontCache = font;

            _ui = gameObject.AddComponent<ShinjukuUI>();
            _ui.Init(canvasTransform, font, _audio);
            _ui.SetKeybindManager(_kb);
            _ui.onEnterShinjuku = Enter;
            _ui.onWorldSlash = () => { if (_engine != null) _engine.TriggerWorldSlash(); };
            _ui.onTogglePause = TogglePause;
            _ui.onToggleFps = () => { _isFps = !_isFps; _camPitch = _isFps ? 0f : -0.10f; };
            _ui.onToggleLock = () => { if (_engine != null) _engine.lockOn = !_engine.lockOn; };
            _ui.onRestart = Restart;
            _ui.onExitTitle = ExitToTitle;
            _ui.onPreviewKashimo = PreviewKashimoGauntlet;
            _ui.onPreviewYujiHiguruma = EnterYujiHigurumaPreview;
            _ui.onPreviewYutaYuji = EnterYutaYujiPreview;
            _ui.onPreviewMaki = EnterMakiPreview;
            _ui.onPreviewKusakabe = EnterKusakabePreview;
            _ui.onPreviewMiguelLarue = EnterMiguelLaruePreview;
            _ui.onPreviewAwakenedYuji = EnterAwakenedYujiPreview;
            _ui.onPreviewTodoYuji = EnterTodoYujiPreview;
            _ui.onPreviewYujo = EnterYujoPreview;
            _ui.onPreviewAngel = EnterAngelPreview;
            _ui.onPreviewYujiDomain = EnterYujiDomainPreview;
            _ui.onPreviewMarvel = EnterMarvelPreview;
            _ui.onToggleInvertMouseX = () =>
            {
                if (_kb != null)
                {
                    _kb.SetInvertMouse(!_kb.invertMouseX, _kb.invertMouseY);
                    _ui.SyncInvertMouseX(_kb.invertMouseX);
                }
            };
            _ui.SyncInvertMouseX(_kb != null && _kb.invertMouseX);
            _ui.onTrialChoice = (c) => { if (_engine != null) _engine.SubmitTrialChoice(c); };
            _ui.onVolumesChanged = (m, b, s) => _audio.SetVolumes(m, b, s);
        }

        public void SetTitleButtonVisible(bool visible)
        {
            if (_ui != null) _ui.SetTitleButtonVisible(!IsActive && visible);
        }

        public void SetQualityTier(string qid)
        {
            _qualityTier = string.IsNullOrEmpty(qid) ? "high" : qid;
            if (_vfx != null) _vfx.SetQualityTier(_qualityTier);
            ApplyShadowTierToHierarchy(_root);
        }

        private void ApplyShadowTierToHierarchy(GameObject target)
        {
            if (target == null) return;
            UnityEngine.Rendering.ShadowCastingMode mode = _qualityTier == "low"
                ? UnityEngine.Rendering.ShadowCastingMode.Off
                : UnityEngine.Rendering.ShadowCastingMode.On;
            SkinnedMeshRenderer[] smrs = target.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            for (int i = 0; i < smrs.Length; i++)
            {
                if (smrs[i] != null) smrs[i].shadowCastingMode = mode;
            }
        }

        private void ApplyShadowTierToRig(ShinjukuCharRig rig)
        {
            if (rig != null && rig.root != null && _qualityTier == "low")
                ApplyShadowTierToHierarchy(rig.root);
        }

        public void Enter()
        {
            if (IsActive) return;
            IsActive = true;
            _paused = false;
            _isFps = false;
            _camYaw = GameMath.PI;
            _camPitch = -0.10f;
            _acc = 0f;

            // Backup lighting
            _savedFog = RenderSettings.fog;
            _savedFogCol = RenderSettings.fogColor;
            _savedFogDens = RenderSettings.fogDensity;
            _savedAmbSky = RenderSettings.ambientSkyColor;
            _savedAmbEq = RenderSettings.ambientEquatorColor;
            _savedAmbGr = RenderSettings.ambientGroundColor;
            if (_dirLight != null) { _savedDirCol = _dirLight.color; _savedDirInt = _dirLight.intensity; }

            _audio.StopDeathMusic();
            if (_vfx != null) _vfx.ClearDynamicViews();
            _bufCleave = _infTxtCd = _invTxtCd = _shrineDmgTxtCd = _fbTxtCd = 0f;
            _audio.PlaySfx("jjk_wheel", 1.0f);
            _audio.PlayMusic("shinjuku_boss", true);

            _engine = new ShinjukuEngine();
            ResetRunTrackers(1, true);
            BuildSceneObjects();
            ApplyShinjukuLighting(false, false, false);
            _ui.SetActive(true);
            SetCursorLocked(false);
        }

        public void RefreshUiKeyLabels()
        {
            if (_ui != null) _ui.RefreshSkillKeyLabels();
        }

        private void ResetRunTrackers(int startRound, bool fullGauntlet)
        {
            _isFullGauntletRun = fullGauntlet;
            _activeRoundNum = Mathf.Clamp(startRound, 1, ShinjukuRecordData.ROUND_COUNT);
            _roundBattleTimer = 0f;
            _gauntletBattleTimer = 0f;
            for (int i = 0; i < _roundRecorded.Length; i++) _roundRecorded[i] = false;
            _endStateRecorded = false;
            if (_ui != null) _ui.SetEndRecordSummary("");
        }

        public void Restart()
        {
            if (!IsActive) return;
            _paused = false;
            _camYaw = GameMath.PI;
            _camPitch = -0.10f;
            _acc = 0f;
            _bufCleave = _infTxtCd = _invTxtCd = _shrineDmgTxtCd = _fbTxtCd = 0f;
            ClearDynamicObjects();
            if (_vfx != null) _vfx.ClearDynamicViews();
            if (_ui != null) _ui.ClearFloatTexts();
            _audio.StopDeathMusic();
            _engine.Reset();
            ResetRunTrackers(1, true);
            if (_rooftopView != null) _rooftopView.root.SetActive(true);
            if (_ruinsRoot != null) _ruinsRoot.SetActive(false);
            if (_shrineGo != null) _shrineGo.SetActive(false);
            if (_uvSphereGo != null) _uvSphereGo.SetActive(false);
            if (_uvBlackHoleGo != null) _uvBlackHoleGo.SetActive(false);
            if (_worldSlashBladeGo != null) _worldSlashBladeGo.SetActive(false);
            if (_gojoRig != null) _gojoRig.root.SetActive(false);
            if (_gojoCorpseGo != null) _gojoCorpseGo.SetActive(false);
            if (_waffleGridGo != null) _waffleGridGo.SetActive(false);
            if (_heianRig != null) _heianRig.root.SetActive(false);
            if (_kashimoRig != null) _kashimoRig.root.SetActive(false);
            if (_yujiRig != null) _yujiRig.root.SetActive(false);
            if (_higuRig != null) _higuRig.root.SetActive(false);
            if (_yutaRig != null) _yutaRig.root.SetActive(false);
            if (_rikaRig != null) _rikaRig.root.SetActive(false);
            if (_yutaDomainGo != null) _yutaDomainGo.SetActive(false);
            if (_hwbSphereGo != null) _hwbSphereGo.SetActive(false);
            if (_jacobPillarGo != null) _jacobPillarGo.SetActive(false);
            if (_makiRig != null) _makiRig.root.SetActive(false);
            if (_kusaRig != null) _kusaRig.root.SetActive(false);
            if (_simpleDomainGo != null) _simpleDomainGo.SetActive(false);
            if (_xSlashGo != null) _xSlashGo.SetActive(false);
            if (_miguelRig != null) _miguelRig.root.SetActive(false);
            if (_larueRig != null) _larueRig.root.SetActive(false);
            if (_chosoRig != null) _chosoRig.root.SetActive(false);
            if (_larueHandGo != null) _larueHandGo.SetActive(false);
            if (_scissorLineGo != null) _scissorLineGo.SetActive(false);
            if (_supernovaGo != null) _supernovaGo.SetActive(false);
            if (_fugaPillarGo != null) _fugaPillarGo.SetActive(false);
            if (_bloodDomeGo != null) _bloodDomeGo.SetActive(false);
            if (_todoRig != null) _todoRig.root.SetActive(false);
            if (_yujoRig != null) _yujoRig.root.SetActive(false);
            if (_boogieRingGo != null) _boogieRingGo.SetActive(false);
            if (_yujoDomainDomeGo != null) _yujoDomainDomeGo.SetActive(false);
            if (_angelRig != null) _angelRig.root.SetActive(false);
            if (_nobaraChamberGo != null) _nobaraChamberGo.SetActive(false);
            if (_blobkunaGo != null) _blobkunaGo.SetActive(false);
            if (_yujiDomainEnvGo != null) _yujiDomainEnvGo.SetActive(false);
            if (_megumiPuddleGo != null) _megumiPuddleGo.SetActive(false);
            if (_resonanceNailsGo != null) _resonanceNailsGo.SetActive(false);
            if (_jacobStonesGo != null) _jacobStonesGo.SetActive(false);
            if (_inumakiRecorderGo != null) _inumakiRecorderGo.SetActive(false);
            if (_yujoPurpleOrbGo != null) _yujoPurpleOrbGo.SetActive(false);
            for (int r = 0; r < _cursedRocks.Length; r++) if (_cursedRocks[r] != null) _cursedRocks[r].SetActive(false);
            _jacobStrikeFlashT = 0f;
            if (_courtroomGo != null) _courtroomGo.SetActive(false);
            if (_lockReticleGo != null) _lockReticleGo.SetActive(false);
            if (_waffleScarsGo != null) _waffleScarsGo.SetActive(false);
            if (_mahoRig != null) _mahoRig.root.SetActive(false);
            if (_agitoRig != null) _agitoRig.root.SetActive(false);
            _audio.PlayMusic("shinjuku_boss", true);
            ApplyShinjukuLighting(false, false, false);
            SetCursorLocked(false);
        }

        public void ExitToTitle()
        {
            if (!IsActive) return;
            IsActive = false;
            _paused = false;
            _bufCleave = 0f;
            ClearSceneObjects();
            if (_vfx != null) _vfx.ClearDynamicViews();
            _ui.SetActive(false);
            if (_fpHands != null) { Destroy(_fpHands); _fpHands = null; }

            // Restore lighting
            RenderSettings.fog = _savedFog;
            RenderSettings.fogColor = _savedFogCol;
            RenderSettings.fogDensity = _savedFogDens;
            RenderSettings.ambientSkyColor = _savedAmbSky;
            RenderSettings.ambientEquatorColor = _savedAmbEq;
            RenderSettings.ambientGroundColor = _savedAmbGr;
            if (_dirLight != null) { _dirLight.color = _savedDirCol; _dirLight.intensity = _savedDirInt; }

            SetCursorLocked(false);
            _audio.StopDeathMusic();
            _audio.PlayMusic("title");
            _onExitToTitle?.Invoke();
        }

        private void TogglePause()
        {
            if (!IsActive || _engine == null) return;
            if (_engine.phase == ShinjukuPhase.Victory || _engine.phase == ShinjukuPhase.Defeat) return;
            _paused = !_paused;
            _bufCleave = 0f;
            if (_ui != null) _ui.SyncInvertMouseX(_kb != null && _kb.invertMouseX);
            SetCursorLocked(ShouldLockCursor());
        }

        private bool ShouldLockCursor()
        {
            if (!IsActive || _paused || _engine == null) return false;
            if (_engine.worldSlashUnlocked) return false; // Unlock so player can click finale button!
            if (_engine.phase == ShinjukuPhase.DeadlySentencing) return false; // Unlock for 3-choice courtroom trial!
            return _engine.phase == ShinjukuPhase.Battle
                || _engine.phase == ShinjukuPhase.KashimoBattle
                || _engine.phase == ShinjukuPhase.YujiHigurumaBattle
                || _engine.phase == ShinjukuPhase.YutaYujiBattle
                || _engine.phase == ShinjukuPhase.MakiBattle
                || _engine.phase == ShinjukuPhase.KusakabeBattle
                || _engine.phase == ShinjukuPhase.MiguelLarueBattle
                || _engine.phase == ShinjukuPhase.AwakenedYujiBattle
                || _engine.phase == ShinjukuPhase.TodoYujiBattle
                || _engine.phase == ShinjukuPhase.YujoBattle
                || _engine.phase == ShinjukuPhase.AngelBattle
                || _engine.phase == ShinjukuPhase.YujiDomainBattle
                || _engine.phase == ShinjukuPhase.FinaleLastStand
                || _engine.phase == ShinjukuPhase.MarvelBattle;
        }

        private void SetCursorLocked(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!IsActive) return;
            if (!hasFocus) SetCursorLocked(false);
            else if (ShouldLockCursor()) SetCursorLocked(true);
        }

        private void BuildSceneObjects()
        {
            ClearSceneObjects();
            _root = new GameObject("ShinjukuShowdownRoot");
            for (int i = 0; i < _roundAssetsReady.Length; i++) _roundAssetsReady[i] = false;
            _prewarmNextRound = 2;
            _prewarmFrameCounter = 0;

            // Core shared arenas & Round 1 rigs only on immediate Enter() for near-instant startup!
            _rooftopView = ShinjukuModels.BuildShinjukuRooftop();
            _rooftopView.root.transform.SetParent(_root.transform, false);

            _ruinsRoot = ShinjukuModels.BuildShinjukuRuins(_engine.pillars);
            _ruinsRoot.transform.SetParent(_root.transform, false);
            _ruinsRoot.SetActive(false);

            _sukunaRig = ShinjukuModels.CreateSukuna();
            _sukunaRig.root.transform.SetParent(_root.transform, false);
            ApplyShadowTierToRig(_sukunaRig);

            if (_fpHands == null && _cam != null) _fpHands = ShinjukuModels.CreateSukunaFirstPersonHands(_cam.transform);

            _lockReticleGo = ShinjukuModels.CreateLockReticle();
            _lockReticleGo.transform.SetParent(_root.transform, false);
            _lockReticleGo.SetActive(false);

            _shrineGo = ShinjukuModels.CreateMalevolentShrine(out _shrineRuneMat);
            _shrineGo.transform.SetParent(_root.transform, false);
            _shrineGo.SetActive(false);

            // Opening giant 200% Hollow Purple sphere
            _openingPurpleOrb = ProceduralMeshes.AttachMesh(_root.transform, "OpeningPurpleOrb",
                ProceduralMeshes.GetSmoothSphere(28, 18), new Vector3(0f, 2.2f, -78f), Vector3.one * 8.5f,
                ProceduralMaterials.Unlit(0x9b2cff, 3.2f), default, false);
            _openingPurpleOrb.SetActive(false);

            // Unlimited Void giant enclosing Black Sphere (Cull Front) + Overhead Black Hole billboard
            _uvSphereMat = ProceduralMaterials.FromShader("Shaders/WarGodUnlimitedVoid");
            _uvSphereGo = ProceduralMeshes.AttachMesh(_root.transform, "UnlimitedVoidSphere",
                ProceduralMeshes.GetSmoothSphere(36, 24), Vector3.zero, Vector3.one * 92f, _uvSphereMat, default, false);
            _uvSphereGo.SetActive(false);

            _uvBlackHoleMat = ProceduralMaterials.FromShader("Shaders/WarGodBlackHole");
            _uvBlackHoleGo = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Destroy(_uvBlackHoleGo.GetComponent<Collider>());
            _uvBlackHoleGo.name = "UnlimitedVoidBlackHole";
            _uvBlackHoleGo.transform.SetParent(_root.transform, false);
            _uvBlackHoleGo.transform.localScale = Vector3.one * 34f;
            _uvBlackHoleGo.GetComponent<Renderer>().sharedMaterial = _uvBlackHoleMat;
            _uvBlackHoleGo.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            _uvBlackHoleGo.SetActive(false);

            // World-Cutting Slash gigantic jagged blade plane
            _worldSlashBladeGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(_worldSlashBladeGo.GetComponent<Collider>());
            _worldSlashBladeGo.name = "WorldSlashRift";
            _worldSlashBladeGo.transform.SetParent(_root.transform, false);
            _worldSlashBladeGo.transform.localScale = new Vector3(68f, 0.35f, 4.2f);
            _worldSlashBladeGo.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.Unlit(0xffffff, 4.0f);
            _worldSlashBladeGo.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            _worldSlashBladeGo.SetActive(false);

            // Emerald healing tether from Agito -> Sukuna
            GameObject htGo = new GameObject("AgitoHealTether");
            htGo.transform.SetParent(_root.transform, false);
            _healTetherLr = htGo.AddComponent<LineRenderer>();
            _healTetherLr.positionCount = 2;
            _healTetherLr.startWidth = 0.14f; _healTetherLr.endWidth = 0.08f;
            _healTetherLr.material = ProceduralMaterials.Unlit(0x38ffaa, 2.2f);
            _healTetherLr.enabled = false;

            EnsureRoundAssets(1);
        }

        private void EnsureHeianRig()
        {
            if (_root == null || _heianRig != null) return;
            _heianRig = ShinjukuModels.CreateHeianSukuna();
            _heianRig.root.transform.SetParent(_root.transform, false);
            _heianRig.root.SetActive(false);
            ApplyShadowTierToRig(_heianRig);
        }

        private void EnsureYujiRig()
        {
            if (_root == null || _yujiRig != null) return;
            _yujiRig = ShinjukuModels.CreateYuji();
            _yujiRig.root.transform.SetParent(_root.transform, false);
            _yujiRig.root.SetActive(false);
            ApplyShadowTierToRig(_yujiRig);
        }

        private void EnsureWaffleScars()
        {
            if (_root == null || _waffleScarsGo != null) return;
            _waffleScarsGo = ShinjukuModels.CreateWaffleFloorScars();
            _waffleScarsGo.transform.SetParent(_root.transform, false);
            _waffleScarsGo.SetActive(false);
        }

        private void EnsureBlobkuna()
        {
            if (_root == null || _blobkunaGo != null) return;
            _blobkunaGo = ShinjukuModels.CreateBlobkuna();
            _blobkunaGo.transform.SetParent(_root.transform, false);
            _blobkunaGo.SetActive(false);
        }

        private void EnsureJacobPillar()
        {
            if (_root == null || _jacobPillarGo != null) return;
            _jacobPillarGo = ShinjukuModels.CreateJacobLadderPillar();
            _jacobPillarGo.transform.SetParent(_root.transform, false);
            _jacobPillarGo.SetActive(false);
        }

        private void EnsureHwbSphere()
        {
            if (_root == null || _hwbSphereGo != null) return;
            _hwbSphereGo = ShinjukuModels.CreateHwbSphere();
            _hwbSphereGo.transform.SetParent(_root.transform, false);
            _hwbSphereGo.SetActive(false);
        }

        private void EnsureScissorLine()
        {
            if (_root == null || _scissorLineGo != null) return;
            _scissorLineGo = ShinjukuModels.CreateScissorLineVfx();
            _scissorLineGo.transform.SetParent(_root.transform, false);
            _scissorLineGo.SetActive(false);
        }

        private void EnsureTodoAndRocks()
        {
            if (_root == null) return;
            if (_todoRig == null)
            {
                _todoRig = ShinjukuModels.CreateTodo();
                _todoRig.root.transform.SetParent(_root.transform, false);
                _todoRig.root.SetActive(false);
                ApplyShadowTierToRig(_todoRig);
            }
            if (_boogieRingGo == null)
            {
                _boogieRingGo = ShinjukuModels.CreateBoogieClapRing();
                _boogieRingGo.transform.SetParent(_root.transform, false);
                _boogieRingGo.SetActive(false);
            }
            for (int r = 0; r < _cursedRocks.Length; r++)
            {
                if (_cursedRocks[r] == null)
                {
                    _cursedRocks[r] = ShinjukuModels.CreateCursedRock(r);
                    _cursedRocks[r].transform.SetParent(_root.transform, false);
                    _cursedRocks[r].SetActive(false);
                }
            }
        }

        public void EnsureRoundAssets(int round)
        {
            if (_root == null || round < 1 || round > 13 || _roundAssetsReady[round]) return;
            switch (round)
            {
                case 1:
                    if (_gojoRig == null)
                    {
                        _gojoRig = ShinjukuModels.CreateGojo();
                        _gojoRig.root.transform.SetParent(_root.transform, false);
                        _gojoRig.root.SetActive(false);
                        ApplyShadowTierToRig(_gojoRig);
                    }
                    if (_gojoCorpseGo == null)
                    {
                        _gojoCorpseGo = ShinjukuModels.CreateGojoBisectedCorpse();
                        _gojoCorpseGo.transform.SetParent(_root.transform, false);
                        _gojoCorpseGo.SetActive(false);
                    }
                    if (_mahoRig == null)
                    {
                        _mahoRig = ShinjukuModels.CreateMahoraga();
                        _mahoRig.root.transform.SetParent(_root.transform, false);
                        _mahoRig.root.SetActive(false);
                        ApplyShadowTierToRig(_mahoRig);
                    }
                    if (_agitoRig == null)
                    {
                        _agitoRig = ShinjukuModels.CreateAgito();
                        _agitoRig.root.transform.SetParent(_root.transform, false);
                        _agitoRig.root.SetActive(false);
                        ApplyShadowTierToRig(_agitoRig);
                    }
                    break;
                case 2:
                    EnsureHeianRig();
                    EnsureWaffleScars();
                    if (_kashimoRig == null)
                    {
                        _kashimoRig = ShinjukuModels.CreateKashimo();
                        _kashimoRig.root.transform.SetParent(_root.transform, false);
                        _kashimoRig.root.SetActive(false);
                        ApplyShadowTierToRig(_kashimoRig);
                    }
                    if (_waffleGridGo == null)
                    {
                        _waffleGridGo = ShinjukuModels.CreateWaffleSlashGrid();
                        _waffleGridGo.transform.SetParent(_root.transform, false);
                        _waffleGridGo.SetActive(false);
                    }
                    break;
                case 3:
                    EnsureHeianRig();
                    EnsureYujiRig();
                    EnsureWaffleScars();
                    if (_higuRig == null)
                    {
                        _higuRig = ShinjukuModels.CreateHiguruma();
                        _higuRig.root.transform.SetParent(_root.transform, false);
                        _higuRig.root.SetActive(false);
                        ApplyShadowTierToRig(_higuRig);
                    }
                    if (_courtroomGo == null)
                    {
                        _courtroomGo = ShinjukuModels.CreateCourtroomScene();
                        _courtroomGo.transform.SetParent(_root.transform, false);
                        _courtroomGo.SetActive(false);
                    }
                    break;
                case 4:
                    EnsureHeianRig();
                    EnsureYujiRig();
                    EnsureWaffleScars();
                    EnsureHwbSphere();
                    EnsureJacobPillar();
                    if (_yutaRig == null)
                    {
                        _yutaRig = ShinjukuModels.CreateYuta();
                        _yutaRig.root.transform.SetParent(_root.transform, false);
                        _yutaRig.root.SetActive(false);
                        ApplyShadowTierToRig(_yutaRig);
                    }
                    if (_rikaRig == null)
                    {
                        _rikaRig = ShinjukuModels.CreateRika();
                        _rikaRig.root.transform.SetParent(_root.transform, false);
                        _rikaRig.root.SetActive(false);
                        ApplyShadowTierToRig(_rikaRig);
                    }
                    if (_yutaDomainGo == null)
                    {
                        _yutaDomainGo = ShinjukuModels.CreateYutaDomainScene();
                        _yutaDomainGo.transform.SetParent(_root.transform, false);
                        _yutaDomainGo.SetActive(false);
                    }
                    break;
                case 5:
                    EnsureHeianRig();
                    EnsureWaffleScars();
                    if (_makiRig == null)
                    {
                        _makiRig = ShinjukuModels.CreateMaki();
                        _makiRig.root.transform.SetParent(_root.transform, false);
                        _makiRig.root.SetActive(false);
                        ApplyShadowTierToRig(_makiRig);
                    }
                    break;
                case 6:
                    EnsureHeianRig();
                    EnsureWaffleScars();
                    if (_kusaRig == null)
                    {
                        _kusaRig = ShinjukuModels.CreateKusakabe();
                        _kusaRig.root.transform.SetParent(_root.transform, false);
                        _kusaRig.root.SetActive(false);
                        ApplyShadowTierToRig(_kusaRig);
                    }
                    if (_simpleDomainGo == null)
                    {
                        _simpleDomainGo = ShinjukuModels.CreateSimpleDomainRing();
                        _simpleDomainGo.transform.SetParent(_root.transform, false);
                        _simpleDomainGo.SetActive(false);
                    }
                    if (_xSlashGo == null)
                    {
                        _xSlashGo = ShinjukuModels.CreateXSlashVfx();
                        _xSlashGo.transform.SetParent(_root.transform, false);
                        _xSlashGo.SetActive(false);
                    }
                    break;
                case 7:
                    EnsureHeianRig();
                    EnsureYujiRig();
                    EnsureWaffleScars();
                    if (_miguelRig == null)
                    {
                        _miguelRig = ShinjukuModels.CreateMiguel();
                        _miguelRig.root.transform.SetParent(_root.transform, false);
                        _miguelRig.root.SetActive(false);
                        ApplyShadowTierToRig(_miguelRig);
                    }
                    if (_larueRig == null)
                    {
                        _larueRig = ShinjukuModels.CreateLarue();
                        _larueRig.root.transform.SetParent(_root.transform, false);
                        _larueRig.root.SetActive(false);
                        ApplyShadowTierToRig(_larueRig);
                    }
                    if (_larueHandGo == null)
                    {
                        _larueHandGo = ShinjukuModels.CreateLarueSpectralHand();
                        _larueHandGo.transform.SetParent(_root.transform, false);
                        _larueHandGo.SetActive(false);
                    }
                    break;
                case 8:
                    EnsureHeianRig();
                    EnsureYujiRig();
                    EnsureWaffleScars();
                    EnsureScissorLine();
                    if (_chosoRig == null)
                    {
                        _chosoRig = ShinjukuModels.CreateChoso();
                        _chosoRig.root.transform.SetParent(_root.transform, false);
                        _chosoRig.root.SetActive(false);
                        ApplyShadowTierToRig(_chosoRig);
                    }
                    if (_supernovaGo == null)
                    {
                        _supernovaGo = ShinjukuModels.CreateSupernovaOrbs();
                        _supernovaGo.transform.SetParent(_root.transform, false);
                        _supernovaGo.SetActive(false);
                    }
                    if (_fugaPillarGo == null)
                    {
                        _fugaPillarGo = ShinjukuModels.CreateFugaInfernoPillar();
                        _fugaPillarGo.transform.SetParent(_root.transform, false);
                        _fugaPillarGo.SetActive(false);
                    }
                    if (_bloodDomeGo == null)
                    {
                        _bloodDomeGo = ShinjukuModels.CreateBloodShieldDome();
                        _bloodDomeGo.transform.SetParent(_root.transform, false);
                        _bloodDomeGo.SetActive(false);
                    }
                    break;
                case 9:
                    EnsureHeianRig();
                    EnsureYujiRig();
                    EnsureWaffleScars();
                    EnsureScissorLine();
                    EnsureTodoAndRocks();
                    if (_yujoRig == null)
                    {
                        _yujoRig = ShinjukuModels.CreateYujoSilhouette();
                        _yujoRig.root.transform.SetParent(_root.transform, false);
                        _yujoRig.root.SetActive(false);
                        ApplyShadowTierToRig(_yujoRig);
                    }
                    break;
                case 10:
                    EnsureHeianRig();
                    EnsureWaffleScars();
                    EnsureHwbSphere();
                    if (_yujoRig == null)
                    {
                        _yujoRig = ShinjukuModels.CreateYujoSilhouette();
                        _yujoRig.root.transform.SetParent(_root.transform, false);
                        _yujoRig.root.SetActive(false);
                        ApplyShadowTierToRig(_yujoRig);
                    }
                    if (_yujoDomainDomeGo == null)
                    {
                        _yujoDomainDomeGo = ShinjukuModels.CreateYujoDomainDome();
                        _yujoDomainDomeGo.transform.SetParent(_root.transform, false);
                        _yujoDomainDomeGo.SetActive(false);
                    }
                    if (_inumakiRecorderGo == null)
                    {
                        _inumakiRecorderGo = ShinjukuModels.CreateInumakiRecorder();
                        _inumakiRecorderGo.transform.SetParent(_root.transform, false);
                        _inumakiRecorderGo.SetActive(false);
                    }
                    if (_yujoPurpleOrbGo == null)
                    {
                        _yujoPurpleOrbGo = ShinjukuModels.CreateYujoUnstablePurple();
                        _yujoPurpleOrbGo.transform.SetParent(_root.transform, false);
                        _yujoPurpleOrbGo.SetActive(false);
                    }
                    break;
                case 11:
                    EnsureHeianRig();
                    EnsureYujiRig();
                    EnsureWaffleScars();
                    EnsureTodoAndRocks();
                    EnsureJacobPillar();
                    if (_angelRig == null)
                    {
                        _angelRig = ShinjukuModels.CreateAngel();
                        _angelRig.root.transform.SetParent(_root.transform, false);
                        _angelRig.root.SetActive(false);
                        ApplyShadowTierToRig(_angelRig);
                    }
                    if (_jacobStonesGo == null)
                    {
                        _jacobStonesGo = ShinjukuModels.CreateJacobSteppingStones();
                        _jacobStonesGo.transform.SetParent(_root.transform, false);
                        _jacobStonesGo.SetActive(false);
                    }
                    break;
                case 12:
                    EnsureHeianRig();
                    EnsureYujiRig();
                    EnsureWaffleScars();
                    EnsureHwbSphere();
                    EnsureBlobkuna();
                    if (_nobaraChamberGo == null)
                    {
                        _nobaraChamberGo = ShinjukuModels.CreateNobaraResonanceChamber(out _nobaraChamberRig, out _nobaraChamberSpot, out _nobaraChamberFlashGo);
                        _nobaraChamberGo.transform.SetParent(_root.transform, false);
                        _nobaraChamberGo.SetActive(false);
                        ApplyShadowTierToRig(_nobaraChamberRig);
                    }
                    if (_yujiDomainEnvGo == null)
                    {
                        _yujiDomainEnvGo = ShinjukuModels.CreateYujiDomainEnv();
                        _yujiDomainEnvGo.transform.SetParent(_root.transform, false);
                        _yujiDomainEnvGo.SetActive(false);
                    }
                    if (_megumiPuddleGo == null)
                    {
                        _megumiPuddleGo = ShinjukuModels.CreateMegumiShadowPuddle();
                        _megumiPuddleGo.transform.SetParent(_root.transform, false);
                        _megumiPuddleGo.SetActive(false);
                    }
                    if (_resonanceNailsGo == null)
                    {
                        _resonanceNailsGo = ShinjukuModels.CreateResonanceNails();
                        _resonanceNailsGo.transform.SetParent(_root.transform, false);
                        _resonanceNailsGo.SetActive(false);
                    }
                    break;
                case 13:
                    EnsureHeianRig();
                    EnsureWaffleScars();
                    EnsureBlobkuna();
                    if (_fatSpideyRig == null)
                    {
                        _fatSpideyRig = MarvelModels.CreateFatSpidey(out _fatSpideySausage);
                        _fatSpideyRig.root.transform.SetParent(_root.transform, false);
                        ApplyShadowTierToRig(_fatSpideyRig);
                    }
                    if (_clownSpideyRig == null)
                    {
                        _clownSpideyRig = MarvelModels.CreateClownSpidey(out _clownSpideySausage);
                        _clownSpideyRig.root.transform.SetParent(_root.transform, false);
                        ApplyShadowTierToRig(_clownSpideyRig);
                    }
                    if (_mjSpideyRig == null)
                    {
                        _mjSpideyRig = MarvelModels.CreateMjSpidey();
                        _mjSpideyRig.root.transform.SetParent(_root.transform, false);
                        ApplyShadowTierToRig(_mjSpideyRig);
                    }
                    if (_dogGuardRig == null)
                    {
                        _dogGuardRig = MarvelModels.CreateDogGuard();
                        _dogGuardRig.root.transform.SetParent(_root.transform, false);
                        ApplyShadowTierToRig(_dogGuardRig);
                    }
                    if (_narratorRig == null)
                    {
                        _narratorRig = MarvelModels.CreateNarrator();
                        _narratorRig.root.transform.SetParent(_root.transform, false);
                        ApplyShadowTierToRig(_narratorRig);
                    }
                    if (_antManRig == null)
                    {
                        _antManRig = MarvelModels.CreateAntMan();
                        _antManRig.root.transform.SetParent(_root.transform, false);
                        ApplyShadowTierToRig(_antManRig);
                    }
                    for (int rc = 0; rc < _raccoonPool.Length; rc++)
                    {
                        if (_raccoonPool[rc] == null)
                        {
                            _raccoonPool[rc] = MarvelModels.CreateRaccoon();
                            _raccoonPool[rc].transform.SetParent(_root.transform, false);
                        }
                    }
                    if (_phoneRoomGo == null)
                    {
                        _phoneRoomGo = MarvelModels.CreatePhoneCutsceneRoom(out _phoneRoomSpidey, out _phonePropPivot, out _phoneRoomLight);
                        _phoneRoomGo.transform.SetParent(_root.transform, false);
                        ApplyShadowTierToRig(_phoneRoomSpidey);
                    }
                    if (_restaurant67Go == null)
                    {
                        _restaurant67Go = MarvelModels.CreateRestaurant67Env(_uiFontCache);
                        _restaurant67Go.transform.SetParent(_root.transform, false);
                    }
                    if (_poopFaceGo == null)
                    {
                        _poopFaceGo = MarvelModels.CreatePoopFaceSplatter();
                        _poopFaceGo.transform.SetParent(_root.transform, false);
                    }
                    if (_webWrapGo == null)
                    {
                        _webWrapGo = MarvelModels.CreateWebWrapOverlay();
                        _webWrapGo.transform.SetParent(_root.transform, false);
                    }
                    if (_cryTearsGo == null)
                    {
                        _cryTearsGo = MarvelModels.CreateCryTearsEffect();
                        _cryTearsGo.transform.SetParent(_root.transform, false);
                    }
                    break;
            }
            _roundAssetsReady[round] = true;
        }

        public void EnsureAllCastAssets()
        {
            for (int r = 1; r <= 13; r++) EnsureRoundAssets(r);
            _prewarmNextRound = 14;
        }

        public void EnsureAssetsForPhase(ShinjukuPhase phase)
        {
            switch (phase)
            {
                case ShinjukuPhase.IntroBlack:
                case ShinjukuPhase.IntroOrbit:
                case ShinjukuPhase.OpeningCharge:
                case ShinjukuPhase.OpeningDodge:
                case ShinjukuPhase.RuinTransition:
                case ShinjukuPhase.GojoLanding:
                case ShinjukuPhase.Battle:
                case ShinjukuPhase.WorldSlash:
                    EnsureRoundAssets(1);
                    break;
                case ShinjukuPhase.KashimoIntro:
                case ShinjukuPhase.KashimoBattle:
                case ShinjukuPhase.HeianTransform:
                case ShinjukuPhase.KashimoWaffleFinisher:
                    EnsureRoundAssets(2);
                    break;
                case ShinjukuPhase.YujiHigurumaIntro:
                case ShinjukuPhase.YujiHigurumaBattle:
                case ShinjukuPhase.DeadlySentencing:
                case ShinjukuPhase.HigurumaPassSword:
                    EnsureRoundAssets(3);
                    break;
                case ShinjukuPhase.YutaYujiIntro:
                case ShinjukuPhase.YutaYujiBattle:
                case ShinjukuPhase.YutaWorldSlashFinisher:
                    EnsureRoundAssets(4);
                    break;
                case ShinjukuPhase.MakiAmbush:
                case ShinjukuPhase.MakiBattle:
                case ShinjukuPhase.MakiBlackFlashFinisher:
                    EnsureRoundAssets(5);
                    break;
                case ShinjukuPhase.KusakabeIntro:
                case ShinjukuPhase.KusakabeBattle:
                case ShinjukuPhase.KusakabeXSlashFinisher:
                    EnsureRoundAssets(6);
                    break;
                case ShinjukuPhase.MiguelLarueIntro:
                case ShinjukuPhase.MiguelLarueBattle:
                case ShinjukuPhase.YujiReturnBlackFlash:
                    EnsureRoundAssets(7);
                    break;
                case ShinjukuPhase.AwakenedYujiBattle:
                case ShinjukuPhase.FugaFurnaceClimax:
                    EnsureRoundAssets(8);
                    break;
                case ShinjukuPhase.TodoYujiIntro:
                case ShinjukuPhase.TodoYujiBattle:
                case ShinjukuPhase.YujoTeaserOutro:
                    EnsureRoundAssets(9);
                    break;
                case ShinjukuPhase.YujoBattle:
                case ShinjukuPhase.YujoPurpleClimax:
                case ShinjukuPhase.YujoCollapseOutro:
                    EnsureRoundAssets(10);
                    break;
                case ShinjukuPhase.AngelIntro:
                case ShinjukuPhase.AngelBattle:
                case ShinjukuPhase.AngelClimbFinisher:
                    EnsureRoundAssets(11);
                    break;
                case ShinjukuPhase.YujiDomainIntro:
                case ShinjukuPhase.YujiDomainBattle:
                case ShinjukuPhase.NobaraResonanceCutscene:
                case ShinjukuPhase.FinaleLastStand:
                case ShinjukuPhase.CanonEndingOutro:
                case ShinjukuPhase.IfEndingOutro:
                    EnsureRoundAssets(12);
                    break;
                case ShinjukuPhase.MarvelPhoneCutscene:
                case ShinjukuPhase.MarvelBattle:
                case ShinjukuPhase.MarvelFinisherOutro:
                    EnsureRoundAssets(13);
                    break;
                default:
                    EnsureRoundAssets(Mathf.Clamp(_activeRoundNum, 1, 13));
                    break;
            }
        }

        private void ClearDynamicObjects()
        {
            foreach (var kv in _orbViews)
            {
                GameObject go = kv.Value;
                if (go != null)
                {
                    if (_root != null && _orbViewKinds.TryGetValue(kv.Key, out string kind))
                    {
                        if (!_orbPools.TryGetValue(kind, out Stack<GameObject> pool))
                        {
                            pool = new Stack<GameObject>();
                            _orbPools[kind] = pool;
                        }
                        if (pool.Count < MAX_ORB_POOL_PER_KIND) { go.SetActive(false); pool.Push(go); continue; }
                    }
                    Destroy(go);
                }
            }
            _orbViews.Clear();
            _orbViewKinds.Clear();
            foreach (var kv in _slashViews)
            {
                if (kv.Value != null)
                {
                    if (_root != null && _slashPool.Count < MAX_SLASH_POOL) { kv.Value.SetActive(false); _slashPool.Push(kv.Value); }
                    else Destroy(kv.Value);
                }
            }
            _slashViews.Clear();
            for (int i = 0; i < _tempBolts.Count; i++)
            {
                FxBolt b = _tempBolts[i];
                if (b.go != null)
                {
                    if (_root != null && _boltPool.Count < MAX_BOLT_POOL) { b.go.SetActive(false); _boltPool.Push(b); }
                    else Destroy(b.go);
                }
            }
            _tempBolts.Clear();
            foreach (var kv in _webShotViews)
            {
                if (kv.Value != null)
                {
                    if (_root != null && _webShotPool.Count < MAX_WEB_POOL) { kv.Value.SetActive(false); _webShotPool.Push(kv.Value); }
                    else Destroy(kv.Value);
                }
            }
            _webShotViews.Clear();
        }

        private void ClearSceneObjects()
        {
            ClearDynamicObjects();
            if (_sukunaRig != null) { _sukunaRig.Dispose(); _sukunaRig = null; }
            if (_heianRig != null) { _heianRig.Dispose(); _heianRig = null; }
            if (_waffleGridGo != null) { Destroy(_waffleGridGo); _waffleGridGo = null; }
            if (_gojoRig != null) { _gojoRig.Dispose(); _gojoRig = null; }
            if (_kashimoRig != null) { _kashimoRig.Dispose(); _kashimoRig = null; }
            if (_yujiRig != null) { _yujiRig.Dispose(); _yujiRig = null; }
            if (_higuRig != null) { _higuRig.Dispose(); _higuRig = null; }
            if (_yutaRig != null) { _yutaRig.Dispose(); _yutaRig = null; }
            if (_rikaRig != null) { _rikaRig.Dispose(); _rikaRig = null; }
            if (_yutaDomainGo != null) { Destroy(_yutaDomainGo); _yutaDomainGo = null; }
            if (_hwbSphereGo != null) { Destroy(_hwbSphereGo); _hwbSphereGo = null; }
            if (_jacobPillarGo != null) { Destroy(_jacobPillarGo); _jacobPillarGo = null; }
            if (_makiRig != null) { _makiRig.Dispose(); _makiRig = null; }
            if (_kusaRig != null) { _kusaRig.Dispose(); _kusaRig = null; }
            if (_simpleDomainGo != null) { Destroy(_simpleDomainGo); _simpleDomainGo = null; }
            if (_xSlashGo != null) { Destroy(_xSlashGo); _xSlashGo = null; }
            if (_miguelRig != null) { _miguelRig.Dispose(); _miguelRig = null; }
            if (_larueRig != null) { _larueRig.Dispose(); _larueRig = null; }
            if (_chosoRig != null) { _chosoRig.Dispose(); _chosoRig = null; }
            if (_larueHandGo != null) { Destroy(_larueHandGo); _larueHandGo = null; }
            if (_scissorLineGo != null) { Destroy(_scissorLineGo); _scissorLineGo = null; }
            if (_supernovaGo != null) { Destroy(_supernovaGo); _supernovaGo = null; }
            if (_fugaPillarGo != null) { Destroy(_fugaPillarGo); _fugaPillarGo = null; }
            if (_bloodDomeGo != null) { Destroy(_bloodDomeGo); _bloodDomeGo = null; }
            if (_todoRig != null) { _todoRig.Dispose(); _todoRig = null; }
            if (_yujoRig != null) { _yujoRig.Dispose(); _yujoRig = null; }
            if (_boogieRingGo != null) { Destroy(_boogieRingGo); _boogieRingGo = null; }
            if (_yujoDomainDomeGo != null) { Destroy(_yujoDomainDomeGo); _yujoDomainDomeGo = null; }
            if (_inumakiRecorderGo != null) { Destroy(_inumakiRecorderGo); _inumakiRecorderGo = null; }
            if (_yujoPurpleOrbGo != null) { Destroy(_yujoPurpleOrbGo); _yujoPurpleOrbGo = null; }
            if (_angelRig != null) { _angelRig.Dispose(); _angelRig = null; }
            if (_nobaraChamberRig != null) { _nobaraChamberRig.Dispose(); _nobaraChamberRig = null; }
            if (_nobaraChamberGo != null) { Destroy(_nobaraChamberGo); _nobaraChamberGo = null; }
            if (_blobkunaGo != null) { Destroy(_blobkunaGo); _blobkunaGo = null; }
            if (_yujiDomainEnvGo != null) { Destroy(_yujiDomainEnvGo); _yujiDomainEnvGo = null; }
            if (_megumiPuddleGo != null) { Destroy(_megumiPuddleGo); _megumiPuddleGo = null; }
            if (_resonanceNailsGo != null) { Destroy(_resonanceNailsGo); _resonanceNailsGo = null; }
            if (_jacobStonesGo != null) { Destroy(_jacobStonesGo); _jacobStonesGo = null; }
            if (_fatSpideyRig != null) { _fatSpideyRig.Dispose(); _fatSpideyRig = null; }
            if (_clownSpideyRig != null) { _clownSpideyRig.Dispose(); _clownSpideyRig = null; }
            if (_mjSpideyRig != null) { _mjSpideyRig.Dispose(); _mjSpideyRig = null; }
            if (_dogGuardRig != null) { _dogGuardRig.Dispose(); _dogGuardRig = null; }
            if (_narratorRig != null) { _narratorRig.Dispose(); _narratorRig = null; }
            if (_antManRig != null) { _antManRig.Dispose(); _antManRig = null; }
            if (_phoneRoomSpidey != null) { _phoneRoomSpidey.Dispose(); _phoneRoomSpidey = null; }
            for (int rc = 0; rc < _raccoonPool.Length; rc++) { if (_raccoonPool[rc] != null) { Destroy(_raccoonPool[rc]); _raccoonPool[rc] = null; } }
            if (_phoneRoomGo != null) { Destroy(_phoneRoomGo); _phoneRoomGo = null; }
            if (_restaurant67Go != null) { Destroy(_restaurant67Go); _restaurant67Go = null; }
            if (_poopFaceGo != null) { Destroy(_poopFaceGo); _poopFaceGo = null; }
            if (_webWrapGo != null) { Destroy(_webWrapGo); _webWrapGo = null; }
            if (_cryTearsGo != null) { Destroy(_cryTearsGo); _cryTearsGo = null; }
            for (int r = 0; r < _cursedRocks.Length; r++)
            {
                if (_cursedRocks[r] != null) { Destroy(_cursedRocks[r]); _cursedRocks[r] = null; }
            }
            if (_courtroomGo != null) { Destroy(_courtroomGo); _courtroomGo = null; }
            if (_lockReticleGo != null) { Destroy(_lockReticleGo); _lockReticleGo = null; }
            if (_waffleScarsGo != null) { Destroy(_waffleScarsGo); _waffleScarsGo = null; }
            if (_gojoCorpseGo != null) { Destroy(_gojoCorpseGo); _gojoCorpseGo = null; }
            if (_mahoRig != null) { _mahoRig.Dispose(); _mahoRig = null; }
            if (_agitoRig != null) { _agitoRig.Dispose(); _agitoRig = null; }
            if (_rooftopView != null) { _rooftopView.Dispose(); _rooftopView = null; }
            if (_uvSphereMat != null) { Destroy(_uvSphereMat); _uvSphereMat = null; }
            if (_uvBlackHoleMat != null) { Destroy(_uvBlackHoleMat); _uvBlackHoleMat = null; }
            if (_shrineRuneMat != null) { Destroy(_shrineRuneMat); _shrineRuneMat = null; }
            _orbPools.Clear();
            _orbViewKinds.Clear();
            _slashPool.Clear();
            _boltPool.Clear();
            _webShotPool.Clear();
            _aliveIdsScratch.Clear();
            _deadIdsScratch.Clear();
            for (int i = 0; i < _roundAssetsReady.Length; i++) _roundAssetsReady[i] = false;
            _prewarmNextRound = 2;
            _prewarmFrameCounter = 0;
            if (_root != null) { Destroy(_root); _root = null; }
        }

        private void ApplyShinjukuLighting(bool inRuins, bool shrineOpen, bool uvOpen, bool yutaDomainOpen = false, bool yujiDomainOpen = false, bool restaurant67Open = false)
        {
            if (restaurant67Open)
            {
                RenderSettings.fog = true;
                RenderSettings.fogColor = new Color(0.95f, 0.84f, 0.66f);
                RenderSettings.fogDensity = 0.0062f;
                RenderSettings.ambientSkyColor = new Color(1.0f, 0.90f, 0.72f);
                RenderSettings.ambientEquatorColor = new Color(0.92f, 0.78f, 0.56f);
                RenderSettings.ambientGroundColor = new Color(0.58f, 0.44f, 0.30f);
                if (_dirLight != null) { _dirLight.color = new Color(1.0f, 0.92f, 0.78f); _dirLight.intensity = 1.25f; }
                return;
            }
            if (uvOpen)
            {
                RenderSettings.fog = false;
                RenderSettings.ambientSkyColor = new Color(0.28f, 0.36f, 0.62f);
                RenderSettings.ambientEquatorColor = new Color(0.22f, 0.28f, 0.48f);
                RenderSettings.ambientGroundColor = new Color(0.14f, 0.16f, 0.28f);
                if (_dirLight != null) { _dirLight.color = new Color(0.75f, 0.88f, 1f); _dirLight.intensity = 1.45f; }
                return;
            }
            if (yujiDomainOpen && !shrineOpen)
            {
                RenderSettings.fog = true;
                RenderSettings.fogColor = new Color(0.76f, 0.84f, 0.92f);
                RenderSettings.fogDensity = 0.011f;
                RenderSettings.ambientSkyColor = new Color(0.84f, 0.90f, 0.98f);
                RenderSettings.ambientEquatorColor = new Color(0.72f, 0.78f, 0.88f);
                RenderSettings.ambientGroundColor = new Color(0.56f, 0.62f, 0.70f);
                if (_dirLight != null) { _dirLight.color = new Color(0.95f, 0.97f, 1.0f); _dirLight.intensity = 2.0f; }
                return;
            }
            RenderSettings.fog = true;
            if (shrineOpen)
            {
                RenderSettings.fogColor = new Color(0.24f, 0.04f, 0.07f);
                RenderSettings.fogDensity = 0.011f;
                RenderSettings.ambientSkyColor = new Color(0.68f, 0.24f, 0.28f);
                RenderSettings.ambientEquatorColor = new Color(0.45f, 0.18f, 0.20f);
                RenderSettings.ambientGroundColor = new Color(0.24f, 0.10f, 0.12f);
                if (_dirLight != null) { _dirLight.color = new Color(1.0f, 0.48f, 0.48f); _dirLight.intensity = 1.8f; }
            }
            else if (yutaDomainOpen)
            {
                RenderSettings.fogColor = new Color(0.24f, 0.13f, 0.20f);
                RenderSettings.fogDensity = 0.0086f;
                RenderSettings.ambientSkyColor = new Color(0.72f, 0.56f, 0.66f);
                RenderSettings.ambientEquatorColor = new Color(0.54f, 0.40f, 0.48f);
                RenderSettings.ambientGroundColor = new Color(0.28f, 0.18f, 0.24f);
                if (_dirLight != null) { _dirLight.color = new Color(1.0f, 0.84f, 0.90f); _dirLight.intensity = 1.95f; }
            }
            else if (inRuins)
            {
                RenderSettings.fogColor = new Color(0.14f, 0.12f, 0.22f);
                RenderSettings.fogDensity = 0.0082f;
                RenderSettings.ambientSkyColor = new Color(0.56f, 0.64f, 0.86f);
                RenderSettings.ambientEquatorColor = new Color(0.42f, 0.40f, 0.56f);
                RenderSettings.ambientGroundColor = new Color(0.26f, 0.22f, 0.32f);
                if (_dirLight != null) { _dirLight.color = new Color(0.84f, 0.88f, 1f); _dirLight.intensity = 1.95f; }
            }
            else
            {
                RenderSettings.fogColor = new Color(0.09f, 0.08f, 0.18f);
                RenderSettings.fogDensity = 0.0038f;
                RenderSettings.ambientSkyColor = new Color(0.52f, 0.58f, 0.84f);
                RenderSettings.ambientEquatorColor = new Color(0.40f, 0.38f, 0.58f);
                RenderSettings.ambientGroundColor = new Color(0.24f, 0.22f, 0.36f);
                if (_dirLight != null) { _dirLight.color = new Color(0.82f, 0.88f, 1f); _dirLight.intensity = 1.75f; }
            }
        }

        public void Tick(float dt)
        {
            if (!IsActive || _engine == null) return;
            if (_showcaseMode) return;
            if (_kb == null) return;

            _kb.UpdateFrameState();

            if (_kb.IsPauseDown()) TogglePause();
            if (!_paused && _kb.IsCamToggleDown()) { _isFps = !_isFps; _camPitch = _isFps ? 0f : -0.10f; }

            // Auto unlock cursor whenever World Slash button appears or game ends
            bool wantLock = ShouldLockCursor();
            if (!wantLock && Cursor.lockState == CursorLockMode.Locked) SetCursorLocked(false);

            bool swallowLmb = false;
            if (wantLock && Cursor.lockState != CursorLockMode.Locked && _kb.IsPrimaryMouseClickDown())
            {
                bool overUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
                if (!overUi) { SetCursorLocked(true); swallowLmb = true; }
            }

            bool inActiveBattle = IsActiveCombatPhase(_engine.phase);
            if (!_paused && _engine.phase == ShinjukuPhase.DeadlySentencing && _engine.trialChoice < 0)
            {
                int trialChoice = _kb.GetTrialChoiceDown();
                if (trialChoice >= 0) _engine.SubmitTrialChoice(trialChoice);
            }
            if (!_paused && inActiveBattle && Application.isFocused)
            {
                Vector2 lookDelta = _kb.GetLookDelta(dt, Cursor.lockState == CursorLockMode.Locked);
                if (lookDelta.sqrMagnitude > 0f)
                {
                    _camYaw += lookDelta.x;
                    _camPitch = Mathf.Clamp(_camPitch + lookDelta.y, -0.52f, 0.65f);
                }
            }

            // Background frame-sliced pre-warming of later chapters during non-combat cutscenes/intros
            if (!_paused && !inActiveBattle && _prewarmNextRound <= 13 && _root != null)
            {
                _prewarmFrameCounter++;
                if ((_prewarmFrameCounter & 3) == 0)
                {
                    while (_prewarmNextRound <= 13 && _roundAssetsReady[_prewarmNextRound]) _prewarmNextRound++;
                    if (_prewarmNextRound <= 13) EnsureRoundAssets(_prewarmNextRound++);
                }
            }

            // Animate bustling traffic on rooftop (GPU-instanced zero-GameObject streaks)
            if (_rooftopView != null && _rooftopView.root.activeSelf)
            {
                _rooftopView.StepTraffic(dt);
            }

            // Capture discrete inputs once per frame via KeybindManager (Keyboard/Mouse + Xbox/XInput Gamepad)
            _infTxtCd = Mathf.Max(0f, _infTxtCd - dt);
            _invTxtCd = Mathf.Max(0f, _invTxtCd - dt);
            _shrineDmgTxtCd = Mathf.Max(0f, _shrineDmgTxtCd - dt);
            _fbTxtCd = Mathf.Max(0f, _fbTxtCd - dt);
            _bufCleave = Mathf.Max(0f, _bufCleave - dt);
            bool pointerOverUi = !_kb.LastInputWasGamepad && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            if (!_paused && _kb.IsCleaveDown() && !pointerOverUi)
                _bufCleave = 0.15f;

            bool pressDash = _kb.IsDashDown();
            bool pressE = _kb.IsFugaDown();
            bool pressQ = _kb.IsDomainDown();
            bool pressC = _kb.IsTenShadowsDown();
            bool pressF = _kb.IsRctDown();
            bool pressTab = _kb.IsLockOnDown();
            bool pressZ = _kb.IsWorldSlashZDown();
            bool pressX = _kb.IsHwbDown();
            bool pressWs = _kb.IsConfirmOrSkipDown();

            if (!_paused)
            {
                _jacobStrikeFlashT = Mathf.Max(0f, _jacobStrikeFlashT - dt);
                _acc += Mathf.Min(0.1f, dt);
                const float STEP = 1f / 60f;
                int n = 0;
                while (_acc >= STEP && n < 5)
                {
                    ShinjukuPhase prevPhase = _engine.phase;
                    float prevCdCleave = _engine.cdCleave;
                    ShinjukuInput inp = new ShinjukuInput
                    {
                        fpsMode = _isFps,
                        left = _kb.IsMoveLeft(),
                        right = _kb.IsMoveRight(),
                        up = _kb.IsMoveUp(),
                        down = _kb.IsMoveDown(),
                        dash = pressDash || _kb.IsDashHeld(),
                        dismantle = !swallowLmb && _kb.IsDismantleHeld() && !pointerOverUi,
                        cleave = _bufCleave > 0f,
                        fuga = pressE,
                        domain = pressQ,
                        tenShadows = pressC,
                        rct = pressF,
                        lockOn = pressTab,
                        worldSlash = pressWs,
                        worldSlashZ = pressZ,
                        hwb = pressX,
                        skipCutscene = pressWs
                    };
                    pressDash = pressE = pressQ = pressC = pressF = pressTab = pressZ = pressX = pressWs = false;
                    swallowLmb = false;

                    _engine.Update(STEP, inp, _camYaw);
                    TrackRoundProgressAndRecords(prevPhase, _engine.phase, STEP);
                    if (_engine.cdCleave > prevCdCleave + 0.1f) _bufCleave = 0f;
                    ProcessEvents();
                    _acc -= STEP; n++;
                }
                if (_vfx != null) _vfx.Tick(dt);
            }

            SyncVisuals(dt);
            UpdateCamera(dt);
            TickTempBolts(dt);
            _ui.TickFloatTexts(_cam, dt);
            _ui.Sync(_engine, _paused, _isFps, wantLock && Cursor.lockState != CursorLockMode.Locked);
        }

        private static bool IsActiveCombatPhase(ShinjukuPhase p)
        {
            return p == ShinjukuPhase.Battle
                || p == ShinjukuPhase.KashimoBattle
                || p == ShinjukuPhase.YujiHigurumaBattle
                || p == ShinjukuPhase.YutaYujiBattle
                || p == ShinjukuPhase.MakiBattle
                || p == ShinjukuPhase.KusakabeBattle
                || p == ShinjukuPhase.MiguelLarueBattle
                || p == ShinjukuPhase.AwakenedYujiBattle
                || p == ShinjukuPhase.TodoYujiBattle
                || p == ShinjukuPhase.YujoBattle
                || p == ShinjukuPhase.AngelBattle
                || p == ShinjukuPhase.YujiDomainBattle
                || p == ShinjukuPhase.FinaleLastStand
                || p == ShinjukuPhase.MarvelBattle;
        }

        private static int GetRoundIndexForPhase(ShinjukuPhase p)
        {
            if (p == ShinjukuPhase.OpeningDodge || p == ShinjukuPhase.Battle || p == ShinjukuPhase.WorldSlash) return 1;
            if (p == ShinjukuPhase.KashimoIntro || p == ShinjukuPhase.KashimoBattle || p == ShinjukuPhase.HeianTransform || p == ShinjukuPhase.KashimoWaffleFinisher) return 2;
            if (p == ShinjukuPhase.YujiHigurumaIntro || p == ShinjukuPhase.YujiHigurumaBattle || p == ShinjukuPhase.DeadlySentencing || p == ShinjukuPhase.HigurumaPassSword) return 3;
            if (p == ShinjukuPhase.YutaYujiIntro || p == ShinjukuPhase.YutaYujiBattle || p == ShinjukuPhase.YutaWorldSlashFinisher) return 4;
            if (p == ShinjukuPhase.MakiAmbush || p == ShinjukuPhase.MakiBattle || p == ShinjukuPhase.MakiBlackFlashFinisher) return 5;
            if (p == ShinjukuPhase.KusakabeIntro || p == ShinjukuPhase.KusakabeBattle || p == ShinjukuPhase.KusakabeXSlashFinisher) return 6;
            if (p == ShinjukuPhase.MiguelLarueIntro || p == ShinjukuPhase.MiguelLarueBattle || p == ShinjukuPhase.YujiReturnBlackFlash) return 7;
            if (p == ShinjukuPhase.AwakenedYujiBattle || p == ShinjukuPhase.FugaFurnaceClimax) return 8;
            if (p == ShinjukuPhase.TodoYujiIntro || p == ShinjukuPhase.TodoYujiBattle || p == ShinjukuPhase.YujoTeaserOutro) return 9;
            if (p == ShinjukuPhase.YujoBattle || p == ShinjukuPhase.YujoPurpleClimax || p == ShinjukuPhase.YujoCollapseOutro) return 10;
            if (p == ShinjukuPhase.AngelIntro || p == ShinjukuPhase.AngelBattle || p == ShinjukuPhase.AngelClimbFinisher) return 11;
            if (p == ShinjukuPhase.YujiDomainIntro || p == ShinjukuPhase.YujiDomainBattle || p == ShinjukuPhase.NobaraResonanceCutscene || p == ShinjukuPhase.FinaleLastStand || p == ShinjukuPhase.CanonEndingOutro || p == ShinjukuPhase.IfEndingOutro) return 12;
            if (p == ShinjukuPhase.MarvelPhoneCutscene || p == ShinjukuPhase.MarvelBattle || p == ShinjukuPhase.MarvelFinisherOutro) return 13;
            return 0;
        }

        private void RecordClearedRound(int round1Based, float clearSec)
        {
            if (_records == null || round1Based < 1 || round1Based > ShinjukuRecordData.ROUND_COUNT) return;
            if (_roundRecorded[round1Based]) return;
            _roundRecorded[round1Based] = true;
            bool isBest = _records.Data.RecordRoundClear(round1Based, clearSec);
            _records.Save();
            if (_ui != null && clearSec > 0.05f)
            {
                string title = ShinjukuRecordData.GetRoundTitle(round1Based);
                string tStr = ShinjukuRecordData.FormatTime(clearSec);
                _ui.ShowToast(isBest ? $"★ 新最短纪录！{title} 讨伐用时 {tStr}" : $"✓ {title} 讨伐完成 · 用时 {tStr}", 2.6f);
            }
        }

        private void TrackRoundProgressAndRecords(ShinjukuPhase prevPhase, ShinjukuPhase curPhase, float stepDt)
        {
            if (_records == null || _engine == null) return;

            if (IsActiveCombatPhase(prevPhase))
            {
                _roundBattleTimer += stepDt;
                if (_isFullGauntletRun && _activeRoundNum <= 12)
                    _gauntletBattleTimer += stepDt;
            }

            if (prevPhase == curPhase) return;

            // Detect per-round clear transitions
            if (curPhase == ShinjukuPhase.WorldSlash && !_roundRecorded[1])
                RecordClearedRound(1, _roundBattleTimer);
            else if (curPhase == ShinjukuPhase.KashimoWaffleFinisher && !_roundRecorded[2])
                RecordClearedRound(2, _roundBattleTimer);
            else if (curPhase == ShinjukuPhase.YutaYujiIntro && GetRoundIndexForPhase(prevPhase) == 3 && !_roundRecorded[3])
                RecordClearedRound(3, _roundBattleTimer);
            else if (curPhase == ShinjukuPhase.MakiAmbush && GetRoundIndexForPhase(prevPhase) == 4 && !_roundRecorded[4])
                RecordClearedRound(4, _roundBattleTimer);
            else if (curPhase == ShinjukuPhase.MakiBlackFlashFinisher && !_roundRecorded[5])
                RecordClearedRound(5, _roundBattleTimer);
            else if (curPhase == ShinjukuPhase.KusakabeXSlashFinisher && !_roundRecorded[6])
                RecordClearedRound(6, _roundBattleTimer);
            else if (curPhase == ShinjukuPhase.YujiReturnBlackFlash && !_roundRecorded[7])
                RecordClearedRound(7, _roundBattleTimer);
            else if (curPhase == ShinjukuPhase.FugaFurnaceClimax && !_roundRecorded[8])
                RecordClearedRound(8, _roundBattleTimer);
            else if (curPhase == ShinjukuPhase.YujoTeaserOutro && !_roundRecorded[9])
                RecordClearedRound(9, _roundBattleTimer);
            else if (curPhase == ShinjukuPhase.YujoCollapseOutro && !_roundRecorded[10])
                RecordClearedRound(10, _roundBattleTimer);
            else if (curPhase == ShinjukuPhase.AngelClimbFinisher && !_roundRecorded[11])
                RecordClearedRound(11, _roundBattleTimer);
            else if (curPhase == ShinjukuPhase.CanonEndingOutro)
            {
                bool newly = _records.Data.RecordEnding(1);
                _records.Save();
                if (newly && _ui != null) _ui.ShowToast("★ 解锁徽章：【原著真结局 · 诅咒之王的落幕】！", 3.2f);
            }
            else if (curPhase == ShinjukuPhase.IfEndingOutro)
            {
                // Recorded immediately here because IfEndingOutro chains straight into Round 13 MarvelPhoneCutscene!
                RecordClearedRound(12, _roundBattleTimer);
                bool newly = _records.Data.RecordEnding(2);
                bool bestGauntlet = false;
                if (_isFullGauntletRun)
                    bestGauntlet = _records.Data.RecordFullGauntletClear(_gauntletBattleTimer);
                _records.Save();
                if (_ui != null)
                {
                    if (newly) _ui.ShowToast("★ 解锁徽章：【IF 隐藏结局 · 天上天下唯我独尊】！", 3.2f);
                    else if (bestGauntlet) _ui.ShowToast($"★ 十二连战全程新纪录：{ShinjukuRecordData.FormatTime(_gauntletBattleTimer)}！", 3.2f);
                }
            }
            else if (curPhase == ShinjukuPhase.MarvelFinisherOutro)
            {
                RecordClearedRound(13, _roundBattleTimer);
                bool newly = _records.Data.RecordEnding(3);
                _records.Save();
                if (newly && _ui != null) _ui.ShowToast("★ 解锁彩蛋徽章：【漫威联动 · 宿建国之威】！", 3.2f);
            }

            // Reset per-round timer when stepping into a new round index
            int nextRound = GetRoundIndexForPhase(curPhase);
            if (nextRound > 0 && nextRound != _activeRoundNum)
            {
                _activeRoundNum = nextRound;
                _roundBattleTimer = 0f;
            }

            // Populate Victory / Defeat modal record summary
            if (!_endStateRecorded && (curPhase == ShinjukuPhase.Victory || curPhase == ShinjukuPhase.Defeat))
            {
                _endStateRecorded = true;
                if (curPhase == ShinjukuPhase.Defeat)
                {
                    _records.Data.RecordDefeat();
                    _records.Save();
                }
                if (_ui != null)
                {
                    ShinjukuRecordData d = _records.Data;
                    string roundStr = ShinjukuRecordData.GetRoundTitle(_activeRoundNum);
                    string bestRound = ShinjukuRecordData.FormatTime(d.roundBestSec[_activeRoundNum - 1]);
                    string curTime = ShinjukuRecordData.FormatTime(_roundBattleTimer);
                    string badges = $"双结局徽章 {d.DualEndingBadgeCount()}/2"
                        + (d.endingMarvelUnlocked ? "  |  ★ 漫威彩蛋徽章已解锁" : "");
                    string line1 = curPhase == ShinjukuPhase.Victory
                        ? $"本次 {roundStr} 用时：{curTime}  |  该战最短纪录：{bestRound}"
                        : $"本局交战 {roundStr} 坚持：{curTime}  |  该战最短纪录：{bestRound}";
                    string line2 = $"{badges}  |  已讨伐关卡 {d.ClearedRoundCount()}/13  |  总胜/败 {d.totalVictories}/{d.totalDefeats}";
                    _ui.SetEndRecordSummary(line1 + "\n" + line2);
                }
            }
        }

    }
}
