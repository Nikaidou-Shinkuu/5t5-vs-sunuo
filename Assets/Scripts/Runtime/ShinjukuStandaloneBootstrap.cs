// Standalone bootstrap for 《咒术回战：新宿决战》 independent game build.
// Renders the new 16:9 key art Title Screen with spinning golden Mahoraga wheel,
// preserves 100% of the original Shinjuku battle / pause / defeat / victory UI,
// and provides standalone Settings (Quality / Display / Audio / Mouse Sensitivity).
using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if UNITY_POST_PROCESSING_STACK_V2
using UnityEngine.Rendering.PostProcessing;
#endif
using WarGod.Core;

namespace WarGod.Runtime
{
    public class ShinjukuStandaloneBootstrap : MonoBehaviour
    {
        private Camera _cam;
        private Light _dirLight, _fillLight;
        private AudioManager _audio;
        private VfxManager _vfx;
        private KeybindManager _keybinds;
        private ShinjukuRecordStore _records;
        private ShinjukuController _shinjuku;

        private Canvas _canvas;
        private Font _uiFont;
        private TMP_FontAsset _tmpFont;
        private GameObject _titlePanel, _settingsModal, _recordsModal, _keybindModal;
        private RectTransform _titleWheelRt;
        private Slider _slMaster, _slBgm, _slSfx, _slSens;
        private TextMeshProUGUI _sensLbl, _invXLbl, _invYLbl;
        private readonly Image[] _qBtns = new Image[4];
        private readonly Image[] _dBtns = new Image[3];
        private Image _badgeCanonImg, _badgeIfImg, _badgeMarvelImg;
        private TextMeshProUGUI _badgeCanonLbl, _badgeIfLbl, _badgeMarvelLbl, _titleRecSummaryLbl;
        private TextMeshProUGUI _recordsHeaderLbl, _recordsPathLbl;
        private readonly TextMeshProUGUI[] _recordRowLbls = new TextMeshProUGUI[ShinjukuRecordData.ROUND_COUNT];
        private TextMeshProUGUI _kbStatusLbl, _kbGamepadLbl;
        private readonly TextMeshProUGUI[] _kbBtnLbls = new TextMeshProUGUI[15];
        private readonly Image[] _kbBtnImgs = new Image[15];
        private int _rebindingIndex = -1;
        private string _qualityId = "high";
        private int _displayMode; // 0 = FullScreenWindow, 1 = ExclusiveFullScreen, 2 = Windowed 1280x720

        private string _captureTitlePath;
        private float _captureTimer = -1f;
        private bool _captureDone;

        private string _testBattleCapPath;
        private float _testBattleTimer = -1f;
        private bool _testBattleEntered, _testBattleCapDone;
        private string _testR3CapPath;
        private float _testR3Timer = -1f;
        private bool _testR3Entered, _testR3CapDone;
        private string _testR4CapPath;
        private float _testR4Timer = -1f;
        private bool _testR4Entered, _testR4CapDone;
        private string _testR5CapPath;
        private float _testR5Timer = -1f;
        private bool _testR5Entered, _testR5CapDone;
        private string _testR6CapPath;
        private float _testR6Timer = -1f;
        private bool _testR6Entered, _testR6CapDone;
        private string _testR7CapPath;
        private float _testR7Timer = -1f;
        private bool _testR7Entered, _testR7CapDone;
        private string _testR8CapPath;
        private float _testR8Timer = -1f;
        private bool _testR8Entered, _testR8CapDone;
        private string _testR9CapPath;
        private float _testR9Timer = -1f;
        private bool _testR9Entered, _testR9CapDone;
        private string _testR10CapPath;
        private float _testR10Timer = -1f;
        private bool _testR10Entered, _testR10CapDone;
        private string _testR11CapPath;
        private float _testR11Timer = -1f;
        private bool _testR11Entered, _testR11CapDone;
        private string _testR12CapPath;
        private float _testR12Timer = -1f;
        private bool _testR12Entered, _testR12CapDone;
        private string _testNobaraCapPath;
        private float _testNobaraTimer = -1f;
        private bool _testNobaraEntered, _testNobaraCapDone;
        private string _castShow0Path, _castShow1Path, _castShow2Path;
        private float _castShowTimer = -1f;
        private bool _castShowEntered, _castShowDone;
        private string _testMarvelPhonePath, _testMarvelBattlePath, _testMarvelUltPath, _testMarvelFinisherPath;
        private float _testMarvelTimer = -1f;
        private bool _testMarvelEntered, _testMarvelCapDone;

#if UNITY_POST_PROCESSING_STACK_V2
        public PostProcessResources postProcessResources;
        private PostProcessLayer _ppLayer;
        private PostProcessVolume _ppVol;
        private Bloom _bloom;
#endif

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoCreate()
        {
            if (FindObjectOfType<ShinjukuStandaloneBootstrap>() == null)
            {
                GameObject go = new GameObject("ShinjukuStandaloneBootstrap");
                go.AddComponent<ShinjukuStandaloneBootstrap>();
            }
        }

