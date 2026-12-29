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
    public class ShinjukuController : MonoBehaviour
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
        private const int MAX_SLASH_POOL = 32;
        private const int MAX_BOLT_POOL = 32;
        private readonly Dictionary<int, GameObject> _slashViews = new Dictionary<int, GameObject>();
        private readonly Stack<GameObject> _slashPool = new Stack<GameObject>();
        private readonly List<FxBolt> _tempBolts = new List<FxBolt>();
        private readonly Stack<FxBolt> _boltPool = new Stack<FxBolt>();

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

        public void Init(Camera cam, AudioManager audio, VfxManager vfx, KeybindManager kb,
            Transform canvasTransform, Font font, Light dirLight, Light fillLight, Action onExitToTitle)
        {
            _cam = cam;
            _audio = audio;
            _vfx = vfx;
            _kb = kb;
            _dirLight = dirLight;
            _fillLight = fillLight;
            _onExitToTitle = onExitToTitle;
            _uiFontCache = font;

            _ui = gameObject.AddComponent<ShinjukuUI>();
            _ui.Init(canvasTransform, font, _audio);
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
            BuildSceneObjects();
            ApplyShinjukuLighting(false, false, false);
            _ui.SetActive(true);
            SetCursorLocked(false);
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

        public void EnterYujiHigurumaPreview()
        {
            if (!IsActive) Enter();
            _paused = false;
            _isFps = false;
            _camYaw = 0f; _camPitch = -0.10f;
            _acc = 0f;
            _bufCleave = _infTxtCd = _invTxtCd = _shrineDmgTxtCd = _fbTxtCd = 0f;
            ClearDynamicObjects();
            if (_vfx != null) _vfx.ClearDynamicViews();
            if (_ui != null) _ui.ClearFloatTexts();
            _audio.StopDeathMusic();
            if (_rooftopView != null) _rooftopView.root.SetActive(false);
            if (_ruinsRoot != null) _ruinsRoot.SetActive(true);
            if (_shrineGo != null) _shrineGo.SetActive(false);
            if (_uvSphereGo != null) _uvSphereGo.SetActive(false);
            if (_uvBlackHoleGo != null) _uvBlackHoleGo.SetActive(false);
            if (_waffleGridGo != null) _waffleGridGo.SetActive(false);
            if (_gojoRig != null) _gojoRig.root.SetActive(false);
            if (_kashimoRig != null) _kashimoRig.root.SetActive(false);
            if (_mahoRig != null) _mahoRig.root.SetActive(false);
            if (_agitoRig != null) _agitoRig.root.SetActive(false);
            if (_courtroomGo != null) _courtroomGo.SetActive(false);
            if (_yutaRig != null) _yutaRig.root.SetActive(false);
            if (_rikaRig != null) _rikaRig.root.SetActive(false);
            if (_yutaDomainGo != null) _yutaDomainGo.SetActive(false);
            if (_hwbSphereGo != null) _hwbSphereGo.SetActive(false);
            if (_jacobPillarGo != null) _jacobPillarGo.SetActive(false);
            if (_makiRig != null) _makiRig.root.SetActive(false);
            if (_kusaRig != null) _kusaRig.root.SetActive(false);
            if (_simpleDomainGo != null) _simpleDomainGo.SetActive(false);
            if (_xSlashGo != null) _xSlashGo.SetActive(false);
            _jacobStrikeFlashT = 0f;
            if (_gojoCorpseGo != null) _gojoCorpseGo.SetActive(true);
            if (_waffleScarsGo != null) _waffleScarsGo.SetActive(true);
            _engine.StartYujiHigurumaPreview();
            ApplyShinjukuLighting(true, false, false);
            _audio.PlayMusic("shinjuku_boss", false);
            SetCursorLocked(false);
        }

        public void EnterYutaYujiPreview()
        {
            if (!IsActive) Enter();
            _paused = false;
            _isFps = false;
            _camYaw = 0f; _camPitch = -0.10f;
            _acc = 0f;
            _bufCleave = _infTxtCd = _invTxtCd = _shrineDmgTxtCd = _fbTxtCd = 0f;
            _jacobStrikeFlashT = 0f;
            ClearDynamicObjects();
            if (_vfx != null) _vfx.ClearDynamicViews();
            if (_ui != null) _ui.ClearFloatTexts();
            _audio.StopDeathMusic();
            if (_rooftopView != null) _rooftopView.root.SetActive(false);
            if (_ruinsRoot != null) _ruinsRoot.SetActive(true);
            if (_shrineGo != null) _shrineGo.SetActive(false);
            if (_uvSphereGo != null) _uvSphereGo.SetActive(false);
            if (_uvBlackHoleGo != null) _uvBlackHoleGo.SetActive(false);
            if (_waffleGridGo != null) _waffleGridGo.SetActive(false);
            if (_gojoRig != null) _gojoRig.root.SetActive(false);
            if (_kashimoRig != null) _kashimoRig.root.SetActive(false);
            if (_higuRig != null) _higuRig.root.SetActive(false);
            if (_mahoRig != null) _mahoRig.root.SetActive(false);
            if (_agitoRig != null) _agitoRig.root.SetActive(false);
            if (_courtroomGo != null) _courtroomGo.SetActive(false);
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
            if (_fatSpideyRig != null) _fatSpideyRig.root.SetActive(false);
            if (_clownSpideyRig != null) _clownSpideyRig.root.SetActive(false);
            if (_mjSpideyRig != null) _mjSpideyRig.root.SetActive(false);
            if (_dogGuardRig != null) _dogGuardRig.root.SetActive(false);
            if (_narratorRig != null) _narratorRig.root.SetActive(false);
            if (_antManRig != null) _antManRig.root.SetActive(false);
            for (int r = 0; r < _raccoonPool.Length; r++) if (_raccoonPool[r] != null) _raccoonPool[r].SetActive(false);
            if (_phoneRoomGo != null) _phoneRoomGo.SetActive(false);
            if (_restaurant67Go != null) _restaurant67Go.SetActive(false);
            if (_poopFaceGo != null) _poopFaceGo.SetActive(false);
            if (_webWrapGo != null) _webWrapGo.SetActive(false);
            if (_cryTearsGo != null) _cryTearsGo.SetActive(false);
            if (_gojoCorpseGo != null) _gojoCorpseGo.SetActive(true);
            if (_waffleScarsGo != null) _waffleScarsGo.SetActive(true);
            _engine.StartYutaYujiPreview();
            ApplyShinjukuLighting(true, false, false, false);
            _audio.PlayMusic("shinjuku_boss", false);
            SetCursorLocked(false);
        }

        public void EnterMakiPreview()
        {
            if (!IsActive) Enter();
            PreparePreviewArena();
            _engine.StartMakiPreview();
            ApplyShinjukuLighting(true, false, false, false);
            _audio.PlayMusic("shinjuku_boss", false);
            SetCursorLocked(false);
        }

        public void EnterKusakabePreview()
        {
            if (!IsActive) Enter();
            PreparePreviewArena();
            _engine.StartKusakabePreview();
            ApplyShinjukuLighting(true, false, false, false);
            _audio.PlayMusic("shinjuku_boss", false);
            SetCursorLocked(false);
        }

        public void EnterMiguelLaruePreview()
        {
            if (!IsActive) Enter();
            PreparePreviewArena();
            _engine.StartMiguelLaruePreview();
            ApplyShinjukuLighting(true, false, false, false);
            _audio.PlayMusic("shinjuku_boss", false);
            SetCursorLocked(false);
        }

        public void EnterAwakenedYujiPreview()
        {
            if (!IsActive) Enter();
            PreparePreviewArena();
            _engine.StartAwakenedYujiPreview();
            ApplyShinjukuLighting(true, false, false, false);
            _audio.PlayMusic("shinjuku_boss", false);
            SetCursorLocked(false);
        }

        public void EnterTodoYujiPreview()
        {
            if (!IsActive) Enter();
            PreparePreviewArena();
            _engine.StartTodoYujiPreview();
            ApplyShinjukuLighting(true, false, false, false);
            _audio.PlayMusic("shinjuku_boss", false);
            SetCursorLocked(false);
        }

        public void EnterYujoPreview()
        {
            if (!IsActive) Enter();
            _showcaseMode = false;
            PreparePreviewArena();
            _engine.StartYujoPreview();
            ApplyShinjukuLighting(true, false, false, false);
            _audio.PlayMusic("shinjuku_boss", false);
            SetCursorLocked(false);
            if (_cam != null)
            {
                _camYaw = 0f; _camPitch = -0.10f;
                _cam.transform.position = new Vector3(_engine.sukunaX + 1.8f, 3.8f, _engine.sukunaZ + 9.2f);
                _cam.transform.LookAt(new Vector3(_engine.yujoX, 1.55f, _engine.yujoZ));
            }
        }

        public void EnterAngelPreview()
        {
            if (!IsActive) Enter();
            _showcaseMode = false;
            PreparePreviewArena();
            _engine.StartAngelPreview();
            ApplyShinjukuLighting(true, false, false, false, false);
            _audio.PlayMusic("shinjuku_boss", false);
            SetCursorLocked(false);
        }

        public void EnterYujiDomainPreview()
        {
            if (!IsActive) Enter();
            _showcaseMode = false;
            PreparePreviewArena();
            _engine.StartYujiDomainPreview();
            ApplyShinjukuLighting(true, false, false, false, true);
            _audio.PlayMusic("shinjuku_boss", false);
            SetCursorLocked(false);
        }

        public void EnterNobaraCutscenePreview()
        {
            if (!IsActive) Enter();
            _showcaseMode = false;
            PreparePreviewArena();
            _engine.StartYujiDomainPreview();
            for (int i = 0; i < 10; i++) _engine.Update(0.05f, new ShinjukuInput(), 0f);
            _engine.Update(0.016f, new ShinjukuInput { skipCutscene = true }, 0f);
            _engine.DamageYuji(ShinjukuEngine.R12_YUJI_MAX_HP * 0.80f, "捌");
            for (int i = 0; i < 24; i++) _engine.Update(0.05f, new ShinjukuInput(), 0f);
            ApplyShinjukuLighting(true, false, false, false, true);
            SetCursorLocked(false);
        }

        public void EnterMarvelPreview()
        {
            if (!IsActive) Enter();
            _showcaseMode = false;
            PreparePreviewArena();
            _engine.StartMarvelPreview();
            ApplyShinjukuLighting(true, false, false, false, false, false);
            _audio.PlayMusic("shinjuku_boss", false);
            SetCursorLocked(false);
        }

        public void EnterMarvelBattlePreview()
        {
            if (!IsActive) Enter();
            _showcaseMode = false;
            PreparePreviewArena();
            _engine.StartMarvelBattlePreview();
            _engine.spideyZ = 6.2f;
            _engine.bossSukunaZ = -5.2f;
            ApplyShinjukuLighting(true, false, false, false, false, false);
            _audio.PlayMusic("shinjuku_boss", false);
            SetCursorLocked(false);
        }

        public void EnterMarvelUltPreview()
        {
            if (!IsActive) Enter();
            _showcaseMode = false;
            PreparePreviewArena();
            _engine.StartMarvelBattlePreview();
            _engine.spideyZ = 7.0f;
            _engine.bossSukunaZ = -5.5f;
            _engine.spideyHp = 800f;
            _engine.bossSukunaShrineActive = true;
            _engine.bossSukunaShrineT = 6.0f;
            _engine.TryCastMarvelUlt();
            for (int i = 0; i < 12; i++) _engine.Update(0.05f, new ShinjukuInput(), 0f);
            ProcessEvents();
            ApplyShinjukuLighting(true, false, false, false, false, true);
            _audio.PlayMusic("shinjuku_boss", false);
            SetCursorLocked(false);
        }

        public void EnterMarvelFinisherPreview()
        {
            if (!IsActive) Enter();
            _showcaseMode = false;
            PreparePreviewArena();
            _engine.StartMarvelBattlePreview();
            _engine.TriggerMarvelFinisherOutro();
            ProcessEvents();
            ApplyShinjukuLighting(true, false, false, false, false, false);
            _audio.PlayMusic("shinjuku_boss", false);
            SetCursorLocked(false);
        }

        public void EnterCastShowcase(int group)
        {
            if (!IsActive) Enter();
            _showcaseMode = true;
            PreparePreviewArena();
            if (_gojoCorpseGo != null) _gojoCorpseGo.SetActive(false);
            if (_waffleScarsGo != null) _waffleScarsGo.SetActive(false);
            if (_ui != null) _ui.SetActive(false);
            ApplyShinjukuLighting(true, false, false, false, false);
            if (_dirLight != null)
            {
                _dirLight.transform.rotation = Quaternion.Euler(26f, 180f, 0f);
                _dirLight.color = new Color(1f, 0.96f, 0.92f);
                _dirLight.intensity = 1.25f;
            }
            if (_sukunaRig != null) _sukunaRig.root.SetActive(false);
            if (_heianRig != null) _heianRig.root.SetActive(false);

            if (group == 2)
            {
                if (_angelRig != null)
                {
                    _angelRig.root.SetActive(true);
                    _angelRig.root.transform.position = new Vector3(-2.4f, 0.25f, 0f);
                    _angelRig.root.transform.rotation = Quaternion.identity;
                    if (_angelRig.auraRing != null) _angelRig.auraRing.gameObject.SetActive(false);
                }
                if (_nobaraChamberGo != null)
                {
                    _nobaraChamberGo.SetActive(true);
                    _nobaraChamberGo.transform.position = new Vector3(0f, 0f, -0.1f);
                    Transform wall = _nobaraChamberGo.transform.Find("ChamberBackWall");
                    if (wall != null) wall.gameObject.SetActive(false);
                    Transform tbl = _nobaraChamberGo.transform.Find("ChamberTable");
                    if (tbl != null) tbl.gameObject.SetActive(false);
                    Transform rit = _nobaraChamberGo.transform.Find("RitualProp");
                    if (rit != null) rit.gameObject.SetActive(false);
                    Transform flr = _nobaraChamberGo.transform.Find("Cube");
                    if (flr != null) flr.gameObject.SetActive(false);
                    if (_nobaraChamberFlashGo != null) _nobaraChamberFlashGo.SetActive(false);
                    if (_nobaraChamberRig != null)
                    {
                        if (_nobaraChamberRig.armR != null) _nobaraChamberRig.armR.localEulerAngles = new Vector3(-28f, -18f, -16f);
                        if (_nobaraChamberRig.armL != null) _nobaraChamberRig.armL.localEulerAngles = new Vector3(-10f, 0f, 8f);
                    }
                }
                if (_blobkunaGo != null)
                {
                    _blobkunaGo.SetActive(true);
                    _blobkunaGo.transform.position = new Vector3(2.35f, 0f, 0.2f);
                    _blobkunaGo.transform.localScale = Vector3.one * 1.45f;
                }
                if (_cam != null)
                {
                    _cam.fieldOfView = 40f;
                    _cam.transform.position = new Vector3(0f, 1.48f, 6.2f);
                    _cam.transform.LookAt(new Vector3(0f, 1.15f, 0f));
                }
                return;
            }

            ShinjukuCharRig[] line = group == 0
                ? new ShinjukuCharRig[] { _sukunaRig, _gojoRig, _heianRig, _yujoRig, _kashimoRig }
                : new ShinjukuCharRig[] { _yujiRig, _higuRig, _yutaRig, _makiRig, _kusaRig, _miguelRig, _larueRig, _chosoRig, _todoRig };

            float spacing = group == 0 ? 2.15f : 1.75f;
            float startX = -spacing * (line.Length - 1) * 0.5f;
            for (int i = 0; i < line.Length; i++)
            {
                ShinjukuCharRig r = line[i];
                if (r == null) continue;
                r.root.SetActive(true);
                r.root.transform.position = new Vector3(startX + i * spacing, 0f, 0f);
                r.root.transform.rotation = Quaternion.Euler(0f, 0f, 0f); // Front faces Unity +Z toward camera!
                if (r.infinitySphere != null) r.infinitySphere.gameObject.SetActive(false);
                if (r.auraRing != null) r.auraRing.gameObject.SetActive(false);
                if (r.body != null) { r.body.localEulerAngles = Vector3.zero; r.body.localPosition = Vector3.zero; }
                if (r.armL != null) r.armL.localEulerAngles = Vector3.zero;
                if (r.armR != null) r.armR.localEulerAngles = Vector3.zero;
                if (r.armL2 != null) r.armL2.localEulerAngles = Vector3.zero;
                if (r.armR2 != null) r.armR2.localEulerAngles = Vector3.zero;
                if (r.legL != null) r.legL.localEulerAngles = Vector3.zero;
                if (r.legR != null) r.legR.localEulerAngles = Vector3.zero;
            }
            if (_cam != null)
            {
                _cam.fieldOfView = group == 0 ? 38f : 44f;
                float camZ = group == 0 ? 10.6f : 12.2f;
                _cam.transform.position = new Vector3(0f, 1.50f, camZ);
                _cam.transform.LookAt(new Vector3(0f, 1.15f, 0f));
            }
        }

        private void PreparePreviewArena()
        {
            _paused = false; _isFps = false; _camYaw = 0f; _camPitch = -0.10f; _acc = 0f;
            _bufCleave = _infTxtCd = _invTxtCd = _shrineDmgTxtCd = _fbTxtCd = 0f; _jacobStrikeFlashT = 0f;
            ClearDynamicObjects();
            if (_vfx != null) _vfx.ClearDynamicViews();
            if (_ui != null) _ui.ClearFloatTexts();
            _audio.StopDeathMusic();
            if (_rooftopView != null) _rooftopView.root.SetActive(false);
            if (_ruinsRoot != null) _ruinsRoot.SetActive(true);
            if (_shrineGo != null) _shrineGo.SetActive(false);
            if (_uvSphereGo != null) _uvSphereGo.SetActive(false);
            if (_uvBlackHoleGo != null) _uvBlackHoleGo.SetActive(false);
            if (_waffleGridGo != null) _waffleGridGo.SetActive(false);
            if (_gojoRig != null) _gojoRig.root.SetActive(false);
            if (_kashimoRig != null) _kashimoRig.root.SetActive(false);
            if (_yujiRig != null) _yujiRig.root.SetActive(false);
            if (_higuRig != null) _higuRig.root.SetActive(false);
            if (_yutaRig != null) _yutaRig.root.SetActive(false);
            if (_rikaRig != null) _rikaRig.root.SetActive(false);
            if (_makiRig != null) _makiRig.root.SetActive(false);
            if (_kusaRig != null) _kusaRig.root.SetActive(false);
            if (_mahoRig != null) _mahoRig.root.SetActive(false);
            if (_agitoRig != null) _agitoRig.root.SetActive(false);
            if (_courtroomGo != null) _courtroomGo.SetActive(false);
            if (_yutaDomainGo != null) _yutaDomainGo.SetActive(false);
            if (_hwbSphereGo != null) _hwbSphereGo.SetActive(false);
            if (_jacobPillarGo != null) _jacobPillarGo.SetActive(false);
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
            if (_fatSpideyRig != null) _fatSpideyRig.root.SetActive(false);
            if (_clownSpideyRig != null) _clownSpideyRig.root.SetActive(false);
            if (_mjSpideyRig != null) _mjSpideyRig.root.SetActive(false);
            if (_dogGuardRig != null) _dogGuardRig.root.SetActive(false);
            if (_narratorRig != null) _narratorRig.root.SetActive(false);
            if (_antManRig != null) _antManRig.root.SetActive(false);
            for (int r = 0; r < _raccoonPool.Length; r++) if (_raccoonPool[r] != null) _raccoonPool[r].SetActive(false);
            if (_phoneRoomGo != null) _phoneRoomGo.SetActive(false);
            if (_restaurant67Go != null) _restaurant67Go.SetActive(false);
            if (_poopFaceGo != null) _poopFaceGo.SetActive(false);
            if (_webWrapGo != null) _webWrapGo.SetActive(false);
            if (_cryTearsGo != null) _cryTearsGo.SetActive(false);
            if (_gojoCorpseGo != null) _gojoCorpseGo.SetActive(true);
            if (_waffleScarsGo != null) _waffleScarsGo.SetActive(true);
        }

        public void EnterKashimoPreview()
        {
            if (!IsActive) Enter();
            PreviewKashimoGauntlet();
        }

        private void PreviewKashimoGauntlet()
        {
            if (!IsActive || _engine == null) return;
            _paused = false;
            _isFps = false;
            _camYaw = 0f; _camPitch = -0.10f;
            _acc = 0f;
            _bufCleave = _infTxtCd = _invTxtCd = _shrineDmgTxtCd = _fbTxtCd = 0f;
            ClearDynamicObjects();
            if (_vfx != null) _vfx.ClearDynamicViews();
            if (_ui != null) _ui.ClearFloatTexts();
            _audio.StopDeathMusic();
            if (_rooftopView != null) _rooftopView.root.SetActive(false);
            if (_ruinsRoot != null) _ruinsRoot.SetActive(true);
            if (_shrineGo != null) _shrineGo.SetActive(false);
            if (_uvSphereGo != null) _uvSphereGo.SetActive(false);
            if (_uvBlackHoleGo != null) _uvBlackHoleGo.SetActive(false);
            if (_gojoCorpseGo != null) _gojoCorpseGo.SetActive(false);
            if (_waffleGridGo != null) _waffleGridGo.SetActive(false);
            if (_heianRig != null) _heianRig.root.SetActive(false);
            if (_kashimoRig != null) _kashimoRig.root.SetActive(false);
            if (_mahoRig != null) _mahoRig.root.SetActive(false);
            if (_agitoRig != null) _agitoRig.root.SetActive(false);
            if (_gojoRig != null) _gojoRig.root.SetActive(true);
            _engine.StartKashimoGauntletPreview();
            ApplyShinjukuLighting(true, false, false);
            _audio.PlayMusic("shinjuku_boss", false);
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

            _rooftopView = ShinjukuModels.BuildShinjukuRooftop();
            _rooftopView.root.transform.SetParent(_root.transform, false);

            _ruinsRoot = ShinjukuModels.BuildShinjukuRuins(_engine.pillars);
            _ruinsRoot.transform.SetParent(_root.transform, false);
            _ruinsRoot.SetActive(false);

            _sukunaRig = ShinjukuModels.CreateSukuna();
            _sukunaRig.root.transform.SetParent(_root.transform, false);

            _heianRig = ShinjukuModels.CreateHeianSukuna();
            _heianRig.root.transform.SetParent(_root.transform, false);
            _heianRig.root.SetActive(false);

            _waffleGridGo = ShinjukuModels.CreateWaffleSlashGrid();
            _waffleGridGo.transform.SetParent(_root.transform, false);
            _waffleGridGo.SetActive(false);

            if (_fpHands == null && _cam != null) _fpHands = ShinjukuModels.CreateSukunaFirstPersonHands(_cam.transform);

            _gojoRig = ShinjukuModels.CreateGojo();
            _gojoRig.root.transform.SetParent(_root.transform, false);
            _gojoRig.root.SetActive(false);

            _gojoCorpseGo = ShinjukuModels.CreateGojoBisectedCorpse();
            _gojoCorpseGo.transform.SetParent(_root.transform, false);
            _gojoCorpseGo.SetActive(false);

            _kashimoRig = ShinjukuModels.CreateKashimo();
            _kashimoRig.root.transform.SetParent(_root.transform, false);
            _kashimoRig.root.SetActive(false);

            _yujiRig = ShinjukuModels.CreateYuji();
            _yujiRig.root.transform.SetParent(_root.transform, false);
            _yujiRig.root.SetActive(false);

            _higuRig = ShinjukuModels.CreateHiguruma();
            _higuRig.root.transform.SetParent(_root.transform, false);
            _higuRig.root.SetActive(false);

            _yutaRig = ShinjukuModels.CreateYuta();
            _yutaRig.root.transform.SetParent(_root.transform, false);
            _yutaRig.root.SetActive(false);

            _rikaRig = ShinjukuModels.CreateRika();
            _rikaRig.root.transform.SetParent(_root.transform, false);
            _rikaRig.root.SetActive(false);

            _yutaDomainGo = ShinjukuModels.CreateYutaDomainScene();
            _yutaDomainGo.transform.SetParent(_root.transform, false);
            _yutaDomainGo.SetActive(false);

            _hwbSphereGo = ShinjukuModels.CreateHwbSphere();
            _hwbSphereGo.transform.SetParent(_root.transform, false);
            _hwbSphereGo.SetActive(false);

            _jacobPillarGo = ShinjukuModels.CreateJacobLadderPillar();
            _jacobPillarGo.transform.SetParent(_root.transform, false);
            _jacobPillarGo.SetActive(false);

            _makiRig = ShinjukuModels.CreateMaki();
            _makiRig.root.transform.SetParent(_root.transform, false);
            _makiRig.root.SetActive(false);

            _kusaRig = ShinjukuModels.CreateKusakabe();
            _kusaRig.root.transform.SetParent(_root.transform, false);
            _kusaRig.root.SetActive(false);

            _simpleDomainGo = ShinjukuModels.CreateSimpleDomainRing();
            _simpleDomainGo.transform.SetParent(_root.transform, false);
            _simpleDomainGo.SetActive(false);

            _xSlashGo = ShinjukuModels.CreateXSlashVfx();
            _xSlashGo.transform.SetParent(_root.transform, false);
            _xSlashGo.SetActive(false);

            _miguelRig = ShinjukuModels.CreateMiguel();
            _miguelRig.root.transform.SetParent(_root.transform, false);
            _miguelRig.root.SetActive(false);

            _larueRig = ShinjukuModels.CreateLarue();
            _larueRig.root.transform.SetParent(_root.transform, false);
            _larueRig.root.SetActive(false);

            _chosoRig = ShinjukuModels.CreateChoso();
            _chosoRig.root.transform.SetParent(_root.transform, false);
            _chosoRig.root.SetActive(false);

            _larueHandGo = ShinjukuModels.CreateLarueSpectralHand();
            _larueHandGo.transform.SetParent(_root.transform, false);
            _larueHandGo.SetActive(false);

            _scissorLineGo = ShinjukuModels.CreateScissorLineVfx();
            _scissorLineGo.transform.SetParent(_root.transform, false);
            _scissorLineGo.SetActive(false);

            _supernovaGo = ShinjukuModels.CreateSupernovaOrbs();
            _supernovaGo.transform.SetParent(_root.transform, false);
            _supernovaGo.SetActive(false);

            _fugaPillarGo = ShinjukuModels.CreateFugaInfernoPillar();
            _fugaPillarGo.transform.SetParent(_root.transform, false);
            _fugaPillarGo.SetActive(false);

            _bloodDomeGo = ShinjukuModels.CreateBloodShieldDome();
            _bloodDomeGo.transform.SetParent(_root.transform, false);
            _bloodDomeGo.SetActive(false);

            _todoRig = ShinjukuModels.CreateTodo();
            _todoRig.root.transform.SetParent(_root.transform, false);
            _todoRig.root.SetActive(false);

            _yujoRig = ShinjukuModels.CreateYujoSilhouette();
            _yujoRig.root.transform.SetParent(_root.transform, false);
            _yujoRig.root.SetActive(false);

            _boogieRingGo = ShinjukuModels.CreateBoogieClapRing();
            _boogieRingGo.transform.SetParent(_root.transform, false);
            _boogieRingGo.SetActive(false);

            _yujoDomainDomeGo = ShinjukuModels.CreateYujoDomainDome();
            _yujoDomainDomeGo.transform.SetParent(_root.transform, false);
            _yujoDomainDomeGo.SetActive(false);

            _inumakiRecorderGo = ShinjukuModels.CreateInumakiRecorder();
            _inumakiRecorderGo.transform.SetParent(_root.transform, false);
            _inumakiRecorderGo.SetActive(false);

            _yujoPurpleOrbGo = ShinjukuModels.CreateYujoUnstablePurple();
            _yujoPurpleOrbGo.transform.SetParent(_root.transform, false);
            _yujoPurpleOrbGo.SetActive(false);

            _angelRig = ShinjukuModels.CreateAngel();
            _angelRig.root.transform.SetParent(_root.transform, false);
            _angelRig.root.SetActive(false);

            _nobaraChamberGo = ShinjukuModels.CreateNobaraResonanceChamber(out _nobaraChamberRig, out _nobaraChamberSpot, out _nobaraChamberFlashGo);
            _nobaraChamberGo.transform.SetParent(_root.transform, false);
            _nobaraChamberGo.SetActive(false);

            _blobkunaGo = ShinjukuModels.CreateBlobkuna();
            _blobkunaGo.transform.SetParent(_root.transform, false);
            _blobkunaGo.SetActive(false);

            _yujiDomainEnvGo = ShinjukuModels.CreateYujiDomainEnv();
            _yujiDomainEnvGo.transform.SetParent(_root.transform, false);
            _yujiDomainEnvGo.SetActive(false);

            _megumiPuddleGo = ShinjukuModels.CreateMegumiShadowPuddle();
            _megumiPuddleGo.transform.SetParent(_root.transform, false);
            _megumiPuddleGo.SetActive(false);

            _resonanceNailsGo = ShinjukuModels.CreateResonanceNails();
            _resonanceNailsGo.transform.SetParent(_root.transform, false);
            _resonanceNailsGo.SetActive(false);

            _jacobStonesGo = ShinjukuModels.CreateJacobSteppingStones();
            _jacobStonesGo.transform.SetParent(_root.transform, false);
            _jacobStonesGo.SetActive(false);

            // Marvel Crossover Easter Egg (Round 13) rigs & environments
            _fatSpideyRig = MarvelModels.CreateFatSpidey(out _fatSpideySausage);
            _fatSpideyRig.root.transform.SetParent(_root.transform, false);
            _clownSpideyRig = MarvelModels.CreateClownSpidey(out _clownSpideySausage);
            _clownSpideyRig.root.transform.SetParent(_root.transform, false);
            _mjSpideyRig = MarvelModels.CreateMjSpidey();
            _mjSpideyRig.root.transform.SetParent(_root.transform, false);
            _dogGuardRig = MarvelModels.CreateDogGuard();
            _dogGuardRig.root.transform.SetParent(_root.transform, false);
            _narratorRig = MarvelModels.CreateNarrator();
            _narratorRig.root.transform.SetParent(_root.transform, false);
            _antManRig = MarvelModels.CreateAntMan();
            _antManRig.root.transform.SetParent(_root.transform, false);
            for (int rc = 0; rc < _raccoonPool.Length; rc++)
            {
                _raccoonPool[rc] = MarvelModels.CreateRaccoon();
                _raccoonPool[rc].transform.SetParent(_root.transform, false);
            }
            _phoneRoomGo = MarvelModels.CreatePhoneCutsceneRoom(out _phoneRoomSpidey, out _phonePropPivot, out _phoneRoomLight);
            _phoneRoomGo.transform.SetParent(_root.transform, false);
            _restaurant67Go = MarvelModels.CreateRestaurant67Env(_uiFontCache);
            _restaurant67Go.transform.SetParent(_root.transform, false);
            _poopFaceGo = MarvelModels.CreatePoopFaceSplatter();
            _poopFaceGo.transform.SetParent(_root.transform, false);
            _webWrapGo = MarvelModels.CreateWebWrapOverlay();
            _webWrapGo.transform.SetParent(_root.transform, false);
            _cryTearsGo = MarvelModels.CreateCryTearsEffect();
            _cryTearsGo.transform.SetParent(_root.transform, false);

            for (int r = 0; r < _cursedRocks.Length; r++)
            {
                _cursedRocks[r] = ShinjukuModels.CreateCursedRock(r);
                _cursedRocks[r].transform.SetParent(_root.transform, false);
                _cursedRocks[r].SetActive(false);
            }

            _courtroomGo = ShinjukuModels.CreateCourtroomScene();
            _courtroomGo.transform.SetParent(_root.transform, false);
            _courtroomGo.SetActive(false);

            _lockReticleGo = ShinjukuModels.CreateLockReticle();
            _lockReticleGo.transform.SetParent(_root.transform, false);
            _lockReticleGo.SetActive(false);

            _waffleScarsGo = ShinjukuModels.CreateWaffleFloorScars();
            _waffleScarsGo.transform.SetParent(_root.transform, false);
            _waffleScarsGo.SetActive(false);

            _mahoRig = ShinjukuModels.CreateMahoraga();
            _mahoRig.root.transform.SetParent(_root.transform, false);
            _mahoRig.root.SetActive(false);

            _agitoRig = ShinjukuModels.CreateAgito();
            _agitoRig.root.transform.SetParent(_root.transform, false);
            _agitoRig.root.SetActive(false);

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
        }

        private void ClearDynamicObjects()
        {
            foreach (var kv in _orbViews) if (kv.Value != null) Destroy(kv.Value);
            _orbViews.Clear();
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
            foreach (var kv in _webShotViews) if (kv.Value != null) Destroy(kv.Value);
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
            _slashPool.Clear();
            _boltPool.Clear();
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

            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P)) TogglePause();
            if (!_paused && Input.GetKeyDown(KeyCode.V)) { _isFps = !_isFps; _camPitch = _isFps ? 0f : -0.10f; }

            // Auto unlock cursor whenever World Slash button appears or game ends
            bool wantLock = ShouldLockCursor();
            if (!wantLock && Cursor.lockState == CursorLockMode.Locked) SetCursorLocked(false);

            bool swallowLmb = false;
            if (wantLock && Cursor.lockState != CursorLockMode.Locked && Input.GetMouseButtonDown(0))
            {
                bool overUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
                if (!overUi) { SetCursorLocked(true); swallowLmb = true; }
            }

            bool inActiveBattle = _engine.phase == ShinjukuPhase.Battle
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
            if (!_paused && _engine.phase == ShinjukuPhase.DeadlySentencing && _engine.trialChoice < 0)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1)) _engine.SubmitTrialChoice(0);
                else if (Input.GetKeyDown(KeyCode.Alpha2)) _engine.SubmitTrialChoice(1);
                else if (Input.GetKeyDown(KeyCode.Alpha3)) _engine.SubmitTrialChoice(2);
            }
            if (!_paused && inActiveBattle && Application.isFocused && Cursor.lockState == CursorLockMode.Locked)
            {
                float xSign = _kb != null && _kb.invertMouseX ? -1f : 1f;
                float ySign = _kb != null && _kb.invertMouseY ? -1f : 1f;
                float sens = _kb != null ? _kb.mouseSensitivity : 1f;
                _camYaw += Input.GetAxis("Mouse X") * 0.08f * sens * xSign;
                _camPitch = Mathf.Clamp(_camPitch + Input.GetAxis("Mouse Y") * 0.05f * sens * ySign, -0.52f, 0.65f);
            }

            // Animate bustling traffic on rooftop
            if (_rooftopView != null && _rooftopView.root.activeSelf)
            {
                for (int i = 0; i < _rooftopView.cars.Count; i++)
                {
                    ShinjukuTrafficCar car = _rooftopView.cars[i];
                    car.pos += car.dir * car.speed * dt;
                    if (car.pos > car.limit) car.pos = -car.limit;
                    else if (car.pos < -car.limit) car.pos = car.limit;
                    car.tf.localPosition = car.alongX ? new Vector3(car.pos, -47.2f, car.laneCoord) : new Vector3(car.laneCoord, -47.2f, car.pos);
                }
            }

            // Capture discrete inputs once per frame
            _infTxtCd = Mathf.Max(0f, _infTxtCd - dt);
            _invTxtCd = Mathf.Max(0f, _invTxtCd - dt);
            _shrineDmgTxtCd = Mathf.Max(0f, _shrineDmgTxtCd - dt);
            _fbTxtCd = Mathf.Max(0f, _fbTxtCd - dt);
            _bufCleave = Mathf.Max(0f, _bufCleave - dt);
            if (!_paused && Input.GetMouseButtonDown(1) && !(EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()))
                _bufCleave = 0.15f;

            bool pressDash = Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift);
            bool pressE = Input.GetKeyDown(KeyCode.E);
            bool pressQ = Input.GetKeyDown(KeyCode.Q);
            bool pressC = Input.GetKeyDown(KeyCode.C);
            bool pressF = Input.GetKeyDown(KeyCode.F);
            bool pressTab = Input.GetKeyDown(KeyCode.Tab);
            bool pressZ = Input.GetKeyDown(KeyCode.Z);
            bool pressX = Input.GetKeyDown(KeyCode.X);
            bool pressWs = Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Space);

            if (!_paused)
            {
                _jacobStrikeFlashT = Mathf.Max(0f, _jacobStrikeFlashT - dt);
                _acc += Mathf.Min(0.1f, dt);
                const float STEP = 1f / 60f;
                int n = 0;
                while (_acc >= STEP && n < 5)
                {
                    float prevCdCleave = _engine.cdCleave;
                    ShinjukuInput inp = new ShinjukuInput
                    {
                        fpsMode = _isFps,
                        left = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow),
                        right = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow),
                        up = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow),
                        down = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow),
                        dash = pressDash || Input.GetKey(KeyCode.LeftShift),
                        dismantle = !swallowLmb && Input.GetMouseButton(0) && !(EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()),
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

        private void ProcessEvents()
        {
            var evs = _engine.DrainEvents();
            if (evs == null) return;
            for (int i = 0; i < evs.Count; i++)
            {
                ShinjukuEvent ev = evs[i];
                if (ev.type == "sfx")
                {
                    _audio.PlaySfx(ev.text, ev.value > 0f ? ev.value : 1f);
                }
                else if (ev.type == "enter_ruins")
                {
                    if (_rooftopView != null) _rooftopView.root.SetActive(false);
                    if (_ruinsRoot != null) _ruinsRoot.SetActive(true);
                    if (_gojoRig != null) _gojoRig.root.SetActive(true);
                    _camYaw = 0f; _camPitch = -0.10f;
                    _audio.PlayMusic("shinjuku_boss", false);
                    SetCursorLocked(true);
                }
                else if (ev.type == "opening_dodged" || ev.type == "opening_hit" || ev.type == "feedback"
                    || ev.type == "domain_clash_win" || ev.type == "uv_stun_hit" || ev.type == "adapt_complete"
                    || ev.type == "world_slash_unlocked")
                {
                    _ui.ShowToast(ev.text, 2.4f);
                }
                else if (ev.type == "dismantle_cast")
                {
                    _vfx.SpawnSlashArc(new Vector3(ev.x, ev.y, ev.z), ev.value, 2.4f, 0xffffff, 0xffd0d8);
                }
                else if (ev.type == "cleave_hit")
                {
                    _vfx.SpawnSlashArc(new Vector3(ev.x, ev.y, ev.z), ev.value, 3.6f, 0xff1e2d, 0xffffff);
                    _vfx.SpawnSlashArc(new Vector3(ev.x, ev.y, ev.z), ev.value + 1.1f, 3.6f, 0xff1e2d, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xff2838, 28, 10f);
                }
                else if (ev.type == "building_cut")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xffe4b8, 14, 7f);
                }
                else if (ev.type == "fuga_explode")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xff6218, 64, 18f);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y + 1.5f, ev.z), 0xffe680, 48, 14f);
                }
                else if (ev.type == "shrine_open")
                {
                    if (_shrineGo != null) _shrineGo.SetActive(true);
                    _vfx.EmitBurst(new Vector3(0f, 3.5f, 0f), 0xff1a24, 52, 16f);
                }
                else if (ev.type == "shrine_tick")
                {
                    float rx = UnityEngine.Random.Range(-10f, 10f);
                    float rz = UnityEngine.Random.Range(-10f, 10f);
                    _vfx.SpawnSlashArc(new Vector3(ev.x + rx * 0.25f, UnityEngine.Random.Range(0.8f, 3.4f), ev.z + rz * 0.25f),
                        UnityEngine.Random.Range(0f, 6.28f), ev.value > 150f ? 4.4f : 3.2f, 0xff1a28, 0xffffff);
                }
                else if (ev.type == "shrine_close")
                {
                    if (_shrineGo != null) _shrineGo.SetActive(false);
                }
                else if (ev.type == "wheel_turn")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xffd848, 22, 8f);
                }
                else if (ev.type == "agito_lightning")
                {
                    SpawnLightningBolt(new Vector3(ev.x, ev.y, ev.z), new Vector3(ev.x2, ev.y2, ev.z2), 0x58ecff);
                    _vfx.EmitBurst(new Vector3(ev.x2, ev.y2, ev.z2), 0x58ecff, 18, 9f);
                }
                else if (ev.type == "hollow_purple_blast")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xa832ff, 80, 22f);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xffd8ff, 40, 15f);
                }
                else if (ev.type == "unlimited_purple_boom")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xb030ff, 120, 32f);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y + 4f, ev.z), 0xffffff, 80, 26f);
                }
                else if (ev.type == "rct_heal")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0x48ffaa, 28, 7f);
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.6f, ev.z), "+" + Mathf.RoundToInt(ev.value) + " 反转术式", new Color(0.35f, 1f, 0.65f), 24);
                }
                else if (ev.type == "gojo_dmg")
                {
                    bool isShrineTick = ev.text != null && ev.text.StartsWith("御厨子");
                    if (!isShrineTick || _shrineDmgTxtCd <= 0f)
                    {
                        if (isShrineTick) _shrineDmgTxtCd = 0.18f;
                        int fs = ev.value >= 200f ? 26 : 21;
                        _ui.SpawnFloatText(new Vector3(ev.x, ev.y, ev.z), "-" + Mathf.RoundToInt(ev.value) + " " + ev.text, new Color(1f, 0.88f, 0.34f), fs);
                    }
                }
                else if (ev.type == "sukuna_dmg")
                {
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y, ev.z), "-" + Mathf.RoundToInt(ev.value) + " " + ev.text, new Color(1f, 0.28f, 0.34f), 22);
                }
                else if (ev.type == "infinity_block")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0x58c8ff, 10, 5f);
                    if (_infTxtCd <= 0f)
                    {
                        _infTxtCd = 0.45f;
                        _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.8f, ev.z), "无下限 · 免疫", new Color(0.42f, 0.90f, 1f), 20);
                    }
                }
                else if (ev.type == "gojo_invuln_block")
                {
                    if (_invTxtCd <= 0f)
                    {
                        _invTxtCd = 0.50f;
                        _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.8f, ev.z), "无敌", new Color(0.86f, 0.56f, 1f), 20);
                    }
                }
                else if (ev.type == "gojo_land")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.14f, ev.z), 5.5f, 0x58c8ff, 0.50f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 0.8f, ev.z), 0xc8ecff, 36, 12f);
                }
                else if (ev.type == "falling_blossom_open")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.2f, ev.z), 4.5f, 0x62f0ff, 0.55f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 1.4f, ev.z), 0x8cf4ff, 32, 11f);
                    _ui.ShowToast("五条悟发动「落花之情」：免疫伏魔御厨子伤害！", 2.8f);
                }
                else if (ev.type == "falling_blossom_block")
                {
                    if (_fbTxtCd <= 0f)
                    {
                        _fbTxtCd = 0.45f;
                        _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0x7ef2ff, 12, 6f);
                        _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.8f, ev.z), "落花之情 · 免疫", new Color(0.55f, 0.96f, 1f), 20);
                    }
                }
                else if (ev.type == "black_flash")
                {
                    Vector3 bp = new Vector3(ev.x, ev.y, ev.z);
                    for (int bi = 0; bi < 3; bi++)
                    {
                        float ang = bi * 2.094f + UnityEngine.Random.Range(-0.4f, 0.4f);
                        Vector3 off = new Vector3(Mathf.Cos(ang) * 4.2f, UnityEngine.Random.Range(-1.2f, 2.8f), Mathf.Sin(ang) * 4.2f);
                        SpawnLightningBolt(bp - off * 0.5f, bp + off, bi == 1 ? 0x220408 : 0xff1024);
                    }
                    _vfx.EmitBurst(bp, 0xff1024, 56, 16f);
                    _vfx.EmitBurst(bp, 0x1a0308, 36, 14f);
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.25f, ev.z), 6.5f, 0xff1024, 0.45f, 0x100206);
                    _ui.SpawnFloatText(bp + Vector3.up * 0.9f, "⚡ 黑闪!! +" + Mathf.RoundToInt(ev.value), new Color(1f, 0.20f, 0.26f), 32);
                    if (ev.text != null && ev.text.StartsWith("宿傩"))
                        _ui.SpawnFloatText(new Vector3(_engine.sukunaX, _engine.sukunaY + 2.4f, _engine.sukunaZ), "黑闪回血 +20%", new Color(0.45f, 1f, 0.65f), 22);
                    else
                        _ui.SpawnFloatText(new Vector3(_engine.gojoX, _engine.gojoY + 2.6f, _engine.gojoZ), "黑闪回血 +20%", new Color(0.45f, 1f, 0.65f), 22);
                }
                else if (ev.type == "gojo_bisected")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, 0.35f, ev.z), 0x8a0d1c, 42, 10f);
                }
                else if (ev.type == "kashimo_intro_start")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0x7ef2ff, 48, 16f);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xe8f6ff, 30, 12f);
                }
                else if (ev.type == "kashimo_dive_bolt")
                {
                    Vector3 kp = new Vector3(ev.x, ev.y, ev.z);
                    SpawnLightningBolt(kp + new Vector3(UnityEngine.Random.Range(-4f, 4f), 8f, UnityEngine.Random.Range(-4f, 4f)),
                        kp + new Vector3(UnityEngine.Random.Range(-2.5f, 2.5f), -6f, UnityEngine.Random.Range(-2.5f, 2.5f)), 0x62f4ff);
                    _vfx.EmitBurst(kp, 0xe8f8ff, 14, 9f);
                }
                else if (ev.type == "kashimo_land")
                {
                    SpawnLightningBolt(new Vector3(ev.x, 38f, ev.z), new Vector3(ev.x, 0f, ev.z), 0x62f4ff);
                    SpawnLightningBolt(new Vector3(ev.x + 2.5f, 32f, ev.z - 2f), new Vector3(ev.x, 0f, ev.z), 0xffffff);
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.2f, ev.z), 9.5f, 0x45e8ff, 0.65f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 0.8f, ev.z), 0x62f4ff, 64, 18f);
                }
                else if (ev.type == "kashimo_battle_start")
                {
                    _ui.ShowToast(ev.text, 2.4f);
                    SetCursorLocked(true);
                }
                else if (ev.type == "kashimo_dmg")
                {
                    bool isShrineTick = ev.text != null && ev.text.StartsWith("御厨子");
                    if (!isShrineTick || _shrineDmgTxtCd <= 0f)
                    {
                        if (isShrineTick) _shrineDmgTxtCd = 0.18f;
                        int fs = ev.value >= 200f ? 26 : 21;
                        _ui.SpawnFloatText(new Vector3(ev.x, ev.y, ev.z), "-" + Mathf.RoundToInt(ev.value) + " " + ev.text, new Color(1f, 0.88f, 0.34f), fs);
                    }
                }
                else if (ev.type == "kashimo_bolt")
                {
                    SpawnLightningBolt(new Vector3(ev.x, ev.y, ev.z), new Vector3(ev.x2, ev.y2, ev.z2), 0x58f2ff);
                    _vfx.EmitBurst(new Vector3(ev.x2, ev.y2, ev.z2), 0x58f2ff, 22, 10f);
                }
                else if (ev.type == "shrine_unlocked")
                {
                    Vector3 up = new Vector3(ev.x, ev.y, ev.z);
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.25f, ev.z), 9.0f, 0xff2234, 0.65f, 0xffd848);
                    _vfx.EmitBurst(up, 0xff2234, 48, 16f);
                    _ui.ShowToast(ev.text, 3.2f);
                    _ui.SpawnFloatText(up + Vector3.up * 0.9f, "★ 伏魔御厨子 已解锁!", new Color(1f, 0.86f, 0.26f), 28);
                }
                else if (ev.type == "kashimo_retreat")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.22f, ev.z), 4.2f, 0x58f2ff, 0.35f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0x7ef6ff, 22, 11f);
                }
                else if (ev.type == "kashimo_spit_orb")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, ev.y, ev.z), 1.8f, 0x78f6ff, 0.28f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0x8ef8ff, 18, 10f);
                }
                else if (ev.type == "lightning_orb_hit")
                {
                    Vector3 ip = new Vector3(ev.x, ev.y, ev.z);
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.25f, ev.z), 3.4f, 0x4ae8ff, 0.36f, 0xffffff);
                    _vfx.EmitBurst(ip, 0x78f6ff, 34, 14f);
                    SpawnLightningBolt(ip + new Vector3(-1.4f, 1.2f, -0.8f), ip + new Vector3(1.2f, -0.6f, 0.9f), 0x7ef6ff);
                    SpawnLightningBolt(ip + new Vector3(1.0f, 1.4f, -1.2f), ip + new Vector3(-1.1f, -0.5f, 1.0f), 0xffffff);
                }
                else if (ev.type == "mba_activate")
                {
                    Vector3 mp = new Vector3(ev.x, ev.y, ev.z);
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.2f, ev.z), 8.0f, 0x58f2ff, 0.65f, 0xffffff);
                    _vfx.EmitBurst(mp, 0x58f2ff, 56, 16f);
                    _vfx.EmitBurst(mp, 0xa864ff, 36, 14f);
                    _ui.ShowToast("鹿紫云一发动「幻兽琥珀」！180 秒后自动崩解！", 2.8f);
                }
                else if (ev.type == "kashimo_staff_aoe")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.22f, ev.z), ev.radius > 0f ? ev.radius : 4.8f, 0x45e8ff, 0.42f, 0xffffff);
                    _vfx.SpawnSlashArc(new Vector3(ev.x, 1.25f, ev.z), ev.value, 4.4f, 0x45e8ff, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 1.1f, ev.z), 0x7ef2ff, 24, 11f);
                }
                else if (ev.type == "paralyze_start")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xffe042, 32, 10f);
                    _ui.ShowToast(ev.text, 2.8f);
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.9f, ev.z), "⚡ 麻痹 10s!", new Color(1f, 0.86f, 0.22f), 28);
                }
                else if (ev.type == "heian_transform")
                {
                    Vector3 hp = new Vector3(ev.x, ev.y, ev.z);
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.2f, ev.z), 11f, 0xff2234, 0.75f, 0xffe060);
                    _vfx.EmitBurst(hp, 0xff2234, 90, 22f);
                    _vfx.EmitBurst(hp, 0x1c0206, 50, 18f);
                    _ui.ShowToast("两面四手原身启动！血量与伤害翻倍，解锁 [Z] 世界斩！", 3.4f);
                }
                else if (ev.type == "world_slash_z_chant")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.25f, ev.z), 4.2f, 0xff2234, 0.8f, 0xffffff);
                }
                else if (ev.type == "world_slash_z_fire")
                {
                    Vector3 fp = new Vector3(ev.x, ev.y, ev.z);
                    _vfx.SpawnSlashArc(fp, ev.value, 6.2f, 0xffffff, 0xff1e2e, 0.45f);
                    _vfx.EmitBurst(fp, 0xffffff, 64, 20f);
                    _vfx.EmitBurst(fp, 0xff2234, 48, 16f);
                }
                else if (ev.type == "waffle_grid_launch")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xffffff, 48, 14f);
                }
                else if (ev.type == "waffle_grid_kill")
                {
                    Vector3 wp = new Vector3(ev.x, ev.y, ev.z);
                    _vfx.EmitBurst(wp, 0xffffff, 110, 26f);
                    _vfx.EmitBurst(wp, 0xff1e2d, 72, 22f);
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.25f, ev.z), 11f, 0xff2234, 0.7f, 0xffffff);
                }
                else if (ev.type == "world_slash_cut")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xffffff, 90, 24f);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xff2233, 60, 18f);
                }
                else if (ev.type == "world_slash_unlocked")
                {
                    SetCursorLocked(false);
                }
                else if (ev.type == "r3_intro_start")
                {
                    if (_waffleScarsGo != null) _waffleScarsGo.SetActive(true);
                    SetCursorLocked(false);
                }
                else if (ev.type == "r3_land")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.2f, ev.z), 6.0f, 0xff2838, 0.55f, 0xffffff);
                    _vfx.SpawnShockRing(new Vector3(ev.value, 0.2f, ev.radius), 6.0f, 0xffd24c, 0.55f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 0.8f, ev.z), 0xff4048, 32, 12f);
                    _vfx.EmitBurst(new Vector3(ev.value, 0.8f, ev.radius), 0xffd848, 32, 12f);
                }
                else if (ev.type == "trial_open")
                {
                    if (_courtroomGo != null) _courtroomGo.SetActive(true);
                    SetCursorLocked(false);
                }
                else if (ev.type == "trial_verdict")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.25f, ev.z), 8.5f, ev.value > 0.5f ? 0xffe042 : 0x58c8ff, 0.65f, 0xffffff);
                    _ui.ShowToast(ev.text, 3.0f);
                }
                else if (ev.type == "trial_end")
                {
                    if (_courtroomGo != null) _courtroomGo.SetActive(false);
                    SetCursorLocked(true);
                }
                else if (ev.type == "exec_sword_tele")
                {
                    SpawnLightningBolt(new Vector3(ev.x, ev.y, ev.z), new Vector3(ev.x2, ev.y2, ev.z2), 0xffe048);
                }
                else if (ev.type == "exec_sword_slash")
                {
                    SpawnLightningBolt(new Vector3(ev.x, ev.y, ev.z), new Vector3(ev.x2, ev.y2, ev.z2), 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x2, ev.y2, ev.z2), 0xffd848, 48, 16f);
                }
                else if (ev.type == "exec_sword_hit")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.25f, ev.z), 9.0f, 0xffe042, 0.65f, 0xffffff);
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 1.0f, ev.z), "处刑人之剑! -" + Mathf.RoundToInt(ev.value), new Color(1f, 0.88f, 0.22f), 32);
                }
                else if (ev.type == "gavel_slam")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.22f, ev.z), ev.radius > 0f ? ev.radius : 5.2f, 0xffc850, 0.45f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 0.7f, ev.z), 0xe6c070, 24, 11f);
                }
                else if (ev.type == "domain_amp_block")
                {
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.6f, ev.z), "领域展延 -50%", new Color(1f, 0.88f, 0.44f), 20);
                }
                else if (ev.type == "yuji_beam_tele")
                {
                    SpawnLightningBolt(new Vector3(ev.x, ev.y, ev.z), new Vector3(ev.x2, ev.y2, ev.z2), 0xff3248);
                }
                else if (ev.type == "yuji_piercing_blood")
                {
                    SpawnLightningBolt(new Vector3(ev.x, ev.y, ev.z), new Vector3(ev.x2, ev.y2, ev.z2), 0xff1020);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xff2838, 28, 12f);
                }
                else if (ev.type == "divergent_fist_prime")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.35f, ev.z), 2.4f, 0x48c8ff, 0.42f, 0xffffff);
                }
                else if (ev.type == "divergent_fist_boom")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.3f, ev.z), 3.6f, 0x38b8ff, 0.38f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0x48c8ff, 26, 12f);
                }
                else if (ev.type == "pass_sword_dissolve")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xffe868, 72, 18f);
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.25f, ev.z), 8.0f, 0xffd848, 0.65f, 0xffffff);
                }
                else if (ev.type == "yuji_dmg" || ev.type == "higu_dmg")
                {
                    bool isShrineTick = ev.text != null && ev.text.StartsWith("御厨子");
                    if (!isShrineTick || _shrineDmgTxtCd <= 0f)
                    {
                        if (isShrineTick) _shrineDmgTxtCd = 0.22f;
                        int fs = ev.value >= 200f ? 25 : 20;
                        _ui.SpawnFloatText(new Vector3(ev.x, ev.y, ev.z), "-" + Mathf.RoundToInt(ev.value) + " " + ev.text, new Color(1f, 0.88f, 0.34f), fs);
                    }
                }
                else if (ev.type == "output_drop")
                {
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y, ev.z), ev.text, new Color(1f, 0.62f, 0.28f), 19);
                }
                else if (ev.type == "r4_intro_start")
                {
                    if (_courtroomGo != null) _courtroomGo.SetActive(false);
                    if (_waffleScarsGo != null) _waffleScarsGo.SetActive(true);
                    SetCursorLocked(false);
                }
                else if (ev.type == "maki_ambush_start" || ev.type == "kusa_intro_start")
                {
                    if (_yutaDomainGo != null) _yutaDomainGo.SetActive(false);
                    if (_hwbSphereGo != null) _hwbSphereGo.SetActive(false);
                    if (_jacobPillarGo != null) _jacobPillarGo.SetActive(false);
                    SetCursorLocked(false);
                }
                else if (ev.type == "maki_ambush_hit")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xff1e2d, 56, 16f);
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.25f, ev.z), 6.5f, 0xff2234, 0.55f, 0xffffff);
                }
                else if (ev.type == "maki_parry_dismantle")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xffffff, 22, 10f);
                    _vfx.SpawnSlashArc(new Vector3(ev.x, ev.y, ev.z), ev.value, 3.0f, 0x8cf4e0, 0xffffff);
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.8f, ev.z), "看穿斩击！", new Color(0.60f, 1f, 0.88f), 24);
                }
                else if (ev.type == "maki_air_hop")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, ev.y, ev.z), 3.4f, 0xffffff, 0.42f, 0xb8fff0);
                }
                else if (ev.type == "maki_ssk_slash")
                {
                    _vfx.SpawnSlashArc(new Vector3(ev.x, ev.y, ev.z), ev.value, 3.6f, 0xd8fff6, 0x208878);
                }
                else if (ev.type == "maki_iai_tele")
                {
                    SpawnLightningBolt(new Vector3(ev.x, ev.y, ev.z), new Vector3(ev.x2, ev.y2, ev.z2), 0xffffff);
                }
                else if (ev.type == "maki_iai_dash")
                {
                    SpawnLightningBolt(new Vector3(ev.x, ev.y, ev.z), new Vector3(ev.x2, ev.y2, ev.z2), 0x8cf4e0);
                    _vfx.EmitBurst(new Vector3(ev.x2, ev.y2, ev.z2), 0xffffff, 34, 14f);
                }
                else if (ev.type == "maki_dmg" || ev.type == "kusa_dmg")
                {
                    bool isShrineTick = ev.text != null && ev.text.StartsWith("御厨子");
                    if (!isShrineTick || _shrineDmgTxtCd <= 0f)
                    {
                        if (isShrineTick) _shrineDmgTxtCd = 0.22f;
                        _ui.SpawnFloatText(new Vector3(ev.x, ev.y, ev.z), "-" + Mathf.RoundToInt(ev.value) + " " + ev.text, new Color(1f, 0.88f, 0.34f), ev.value >= 200f ? 25 : 20);
                    }
                }
                else if (ev.type == "kusa_auto_intercept" || ev.type == "kusa_melee_intercept")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0x72f4ff, 26, 12f);
                    _vfx.SpawnSlashArc(new Vector3(ev.x, ev.y, ev.z), ev.value, 3.4f, 0x6cf4ff, 0xffffff);
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.8f, ev.z), ev.text, new Color(0.55f, 0.96f, 1f), 22);
                }
                else if (ev.type == "kusa_domain_reduce")
                {
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.7f, ev.z), "简易领域 -40%", new Color(0.55f, 0.96f, 1f), 20);
                }
                else if (ev.type == "kusa_domain_shatter")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.3f, ev.z), ev.radius > 0f ? ev.radius : 10.5f, 0x6cf4ff, 0.65f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 1.4f, ev.z), 0x6cf4ff, 68, 20f);
                    _ui.ShowToast(ev.text, 2.4f);
                }
                else if (ev.type == "kusa_energy_blade")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0x6cf4ff, 44, 15f);
                    _ui.ShowToast(ev.text, 2.4f);
                }
                else if (ev.type == "kusa_evening_moon_tele")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.28f, ev.z), ev.radius > 0f ? ev.radius : 10.5f, 0x72f4ff, 0.75f, 0xffffff);
                }
                else if (ev.type == "kusa_evening_moon_slash" || ev.type == "kusa_katana_slash")
                {
                    _vfx.SpawnSlashArc(new Vector3(ev.x, ev.y, ev.z), ev.value, 3.8f, 0x6cf4ff, 0xffffff);
                }
                else if (ev.type == "kusa_kick")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.6f, ev.z), 3.6f, 0xffffff, 0.42f, 0x6cf4ff);
                }
                else if (ev.type == "kusa_x_slash_kill")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xff1e2e, 90, 24f);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xffffff, 64, 20f);
                }
                else if (ev.type == "miguel_prayer_start")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.25f, ev.z), ev.radius > 0f ? ev.radius : 11f, 0xffd248, 0.72f, 0xffffff);
                    _ui.ShowToast(ev.text, 2.2f);
                }
                else if (ev.type == "miguel_dance_dodge")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xffe066, 20, 8f);
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.8f, ev.z), "舞步回避！", new Color(1f, 0.86f, 0.34f), 22);
                }
                else if (ev.type == "miguel_domain_panic")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.3f, ev.z), 8f, 0xff3642, 0.65f, 0xffe066);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xffd248, 52, 16f);
                    _ui.ShowToast(ev.text, 2.6f);
                }
                else if (ev.type == "miguel_punch")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 1.1f, ev.z), 3.6f, 0xffd248, 0.38f, 0xffffff);
                }
                else if (ev.type == "larue_heart_catch")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 1.2f, ev.z), 7.2f, 0xff5ea8, 0.72f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xff70b8, 42, 14f);
                    _ui.ShowToast("心抓硬直 0.6s！锁定强制牵引！", 2.2f);
                }
                else if (ev.type == "larue_hand_slam")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.3f, ev.z), ev.radius > 0f ? ev.radius : 3.8f, 0xff5ea8, 0.55f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 0.8f, ev.z), 0xff82c0, 34, 13f);
                }
                else if (ev.type == "miguel_dmg" || ev.type == "larue_dmg" || ev.type == "choso_dmg")
                {
                    bool isShrineTick = ev.text != null && ev.text.StartsWith("御厨子");
                    if (!isShrineTick || _shrineDmgTxtCd <= 0f)
                    {
                        if (isShrineTick) _shrineDmgTxtCd = 0.22f;
                        int fs = ev.value >= 200f ? 25 : 20;
                        Color c = ev.type == "larue_dmg" ? new Color(1f, 0.64f, 0.86f)
                            : (ev.type == "choso_dmg" ? new Color(1f, 0.44f, 0.48f) : new Color(1f, 0.88f, 0.34f));
                        _ui.SpawnFloatText(new Vector3(ev.x, ev.y, ev.z), "-" + Mathf.RoundToInt(ev.value) + " " + ev.text, c, fs);
                    }
                }
                else if (ev.type == "r7_yuji_awaken_bf")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xff1626, 95, 24f);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0x10080a, 54, 18f);
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.3f, ev.z), 12f, 0xff1e2e, 0.80f, 0xffffff);
                }
                else if (ev.type == "r8_yuji_bf_stack")
                {
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y, ev.z), ev.text, new Color(1f, 0.28f, 0.34f), 26);
                }
                else if (ev.type == "yuji_scissor_cut")
                {
                    SpawnLightningBolt(new Vector3(ev.x, 0.6f, ev.z), new Vector3(ev.x2, 0.6f, ev.z2), 0xffffff);
                    SpawnLightningBolt(new Vector3(ev.x, 0.35f, ev.z), new Vector3(ev.x2, 0.35f, ev.z2), 0xff263c);
                    _vfx.EmitBurst(new Vector3(ev.x2, 0.8f, ev.z2), 0xffffff, 38, 14f);
                }
                else if (ev.type == "choso_supernova_boom")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.35f, ev.z), ev.radius > 0f ? ev.radius : 5.5f, 0xd81024, 0.65f, 0xff9494);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xe61428, 56, 18f);
                }
                else if (ev.type == "choso_piercing_blood")
                {
                    SpawnLightningBolt(new Vector3(ev.x, ev.y, ev.z), new Vector3(ev.x2, ev.y2, ev.z2), 0xff1e34);
                    SpawnLightningBolt(new Vector3(ev.x, ev.y + 0.1f, ev.z), new Vector3(ev.x2, ev.y2 + 0.1f, ev.z2), 0xff9494);
                }
                else if (ev.type == "choso_blood_shield" || ev.type == "choso_sacrifice_dome")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.25f, ev.z), ev.radius > 0f ? ev.radius : 3.2f, 0xd81024, 0.72f, 0xff6666);
                    _ui.ShowToast(ev.text, 2.4f);
                }
                else if (ev.type == "yuji_blood_shield_block")
                {
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.7f, ev.z), "血盾 -35%", new Color(1f, 0.42f, 0.48f), 20);
                }
                else if (ev.type == "fuga_furnace_pillar")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.35f, ev.z), 26f, 0xff8c1a, 1.1f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 3f, ev.z), 0xffaa22, 110, 26f);
                }
                else if (ev.type == "todo_swap_tele")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 1.2f, ev.z), 4.8f, 0xffe04c, 0.38f, 0x56f4ff);
                }
                else if (ev.type == "todo_swap_exec" || ev.type == "todo_swap_sukuna" || ev.type == "todo_projectile_dodge")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.35f, ev.z), 5.6f, 0x48f2ff, 0.45f, 0xffe04c);
                    _vfx.EmitBurst(new Vector3(ev.x, 1.4f, ev.z), 0x48f2ff, 28, 12f);
                    _ui.ShowToast(ev.text, 1.8f);
                }
                else if (ev.type == "todo_feint_clap")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 1.3f, ev.z), 6.2f, 0xffdc48, 0.42f, 0xffffff);
                    _ui.ShowToast(ev.text, 1.8f);
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.8f, ev.z), "假动作!", new Color(1f, 0.88f, 0.32f), 26);
                }
                else if (ev.type == "sukuna_adapt_todo")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.4f, ev.z), 9.0f, 0xffd248, 0.68f, 0xffffff);
                    _ui.ShowToast(ev.text, 2.6f);
                }
                else if (ev.type == "todo_dropkick")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 1.0f, ev.z), 3.6f, 0x48f2ff, 0.38f, 0xffffff);
                }
                else if (ev.type == "todo_dmg")
                {
                    bool isShrineTick = ev.text != null && ev.text.StartsWith("御厨子");
                    if (!isShrineTick || _shrineDmgTxtCd <= 0f)
                    {
                        if (isShrineTick) _shrineDmgTxtCd = 0.22f;
                        int fs = ev.value >= 200f ? 25 : 20;
                        _ui.SpawnFloatText(new Vector3(ev.x, ev.y, ev.z), "-" + Mathf.RoundToInt(ev.value) + " " + ev.text, new Color(0.55f, 0.96f, 1f), fs);
                    }
                }
                else if (ev.type == "yujo_aura_surge" || ev.type == "yujo_reveal")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.35f, ev.z), ev.radius > 0f ? ev.radius : 12f, 0x52c8ff, 0.90f, 0xb858ff);
                    _vfx.EmitBurst(new Vector3(ev.x, 1.6f, ev.z), 0x6ce8ff, 58, 16f);
                }
                else if (ev.type == "yujo_dmg")
                {
                    bool isShrineTick = ev.text != null && ev.text.StartsWith("御厨子");
                    if (!isShrineTick || _shrineDmgTxtCd <= 0f)
                    {
                        if (isShrineTick) _shrineDmgTxtCd = 0.22f;
                        int fs = ev.value >= 200f ? 26 : 20;
                        _ui.SpawnFloatText(new Vector3(ev.x, ev.y, ev.z), "-" + Mathf.RoundToInt(ev.value) + " " + ev.text, new Color(0.58f, 0.96f, 1f), fs);
                    }
                }
                else if (ev.type == "yujo_infinity_block")
                {
                    if (_infTxtCd <= 0f)
                    {
                        _infTxtCd = 0.45f;
                        _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.4f, ev.z), "无下限免疫！", new Color(0.45f, 0.90f, 1f), 22);
                    }
                    _vfx.SpawnShockRing(new Vector3(ev.x, 1.2f, ev.z), 2.8f, 0x4ad8ff, 0.36f, 0xffffff);
                }
                else if (ev.type == "yujo_clash_warn" || ev.type == "yujo_domain_clash_start")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.35f, ev.z), 28f, 0x3b8eff, 0.90f, 0xff2842);
                    _vfx.EmitBurst(new Vector3(ev.x, 3.0f, ev.z), 0x6cc8ff, 56, 18f);
                }
                else if (ev.type == "yujo_domain_shatter")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.4f, ev.z), 26f, 0xffffff, 0.85f, 0x48c8ff);
                    _vfx.EmitBurst(new Vector3(ev.x, 2.5f, ev.z), 0xa8e8ff, 88, 24f);
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.7f, ev.z), "领域崩碎 · 术式熔断!", new Color(1f, 0.92f, 0.45f), 26);
                }
                else if (ev.type == "yujo_clumsy_open")
                {
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.6f, ev.z), "躯壳不适应 · 破绽!", new Color(1f, 0.86f, 0.38f), 22);
                }
                else if (ev.type == "yujo_recorder_freeze")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 1.4f, ev.z), 12f, 0xb848ff, 0.75f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 1.4f, ev.z), 0xc864ff, 48, 14f);
                }
                else if (ev.type == "yujo_purple_detonate")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.4f, ev.z), 30f, 0xb842ff, 1.1f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 2.4f, ev.z), 0xd870ff, 110, 28f);
                }
                else if (ev.type == "yujo_collapse")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, 0.6f, ev.z), 0x8090a8, 42, 10f);
                }
                else if (ev.type == "angel_ladder_fire")
                {
                    _jacobStrikeFlashT = ev.value;
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.35f, ev.z), ev.radius * 2.0f, 0xffdc64, 0.90f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 2.2f, ev.z), 0xffe47c, 64, 22f);
                }
                else if (ev.type == "angel_climb_strike")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 3.0f, ev.z), 14f, 0xff3246, 0.72f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 3.2f, ev.z), 0xffc852, 72, 24f);
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.8f, ev.z), "逆光攀梯! -" + Mathf.RoundToInt(ev.value), new Color(1f, 0.90f, 0.38f), 28);
                }
                else if (ev.type == "sukuna_four_arms_restore")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.4f, ev.z), 20f, 0xff2842, 0.88f, 0xffdc64);
                    _vfx.EmitBurst(new Vector3(ev.x, 2.0f, ev.z), 0xff5a5a, 80, 22f);
                }
                else if (ev.type == "megumi_puddle_warn")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.14f, ev.z), ev.radius * 2.0f, 0x3878ff, ev.value, 0x0a0a18);
                }
                else if (ev.type == "nobara_resonance_impact")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 1.4f, ev.z), 24f, 0xff203c, 0.95f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 1.6f, ev.z), 0xff3450, 96, 26f);
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.9f, ev.z), "共 鸣 !!", new Color(1f, 0.28f, 0.40f), 34);
                }
                else if (ev.type == "canon_ending_blobkuna")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, 1.0f, ev.z), 0x4c1836, 70, 14f);
                }
                else if (ev.type == "if_ending_reign")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 1.0f, ev.z), 30f, 0xff1c32, 1.1f, 0xffd258);
                    _vfx.EmitBurst(new Vector3(ev.x, 2.5f, ev.z), 0xff3a48, 98, 28f);
                }
                else if (ev.type == "r4_land")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.22f, ev.z), 7.5f, 0x72f0ff, 0.62f, 0xffffff);
                    _vfx.SpawnShockRing(new Vector3(ev.value, 0.22f, ev.radius), 8.5f, 0xb848ff, 0.68f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 0.9f, ev.z), 0x72f0ff, 44, 14f);
                    _vfx.EmitBurst(new Vector3(ev.value, 1.1f, ev.radius), 0xc864ff, 52, 16f);
                }
                else if (ev.type == "yuta_domain_open")
                {
                    _vfx.SpawnShockRing(new Vector3(0f, 0.3f, 0f), 28f, 0xff82b2, 0.95f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(0f, 4f, 0f), 0xffb2d2, 68, 22f);
                }
                else if (ev.type == "yuta_domain_clash")
                {
                    _vfx.SpawnShockRing(new Vector3(0f, 0.3f, 0f), 24f, 0xff2234, 0.8f, 0xffffff);
                    _ui.ShowToast(ev.text, 2.8f);
                }
                else if (ev.type == "jacob_ladder_charge")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.25f, ev.z), 6.5f, 0xffe466, 0.85f, 0xffffff);
                }
                else if (ev.type == "jacob_blocked")
                {
                    _jacobStrikeFlashT = 0.45f;
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.4f, ev.z), 6.5f, 0xffe048, 0.55f, 0xffffff);
                    _ui.ShowToast(ev.text, 2.2f);
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.8f, ev.z), "弥虚葛笼 · 免疫必中!", new Color(1f, 0.90f, 0.34f), 24);
                }
                else if (ev.type == "jacob_ladder_hit")
                {
                    _jacobStrikeFlashT = 0.65f;
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xfff099, 80, 22f);
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.25f, ev.z), 10f, 0xffe042, 0.7f, 0xffffff);
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 1.0f, ev.z), "雅各布天梯 -" + Mathf.RoundToInt(ev.value), new Color(1f, 0.90f, 0.32f), 30);
                }
                else if (ev.type == "hwb_open")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.25f, ev.z), 4.2f, 0xffdc48, 0.45f, 0xffffff);
                }
                else if (ev.type == "hwb_hit")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xffe066, 12, 6f);
                }
                else if (ev.type == "hwb_shatter")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xffe066, 48, 16f);
                    _ui.ShowToast(ev.text, 2.2f);
                }
                else if (ev.type == "yuta_katana_slash" || ev.type == "yuta_mimic_dismantle")
                {
                    _vfx.SpawnSlashArc(new Vector3(ev.x, ev.y, ev.z), ev.value, 3.6f, ev.type == "yuta_mimic_dismantle" ? 0xff4254 : 0x8ef4ff, 0xffffff);
                }
                else if (ev.type == "yuta_thin_ice")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 1.1f, ev.z), 4.6f, 0xb8f6ff, 0.42f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xe6fcff, 34, 14f);
                }
                else if (ev.type == "yuta_cursed_speech_tele")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.28f, ev.z), ev.radius > 0f ? ev.radius : 5.5f, 0xc864ff, 0.55f, 0xffffff);
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 1.6f, ev.z), "「别动！」", new Color(0.86f, 0.52f, 1f), 26);
                }
                else if (ev.type == "yuta_cursed_speech_hit")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.30f, ev.z), 5.5f, 0x9c28ff, 0.45f, 0xffffff);
                }
                else if (ev.type == "yuta_shikigami_tele")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.24f, ev.z), 4.4f, 0x72d8ff, 0.70f, 0xffffff);
                }
                else if (ev.type == "yuta_shikigami_boom")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0x88e8ff, 34, 14f);
                }
                else if (ev.type == "yuta_beam_tele")
                {
                    SpawnLightningBolt(new Vector3(ev.x, ev.y, ev.z), new Vector3(ev.x2, ev.y2, ev.z2), 0xff82dc);
                }
                else if (ev.type == "yuta_love_beam")
                {
                    SpawnLightningBolt(new Vector3(ev.x, ev.y, ev.z), new Vector3(ev.x2, ev.y2, ev.z2), 0x8cf6ff);
                    SpawnLightningBolt(new Vector3(ev.x, ev.y + 0.15f, ev.z), new Vector3(ev.x2, ev.y2 + 0.15f, ev.z2), 0xff66cc);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xff94e0, 42, 16f);
                }
                else if (ev.type == "rika_slam")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.24f, ev.z), 5.5f, 0xb848ff, 0.48f, 0xffffff);
                    _vfx.EmitBurst(new Vector3(ev.x, 0.8f, ev.z), 0xc864ff, 32, 13f);
                }
                else if (ev.type == "rika_grab_tele")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.24f, ev.z), 3.8f, 0xff2848, 0.65f, 0xffffff);
                }
                else if (ev.type == "rika_grab_hit")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xa832ff, 30, 12f);
                }
                else if (ev.type == "yuji_blood_burst_tele")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.26f, ev.z), 3.8f, 0xff2234, 0.60f, 0xffffff);
                }
                else if (ev.type == "yuji_blood_burst_boom")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xd81024, 42, 14f);
                }
                else if (ev.type == "yuta_finisher_start")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.28f, ev.z), 10f, 0xff2234, 0.85f, 0xffffff);
                }
                else if (ev.type == "yuta_finisher_cut")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xffffff, 110, 26f);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xff2234, 72, 22f);
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.30f, ev.z), 18f, 0xff82b2, 0.85f, 0xffffff);
                }
                else if (ev.type == "yuta_dmg")
                {
                    bool isShrineTick = ev.text != null && ev.text.StartsWith("御厨子");
                    if (!isShrineTick || _shrineDmgTxtCd <= 0f)
                    {
                        if (isShrineTick) _shrineDmgTxtCd = 0.22f;
                        int fs = ev.value >= 200f ? 25 : 20;
                        _ui.SpawnFloatText(new Vector3(ev.x, ev.y, ev.z), "-" + Mathf.RoundToInt(ev.value) + " " + ev.text, new Color(1f, 0.88f, 0.34f), fs);
                    }
                }
                else if (ev.type == "defeat")
                {
                    SetCursorLocked(false);
                    _audio.PlayDeathMusic(true);
                }
                else if (ev.type == "marvel_phone_to_shinjuku" || ev.type == "marvel_battle_start")
                {
                    if (_ruinsRoot != null) _ruinsRoot.SetActive(true);
                    _camYaw = 0f; _camPitch = -0.10f;
                    if (ev.type == "marvel_battle_start") SetCursorLocked(true);
                }
                else if (ev.type == "marvel_sausage_swing")
                {
                    _vfx.SpawnSlashArc(new Vector3(ev.x, ev.y, ev.z), ev.value, 3.8f, 0xff2838, 0xffb8a0);
                }
                else if (ev.type == "marvel_sausage_10_web" || ev.type == "marvel_antman_start" || ev.type == "marvel_mj_summon"
                    || ev.type == "marvel_domain_clash" || ev.type == "marvel_ult_end" || ev.type == "marvel_boss_bf_blocked")
                {
                    _ui.ShowToast(ev.text, 2.8f);
                    if (ev.type == "marvel_domain_clash")
                        _vfx.SpawnShockRing(new Vector3(ev.x, 0.35f, ev.z), 18f, 0xffdc48, 0.75f, 0xffffff);
                }
                else if (ev.type == "marvel_zakou_cast")
                {
                    _ui.ShowToast(ev.text, 1.8f);
                }
                else if (ev.type == "marvel_zakou_hit")
                {
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 0.8f, ev.z), "砸口！-" + Mathf.RoundToInt(ev.value), new Color(1f, 0.92f, 0.36f), 25);
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xffffff, 18, 9f);
                }
                else if (ev.type == "marvel_antman_appear")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 1.2f, ev.z), 5.6f, 0xff2e3a, 0.55f, 0xffffff);
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y + 1.1f, ev.z), "蚁人现身！-" + Mathf.RoundToInt(ev.value), new Color(1f, 0.36f, 0.38f), 26);
                }
                else if (ev.type == "marvel_ult_open")
                {
                    _vfx.SpawnShockRing(new Vector3(ev.x, 0.35f, ev.z), 22f, 0xffd22e, 0.85f, 0xff2a3c);
                    _ui.ShowToast("流逝凄惨庭 · 67 餐厅降临！", 2.8f);
                }
                else if (ev.type == "marvel_summon_web")
                {
                    SpawnLightningBolt(new Vector3(ev.x, ev.y, ev.z), new Vector3(ev.x2, ev.y2, ev.z2), 0xffffff);
                }
                else if (ev.type == "marvel_web_hit")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, ev.y, ev.z), 0xf6f8ff, 14, 7f);
                }
                else if (ev.type == "marvel_boss_dmg")
                {
                    Color col = ev.text == "中毒" ? new Color(0.84f, 0.72f, 0.16f) : new Color(1f, 0.88f, 0.34f);
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y, ev.z), "-" + Mathf.RoundToInt(ev.value) + " " + ev.text, col, ev.value >= 1200f ? 24 : 20);
                }
                else if (ev.type == "spidey_dmg")
                {
                    _ui.SpawnFloatText(new Vector3(ev.x, ev.y, ev.z), "-" + Mathf.RoundToInt(ev.value), new Color(1f, 0.28f, 0.34f), 22);
                }
                else if (ev.type == "marvel_finisher_shout")
                {
                    _ui.ShowToast("宿傩的爸爸是宿建国！", 2.4f);
                }
                else if (ev.type == "marvel_sukuna_sludge")
                {
                    _vfx.EmitBurst(new Vector3(ev.x, 0.8f, ev.z), 0x381224, 60, 14f);
                    _vfx.EmitBurst(new Vector3(ev.x, 1.0f, ev.z), 0x52c8ff, 28, 10f);
                }
                else if (ev.type == "victory")
                {
                    SetCursorLocked(false);
                }
            }
        }

        private void SyncVisuals(float dt)
        {
            ShinjukuEngine e = _engine;
            if (e.IsMarvelPhase())
            {
                SyncMarvelVisuals(dt);
                return;
            }
            if (_fatSpideyRig != null) _fatSpideyRig.root.SetActive(false);
            if (_clownSpideyRig != null) _clownSpideyRig.root.SetActive(false);
            if (_mjSpideyRig != null) _mjSpideyRig.root.SetActive(false);
            if (_dogGuardRig != null) _dogGuardRig.root.SetActive(false);
            if (_narratorRig != null) _narratorRig.root.SetActive(false);
            if (_antManRig != null) _antManRig.root.SetActive(false);
            for (int rc = 0; rc < _raccoonPool.Length; rc++) if (_raccoonPool[rc] != null) _raccoonPool[rc].SetActive(false);
            if (_phoneRoomGo != null) _phoneRoomGo.SetActive(false);
            if (_restaurant67Go != null) _restaurant67Go.SetActive(false);
            if (_poopFaceGo != null) _poopFaceGo.SetActive(false);
            if (_webWrapGo != null) _webWrapGo.SetActive(false);
            if (_cryTearsGo != null) _cryTearsGo.SetActive(false);
            bool yutaDomVis = e.yutaDomainOpen && e.yutaDomainSuppressT <= 0f;
            bool yujiDomVis = e.IsRound12Phase() && e.phase != ShinjukuPhase.IfEndingOutro;
            ApplyShinjukuLighting(e.inRuins, e.shrineActive, e.uvActive, yutaDomVis, yujiDomVis);

            // Rooftop opposite skyscraper purple glow flaring wildly during OpeningCharge!
            if (_rooftopView != null && _rooftopView.root.activeSelf)
            {
                float pulse = 1f + Mathf.Sin(e.realT * 3.8f) * 0.14f;
                float flare = e.phase == ShinjukuPhase.OpeningCharge ? (1f + e.openingFlare * 5.2f) : pulse;
                _rooftopView.purpleBeaconOrb.transform.localScale = Vector3.one * (3.2f * flare);
                _rooftopView.purpleBeaconHalo.transform.localScale = Vector3.one * (10.5f * flare);
                _rooftopView.purpleBeaconHalo.transform.LookAt(_cam.transform.position);
                _rooftopView.purpleBeaconLight.intensity = 4.2f + (e.phase == ShinjukuPhase.OpeningCharge ? e.openingFlare * 28f : 0f);
                _rooftopView.purpleBeaconMat.color = Color.Lerp(new Color(0.66f, 0.24f, 0.96f), new Color(1f, 0.85f, 1f), e.openingFlare);
            }

            // Giant opening 200% Purple Sphere rushing across the skyline!
            if (_openingPurpleOrb != null)
            {
                _openingPurpleOrb.SetActive(e.openingPurpleActive);
                if (e.openingPurpleActive)
                {
                    _openingPurpleOrb.transform.localPosition = new Vector3(0f, 2.2f, e.openingPurpleZ);
                    _openingPurpleOrb.transform.localScale = Vector3.one * (9.2f + Mathf.Sin(e.realT * 28f) * 0.7f);
                }
            }

            // Unlimited Void Black Sphere + Black Hole overhead
            if (_uvSphereGo != null && _uvBlackHoleGo != null)
            {
                _uvSphereGo.SetActive(e.uvActive);
                _uvBlackHoleGo.SetActive(e.uvActive);
                if (e.uvActive)
                {
                    _uvSphereGo.transform.position = new Vector3(e.sukunaX, 0f, e.sukunaZ);
                    _uvBlackHoleGo.transform.position = new Vector3(e.gojoX * 0.5f, 24f, e.gojoZ * 0.5f - 10f);
                    _uvBlackHoleGo.transform.LookAt(_cam.transform.position);
                }
            }

            // World-Cutting Slash rift blade (Gojo climax + Ch. 251 Yuta finisher!)
            if (_worldSlashBladeGo != null)
            {
                bool showGojoRift = e.phase == ShinjukuPhase.WorldSlash && e.worldSlashT >= 0.65f && e.worldSlashT <= 1.8f;
                bool showYutaRift = e.phase == ShinjukuPhase.YutaWorldSlashFinisher && e.yutaSlashFinisherT >= 1.05f && e.yutaSlashFinisherT <= 2.05f;
                _worldSlashBladeGo.SetActive(showGojoRift || showYutaRift);
                if (showGojoRift)
                {
                    _worldSlashBladeGo.transform.position = new Vector3(e.gojoX, 1.45f, e.gojoZ);
                    _worldSlashBladeGo.transform.eulerAngles = new Vector3(0f, e.sukunaYaw * Mathf.Rad2Deg, -14f);
                }
                else if (showYutaRift)
                {
                    _worldSlashBladeGo.transform.position = new Vector3(e.yutaX, 1.55f, e.yutaZ);
                    _worldSlashBladeGo.transform.eulerAngles = new Vector3(0f, e.sukunaYaw * Mathf.Rad2Deg, 16f);
                }
            }

            // Sukuna rig (swap seamlessly between Meguna and 4-Armed True-Form Heian Sukuna!)
            bool isFight = e.phase == ShinjukuPhase.Battle || e.phase == ShinjukuPhase.KashimoBattle || e.phase == ShinjukuPhase.YujiHigurumaBattle || e.phase == ShinjukuPhase.YutaYujiBattle || e.phase == ShinjukuPhase.MakiBattle || e.phase == ShinjukuPhase.KusakabeBattle || e.phase == ShinjukuPhase.MiguelLarueBattle || e.phase == ShinjukuPhase.AwakenedYujiBattle || e.phase == ShinjukuPhase.TodoYujiBattle || e.phase == ShinjukuPhase.YujoBattle || e.phase == ShinjukuPhase.AngelBattle || e.phase == ShinjukuPhase.YujiDomainBattle || e.phase == ShinjukuPhase.FinaleLastStand;
            bool showHeian = e.heianForm;
            bool hideBody = (_isFps && isFight) || e.phase == ShinjukuPhase.CanonEndingOutro;
            ShinjukuCharRig activeSukuna = showHeian ? _heianRig : _sukunaRig;
            if (_sukunaRig != null) _sukunaRig.root.SetActive(!hideBody && !showHeian);
            if (_heianRig != null) _heianRig.root.SetActive(!hideBody && showHeian);
            if (activeSukuna != null)
            {
                if (!showHeian)
                {
                    if (_sukunaRig.leftHandGroup != null) _sukunaRig.leftHandGroup.gameObject.SetActive(!e.woundedMeguna);
                    if (_sukunaRig.kamutokeProp != null) _sukunaRig.kamutokeProp.gameObject.SetActive(e.woundedMeguna);
                }
                activeSukuna.root.transform.position = new Vector3(e.sukunaX, e.sukunaY, e.sukunaZ);
                activeSukuna.root.transform.rotation = Quaternion.Euler(0f, e.sukunaYaw * Mathf.Rad2Deg, 0f);
                float mv = GameMath.Hypot(e.sukunaVx, e.sukunaVz);
                float swing = mv > 0.6f ? Mathf.Sin(e.realT * 12f) * 28f : 0f;
                activeSukuna.legL.localEulerAngles = new Vector3(swing, 0f, 0f);
                activeSukuna.legR.localEulerAngles = new Vector3(-swing, 0f, 0f);

                bool chanting = e.worldSlashChantT > 0f || e.phase == ShinjukuPhase.KashimoWaffleFinisher;
                if (e.shrineActive || chanting)
                {
                    if (showHeian && activeSukuna.armL2 != null && activeSukuna.armR2 != null)
                    {
                        // Lower arms maintain Malevolent Shrine / chant mudra, upper arms point forward!
                        activeSukuna.armL2.localEulerAngles = new Vector3(-78f, 46f, -22f);
                        activeSukuna.armR2.localEulerAngles = new Vector3(-78f, -46f, 22f);
                        activeSukuna.armL.localEulerAngles = new Vector3(-86f, 16f, 0f);
                        activeSukuna.armR.localEulerAngles = new Vector3(-86f, -16f, 0f);
                    }
                    else
                    {
                        activeSukuna.armL.localEulerAngles = new Vector3(-76f, 44f, -24f);
                        activeSukuna.armR.localEulerAngles = new Vector3(-76f, -44f, 24f);
                    }
                    if (activeSukuna.bowPivot != null) activeSukuna.bowPivot.gameObject.SetActive(false);
                    if (activeSukuna.handsignGlow != null)
                    {
                        activeSukuna.handsignGlow.gameObject.SetActive(true);
                        activeSukuna.handsignGlow.localScale = Vector3.one * (0.34f + Mathf.Sin(e.realT * 18f) * 0.10f);
                    }
                }
                else if (e.fugaChargeT > 0f)
                {
                    activeSukuna.armL.localEulerAngles = new Vector3(-88f, 18f, 0f);
                    activeSukuna.armR.localEulerAngles = new Vector3(-88f, -18f, 0f);
                    if (activeSukuna.armL2 != null) activeSukuna.armL2.localEulerAngles = new Vector3(-28f, 0f, 12f);
                    if (activeSukuna.armR2 != null) activeSukuna.armR2.localEulerAngles = new Vector3(-28f, 0f, -12f);
                    if (activeSukuna.bowPivot != null) activeSukuna.bowPivot.gameObject.SetActive(true);
                    if (activeSukuna.handsignGlow != null) activeSukuna.handsignGlow.gameObject.SetActive(false);
                }
                else if (e.sukunaAtkAnimT > 0f)
                {
                    activeSukuna.armR.localEulerAngles = new Vector3(-92f, Mathf.Sin(e.sukunaAtkAnimT * 24f) * 45f, 0f);
                    activeSukuna.armL.localEulerAngles = new Vector3(-40f, 0f, 0f);
                    if (activeSukuna.armL2 != null) activeSukuna.armL2.localEulerAngles = new Vector3(-48f, 20f, 12f);
                    if (activeSukuna.armR2 != null) activeSukuna.armR2.localEulerAngles = new Vector3(-68f, -20f, -12f);
                    if (activeSukuna.bowPivot != null) activeSukuna.bowPivot.gameObject.SetActive(false);
                    if (activeSukuna.handsignGlow != null) activeSukuna.handsignGlow.gameObject.SetActive(false);
                }
                else
                {
                    activeSukuna.armL.localEulerAngles = new Vector3(-swing * 0.6f, 0f, 6f);
                    activeSukuna.armR.localEulerAngles = new Vector3(swing * 0.6f, 0f, -6f);
                    if (activeSukuna.armL2 != null) activeSukuna.armL2.localEulerAngles = e.hwbActive ? new Vector3(-78f, 46f, -22f) : new Vector3(swing * 0.4f, 0f, 12f);
                    if (activeSukuna.armR2 != null) activeSukuna.armR2.localEulerAngles = e.hwbActive ? new Vector3(-78f, -46f, 22f) : new Vector3(-swing * 0.4f, 0f, -12f);
                    if (activeSukuna.bowPivot != null) activeSukuna.bowPivot.gameObject.SetActive(false);
                    if (activeSukuna.handsignGlow != null)
                    {
                        activeSukuna.handsignGlow.gameObject.SetActive(e.hwbActive);
                        if (e.hwbActive) activeSukuna.handsignGlow.localScale = Vector3.one * (0.28f + Mathf.Sin(e.realT * 14f) * 0.06f);
                    }
                }
            }

            // Massive 3D 10x10 Waffle-Grid Spatial Slash pushing from Sukuna straight through Kashimo!
            if (_waffleGridGo != null)
            {
                bool showWaffle = e.phase == ShinjukuPhase.KashimoWaffleFinisher && e.waffleSlashT >= 1.05f && e.waffleSlashT <= 2.65f;
                _waffleGridGo.SetActive(showWaffle);
                if (showWaffle)
                {
                    float u = Mathf.Clamp01((e.waffleSlashT - 1.05f) / 1.15f);
                    Vector3 from = new Vector3(e.sukunaX, 3.2f, e.sukunaZ);
                    Vector3 to = new Vector3(e.kashimoX, 3.2f, e.kashimoZ);
                    Vector3 dir = (to - from).sqrMagnitude > 0.01f ? (to - from).normalized : Vector3.back;
                    _waffleGridGo.transform.position = Vector3.Lerp(from + dir * 2f, to + dir * 8f, u);
                    _waffleGridGo.transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
                }
            }
            if (_fpHands != null)
            {
                _fpHands.SetActive(_isFps && isFight);
                if (_fpHands.activeSelf)
                {
                    Transform fpL = _fpHands.transform.Find("FpL");
                    Transform fpR = _fpHands.transform.Find("FpR");
                    if (fpL != null && fpR != null)
                    {
                        if (e.shrineActive)
                        {
                            fpL.localPosition = new Vector3(-0.11f, -0.26f, 0.48f);
                            fpL.localEulerAngles = new Vector3(12f, 52f, -18f);
                            fpR.localPosition = new Vector3(0.11f, -0.26f, 0.48f);
                            fpR.localEulerAngles = new Vector3(12f, -52f, 18f);
                        }
                        else
                        {
                            fpL.localPosition = new Vector3(-0.34f, -0.32f, 0.56f);
                            fpL.localEulerAngles = new Vector3(24f, 22f, -16f);
                            fpR.localPosition = new Vector3(0.34f, -0.32f, 0.56f);
                            fpR.localEulerAngles = new Vector3(24f, -22f, 16f);
                        }
                    }
                }
            }

            // Gojo upright rig OR bisected two-piece corpse!
            if (_gojoRig != null && e.inRuins)
            {
                _gojoRig.root.SetActive(!e.gojoBisected);
                if (!e.gojoBisected)
                {
                    _gojoRig.root.transform.position = new Vector3(e.gojoX, e.gojoY + (e.gojoInvulnT > 0f ? 0.6f + Mathf.Sin(e.realT * 4f) * 0.16f : 0f), e.gojoZ);
                    _gojoRig.root.transform.rotation = Quaternion.Euler(0f, e.gojoYaw * Mathf.Rad2Deg, 0f);
                    _gojoRig.body.localEulerAngles = Vector3.zero;
                    _gojoRig.body.localPosition = Vector3.zero;
                    if (_gojoRig.infinitySphere != null)
                    {
                        _gojoRig.infinitySphere.gameObject.SetActive(e.infinityActive);
                        if (e.infinityActive)
                        {
                            float s = 2.55f + (e.infinityRippleT > 0f ? Mathf.Sin(e.realT * 36f) * 0.18f : Mathf.Sin(e.realT * 3f) * 0.06f);
                            _gojoRig.infinitySphere.localScale = Vector3.one * s;
                        }
                    }
                    if (_gojoRig.auraRing != null)
                    {
                        _gojoRig.auraRing.gameObject.SetActive(e.gojoFallingBlossom);
                        if (e.gojoFallingBlossom)
                            _gojoRig.auraRing.localEulerAngles = new Vector3(90f, e.realT * 240f, 0f);
                    }
                    if (_gojoRig.fistGlowL != null) _gojoRig.fistGlowL.gameObject.SetActive(e.gojoMeleeBlueActive);
                    if (_gojoRig.fistGlowR != null) _gojoRig.fistGlowR.gameObject.SetActive(e.gojoMeleeBlueActive);
                }
            }
            if (_gojoCorpseGo != null)
            {
                _gojoCorpseGo.SetActive(e.gojoBisected);
                if (e.gojoBisected)
                {
                    _gojoCorpseGo.transform.position = new Vector3(e.gojoCorpseX, 0f, e.gojoCorpseZ);
                    _gojoCorpseGo.transform.rotation = Quaternion.Euler(0f, e.gojoCorpseYaw * Mathf.Rad2Deg, 0f);
                }
            }

            // Kashimo Hajime rig (Aerial Ch.237 diving pose -> upright lightning duel!)
            if (_kashimoRig != null)
            {
                _kashimoRig.root.SetActive(e.kashimoActive);
                if (e.kashimoActive)
                {
                    _kashimoRig.root.transform.position = new Vector3(e.kashimoX, e.kashimoY, e.kashimoZ);
                    _kashimoRig.root.transform.rotation = Quaternion.Euler(0f, e.kashimoYaw * Mathf.Rad2Deg, 0f);
                    if (e.phase == ShinjukuPhase.KashimoIntro && !e.kashimoLanded)
                    {
                        // Diving horizontally headfirst with staff gripped over shoulder (matching manga spread!)
                        _kashimoRig.body.localEulerAngles = new Vector3(54f, 0f, -12f);
                        _kashimoRig.armR.localEulerAngles = new Vector3(-142f, 18f, -26f);
                        _kashimoRig.armL.localEulerAngles = new Vector3(-68f, -12f, 18f);
                        _kashimoRig.legL.localEulerAngles = new Vector3(-48f, 0f, 0f);
                        _kashimoRig.legR.localEulerAngles = new Vector3(32f, 0f, 0f);
                    }
                    else
                    {
                        _kashimoRig.body.localEulerAngles = Vector3.zero;
                        float walk = e.phase == ShinjukuPhase.KashimoBattle ? Mathf.Sin(e.realT * 14f) * 28f : 0f;
                        _kashimoRig.legL.localEulerAngles = new Vector3(walk, 0f, 0f);
                        _kashimoRig.legR.localEulerAngles = new Vector3(-walk, 0f, 0f);
                        _kashimoRig.armR.localEulerAngles = new Vector3(e.kashimoAnimT > 0f ? -115f : -36f, 14f, -12f);
                        _kashimoRig.armL.localEulerAngles = new Vector3(-walk * 0.5f, 0f, 10f);
                    }
                    if (_kashimoRig.auraRing != null)
                    {
                        _kashimoRig.auraRing.localEulerAngles = new Vector3(90f, e.realT * (e.mbaActive ? 420f : 280f), 0f);
                        float morphA = e.mbaActive ? Mathf.Clamp01(e.mbaElapsed / ShinjukuEngine.MBA_DURATION) : 0f;
                        _kashimoRig.auraRing.localScale = Vector3.one * (3.1f + morphA * 1.8f);
                    }
                    // Mythical Beast Amber (幻兽琥珀) Peashooter head swap + recoil + progressive crest morphing!
                    if (_kashimoRig.normalHeadRoot != null) _kashimoRig.normalHeadRoot.gameObject.SetActive(!e.mbaActive);
                    if (_kashimoRig.peashooterHeadRoot != null)
                    {
                        _kashimoRig.peashooterHeadRoot.gameObject.SetActive(e.mbaActive);
                        if (e.mbaActive)
                        {
                            if (e.kashimoSpitAnimT > 0f)
                            {
                                float kick = Mathf.Sin((e.kashimoSpitAnimT / 0.42f) * Mathf.PI);
                                _kashimoRig.peashooterHeadRoot.localScale = new Vector3(1f + kick * 0.14f, 1f + kick * 0.14f, 1f - kick * 0.16f + 0.08f);
                            }
                            else _kashimoRig.peashooterHeadRoot.localScale = Vector3.one;
                            if (_kashimoRig.peashooterMuzzle != null)
                                _kashimoRig.peashooterMuzzle.localScale = Vector3.one * (0.14f + (e.kashimoSpitAnimT > 0f ? 0.12f : Mathf.Sin(e.realT * 24f) * 0.03f));
                        }
                    }
                    if (_kashimoRig.mbaMorphRoot != null)
                    {
                        _kashimoRig.mbaMorphRoot.gameObject.SetActive(e.mbaActive);
                        if (e.mbaActive)
                        {
                            float m = Mathf.Clamp01(e.mbaElapsed / ShinjukuEngine.MBA_DURATION);
                            float grow = 0.55f + m * 0.95f + Mathf.Sin(e.realT * 18f) * 0.04f;
                            _kashimoRig.mbaMorphRoot.localScale = new Vector3(grow, grow * (1f + m * 0.25f), grow);
                            if (_kashimoRig.mbaMat != null)
                            {
                                Color c = Color.Lerp(new Color(0.28f, 0.92f, 1.0f), new Color(0.86f, 0.42f, 1.0f), m);
                                _kashimoRig.mbaMat.SetColor("_EmissionColor", c * (2.0f + m * 2.2f));
                            }
                            _kashimoRig.body.localScale = new Vector3(1f + m * 0.16f, 1f + m * 0.12f, 1f + m * 0.18f);
                            _mbaSparkCd -= dt;
                            if (_mbaSparkCd <= 0f)
                            {
                                _mbaSparkCd = Mathf.Lerp(0.22f, 0.08f, m);
                                _vfx.EmitBurst(new Vector3(e.kashimoX, e.kashimoY + 1.4f, e.kashimoZ), m > 0.5f ? 0xb458ff : 0x58f2ff, 6, 6.5f);
                            }
                        }
                    }
                    if (e.kashimoStaffSwingT > 0f && _kashimoRig.swordPivot != null)
                    {
                        _kashimoRig.swordPivot.localEulerAngles = new Vector3(12f, Mathf.Sin(e.kashimoStaffSwingT * 28f) * 110f, 0f);
                    }
                    else if (_kashimoRig.swordPivot != null)
                    {
                        _kashimoRig.swordPivot.localEulerAngles = new Vector3(12f, 0f, 0f);
                    }
                }
            }

            // Round 3 & Round 4: Yuji, Higuruma, Yuta, Rika, Authentic Mutual Love, HWB & Jacob's Ladder
            bool isR3 = e.IsRound3Phase();
            bool isR4 = e.IsRound4Phase();
            bool isR5 = e.IsRound5Phase();
            bool isR6 = e.IsRound6Phase();
            bool isR7 = e.IsRound7Phase();
            bool isR8 = e.IsRound8Phase();
            bool isR9 = e.IsRound9Phase();
            bool isR11 = e.IsRound11Phase();
            bool isR12 = e.IsRound12Phase();
            if (_todoRig != null)
            {
                bool showT = (isR9 && e.phase != ShinjukuPhase.YujoTeaserOutro || isR11) && e.todoAlive;
                _todoRig.root.SetActive(showT);
                if (showT)
                {
                    _todoRig.root.transform.position = new Vector3(e.todoX, e.todoY, e.todoZ);
                    _todoRig.root.transform.rotation = Quaternion.Euler(0f, e.todoYaw * Mathf.Rad2Deg, 0f);
                    float w = e.phase == ShinjukuPhase.TodoYujiBattle ? Mathf.Sin(e.realT * 12f) * 26f : 0f;
                    _todoRig.legL.localEulerAngles = new Vector3(w, 0f, 0f);
                    _todoRig.legR.localEulerAngles = new Vector3(-w, 0f, 0f);
                    // Raise Vibraslap arm dramatically on intro & during clap telegraphs!
                    float lArmX = (e.phase == ShinjukuPhase.TodoYujiIntro || e.todoSwapTeleT > 0f || e.todoAnimT > 0f) ? -142f : -36f;
                    _todoRig.armL.localEulerAngles = new Vector3(lArmX, 12f, 16f);
                    _todoRig.armR.localEulerAngles = new Vector3(e.todoAnimT > 0f ? -112f : (-w * 0.4f), -10f, -10f);
                    if (_todoRig.auraRing != null)
                        _todoRig.auraRing.localEulerAngles = new Vector3(90f, e.realT * 240f, 0f);
                }
            }
            if (_boogieRingGo != null)
            {
                bool showBr = isR9 && e.todoSwapTeleT > 0f && e.todoAlive;
                _boogieRingGo.SetActive(showBr);
                if (showBr)
                {
                    _boogieRingGo.transform.position = new Vector3(e.todoX, 0.05f, e.todoZ);
                    _boogieRingGo.transform.LookAt(_cam.transform.position);
                    float sc = 1.0f + Mathf.Sin(e.realT * 30f) * 0.25f;
                    _boogieRingGo.transform.localScale = Vector3.one * sc;
                }
            }
            for (int r = 0; r < _cursedRocks.Length; r++)
            {
                if (_cursedRocks[r] == null) continue;
                bool showRk = isR9 && e.phase != ShinjukuPhase.YujoTeaserOutro;
                _cursedRocks[r].SetActive(showRk);
                if (showRk)
                {
                    _cursedRocks[r].transform.position = new Vector3(e.todoRockX[r], 0.05f + Mathf.Sin(e.realT * 3.5f + r * 2f) * 0.08f, e.todoRockZ[r]);
                    _cursedRocks[r].transform.Rotate(0f, 24f * dt, 0f);
                }
            }
            if (_yujoRig != null)
            {
                bool showYujo = (e.phase == ShinjukuPhase.YujoTeaserOutro && e.yujoOutroStage >= 1)
                    || e.IsRound10Phase();
                _yujoRig.root.SetActive(showYujo);
                if (showYujo)
                {
                    _yujoRig.root.transform.position = new Vector3(e.yujoX, 0f, e.yujoZ);
                    float yYaw = e.phase == ShinjukuPhase.YujoTeaserOutro ? 0f : e.yujoYaw * Mathf.Rad2Deg;
                    _yujoRig.root.transform.rotation = Quaternion.Euler(0f, yYaw, 0f);
                    if (_yujoRig.infinitySphere != null)
                    {
                        bool infOn = e.phase == ShinjukuPhase.YujoBattle && e.yujoBurnoutT <= 0f;
                        _yujoRig.infinitySphere.gameObject.SetActive(infOn);
                        if (infOn)
                        {
                            float s = 2.65f + Mathf.Sin(e.realT * 4f) * 0.06f + e.infinityRippleT * 0.35f;
                            _yujoRig.infinitySphere.localScale = Vector3.one * s;
                        }
                    }
                    if (_yujoRig.body != null)
                    {
                        if (e.phase == ShinjukuPhase.YujoCollapseOutro)
                        {
                            float fall = Mathf.Clamp01(e.yujoCollapseT / 0.85f);
                            _yujoRig.body.localEulerAngles = new Vector3(90f * fall, 0f, 0f);
                            _yujoRig.body.localPosition = new Vector3(0f, Mathf.Lerp(0f, -0.18f, fall), Mathf.Lerp(0f, 0.85f, fall));
                        }
                        else if (e.yujoClumsyT > 0f)
                        {
                            _yujoRig.body.localEulerAngles = new Vector3(14f, Mathf.Sin(e.realT * 10f) * 14f, Mathf.Cos(e.realT * 9f) * 12f);
                            _yujoRig.body.localPosition = Vector3.zero;
                        }
                        else if (e.yujoStunT > 0f)
                        {
                            _yujoRig.body.localEulerAngles = new Vector3(-12f, 0f, Mathf.Sin(e.realT * 16f) * 8f);
                            _yujoRig.body.localPosition = Vector3.zero;
                        }
                        else
                        {
                            _yujoRig.body.localEulerAngles = Vector3.zero;
                            _yujoRig.body.localPosition = new Vector3(0f, Mathf.Sin(e.realT * 2.5f) * 0.03f, 0f);
                        }
                    }
                    if (_yujoRig.legL != null && _yujoRig.legR != null)
                    {
                        float w = e.phase == ShinjukuPhase.YujoBattle && e.yujoStunT <= 0f && e.yujoClumsyT <= 0f ? Mathf.Sin(e.realT * 9f) * 20f : 0f;
                        _yujoRig.legL.localEulerAngles = new Vector3(w, 0f, 0f);
                        _yujoRig.legR.localEulerAngles = new Vector3(-w, 0f, 0f);
                    }
                    if (_yujoRig.armL != null && _yujoRig.armR != null)
                    {
                        if (e.phase == ShinjukuPhase.YujoPurpleClimax)
                        {
                            _yujoRig.armL.localEulerAngles = new Vector3(-86f, 22f, 0f);
                            _yujoRig.armR.localEulerAngles = new Vector3(-86f, -22f, 0f);
                        }
                        else if (e.yujoClashWarnT > 0f || e.yujoClashActiveT > 0f)
                        {
                            _yujoRig.armL.localEulerAngles = new Vector3(-78f, 32f, -18f);
                            _yujoRig.armR.localEulerAngles = new Vector3(-78f, -32f, 18f);
                        }
                        else if (e.yujoAnimT > 0f)
                        {
                            _yujoRig.armR.localEulerAngles = new Vector3(-115f, 0f, -10f);
                            _yujoRig.armL.localEulerAngles = new Vector3(-35f, 0f, 10f);
                        }
                        else
                        {
                            _yujoRig.armL.localEulerAngles = new Vector3(-18f, 0f, 10f);
                            _yujoRig.armR.localEulerAngles = new Vector3(-18f, 0f, -10f);
                        }
                    }
                    if (_yujoRig.auraRing != null)
                        _yujoRig.auraRing.localEulerAngles = new Vector3(90f, -e.realT * 120f, 0f);
                }
            }
            if (_yujoDomainDomeGo != null)
            {
                bool showDome = e.IsRound10Phase() && e.yujoDomainActive && e.phase != ShinjukuPhase.YujoCollapseOutro;
                _yujoDomainDomeGo.SetActive(showDome);
                if (showDome) _yujoDomainDomeGo.transform.Rotate(0f, 3.5f * dt, 0f);
            }
            if (_inumakiRecorderGo != null)
            {
                bool showRec = e.phase == ShinjukuPhase.YujoPurpleClimax && e.yujoPurpleSeqT < 2.9f;
                _inumakiRecorderGo.SetActive(showRec);
                if (showRec)
                {
                    _inumakiRecorderGo.transform.position = new Vector3(e.yujoRecorderX, 0.25f, e.yujoRecorderZ);
                    _inumakiRecorderGo.transform.LookAt(new Vector3(e.sukunaX, 1.4f, e.sukunaZ));
                }
            }
            if (_yujoPurpleOrbGo != null)
            {
                bool showP = e.phase == ShinjukuPhase.YujoPurpleClimax && e.yujoPurpleStage >= 1;
                _yujoPurpleOrbGo.SetActive(showP);
                if (showP)
                {
                    float t = e.yujoPurpleStage == 1 ? Mathf.Clamp01((e.yujoPurpleSeqT - 1.5f) / 1.6f) : 1f;
                    float travel = e.yujoPurpleStage >= 2 ? Mathf.Clamp01((e.yujoPurpleSeqT - 3.1f) / 0.6f) : 0f;
                    Vector3 start = new Vector3(e.yujoX, 2.2f, e.yujoZ);
                    Vector3 target = new Vector3(e.sukunaX, 1.8f, e.sukunaZ);
                    _yujoPurpleOrbGo.transform.position = Vector3.Lerp(start, target, travel * 0.72f);
                    float sc = e.yujoPurpleStage >= 2 ? Mathf.Lerp(1.8f, 4.6f, travel) : Mathf.Lerp(0.35f, 1.55f, t);
                    _yujoPurpleOrbGo.transform.localScale = Vector3.one * sc;
                }
            }

            // Round 11: Hana Kurusu / Angel, Jacob's Ladder Beam & Floating Stepping Stones
            if (_angelRig != null)
            {
                bool showAng = isR11 && e.angelAlive;
                _angelRig.root.SetActive(showAng);
                if (showAng)
                {
                    _angelRig.root.transform.position = new Vector3(e.angelX, e.angelY, e.angelZ);
                    _angelRig.root.transform.rotation = Quaternion.Euler(0f, e.angelYaw * Mathf.Rad2Deg, 0f);
                    if (_angelRig.body != null)
                    {
                        _angelRig.body.localEulerAngles = e.angelGroundedT > 0f ? new Vector3(24f, 0f, 0f) : new Vector3(8f, 0f, 0f);
                        _angelRig.body.localPosition = new Vector3(0f, Mathf.Sin(e.realT * 3.5f) * 0.08f, 0f);
                    }
                    if (_angelRig.armR != null)
                        _angelRig.armR.localEulerAngles = new Vector3((e.angelLadderWarnT > 0f || e.angelLadderActiveT > 0f) ? -68f : -36f, 8f, -10f);
                    if (_angelRig.auraRing != null)
                    {
                        _angelRig.auraRing.gameObject.SetActive(e.angelGroundedT <= 0f);
                        _angelRig.auraRing.localEulerAngles = new Vector3(90f, e.realT * 140f, 0f);
                    }
                }
            }
            if (_jacobStonesGo != null)
            {
                bool showStones = e.phase == ShinjukuPhase.AngelBattle && (e.angelLadderActiveT > 0f || e.angelLadderWarnT > 0f || e.angelClimbDashT > 0f);
                _jacobStonesGo.SetActive(showStones);
                if (showStones)
                {
                    _jacobStonesGo.transform.position = new Vector3(e.angelLadderX, 0f, e.angelLadderZ);
                    _jacobStonesGo.transform.Rotate(0f, 18f * dt, 0f);
                }
            }
            // Round 12: Yuji Domain "神秘农家乐", Megumi Shadow Puddle, Nobara Chamber & Blobkuna
            if (_yujiDomainEnvGo != null)
            {
                _yujiDomainEnvGo.SetActive(yujiDomVis);
            }
            if (_megumiPuddleGo != null)
            {
                bool showPud = e.phase == ShinjukuPhase.YujiDomainBattle && (e.r12ShadowWarnT > 0f || e.megumiTrapT > 0f);
                _megumiPuddleGo.SetActive(showPud);
                if (showPud)
                {
                    _megumiPuddleGo.transform.position = new Vector3(e.r12ShadowX, 0.02f, e.r12ShadowZ);
                    float sc = e.megumiTrapT > 0f ? 1.15f : Mathf.Lerp(0.45f, 1.0f, 1f - Mathf.Clamp01(e.r12ShadowWarnT / ShinjukuEngine.R12_SHADOW_PUDDLE_WARN));
                    _megumiPuddleGo.transform.localScale = new Vector3(sc, 1f, sc);
                }
            }
            if (_nobaraChamberGo != null)
            {
                bool showChamber = e.phase == ShinjukuPhase.NobaraResonanceCutscene && e.r12ResonanceStage == 1;
                _nobaraChamberGo.SetActive(showChamber);
                if (showChamber)
                {
                    _nobaraChamberGo.transform.position = new Vector3(140f, 0f, 0f);
                    Transform wall = _nobaraChamberGo.transform.Find("ChamberBackWall");
                    if (wall != null) wall.gameObject.SetActive(true);
                    Transform tbl = _nobaraChamberGo.transform.Find("ChamberTable");
                    if (tbl != null) tbl.gameObject.SetActive(true);
                    Transform rit = _nobaraChamberGo.transform.Find("RitualProp");
                    if (rit != null) rit.gameObject.SetActive(true);
                    Transform flr = _nobaraChamberGo.transform.Find("Cube");
                    if (flr != null) flr.gameObject.SetActive(true);
                    float hitT = Mathf.Clamp01((e.r12ResonanceT - 0.95f) / 0.85f);
                    if (_nobaraChamberRig != null && _nobaraChamberRig.armR != null)
                    {
                        // Swing hammer to right-lower side of face so eyepatch, right eye & smirk stay unobstructed!
                        float swing = hitT < 0.45f ? Mathf.Lerp(-44f, -22f, hitT / 0.45f) : Mathf.Lerp(-22f, -34f, (hitT - 0.45f) / 0.55f);
                        _nobaraChamberRig.armR.localEulerAngles = new Vector3(swing, -24f, -22f);
                    }
                    if (_nobaraChamberFlashGo != null)
                        _nobaraChamberFlashGo.SetActive(hitT >= 0.42f);
                }
            }
            if (_resonanceNailsGo != null)
            {
                bool showNails = (e.phase == ShinjukuPhase.NobaraResonanceCutscene && e.r12ResonanceStage >= 2)
                    || (e.phase == ShinjukuPhase.FinaleLastStand && e.phaseT < 1.6f);
                _resonanceNailsGo.SetActive(showNails);
                if (showNails)
                {
                    _resonanceNailsGo.transform.position = new Vector3(e.sukunaX, 0f, e.sukunaZ);
                    _resonanceNailsGo.transform.Rotate(0f, 60f * dt, 0f);
                }
            }
            if (_blobkunaGo != null)
            {
                bool showBlob = e.phase == ShinjukuPhase.CanonEndingOutro;
                _blobkunaGo.SetActive(showBlob);
                if (showBlob)
                {
                    _blobkunaGo.transform.position = new Vector3(e.sukunaX, 0f, e.sukunaZ);
                    float shrink = e.r12EndingT > 3.6f ? Mathf.Lerp(1.35f, 0.25f, (e.r12EndingT - 3.6f) / 2.6f) : 1.35f;
                    float pulse = 1f + Mathf.Sin(e.realT * 14f) * 0.08f;
                    _blobkunaGo.transform.localScale = Vector3.one * (shrink * pulse);
                }
            }
            if (_miguelRig != null)
            {
                bool showM = isR7 && e.miguelAlive;
                _miguelRig.root.SetActive(showM);
                if (showM)
                {
                    _miguelRig.root.transform.position = new Vector3(e.miguelX, e.miguelY, e.miguelZ);
                    _miguelRig.root.transform.rotation = Quaternion.Euler(0f, e.miguelYaw * Mathf.Rad2Deg, 0f);
                    float w = e.phase == ShinjukuPhase.MiguelLarueBattle && e.miguelStunT <= 0f ? Mathf.Sin(e.realT * (e.miguelPrayerActive ? 16f : 11f)) * 28f : 0f;
                    _miguelRig.legL.localEulerAngles = new Vector3(w, 0f, 0f);
                    _miguelRig.legR.localEulerAngles = new Vector3(-w, 0f, 0f);
                    _miguelRig.armR.localEulerAngles = new Vector3(e.miguelAnimT > 0f ? -118f : (e.miguelPrayerActive ? -65f : -28f), 0f, e.miguelPrayerActive ? -30f : -8f);
                    _miguelRig.armL.localEulerAngles = new Vector3(e.miguelPrayerActive ? -65f : (-w * 0.5f), 0f, e.miguelPrayerActive ? 30f : 8f);
                    if (_miguelRig.auraRing != null)
                    {
                        _miguelRig.auraRing.gameObject.SetActive(e.miguelPrayerActive && e.miguelStunT <= 0f);
                        if (_miguelRig.auraRing.gameObject.activeSelf)
                            _miguelRig.auraRing.localEulerAngles = new Vector3(90f, e.realT * 180f, 0f);
                    }
                }
            }
            if (_larueRig != null)
            {
                bool showL = isR7 && e.larueAlive;
                _larueRig.root.SetActive(showL);
                if (showL)
                {
                    _larueRig.root.transform.position = new Vector3(e.larueX, e.larueY, e.larueZ);
                    _larueRig.root.transform.rotation = Quaternion.Euler(0f, e.larueYaw * Mathf.Rad2Deg, 0f);
                    float w = e.phase == ShinjukuPhase.MiguelLarueBattle ? Mathf.Sin(e.realT * 10f) * 20f : 0f;
                    _larueRig.legL.localEulerAngles = new Vector3(w, 0f, 0f);
                    _larueRig.legR.localEulerAngles = new Vector3(-w, 0f, 0f);
                    _larueRig.armR.localEulerAngles = new Vector3(e.larueHeartPullT > 0f || e.larueHandTeleT > 0f ? -125f : -25f, 0f, -10f);
                    _larueRig.armL.localEulerAngles = new Vector3(e.larueHeartPullT > 0f ? -115f : (-w * 0.4f), 0f, 10f);
                    if (_larueRig.auraRing != null)
                    {
                        _larueRig.auraRing.gameObject.SetActive(e.larueHeartPullT > 0f);
                        if (_larueRig.auraRing.gameObject.activeSelf)
                            _larueRig.auraRing.localEulerAngles = new Vector3(90f, -e.realT * 240f, 0f);
                    }
                }
            }
            if (_larueHandGo != null)
            {
                bool showHand = isR7 && (e.larueHandTeleT > 0f || e.larueHeartPullT > 0f);
                _larueHandGo.SetActive(showHand);
                if (showHand)
                {
                    if (e.larueHandTeleT > 0f)
                    {
                        float h = 1.6f + Mathf.Clamp01(e.larueHandTeleT / 0.65f) * 6.5f;
                        _larueHandGo.transform.position = new Vector3(e.larueHandX, h, e.larueHandZ);
                    }
                    else
                    {
                        _larueHandGo.transform.position = new Vector3(e.larueX, 2.2f + Mathf.Sin(e.realT * 8f) * 0.3f, e.larueZ + 1.8f);
                    }
                    _larueHandGo.transform.LookAt(new Vector3(e.sukunaX, 1.5f, e.sukunaZ));
                }
            }
            if (_chosoRig != null)
            {
                bool showC = isR8 && e.chosoAlive;
                _chosoRig.root.SetActive(showC);
                if (showC)
                {
                    _chosoRig.root.transform.position = new Vector3(e.chosoX, e.chosoY, e.chosoZ);
                    _chosoRig.root.transform.rotation = Quaternion.Euler(0f, e.chosoYaw * Mathf.Rad2Deg, 0f);
                    float w = e.phase == ShinjukuPhase.AwakenedYujiBattle ? Mathf.Sin(e.realT * 10f) * 20f : 0f;
                    _chosoRig.legL.localEulerAngles = new Vector3(w, 0f, 0f);
                    _chosoRig.legR.localEulerAngles = new Vector3(-w, 0f, 0f);
                    _chosoRig.armR.localEulerAngles = new Vector3(e.chosoBeamTeleT > 0f ? -92f : -28f, 0f, -8f);
                    _chosoRig.armL.localEulerAngles = new Vector3(e.chosoBeamTeleT > 0f ? -92f : (-w * 0.4f), 0f, 8f);
                    if (_chosoRig.auraRing != null)
                        _chosoRig.auraRing.localEulerAngles = new Vector3(90f, e.realT * 200f, 0f);
                }
            }
            if (_scissorLineGo != null)
            {
                bool showSc = isR8 && e.yujiScissorTeleT > 0f;
                _scissorLineGo.SetActive(showSc);
                if (showSc)
                {
                    _scissorLineGo.transform.position = new Vector3(e.yujiScissorX, 0.04f, e.yujiScissorZ);
                    _scissorLineGo.transform.rotation = Quaternion.Euler(0f, e.yujiScissorYaw * Mathf.Rad2Deg, 0f);
                }
            }
            if (_supernovaGo != null)
            {
                bool showSn = isR8 && e.chosoSupernovaTeleT > 0f;
                _supernovaGo.SetActive(showSn);
                if (showSn)
                {
                    _supernovaGo.transform.position = new Vector3(e.chosoSupernovaX, 0.05f, e.chosoSupernovaZ);
                    _supernovaGo.transform.Rotate(0f, 220f * dt, 0f);
                }
            }
            if (_fugaPillarGo != null)
            {
                bool showFp = e.phase == ShinjukuPhase.FugaFurnaceClimax && e.fugaClimaxStage >= 1;
                _fugaPillarGo.SetActive(showFp);
                if (showFp)
                {
                    float pulse = 1.0f + Mathf.Sin(e.realT * 18f) * 0.08f;
                    _fugaPillarGo.transform.position = new Vector3(0f, 0f, -6f);
                    _fugaPillarGo.transform.localScale = new Vector3(pulse, 1f, pulse);
                    _fugaPillarGo.transform.Rotate(0f, 45f * dt, 0f);
                }
            }
            if (_bloodDomeGo != null)
            {
                bool showDome = isR8 && (e.yujiBloodShieldT > 0f || (e.phase == ShinjukuPhase.FugaFurnaceClimax && e.fugaClimaxStage >= 2));
                _bloodDomeGo.SetActive(showDome);
                if (showDome)
                {
                    _bloodDomeGo.transform.position = new Vector3(e.yujiX, 0.05f, e.yujiZ);
                    float dSc = e.phase == ShinjukuPhase.FugaFurnaceClimax ? 1.25f : 0.72f;
                    _bloodDomeGo.transform.localScale = Vector3.one * dSc;
                }
            }
            if (_courtroomGo != null) _courtroomGo.SetActive(e.phase == ShinjukuPhase.DeadlySentencing);
            if (_waffleScarsGo != null) _waffleScarsGo.SetActive(isR3 || isR4 || isR5 || isR6);
            if (_makiRig != null)
            {
                bool showM = isR5 && e.makiAlive;
                _makiRig.root.SetActive(showM);
                if (showM)
                {
                    _makiRig.root.transform.position = new Vector3(e.makiX, e.makiY, e.makiZ);
                    _makiRig.root.transform.rotation = Quaternion.Euler(0f, e.makiYaw * Mathf.Rad2Deg, 0f);
                    float w = e.phase == ShinjukuPhase.MakiBattle ? Mathf.Sin(e.realT * 18f) * 32f : 0f;
                    _makiRig.legL.localEulerAngles = new Vector3(w, 0f, 0f);
                    _makiRig.legR.localEulerAngles = new Vector3(-w, 0f, 0f);
                    _makiRig.armR.localEulerAngles = new Vector3(e.makiAnimT > 0f ? -120f : -36f, 16f, -12f);
                    _makiRig.armL.localEulerAngles = new Vector3(-w * 0.6f, 0f, 12f);
                    if (_makiRig.auraRing != null)
                    {
                        _makiRig.auraRing.gameObject.SetActive(e.makiAirHopT > 0f || e.makiIaiTeleT > 0f);
                        if (_makiRig.auraRing.gameObject.activeSelf) _makiRig.auraRing.localEulerAngles = new Vector3(90f, e.realT * 360f, 0f);
                    }
                }
            }
            if (_kusaRig != null)
            {
                bool showK = isR6 && e.kusaAlive;
                _kusaRig.root.SetActive(showK);
                if (showK)
                {
                    _kusaRig.root.transform.position = new Vector3(e.kusaX, e.kusaY, e.kusaZ);
                    _kusaRig.root.transform.rotation = Quaternion.Euler(0f, e.kusaYaw * Mathf.Rad2Deg, 0f);
                    float w = e.phase == ShinjukuPhase.KusakabeBattle && e.kusaDomainBrokenT <= 0f ? Mathf.Sin(e.realT * 11f) * 20f : 0f;
                    _kusaRig.legL.localEulerAngles = new Vector3(w, 0f, 0f);
                    _kusaRig.legR.localEulerAngles = new Vector3(-w, 0f, 0f);
                    _kusaRig.armR.localEulerAngles = new Vector3(e.kusaDomainBrokenT > 0f ? -20f : (e.kusaAnimT > 0f ? -118f : -46f), 20f, -12f);
                    _kusaRig.armL.localEulerAngles = new Vector3(-w * 0.4f, 0f, 8f);
                    if (_kusaRig.steelBladeRoot != null) _kusaRig.steelBladeRoot.gameObject.SetActive(!e.kusaPhase2Blade);
                    if (_kusaRig.energyBladeRoot != null) _kusaRig.energyBladeRoot.gameObject.SetActive(e.kusaPhase2Blade);
                }
            }
            if (_simpleDomainGo != null)
            {
                bool showSd = isR6 && e.kusaSimpleDomainActive && e.kusaAlive;
                _simpleDomainGo.SetActive(showSd);
                if (showSd)
                {
                    _simpleDomainGo.transform.position = new Vector3(e.kusaX, 0.05f, e.kusaZ);
                    _simpleDomainGo.transform.localScale = new Vector3(e.kusaSimpleDomainR, 1f, e.kusaSimpleDomainR);
                    _simpleDomainGo.transform.Rotate(0f, 18f * dt, 0f);
                }
            }
            if (_xSlashGo != null)
            {
                bool showX = e.phase == ShinjukuPhase.KusakabeXSlashFinisher && e.kusaFinisherT >= 1.05f && e.kusaFinisherT <= 2.25f;
                _xSlashGo.SetActive(showX);
                if (showX)
                {
                    _xSlashGo.transform.position = new Vector3(e.kusaX, 1.55f, e.kusaZ);
                    _xSlashGo.transform.LookAt(_cam.transform.position);
                }
            }
            if (_yutaDomainGo != null) _yutaDomainGo.SetActive(isR4 && yutaDomVis);
            if (_hwbSphereGo != null)
            {
                _hwbSphereGo.SetActive(e.hwbActive && isR4);
                if (_hwbSphereGo.activeSelf)
                {
                    _hwbSphereGo.transform.position = new Vector3(e.sukunaX, e.sukunaY, e.sukunaZ);
                    _hwbSphereGo.transform.Rotate(0f, 65f * dt, 0f);
                }
            }
            if (_jacobPillarGo != null)
            {
                bool showJacob = (isR4 && (e.jacobChargeT > 0f || _jacobStrikeFlashT > 0f))
                    || (isR11 && (e.angelLadderWarnT > 0f || e.angelLadderActiveT > 0f));
                _jacobPillarGo.SetActive(showJacob);
                if (showJacob)
                {
                    if (isR11)
                    {
                        _jacobPillarGo.transform.position = new Vector3(e.angelLadderX, 0f, e.angelLadderZ);
                        float pulse = e.angelLadderActiveT > 0f ? 1.55f : (0.55f + (1f - Mathf.Clamp01(e.angelLadderWarnT / ShinjukuEngine.ANGEL_LADDER_WARN)) * 0.45f);
                        _jacobPillarGo.transform.localScale = new Vector3(pulse, 1.25f, pulse);
                    }
                    else
                    {
                        _jacobPillarGo.transform.position = new Vector3(e.sukunaX, 0f, e.sukunaZ);
                        float pulse = _jacobStrikeFlashT > 0f ? 1.45f : (0.55f + (1f - Mathf.Clamp01(e.jacobChargeT / ShinjukuEngine.JACOB_LADDER_CHARGE)) * 0.55f);
                        _jacobPillarGo.transform.localScale = new Vector3(pulse, 1f, pulse);
                    }
                }
            }
            if (_yujiRig != null)
            {
                bool showY = (isR3 || isR4 || isR8 || isR11 || (isR12 && e.phase != ShinjukuPhase.IfEndingOutro) || (isR9 && e.phase != ShinjukuPhase.YujoTeaserOutro) || (e.phase == ShinjukuPhase.YujiReturnBlackFlash && e.r7FinisherHitDone)) && e.yujiAlive;
                _yujiRig.root.SetActive(showY);
                if (showY)
                {
                    _yujiRig.root.transform.position = new Vector3(e.yujiX, e.yujiY, e.yujiZ);
                    _yujiRig.root.transform.rotation = Quaternion.Euler(0f, e.yujiYaw * Mathf.Rad2Deg, 0f);
                    float w = (e.phase == ShinjukuPhase.YujiHigurumaBattle || e.phase == ShinjukuPhase.YutaYujiBattle || e.phase == ShinjukuPhase.AwakenedYujiBattle || e.phase == ShinjukuPhase.TodoYujiBattle || e.phase == ShinjukuPhase.AngelBattle || e.phase == ShinjukuPhase.YujiDomainBattle || e.phase == ShinjukuPhase.FinaleLastStand) ? Mathf.Sin(e.realT * 13f) * 28f : 0f;
                    _yujiRig.legL.localEulerAngles = new Vector3(w, 0f, 0f);
                    _yujiRig.legR.localEulerAngles = new Vector3(-w, 0f, 0f);
                    _yujiRig.armR.localEulerAngles = new Vector3(e.yujiAnimT > 0f ? -110f : -28f, 0f, -10f);
                    _yujiRig.armL.localEulerAngles = new Vector3(e.yujiBeamTeleT > 0f ? -92f : (-w * 0.5f), e.yujiBeamTeleT > 0f ? 28f : 0f, 10f);
                    if (_yujiRig.auraRing != null)
                    {
                        _yujiRig.auraRing.gameObject.SetActive(e.yujiPhase2);
                        if (e.yujiPhase2) _yujiRig.auraRing.localEulerAngles = new Vector3(90f, e.realT * 260f, 0f);
                    }
                }
            }
            if (_yutaRig != null)
            {
                bool showYuta = isR4 && e.yutaAlive;
                _yutaRig.root.SetActive(showYuta);
                if (showYuta)
                {
                    _yutaRig.root.transform.position = new Vector3(e.yutaX, e.yutaY, e.yutaZ);
                    _yutaRig.root.transform.rotation = Quaternion.Euler(0f, e.yutaYaw * Mathf.Rad2Deg, 0f);
                    float w = e.phase == ShinjukuPhase.YutaYujiBattle ? Mathf.Sin(e.realT * 12f) * 24f : 0f;
                    _yutaRig.legL.localEulerAngles = new Vector3(w, 0f, 0f);
                    _yutaRig.legR.localEulerAngles = new Vector3(-w, 0f, 0f);
                    _yutaRig.armR.localEulerAngles = new Vector3(e.yutaAnimT > 0f ? -115f : -32f, 10f, -10f);
                    _yutaRig.armL.localEulerAngles = new Vector3(-w * 0.4f, 0f, 8f);
                    if (_yutaRig.auraRing != null) _yutaRig.auraRing.localEulerAngles = new Vector3(90f, e.realT * 220f, 0f);
                }
            }
            if (_rikaRig != null)
            {
                bool showRika = isR4 && e.rikaActive;
                _rikaRig.root.SetActive(showRika);
                if (showRika)
                {
                    float hover = Mathf.Sin(e.realT * 3.8f) * 0.25f;
                    _rikaRig.root.transform.position = new Vector3(e.rikaX, e.rikaY + hover, e.rikaZ);
                    _rikaRig.root.transform.rotation = Quaternion.Euler(0f, e.rikaYaw * Mathf.Rad2Deg, 0f);
                    float sc = e.rikaAnimT > 0f ? 1.12f : 1.0f;
                    _rikaRig.body.localScale = Vector3.one * sc;
                    if (_rikaRig.auraRing != null) _rikaRig.auraRing.localEulerAngles = new Vector3(90f, -e.realT * 200f, 0f);
                }
            }
            if (_higuRig != null)
            {
                bool showH = isR3 && e.higurumaAlive;
                _higuRig.root.SetActive(showH);
                if (showH)
                {
                    _higuRig.root.transform.position = new Vector3(e.higuX, e.higuY, e.higuZ);
                    _higuRig.root.transform.rotation = Quaternion.Euler(0f, e.higuYaw * Mathf.Rad2Deg, 0f);
                    float w = e.phase == ShinjukuPhase.YujiHigurumaBattle ? Mathf.Sin(e.realT * 10f) * 22f : 0f;
                    _higuRig.legL.localEulerAngles = new Vector3(w, 0f, 0f);
                    _higuRig.legR.localEulerAngles = new Vector3(-w, 0f, 0f);
                    _higuRig.armR.localEulerAngles = new Vector3(e.higuAnimT > 0f ? -118f : (e.higuSwordTeleT > 0f ? -135f : -22f), 0f, -8f);
                    _higuRig.armL.localEulerAngles = new Vector3(-w * 0.4f, 0f, 8f);
                    if (_higuRig.gavelRoot != null)
                    {
                        _higuRig.gavelRoot.gameObject.SetActive(!e.higuExecSwordActive);
                        _higuRig.gavelRoot.localScale = e.higuGavelSlamT > 0f ? Vector3.one * 2.6f : Vector3.one;
                    }
                    if (_higuRig.execSwordRoot != null)
                        _higuRig.execSwordRoot.gameObject.SetActive(e.higuExecSwordActive);
                    if (_higuRig.infinitySphere != null)
                        _higuRig.infinitySphere.gameObject.SetActive(e.higuDomainAmpT > 0f);
                }
            }
            if (_lockReticleGo != null)
            {
                bool showRet = ((e.phase == ShinjukuPhase.YujiHigurumaBattle && (e.yujiAlive || e.higurumaAlive))
                    || (e.phase == ShinjukuPhase.YutaYujiBattle && (e.yujiAlive || e.yutaAlive))
                    || (e.phase == ShinjukuPhase.MakiBattle && e.makiAlive && e.makiStealthT <= 0f)
                    || (e.phase == ShinjukuPhase.KusakabeBattle && e.kusaAlive)
                    || (e.phase == ShinjukuPhase.MiguelLarueBattle && (e.miguelAlive || e.larueAlive))
                    || (e.phase == ShinjukuPhase.AwakenedYujiBattle && (e.yujiAlive || e.chosoAlive))
                    || (e.phase == ShinjukuPhase.TodoYujiBattle && (e.yujiAlive || e.todoAlive))
            || (e.phase == ShinjukuPhase.YujoBattle && e.yujoAlive)) && e.lockOn;
                _lockReticleGo.SetActive(showRet);
                if (showRet)
                {
                    float rx = e.ActiveEnemyX(), rz = e.ActiveEnemyZ();
                    _lockReticleGo.transform.position = new Vector3(rx, 2.55f + Mathf.Sin(e.realT * 6f) * 0.14f, rz);
                    _lockReticleGo.transform.Rotate(0f, 140f * dt, 0f);
                }
            }

            // Mahoraga rig + independently rotating Dharma Wheel!
            if (_mahoRig != null)
            {
                _mahoRig.root.SetActive(e.mahoAlive);
                if (e.mahoAlive)
                {
                    _mahoRig.root.transform.position = new Vector3(e.mahoX, e.mahoY, e.mahoZ);
                    _mahoRig.root.transform.rotation = Quaternion.Euler(0f, e.mahoYaw * Mathf.Rad2Deg, 0f);
                    float targetA = e.adaptWheelStep * 45f;
                    _mahoRig.wheelCurrentAngle = Mathf.Lerp(_mahoRig.wheelCurrentAngle, targetA, Mathf.Clamp01(dt * 8f));
                    _mahoRig.wheelPivot.localEulerAngles = new Vector3(0f, _mahoRig.wheelCurrentAngle, 0f);
                    _mahoRig.armR.localEulerAngles = new Vector3(e.mahoAnimT > 0f ? -115f : -28f, 0f, -8f);
                    float walk = Mathf.Sin(e.realT * 10f) * 20f;
                    _mahoRig.legL.localEulerAngles = new Vector3(walk, 0f, 0f);
                    _mahoRig.legR.localEulerAngles = new Vector3(-walk, 0f, 0f);
                }
            }

            // Agito rig + emerald healing tether to Sukuna
            if (_agitoRig != null)
            {
                _agitoRig.root.SetActive(e.agitoAlive);
                if (e.agitoAlive)
                {
                    _agitoRig.root.transform.position = new Vector3(e.agitoX, e.agitoY + 0.5f + Mathf.Sin(e.realT * 6f) * 0.25f, e.agitoZ);
                    _agitoRig.root.transform.rotation = Quaternion.Euler(0f, e.agitoYaw * Mathf.Rad2Deg, 0f);
                }
            }
            if (_healTetherLr != null)
            {
                bool showHeal = e.agitoAlive && !e.finaleLocked1Pct && e.sukunaHp < e.sukunaMaxHp;
                _healTetherLr.enabled = showHeal;
                if (showHeal)
                {
                    _healTetherLr.SetPosition(0, new Vector3(e.agitoX, e.agitoY + 1.5f, e.agitoZ));
                    _healTetherLr.SetPosition(1, new Vector3(e.sukunaX, e.sukunaY + 1.2f, e.sukunaZ));
                }
            }

            // Sync Orbs (Blue / Red / Special Blue / Special Red / MBA Peashooter Lightning Orb)
            HashSet<int> aliveOrbs = new HashSet<int>();
            for (int i = 0; i < e.orbs.Count; i++)
            {
                ShinjukuOrb o = e.orbs[i]; aliveOrbs.Add(o.id);
                if (!_orbViews.TryGetValue(o.id, out GameObject go))
                {
                    if (o.type == "lightning_orb")
                    {
                        go = new GameObject("Orb_lightning_orb");
                        go.transform.SetParent(_root.transform, false);
                        ProceduralMeshes.AttachMesh(go.transform, "Core",
                            ProceduralMeshes.GetSmoothSphere(18, 12), Vector3.zero, Vector3.one * 0.62f,
                            ProceduralMaterials.Unlit(0xe8ffff, 4.0f), default, false);
                        Shader std = ProceduralMaterials.GetShader("Standard");
                        Material outerM = new Material(std);
                        outerM.SetFloat("_Mode", 3f);
                        outerM.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                        outerM.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                        outerM.SetInt("_ZWrite", 0);
                        outerM.EnableKeyword("_ALPHABLEND_ON");
                        outerM.EnableKeyword("_EMISSION");
                        outerM.renderQueue = 3060;
                        outerM.color = new Color(0.22f, 0.91f, 1.0f, 0.48f);
                        outerM.SetColor("_EmissionColor", new Color(0.32f, 0.95f, 1.0f) * 2.2f);
                        ProceduralMeshes.AttachMesh(go.transform, "Shell",
                            ProceduralMeshes.GetSmoothSphere(18, 12), Vector3.zero, Vector3.one,
                            outerM, default, false);
                        for (int hi = 0; hi < 2; hi++)
                        {
                            GameObject ringQ = GameObject.CreatePrimitive(PrimitiveType.Quad);
                            Destroy(ringQ.GetComponent<Collider>());
                            ringQ.transform.SetParent(go.transform, false);
                            ringQ.transform.localEulerAngles = hi == 0 ? new Vector3(38f, 0f, 22f) : new Vector3(-42f, 68f, 0f);
                            ringQ.transform.localScale = Vector3.one * 1.95f;
                            Material rm = ProceduralMaterials.FromShader("Shaders/WarGodShockRing");
                            rm.SetColor("_Color", hi == 0 ? new Color(0.28f, 0.94f, 1f) : new Color(0.85f, 0.98f, 1f));
                            rm.SetColor("_InnerColor", Color.white);
                            ringQ.GetComponent<Renderer>().sharedMaterial = rm;
                            ringQ.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                        }
                    }
                    else
                    {
                        int hex = (o.type == "blue" || o.type == "special_blue") ? 0x2299ff : 0xff2634;
                        go = ProceduralMeshes.AttachMesh(_root.transform, "Orb_" + o.type,
                            ProceduralMeshes.GetSmoothSphere(22, 14), Vector3.zero, Vector3.one * (o.r * 2f),
                            ProceduralMaterials.Unlit(hex, o.neverExpires ? 3.2f : 2.5f), default, false);
                    }
                    _orbViews[o.id] = go;
                }
                float pulse = 1f + Mathf.Sin(e.realT * 14f + o.id) * 0.10f;
                go.transform.position = new Vector3(o.x, o.y, o.z);
                go.transform.localScale = Vector3.one * (o.r * 2f * pulse);
                if (o.type == "lightning_orb")
                {
                    go.transform.Rotate(320f * dt, 480f * dt, 210f * dt);
                    if (UnityEngine.Random.value < dt * 20f)
                        _vfx.EmitBurst(go.transform.position, 0x7ef6ff, 2, 3.5f);
                }
            }
            CleanupViews(_orbViews, aliveOrbs);

            // Sync Slashes (Dismantle invisible shimmering blade / Fuga flaming arrow)
            HashSet<int> aliveSl = new HashSet<int>();
            for (int i = 0; i < e.slashes.Count; i++)
            {
                ShinjukuSlash sl = e.slashes[i]; aliveSl.Add(sl.id);
                if (!_slashViews.TryGetValue(sl.id, out GameObject go))
                {
                    if (_slashPool.Count > 0)
                    {
                        go = _slashPool.Pop();
                        if (go != null) go.SetActive(true);
                    }
                    if (go == null)
                    {
                        go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        Destroy(go.GetComponent<Collider>());
                        go.transform.SetParent(_root.transform, false);
                    }
                    if (sl.type == "fuga_arrow")
                    {
                        go.transform.localScale = new Vector3(0.45f, 0.45f, 4.2f);
                        go.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.Unlit(0xffaa22, 3.6f);
                    }
                    else
                    {
                        go.transform.localScale = new Vector3(2.24f, 0.12f, 0.52f); // -30% Dismantle width
                        go.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.Unlit(0xeef6ff, 2.8f);
                    }
                    go.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    _slashViews[sl.id] = go;
                }
                go.transform.position = new Vector3(sl.x, sl.y, sl.z);
                go.transform.eulerAngles = new Vector3(0f, sl.yaw * Mathf.Rad2Deg, sl.type == "dismantle" ? (sl.id % 2 == 0 ? 18f : -22f) : 0f);
            }
            RecycleViews(_slashViews, aliveSl, _slashPool, MAX_SLASH_POOL);
        }

        private void SyncMarvelVisuals(float dt)
        {
            ShinjukuEngine e = _engine;
            bool showPhoneRoom = e.phase == ShinjukuPhase.MarvelPhoneCutscene && e.marvelCutsceneStage < 2;
            ApplyShinjukuLighting(true, e.bossSukunaShrineActive, false, false, false, e.marvelDomainActive);

            // Hide R1-12 cast cleanly
            if (_rooftopView != null) _rooftopView.root.SetActive(false);
            if (_ruinsRoot != null) _ruinsRoot.SetActive(!showPhoneRoom);
            if (_sukunaRig != null) _sukunaRig.root.SetActive(false);
            if (_gojoRig != null) _gojoRig.root.SetActive(false);
            if (_kashimoRig != null) _kashimoRig.root.SetActive(false);
            if (_yujiRig != null) _yujiRig.root.SetActive(false);
            if (_higuRig != null) _higuRig.root.SetActive(false);
            if (_yutaRig != null) _yutaRig.root.SetActive(false);
            if (_rikaRig != null) _rikaRig.root.SetActive(false);
            if (_makiRig != null) _makiRig.root.SetActive(false);
            if (_kusaRig != null) _kusaRig.root.SetActive(false);
            if (_miguelRig != null) _miguelRig.root.SetActive(false);
            if (_larueRig != null) _larueRig.root.SetActive(false);
            if (_chosoRig != null) _chosoRig.root.SetActive(false);
            if (_todoRig != null) _todoRig.root.SetActive(false);
            if (_yujoRig != null) _yujoRig.root.SetActive(false);
            if (_angelRig != null) _angelRig.root.SetActive(false);
            if (_yujiDomainEnvGo != null) _yujiDomainEnvGo.SetActive(false);
            if (_megumiPuddleGo != null) _megumiPuddleGo.SetActive(false);
            if (_nobaraChamberGo != null) _nobaraChamberGo.SetActive(false);
            if (_resonanceNailsGo != null) _resonanceNailsGo.SetActive(false);
            if (_yutaDomainGo != null) _yutaDomainGo.SetActive(false);
            if (_yujoDomainDomeGo != null) _yujoDomainDomeGo.SetActive(false);
            if (_hwbSphereGo != null) _hwbSphereGo.SetActive(false);
            if (_jacobPillarGo != null) _jacobPillarGo.SetActive(false);
            if (_simpleDomainGo != null) _simpleDomainGo.SetActive(false);
            if (_courtroomGo != null) _courtroomGo.SetActive(false);
            if (_fpHands != null) _fpHands.SetActive(false);
            if (_healTetherLr != null) _healTetherLr.enabled = false;
            if (_gojoCorpseGo != null) _gojoCorpseGo.SetActive(false);
            if (_waffleScarsGo != null) _waffleScarsGo.SetActive(true);
            if (_lockReticleGo != null)
            {
                bool showRet = e.phase == ShinjukuPhase.MarvelBattle && e.lockOn;
                _lockReticleGo.SetActive(showRet);
                if (showRet)
                {
                    _lockReticleGo.transform.position = new Vector3(e.bossSukunaX, 2.75f + Mathf.Sin(e.realT * 6f) * 0.14f, e.bossSukunaZ);
                    _lockReticleGo.transform.Rotate(0f, 140f * dt, 0f);
                }
            }

            // Phone cutscene room (240, 0, 0)
            if (_phoneRoomGo != null)
            {
                _phoneRoomGo.SetActive(showPhoneRoom);
                if (showPhoneRoom && _phonePropPivot != null)
                {
                    float buzz = e.marvelCutsceneStage == 1 ? Mathf.Sin(e.realT * 42f) * 0.015f : 0f;
                    _phonePropPivot.localPosition = new Vector3(buzz, 1.24f, 0.62f);
                }
            }

            // 67 Restaurant Domain
            if (_restaurant67Go != null) _restaurant67Go.SetActive(e.marvelDomainActive);

            // Player: Fat Spider-Man <-> Clown Form during [Q] 流逝凄惨庭
            bool showPlayer = !showPhoneRoom && !(_isFps && e.phase == ShinjukuPhase.MarvelBattle);
            ShinjukuCharRig pRig = e.spideyClownForm ? _clownSpideyRig : _fatSpideyRig;
            if (_fatSpideyRig != null) _fatSpideyRig.root.SetActive(showPlayer && !e.spideyClownForm);
            if (_clownSpideyRig != null) _clownSpideyRig.root.SetActive(showPlayer && e.spideyClownForm);
            if (pRig != null && showPlayer)
            {
                pRig.root.transform.position = new Vector3(e.spideyX, e.spideyY, e.spideyZ);
                pRig.root.transform.rotation = Quaternion.Euler(0f, e.spideyYaw * Mathf.Rad2Deg, 0f);
                float mv = GameMath.Hypot(e.spideyVx, e.spideyVz);
                float sw = mv > 0.5f ? Mathf.Sin(e.realT * 13f) * 28f : 0f;
                pRig.legL.localEulerAngles = new Vector3(sw, 0f, 0f);
                pRig.legR.localEulerAngles = new Vector3(-sw, 0f, 0f);
                if (e.spideyAtkAnimT > 0f)
                {
                    float swingA = Mathf.Sin((e.spideyAtkAnimT / 0.28f) * Mathf.PI) * 95f;
                    pRig.armR.localEulerAngles = new Vector3(-86f, -35f + swingA, 0f);
                    pRig.armL.localEulerAngles = new Vector3(-30f, 12f, 14f);
                }
                else
                {
                    pRig.armR.localEulerAngles = new Vector3(-22f, -18f, -12f);
                    pRig.armL.localEulerAngles = new Vector3(-sw * 0.5f, 0f, 14f);
                }
            }

            // Boss Ultimate Sukuna (reuses 4-Armed Heian Rig) or Crying Sludge Form (宿坨)
            if (_heianRig != null)
            {
                bool showBoss = !showPhoneRoom && !e.bossSukunaSludgeForm;
                _heianRig.root.SetActive(showBoss);
                if (showBoss)
                {
                    _heianRig.root.transform.position = new Vector3(e.bossSukunaX, e.bossSukunaY, e.bossSukunaZ);
                    _heianRig.root.transform.rotation = Quaternion.Euler(0f, e.bossSukunaYaw * Mathf.Rad2Deg, 0f);
                    float bw = e.marvelAntManT > 0f ? Mathf.Sin(e.realT * 28f) * 8f : Mathf.Sin(e.realT * 8f) * 18f;
                    _heianRig.legL.localEulerAngles = new Vector3(bw, 0f, 0f);
                    _heianRig.legR.localEulerAngles = new Vector3(-bw, 0f, 0f);
                    if (e.bossSukunaShrineActive || e.bossSukunaWorldSlashChantT > 0f)
                    {
                        _heianRig.armL.localEulerAngles = new Vector3(-84f, 20f, 0f);
                        _heianRig.armR.localEulerAngles = new Vector3(-84f, -20f, 0f);
                        if (_heianRig.armL2 != null) _heianRig.armL2.localEulerAngles = new Vector3(-78f, 44f, -22f);
                        if (_heianRig.armR2 != null) _heianRig.armR2.localEulerAngles = new Vector3(-78f, -44f, 22f);
                    }
                    else
                    {
                        float bAtk = e.bossSukunaAtkAnimT > 0f ? -98f : -26f;
                        _heianRig.armR.localEulerAngles = new Vector3(bAtk, 0f, -8f);
                        _heianRig.armL.localEulerAngles = new Vector3(-bw * 0.5f, 0f, 8f);
                        if (_heianRig.armL2 != null) _heianRig.armL2.localEulerAngles = new Vector3(bw * 0.4f, 0f, 14f);
                        if (_heianRig.armR2 != null) _heianRig.armR2.localEulerAngles = new Vector3(-bw * 0.4f, 0f, -14f);
                    }
                }
            }
            if (_shrineGo != null)
            {
                _shrineGo.SetActive(!showPhoneRoom && e.bossSukunaShrineActive);
                if (e.bossSukunaShrineActive)
                    _shrineGo.transform.position = new Vector3(e.bossSukunaX, 0f, e.bossSukunaZ - 5.5f);
            }
            if (_blobkunaGo != null)
            {
                bool showSludge = !showPhoneRoom && e.bossSukunaSludgeForm;
                _blobkunaGo.SetActive(showSludge);
                if (showSludge)
                {
                    _blobkunaGo.transform.position = new Vector3(e.bossSukunaX, 0f, e.bossSukunaZ);
                    float pulse = 1f + Mathf.Sin(e.realT * 12f) * 0.09f;
                    _blobkunaGo.transform.localScale = Vector3.one * (1.65f * pulse);
                }
                if (_cryTearsGo != null)
                {
                    _cryTearsGo.SetActive(showSludge);
                    if (showSludge)
                    {
                        _cryTearsGo.transform.position = new Vector3(e.bossSukunaX, 0.05f, e.bossSukunaZ);
                        _cryTearsGo.transform.rotation = Quaternion.Euler(0f, e.bossSukunaYaw * Mathf.Rad2Deg, 0f);
                    }
                }
            }

            // Poop-yellow splatter on Boss Sukuna's face during [Q] 流逝凄惨庭
            if (_poopFaceGo != null)
            {
                bool showPoop = !showPhoneRoom && e.marvelPoopFaceActive && !e.bossSukunaSludgeForm;
                _poopFaceGo.SetActive(showPoop);
                if (showPoop)
                {
                    if (_heianRig != null && _heianRig.head != null)
                    {
                        _poopFaceGo.transform.position = _heianRig.head.position + _heianRig.head.forward * 0.16f;
                        _poopFaceGo.transform.rotation = _heianRig.head.rotation;
                    }
                    else
                    {
                        Quaternion rot = Quaternion.Euler(0f, e.bossSukunaYaw * Mathf.Rad2Deg, 0f);
                        _poopFaceGo.transform.position = new Vector3(e.bossSukunaX, e.bossSukunaY + 1.62f, e.bossSukunaZ) + rot * new Vector3(0f, 0f, 0.14f);
                        _poopFaceGo.transform.rotation = rot;
                    }
                }
            }

            // White spider-web wrap overlay on Boss Sukuna
            if (_webWrapGo != null)
            {
                bool showWeb = !showPhoneRoom && e.marvelSukunaWebT > 0f && !e.bossSukunaSludgeForm;
                _webWrapGo.SetActive(showWeb);
                if (showWeb)
                {
                    _webWrapGo.transform.position = new Vector3(e.bossSukunaX, e.bossSukunaY, e.bossSukunaZ);
                    _webWrapGo.transform.Rotate(0f, 24f * dt, 0f);
                }
            }

            // Summons: Dog Guard & Bald Military Narrator
            if (_dogGuardRig != null)
            {
                _dogGuardRig.root.SetActive(!showPhoneRoom && e.dogGuardAlive);
                if (e.dogGuardAlive)
                {
                    _dogGuardRig.root.transform.position = new Vector3(e.dogGuardX, 0f, e.dogGuardZ);
                    _dogGuardRig.root.transform.rotation = Quaternion.Euler(0f, e.dogGuardYaw * Mathf.Rad2Deg, 0f);
                    float w = Mathf.Sin(e.realT * 14f) * 28f;
                    _dogGuardRig.legL.localEulerAngles = new Vector3(w, 0f, 0f);
                    _dogGuardRig.legR.localEulerAngles = new Vector3(-w, 0f, 0f);
                    _dogGuardRig.armR.localEulerAngles = new Vector3(-80f, 0f, 0f);
                }
            }
            if (_narratorRig != null)
            {
                _narratorRig.root.SetActive(!showPhoneRoom && e.narratorAlive);
                if (e.narratorAlive)
                {
                    _narratorRig.root.transform.position = new Vector3(e.narratorX, 0f, e.narratorZ);
                    _narratorRig.root.transform.rotation = Quaternion.Euler(0f, e.narratorYaw * Mathf.Rad2Deg, 0f);
                    float w = Mathf.Sin(e.realT * 14f + 1.5f) * 28f;
                    _narratorRig.legL.localEulerAngles = new Vector3(w, 0f, 0f);
                    _narratorRig.legR.localEulerAngles = new Vector3(-w, 0f, 0f);
                    _narratorRig.armR.localEulerAngles = new Vector3(-86f, 0f, 0f);
                }
            }

            // Summon: [F] MJ! Spider-Man ally
            if (_mjSpideyRig != null)
            {
                _mjSpideyRig.root.SetActive(!showPhoneRoom && e.mjSpideyAlive);
                if (e.mjSpideyAlive)
                {
                    _mjSpideyRig.root.transform.position = new Vector3(e.mjSpideyX, 0f, e.mjSpideyZ);
                    _mjSpideyRig.root.transform.rotation = Quaternion.Euler(0f, e.mjSpideyYaw * Mathf.Rad2Deg, 0f);
                    float w = Mathf.Sin(e.realT * 18f) * 32f;
                    _mjSpideyRig.legL.localEulerAngles = new Vector3(w, 0f, 0f);
                    _mjSpideyRig.legR.localEulerAngles = new Vector3(-w, 0f, 0f);
                    _mjSpideyRig.armR.localEulerAngles = new Vector3(e.mjSpideyAnimT > 0f ? -115f : -45f, 0f, 0f);
                }
            }

            // Ant-Man popping out on Boss Sukuna after 5s root!
            if (_antManRig != null)
            {
                bool showAnt = !showPhoneRoom && e.marvelAntManAppearT > 0f && !e.bossSukunaSludgeForm;
                _antManRig.root.SetActive(showAnt);
                if (showAnt)
                {
                    float u = 1f - Mathf.Clamp01(e.marvelAntManAppearT / ShinjukuEngine.ANTMAN_APPEAR_VISUAL_DUR);
                    float sc = u < 0.25f ? Mathf.Lerp(0.15f, 0.95f, u / 0.25f) : (u > 0.72f ? Mathf.Lerp(0.95f, 0.05f, (u - 0.72f) / 0.28f) : 0.95f);
                    _antManRig.root.transform.position = new Vector3(e.bossSukunaX + 0.55f, e.bossSukunaY + 1.55f + u * 0.85f, e.bossSukunaZ + 0.35f);
                    _antManRig.root.transform.rotation = Quaternion.Euler(0f, e.bossSukunaYaw * Mathf.Rad2Deg, 0f);
                    _antManRig.root.transform.localScale = Vector3.one * sc;
                }
            }

            // White-sock raccoons charging toward Boss Sukuna!
            for (int rc = 0; rc < _raccoonPool.Length; rc++)
            {
                GameObject rGo = _raccoonPool[rc];
                if (rGo == null) continue;
                bool active = !showPhoneRoom && rc < e.marvelRaccoons.Count;
                rGo.SetActive(active);
                if (active)
                {
                    MarvelRaccoon m = e.marvelRaccoons[rc];
                    float hop = Mathf.Abs(Mathf.Sin(e.realT * 22f + rc * 1.1f)) * 0.35f;
                    rGo.transform.position = new Vector3(m.x, hop, m.z);
                    rGo.transform.rotation = Quaternion.Euler(0f, m.yaw * Mathf.Rad2Deg, 0f);
                }
            }

            // Flying white spider web shots
            HashSet<int> aliveWebs = new HashSet<int>();
            for (int i = 0; i < e.marvelWebShots.Count; i++)
            {
                MarvelWebShot ws = e.marvelWebShots[i];
                aliveWebs.Add(ws.id);
                if (!_webShotViews.TryGetValue(ws.id, out GameObject wGo) || wGo == null)
                {
                    wGo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    Destroy(wGo.GetComponent<Collider>());
                    wGo.transform.SetParent(_root.transform, false);
                    wGo.transform.localScale = new Vector3(0.45f, 0.45f, 1.35f);
                    wGo.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.Unlit(0xfafcff, 2.8f);
                    wGo.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    _webShotViews[ws.id] = wGo;
                }
                wGo.transform.position = new Vector3(ws.x, ws.y, ws.z);
                wGo.transform.rotation = Quaternion.Euler(0f, Mathf.Atan2(ws.vx, ws.vz) * Mathf.Rad2Deg, 0f);
            }
            CleanupViews(_webShotViews, aliveWebs);

            // Boss Mahoraga & Agito
            if (_mahoRig != null)
            {
                _mahoRig.root.SetActive(!showPhoneRoom && e.bossMahoAlive);
                if (e.bossMahoAlive)
                {
                    _mahoRig.root.transform.position = new Vector3(e.bossMahoX, 0f, e.bossMahoZ);
                    _mahoRig.root.transform.rotation = Quaternion.Euler(0f, e.bossMahoYaw * Mathf.Rad2Deg, 0f);
                }
            }
            if (_agitoRig != null)
            {
                _agitoRig.root.SetActive(!showPhoneRoom && e.bossAgitoAlive);
                if (e.bossAgitoAlive)
                {
                    _agitoRig.root.transform.position = new Vector3(e.bossAgitoX, 0.45f, e.bossAgitoZ);
                    _agitoRig.root.transform.rotation = Quaternion.Euler(0f, e.bossAgitoYaw * Mathf.Rad2Deg, 0f);
                }
            }

            // Boss Sukuna flying slashes / Fuga / World Slash
            HashSet<int> aliveSl = new HashSet<int>();
            for (int i = 0; i < e.slashes.Count; i++)
            {
                ShinjukuSlash sl = e.slashes[i]; aliveSl.Add(sl.id);
                if (!_slashViews.TryGetValue(sl.id, out GameObject go))
                {
                    if (_slashPool.Count > 0) { go = _slashPool.Pop(); if (go != null) go.SetActive(true); }
                    if (go == null)
                    {
                        go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        Destroy(go.GetComponent<Collider>());
                        go.transform.SetParent(_root.transform, false);
                    }
                    if (sl.type == "boss_fuga")
                    {
                        go.transform.localScale = new Vector3(0.95f, 0.95f, 4.4f);
                        go.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.Unlit(0xff8818, 3.6f);
                    }
                    else if (sl.type == "boss_world_slash")
                    {
                        go.transform.localScale = new Vector3(4.2f, 0.24f, 0.72f);
                        go.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.Unlit(0xffffff, 3.8f);
                    }
                    else
                    {
                        go.transform.localScale = new Vector3(2.24f, 0.14f, 0.52f);
                        go.GetComponent<Renderer>().sharedMaterial = ProceduralMaterials.Unlit(0xff4252, 2.8f);
                    }
                    go.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    _slashViews[sl.id] = go;
                }
                go.transform.position = new Vector3(sl.x, sl.y, sl.z);
                go.transform.eulerAngles = new Vector3(0f, sl.yaw * Mathf.Rad2Deg, 0f);
            }
            RecycleViews(_slashViews, aliveSl, _slashPool, MAX_SLASH_POOL);
        }

        private void UpdateCamera(float dt)
        {
            if (_cam == null || _engine == null) return;
            ShinjukuEngine e = _engine;
            Vector3 shakeOff = e.shake > 0f
                ? new Vector3(UnityEngine.Random.Range(-e.shake, e.shake), UnityEngine.Random.Range(-e.shake, e.shake), 0f) * 0.25f
                : Vector3.zero;

            if (e.phase == ShinjukuPhase.IntroOrbit)
            {
                _cam.fieldOfView = 52f;
                float r = 13.5f;
                Vector3 pos = new Vector3(Mathf.Sin(e.orbitAngle) * r, 4.6f, Mathf.Cos(e.orbitAngle) * r);
                _cam.transform.position = pos;
                _cam.transform.LookAt(new Vector3(0f, 1.5f, 0f));
                return;
            }
            if (e.phase == ShinjukuPhase.OpeningCharge || e.phase == ShinjukuPhase.OpeningDodge || e.phase == ShinjukuPhase.RuinTransition)
            {
                _cam.fieldOfView = 56f;
                _cam.transform.position = new Vector3(e.sukunaX * 0.5f, 3.6f, 8.8f) + shakeOff;
                _cam.transform.LookAt(new Vector3(0f, 2.0f, -34f));
                return;
            }
            if (e.phase == ShinjukuPhase.GojoLanding)
            {
                _cam.fieldOfView = 50f;
                Vector3 pos = new Vector3(e.sukunaX + 3.2f, 2.8f, e.sukunaZ + 6.8f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, pos, Mathf.Clamp01(dt * 6f));
                Vector3 look = Vector3.Lerp(new Vector3(0f, 1.5f, e.sukunaZ), new Vector3(e.gojoX, e.gojoY + 1.3f, e.gojoZ), 0.72f);
                _cam.transform.LookAt(look);
                return;
            }
            if (e.phase == ShinjukuPhase.WorldSlash)
            {
                _cam.fieldOfView = 48f;
                Vector3 side = new Vector3(e.sukunaX + 12f, 4.2f, (e.sukunaZ + e.gojoZ) * 0.5f + 8f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, side, Mathf.Clamp01(dt * 4f));
                _cam.transform.LookAt(new Vector3(e.gojoX, 1.4f, e.gojoZ));
                return;
            }

            if (e.phase == ShinjukuPhase.KashimoIntro)
            {
                if (!e.kashimoLanded)
                {
                    // High aerial bird's-eye camera looking steeply downward past diving Kashimo
                    // onto the ruined Shinjuku city, Sukuna, and Gojo's bisected corpse below!
                    _cam.fieldOfView = 58f;
                    Vector3 aerialPos = new Vector3(e.kashimoX + 6.2f, e.kashimoY + 9.2f, e.kashimoZ - 5.0f) + shakeOff;
                    Vector3 aerialLook = new Vector3(e.kashimoX * 0.55f, Mathf.Max(0f, e.kashimoY - 9.5f), e.kashimoZ * 0.55f + 5.0f);
                    _cam.transform.position = Vector3.Lerp(_cam.transform.position, aerialPos, Mathf.Clamp01(dt * 8f));
                    _cam.transform.LookAt(aerialLook);
                }
                else
                {
                    // Ground confrontation sweep framing Kashimo & Sukuna
                    _cam.fieldOfView = 52f;
                    Vector3 gPos = new Vector3(e.kashimoX + 7.5f, 3.4f, e.kashimoZ + 8.5f) + shakeOff;
                    _cam.transform.position = Vector3.Lerp(_cam.transform.position, gPos, Mathf.Clamp01(dt * 5f));
                    _cam.transform.LookAt(new Vector3(e.kashimoX, 1.5f, e.kashimoZ));
                }
                return;
            }

            if (e.phase == ShinjukuPhase.HeianTransform)
            {
                _cam.fieldOfView = 46f;
                float a = e.phaseT * 0.9f;
                Vector3 hPos = new Vector3(e.sukunaX + Mathf.Sin(a) * 5.8f, 2.4f, e.sukunaZ + Mathf.Cos(a) * 5.8f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, hPos, Mathf.Clamp01(dt * 6f));
                _cam.transform.LookAt(new Vector3(e.sukunaX, 1.6f, e.sukunaZ));
                return;
            }
            if (e.phase == ShinjukuPhase.KashimoWaffleFinisher)
            {
                _cam.fieldOfView = 56f;
                Vector3 mid = new Vector3((e.sukunaX + e.kashimoX) * 0.5f, 3.2f, (e.sukunaZ + e.kashimoZ) * 0.5f);
                Vector3 wPos = mid + new Vector3(14f, 6.2f, 12f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, wPos, Mathf.Clamp01(dt * 5f));
                _cam.transform.LookAt(new Vector3(e.kashimoX, 1.8f, e.kashimoZ));
                return;
            }

            if (e.phase == ShinjukuPhase.YujiHigurumaIntro)
            {
                _cam.fieldOfView = 52f;
                Vector3 ip = new Vector3(e.sukunaX + 10.5f, 6.2f, e.sukunaZ + 6.5f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, ip, Mathf.Clamp01(dt * 5f));
                _cam.transform.LookAt(new Vector3(0f, Mathf.Max(1.6f, e.yujiY * 0.45f), -6f));
                return;
            }
            if (e.phase == ShinjukuPhase.DeadlySentencing)
            {
                _cam.fieldOfView = 56f;
                Vector3 cp = new Vector3(0f, 4.4f, 5.2f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, cp, Mathf.Clamp01(dt * 4f));
                _cam.transform.LookAt(new Vector3(0f, 3.8f, -13.5f));
                return;
            }
            if (e.phase == ShinjukuPhase.HigurumaPassSword)
            {
                _cam.fieldOfView = 46f;
                Vector3 pp = new Vector3(e.sukunaX + 2.8f, 2.2f, e.sukunaZ + 4.4f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, pp, Mathf.Clamp01(dt * 6f));
                _cam.transform.LookAt(new Vector3(e.sukunaX, 1.35f, e.sukunaZ));
                return;
            }

            if (e.phase == ShinjukuPhase.YutaYujiIntro)
            {
                _cam.fieldOfView = 54f;
                Vector3 ip = new Vector3(e.sukunaX + 11.2f, 6.8f, e.sukunaZ + 7.2f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, ip, Mathf.Clamp01(dt * 5f));
                _cam.transform.LookAt(new Vector3(2.2f, Mathf.Max(1.8f, e.yutaY * 0.42f), -7f));
                return;
            }
            if (e.phase == ShinjukuPhase.YutaWorldSlashFinisher)
            {
                _cam.fieldOfView = 52f;
                Vector3 mid = new Vector3((e.sukunaX + e.yutaX) * 0.5f, 2.6f, (e.sukunaZ + e.yutaZ) * 0.5f);
                Vector3 wp = mid + new Vector3(13f, 5.2f, 10f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, wp, Mathf.Clamp01(dt * 5f));
                _cam.transform.LookAt(new Vector3(e.yutaX, 1.8f, e.yutaZ));
                return;
            }

            if (e.phase == ShinjukuPhase.MakiAmbush)
            {
                _cam.fieldOfView = 54f;
                Vector3 mp = new Vector3(e.sukunaX + 7.5f, 3.4f, e.sukunaZ + 12.2f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, mp, Mathf.Clamp01(dt * 7f));
                _cam.transform.LookAt(new Vector3(0f, 1.4f, (e.sukunaZ + e.makiZ) * 0.5f));
                return;
            }
            if (e.phase == ShinjukuPhase.MakiBlackFlashFinisher)
            {
                _cam.fieldOfView = 50f;
                Vector3 bp = new Vector3((e.sukunaX + e.makiX) * 0.5f + 9.5f, 3.6f, (e.sukunaZ + e.makiZ) * 0.5f + 7.5f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, bp, Mathf.Clamp01(dt * 5f));
                _cam.transform.LookAt(new Vector3(e.makiX, 1.5f, e.makiZ));
                return;
            }
            if (e.phase == ShinjukuPhase.KusakabeIntro)
            {
                _cam.fieldOfView = 52f;
                Vector3 kp = new Vector3(e.kusaX + 10.2f, 5.2f, e.kusaZ + 10.8f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, kp, Mathf.Clamp01(dt * 5f));
                _cam.transform.LookAt(new Vector3(e.kusaX, 1.2f, e.kusaZ));
                return;
            }
            if (e.phase == ShinjukuPhase.KusakabeXSlashFinisher)
            {
                _cam.fieldOfView = 50f;
                Vector3 xp = new Vector3(e.kusaX + 8.5f, 3.8f, e.kusaZ + 11.2f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, xp, Mathf.Clamp01(dt * 5f));
                _cam.transform.LookAt(new Vector3(e.kusaX, 1.5f, e.kusaZ));
                return;
            }
            if (e.phase == ShinjukuPhase.MiguelLarueIntro)
            {
                _cam.fieldOfView = 54f;
                Vector3 mp = new Vector3(9.5f, 4.6f, 8.5f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, mp, Mathf.Clamp01(dt * 5f));
                _cam.transform.LookAt(new Vector3(0.5f, 1.4f, -10.5f));
                return;
            }
            if (e.phase == ShinjukuPhase.YujiReturnBlackFlash)
            {
                _cam.fieldOfView = 50f;
                Vector3 yp = new Vector3(e.sukunaX + 7.5f, 3.2f, e.sukunaZ + 6.5f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, yp, Mathf.Clamp01(dt * 6f));
                _cam.transform.LookAt(new Vector3(e.sukunaX, 1.4f, e.sukunaZ - 0.8f));
                return;
            }
            if (e.phase == ShinjukuPhase.FugaFurnaceClimax)
            {
                _cam.fieldOfView = 62f;
                float a = e.fugaClimaxT * 0.25f;
                Vector3 fp = new Vector3(Mathf.Sin(a) * 26f, 10.5f, Mathf.Cos(a) * 24f - 4f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, fp, Mathf.Clamp01(dt * 4f));
                _cam.transform.LookAt(new Vector3(0f, e.fugaClimaxStage >= 1 ? 6.5f : 2.5f, -6f));
                return;
            }
            if (e.phase == ShinjukuPhase.TodoYujiIntro)
            {
                _cam.fieldOfView = 52f;
                Vector3 tp = new Vector3(e.todoX + 6.2f, 2.8f, e.todoZ + 8.8f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, tp, Mathf.Clamp01(dt * 5f));
                _cam.transform.LookAt(new Vector3((e.todoX + e.yujiX) * 0.5f, 1.5f, e.todoZ));
                return;
            }
            if (e.phase == ShinjukuPhase.YujoTeaserOutro)
            {
                _cam.fieldOfView = 46f;
                float zOff = Mathf.Lerp(13.5f, 5.2f, Mathf.Clamp01(e.yujoOutroT / 5.5f));
                Vector3 yp = new Vector3(0.8f, 2.2f, e.yujoZ + zOff) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, yp, Mathf.Clamp01(dt * 4f));
                _cam.transform.LookAt(new Vector3(e.yujoX, 1.65f, e.yujoZ));
                return;
            }

            if (e.phase == ShinjukuPhase.YujoPurpleClimax)
            {
                _cam.fieldOfView = 50f;
                Vector3 side = new Vector3(e.yujoX + 8.5f, 3.2f, (e.yujoZ + e.sukunaZ) * 0.5f + 4.5f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, side, Mathf.Clamp01(dt * 4.5f));
                _cam.transform.LookAt(new Vector3(e.yujoX, 1.8f, e.yujoZ));
                return;
            }
            if (e.phase == ShinjukuPhase.YujoCollapseOutro)
            {
                _cam.fieldOfView = 48f;
                Vector3 cp = new Vector3(e.yujoX + 4.8f, 2.6f, e.yujoZ + 5.8f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, cp, Mathf.Clamp01(dt * 3.5f));
                _cam.transform.LookAt(new Vector3(e.yujoX, 0.5f, e.yujoZ + 0.5f));
                return;
            }
            if (e.phase == ShinjukuPhase.AngelIntro)
            {
                _cam.fieldOfView = 56f;
                Vector3 ap = new Vector3(6.8f, 5.2f, 9.5f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, ap, Mathf.Clamp01(dt * 4f));
                _cam.transform.LookAt(new Vector3(e.angelX, e.angelY - 0.6f, e.angelZ));
                return;
            }
            if (e.phase == ShinjukuPhase.AngelClimbFinisher)
            {
                _cam.fieldOfView = 54f;
                Vector3 fp = new Vector3(e.sukunaX + 7.5f, 3.8f, e.sukunaZ + 7.2f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, fp, Mathf.Clamp01(dt * 6f));
                _cam.transform.LookAt(new Vector3(e.angelX, Mathf.Max(1.4f, e.angelY * 0.5f), e.angelZ));
                return;
            }
            if (e.phase == ShinjukuPhase.YujiDomainIntro)
            {
                _cam.fieldOfView = 52f;
                float a = e.phaseT * 0.28f;
                Vector3 dp = new Vector3(Mathf.Sin(a) * 14.5f, 4.2f, Mathf.Cos(a) * 14.5f);
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, dp, Mathf.Clamp01(dt * 3.2f));
                _cam.transform.LookAt(new Vector3(0f, 1.5f, -3.5f));
                return;
            }
            if (e.phase == ShinjukuPhase.NobaraResonanceCutscene)
            {
                if (e.r12ResonanceStage == 1)
                {
                    // Instant cinematic 3D cut to the isolated Jujutsu High dark ritual chamber!
                    _cam.fieldOfView = 40f;
                    _cam.transform.position = new Vector3(140.25f, 1.56f, 3.25f) + shakeOff * 0.25f;
                    _cam.transform.LookAt(new Vector3(140f, 1.32f, 0.35f));
                }
                else
                {
                    _cam.fieldOfView = 48f;
                    Vector3 np = new Vector3(e.sukunaX + 4.8f, 2.3f, e.sukunaZ + 5.8f) + shakeOff;
                    _cam.transform.position = np;
                    _cam.transform.LookAt(new Vector3(e.sukunaX, 1.5f, e.sukunaZ));
                }
                return;
            }
            if (e.phase == ShinjukuPhase.CanonEndingOutro)
            {
                _cam.fieldOfView = 46f;
                Vector3 ep = new Vector3(e.sukunaX + 3.8f, 2.0f, e.sukunaZ + 4.4f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, ep, Mathf.Clamp01(dt * 3.5f));
                _cam.transform.LookAt(new Vector3(e.sukunaX, 0.6f, e.sukunaZ));
                return;
            }
            if (e.phase == ShinjukuPhase.IfEndingOutro)
            {
                _cam.fieldOfView = 56f;
                Vector3 ip = new Vector3(e.sukunaX + 6.2f, 2.1f, e.sukunaZ + 7.2f) + shakeOff;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, ip, Mathf.Clamp01(dt * 4.0f));
                _cam.transform.LookAt(new Vector3(e.sukunaX, 1.8f, e.sukunaZ));
                return;
            }
            if (e.phase == ShinjukuPhase.MarvelPhoneCutscene)
            {
                if (e.marvelCutsceneStage == 0)
                {
                    _cam.fieldOfView = 44f;
                    _cam.transform.position = new Vector3(241.35f, 1.65f, 3.35f);
                    _cam.transform.LookAt(new Vector3(240f, 1.28f, 0.25f));
                }
                else if (e.marvelCutsceneStage == 1)
                {
                    // Looking toward -Z: screen-left is +X, screen-right is -X. Aim at 239.20 so Fat Spidey (240.0) stands cleanly on the left half!
                    _cam.fieldOfView = 42f;
                    _cam.transform.position = new Vector3(239.35f, 1.48f, 3.65f);
                    _cam.transform.LookAt(new Vector3(239.20f, 1.12f, 0.0f));
                }
                else
                {
                    _cam.fieldOfView = 56f;
                    _cam.transform.position = Vector3.Lerp(_cam.transform.position, new Vector3(e.spideyX + 4.8f, 3.2f, e.spideyZ + 8.5f), Mathf.Clamp01(dt * 4f));
                    _cam.transform.LookAt(new Vector3(e.bossSukunaX, 1.6f, e.bossSukunaZ));
                }
                return;
            }
            if (e.phase == ShinjukuPhase.MarvelFinisherOutro)
            {
                if (e.marvelFinisherStage == 0)
                {
                    _cam.fieldOfView = 48f;
                    _cam.transform.position = new Vector3(e.spideyX + 2.2f, 1.75f, e.spideyZ - 3.8f) + shakeOff * 0.4f;
                    _cam.transform.LookAt(new Vector3(e.spideyX, 1.25f, e.spideyZ));
                }
                else
                {
                    _cam.fieldOfView = 46f;
                    _cam.transform.position = new Vector3(e.bossSukunaX + 2.5f, 1.55f, e.bossSukunaZ + 3.2f) + shakeOff * 0.35f;
                    _cam.transform.LookAt(new Vector3(e.bossSukunaX, 0.55f, e.bossSukunaZ));
                }
                return;
            }
            if (e.phase == ShinjukuPhase.MarvelBattle)
            {
                float mDist = GameMath.Hypot(e.bossSukunaX - e.spideyX, e.bossSukunaZ - e.spideyZ);
                if (e.lockOn && mDist > 0.65f)
                {
                    float tYaw = Mathf.Atan2(-(e.bossSukunaX - e.spideyX), -(e.bossSukunaZ - e.spideyZ));
                    _camYaw += GameMath.AngleDiff(_camYaw, tYaw) * Mathf.Clamp01(dt * 8.5f);
                }
                if (_isFps)
                {
                    _cam.fieldOfView = 72f;
                    float cp = Mathf.Cos(_camPitch);
                    Vector3 fwd = new Vector3(-Mathf.Sin(_camYaw) * cp, Mathf.Sin(_camPitch), -Mathf.Cos(_camYaw) * cp);
                    _cam.transform.position = new Vector3(e.spideyX, 1.68f, e.spideyZ) + shakeOff;
                    _cam.transform.LookAt(_cam.transform.position + fwd * 12f);
                }
                else
                {
                    _cam.fieldOfView = e.marvelDomainActive ? 58f : 52f;
                    float dist = e.marvelDomainActive ? 12.2f : 10.6f;
                    Vector3 back = new Vector3(Mathf.Sin(_camYaw) * dist, (e.marvelDomainActive ? 5.6f : 4.8f) - _camPitch * 4.5f, Mathf.Cos(_camYaw) * dist);
                    Vector3 want = new Vector3(e.spideyX, 0f, e.spideyZ) + back;
                    _cam.transform.position = Vector3.Lerp(_cam.transform.position, want, Mathf.Clamp01(dt * 12f)) + shakeOff;
                    Vector3 lookAt = e.lockOn
                        ? Vector3.Lerp(new Vector3(e.spideyX, 1.45f, e.spideyZ), new Vector3(e.bossSukunaX, 1.55f, e.bossSukunaZ), 0.48f)
                        : new Vector3(e.spideyX, 1.6f, e.spideyZ);
                    _cam.transform.LookAt(lookAt);
                }
                return;
            }

            // Lock-on smooth yaw tracking during active duels (paused briefly during Maki zero-CE stealth!)
            float ex = e.ActiveEnemyX(), ez = e.ActiveEnemyZ();
            float gDist = GameMath.Hypot(ex - e.sukunaX, ez - e.sukunaZ);
            bool inDuel = e.phase == ShinjukuPhase.Battle || e.phase == ShinjukuPhase.KashimoBattle || e.phase == ShinjukuPhase.YujiHigurumaBattle || e.phase == ShinjukuPhase.YutaYujiBattle || (e.phase == ShinjukuPhase.MakiBattle && e.makiStealthT <= 0f) || e.phase == ShinjukuPhase.KusakabeBattle || e.phase == ShinjukuPhase.MiguelLarueBattle || e.phase == ShinjukuPhase.AwakenedYujiBattle || e.phase == ShinjukuPhase.TodoYujiBattle || e.phase == ShinjukuPhase.YujoBattle || e.phase == ShinjukuPhase.AngelBattle || e.phase == ShinjukuPhase.YujiDomainBattle || e.phase == ShinjukuPhase.FinaleLastStand;
            if (e.lockOn && inDuel && gDist > 0.65f)
            {
                float targetYaw = Mathf.Atan2(-(ex - e.sukunaX), -(ez - e.sukunaZ));
                float pullSpeed = (e.phase == ShinjukuPhase.MiguelLarueBattle && e.larueHeartPullT > 0f) ? 14.0f : 8.5f;
                _camYaw += GameMath.AngleDiff(_camYaw, targetYaw) * Mathf.Clamp01(dt * pullSpeed);
            }

            if (_isFps)
            {
                _cam.fieldOfView = 72f;
                float cp = Mathf.Cos(_camPitch);
                Vector3 fwd = new Vector3(-Mathf.Sin(_camYaw) * cp, Mathf.Sin(_camPitch), -Mathf.Cos(_camYaw) * cp);
                _cam.transform.position = new Vector3(e.sukunaX, 1.62f, e.sukunaZ) + shakeOff;
                _cam.transform.LookAt(_cam.transform.position + fwd * 12f);
            }
            else
            {
                _cam.fieldOfView = 52f;
                float dist = 10.5f;
                Vector3 back = new Vector3(Mathf.Sin(_camYaw) * dist, 4.8f - _camPitch * 4.5f, Mathf.Cos(_camYaw) * dist);
                Vector3 want = new Vector3(e.sukunaX, 0f, e.sukunaZ) + back;
                _cam.transform.position = Vector3.Lerp(_cam.transform.position, want, Mathf.Clamp01(dt * 12f)) + shakeOff;
                Vector3 lookAt = e.lockOn
                    ? Vector3.Lerp(new Vector3(e.sukunaX, 1.4f, e.sukunaZ), new Vector3(ex, 1.4f, ez), 0.42f)
                    : new Vector3(e.sukunaX, 1.6f, e.sukunaZ);
                _cam.transform.LookAt(lookAt);
            }
        }

        private void SpawnLightningBolt(Vector3 a, Vector3 b, int hex)
        {
            FxBolt bolt = null;
            while (_boltPool.Count > 0)
            {
                FxBolt candidate = _boltPool.Pop();
                if (candidate != null && candidate.go != null && candidate.lr != null) { bolt = candidate; break; }
            }
            if (bolt == null)
            {
                GameObject go = new GameObject("AgitoBolt");
                go.transform.SetParent(_root.transform, false);
                LineRenderer newLr = go.AddComponent<LineRenderer>();
                newLr.positionCount = 7;
                newLr.startWidth = 0.24f; newLr.endWidth = 0.14f;
                bolt = new FxBolt { go = go, lr = newLr };
            }
            else
            {
                bolt.go.SetActive(true);
            }
            LineRenderer lr = bolt.lr;
            int segs = 7;
            lr.positionCount = segs;
            lr.startWidth = 0.24f; lr.endWidth = 0.14f;
            lr.sharedMaterial = ProceduralMaterials.Unlit(hex, 3.2f);
            for (int i = 0; i < segs; i++)
            {
                float u = i / (float)(segs - 1);
                Vector3 p = Vector3.Lerp(a, b, u);
                if (i > 0 && i < segs - 1)
                    p += new Vector3(UnityEngine.Random.Range(-0.9f, 0.9f), UnityEngine.Random.Range(-0.5f, 0.8f), UnityEngine.Random.Range(-0.9f, 0.9f));
                lr.SetPosition(i, p);
            }
            bolt.t = 0f;
            bolt.dur = 0.22f;
            _tempBolts.Add(bolt);
        }

        private void TickTempBolts(float dt)
        {
            for (int i = _tempBolts.Count - 1; i >= 0; i--)
            {
                FxBolt b = _tempBolts[i];
                b.t += dt;
                if (b.t >= b.dur)
                {
                    if (b.go != null)
                    {
                        if (_boltPool.Count < MAX_BOLT_POOL) { b.go.SetActive(false); _boltPool.Push(b); }
                        else Destroy(b.go);
                    }
                    _tempBolts.RemoveAt(i);
                }
            }
        }

        private static void CleanupViews(Dictionary<int, GameObject> dict, HashSet<int> alive)
        {
            List<int> dead = null;
            foreach (var kv in dict)
            {
                if (!alive.Contains(kv.Key))
                {
                    if (dead == null) dead = new List<int>();
                    dead.Add(kv.Key);
                }
            }
            if (dead != null)
            {
                for (int i = 0; i < dead.Count; i++)
                {
                    if (dict[dead[i]] != null) Destroy(dict[dead[i]]);
                    dict.Remove(dead[i]);
                }
            }
        }

        private static void RecycleViews(Dictionary<int, GameObject> dict, HashSet<int> alive, Stack<GameObject> pool, int maxPool)
        {
            List<int> dead = null;
            foreach (var kv in dict)
            {
                if (!alive.Contains(kv.Key))
                {
                    if (dead == null) dead = new List<int>();
                    dead.Add(kv.Key);
                }
            }
            if (dead != null)
            {
                for (int i = 0; i < dead.Count; i++)
                {
                    GameObject go = dict[dead[i]];
                    if (go != null)
                    {
                        if (pool.Count < maxPool) { go.SetActive(false); pool.Push(go); }
                        else Destroy(go);
                    }
                    dict.Remove(dead[i]);
                }
            }
        }
    }
}
