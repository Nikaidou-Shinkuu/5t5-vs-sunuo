// Standalone Windows entry, menus, staged loading and capture harness.
using System.Collections;
using System;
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
        private ShinjukuController _shinjuku;

        private Canvas _canvas;
        private Font _uiFont;
        private GameObject _titlePanel, _settingsModal;
        private RectTransform _titleWheelRt;
        private Slider _slMaster, _slBgm, _slSfx, _slSens;
        private Text _sensLbl, _invXLbl, _invYLbl, _assistLabel, _calmLabel;
        private readonly Image[] _qBtns = new Image[4];
        private readonly Image[] _dBtns = new Image[3];
        private string _qualityId = "high";
        private int _displayMode; // 0 = FullScreenWindow, 1 = ExclusiveFullScreen, 2 = Windowed 1280x720

        private string _capturePath;
        private int _captureChapter, _captureGroup = -1;
        private bool _exitAfterCapture, _captureChamber, _captureStarted, _loading, _warmed;
        private float _captureTimer;
        private GameObject _chapters, _loadingView, _newRunPrompt, _continueButton;
        private Text _continueText, _saveText, _loadingLabel, _newRunText;
        private static readonly float[] CaptureDelays =
            { 1.6f, 14.8f, 10.5f, 8.4f, 11.8f, 7f, 7f, 7f, 5.5f, 6.5f, 6.5f, 5.6f, 4.2f };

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
            // Automated captures should not change a user's saved progress or display mode.
            for (int i = 0; i < cliArgs.Length; i++)
            {
                string opt = cliArgs[i].ToLowerInvariant();
                if (opt == "-screen-fullscreen" || opt == "-screen-width" || opt == "-screen-height")
                    cliFullscreenOverride = true;
                if (opt == "-exitaftercapture") _exitAfterCapture = true;
                if (i + 1 == cliArgs.Length) continue;
                int round = -1;
                if (opt == "-capturetitle") round = 0;
                else if (opt == "-testbattlecapture") round = 2;
                else if (opt == "-testnobaracutscene") { round = 12; _captureChamber = true; }
                else if (opt == "-testcastshow0" || opt == "-testcastshow1" || opt == "-testcastshow2")
                {
                    _captureGroup = opt[opt.Length - 1] - '0';
                    round = 1;
                }
                else for (int n = 1; n <= ShinjukuRounds.Count; ++n)
                    if (opt == "-testr" + n + "capture") round = n;
                if (round < 0) continue;
                _capturePath = cliArgs[++i];
                _captureChapter = round;
                _captureTimer = _captureChamber ? 0.5f : (_captureGroup >= 0 ? 2f : CaptureDelays[round]);
                Application.runInBackground = true;
            }
            if (_exitAfterCapture && !string.IsNullOrEmpty(_capturePath))
            {
                _capturePath = System.IO.Path.GetFullPath(_capturePath);
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(_capturePath));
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

            SetupPostProcessing();
            SetupCanvas();
            BuildTitleScreen();
            BuildSettingsModal();
            ApplyQuality(_qualityId);

            _shinjuku = gameObject.AddComponent<ShinjukuController>();
            _shinjuku.Init(_cam, _audio, _vfx, _keybinds, _canvas.transform, _uiFont, _dirLight, _fillLight, OnExitShinjukuToTitle);
            _shinjuku.SetTitleButtonVisible(false);
            _shinjuku.IsCapture = !string.IsNullOrEmpty(_capturePath);
            RefreshTitle();
        }

        private void Update()
        {
            if (_loading) return;
            if (_shinjuku.IsCapture && !_captureStarted)
            {
                _captureStarted = true;
                if (_captureChapter > 0)
                {
                    RequestRound(_captureChapter, true);
                    return;
                }
            }
            if (_shinjuku.IsActive)
                _shinjuku.Tick(Time.deltaTime);
            else
            {
                if (_titlePanel.activeSelf && _titleWheelRt != null)
                    _titleWheelRt.Rotate(0f, 0f, -18f * Time.unscaledDeltaTime);
                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    if (_settingsModal.activeSelf) CloseSettings();
                    else if (_newRunPrompt.activeSelf) _newRunPrompt.SetActive(false);
                    else _chapters.SetActive(false);
                }
            }
            if (_shinjuku.IsCapture && _captureTimer > 0f)
            {
                _captureTimer -= Mathf.Min(0.1f, Time.unscaledDeltaTime);
                if (_captureTimer <= 0f)
                {
                    if (_exitAfterCapture) StartCoroutine(WriteCaptureAndQuit());
                    else ScreenCapture.CaptureScreenshot(_capturePath);
                    Debug.Log("[ShinjukuStandalone] Capture requested " + _capturePath);
                }
            }
        }

        private IEnumerator WriteCaptureAndQuit()
        {
            yield return new WaitForEndOfFrame();
            var screenshot = ScreenCapture.CaptureScreenshotAsTexture();
            try
            {
                System.IO.File.WriteAllBytes(_capturePath, screenshot.EncodeToPNG());
                Debug.Log("[ShinjukuStandalone] Capture saved " + _capturePath);
            }
            finally { Destroy(screenshot); }
            Application.Quit(0);
        }

        private void RefreshTitle()
        {
            int n = _shinjuku.Checkpoint;
            bool canResume = ShinjukuRounds.Valid(n);
            _continueButton.SetActive(canResume);
            var newRun = _newRunText.transform.parent.GetComponent<RectTransform>();
            newRun.anchorMin = new Vector2(0.062f, canResume ? 0.436f : 0.471f);
            newRun.anchorMax = new Vector2(0.411f, canResume ? 0.517f : 0.590f);
            newRun.GetComponent<Image>().color = canResume ? new Color(0.06f, 0.085f, 0.14f, 0.94f)
                : new Color(0.75f, 0.105f, 0.16f, 0.96f);
            _continueText.text = canResume ? "继续连战    /    " + n.ToString("00") + "  " + ShinjukuRounds.Name(n) : "";
            _newRunText.text = canResume ? "重新开始" : "开始十二连战";
            int endings = _shinjuku.Endings;
            _saveText.text = (canResume ? "已保存至第 " + n + " 战" : "每战开始时自动保存") +
                "     /     结局  " + ((endings & 1) + ((endings >> 1) & 1)) + " / 2";
        }

        private void RequestRound(int round, bool practice)
        {
            if (_loading || !ShinjukuRounds.Valid(round)) return;
            StartCoroutine(LoadRound(round, practice));
        }

        private IEnumerator LoadRound(int round, bool practice)
        {
            _loading = true;
            _settingsModal.SetActive(false);
            _chapters.SetActive(false);
            _newRunPrompt.SetActive(false);
            _loadingView.SetActive(true);
            _loadingView.transform.SetAsLastSibling();
            try
            {
                _loadingLabel.text = "准备战场     /     " + ShinjukuRounds.Name(round);
                yield return null;
                if (!_warmed)
                {
                    var textures = ShinjukuFaceTextures.Warmup;
                    for (int i = 0; i < textures.Length; ++i)
                    {
                        _loadingLabel.text = "准备模型材质     " + (i + 1) + " / " + textures.Length;
                        textures[i]();
                        yield return null;
                    }
                    _warmed = true;
                }
                _loadingLabel.text = "第 " + round + " 战     /     " + ShinjukuRounds.Tip(round);
                yield return null;
                _titlePanel.SetActive(false);
                if (_captureChamber) _shinjuku.EnterNobaraCutscenePreview();
                else if (_captureGroup >= 0) _shinjuku.EnterCastShowcase(_captureGroup);
                else _shinjuku.OpenRound(round, practice);
            }
            finally
            {
                _loadingView.SetActive(false);
                _loading = false;
            }
        }

        private void ShowSettings()
        {
            _slMaster.SetValueWithoutNotify(_audio.volMaster);
            _slBgm.SetValueWithoutNotify(_audio.volBgm);
            _slSfx.SetValueWithoutNotify(_audio.volSfx);
            RefreshSettingsVisuals();
            _settingsModal.SetActive(true);
        }

        private void CloseSettings()
        {
            PlayerPrefs.Save();
            _settingsModal.SetActive(false);
        }

        private void OnExitShinjukuToTitle()
        {
            _titlePanel.SetActive(true);
            _settingsModal.SetActive(false);
            _shinjuku.SetTitleButtonVisible(false);
            RefreshTitle();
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
            if (qid != "low" && qid != "med" && qid != "ultra") qid = "high";
            _qualityId = qid;
            if (PlayerPrefs.GetString("jjk_quality", "high") != qid)
                PlayerPrefs.SetString("jjk_quality", qid);
            QualitySettings.lodBias = qid == "ultra" ? 1.45f : qid == "low" ? 0.70f : 1f;
            if (qid == "low")
            {
                QualitySettings.shadows = ShadowQuality.Disable;
                QualitySettings.antiAliasing = 0;
#if UNITY_POST_PROCESSING_STACK_V2
                if (_ppLayer != null) _ppLayer.enabled = false;
#endif
            }
            else if (qid == "med")
            {
                QualitySettings.shadows = ShadowQuality.HardOnly;
                QualitySettings.shadowDistance = 38f;
                QualitySettings.antiAliasing = 2;
#if UNITY_POST_PROCESSING_STACK_V2
                if (_ppLayer != null) _ppLayer.enabled = false;
#endif
            }
            else if (qid == "ultra")
            {
                QualitySettings.shadows = ShadowQuality.All;
                QualitySettings.shadowResolution = ShadowResolution.VeryHigh;
                QualitySettings.shadowDistance = 95f;
                QualitySettings.antiAliasing = 4;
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
                QualitySettings.shadowDistance = 65f;
                QualitySettings.antiAliasing = 4;
#if UNITY_POST_PROCESSING_STACK_V2
                if (_ppLayer != null) _ppLayer.enabled = true;
                if (_bloom != null) _bloom.intensity.Override(0.42f);
#endif
            }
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
            cs.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            cGo.AddComponent<GraphicRaycaster>();

            _uiFont = Font.CreateDynamicFontFromOSFont(new[] { "Microsoft YaHei UI", "Microsoft YaHei", "SimHei", "Noto Sans CJK SC", "Arial" }, 24);
            if (_uiFont == null) _uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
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
            vigRt.anchorMin = new Vector2(0f, 0f); vigRt.anchorMax = new Vector2(0.71f, 1f);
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

            Color gold = new Color(1f, 0.80f, 0.47f), red = new Color(0.75f, 0.105f, 0.16f, 0.96f);
            Color normal = new Color(0.06f, 0.085f, 0.14f, 0.94f), dim = new Color(0.50f, 0.58f, 0.68f);
            Transform root = _titlePanel.transform;
            MakeLabel(root, "SHINJUKU    /    12.24", 15, gold, TextAnchor.MiddleLeft,
                new Vector2(0.133f, 0.808f), new Vector2(0.48f, 0.873f));
            var heading = MakeLabel(root, "新宿决战", 51, Color.white, TextAnchor.MiddleLeft,
                new Vector2(0.13f, 0.711f), new Vector2(0.54f, 0.82f));
            AddOutline(heading.gameObject, new Color(0.04f, 0.02f, 0.05f, 0.95f), new Vector2(2f, -2f));
            _saveText = MakeLabel(root, "", 16, gold, TextAnchor.MiddleLeft,
                new Vector2(0.062f, 0.625f), new Vector2(0.495f, 0.693f));
            _continueButton = MakeMenuBtn(root, "", red, gold, new Vector2(0.062f, 0.53f), new Vector2(0.411f, 0.611f),
                () => RequestRound(_shinjuku.Checkpoint, false), 19);
            _continueText = _continueButton.GetComponentInChildren<Text>();
            GameObject newGame = MakeMenuBtn(root, "开始十二连战", normal, gold, new Vector2(0.062f, 0.436f),
                new Vector2(0.411f, 0.517f), () =>
                {
                    if (_shinjuku.Checkpoint > 1) _newRunPrompt.SetActive(true);
                    else RequestRound(1, false);
                }, 19);
            _newRunText = newGame.GetComponentInChildren<Text>();
            MakeMenuBtn(root, "选择关卡", normal, dim, new Vector2(0.062f, 0.342f), new Vector2(0.411f, 0.423f),
                () => _chapters.SetActive(true), 18);
            MakeMenuBtn(root, "游戏设置", normal, dim, new Vector2(0.062f, 0.248f), new Vector2(0.232f, 0.329f), ShowSettings, 17);
            MakeMenuBtn(root, "退出游戏", normal, dim, new Vector2(0.241f, 0.248f), new Vector2(0.411f, 0.329f), () => Application.Quit(), 17);
            MakeLabel(root, "空格 跳过开场    /    Shift 闪避    /    Esc 暂停", 14, Color.white,
                TextAnchor.MiddleLeft, new Vector2(0.062f, 0.157f), new Vector2(0.495f, 0.216f));
            var legend = MakePanel(root, "Controls", normal, new Vector2(0.529f, 0.042f), new Vector2(0.976f, 0.225f), Vector2.zero, Vector2.zero);
            MakeLabel(legend.transform, "战斗操作", 17, gold, TextAnchor.MiddleLeft, new Vector2(0.04f, 0.64f), new Vector2(0.94f, 0.94f));
            MakeLabel(legend.transform, "WASD 移动    左键 解    右键 捌    E 灶开    Q 领域    C 召唤\nF 治疗    Z 世界斩    X 结印    V 切换视角    Tab 锁定",
                15, Color.white, TextAnchor.MiddleLeft, new Vector2(0.04f, 0.09f), new Vector2(0.98f, 0.62f));

            Color veil = new Color(0.015f, 0.021f, 0.045f, 0.95f);
            _chapters = MakePanel(root, "Chapters", veil, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Transform ch = _chapters.transform;
            MakeLabel(ch, "关卡练习", 34, Color.white, TextAnchor.MiddleLeft, new Vector2(0.153f, 0.793f), new Vector2(0.70f, 0.90f));
            MakeLabel(ch, "可从任意一战开始练习，连战进度和结局记录保持不变。", 17, gold, TextAnchor.MiddleLeft,
                new Vector2(0.153f, 0.712f), new Vector2(0.90f, 0.79f));
            for (int i = 0; i < ShinjukuRounds.Count; ++i)
            {
                int n = i + 1;
                float x = 0.154f + i % 3 * 0.236f, y = 0.59f - i / 3 * 0.12f;
                MakeMenuBtn(ch, n.ToString("00") + "     " + ShinjukuRounds.Name(n), new Color(0.12f, 0.15f, 0.22f), gold,
                    new Vector2(x, y), new Vector2(x + 0.218f, y + 0.096f), () => RequestRound(n, true), 18);
            }
            MakePlainBtn(ch, "返回    Esc", red, new Vector2(0.154f, 0.10f), new Vector2(0.37f, 0.18f), () => _chapters.SetActive(false), 17);
            _chapters.SetActive(false);

            _newRunPrompt = MakePanel(root, "ConfirmNewCampaign", veil, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Transform prompt = _newRunPrompt.transform;
            MakeLabel(prompt, "从第一战重新开始？", 32, Color.white, TextAnchor.MiddleCenter, new Vector2(0.15f, 0.59f), new Vector2(0.85f, 0.73f));
            MakeLabel(prompt, "将覆盖当前关卡存档，已达成的结局会保留。", 17, gold, TextAnchor.MiddleCenter, new Vector2(0.15f, 0.47f), new Vector2(0.85f, 0.58f));
            MakePlainBtn(prompt, "取消", normal, new Vector2(0.30f, 0.32f), new Vector2(0.49f, 0.414f), () => _newRunPrompt.SetActive(false), 18);
            MakePlainBtn(prompt, "重新开始", red, new Vector2(0.51f, 0.32f), new Vector2(0.70f, 0.414f), () => RequestRound(1, false), 18);
            _newRunPrompt.SetActive(false);
            _loadingView = MakePanel(_canvas.transform, "Loading", veil, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            _loadingLabel = MakeLabel(_loadingView.transform, "", 20, gold, TextAnchor.MiddleCenter, new Vector2(0.02f, 0.44f), new Vector2(0.98f, 0.56f));
            _loadingView.SetActive(false);
        }

        private static Texture2D CreateHorizontalFadeTexture()
        {
            int w = 256, h = 4;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            for (int x = 0; x < w; x++)
            {
                float u = x / (float)(w - 1);
                float a = (1f - Mathf.SmoothStep(0f, 1f, u)) * 0.90f;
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
                new Vector2(0.06f, 0.13f), new Vector2(0.263f, 0.20f), () =>
                {
                    _keybinds.invertMouseX = !_keybinds.invertMouseX;
                    _keybinds.Save();
                    RefreshSettingsVisuals();
                }, 13);
            _invXLbl = ix.GetComponentInChildren<Text>();

            GameObject iy = MakePlainBtn(card.transform, "垂直反转: 关", new Color(0.22f, 0.18f, 0.30f),
                new Vector2(0.284f, 0.13f), new Vector2(0.487f, 0.20f), () =>
                {
                    _keybinds.invertMouseY = !_keybinds.invertMouseY;
                    _keybinds.Save();
                    RefreshSettingsVisuals();
                }, 13);
            _invYLbl = iy.GetComponentInChildren<Text>();

            _assistLabel = MakePlainBtn(card.transform, "", new Color(0.26f, 0.16f, 0.21f),
                new Vector2(0.508f, 0.13f), new Vector2(0.711f, 0.20f), () => ToggleOption("sj_assist"), 13).GetComponentInChildren<Text>();
            _calmLabel = MakePlainBtn(card.transform, "", new Color(0.22f, 0.18f, 0.30f),
                new Vector2(0.732f, 0.13f), new Vector2(0.94f, 0.20f), () => ToggleOption("sj_calm"), 13).GetComponentInChildren<Text>();
            MakePlainBtn(card.transform, "完 成", new Color(0.76f, 0.20f, 0.24f),
                new Vector2(0.32f, 0.03f), new Vector2(0.68f, 0.105f), CloseSettings, 16);

            _settingsModal.SetActive(false);
            RefreshSettingsVisuals();
        }

        private void ToggleOption(string id)
        {
            PlayerPrefs.SetInt(id, PlayerPrefs.GetInt(id, 0) == 1 ? 0 : 1);
            RefreshSettingsVisuals();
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
            if (_assistLabel != null) _assistLabel.text = PlayerPrefs.GetInt("sj_assist", 0) == 1 ? "难度   辅助" : "难度   标准";
            if (_calmLabel != null) _calmLabel.text = PlayerPrefs.GetInt("sj_calm", 0) == 1 ? "减震弱闪   开" : "减震弱闪   关";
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

        private Text MakeLabel(Transform parent, string text, int size, Color col, TextAnchor align, Vector2 aMin, Vector2 aMax)
        {
            GameObject go = new GameObject("Lbl");
            go.transform.SetParent(parent, false);
            Text t = go.AddComponent<Text>();
            t.font = _uiFont; t.text = text; t.fontSize = size; t.color = col;
            t.alignment = align; t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            RectTransform rt = t.rectTransform;
            rt.anchorMin = aMin; rt.anchorMax = aMax;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            return t;
        }

        private void AddOutline(GameObject go, Color col, Vector2 dist)
        {
            Outline ol = go.AddComponent<Outline>();
            ol.effectColor = col; ol.effectDistance = dist;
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
            Text t = MakeLabel(go.transform, label, fontSize, Color.white, TextAnchor.MiddleLeft, new Vector2(0.06f, 0f), new Vector2(0.96f, 1f));
            AddOutline(t.gameObject, new Color(0f, 0f, 0f, 0.8f), new Vector2(1.2f, -1.2f));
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

            MakePanel(go.transform, "Bg", new Color(0.18f, 0.14f, 0.24f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).GetComponent<Image>().raycastTarget = true;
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