        private void Awake()
        {
            Application.targetFrameRate = 144;
            _qualityId = PlayerPrefs.GetString("jjk_quality", "high");
            _displayMode = Mathf.Clamp(PlayerPrefs.GetInt("jjk_display_mode", 0), 0, 2);

            bool cliFullscreenOverride = false;
            string[] cliArgs = Environment.GetCommandLineArgs();
            for (int i = 0; i < cliArgs.Length; i++)
            {
                if (string.Equals(cliArgs[i], "-screen-fullscreen", StringComparison.OrdinalIgnoreCase))
                    cliFullscreenOverride = true;
                else if (string.Equals(cliArgs[i], "-captureTitle", StringComparison.OrdinalIgnoreCase) && i + 1 < cliArgs.Length)
                {
                    _captureTitlePath = cliArgs[i + 1];
                    _captureTimer = 1.6f;
                }
                else if (string.Equals(cliArgs[i], "-testBattleCapture", StringComparison.OrdinalIgnoreCase) && i + 1 < cliArgs.Length)
                {
                    _testBattleCapPath = cliArgs[i + 1];
                }
                else if (string.Equals(cliArgs[i], "-testR3Capture", StringComparison.OrdinalIgnoreCase) && i + 1 < cliArgs.Length)
                {
                    _testR3CapPath = cliArgs[i + 1];
                }
                else if (string.Equals(cliArgs[i], "-testR4Capture", StringComparison.OrdinalIgnoreCase) && i + 1 < cliArgs.Length)
                {
                    _testR4CapPath = cliArgs[i + 1];
                }
                else if (string.Equals(cliArgs[i], "-testR5Capture", StringComparison.OrdinalIgnoreCase) && i + 1 < cliArgs.Length)
                {
                    _testR5CapPath = cliArgs[i + 1];
                }
                else if (string.Equals(cliArgs[i], "-testR6Capture", StringComparison.OrdinalIgnoreCase) && i + 1 < cliArgs.Length)
                {
                    _testR6CapPath = cliArgs[i + 1];
                }
                else if (string.Equals(cliArgs[i], "-testR7Capture", StringComparison.OrdinalIgnoreCase) && i + 1 < cliArgs.Length)
                {
                    _testR7CapPath = cliArgs[i + 1];
                }
                else if (string.Equals(cliArgs[i], "-testR8Capture", StringComparison.OrdinalIgnoreCase) && i + 1 < cliArgs.Length)
                {
                    _testR8CapPath = cliArgs[i + 1];
                }
                else if (string.Equals(cliArgs[i], "-testR9Capture", StringComparison.OrdinalIgnoreCase) && i + 1 < cliArgs.Length)
                {
                    _testR9CapPath = cliArgs[i + 1];
                }
                else if (string.Equals(cliArgs[i], "-testR10Capture", StringComparison.OrdinalIgnoreCase) && i + 1 < cliArgs.Length)
                {
                    _testR10CapPath = cliArgs[i + 1];
                }
                else if (string.Equals(cliArgs[i], "-testR11Capture", StringComparison.OrdinalIgnoreCase) && i + 1 < cliArgs.Length)
                {
                    _testR11CapPath = cliArgs[i + 1];
                }
                else if (string.Equals(cliArgs[i], "-testR12Capture", StringComparison.OrdinalIgnoreCase) && i + 1 < cliArgs.Length)
                {
                    _testR12CapPath = cliArgs[i + 1];
                }
                else if (string.Equals(cliArgs[i], "-testNobaraCutscene", StringComparison.OrdinalIgnoreCase) && i + 1 < cliArgs.Length)
                {
                    _testNobaraCapPath = cliArgs[i + 1];
                }
                else if (string.Equals(cliArgs[i], "-testCastShow0", StringComparison.OrdinalIgnoreCase) && i + 1 < cliArgs.Length)
                {
                    _castShow0Path = cliArgs[i + 1];
                }
                else if (string.Equals(cliArgs[i], "-testCastShow1", StringComparison.OrdinalIgnoreCase) && i + 1 < cliArgs.Length)
                {
                    _castShow1Path = cliArgs[i + 1];
                }
                else if (string.Equals(cliArgs[i], "-testCastShow2", StringComparison.OrdinalIgnoreCase) && i + 1 < cliArgs.Length)
                {
                    _castShow2Path = cliArgs[i + 1];
                }
                else if (string.Equals(cliArgs[i], "-testMarvelPhone", StringComparison.OrdinalIgnoreCase) && i + 1 < cliArgs.Length)
                {
                    _testMarvelPhonePath = cliArgs[i + 1];
                }
                else if (string.Equals(cliArgs[i], "-testMarvelBattle", StringComparison.OrdinalIgnoreCase) && i + 1 < cliArgs.Length)
                {
                    _testMarvelBattlePath = cliArgs[i + 1];
                }
                else if (string.Equals(cliArgs[i], "-testMarvelUlt", StringComparison.OrdinalIgnoreCase) && i + 1 < cliArgs.Length)
                {
                    _testMarvelUltPath = cliArgs[i + 1];
                }
                else if (string.Equals(cliArgs[i], "-testMarvelFinisher", StringComparison.OrdinalIgnoreCase) && i + 1 < cliArgs.Length)
                {
                    _testMarvelFinisherPath = cliArgs[i + 1];
                }
            }
            if (!cliFullscreenOverride) SetDisplayMode(_displayMode, false);
            else _displayMode = Screen.fullScreen ? (Screen.fullScreenMode == FullScreenMode.ExclusiveFullScreen ? 1 : 0) : 2;

            _cam = Camera.main;
            if (_cam == null)
            {
                GameObject cGo = new GameObject("Main Camera");
                cGo.tag = "MainCamera";
                _cam = cGo.AddComponent<Camera>();
                cGo.AddComponent<AudioListener>();
            }
            _cam.nearClipPlane = 0.25f;
            _cam.farClipPlane = 420f;
            _cam.allowHDR = true;
            _cam.clearFlags = CameraClearFlags.Skybox;

            Material skyMat = ProceduralMaterials.FromShader("Shaders/WarGodNightSky");
            if (skyMat != null) RenderSettings.skybox = skyMat;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;

            _dirLight = FindObjectOfType<Light>();
            if (_dirLight == null)
            {
                GameObject lGo = new GameObject("Directional Light");
                _dirLight = lGo.AddComponent<Light>();
                _dirLight.type = LightType.Directional;
            }
            _dirLight.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
            _dirLight.intensity = 1.85f;
            _dirLight.color = new Color(0.77f, 0.87f, 1.0f);

            GameObject flGo = new GameObject("NightBounceFillLight");
            _fillLight = flGo.AddComponent<Light>();
            _fillLight.type = LightType.Directional;
            _fillLight.shadows = LightShadows.None;
            _fillLight.color = new Color(0.56f, 0.66f, 0.86f);
            _fillLight.intensity = 0.78f;
            _fillLight.transform.rotation = Quaternion.Euler(32f, 145f, 0f);

            _vfx = new GameObject("VfxManager").AddComponent<VfxManager>();
            _vfx.Init();

            _audio = new GameObject("AudioManager").AddComponent<AudioManager>();
            _audio.Init();
            _audio.PlayMusic("title");

            _keybinds = new KeybindManager();
            _keybinds.Load();

            bool hasCliCap = !string.IsNullOrEmpty(_captureTitlePath) || !string.IsNullOrEmpty(_testBattleCapPath)
                || !string.IsNullOrEmpty(_testR3CapPath) || !string.IsNullOrEmpty(_testR4CapPath)
                || !string.IsNullOrEmpty(_testR5CapPath) || !string.IsNullOrEmpty(_testR6CapPath)
                || !string.IsNullOrEmpty(_testR7CapPath) || !string.IsNullOrEmpty(_testR8CapPath)
                || !string.IsNullOrEmpty(_testR9CapPath) || !string.IsNullOrEmpty(_testR10CapPath)
                || !string.IsNullOrEmpty(_testR11CapPath) || !string.IsNullOrEmpty(_testR12CapPath)
                || !string.IsNullOrEmpty(_testNobaraCapPath) || !string.IsNullOrEmpty(_castShow0Path)
                || !string.IsNullOrEmpty(_castShow1Path) || !string.IsNullOrEmpty(_castShow2Path)
                || !string.IsNullOrEmpty(_testMarvelPhonePath) || !string.IsNullOrEmpty(_testMarvelBattlePath)
                || !string.IsNullOrEmpty(_testMarvelUltPath) || !string.IsNullOrEmpty(_testMarvelFinisherPath);
            _records = new ShinjukuRecordStore(hasCliCap);

            SetupPostProcessing();
            SetupCanvas();
            BuildTitleScreen();
            BuildSettingsModal();
            BuildRecordsModal();
            BuildKeybindModal();
            RefreshRecordsVisuals();
            ApplyQuality(_qualityId);

            _shinjuku = gameObject.AddComponent<ShinjukuController>();
            _shinjuku.Init(_cam, _audio, _vfx, _keybinds, _canvas.transform, _uiFont, _dirLight, _fillLight, OnExitShinjukuToTitle, _records);
            _shinjuku.SetQualityTier(_qualityId);
            _shinjuku.SetTitleButtonVisible(false);
        }

        private void Update()
        {
            if (!_testBattleEntered && !string.IsNullOrEmpty(_testBattleCapPath) && _shinjuku != null)
            {
                _testBattleEntered = true;
                _testBattleTimer = 10.5f;
                OnEnterKashimoPreview();
            }
            if (!_testR3Entered && !string.IsNullOrEmpty(_testR3CapPath) && _shinjuku != null)
            {
                _testR3Entered = true;
                _testR3Timer = 8.4f;
                OnEnterYujiHigurumaPreview();
            }
            if (!_testR4Entered && !string.IsNullOrEmpty(_testR4CapPath) && _shinjuku != null)
            {
                _testR4Entered = true;
                _testR4Timer = 11.8f;
                OnEnterYutaYujiPreview();
            }
            if (!_testR5Entered && !string.IsNullOrEmpty(_testR5CapPath) && _shinjuku != null)
            {
                _testR5Entered = true;
                _testR5Timer = 7.0f;
                OnEnterMakiPreview();
            }
            if (!_testR6Entered && !string.IsNullOrEmpty(_testR6CapPath) && _shinjuku != null)
            {
                _testR6Entered = true;
                _testR6Timer = 7.0f;
                OnEnterKusakabePreview();
            }
            if (!_testR7Entered && !string.IsNullOrEmpty(_testR7CapPath) && _shinjuku != null)
            {
                _testR7Entered = true;
                _testR7Timer = 7.0f;
                OnEnterMiguelLaruePreview();
            }
            if (!_testR8Entered && !string.IsNullOrEmpty(_testR8CapPath) && _shinjuku != null)
            {
                _testR8Entered = true;
                _testR8Timer = 5.5f;
                OnEnterAwakenedYujiPreview();
            }
            if (!_testR9Entered && !string.IsNullOrEmpty(_testR9CapPath) && _shinjuku != null)
            {
                _testR9Entered = true;
                _testR9Timer = 6.5f;
                OnEnterTodoYujiPreview();
            }
            if (!_testR10Entered && !string.IsNullOrEmpty(_testR10CapPath) && _shinjuku != null)
            {
                _testR10Entered = true;
                _testR10Timer = 6.5f;
                OnEnterYujoPreview();
            }
            if (!_testR11Entered && !string.IsNullOrEmpty(_testR11CapPath) && _shinjuku != null)
            {
                _testR11Entered = true;
                _testR11Timer = 5.6f;
                OnEnterAngelPreview();
            }
            if (!_testR12Entered && !string.IsNullOrEmpty(_testR12CapPath) && _shinjuku != null)
            {
                _testR12Entered = true;
                _testR12Timer = 4.2f;
                OnEnterYujiDomainPreview();
            }
            if (!_testNobaraEntered && !string.IsNullOrEmpty(_testNobaraCapPath) && _shinjuku != null)
            {
                _testNobaraEntered = true;
                _testNobaraTimer = 0.5f;
                if (_settingsModal != null) _settingsModal.SetActive(false);
                if (_titlePanel != null) _titlePanel.SetActive(false);
                _shinjuku.EnterNobaraCutscenePreview();
            }
            if (!_castShowEntered && (!string.IsNullOrEmpty(_castShow0Path) || !string.IsNullOrEmpty(_castShow1Path) || !string.IsNullOrEmpty(_castShow2Path)) && _shinjuku != null)
            {
                _castShowEntered = true;
                _castShowTimer = 2.0f;
                if (_settingsModal != null) _settingsModal.SetActive(false);
                if (_titlePanel != null) _titlePanel.SetActive(false);
                int g = !string.IsNullOrEmpty(_castShow0Path) ? 0 : (!string.IsNullOrEmpty(_castShow1Path) ? 1 : 2);
                _shinjuku.EnterCastShowcase(g);
            }

            if (!_testMarvelEntered && _shinjuku != null && (!string.IsNullOrEmpty(_testMarvelPhonePath) || !string.IsNullOrEmpty(_testMarvelBattlePath) || !string.IsNullOrEmpty(_testMarvelUltPath) || !string.IsNullOrEmpty(_testMarvelFinisherPath)))
            {
                _testMarvelEntered = true;
                if (_settingsModal != null) _settingsModal.SetActive(false);
                if (_titlePanel != null) _titlePanel.SetActive(false);
                if (!string.IsNullOrEmpty(_testMarvelPhonePath))
                {
                    _testMarvelTimer = 2.2f;
                    _shinjuku.EnterMarvelPreview();
                }
                else if (!string.IsNullOrEmpty(_testMarvelBattlePath))
                {
                    _testMarvelTimer = 0.8f;
                    _shinjuku.EnterMarvelBattlePreview();
                }
                else if (!string.IsNullOrEmpty(_testMarvelUltPath))
                {
                    _testMarvelTimer = 0.9f;
                    _shinjuku.EnterMarvelUltPreview();
                }
                else
                {
                    _testMarvelTimer = 3.2f;
                    _shinjuku.EnterMarvelFinisherPreview();
                }
            }

            if (_shinjuku != null && _shinjuku.IsActive)
            {
                _shinjuku.Tick(Time.deltaTime);
            }
            else
            {
                if (_titlePanel != null && _titlePanel.activeSelf && _titleWheelRt != null)
                    _titleWheelRt.Rotate(0f, 0f, -22f * Time.unscaledDeltaTime);
                if (_shinjuku != null)
                    _shinjuku.SetTitleButtonVisible(false);

                if (_keybindModal != null && _keybindModal.activeSelf && _rebindingIndex >= 0)
                {
                    if (_keybinds.IsEscapeOrBackDown())
                    {
                        _rebindingIndex = -1;
                        RefreshKeybindVisuals("已取消改键。");
                    }
                    else
                    {
                        KeyCode captured;
                        if (_keybinds.TryCaptureRebindKey(out captured))
                        {
                            KeyAction act = KeybindManager.EditableActions[_rebindingIndex];
                            KeyAction? swapped = _keybinds.SetBinding(act, captured);
                            _rebindingIndex = -1;
                            string msg = swapped.HasValue
                                ? $"已将「{KeybindManager.GetActionLabel(act)}」设为 [{KeybindManager.FormatKey(captured, true)}]（并与「{KeybindManager.GetActionLabel(swapped.Value)}」互换）"
                                : $"已将「{KeybindManager.GetActionLabel(act)}」设为 [{KeybindManager.FormatKey(captured, true)}]";
                            RefreshKeybindVisuals(msg);
                            if (_shinjuku != null) _shinjuku.RefreshUiKeyLabels();
                        }
                    }
                }
                else if (_keybinds != null && _keybinds.IsEscapeOrBackDown())
                {
                    if (_keybindModal != null && _keybindModal.activeSelf) _keybindModal.SetActive(false);
                    else if (_recordsModal != null && _recordsModal.activeSelf) _recordsModal.SetActive(false);
                    else if (_settingsModal != null && _settingsModal.activeSelf) _settingsModal.SetActive(false);
                }
            }

            if (_captureTimer > 0f && !_captureDone && !string.IsNullOrEmpty(_captureTitlePath))
            {
                _captureTimer -= Time.unscaledDeltaTime;
                if (_captureTimer <= 0f)
                {
                    _captureDone = true;
                    ScreenCapture.CaptureScreenshot(_captureTitlePath);
                    Debug.Log("[ShinjukuStandalone] Captured title screenshot -> " + _captureTitlePath);
                }
            }
            if (_testBattleTimer > 0f && !_testBattleCapDone && !string.IsNullOrEmpty(_testBattleCapPath))
            {
                _testBattleTimer -= Time.unscaledDeltaTime;
                if (_testBattleTimer <= 0f)
                {
                    _testBattleCapDone = true;
                    ScreenCapture.CaptureScreenshot(_testBattleCapPath);
                    Debug.Log("[ShinjukuStandalone] Captured live battle screenshot -> " + _testBattleCapPath);
                }
            }
            if (_testR3Timer > 0f && !_testR3CapDone && !string.IsNullOrEmpty(_testR3CapPath))
            {
                _testR3Timer -= Time.unscaledDeltaTime;
                if (_testR3Timer <= 0f)
                {
                    _testR3CapDone = true;
                    ScreenCapture.CaptureScreenshot(_testR3CapPath);
                    Debug.Log("[ShinjukuStandalone] Captured live R3 screenshot -> " + _testR3CapPath);
                }
            }
            if (_testR4Timer > 0f && !_testR4CapDone && !string.IsNullOrEmpty(_testR4CapPath))
            {
                _testR4Timer -= Time.unscaledDeltaTime;
                if (_testR4Timer <= 0f)
                {
                    _testR4CapDone = true;
                    ScreenCapture.CaptureScreenshot(_testR4CapPath);
                    Debug.Log("[ShinjukuStandalone] Captured live R4 screenshot -> " + _testR4CapPath);
                }
            }
            if (_testR5Timer > 0f && !_testR5CapDone && !string.IsNullOrEmpty(_testR5CapPath))
            {
                _testR5Timer -= Time.unscaledDeltaTime;
                if (_testR5Timer <= 0f)
                {
                    _testR5CapDone = true;
                    ScreenCapture.CaptureScreenshot(_testR5CapPath);
                    Debug.Log("[ShinjukuStandalone] Captured live R5 screenshot -> " + _testR5CapPath);
                }
            }
            if (_testR6Timer > 0f && !_testR6CapDone && !string.IsNullOrEmpty(_testR6CapPath))
            {
                _testR6Timer -= Time.unscaledDeltaTime;
                if (_testR6Timer <= 0f)
                {
                    _testR6CapDone = true;
                    ScreenCapture.CaptureScreenshot(_testR6CapPath);
                    Debug.Log("[ShinjukuStandalone] Captured live R6 screenshot -> " + _testR6CapPath);
                }
            }
            if (_testR7Timer > 0f && !_testR7CapDone && !string.IsNullOrEmpty(_testR7CapPath))
            {
                _testR7Timer -= Time.unscaledDeltaTime;
                if (_testR7Timer <= 0f)
                {
                    _testR7CapDone = true;
                    ScreenCapture.CaptureScreenshot(_testR7CapPath);
                    Debug.Log("[ShinjukuStandalone] Captured live R7 screenshot -> " + _testR7CapPath);
                }
            }
            if (_testR8Timer > 0f && !_testR8CapDone && !string.IsNullOrEmpty(_testR8CapPath))
            {
                _testR8Timer -= Time.unscaledDeltaTime;
                if (_testR8Timer <= 0f)
                {
                    _testR8CapDone = true;
                    ScreenCapture.CaptureScreenshot(_testR8CapPath);
                    Debug.Log("[ShinjukuStandalone] Captured live R8 screenshot -> " + _testR8CapPath);
                }
            }
            if (_testR9Timer > 0f && !_testR9CapDone && !string.IsNullOrEmpty(_testR9CapPath))
            {
                _testR9Timer -= Time.unscaledDeltaTime;
                if (_testR9Timer <= 0f)
                {
                    _testR9CapDone = true;
                    ScreenCapture.CaptureScreenshot(_testR9CapPath);
                    Debug.Log("[ShinjukuStandalone] Captured live R9 screenshot -> " + _testR9CapPath);
                }
            }
            if (_testR10Timer > 0f && !_testR10CapDone && !string.IsNullOrEmpty(_testR10CapPath))
            {
                _testR10Timer -= Time.unscaledDeltaTime;
                if (_testR10Timer <= 0f)
                {
                    _testR10CapDone = true;
                    ScreenCapture.CaptureScreenshot(_testR10CapPath);
                    Debug.Log("[ShinjukuStandalone] Captured live R10 screenshot -> " + _testR10CapPath);
                }
            }
            if (_testR11Timer > 0f && !_testR11CapDone && !string.IsNullOrEmpty(_testR11CapPath))
            {
                _testR11Timer -= Time.unscaledDeltaTime;
                if (_testR11Timer <= 0f)
                {
                    _testR11CapDone = true;
                    ScreenCapture.CaptureScreenshot(_testR11CapPath);
                    Debug.Log("[ShinjukuStandalone] Captured live R11 screenshot -> " + _testR11CapPath);
                }
            }
            if (_testR12Timer > 0f && !_testR12CapDone && !string.IsNullOrEmpty(_testR12CapPath))
            {
                _testR12Timer -= Time.unscaledDeltaTime;
                if (_testR12Timer <= 0f)
                {
                    _testR12CapDone = true;
                    ScreenCapture.CaptureScreenshot(_testR12CapPath);
                    Debug.Log("[ShinjukuStandalone] Captured live R12 screenshot -> " + _testR12CapPath);
                }
            }
            if (_testNobaraTimer > 0f && !_testNobaraCapDone && !string.IsNullOrEmpty(_testNobaraCapPath))
            {
                _testNobaraTimer -= Time.unscaledDeltaTime;
                if (_testNobaraTimer <= 0f)
                {
                    _testNobaraCapDone = true;
                    ScreenCapture.CaptureScreenshot(_testNobaraCapPath);
                    Debug.Log("[ShinjukuStandalone] Captured live Nobara cutscene -> " + _testNobaraCapPath);
                }
            }
            if (_castShowTimer > 0f && !_castShowDone)
            {
                _castShowTimer -= Time.unscaledDeltaTime;
                if (_castShowTimer <= 0f)
                {
                    _castShowDone = true;
                    string p = !string.IsNullOrEmpty(_castShow0Path) ? _castShow0Path : (!string.IsNullOrEmpty(_castShow1Path) ? _castShow1Path : _castShow2Path);
                    ScreenCapture.CaptureScreenshot(p);
                    Debug.Log("[ShinjukuStandalone] Captured cast showcase -> " + p);
                }
            }
            if (_testMarvelTimer > 0f && !_testMarvelCapDone)
            {
                _testMarvelTimer -= Mathf.Min(Time.unscaledDeltaTime, 0.05f);
                if (_testMarvelTimer <= 0f)
                {
                    _testMarvelCapDone = true;
                    string p = !string.IsNullOrEmpty(_testMarvelPhonePath) ? _testMarvelPhonePath
                        : (!string.IsNullOrEmpty(_testMarvelBattlePath) ? _testMarvelBattlePath
                        : (!string.IsNullOrEmpty(_testMarvelUltPath) ? _testMarvelUltPath : _testMarvelFinisherPath));
                    ScreenCapture.CaptureScreenshot(p);
                    Debug.Log("[ShinjukuStandalone] Captured Marvel screenshot -> " + p);
                }
            }
        }

        private void HideTitleModals()
        {
            _rebindingIndex = -1;
            if (_settingsModal != null) _settingsModal.SetActive(false);
            if (_recordsModal != null) _recordsModal.SetActive(false);
            if (_keybindModal != null) _keybindModal.SetActive(false);
            if (_titlePanel != null) _titlePanel.SetActive(false);
        }

        private void OnEnterBattle() { HideTitleModals(); _shinjuku.Enter(); }
        private void OnEnterKashimoPreview() { HideTitleModals(); _shinjuku.EnterKashimoPreview(); }
        private void OnEnterYujiHigurumaPreview() { HideTitleModals(); _shinjuku.EnterYujiHigurumaPreview(); }
        private void OnEnterYutaYujiPreview() { HideTitleModals(); _shinjuku.EnterYutaYujiPreview(); }
        private void OnEnterMakiPreview() { HideTitleModals(); _shinjuku.EnterMakiPreview(); }
        private void OnEnterKusakabePreview() { HideTitleModals(); _shinjuku.EnterKusakabePreview(); }
        private void OnEnterMiguelLaruePreview() { HideTitleModals(); _shinjuku.EnterMiguelLaruePreview(); }
        private void OnEnterAwakenedYujiPreview() { HideTitleModals(); _shinjuku.EnterAwakenedYujiPreview(); }
        private void OnEnterTodoYujiPreview() { HideTitleModals(); _shinjuku.EnterTodoYujiPreview(); }
        private void OnEnterYujoPreview() { HideTitleModals(); _shinjuku.EnterYujoPreview(); }
        private void OnEnterAngelPreview() { HideTitleModals(); _shinjuku.EnterAngelPreview(); }
        private void OnEnterYujiDomainPreview() { HideTitleModals(); _shinjuku.EnterYujiDomainPreview(); }
        private void OnEnterMarvelPreview() { HideTitleModals(); _shinjuku.EnterMarvelPreview(); }

        private void OnExitShinjukuToTitle()
        {
            _rebindingIndex = -1;
            if (_titlePanel != null) _titlePanel.SetActive(true);
            if (_settingsModal != null) _settingsModal.SetActive(false);
            if (_recordsModal != null) _recordsModal.SetActive(false);
            if (_keybindModal != null) _keybindModal.SetActive(false);
            if (_shinjuku != null) _shinjuku.SetTitleButtonVisible(false);
            RefreshRecordsVisuals();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void SetupPostProcessing()
        {
#if UNITY_POST_PROCESSING_STACK_V2
            if (postProcessResources == null) return;
            _ppLayer = _cam.gameObject.GetComponent<PostProcessLayer>();
            if (_ppLayer == null) _ppLayer = _cam.gameObject.AddComponent<PostProcessLayer>();
            _ppLayer.Init(postProcessResources);
            _ppLayer.volumeTrigger = _cam.transform;
            _ppLayer.volumeLayer = ~0;

            GameObject volGo = new GameObject("PostProcessVolume");
            _ppVol = volGo.AddComponent<PostProcessVolume>();
            _ppVol.isGlobal = true;
            _ppVol.priority = 10f;
            PostProcessProfile prof = ScriptableObject.CreateInstance<PostProcessProfile>();
            _bloom = prof.AddSettings<Bloom>();
            _bloom.enabled.Override(true);
            _bloom.intensity.Override(0.42f);
            _bloom.threshold.Override(0.95f);
            _bloom.softKnee.Override(0.55f);
            _ppVol.profile = prof;
#endif
        }

        private void ApplyQuality(string qid)
        {
            _qualityId = qid;
            PlayerPrefs.SetString("jjk_quality", qid);
            PlayerPrefs.Save();
            if (qid == "low")
            {
                QualitySettings.shadows = ShadowQuality.Disable;
                QualitySettings.shadowCascades = 0;
                QualitySettings.antiAliasing = 0;
                QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
                QualitySettings.pixelLightCount = 1;
                Shader.SetGlobalFloat("_WarGodOutlineReduce", 0.50f);
#if UNITY_POST_PROCESSING_STACK_V2
                if (_ppLayer != null) _ppLayer.enabled = false;
#endif
            }
            else if (qid == "med")
            {
                QualitySettings.shadows = ShadowQuality.HardOnly;
                QualitySettings.shadowResolution = ShadowResolution.Medium;
                QualitySettings.shadowCascades = 0;
                QualitySettings.shadowDistance = 42f;
                QualitySettings.antiAliasing = 2;
                QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;
                QualitySettings.pixelLightCount = 2;
                Shader.SetGlobalFloat("_WarGodOutlineReduce", 0.18f);
#if UNITY_POST_PROCESSING_STACK_V2
                if (_ppLayer != null) _ppLayer.enabled = false;
#endif
            }
            else if (qid == "ultra")
            {
                QualitySettings.shadows = ShadowQuality.All;
                QualitySettings.shadowResolution = ShadowResolution.VeryHigh;
                QualitySettings.shadowCascades = 4;
                QualitySettings.shadowDistance = 96f;
                QualitySettings.antiAliasing = 8;
                QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;
                QualitySettings.pixelLightCount = 6;
                Shader.SetGlobalFloat("_WarGodOutlineReduce", -0.08f);
#if UNITY_POST_PROCESSING_STACK_V2
                if (_ppLayer != null) _ppLayer.enabled = true;
                if (_bloom != null) _bloom.intensity.Override(0.55f);
#endif
            }
            else
            {
                _qualityId = "high";
                QualitySettings.shadows = ShadowQuality.All;
                QualitySettings.shadowResolution = ShadowResolution.High;
                QualitySettings.shadowCascades = 2;
                QualitySettings.shadowDistance = 68f;
                QualitySettings.antiAliasing = 4;
                QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;
                QualitySettings.pixelLightCount = 4;
                Shader.SetGlobalFloat("_WarGodOutlineReduce", 0.0f);
#if UNITY_POST_PROCESSING_STACK_V2
                if (_ppLayer != null) _ppLayer.enabled = true;
                if (_bloom != null) _bloom.intensity.Override(0.42f);
#endif
            }
            if (_cam != null) _cam.allowMSAA = (QualitySettings.antiAliasing > 0);
            if (_vfx != null) _vfx.SetQualityTier(_qualityId);
            if (_shinjuku != null) _shinjuku.SetQualityTier(_qualityId);
            RefreshSettingsVisuals();
        }

        private void SetDisplayMode(int mode, bool save)
        {
            _displayMode = Mathf.Clamp(mode, 0, 2);
            if (save)
            {
                PlayerPrefs.SetInt("jjk_display_mode", _displayMode);
                PlayerPrefs.Save();
            }
            int nw = Display.main.systemWidth > 0 ? Display.main.systemWidth : 1920;
            int nh = Display.main.systemHeight > 0 ? Display.main.systemHeight : 1080;
            if (_displayMode == 0) Screen.SetResolution(nw, nh, FullScreenMode.FullScreenWindow);
            else if (_displayMode == 1) Screen.SetResolution(nw, nh, FullScreenMode.ExclusiveFullScreen);
            else Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
            RefreshSettingsVisuals();
        }

        private void SetupCanvas()
        {
            if (FindObjectOfType<EventSystem>() == null)
            {
                GameObject es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<StandaloneInputModule>();
            }
            GameObject cGo = new GameObject("ShinjukuStandaloneCanvas");
            _canvas = cGo.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler cs = cGo.AddComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(1280f, 720f);
            cs.matchWidthOrHeight = 0.5f;
            cGo.AddComponent<GraphicRaycaster>();

            _uiFont = Font.CreateDynamicFontFromOSFont(new[] { "Microsoft YaHei", "SimHei", "Arial" }, 24);
            if (_uiFont == null) _uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (_uiFont == null) _uiFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
            _tmpFont = TmpFontHelper.GetMainFont(_uiFont);
        }

        private void BuildTitleScreen()
        {
            _titlePanel = MakePanel(_canvas.transform, "StandaloneTitleRoot", new Color(0.02f, 0.02f, 0.05f, 1f),
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            // Full-bleed 16:9 New Key Art Wallpaper
            Texture2D bgTex = Resources.Load<Texture2D>("Textures/shinjuku_title_bg");
            if (bgTex != null)
            {
                GameObject bgGo = new GameObject("TitleKeyArt");
                bgGo.transform.SetParent(_titlePanel.transform, false);
                RawImage raw = bgGo.AddComponent<RawImage>();
                raw.texture = bgTex;
                raw.raycastTarget = false;
                RectTransform bgRt = raw.rectTransform;
                bgRt.anchorMin = Vector2.zero; bgRt.anchorMax = Vector2.one;
                bgRt.offsetMin = Vector2.zero; bgRt.offsetMax = Vector2.zero;
                AspectRatioFitter arf = bgGo.AddComponent<AspectRatioFitter>();
                arf.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                arf.aspectRatio = bgTex.height > 0 ? (float)bgTex.width / bgTex.height : 16f / 9f;
            }

            // Smooth horizontal left atmospheric gradient (no hard vertical seam!)
            GameObject vigGo = new GameObject("LeftVignette");
            vigGo.transform.SetParent(_titlePanel.transform, false);
            RawImage vigRaw = vigGo.AddComponent<RawImage>();
            vigRaw.texture = CreateHorizontalFadeTexture();
            vigRaw.raycastTarget = false;
            RectTransform vigRt = vigRaw.rectTransform;
            vigRt.anchorMin = new Vector2(0f, 0f); vigRt.anchorMax = new Vector2(0.56f, 1f);
            vigRt.offsetMin = Vector2.zero; vigRt.offsetMax = Vector2.zero;

            MakePanel(_titlePanel.transform, "LeftEdgeAccent", new Color(0.88f, 0.16f, 0.24f, 0.85f),
                new Vector2(0.036f, 0.14f), new Vector2(0.039f, 0.88f), Vector2.zero, Vector2.zero).GetComponent<Image>().raycastTarget = false;

            // Spinning golden Mahoraga Wheel + Header Block
            Sprite wheelSp = ShinjukuModels.CreateMahoragaWheelSprite();
            GameObject wGo = new GameObject("TitleWheel");
            wGo.transform.SetParent(_titlePanel.transform, false);
            Image wImg = wGo.AddComponent<Image>();
            wImg.sprite = wheelSp; wImg.preserveAspect = true; wImg.raycastTarget = false;
            _titleWheelRt = wImg.rectTransform;
            _titleWheelRt.anchorMin = new Vector2(0.088f, 0.785f);
            _titleWheelRt.anchorMax = new Vector2(0.088f, 0.785f);
            _titleWheelRt.sizeDelta = new Vector2(78f, 78f);

            MakeLabel(_titlePanel.transform, "12月24日 · 新宿人外魔境 · 独立版", 14, new Color(1f, 0.76f, 0.42f),
                TextAnchor.MiddleLeft, new Vector2(0.132f, 0.82f), new Vector2(0.48f, 0.875f));
            TextMeshProUGUI mainTitle = MakeLabel(_titlePanel.transform, "咒术回战 · 新宿决战", 46, new Color(1f, 0.96f, 0.88f),
                TextAnchor.MiddleLeft, new Vector2(0.130f, 0.725f), new Vector2(0.58f, 0.835f));
            TmpFontHelper.ConfigureOutline(mainTitle, new Color(0.10f, 0.02f, 0.04f, 0.95f), 0.22f);
            MakeLabel(_titlePanel.transform, "两面宿傩 · 新宿十二连战（五条悟 → 骨条悟 → 天使 · 雅各布天梯 → 神秘农家乐 · 野蔷薇共鸣大结局）", 12, new Color(0.72f, 0.92f, 1f),
                TextAnchor.MiddleLeft, new Vector2(0.062f, 0.642f), new Vector2(0.68f, 0.696f));

            // Sleek Hero Button + 3-Column 12-Round Chapter Select Grid (zero overlap with ControlsLegend!)
            MakeMenuBtn(_titlePanel.transform, "开始十二连战决战  （五条悟 → 最终章 · 神秘农家乐）", new Color(0.72f, 0.14f, 0.20f, 0.95f),
                new Color(1f, 0.80f, 0.42f, 0.95f), new Vector2(0.062f, 0.562f), new Vector2(0.495f, 0.624f), OnEnterBattle, 15);
            MakeMenuBtn(_titlePanel.transform, "第 2 战 · 鹿紫云", new Color(0.10f, 0.34f, 0.48f, 0.94f),
                new Color(0.45f, 0.94f, 1f, 0.95f), new Vector2(0.062f, 0.490f), new Vector2(0.200f, 0.548f), OnEnterKashimoPreview, 12);
            MakeMenuBtn(_titlePanel.transform, "第 3 战 · 日车", new Color(0.48f, 0.20f, 0.10f, 0.94f),
                new Color(1f, 0.84f, 0.32f, 0.95f), new Vector2(0.210f, 0.490f), new Vector2(0.348f, 0.548f), OnEnterYujiHigurumaPreview, 12);
            MakeMenuBtn(_titlePanel.transform, "第 4 战 · 乙骨", new Color(0.46f, 0.16f, 0.38f, 0.94f),
                new Color(1f, 0.62f, 0.84f, 0.95f), new Vector2(0.358f, 0.490f), new Vector2(0.495f, 0.548f), OnEnterYutaYujiPreview, 12);
            MakeMenuBtn(_titlePanel.transform, "第 5 战 · 真希", new Color(0.14f, 0.32f, 0.28f, 0.94f),
                new Color(0.62f, 1f, 0.88f, 0.95f), new Vector2(0.062f, 0.422f), new Vector2(0.200f, 0.480f), OnEnterMakiPreview, 12);
            MakeMenuBtn(_titlePanel.transform, "第 6 战 · 日下部", new Color(0.18f, 0.28f, 0.44f, 0.94f),
                new Color(0.60f, 0.92f, 1f, 0.95f), new Vector2(0.210f, 0.422f), new Vector2(0.348f, 0.480f), OnEnterKusakabePreview, 12);
            MakeMenuBtn(_titlePanel.transform, "第 7 战 · 米格尔", new Color(0.48f, 0.30f, 0.10f, 0.94f),
                new Color(1f, 0.82f, 0.38f, 0.95f), new Vector2(0.358f, 0.422f), new Vector2(0.495f, 0.480f), OnEnterMiguelLaruePreview, 12);
            MakeMenuBtn(_titlePanel.transform, "第 8 战 · 胀相", new Color(0.56f, 0.12f, 0.20f, 0.94f),
                new Color(1f, 0.56f, 0.56f, 0.95f), new Vector2(0.062f, 0.354f), new Vector2(0.200f, 0.412f), OnEnterAwakenedYujiPreview, 12);
            MakeMenuBtn(_titlePanel.transform, "第 9 战 · 东堂葵", new Color(0.12f, 0.40f, 0.54f, 0.94f),
                new Color(0.52f, 0.96f, 1f, 0.95f), new Vector2(0.210f, 0.354f), new Vector2(0.348f, 0.412f), OnEnterTodoYujiPreview, 12);
            MakeMenuBtn(_titlePanel.transform, "第 10 战 · 骨条悟", new Color(0.30f, 0.16f, 0.56f, 0.95f),
                new Color(0.76f, 0.62f, 1f, 0.95f), new Vector2(0.358f, 0.354f), new Vector2(0.495f, 0.412f), OnEnterYujoPreview, 12);
            MakeMenuBtn(_titlePanel.transform, "第 11 战 · 天使", new Color(0.62f, 0.44f, 0.12f, 0.95f),
                new Color(1f, 0.88f, 0.46f, 0.95f), new Vector2(0.062f, 0.286f), new Vector2(0.272f, 0.344f), OnEnterAngelPreview, 12);
            MakeMenuBtn(_titlePanel.transform, "第 12 战 · 神秘农家乐", new Color(0.18f, 0.44f, 0.66f, 0.95f),
                new Color(0.78f, 0.94f, 1f, 0.95f), new Vector2(0.285f, 0.286f), new Vector2(0.495f, 0.344f), OnEnterYujiDomainPreview, 12);
            MakeMenuBtn(_titlePanel.transform, "隐藏彩蛋 · 漫威联动（胖蜘蛛侠 vs 终极宿傩）", new Color(0.78f, 0.16f, 0.22f, 0.96f),
                new Color(1f, 0.84f, 0.26f, 0.98f), new Vector2(0.062f, 0.218f), new Vector2(0.495f, 0.276f), OnEnterMarvelPreview, 13);
            MakeMenuBtn(_titlePanel.transform, "游戏设置", new Color(0.16f, 0.11f, 0.22f, 0.90f),
                new Color(0.74f, 0.64f, 0.88f, 0.85f), new Vector2(0.062f, 0.150f), new Vector2(0.272f, 0.208f), () => { RefreshSettingsVisuals(); _settingsModal.SetActive(true); }, 13);
            MakeMenuBtn(_titlePanel.transform, "退出游戏", new Color(0.10f, 0.08f, 0.12f, 0.84f),
                new Color(0.55f, 0.42f, 0.48f, 0.75f), new Vector2(0.285f, 0.150f), new Vector2(0.495f, 0.208f), () => Application.Quit(), 13);

            // Right-Side Frosted Records & Dual-Ending Badges Card (sits cleanly above ControlsLegend)
            GameObject recCard = MakePanel(_titlePanel.transform, "TitleRecordsCard", new Color(0.05f, 0.04f, 0.10f, 0.84f),
                new Vector2(0.565f, 0.192f), new Vector2(0.975f, 0.436f), Vector2.zero, Vector2.zero);
            recCard.GetComponent<Image>().raycastTarget = false;
            MakePanel(recCard.transform, "TopRim", new Color(1f, 0.78f, 0.34f, 0.85f),
                new Vector2(0f, 0.965f), Vector2.one, Vector2.zero, Vector2.zero).GetComponent<Image>().raycastTarget = false;
            MakeLabel(recCard.transform, "★ 讨伐战绩 & 双结局收集徽章", 14, new Color(1f, 0.86f, 0.42f), TextAnchor.MiddleLeft,
                new Vector2(0.035f, 0.78f), new Vector2(0.96f, 0.95f));

            GameObject bCanon = MakePanel(recCard.transform, "BadgeCanon", new Color(0.14f, 0.12f, 0.18f, 0.92f),
                new Vector2(0.035f, 0.48f), new Vector2(0.345f, 0.76f), Vector2.zero, Vector2.zero);
            _badgeCanonImg = bCanon.GetComponent<Image>(); _badgeCanonImg.raycastTarget = false;
            _badgeCanonLbl = MakeLabel(bCanon.transform, "原著真结局\n未解锁", 11, new Color(0.70f, 0.72f, 0.78f), TextAnchor.MiddleCenter,
                new Vector2(0.04f, 0.04f), new Vector2(0.96f, 0.96f), true);

            GameObject bIf = MakePanel(recCard.transform, "BadgeIf", new Color(0.14f, 0.12f, 0.18f, 0.92f),
                new Vector2(0.355f, 0.48f), new Vector2(0.665f, 0.76f), Vector2.zero, Vector2.zero);
            _badgeIfImg = bIf.GetComponent<Image>(); _badgeIfImg.raycastTarget = false;
            _badgeIfLbl = MakeLabel(bIf.transform, "IF 隐藏结局\n未解锁", 11, new Color(0.70f, 0.72f, 0.78f), TextAnchor.MiddleCenter,
                new Vector2(0.04f, 0.04f), new Vector2(0.96f, 0.96f), true);

            GameObject bMarvel = MakePanel(recCard.transform, "BadgeMarvel", new Color(0.14f, 0.12f, 0.18f, 0.92f),
                new Vector2(0.675f, 0.48f), new Vector2(0.965f, 0.76f), Vector2.zero, Vector2.zero);
            _badgeMarvelImg = bMarvel.GetComponent<Image>(); _badgeMarvelImg.raycastTarget = false;
            _badgeMarvelLbl = MakeLabel(bMarvel.transform, "漫威彩蛋\n未解锁", 11, new Color(0.70f, 0.72f, 0.78f), TextAnchor.MiddleCenter,
                new Vector2(0.04f, 0.04f), new Vector2(0.96f, 0.96f), true);

            _titleRecSummaryLbl = MakeLabel(recCard.transform, "已讨伐关卡 0/13  |  十二连战最佳 --:--  |  总胜/败 0/0", 12, new Color(0.78f, 0.92f, 1f),
                TextAnchor.MiddleLeft, new Vector2(0.035f, 0.28f), new Vector2(0.965f, 0.46f));

            MakePlainBtn(recCard.transform, "查看讨伐档案（13 战最短用时 & 徽章详情）", new Color(0.22f, 0.16f, 0.34f, 0.95f),
                new Vector2(0.035f, 0.06f), new Vector2(0.965f, 0.25f), () => { RefreshRecordsVisuals(); _recordsModal.SetActive(true); }, 12);

            // Bottom-Right Compact Frosted Controls Card
            GameObject legend = MakePanel(_titlePanel.transform, "ControlsLegend", new Color(0.04f, 0.04f, 0.09f, 0.82f),
                new Vector2(0.515f, 0.035f), new Vector2(0.975f, 0.175f), Vector2.zero, Vector2.zero);
            legend.GetComponent<Image>().raycastTarget = false;
            MakePanel(legend.transform, "TopRim", new Color(0.42f, 0.88f, 1f, 0.75f), new Vector2(0f, 0.96f), Vector2.one, Vector2.zero, Vector2.zero).GetComponent<Image>().raycastTarget = false;
            MakeLabel(legend.transform, "操作指南（支持键鼠自定义 & Xbox/XInput 手柄）", 14, new Color(1f, 0.86f, 0.44f), TextAnchor.MiddleLeft,
                new Vector2(0.028f, 0.68f), new Vector2(0.97f, 0.94f));
            TextMeshProUGUI legendBody = MakeLabel(legend.transform,
                "WASD 移动  |  左键 解  |  右键 捌  |  E 灶「开」  |  Q 伏魔御厨子  |  C 十种影法术\n" +
                "F 反转术式  |  Shift 闪避  |  Z 世界斩  |  X 弥虚葛笼  |  V 视角  |  Tab 锁定  |  Esc 暂停",
                12, new Color(0.86f, 0.92f, 0.98f), TextAnchor.MiddleLeft,
                new Vector2(0.028f, 0.08f), new Vector2(0.972f, 0.70f), true);
            legendBody.lineSpacing = 8f;
        }

        private static Texture2D CreateHorizontalFadeTexture()
        {
            int w = 256, h = 4;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            for (int x = 0; x < w; x++)
            {
                float u = x / (float)(w - 1);
                float a = Mathf.Pow(1f - u, 1.85f) * 0.62f;
                Color c = new Color(0.025f, 0.025f, 0.07f, a);
                for (int y = 0; y < h; y++) tex.SetPixel(x, y, c);
            }
            tex.Apply();
            return tex;
        }

        private void BuildSettingsModal()
        {
            _settingsModal = MakePanel(_canvas.transform, "StandaloneSettingsModal", new Color(0.01f, 0.01f, 0.03f, 0.80f),
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            GameObject card = MakePanel(_settingsModal.transform, "Card", new Color(0.09f, 0.06f, 0.13f, 0.97f),
                new Vector2(0.20f, 0.12f), new Vector2(0.80f, 0.88f), Vector2.zero, Vector2.zero);
            MakePanel(card.transform, "Rim", new Color(1f, 0.76f, 0.34f, 0.85f), new Vector2(0f, 0.99f), Vector2.one, Vector2.zero, Vector2.zero).GetComponent<Image>().raycastTarget = false;
            MakeLabel(card.transform, "游戏设置", 28, new Color(1f, 0.86f, 0.40f), TextAnchor.MiddleCenter,
                new Vector2(0f, 0.87f), new Vector2(1f, 0.98f));

            // Quality row
            MakeLabel(card.transform, "画质档位", 15, Color.white, TextAnchor.MiddleLeft, new Vector2(0.06f, 0.76f), new Vector2(0.26f, 0.84f));
            string[] qIds = { "low", "med", "high", "ultra" };
            string[] qNames = { "低", "中", "高", "极致" };
            for (int i = 0; i < 4; i++)
            {
                string cap = qIds[i];
                GameObject b = MakePlainBtn(card.transform, qNames[i], new Color(0.20f, 0.18f, 0.28f),
                    new Vector2(0.27f + i * 0.168f, 0.765f), new Vector2(0.42f + i * 0.168f, 0.835f), () => ApplyQuality(cap), 14);
                _qBtns[i] = b.GetComponent<Image>();
            }

            // Display Mode row
            MakeLabel(card.transform, "显示模式", 15, Color.white, TextAnchor.MiddleLeft, new Vector2(0.06f, 0.65f), new Vector2(0.26f, 0.73f));
            string[] dNames = { "无边框全屏", "独占全屏", "窗口 1280×720" };
            for (int i = 0; i < 3; i++)
            {
                int cap = i;
                GameObject b = MakePlainBtn(card.transform, dNames[i], new Color(0.20f, 0.18f, 0.28f),
                    new Vector2(0.27f + i * 0.226f, 0.655f), new Vector2(0.48f + i * 0.226f, 0.725f), () => SetDisplayMode(cap, true), 13);
                _dBtns[i] = b.GetComponent<Image>();
            }

            // Volume sliders
            _slMaster = MakeSlider(card.transform, "主音量", 0.54f, _audio.volMaster, (v) => _audio.SetVolumes(v, _slBgm.value, _slSfx.value));
            _slBgm = MakeSlider(card.transform, "BGM 音量", 0.44f, _audio.volBgm, (v) => _audio.SetVolumes(_slMaster.value, v, _slSfx.value));
            _slSfx = MakeSlider(card.transform, "音效音量", 0.34f, _audio.volSfx, (v) => _audio.SetVolumes(_slMaster.value, _slBgm.value, v));

            // Mouse sensitivity & Invert X/Y
            _slSens = MakeSlider(card.transform, "视角灵敏度", 0.24f, (_keybinds.mouseSensitivity - 0.3f) / 2.2f, (v) =>
            {
                _keybinds.mouseSensitivity = 0.3f + v * 2.2f;
                _keybinds.Save();
                RefreshSettingsVisuals();
            });
            _sensLbl = MakeLabel(card.transform, "", 13, new Color(0.75f, 0.92f, 1f), TextAnchor.MiddleRight,
                new Vector2(0.76f, 0.21f), new Vector2(0.94f, 0.28f));

            GameObject ix = MakePlainBtn(card.transform, "水平反转: 关", new Color(0.22f, 0.18f, 0.30f),
                new Vector2(0.06f, 0.13f), new Vector2(0.48f, 0.20f), () =>
                {
                    _keybinds.invertMouseX = !_keybinds.invertMouseX;
                    _keybinds.Save();
                    RefreshSettingsVisuals();
                }, 13);
            _invXLbl = ix.GetComponentInChildren<TextMeshProUGUI>();

            GameObject iy = MakePlainBtn(card.transform, "垂直反转: 关", new Color(0.22f, 0.18f, 0.30f),
                new Vector2(0.52f, 0.13f), new Vector2(0.94f, 0.20f), () =>
                {
                    _keybinds.invertMouseY = !_keybinds.invertMouseY;
                    _keybinds.Save();
                    RefreshSettingsVisuals();
                }, 13);
            _invYLbl = iy.GetComponentInChildren<TextMeshProUGUI>();

            MakePlainBtn(card.transform, "自定义键位 & 手柄", new Color(0.20f, 0.34f, 0.56f),
                new Vector2(0.06f, 0.03f), new Vector2(0.48f, 0.105f), () => { RefreshKeybindVisuals("点击下方任意动作即可按下新键绑定（Esc 取消）"); _keybindModal.SetActive(true); }, 15);
            MakePlainBtn(card.transform, "完 成", new Color(0.76f, 0.20f, 0.24f),
                new Vector2(0.52f, 0.03f), new Vector2(0.94f, 0.105f), () => _settingsModal.SetActive(false), 16);

            _settingsModal.SetActive(false);
            RefreshSettingsVisuals();
        }

        private void BuildRecordsModal()
        {
            _recordsModal = MakePanel(_canvas.transform, "StandaloneRecordsModal", new Color(0.01f, 0.01f, 0.03f, 0.84f),
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            GameObject card = MakePanel(_recordsModal.transform, "Card", new Color(0.08f, 0.06f, 0.13f, 0.97f),
                new Vector2(0.14f, 0.09f), new Vector2(0.86f, 0.91f), Vector2.zero, Vector2.zero);
            MakePanel(card.transform, "Rim", new Color(1f, 0.78f, 0.32f, 0.90f), new Vector2(0f, 0.99f), Vector2.one, Vector2.zero, Vector2.zero).GetComponent<Image>().raycastTarget = false;
            MakeLabel(card.transform, "讨伐档案 · 全 13 战最短用时 & 结局收集徽章", 24, new Color(1f, 0.86f, 0.40f), TextAnchor.MiddleCenter,
                new Vector2(0.03f, 0.89f), new Vector2(0.97f, 0.98f));
            _recordsHeaderLbl = MakeLabel(card.transform, "", 13, new Color(0.74f, 0.92f, 1f), TextAnchor.MiddleCenter,
                new Vector2(0.04f, 0.80f), new Vector2(0.96f, 0.89f), true);

            // 13-round grid (2 columns: 1..7 on left, 8..13 on right)
            for (int i = 0; i < ShinjukuRecordData.ROUND_COUNT; i++)
            {
                bool rightCol = i >= 7;
                int row = rightCol ? (i - 7) : i;
                float x0 = rightCol ? 0.515f : 0.035f;
                float x1 = rightCol ? 0.965f : 0.485f;
                float y1 = 0.785f - row * 0.088f;
                float y0 = y1 - 0.076f;
                GameObject rowBox = MakePanel(card.transform, "RecRow_" + (i + 1), new Color(0.12f, 0.10f, 0.18f, 0.90f),
                    new Vector2(x0, y0), new Vector2(x1, y1), Vector2.zero, Vector2.zero);
                rowBox.GetComponent<Image>().raycastTarget = false;
                _recordRowLbls[i] = MakeLabel(rowBox.transform, "", 13, Color.white, TextAnchor.MiddleLeft,
                    new Vector2(0.03f, 0.04f), new Vector2(0.97f, 0.96f));
            }

            _recordsPathLbl = MakeLabel(card.transform, "", 11, new Color(0.62f, 0.66f, 0.76f), TextAnchor.MiddleCenter,
                new Vector2(0.04f, 0.115f), new Vector2(0.96f, 0.165f));
            MakePlainBtn(card.transform, "关 闭", new Color(0.76f, 0.20f, 0.24f),
                new Vector2(0.36f, 0.025f), new Vector2(0.64f, 0.10f), () => _recordsModal.SetActive(false), 15);
            _recordsModal.SetActive(false);
        }

        private void RefreshRecordsVisuals()
        {
            if (_records == null || _records.Data == null) return;
            ShinjukuRecordData d = _records.Data;

            if (_badgeCanonImg != null && _badgeCanonLbl != null)
            {
                _badgeCanonImg.color = d.endingCanonUnlocked ? new Color(0.42f, 0.14f, 0.20f, 0.96f) : new Color(0.12f, 0.11f, 0.16f, 0.88f);
                _badgeCanonLbl.color = d.endingCanonUnlocked ? new Color(1f, 0.88f, 0.46f) : new Color(0.56f, 0.58f, 0.64f);
                _badgeCanonLbl.text = d.endingCanonUnlocked ? $"★ 原著真结局\n已解锁 (×{d.endingCanonCount})" : "原著真结局\n未解锁";
            }
            if (_badgeIfImg != null && _badgeIfLbl != null)
            {
                _badgeIfImg.color = d.endingIfUnlocked ? new Color(0.44f, 0.30f, 0.08f, 0.96f) : new Color(0.12f, 0.11f, 0.16f, 0.88f);
                _badgeIfLbl.color = d.endingIfUnlocked ? new Color(1f, 0.94f, 0.50f) : new Color(0.56f, 0.58f, 0.64f);
                _badgeIfLbl.text = d.endingIfUnlocked ? $"★ IF 隐藏结局\n已解锁 (×{d.endingIfCount})" : "IF 隐藏结局\n未解锁";
            }
            if (_badgeMarvelImg != null && _badgeMarvelLbl != null)
            {
                _badgeMarvelImg.color = d.endingMarvelUnlocked ? new Color(0.50f, 0.12f, 0.16f, 0.96f) : new Color(0.12f, 0.11f, 0.16f, 0.88f);
                _badgeMarvelLbl.color = d.endingMarvelUnlocked ? new Color(1f, 0.86f, 0.42f) : new Color(0.56f, 0.58f, 0.64f);
                _badgeMarvelLbl.text = d.endingMarvelUnlocked ? $"★ 漫威彩蛋\n宿建国 (×{d.endingMarvelCount})" : "漫威彩蛋\n未解锁";
            }
            if (_titleRecSummaryLbl != null)
            {
                string bestG = ShinjukuRecordData.FormatTime(d.bestFullGauntletSec);
                _titleRecSummaryLbl.text = $"已讨伐 {d.ClearedRoundCount()}/13 战  |  十二连战最佳 {bestG}  |  胜/败 {d.totalVictories}/{d.totalDefeats}";
            }
            if (_recordsHeaderLbl != null)
            {
                string bestG = ShinjukuRecordData.FormatTime(d.bestFullGauntletSec);
                _recordsHeaderLbl.text = $"双结局徽章：{d.DualEndingBadgeCount()}/2   |   漫威彩蛋徽章：{(d.endingMarvelUnlocked ? "已解锁" : "未解锁")}   |   十二连战全程通关：{d.fullGauntletClears} 次（最佳 {bestG}）";
            }
            for (int i = 0; i < ShinjukuRecordData.ROUND_COUNT; i++)
            {
                if (_recordRowLbls[i] == null) continue;
                int clears = d.roundClears[i];
                string best = ShinjukuRecordData.FormatTime(d.roundBestSec[i]);
                string title = ShinjukuRecordData.GetRoundTitle(i + 1);
                _recordRowLbls[i].color = clears > 0 ? new Color(0.95f, 0.96f, 0.88f) : new Color(0.62f, 0.66f, 0.74f);
                _recordRowLbls[i].text = clears > 0
                    ? $"★ {title}   |   最短 {best}  (胜 {clears} 次)"
                    : $"   {title}   |   尚未讨伐 (--:--)";
            }
            if (_recordsPathLbl != null)
            {
                _recordsPathLbl.text = "本地 JSON 存档路径：" + (_records.FilePath ?? "");
            }
        }

        private void BuildKeybindModal()
        {
            _keybindModal = MakePanel(_canvas.transform, "StandaloneKeybindModal", new Color(0.01f, 0.01f, 0.03f, 0.86f),
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            GameObject card = MakePanel(_keybindModal.transform, "Card", new Color(0.08f, 0.06f, 0.13f, 0.97f),
                new Vector2(0.12f, 0.08f), new Vector2(0.88f, 0.92f), Vector2.zero, Vector2.zero);
            MakePanel(card.transform, "Rim", new Color(0.45f, 0.88f, 1f, 0.90f), new Vector2(0f, 0.99f), Vector2.one, Vector2.zero, Vector2.zero).GetComponent<Image>().raycastTarget = false;
            MakeLabel(card.transform, "自定义键位 & Xbox / XInput 手柄适配", 24, new Color(0.68f, 0.94f, 1f), TextAnchor.MiddleCenter,
                new Vector2(0.03f, 0.89f), new Vector2(0.97f, 0.98f));
            _kbStatusLbl = MakeLabel(card.transform, "点击下方任意动作即可按下新键绑定（Esc 取消）", 13, new Color(1f, 0.88f, 0.44f), TextAnchor.MiddleCenter,
                new Vector2(0.04f, 0.82f), new Vector2(0.96f, 0.89f));

            // 15 editable actions in 3 columns x 5 rows
            for (int i = 0; i < KeybindManager.EditableActions.Length && i < _kbBtnLbls.Length; i++)
            {
                int col = i % 3;
                int row = i / 3;
                int cap = i;
                float x0 = 0.035f + col * 0.315f;
                float x1 = x0 + 0.300f;
                float y1 = 0.80f - row * 0.095f;
                float y0 = y1 - 0.082f;
                GameObject b = MakePlainBtn(card.transform, "", new Color(0.16f, 0.14f, 0.24f),
                    new Vector2(x0, y0), new Vector2(x1, y1), () =>
                    {
                        _rebindingIndex = cap;
                        RefreshKeybindVisuals($"正在重绑「{KeybindManager.GetActionLabel(KeybindManager.EditableActions[cap])}」，请按下键盘或鼠标按键（Esc 取消）...");
                    }, 12);
                _kbBtnImgs[i] = b.GetComponent<Image>();
                _kbBtnLbls[i] = b.GetComponentInChildren<TextMeshProUGUI>();
            }

            // Connected gamepad status + XInput legend
            GameObject gpBox = MakePanel(card.transform, "GamepadLegend", new Color(0.06f, 0.10f, 0.18f, 0.92f),
                new Vector2(0.035f, 0.12f), new Vector2(0.965f, 0.31f), Vector2.zero, Vector2.zero);
            gpBox.GetComponent<Image>().raycastTarget = false;
            _kbGamepadLbl = MakeLabel(gpBox.transform, "", 13, new Color(0.58f, 0.96f, 0.78f), TextAnchor.MiddleLeft,
                new Vector2(0.025f, 0.68f), new Vector2(0.975f, 0.95f));
            TextMeshProUGUI gpHelp = MakeLabel(gpBox.transform,
                "左摇杆 移动  |  右摇杆 旋转视角（无需锁鼠标）  |  RB/RT 解/红肠  |  LT/Y 捌/蜘蛛丝  |  B 闪避/攀梯\n" +
                "A 空间斩/跳过  |  LB 灶开/砸口  |  X 反转术式/MJ  |  十字↑ 御厨子/凄惨庭  |  十字← 十影/蚁人  |  十字→ 世界斩  |  十字↓/L3 弥虚葛笼  |  R3 锁定  |  View 视角  |  Menu 暂停",
                11, new Color(0.84f, 0.90f, 0.96f), TextAnchor.MiddleLeft,
                new Vector2(0.025f, 0.06f), new Vector2(0.975f, 0.68f), true);
            gpHelp.lineSpacing = 6f;

            MakePlainBtn(card.transform, "恢复默认键位", new Color(0.42f, 0.24f, 0.16f),
                new Vector2(0.14f, 0.025f), new Vector2(0.46f, 0.10f), () =>
                {
                    _rebindingIndex = -1;
                    _keybinds.ResetDefaults();
                    RefreshKeybindVisuals("已恢复全部默认键位。");
                    if (_shinjuku != null) _shinjuku.RefreshUiKeyLabels();
                }, 14);
            MakePlainBtn(card.transform, "返 回", new Color(0.76f, 0.20f, 0.24f),
                new Vector2(0.54f, 0.025f), new Vector2(0.86f, 0.10f), () => { _rebindingIndex = -1; _keybindModal.SetActive(false); }, 15);
            _keybindModal.SetActive(false);
        }

        private void RefreshKeybindVisuals(string statusMsg = null)
        {
            if (_kbStatusLbl != null && statusMsg != null) _kbStatusLbl.text = statusMsg;
            if (_kbGamepadLbl != null && _keybinds != null)
            {
                string pad = _keybinds.GetConnectedGamepadName();
                _kbGamepadLbl.text = string.IsNullOrEmpty(pad)
                    ? "手柄状态：未检测到手柄（插入 Xbox / XInput 手柄即插即用）"
                    : "手柄状态：已连接 [" + pad + "]";
            }
            for (int i = 0; i < KeybindManager.EditableActions.Length && i < _kbBtnLbls.Length; i++)
            {
                if (_kbBtnLbls[i] == null) continue;
                KeyAction act = KeybindManager.EditableActions[i];
                bool activeRebind = (i == _rebindingIndex);
                if (_kbBtnImgs[i] != null)
                    _kbBtnImgs[i].color = activeRebind ? new Color(0.72f, 0.42f, 0.10f) : new Color(0.16f, 0.14f, 0.24f);
                _kbBtnLbls[i].text = activeRebind
                    ? $"{KeybindManager.GetActionLabel(act)}：[ 请按键... ]"
                    : $"{KeybindManager.GetActionLabel(act)}：[{KeybindManager.FormatKey(_keybinds.Get(act), true)}]";
            }
        }

        private void RefreshSettingsVisuals()
        {
            string[] qIds = { "low", "med", "high", "ultra" };
            for (int i = 0; i < 4; i++)
                if (_qBtns[i] != null)
                    _qBtns[i].color = (_qualityId == qIds[i]) ? new Color(0.78f, 0.24f, 0.28f) : new Color(0.18f, 0.16f, 0.24f);
            for (int i = 0; i < 3; i++)
                if (_dBtns[i] != null)
                    _dBtns[i].color = (_displayMode == i) ? new Color(0.16f, 0.48f, 0.68f) : new Color(0.18f, 0.16f, 0.24f);
            if (_sensLbl != null && _keybinds != null) _sensLbl.text = $"{_keybinds.mouseSensitivity:F2}x";
            if (_invXLbl != null && _keybinds != null) _invXLbl.text = _keybinds.invertMouseX ? "水平反转: 开" : "水平反转: 关";
            if (_invYLbl != null && _keybinds != null) _invYLbl.text = _keybinds.invertMouseY ? "垂直反转: 开" : "垂直反转: 关";
        }

        // Compact UGUI helpers
        private GameObject MakePanel(Transform parent, string name, Color col, Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Image img = go.AddComponent<Image>(); img.color = col;
            RectTransform rt = img.rectTransform;
            rt.anchorMin = aMin; rt.anchorMax = aMax;
            rt.offsetMin = oMin; rt.offsetMax = oMax;
            return go;
        }

        private TextMeshProUGUI MakeLabel(Transform parent, string text, int size, Color col, TextAnchor align, Vector2 aMin, Vector2 aMax, bool wrap = false)
        {
            GameObject go = new GameObject("Lbl");
            go.transform.SetParent(parent, false);
            TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
            if (_tmpFont != null) t.font = _tmpFont;
            t.text = text;
            t.fontSize = size;
            t.color = col;
            t.alignment = TmpFontHelper.ToTmpAlign(align);
            t.raycastTarget = false;
            t.richText = true;
            t.enableAutoSizing = false;
            t.enableWordWrapping = wrap;
            t.overflowMode = TextOverflowModes.Overflow;
            RectTransform rt = t.rectTransform;
            rt.anchorMin = aMin; rt.anchorMax = aMax;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            return t;
        }

        private GameObject MakeMenuBtn(Transform parent, string label, Color bg, Color rim, Vector2 aMin, Vector2 aMax, Action onClick, int fontSize)
        {
            GameObject go = MakePanel(parent, "MenuBtn", bg, aMin, aMax, Vector2.zero, Vector2.zero);
            MakePanel(go.transform, "RimL", rim, new Vector2(0f, 0f), new Vector2(0.018f, 1f), Vector2.zero, Vector2.zero).GetComponent<Image>().raycastTarget = false;
            Button btn = go.AddComponent<Button>();
            ColorBlock cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1.18f, 1.12f, 1.12f);
            cb.pressedColor = new Color(0.84f, 0.80f, 0.84f);
            btn.colors = cb;
            btn.onClick.AddListener(delegate { _audio.PlaySfx("select"); onClick?.Invoke(); });
            TextMeshProUGUI t = MakeLabel(go.transform, label, fontSize, Color.white, TextAnchor.MiddleLeft, new Vector2(0.06f, 0f), new Vector2(0.96f, 1f));
            TmpFontHelper.ConfigureOutline(t, new Color(0f, 0f, 0f, 0.82f), 0.16f);
            return go;
        }

        private GameObject MakePlainBtn(Transform parent, string label, Color bg, Vector2 aMin, Vector2 aMax, Action onClick, int fontSize)
        {
            GameObject go = MakePanel(parent, "Btn", bg, aMin, aMax, Vector2.zero, Vector2.zero);
            Button btn = go.AddComponent<Button>();
            btn.onClick.AddListener(delegate { _audio.PlaySfx("select"); onClick?.Invoke(); });
            MakeLabel(go.transform, label, fontSize, Color.white, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one);
            return go;
        }

        private Slider MakeSlider(Transform parent, string label, float yCenter, float initVal, Action<float> onChanged)
        {
            MakeLabel(parent, label, 15, Color.white, TextAnchor.MiddleLeft, new Vector2(0.06f, yCenter - 0.04f), new Vector2(0.28f, yCenter + 0.04f));
            GameObject go = new GameObject("Slider_" + label);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.28f, yCenter - 0.024f);
            rt.anchorMax = new Vector2(0.74f, yCenter + 0.024f);
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;

            MakePanel(go.transform, "Bg", new Color(0.18f, 0.14f, 0.24f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).GetComponent<Image>().raycastTarget = false;
            GameObject fillArea = new GameObject("FillArea"); fillArea.transform.SetParent(go.transform, false);
            RectTransform faRt = fillArea.AddComponent<RectTransform>(); faRt.anchorMin = Vector2.zero; faRt.anchorMax = Vector2.one; faRt.offsetMin = Vector2.zero; faRt.offsetMax = Vector2.zero;
            GameObject fill = MakePanel(fillArea.transform, "Fill", new Color(0.92f, 0.30f, 0.34f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            fill.GetComponent<Image>().raycastTarget = false;
            GameObject handleArea = new GameObject("HandleArea"); handleArea.transform.SetParent(go.transform, false);
            RectTransform haRt = handleArea.AddComponent<RectTransform>(); haRt.anchorMin = Vector2.zero; haRt.anchorMax = Vector2.one; haRt.offsetMin = Vector2.zero; haRt.offsetMax = Vector2.zero;
            GameObject handle = MakePanel(handleArea.transform, "Handle", new Color(1f, 0.88f, 0.44f), Vector2.zero, Vector2.one, new Vector2(-10f, -6f), new Vector2(10f, 6f));

            Slider s = go.AddComponent<Slider>();
            s.fillRect = fill.GetComponent<RectTransform>();
            s.handleRect = handle.GetComponent<RectTransform>();
            s.minValue = 0f; s.maxValue = 1f; s.value = Mathf.Clamp01(initVal);
            s.onValueChanged.AddListener(delegate(float v) { onChanged?.Invoke(v); });
            return s;
        }
    }
}
