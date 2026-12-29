// Dedicated programmatic UGUI for the 《咒术回战》新宿决战 Easter Egg mode:
// Title top-right rotating Mahoraga Wheel icon, 12/24 black intro screen, 1s Purple dodge alert,
// Sukuna + Shikigami HP, Mahoraga Adaptation Bar, Gojo Boss Bar with Infinity badge,
// 7-slot Skill Bar, dramatic chant subtitles, Unlimited Void clash/stun overlays,
// Finale 「龙鳞、反发、成双之流星」 button, Pause & Victory/Defeat modals.
using System;
using UnityEngine;
using UnityEngine.UI;
using WarGod.Core;

namespace WarGod.Runtime
{
    public class ShinjukuUI : MonoBehaviour
    {
        private Font _font;
        private GameObject _titleBtnGo;
        private RectTransform _titleWheelRt;
        private GameObject _root;

        private Image _flashPurpleImg, _flashRedImg, _flashWhiteImg, _worldSlashLineImg, _heartCatchOverlay;
        private GameObject _introBlackPanel;
        private Text _introBlackLbl;

        private GameObject _openingAlertBox;
        private Text _openingAlertLbl;
        private RectTransform _openingAlertFill;

        private GameObject _hudRoot;
        private Text _sukunaNameLbl, _sukunaHpLbl, _sukunaCeLbl, _mahoHpLbl, _agitoHpLbl;
        private RectTransform _sukunaHpFill, _sukunaHpLag, _sukunaCeFill, _sukunaCeLag, _mahoHpFill, _agitoHpFill;
        private Image _sukunaCeFillImg;
        private GameObject _mahoMiniBox, _agitoMiniBox, _lightningBox, _chantBox, _heianBannerBox;
        private Text _lightningLbl, _chantLbl;
        private RectTransform _chantFill;

        private GameObject _adaptBox, _adaptHintBox;
        private RectTransform _adaptFill, _adaptWheelRt;
        private Text _adaptLbl;

        private GameObject _gojoBarBox;
        private Text _gojoNameLbl, _gojoStateBadge, _gojoHpLbl;
        private RectTransform _gojoHpFill, _gojoHpLag;
        private Image _gojoBarBgImg;

        // Round 3/4 Dual-Boss second bar, shared alert banner & Deadly Sentencing trial modal
        private GameObject _r3SecondBarBox, _execWarnBox, _trialModal;
        private Image _r3SecondBarBgImg;
        private Text _r3SecondNameLbl, _r3SecondStateBadge, _r3SecondHpLbl, _execWarnLbl;
        private RectTransform _r3SecondHpFill, _r3SecondHpLag;
        private Text _trialTimerLbl;
        private RectTransform _trialTimerFill;

        private readonly Image[] _skBorders = new Image[9];
        private readonly RectTransform[] _skMasks = new RectTransform[9];
        private readonly Text[] _skCdLbls = new Text[9];
        private readonly Text[] _skSubLbls = new Text[9];
        private readonly Text[] _skKeyLbls = new Text[9];
        private readonly Text[] _skNameLbls = new Text[9];
        private RectTransform _skBarRt;
        private int _skBarLayoutMode = -1; // 0=Meguna8, 1=Heian7, 2=Round4HeianHwb8, 3=MarvelSpidey7
        private GameObject _phoneMsgPanel;

        private GameObject _subtitleBox;
        private Text _subtitleLbl;
        private Image _subtitleAccent;
        private GameObject _kashimoPlaqueRight, _kashimoPlaqueLeft;

        private GameObject _uvClashBox, _uvStunOverlay;
        private Text _uvClashLbl, _uvStunLbl;
        private RectTransform _uvClashFill;

        private GameObject _toastBox, _camBtnBox, _cursorHintBox;
        private Text _toastLbl, _camBtnLbl, _lockBtnLbl;
        private float _toastTimer;

        private GameObject _worldSlashBtnGo;
        private Image _worldSlashBtnImg;

        private GameObject _pauseModal, _endModal;
        private Text _endTitleLbl, _endSubLbl, _pauseInvXLbl;
        private Slider _slMaster, _slBgm, _slSfx;

        private class FloatItem
        {
            public bool active;
            public Text lbl;
            public Vector3 worldPos;
            public Color baseColor;
            public float t, dur;
        }
        private readonly FloatItem[] _floatPool = new FloatItem[18];
        private int _floatCursor;

        public Action onEnterShinjuku;
        public Action onWorldSlash;
        public Action onTogglePause;
        public Action onToggleFps;
        public Action onToggleLock;
        public Action onRestart;
        public Action onExitTitle;
        public Action onPreviewKashimo;
        public Action onPreviewYujiHiguruma;
        public Action onPreviewYutaYuji;
        public Action onPreviewMaki;
        public Action onPreviewKusakabe;
        public Action onPreviewMiguelLarue;
        public Action onPreviewAwakenedYuji;
        public Action onPreviewTodoYuji;
        public Action onPreviewYujo;
        public Action onPreviewAngel;
        public Action onPreviewYujiDomain;
        public Action onPreviewMarvel;
        public Action onToggleInvertMouseX;
        public Action<int> onTrialChoice;
        public Action<float, float, float> onVolumesChanged;

        public void Init(Transform canvasTransform, Font font, AudioManager audio)
        {
            _font = font;
            Sprite wheelSp = ShinjukuModels.CreateMahoragaWheelSprite();

            // 1. Title Screen Top-Right Rotating Mahoraga Wheel Easter Egg Button
            _titleBtnGo = new GameObject("ShinjukuEasterEggBtn");
            _titleBtnGo.transform.SetParent(canvasTransform, false);
            RectTransform tRt = _titleBtnGo.AddComponent<RectTransform>();
            tRt.anchorMin = new Vector2(1f, 1f); tRt.anchorMax = new Vector2(1f, 1f);
            tRt.pivot = new Vector2(1f, 1f);
            tRt.anchoredPosition = new Vector2(-18f, -16f);
            tRt.sizeDelta = new Vector2(88f, 102f);

            Image tBg = _titleBtnGo.AddComponent<Image>();
            tBg.color = new Color(0.08f, 0.05f, 0.12f, 0.72f);
            Button tBtn = _titleBtnGo.AddComponent<Button>();
            tBtn.onClick.AddListener(delegate { onEnterShinjuku?.Invoke(); });

            GameObject wGo = new GameObject("MahoragaWheelIcon");
            wGo.transform.SetParent(_titleBtnGo.transform, false);
            Image wImg = wGo.AddComponent<Image>();
            wImg.sprite = wheelSp;
            wImg.preserveAspect = true;
            wImg.raycastTarget = false;
            _titleWheelRt = wImg.GetComponent<RectTransform>();
            _titleWheelRt.anchorMin = new Vector2(0.5f, 1f); _titleWheelRt.anchorMax = new Vector2(0.5f, 1f);
            _titleWheelRt.pivot = new Vector2(0.5f, 0.5f);
            _titleWheelRt.anchoredPosition = new Vector2(0f, -41f);
            _titleWheelRt.sizeDelta = new Vector2(68f, 68f);

            MakeLabel(_titleBtnGo.transform, "新宿决战", 12, new Color(1f, 0.88f, 0.42f), TextAnchor.MiddleCenter,
                new Vector2(0f, 0f), new Vector2(1f, 0.22f));

            // 2. Main Shinjuku UI Root (hidden when inactive)
            _root = new GameObject("ShinjukuUIRoot");
            _root.transform.SetParent(canvasTransform, false);
            RectTransform rRt = _root.AddComponent<RectTransform>();
            rRt.anchorMin = Vector2.zero; rRt.anchorMax = Vector2.one; rRt.offsetMin = Vector2.zero; rRt.offsetMax = Vector2.zero;

            // Full-screen juice overlays
            _flashPurpleImg = MakeFullImg(_root.transform, "FlashPurple", new Color(0.68f, 0.16f, 1.0f, 0f));
            _flashRedImg = MakeFullImg(_root.transform, "FlashRed", new Color(0.95f, 0.08f, 0.14f, 0f));
            _flashWhiteImg = MakeFullImg(_root.transform, "FlashWhite", new Color(1f, 0.98f, 1f, 0f));
            _heartCatchOverlay = MakeFullImg(_root.transform, "HeartCatchOverlay", new Color(1f, 0.30f, 0.66f, 0f));

            GameObject wsLine = new GameObject("WorldSlashLine");
            wsLine.transform.SetParent(_root.transform, false);
            _worldSlashLineImg = wsLine.AddComponent<Image>();
            _worldSlashLineImg.raycastTarget = false;
            _worldSlashLineImg.color = new Color(1f, 1f, 1f, 0f);
            RectTransform wslRt = _worldSlashLineImg.GetComponent<RectTransform>();
            wslRt.anchorMin = new Vector2(0.5f, 0.5f); wslRt.anchorMax = new Vector2(0.5f, 0.5f);
            wslRt.sizeDelta = new Vector2(2400f, 18f);
            wslRt.localEulerAngles = new Vector3(0f, 0f, -14f);

            // Black Intro Overlay ("时间很快来到12月24号")
            _introBlackPanel = MakePanel(_root.transform, "IntroBlackPanel", new Color(0f, 0f, 0f, 1f),
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            _introBlackPanel.GetComponent<Image>().raycastTarget = false;
            _introBlackLbl = MakeLabel(_introBlackPanel.transform, "时间很快来到12月24号", 40, new Color(0.98f, 0.93f, 0.80f),
                TextAnchor.MiddleCenter, new Vector2(0.08f, 0.35f), new Vector2(0.92f, 0.65f));
            _introBlackPanel.SetActive(false);

            // Combat HUD
            _hudRoot = new GameObject("ShinjukuHUD");
            _hudRoot.transform.SetParent(_root.transform, false);
            RectTransform hrRt = _hudRoot.AddComponent<RectTransform>();
            hrRt.anchorMin = Vector2.zero; hrRt.anchorMax = Vector2.one; hrRt.offsetMin = Vector2.zero; hrRt.offsetMax = Vector2.zero;

            // Top-Left: Sukuna HP + Cursed Energy Bar + Mahoraga & Agito mini bars
            GameObject skCard = MakePanel(_hudRoot.transform, "SukunaCard", new Color(0.08f, 0.03f, 0.06f, 0.84f),
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(18f, -134f), new Vector2(356f, -16f));
            skCard.GetComponent<Image>().raycastTarget = false;
            _sukunaNameLbl = MakeLabel(skCard.transform, "两面宿傩 · 十影受肉", 14, new Color(1f, 0.84f, 0.56f), TextAnchor.MiddleLeft,
                new Vector2(0.04f, 0.70f), new Vector2(0.96f, 0.96f));
            GameObject sTrack = MakePanel(skCard.transform, "Track", new Color(0.14f, 0.04f, 0.06f),
                new Vector2(0.04f, 0.39f), new Vector2(0.96f, 0.67f), Vector2.zero, Vector2.zero);
            sTrack.GetComponent<Image>().raycastTarget = false;
            _sukunaHpLag = MakePanel(sTrack.transform, "Lag", new Color(1f, 0.92f, 0.72f, 0.45f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).GetComponent<RectTransform>();
            _sukunaHpLag.GetComponent<Image>().raycastTarget = false;
            _sukunaHpFill = MakePanel(sTrack.transform, "Fill", new Color(0.90f, 0.14f, 0.22f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).GetComponent<RectTransform>();
            _sukunaHpFill.GetComponent<Image>().raycastTarget = false;
            _sukunaHpLbl = MakeLabel(sTrack.transform, "1000 / 1000", 13, Color.white, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one);

            // Cursed Energy (咒力) bar (1000 required for Malevolent Shrine, -150/s, +25 slash, -300 RCT)
            GameObject ceTrack = MakePanel(skCard.transform, "CeTrack", new Color(0.06f, 0.05f, 0.14f),
                new Vector2(0.04f, 0.08f), new Vector2(0.96f, 0.33f), Vector2.zero, Vector2.zero);
            ceTrack.GetComponent<Image>().raycastTarget = false;
            _sukunaCeLag = MakePanel(ceTrack.transform, "CeLag", new Color(0.78f, 0.90f, 1f, 0.42f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).GetComponent<RectTransform>();
            _sukunaCeLag.GetComponent<Image>().raycastTarget = false;
            GameObject ceFillGo = MakePanel(ceTrack.transform, "CeFill", new Color(0.30f, 0.62f, 1.0f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            _sukunaCeFill = ceFillGo.GetComponent<RectTransform>();
            _sukunaCeFillImg = ceFillGo.GetComponent<Image>();
            _sukunaCeFillImg.raycastTarget = false;
            _sukunaCeLbl = MakeLabel(ceTrack.transform, "咒力 1000 / 1000（满咒力可开御厨子）", 11, Color.white, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one);

            _mahoMiniBox = MakePanel(_hudRoot.transform, "MahoMini", new Color(0.08f, 0.08f, 0.10f, 0.78f),
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(18f, -172f), new Vector2(280f, -140f));
            _mahoMiniBox.GetComponent<Image>().raycastTarget = false;
            GameObject mt = MakePanel(_mahoMiniBox.transform, "T", new Color(0.12f, 0.12f, 0.14f), new Vector2(0.04f, 0.14f), new Vector2(0.96f, 0.42f), Vector2.zero, Vector2.zero);
            mt.GetComponent<Image>().raycastTarget = false;
            _mahoHpFill = MakePanel(mt.transform, "F", new Color(0.95f, 0.80f, 0.28f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).GetComponent<RectTransform>();
            _mahoHpFill.GetComponent<Image>().raycastTarget = false;
            _mahoHpLbl = MakeLabel(_mahoMiniBox.transform, "魔虚罗 · +10%/秒", 11, new Color(1f, 0.90f, 0.52f), TextAnchor.MiddleLeft, new Vector2(0.04f, 0.46f), new Vector2(0.96f, 0.98f));
            _mahoMiniBox.SetActive(false);

            _agitoMiniBox = MakePanel(_hudRoot.transform, "AgitoMini", new Color(0.06f, 0.10f, 0.10f, 0.78f),
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(18f, -208f), new Vector2(280f, -176f));
            _agitoMiniBox.GetComponent<Image>().raycastTarget = false;
            GameObject at = MakePanel(_agitoMiniBox.transform, "T", new Color(0.10f, 0.14f, 0.14f), new Vector2(0.04f, 0.14f), new Vector2(0.96f, 0.42f), Vector2.zero, Vector2.zero);
            at.GetComponent<Image>().raycastTarget = false;
            _agitoHpFill = MakePanel(at.transform, "F", new Color(0.28f, 0.92f, 0.65f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).GetComponent<RectTransform>();
            _agitoHpFill.GetComponent<Image>().raycastTarget = false;
            _agitoHpLbl = MakeLabel(_agitoMiniBox.transform, "嵌合兽·颚吐 · +5%/s · 宿傩+1%/s", 11, new Color(0.60f, 1f, 0.85f), TextAnchor.MiddleLeft, new Vector2(0.04f, 0.46f), new Vector2(0.96f, 0.98f));
            _agitoMiniBox.SetActive(false);

            // Lightning Stacks / Paralysis / Output / HWB Pill (widened for Round 4)
            _lightningBox = MakePanel(_hudRoot.transform, "LightningStatus", new Color(0.08f, 0.14f, 0.22f, 0.86f),
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(18f, -172f), new Vector2(396f, -140f));
            _lightningBox.GetComponent<Image>().raycastTarget = false;
            _lightningLbl = MakeLabel(_lightningBox.transform, "⚡ 雷电印记 0 / 5", 12, new Color(0.55f, 0.95f, 1f), TextAnchor.MiddleCenter, Vector2.zero, Vector2.one);
            _lightningBox.SetActive(false);

            // [Z] World Slash 2-second Chant Bar
            _chantBox = MakePanel(_hudRoot.transform, "WorldSlashChant", new Color(0.18f, 0.03f, 0.06f, 0.92f),
                new Vector2(0.5f, 0.26f), new Vector2(0.5f, 0.26f), new Vector2(-260f, -26f), new Vector2(260f, 26f));
            _chantBox.GetComponent<Image>().raycastTarget = false;
            _chantLbl = MakeLabel(_chantBox.transform, "世界斩吟唱中 (2.0s) — 无法操控且可受击！", 15, new Color(1f, 0.88f, 0.45f), TextAnchor.MiddleCenter, new Vector2(0.02f, 0.36f), new Vector2(0.98f, 0.96f));
            GameObject chTr = MakePanel(_chantBox.transform, "Tr", new Color(0.08f, 0.02f, 0.03f), new Vector2(0.04f, 0.12f), new Vector2(0.96f, 0.32f), Vector2.zero, Vector2.zero);
            chTr.GetComponent<Image>().raycastTarget = false;
            _chantFill = MakePanel(chTr.transform, "F", new Color(1f, 0.26f, 0.32f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).GetComponent<RectTransform>();
            _chantFill.GetComponent<Image>().raycastTarget = false;
            _chantBox.SetActive(false);

            // Heroic Transformation Banner: 「原身，启动！」
            _heianBannerBox = MakePanel(_root.transform, "HeianBanner", new Color(0.16f, 0.02f, 0.04f, 0.86f),
                new Vector2(0f, 0.40f), new Vector2(1f, 0.60f), Vector2.zero, Vector2.zero);
            _heianBannerBox.GetComponent<Image>().raycastTarget = false;
            MakeLabel(_heianBannerBox.transform, "原身，启动！", 58, new Color(1f, 0.86f, 0.34f), TextAnchor.MiddleCenter, new Vector2(0f, 0.26f), new Vector2(1f, 0.94f));
            MakeLabel(_heianBannerBox.transform, "两面四手完全体降临 · 清除负面 · 血量翻倍 · 伤害翻倍 · 解锁 [Z] 世界斩", 18, new Color(1f, 0.72f, 0.72f), TextAnchor.MiddleCenter, new Vector2(0f, 0.04f), new Vector2(1f, 0.32f));
            _heianBannerBox.SetActive(false);

            // Top-Center: Mahoraga Adaptation Progress Bar (appears after C summon)
            _adaptHintBox = MakePanel(_hudRoot.transform, "AdaptHint", new Color(0.06f, 0.10f, 0.18f, 0.80f),
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-210f, -52f), new Vector2(210f, -18f));
            _adaptHintBox.GetComponent<Image>().raycastTarget = false;
            MakeLabel(_adaptHintBox.transform, "五条悟「无下限」生效中 · 按 [C] 召唤魔虚罗开始适应", 13, new Color(0.56f, 0.88f, 1f), TextAnchor.MiddleCenter, Vector2.zero, Vector2.one);

            _adaptBox = MakePanel(_hudRoot.transform, "AdaptBox", new Color(0.10f, 0.08f, 0.04f, 0.86f),
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-235f, -66f), new Vector2(235f, -16f));
            _adaptBox.GetComponent<Image>().raycastTarget = false;
            GameObject awGo = new GameObject("AdaptWheel"); awGo.transform.SetParent(_adaptBox.transform, false);
            Image awImg = awGo.AddComponent<Image>(); awImg.sprite = wheelSp; awImg.preserveAspect = true; awImg.raycastTarget = false;
            _adaptWheelRt = awImg.GetComponent<RectTransform>();
            _adaptWheelRt.anchorMin = new Vector2(0f, 0.5f); _adaptWheelRt.anchorMax = new Vector2(0f, 0.5f);
            _adaptWheelRt.anchoredPosition = new Vector2(26f, 0f); _adaptWheelRt.sizeDelta = new Vector2(40f, 40f);
            _adaptLbl = MakeLabel(_adaptBox.transform, "魔虚罗适应进度 0%", 13, new Color(1f, 0.90f, 0.48f), TextAnchor.MiddleCenter, new Vector2(0.12f, 0.48f), new Vector2(0.97f, 0.96f));
            GameObject adTr = MakePanel(_adaptBox.transform, "AdTr", new Color(0.16f, 0.12f, 0.06f), new Vector2(0.12f, 0.14f), new Vector2(0.96f, 0.44f), Vector2.zero, Vector2.zero);
            adTr.GetComponent<Image>().raycastTarget = false;
            _adaptFill = MakePanel(adTr.transform, "AdFill", new Color(1f, 0.80f, 0.22f), Vector2.zero, new Vector2(0f, 1f), Vector2.zero, Vector2.zero).GetComponent<RectTransform>();
            _adaptFill.GetComponent<Image>().raycastTarget = false;
            _adaptBox.SetActive(false);

            // Top-Right buttons (clean spacing with zero overlap)
            _camBtnBox = MakeBtn(_hudRoot.transform, "第三人称 [V]", new Color(0.18f, 0.14f, 0.24f, 0.85f),
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-316f, -52f), new Vector2(-210f, -18f), () => onToggleFps?.Invoke(), 12);
            _camBtnLbl = _camBtnBox.GetComponentInChildren<Text>();
            GameObject lckBtn = MakeBtn(_hudRoot.transform, "锁定:开 [Tab]", new Color(0.16f, 0.20f, 0.28f, 0.85f),
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-204f, -52f), new Vector2(-106f, -18f), () => onToggleLock?.Invoke(), 11);
            _lockBtnLbl = lckBtn.GetComponentInChildren<Text>();
            MakeBtn(_hudRoot.transform, "暂停 [Esc/P]", new Color(0.24f, 0.14f, 0.20f, 0.85f),
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-100f, -52f), new Vector2(-12f, -18f), () => onTogglePause?.Invoke(), 11);

            // Cursor relock prompt
            _cursorHintBox = MakePanel(_hudRoot.transform, "CursorHint", new Color(0.08f, 0.05f, 0.14f, 0.84f),
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-210f, -104f), new Vector2(210f, -74f));
            _cursorHintBox.GetComponent<Image>().raycastTarget = false;
            MakeLabel(_cursorHintBox.transform, "点击画面锁定鼠标控制视角（Esc 暂停）", 13, new Color(1f, 0.92f, 0.56f), TextAnchor.MiddleCenter, Vector2.zero, Vector2.one);
            _cursorHintBox.SetActive(false);

            // Opening 1s Purple dodge warning
            _openingAlertBox = MakePanel(_root.transform, "OpeningAlert", new Color(0.22f, 0.04f, 0.30f, 0.92f),
                new Vector2(0.5f, 0.72f), new Vector2(0.5f, 0.72f), new Vector2(-280f, -34f), new Vector2(280f, 34f));
            _openingAlertBox.GetComponent<Image>().raycastTarget = false;
            _openingAlertLbl = MakeLabel(_openingAlertBox.transform, "危险！200% 虚式·「茈」来袭！立即按 [Shift] 闪避！", 18, new Color(1f, 0.86f, 1f), TextAnchor.MiddleCenter, new Vector2(0.02f, 0.34f), new Vector2(0.98f, 0.96f));
            GameObject oaTr = MakePanel(_openingAlertBox.transform, "Tr", new Color(0.08f, 0.02f, 0.12f), new Vector2(0.04f, 0.10f), new Vector2(0.96f, 0.30f), Vector2.zero, Vector2.zero);
            oaTr.GetComponent<Image>().raycastTarget = false;
            _openingAlertFill = MakePanel(oaTr.transform, "F", new Color(0.86f, 0.32f, 1f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).GetComponent<RectTransform>();
            _openingAlertFill.GetComponent<Image>().raycastTarget = false;
            _openingAlertBox.SetActive(false);

            // Gojo Boss Bar (above skill bar; becomes Higuruma bar in Round 3)
            _gojoBarBox = MakePanel(_hudRoot.transform, "GojoBossBar", new Color(0.05f, 0.06f, 0.12f, 0.84f),
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-340f, 92f), new Vector2(340f, 144f));
            _gojoBarBgImg = _gojoBarBox.GetComponent<Image>();
            _gojoBarBgImg.raycastTarget = false;
            _gojoNameLbl = MakeLabel(_gojoBarBox.transform, "五条悟 · 现代最强咒术师", 15, new Color(0.82f, 0.94f, 1f), TextAnchor.MiddleLeft, new Vector2(0.03f, 0.50f), new Vector2(0.65f, 0.98f));
            _gojoStateBadge = MakeLabel(_gojoBarBox.transform, "[无下限无敌]", 13, new Color(0.45f, 0.90f, 1f), TextAnchor.MiddleRight, new Vector2(0.60f, 0.50f), new Vector2(0.97f, 0.98f));
            GameObject gTr = MakePanel(_gojoBarBox.transform, "GTr", new Color(0.10f, 0.10f, 0.18f), new Vector2(0.03f, 0.12f), new Vector2(0.97f, 0.46f), Vector2.zero, Vector2.zero);
            gTr.GetComponent<Image>().raycastTarget = false;
            _gojoHpLag = MakePanel(gTr.transform, "Lag", new Color(1f, 1f, 1f, 0.45f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).GetComponent<RectTransform>();
            _gojoHpLag.GetComponent<Image>().raycastTarget = false;
            _gojoHpFill = MakePanel(gTr.transform, "Fill", new Color(0.28f, 0.68f, 1f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).GetComponent<RectTransform>();
            _gojoHpFill.GetComponent<Image>().raycastTarget = false;
            _gojoHpLbl = MakeLabel(gTr.transform, "25000 / 25000 (100%)", 12, Color.white, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one);

            // Round 3 stacked second Boss bar (Yuji Itadori above Higuruma)
            _r3SecondBarBox = MakePanel(_hudRoot.transform, "R3SecondBossBar", new Color(0.08f, 0.04f, 0.08f, 0.86f),
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-340f, 148f), new Vector2(340f, 198f));
            _r3SecondBarBgImg = _r3SecondBarBox.GetComponent<Image>();
            _r3SecondBarBgImg.raycastTarget = false;
            _r3SecondNameLbl = MakeLabel(_r3SecondBarBox.transform, "虎杖悠仁 · 灵魂边界打击", 15, new Color(1f, 0.72f, 0.76f), TextAnchor.MiddleLeft, new Vector2(0.03f, 0.50f), new Vector2(0.65f, 0.98f));
            _r3SecondStateBadge = MakeLabel(_r3SecondBarBox.transform, "", 12, new Color(1f, 0.88f, 0.36f), TextAnchor.MiddleRight, new Vector2(0.58f, 0.50f), new Vector2(0.97f, 0.98f));
            GameObject r3Tr = MakePanel(_r3SecondBarBox.transform, "R3Tr", new Color(0.14f, 0.08f, 0.12f), new Vector2(0.03f, 0.12f), new Vector2(0.97f, 0.46f), Vector2.zero, Vector2.zero);
            r3Tr.GetComponent<Image>().raycastTarget = false;
            _r3SecondHpLag = MakePanel(r3Tr.transform, "Lag", new Color(1f, 1f, 1f, 0.45f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).GetComponent<RectTransform>();
            _r3SecondHpLag.GetComponent<Image>().raycastTarget = false;
            _r3SecondHpFill = MakePanel(r3Tr.transform, "Fill", new Color(0.94f, 0.24f, 0.32f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).GetComponent<RectTransform>();
            _r3SecondHpFill.GetComponent<Image>().raycastTarget = false;
            _r3SecondHpLbl = MakeLabel(r3Tr.transform, "22000 / 22000 (100%)", 12, Color.white, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one);
            _r3SecondBarBox.SetActive(false);

            // Shared Top-Center Danger Banner (Executioner's Sword / Jacob's Ladder / Rika Grab)
            _execWarnBox = MakePanel(_hudRoot.transform, "ExecSwordWarn", new Color(0.28f, 0.18f, 0.03f, 0.92f),
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-340f, -54f), new Vector2(340f, -18f));
            _execWarnBox.GetComponent<Image>().raycastTarget = false;
            _execWarnLbl = MakeLabel(_execWarnBox.transform, "⚠ 处刑人之剑生效中！命中扣 80% 生命上限 — [Shift] 闪避或优先击杀日车！", 14, new Color(1f, 0.90f, 0.38f), TextAnchor.MiddleCenter, Vector2.zero, Vector2.one);
            _execWarnBox.SetActive(false);

            // Deadly Sentencing Courtroom 3-choice trial modal
            _trialModal = MakePanel(_root.transform, "DeadlySentencingModal", new Color(0.03f, 0.02f, 0.04f, 0.58f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            GameObject tc = MakePanel(_trialModal.transform, "TrialCard", new Color(0.11f, 0.07f, 0.05f, 0.96f), new Vector2(0.16f, 0.18f), new Vector2(0.84f, 0.72f), Vector2.zero, Vector2.zero);
            MakePanel(tc.transform, "GoldRim", new Color(1f, 0.78f, 0.28f), new Vector2(0f, 0.975f), Vector2.one, Vector2.zero, Vector2.zero).GetComponent<Image>().raycastTarget = false;
            MakeLabel(tc.transform, "「领域展开 · 诛伏赐死」 — 涉谷大规模屠杀罪", 24, new Color(1f, 0.86f, 0.40f), TextAnchor.MiddleCenter, new Vector2(0.04f, 0.80f), new Vector2(0.96f, 0.96f));
            _trialTimerLbl = MakeLabel(tc.transform, "审判官宣判倒计时: 6.0s", 14, new Color(1f, 0.72f, 0.52f), TextAnchor.MiddleCenter, new Vector2(0.04f, 0.70f), new Vector2(0.96f, 0.81f));
            GameObject tTr = MakePanel(tc.transform, "TTr", new Color(0.20f, 0.12f, 0.08f), new Vector2(0.08f, 0.65f), new Vector2(0.92f, 0.70f), Vector2.zero, Vector2.zero);
            tTr.GetComponent<Image>().raycastTarget = false;
            _trialTimerFill = MakePanel(tTr.transform, "Fill", new Color(1f, 0.76f, 0.24f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).GetComponent<RectTransform>();
            _trialTimerFill.GetComponent<Image>().raycastTarget = false;
            MakeBtn(tc.transform, "[1] 「无所谓，快点宣判，我想看那把剑」  （必判没收+死刑 · 获得 4s 伤害+25%）", new Color(0.66f, 0.14f, 0.18f), new Vector2(0.06f, 0.45f), new Vector2(0.94f, 0.59f), Vector2.zero, Vector2.zero, () => onTrialChoice?.Invoke(0), 15);
            MakeBtn(tc.transform, "[2] 「默 秘」  （必没收 · 50% 概率免除死刑 / 50% 处刑人之剑）", new Color(0.18f, 0.34f, 0.54f), new Vector2(0.06f, 0.27f), new Vector2(0.94f, 0.41f), Vector2.zero, Vector2.zero, () => onTrialChoice?.Invoke(1), 15);
            MakeBtn(tc.transform, "[3] 「认 罪」  （必判没收 E/Z 其一 18s + 处刑人之剑）", new Color(0.38f, 0.28f, 0.16f), new Vector2(0.06f, 0.09f), new Vector2(0.94f, 0.23f), Vector2.zero, Vector2.zero, () => onTrialChoice?.Invoke(2), 15);
            _trialModal.SetActive(false);

            // 9-slot Skill Bar template (dynamically shows 8 Meguna / 7 Heian / 8 Round4+HWB!)
            GameObject skBar = MakePanel(_hudRoot.transform, "ShinjukuSkillBar", new Color(0.05f, 0.03f, 0.06f, 0.80f),
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-438f, 10f), new Vector2(438f, 84f));
            skBar.GetComponent<Image>().raycastTarget = false;
            _skBarRt = skBar.GetComponent<RectTransform>();
            string[] keys = { "左键", "右键", "E", "Q", "C", "F", "Shift", "Z", "X" };
            string[] names = { "解", "捌", "灶「开」", "伏魔御厨子", "十种影法术", "反转术式", "闪避", "世界斩", "弥虚葛笼" };
            for (int i = 0; i < 9; i++)
            {
                float x0 = 0.008f + (i % 8) * 0.1235f;
                float x1 = x0 + 0.117f;
                GameObject border = MakePanel(skBar.transform, "Sk_" + i, new Color(0.60f, 0.42f, 0.28f, 0.88f),
                    new Vector2(x0, 0.08f), new Vector2(x1, 0.92f), Vector2.zero, Vector2.zero);
                _skBorders[i] = border.GetComponent<Image>(); _skBorders[i].raycastTarget = false;
                GameObject inner = MakePanel(border.transform, "Bg", new Color(0.11f, 0.07f, 0.12f, 0.96f),
                    Vector2.zero, Vector2.one, new Vector2(2f, 2f), new Vector2(-2f, -2f));
                inner.GetComponent<Image>().raycastTarget = false;
                GameObject mask = MakePanel(inner.transform, "Mask", new Color(0.02f, 0.01f, 0.03f, 0.78f),
                    Vector2.zero, new Vector2(1f, 0f), Vector2.zero, Vector2.zero);
                mask.GetComponent<Image>().raycastTarget = false;
                _skMasks[i] = mask.GetComponent<RectTransform>();
                _skKeyLbls[i] = MakeLabel(inner.transform, "[" + keys[i] + "]", 10, new Color(1f, 0.84f, 0.42f), TextAnchor.UpperLeft, new Vector2(0.04f, 0.66f), new Vector2(0.96f, 0.98f));
                _skNameLbls[i] = MakeLabel(inner.transform, names[i], 13, Color.white, TextAnchor.MiddleCenter, new Vector2(0f, 0.28f), new Vector2(1f, 0.70f));
                _skSubLbls[i] = MakeLabel(inner.transform, "就绪", 10, new Color(0.76f, 0.95f, 0.80f), TextAnchor.LowerCenter, new Vector2(0f, 0.02f), new Vector2(1f, 0.30f));
                _skCdLbls[i] = MakeLabel(inner.transform, "", 16, new Color(1f, 0.56f, 0.36f), TextAnchor.MiddleCenter, Vector2.zero, Vector2.one);
            }
            ApplySkillBarLayout(0);

            // Dramatic Chant Subtitle Banner (widened for long Kashimo entrance narration!)
            _subtitleBox = MakePanel(_root.transform, "SubtitleBox", new Color(0.04f, 0.02f, 0.06f, 0.86f),
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-470f, 152f), new Vector2(470f, 220f));
            _subtitleBox.GetComponent<Image>().raycastTarget = false;
            _subtitleAccent = MakePanel(_subtitleBox.transform, "Accent", new Color(1f, 0.84f, 0.36f, 0.95f),
                new Vector2(0f, 0f), new Vector2(1f, 0.08f), Vector2.zero, Vector2.zero).GetComponent<Image>();
            _subtitleAccent.raycastTarget = false;
            _subtitleLbl = MakeLabel(_subtitleBox.transform, "", 21, Color.white, TextAnchor.MiddleCenter, new Vector2(0.02f, 0.08f), new Vector2(0.98f, 0.98f));
            _subtitleLbl.horizontalOverflow = HorizontalWrapMode.Wrap;
            _subtitleLbl.verticalOverflow = VerticalWrapMode.Overflow;
            _subtitleBox.SetActive(false);

            // Manga-style vertical callout plaques matching JJK Ch. 237 spread!
            _kashimoPlaqueRight = MakePanel(_root.transform, "KashimoPlaqueRight", new Color(0.06f, 0.06f, 0.08f, 0.96f),
                new Vector2(1f, 0.68f), new Vector2(1f, 0.68f), new Vector2(-152f, -92f), new Vector2(-58f, 92f));
            _kashimoPlaqueRight.GetComponent<Image>().raycastTarget = false;
            MakePanel(_kashimoPlaqueRight.transform, "Inner", new Color(0.98f, 0.98f, 0.96f, 0.98f),
                Vector2.zero, Vector2.one, new Vector2(4f, 4f), new Vector2(-4f, -4f)).GetComponent<Image>().raycastTarget = false;
            MakeLabel(_kashimoPlaqueRight.transform, "雷\n神", 42, new Color(0.06f, 0.06f, 0.08f), TextAnchor.MiddleCenter, Vector2.zero, Vector2.one);
            _kashimoPlaqueRight.SetActive(false);

            _kashimoPlaqueLeft = MakePanel(_root.transform, "KashimoPlaqueLeft", new Color(0.06f, 0.06f, 0.08f, 0.96f),
                new Vector2(0f, 0.44f), new Vector2(0f, 0.44f), new Vector2(58f, -138f), new Vector2(152f, 138f));
            _kashimoPlaqueLeft.GetComponent<Image>().raycastTarget = false;
            MakePanel(_kashimoPlaqueLeft.transform, "Inner", new Color(0.98f, 0.98f, 0.96f, 0.98f),
                Vector2.zero, Vector2.one, new Vector2(4f, 4f), new Vector2(-4f, -4f)).GetComponent<Image>().raycastTarget = false;
            MakeLabel(_kashimoPlaqueLeft.transform, "鹿\n紫\n云\n一", 38, new Color(0.06f, 0.06f, 0.08f), TextAnchor.MiddleCenter, Vector2.zero, Vector2.one);
            _kashimoPlaqueLeft.SetActive(false);

            // Unlimited Void 5s Clash Alert
            _uvClashBox = MakePanel(_hudRoot.transform, "UvClashBox", new Color(0.04f, 0.08f, 0.24f, 0.92f),
                new Vector2(0.5f, 0.74f), new Vector2(0.5f, 0.74f), new Vector2(-300f, -36f), new Vector2(300f, 36f));
            _uvClashBox.GetComponent<Image>().raycastTarget = false;
            _uvClashLbl = MakeLabel(_uvClashBox.transform, "无量空处展开！5 秒内按 [Q] 伏魔御厨子对抗！", 18, new Color(0.84f, 0.95f, 1f), TextAnchor.MiddleCenter, new Vector2(0.02f, 0.34f), new Vector2(0.98f, 0.96f));
            GameObject uvTr = MakePanel(_uvClashBox.transform, "Tr", new Color(0.08f, 0.12f, 0.26f), new Vector2(0.04f, 0.10f), new Vector2(0.96f, 0.30f), Vector2.zero, Vector2.zero);
            uvTr.GetComponent<Image>().raycastTarget = false;
            _uvClashFill = MakePanel(uvTr.transform, "F", new Color(0.55f, 0.85f, 1f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).GetComponent<RectTransform>();
            _uvClashFill.GetComponent<Image>().raycastTarget = false;
            _uvClashBox.SetActive(false);

            // Unlimited Void 10s Stun Overlay
            _uvStunOverlay = MakePanel(_hudRoot.transform, "UvStunOverlay", new Color(0.05f, 0.08f, 0.22f, 0.42f),
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            _uvStunOverlay.GetComponent<Image>().raycastTarget = false;
            _uvStunLbl = MakeLabel(_uvStunOverlay.transform, "大脑信息过载 · 无法操作 (10.0s)", 34, new Color(0.86f, 0.96f, 1f), TextAnchor.MiddleCenter, new Vector2(0.1f, 0.45f), new Vector2(0.9f, 0.62f));
            _uvStunOverlay.SetActive(false);

            // Feedback Toast (sits cleanly above dual stacked boss bars!)
            _toastBox = MakePanel(_hudRoot.transform, "ShinjukuToast", new Color(0.16f, 0.06f, 0.10f, 0.90f),
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-260f, 206f), new Vector2(260f, 240f));
            _toastBox.GetComponent<Image>().raycastTarget = false;
            _toastLbl = MakeLabel(_toastBox.transform, "", 15, new Color(1f, 0.90f, 0.48f), TextAnchor.MiddleCenter, Vector2.zero, Vector2.one);
            _toastBox.SetActive(false);

            // Finale Button: 「龙鳞、反发、成双之流星」
            _worldSlashBtnGo = MakePanel(_root.transform, "WorldSlashBtn", new Color(0.10f, 0.02f, 0.04f, 0.96f),
                new Vector2(0.5f, 0.36f), new Vector2(0.5f, 0.36f), new Vector2(-310f, -48f), new Vector2(310f, 48f));
            _worldSlashBtnImg = _worldSlashBtnGo.GetComponent<Image>();
            Button wsBtn = _worldSlashBtnGo.AddComponent<Button>();
            wsBtn.onClick.AddListener(delegate { onWorldSlash?.Invoke(); });
            MakePanel(_worldSlashBtnGo.transform, "RimTop", new Color(1f, 0.24f, 0.32f), new Vector2(0f, 0.94f), Vector2.one, Vector2.zero, Vector2.zero).GetComponent<Image>().raycastTarget = false;
            MakePanel(_worldSlashBtnGo.transform, "RimBot", new Color(1f, 0.24f, 0.32f), Vector2.zero, new Vector2(1f, 0.06f), Vector2.zero, Vector2.zero).GetComponent<Image>().raycastTarget = false;
            MakeLabel(_worldSlashBtnGo.transform, "龙鳞、反发、成双之流星", 28, new Color(1f, 0.92f, 0.80f), TextAnchor.MiddleCenter, new Vector2(0.02f, 0.32f), new Vector2(0.98f, 0.92f));
            MakeLabel(_worldSlashBtnGo.transform, "点击释放空间斩（或按 [R] / [Space]）— 斩断世界", 13, new Color(1f, 0.56f, 0.56f), TextAnchor.MiddleCenter, new Vector2(0.02f, 0.06f), new Vector2(0.98f, 0.36f));
            _worldSlashBtnGo.SetActive(false);

            // Pause Modal
            _pauseModal = MakePanel(_root.transform, "ShinjukuPause", new Color(0.02f, 0.01f, 0.04f, 0.82f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            GameObject pc = MakePanel(_pauseModal.transform, "Card", new Color(0.10f, 0.06f, 0.12f, 0.96f), new Vector2(0.24f, 0.20f), new Vector2(0.76f, 0.80f), Vector2.zero, Vector2.zero);
            MakeLabel(pc.transform, "新宿决战 · 暂 停", 28, new Color(1f, 0.84f, 0.38f), TextAnchor.MiddleCenter, new Vector2(0f, 0.80f), new Vector2(1f, 0.96f));
            _slMaster = MakeSlider(pc.transform, "主音量", 0.71f, audio.volMaster);
            _slBgm = MakeSlider(pc.transform, "BGM", 0.61f, audio.volBgm);
            _slSfx = MakeSlider(pc.transform, "音效", 0.51f, audio.volSfx);
            GameObject invXBtn = MakeBtn(pc.transform, "鼠标水平反转：关（点击切换）", new Color(0.24f, 0.20f, 0.34f),
                new Vector2(0.05f, 0.420f), new Vector2(0.95f, 0.490f), Vector2.zero, Vector2.zero, () => onToggleInvertMouseX?.Invoke(), 13);
            _pauseInvXLbl = invXBtn.GetComponentInChildren<Text>();
            MakeBtn(pc.transform, "鹿紫云一", new Color(0.16f, 0.44f, 0.62f), new Vector2(0.05f, 0.340f), new Vector2(0.265f, 0.402f), Vector2.zero, Vector2.zero, () => onPreviewKashimo?.Invoke(), 11);
            MakeBtn(pc.transform, "虎杖 & 日车", new Color(0.56f, 0.18f, 0.24f), new Vector2(0.278f, 0.340f), new Vector2(0.493f, 0.402f), Vector2.zero, Vector2.zero, () => onPreviewYujiHiguruma?.Invoke(), 11);
            MakeBtn(pc.transform, "虎杖 & 乙骨", new Color(0.58f, 0.22f, 0.46f), new Vector2(0.507f, 0.340f), new Vector2(0.722f, 0.402f), Vector2.zero, Vector2.zero, () => onPreviewYutaYuji?.Invoke(), 11);
            MakeBtn(pc.transform, "禅院真希", new Color(0.16f, 0.40f, 0.34f), new Vector2(0.735f, 0.340f), new Vector2(0.95f, 0.402f), Vector2.zero, Vector2.zero, () => onPreviewMaki?.Invoke(), 11);
            MakeBtn(pc.transform, "日下部笃也", new Color(0.20f, 0.34f, 0.52f), new Vector2(0.05f, 0.268f), new Vector2(0.265f, 0.330f), Vector2.zero, Vector2.zero, () => onPreviewKusakabe?.Invoke(), 11);
            MakeBtn(pc.transform, "米格尔 & 拉鲁", new Color(0.54f, 0.34f, 0.12f), new Vector2(0.278f, 0.268f), new Vector2(0.493f, 0.330f), Vector2.zero, Vector2.zero, () => onPreviewMiguelLarue?.Invoke(), 11);
            MakeBtn(pc.transform, "觉醒虎杖 & 胀相", new Color(0.62f, 0.12f, 0.20f), new Vector2(0.507f, 0.268f), new Vector2(0.722f, 0.330f), Vector2.zero, Vector2.zero, () => onPreviewAwakenedYuji?.Invoke(), 11);
            MakeBtn(pc.transform, "东堂葵 & 虎杖", new Color(0.14f, 0.44f, 0.58f), new Vector2(0.735f, 0.268f), new Vector2(0.95f, 0.330f), Vector2.zero, Vector2.zero, () => onPreviewTodoYuji?.Invoke(), 11);
            MakeBtn(pc.transform, "骨条悟 (第10战)", new Color(0.34f, 0.20f, 0.60f), new Vector2(0.05f, 0.212f), new Vector2(0.265f, 0.266f), Vector2.zero, Vector2.zero, () => onPreviewYujo?.Invoke(), 11);
            MakeBtn(pc.transform, "天使 (第11战)", new Color(0.66f, 0.48f, 0.14f), new Vector2(0.278f, 0.212f), new Vector2(0.493f, 0.266f), Vector2.zero, Vector2.zero, () => onPreviewAngel?.Invoke(), 11);
            MakeBtn(pc.transform, "神秘农家乐 (12)", new Color(0.20f, 0.46f, 0.66f), new Vector2(0.507f, 0.212f), new Vector2(0.722f, 0.266f), Vector2.zero, Vector2.zero, () => onPreviewYujiDomain?.Invoke(), 11);
            MakeBtn(pc.transform, "漫威联动 (彩蛋)", new Color(0.82f, 0.18f, 0.22f), new Vector2(0.735f, 0.212f), new Vector2(0.95f, 0.266f), Vector2.zero, Vector2.zero, () => onPreviewMarvel?.Invoke(), 11);
            MakeBtn(pc.transform, "继续战斗 [Esc]", new Color(0.84f, 0.36f, 0.12f), new Vector2(0.06f, 0.05f), new Vector2(0.36f, 0.17f), Vector2.zero, Vector2.zero, () => onTogglePause?.Invoke(), 15);
            MakeBtn(pc.transform, "重新决战", new Color(0.34f, 0.22f, 0.52f), new Vector2(0.38f, 0.05f), new Vector2(0.64f, 0.17f), Vector2.zero, Vector2.zero, () => onRestart?.Invoke(), 15);
            MakeBtn(pc.transform, "返回标题", new Color(0.56f, 0.16f, 0.22f), new Vector2(0.66f, 0.05f), new Vector2(0.94f, 0.17f), Vector2.zero, Vector2.zero, () => onExitTitle?.Invoke(), 15);
            _pauseModal.SetActive(false);

            // Marvel Crossover Smartphone Incoming Message Card (sits cleanly above subtitle on the right half!)
            _phoneMsgPanel = MakePanel(_root.transform, "MarvelPhoneMsg", new Color(0.06f, 0.08f, 0.14f, 0.96f),
                new Vector2(0.56f, 0.33f), new Vector2(0.94f, 0.84f), Vector2.zero, Vector2.zero);
            _phoneMsgPanel.GetComponent<Image>().raycastTarget = false;
            MakePanel(_phoneMsgPanel.transform, "PhoneRim", new Color(0.32f, 0.68f, 1f, 0.95f),
                new Vector2(0f, 0.985f), Vector2.one, Vector2.zero, Vector2.zero).GetComponent<Image>().raycastTarget = false;
            MakePanel(_phoneMsgPanel.transform, "PhoneScreen", new Color(0.11f, 0.15f, 0.24f, 1f),
                new Vector2(0.05f, 0.06f), new Vector2(0.95f, 0.92f), Vector2.zero, Vector2.zero).GetComponent<Image>().raycastTarget = false;
            MakeLabel(_phoneMsgPanel.transform, "📱 多元宇宙紧急消息 · 23:59", 14, new Color(0.56f, 0.86f, 1f), TextAnchor.MiddleCenter,
                new Vector2(0.08f, 0.76f), new Vector2(0.92f, 0.90f));
            GameObject bubble = MakePanel(_phoneMsgPanel.transform, "Bubble", new Color(0.98f, 0.96f, 0.92f, 1f),
                new Vector2(0.10f, 0.34f), new Vector2(0.90f, 0.68f), Vector2.zero, Vector2.zero);
            bubble.GetComponent<Image>().raycastTarget = false;
            Text msgTxt = MakeLabel(bubble.transform, "我不行了，\n接下来靠你了", 28, new Color(0.12f, 0.10f, 0.14f), TextAnchor.MiddleCenter,
                new Vector2(0.06f, 0.06f), new Vector2(0.94f, 0.94f));
            msgTxt.fontStyle = FontStyle.Bold;
            MakeLabel(_phoneMsgPanel.transform, "来自：宿主 / 五条悟群聊 · 按 [Space] 跳过", 12, new Color(0.76f, 0.82f, 0.94f), TextAnchor.MiddleCenter,
                new Vector2(0.08f, 0.10f), new Vector2(0.92f, 0.24f));
            _phoneMsgPanel.SetActive(false);

            // Victory / Defeat Modal
            _endModal = MakePanel(_root.transform, "ShinjukuEnd", new Color(0.02f, 0.01f, 0.04f, 0.84f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            GameObject ec = MakePanel(_endModal.transform, "Card", new Color(0.10f, 0.05f, 0.10f, 0.96f), new Vector2(0.24f, 0.24f), new Vector2(0.76f, 0.76f), Vector2.zero, Vector2.zero);
            _endTitleLbl = MakeLabel(ec.transform, "", 38, new Color(1f, 0.86f, 0.38f), TextAnchor.MiddleCenter, new Vector2(0.04f, 0.58f), new Vector2(0.96f, 0.88f));
            _endSubLbl = MakeLabel(ec.transform, "", 18, Color.white, TextAnchor.MiddleCenter, new Vector2(0.06f, 0.34f), new Vector2(0.94f, 0.58f));
            MakeBtn(ec.transform, "再战新宿", new Color(0.84f, 0.32f, 0.14f), new Vector2(0.14f, 0.10f), new Vector2(0.46f, 0.26f), Vector2.zero, Vector2.zero, () => onRestart?.Invoke(), 16);
            MakeBtn(ec.transform, "返回标题", new Color(0.32f, 0.26f, 0.38f), new Vector2(0.54f, 0.10f), new Vector2(0.86f, 0.26f), Vector2.zero, Vector2.zero, () => onExitTitle?.Invoke(), 16);
            _endModal.SetActive(false);

            // Pooled floating damage / status combat texts (18 slots)
            for (int i = 0; i < _floatPool.Length; i++)
            {
                GameObject fg = new GameObject("FloatTxt_" + i);
                fg.transform.SetParent(_hudRoot.transform, false);
                Text ft = fg.AddComponent<Text>();
                ft.font = _font;
                ft.fontSize = 22;
                ft.fontStyle = FontStyle.Bold;
                ft.alignment = TextAnchor.MiddleCenter;
                ft.raycastTarget = false;
                ft.horizontalOverflow = HorizontalWrapMode.Overflow;
                ft.verticalOverflow = VerticalWrapMode.Overflow;
                Outline ol = fg.AddComponent<Outline>();
                ol.effectColor = new Color(0f, 0f, 0f, 0.88f);
                ol.effectDistance = new Vector2(1.5f, -1.5f);
                RectTransform frt = ft.GetComponent<RectTransform>();
                frt.anchorMin = new Vector2(0.5f, 0.5f);
                frt.anchorMax = new Vector2(0.5f, 0.5f);
                frt.sizeDelta = new Vector2(220f, 40f);
                fg.SetActive(false);
                _floatPool[i] = new FloatItem { active = false, lbl = ft };
            }

            _root.SetActive(false);
        }

        public void SetTitleButtonVisible(bool visible)
        {
            if (_titleBtnGo != null) _titleBtnGo.SetActive(visible);
            if (visible && _titleWheelRt != null)
                _titleWheelRt.Rotate(0f, 0f, -24f * Time.unscaledDeltaTime);
        }

        public void SetActive(bool active)
        {
            if (_root != null)
            {
                _root.SetActive(active);
                if (active) _root.transform.SetAsLastSibling();
            }
            if (active && _titleBtnGo != null) _titleBtnGo.SetActive(false);
            if (!active) ClearFloatTexts();
        }

        public void ClearFloatTexts()
        {
            for (int i = 0; i < _floatPool.Length; i++)
            {
                if (_floatPool[i] != null)
                {
                    _floatPool[i].active = false;
                    if (_floatPool[i].lbl != null) _floatPool[i].lbl.gameObject.SetActive(false);
                }
            }
        }

        public void SpawnFloatText(Vector3 worldPos, string text, Color color, int fontSize = 22)
        {
            FloatItem fi = _floatPool[_floatCursor];
            _floatCursor = (_floatCursor + 1) % _floatPool.Length;
            if (fi == null || fi.lbl == null) return;
            fi.active = true;
            fi.t = 0f;
            fi.dur = 0.95f;
            fi.worldPos = worldPos + new Vector3(UnityEngine.Random.Range(-0.75f, 0.75f), UnityEngine.Random.Range(0.0f, 0.45f), 0f);
            fi.baseColor = color;
            fi.lbl.text = text;
            fi.lbl.fontSize = fontSize;
            fi.lbl.color = color;
            fi.lbl.rectTransform.localScale = Vector3.one * 1.32f;
            fi.lbl.gameObject.SetActive(true);
        }

        public void TickFloatTexts(Camera cam, float dt)
        {
            if (cam == null || _root == null || !_root.activeSelf) return;
            RectTransform cRt = _root.GetComponent<RectTransform>();
            for (int i = 0; i < _floatPool.Length; i++)
            {
                FloatItem fi = _floatPool[i];
                if (fi == null || !fi.active) continue;
                fi.t += dt;
                if (fi.t >= fi.dur)
                {
                    fi.active = false;
                    fi.lbl.gameObject.SetActive(false);
                    continue;
                }
                fi.worldPos += Vector3.up * (1.6f * dt);
                Vector3 sp = cam.WorldToScreenPoint(fi.worldPos);
                if (sp.z <= 0.1f)
                {
                    fi.lbl.enabled = false;
                    continue;
                }
                fi.lbl.enabled = true;
                Vector2 localPt;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(cRt, sp, null, out localPt);
                fi.lbl.rectTransform.anchoredPosition = localPt;
                float u = fi.t / fi.dur;
                float sc = u < 0.18f ? Mathf.Lerp(1.32f, 1.0f, u / 0.18f) : 1.0f;
                fi.lbl.rectTransform.localScale = Vector3.one * sc;
                Color c = fi.baseColor;
                c.a = u > 0.65f ? Mathf.Clamp01(1f - (u - 0.65f) / 0.35f) : 1f;
                fi.lbl.color = c;
            }
        }

        public void ShowToast(string msg, float dur = 1.6f)
        {
            if (_toastLbl != null) _toastLbl.text = msg;
            _toastTimer = dur;
            if (_toastBox != null) _toastBox.SetActive(true);
        }

        public void Sync(ShinjukuEngine e, bool paused, bool isFps, bool showCursorHint)
        {
            if (e == null || _root == null) return;

            if (_toastTimer > 0f)
            {
                _toastTimer -= Time.unscaledDeltaTime;
                if (_toastTimer <= 0f && _toastBox != null) _toastBox.SetActive(false);
            }

            // Full-screen flashes
            _flashPurpleImg.color = new Color(0.68f, 0.16f, 1.0f, Mathf.Clamp01(e.flashPurple) * 0.68f);
            _flashRedImg.color = new Color(0.95f, 0.08f, 0.14f, Mathf.Clamp01(e.flashRed) * 0.45f);
            _flashWhiteImg.color = new Color(1f, 0.98f, 1f, Mathf.Clamp01(e.flashWhite) * 0.72f);

            // World-slash spatial cut line (Gojo climax + Yuta finisher + Kusakabe X-slash)
            bool showGojoSlash = e.phase == ShinjukuPhase.WorldSlash && e.worldSlashT >= 0.72f && e.worldSlashT <= 1.35f;
            bool showYutaSlash = e.phase == ShinjukuPhase.YutaWorldSlashFinisher && e.yutaSlashFinisherT >= 1.10f && e.yutaSlashFinisherT <= 1.78f;
            bool showKusaSlash = e.phase == ShinjukuPhase.KusakabeXSlashFinisher && e.kusaFinisherT >= 1.10f && e.kusaFinisherT <= 1.85f;
            if (showGojoSlash || showYutaSlash || showKusaSlash)
            {
                float t0 = showGojoSlash ? (e.worldSlashT - 0.72f) / 0.63f : (showYutaSlash ? (e.yutaSlashFinisherT - 1.10f) / 0.68f : (e.kusaFinisherT - 1.10f) / 0.75f);
                float u = 1f - Mathf.Clamp01(t0);
                _worldSlashLineImg.color = new Color(1f, showKusaSlash ? 0.35f : 1f, showKusaSlash ? 0.38f : 1f, u);
                _worldSlashLineImg.rectTransform.sizeDelta = new Vector2(2600f, 6f + u * 34f);
            }
            else _worldSlashLineImg.color = new Color(1f, 1f, 1f, 0f);

            // Intro Black Panel ("时间很快来到12月24号")
            bool showBlack = e.phase == ShinjukuPhase.IntroBlack;
            _introBlackPanel.SetActive(showBlack);
            if (showBlack)
            {
                float alpha = e.phaseT < 0.5f ? (e.phaseT / 0.5f) : (e.phaseT > 2.2f ? (2.8f - e.phaseT) / 0.6f : 1f);
                _introBlackLbl.color = new Color(0.98f, 0.93f, 0.80f, Mathf.Clamp01(alpha));
            }

            // Opening 1s Purple Dodge alert OR Maki 0.7s Heart-Stab Ambush alert!
            bool showOpenPurple = e.phase == ShinjukuPhase.OpeningDodge && !e.openingDodged;
            bool showMakiAmbush = e.phase == ShinjukuPhase.MakiAmbush && e.phaseT >= ShinjukuEngine.MAKI_AMBUSH_DODGE_START && e.phaseT <= ShinjukuEngine.MAKI_AMBUSH_DODGE_END && !e.makiAmbushDodged;
            _openingAlertBox.SetActive(showOpenPurple || showMakiAmbush);
            if (showOpenPurple)
            {
                float left = Mathf.Max(0f, 1.0f - e.phaseT);
                _openingAlertLbl.text = $"危险！200% 虚式·「茈」来袭！立即按 [Shift] 闪避！ ({left:F2}s)";
                _openingAlertFill.anchorMax = new Vector2(Mathf.Clamp01(left), 1f);
            }
            else if (showMakiAmbush)
            {
                float left = Mathf.Max(0f, ShinjukuEngine.MAKI_AMBUSH_DODGE_END - e.phaseT);
                _openingAlertLbl.text = $"危险！释魂刀偷袭后心！立即按 [Shift] 闪避！ ({left:F2}s)";
                _openingAlertFill.anchorMax = new Vector2(Mathf.Clamp01(left / 0.70f), 1f);
            }

            // Show HUD during all battle phases (Rounds 1-8)
            bool isKashimo = e.phase == ShinjukuPhase.KashimoBattle || e.phase == ShinjukuPhase.HeianTransform || e.phase == ShinjukuPhase.KashimoWaffleFinisher;
            bool isR3 = e.IsRound3Phase();
            bool isR4 = e.IsRound4Phase();
            bool isR5 = e.IsRound5Phase();
            bool isR6 = e.IsRound6Phase();
            bool isR7 = e.IsRound7Phase();
            bool isR8 = e.IsRound8Phase();
            bool isR9 = e.IsRound9Phase();
            bool isR10 = e.IsRound10Phase();
            bool isR11 = e.IsRound11Phase();
            bool isR12 = e.IsRound12Phase();
            bool isMarvel = e.IsMarvelPhase();
            if (_phoneMsgPanel != null)
                _phoneMsgPanel.SetActive(e.phase == ShinjukuPhase.MarvelPhoneCutscene && e.marvelCutsceneStage == 1 && !paused);
            if (isMarvel)
            {
                SyncMarvelHud(e, paused, isFps, showCursorHint);
                return;
            }
            bool isDualBoss = isR3 || isR4 || isR7 || isR8 || isR9 || isR11;
            bool showHud = e.phase == ShinjukuPhase.Battle || e.phase == ShinjukuPhase.WorldSlash || isKashimo || isR3 || isR4 || isR5 || isR6 || isR7 || isR8 || isR9 || isR10 || isR11 || isR12;
            _hudRoot.SetActive(showHud);
            if (_heartCatchOverlay != null)
            {
                if (isR10 && e.phase == ShinjukuPhase.YujoPurpleClimax)
                {
                    float pa = 0.22f + Mathf.Abs(Mathf.Sin(Time.unscaledTime * 10f)) * 0.18f;
                    _heartCatchOverlay.color = new Color(0.62f, 0.16f, 0.96f, pa);
                }
                else
                {
                    float hcA = (isR7 && e.larueHeartPullT > 0f) ? (0.14f + Mathf.Abs(Mathf.Sin(Time.unscaledTime * 8f)) * 0.14f) : 0f;
                    _heartCatchOverlay.color = new Color(1f, 0.30f, 0.66f, hcA);
                }
            }
            if (_heianBannerBox != null) _heianBannerBox.SetActive(e.phase == ShinjukuPhase.HeianTransform);
            if (_kashimoPlaqueRight != null) _kashimoPlaqueRight.SetActive(e.phase == ShinjukuPhase.KashimoIntro);
            if (_kashimoPlaqueLeft != null) _kashimoPlaqueLeft.SetActive(e.phase == ShinjukuPhase.KashimoIntro);
            if (_trialModal != null)
            {
                bool showTrial = e.phase == ShinjukuPhase.DeadlySentencing && e.trialChoice < 0 && !paused;
                _trialModal.SetActive(showTrial);
                if (showTrial)
                {
                    _trialTimerLbl.text = $"审判官宣判倒计时: {e.trialTimer:F1}s（按 [1] / [2] / [3] 或鼠标点击）";
                    _trialTimerFill.anchorMax = new Vector2(Mathf.Clamp01(e.trialTimer / ShinjukuEngine.TRIAL_DURATION), 1f);
                }
            }
            if (_execWarnBox != null)
            {
                bool warnExec = isR3 && e.higuExecSwordActive && e.phase != ShinjukuPhase.DeadlySentencing;
                bool warnJacob = isR4 && e.jacobChargeT > 0f;
                bool warnGrab = isR4 && e.sukunaGrabbedT > 0f;
                bool warnHeart = isR7 && e.larueHeartPullT > 0f;
                bool warnSupernova = isR8 && e.chosoSupernovaTeleT > 0f;
                bool warnScissor = (isR8 || isR9) && e.yujiScissorTeleT > 0f;
                bool warnBoogie = isR9 && e.todoSwapTeleT > 0f;
                bool warnAngelLadder = isR11 && e.phase == ShinjukuPhase.AngelBattle && (e.angelLadderWarnT > 0f || e.angelLadderActiveT > 0f);
                bool warnShadow = isR12 && e.phase == ShinjukuPhase.YujiDomainBattle && (e.r12ShadowWarnT > 0f || e.megumiTrapT > 0f);
                bool warnFinalBf = isR12 && e.phase == ShinjukuPhase.FinaleLastStand && e.r12FinalBfTeleT > 0f;
                bool warnSkipR12 = e.phase == ShinjukuPhase.YujiDomainIntro;
                _execWarnBox.SetActive(warnExec || warnJacob || warnGrab || warnHeart || warnSupernova || warnScissor || warnBoogie || warnAngelLadder || warnShadow || warnFinalBf || warnSkipR12);
                if (_execWarnLbl != null)
                {
                    RectTransform ewRt = _execWarnBox.GetComponent<RectTransform>();
                    if (warnSkipR12)
                    {
                        ewRt.offsetMin = new Vector2(-195f, -54f);
                        ewRt.offsetMax = new Vector2(195f, -18f);
                        _execWarnBox.GetComponent<Image>().color = new Color(0.14f, 0.24f, 0.36f, 0.88f);
                        _execWarnLbl.text = "神秘农家乐 · 按 [Space] 跳过过场";
                    }
                    else
                    {
                        ewRt.offsetMin = new Vector2(-280f, -54f);
                        ewRt.offsetMax = new Vector2(280f, -18f);
                    }
                    if (warnSkipR12) { }
                    else if (warnFinalBf)
                    {
                        _execWarnBox.GetComponent<Image>().color = new Color(0.38f, 0.06f, 0.12f, 0.94f);
                        _execWarnLbl.text = $"⚠ 虎杖终极黑闪突进 ({e.r12FinalBfTeleT:F2}s)！快按 [Shift] 极限闪避反击！";
                    }
                    else if (warnShadow)
                    {
                        _execWarnBox.GetComponent<Image>().color = new Color(0.08f, 0.14f, 0.30f, 0.94f);
                        _execWarnLbl.text = e.megumiTrapT > 0f
                            ? $"⚠ 伏黑惠「十影影潭」陷足中 ({e.megumiTrapT:F1}s)！"
                            : $"⚠ 脚下「十影影潭」扩散 ({e.r12ShadowWarnT:F2}s)！立刻按 [Shift] 闪出黑圈！";
                    }
                    else if (warnAngelLadder)
                    {
                        _execWarnBox.GetComponent<Image>().color = new Color(0.36f, 0.26f, 0.05f, 0.94f);
                        _execWarnLbl.text = e.angelLadderActiveT > 0f
                            ? $"☀ 「雅各布天梯」降临！留在光柱内按 [Shift / 右键] 逆光攀梯击落天使！"
                            : $"⚠ 「雅各布天梯」蓄力中 ({e.angelLadderWarnT:F1}s)！准备逆光攀梯！";
                    }
                    else if (warnBoogie)
                    {
                        _execWarnBox.GetComponent<Image>().color = new Color(0.10f, 0.26f, 0.34f, 0.94f);
                        _execWarnLbl.text = $"👏 东堂敲响颤音琴！不义游戏·改 换位预警 ({e.todoSwapTeleT:F2}s) — 小心假动作！";
                    }
                    else if (warnHeart)
                    {
                        _execWarnBox.GetComponent<Image>().color = new Color(0.36f, 0.08f, 0.24f, 0.94f);
                        _execWarnLbl.text = e.larueStaggerT > 0f
                            ? $"💖 拉鲁「心抓」硬直中 ({e.larueStaggerT:F2}s)！锁定强制牵引，米格尔即将侧翼突袭！"
                            : $"💖 拉鲁「心抓」牵引视线中 ({e.larueHeartPullT:F1}s) — 优先击杀拉鲁！";
                    }
                    else if (warnSupernova)
                    {
                        _execWarnBox.GetComponent<Image>().color = new Color(0.36f, 0.06f, 0.10f, 0.94f);
                        _execWarnLbl.text = $"⚠ 胀相「超新星」蓄力 ({e.chosoSupernovaTeleT:F1}s)！立刻闪出红圈范围！";
                    }
                    else if (warnScissor)
                    {
                        _execWarnBox.GetComponent<Image>().color = new Color(0.32f, 0.10f, 0.14f, 0.94f);
                        _execWarnLbl.text = $"⚠ 觉醒虎杖「裁剪·解」预警 ({e.yujiScissorTeleT:F2}s)！横闪避开白色虚线！";
                    }
                    else if (warnGrab)
                    {
                        _execWarnBox.GetComponent<Image>().color = new Color(0.32f, 0.06f, 0.22f, 0.94f);
                        _execWarnLbl.text = "⚠ 被特级怨灵·里香束缚！立即按 [Shift] 挣脱！";
                    }
                    else if (warnJacob)
                    {
                        _execWarnBox.GetComponent<Image>().color = new Color(0.34f, 0.22f, 0.04f, 0.94f);
                        _execWarnLbl.text = $"⚠ 必中「雅各布天梯」蓄力中 ({e.jacobChargeT:F1}s)！立即按 [X] 开启「弥虚葛笼」抵御！";
                    }
                    else if (warnExec)
                    {
                        _execWarnBox.GetComponent<Image>().color = new Color(0.28f, 0.18f, 0.03f, 0.92f);
                        _execWarnLbl.text = "⚠ 处刑人之剑生效中！命中扣 80% 生命上限 — [Shift] 闪避或优先击杀日车！";
                    }
                }
            }
            if (showHud)
            {
                _sukunaNameLbl.text = e.heianForm ? "两面宿傩 · 原身 (2x伤 · +1%/s回血)" : (e.woundedMeguna ? "两面宿傩 · 战损受肉 (1%血)" : "两面宿傩 · 十影受肉");
                _sukunaNameLbl.color = e.heianForm ? new Color(1f, 0.42f, 0.46f) : new Color(1f, 0.84f, 0.56f);
                _sukunaHpFill.anchorMax = new Vector2(Mathf.Clamp01(e.sukunaHp / e.sukunaMaxHp), 1f);
                _sukunaHpLag.anchorMax = new Vector2(Mathf.Clamp01(e.sukunaHpLag / e.sukunaMaxHp), 1f);
                int sPct = Mathf.RoundToInt(e.sukunaHp / e.sukunaMaxHp * 100f);
                _sukunaHpLbl.text = e.finaleLocked1Pct ? $"濒危锁定 {Mathf.CeilToInt(e.sukunaHp)} (1%)" : $"{Mathf.CeilToInt(e.sukunaHp)} / {(int)e.sukunaMaxHp} ({sPct}%)";

                if (_sukunaCeFill != null)
                {
                    bool canShrine = e.sukunaCe >= ShinjukuEngine.SHRINE_OPEN_MIN_CE;
                    _sukunaCeFill.anchorMax = new Vector2(Mathf.Clamp01(e.sukunaCe / e.sukunaMaxCe), 1f);
                    _sukunaCeLag.anchorMax = new Vector2(Mathf.Clamp01(e.sukunaCeLag / e.sukunaMaxCe), 1f);
                    _sukunaCeFillImg.color = canShrine ? new Color(0.30f, 0.62f, 1.0f) : new Color(0.48f, 0.24f, 0.66f);
                    _sukunaCeLbl.text = canShrine
                        ? $"咒力 {Mathf.FloorToInt(e.sukunaCe)} / {(int)e.sukunaMaxCe}（满咒力可开御厨子）"
                        : $"咒力 {Mathf.FloorToInt(e.sukunaCe)} / {(int)e.sukunaMaxCe}（需满1000开御厨子）";
                }

                if (_lightningBox != null)
                {
                    _lightningBox.SetActive(isKashimo || isR3 || isR4 || isR5 || isR6 || isR7 || isR8 || isR9 || isR10 || isR11 || isR12);
                    if (isR12)
                    {
                        if (e.phase == ShinjukuPhase.FinaleLastStand)
                        {
                            _lightningBox.GetComponent<Image>().color = new Color(0.34f, 0.08f, 0.14f, 0.94f);
                            _lightningLbl.text = "★ 背水终局！击倒虎杖=IF结局 / 被黑闪击倒=原著真结局";
                            _lightningLbl.color = new Color(1f, 0.88f, 0.42f);
                        }
                        else
                        {
                            _lightningBox.GetComponent<Image>().color = e.hwbActive ? new Color(0.14f, 0.28f, 0.38f, 0.92f) : new Color(0.24f, 0.12f, 0.22f, 0.90f);
                            _lightningLbl.text = e.hwbActive
                                ? $"四手弥虚葛笼维持中 ({e.hwbT:F1}s) | 耐久 {Mathf.RoundToInt(e.hwbDurability)}% | 可放解/捌"
                                : $"神秘农家乐必中生效中 — 按 [X] 开启四手弥虚葛笼";
                            _lightningLbl.color = e.hwbActive ? new Color(0.55f, 0.96f, 1f) : new Color(1f, 0.72f, 0.72f);
                        }
                    }
                    else if (isR11)
                    {
                        _lightningBox.GetComponent<Image>().color = new Color(0.28f, 0.20f, 0.06f, 0.90f);
                        _lightningLbl.text = e.angelGroundedT > 0f
                            ? $"★ 天使已坠地破防 ({e.angelGroundedT:F1}s · 易伤+35%)"
                            : $"双臂残缺 -15% 出力 | [Tab] 切换锁定 (天使/虎杖/东堂)";
                        _lightningLbl.color = new Color(1f, 0.88f, 0.44f);
                    }
                    else if (isR10)
                    {
                        if (e.yujoClashActiveT > 0f)
                        {
                            int brkPct = Mathf.Clamp(Mathf.RoundToInt(e.yujoClashDmgAcc / ShinjukuEngine.YUJO_CLASH_BREAK_DMG * 100f), 0, 100);
                            _lightningBox.GetComponent<Image>().color = new Color(0.28f, 0.14f, 0.42f, 0.92f);
                            _lightningLbl.text = $"★ 缩壳结界击破 {brkPct}% ({e.yujoClashActiveT:F1}s) | 时限 {e.yujoCopyTimer:F0}s";
                            _lightningLbl.color = new Color(1f, 0.90f, 0.42f);
                        }
                        else if (e.yujoBurnoutT > 0f)
                        {
                            _lightningBox.GetComponent<Image>().color = new Color(0.32f, 0.12f, 0.06f, 0.92f);
                            _lightningLbl.text = $"★ 术式熔断 {e.yujoBurnoutT:F1}s (全技能 +30%伤) | 时限 {e.yujoCopyTimer:F0}s";
                            _lightningLbl.color = new Color(1f, 0.84f, 0.32f);
                        }
                        else
                        {
                            _lightningBox.GetComponent<Image>().color = new Color(0.10f, 0.16f, 0.32f, 0.90f);
                            _lightningLbl.text = $"复制时限 · 羂索术式: {e.yujoCopyTimer:F1}s  |  硬核无下限";
                            _lightningLbl.color = new Color(0.60f, 0.92f, 1f);
                        }
                    }
                    else if (isR9)
                    {
                        int outPct = Mathf.RoundToInt(e.sukunaOutput * 100f);
                        if (e.sukunaAdaptedTodoT > 0f)
                        {
                            _lightningBox.GetComponent<Image>().color = new Color(0.32f, 0.22f, 0.05f, 0.92f);
                            _lightningLbl.text = $"★ 已看穿不义游戏节奏 ({e.sukunaAdaptedTodoT:F1}s · 东堂易伤 +25%)";
                            _lightningLbl.color = new Color(1f, 0.88f, 0.34f);
                        }
                        else
                        {
                            _lightningBox.GetComponent<Image>().color = new Color(0.08f, 0.20f, 0.28f, 0.90f);
                            _lightningLbl.text = $"⚡ 出力 {outPct}%  |  👏 硬核不义游戏 2.5s ({e.todoSwapCount}/4 看穿)";
                            _lightningLbl.color = new Color(0.62f, 0.96f, 1f);
                        }
                    }
                    else if (isR7)
                    {
                        if (e.miguelPrayerActive && e.miguelStunT <= 0f)
                        {
                            _lightningBox.GetComponent<Image>().color = new Color(0.30f, 0.22f, 0.05f, 0.92f);
                            _lightningLbl.text = "♪ 祈祷歌生效 (-15%出力 · 50%躲远程解) — [Q] 开领域可打断！";
                            _lightningLbl.color = new Color(1f, 0.88f, 0.36f);
                        }
                        else if (e.miguelStunT > 0f)
                        {
                            _lightningBox.GetComponent<Image>().color = new Color(0.32f, 0.10f, 0.12f, 0.92f);
                            _lightningLbl.text = $"★ 米格尔惊愕硬直 ({e.miguelStunT:F1}s) — 易伤 +30%！";
                            _lightningLbl.color = new Color(1f, 0.84f, 0.34f);
                        }
                        else
                        {
                            _lightningBox.GetComponent<Image>().color = new Color(0.20f, 0.10f, 0.18f, 0.88f);
                            _lightningLbl.text = "💖 硬核版：心抓带 0.6s 硬直，建议先秒拉鲁！";
                            _lightningLbl.color = new Color(1f, 0.68f, 0.86f);
                        }
                    }
                    else if (isR8)
                    {
                        int outPct = Mathf.RoundToInt(e.sukunaOutput * 100f);
                        _lightningBox.GetComponent<Image>().color = e.yujiBloodShieldT > 0f ? new Color(0.34f, 0.08f, 0.12f, 0.92f) : new Color(0.18f, 0.06f, 0.10f, 0.90f);
                        _lightningLbl.text = $"⚡ 咒力出力 {outPct}%  |  🔥 虎杖黑闪觉醒 {e.yujiAwakenBfStacks} / 7" + (e.yujiBloodShieldT > 0f ? "  (血盾-35%)" : "");
                        _lightningLbl.color = new Color(1f, 0.72f, 0.42f);
                    }
                    else if (isR5)
                    {
                        if (e.sukunaHeartWound)
                        {
                            _lightningBox.GetComponent<Image>().color = new Color(0.32f, 0.06f, 0.10f, 0.92f);
                            _lightningLbl.text = "❤ 失心泵血：[F] 反转术式降为 25%（黑闪修复）";
                            _lightningLbl.color = new Color(1f, 0.56f, 0.60f);
                        }
                        else
                        {
                            _lightningBox.GetComponent<Image>().color = new Color(0.08f, 0.18f, 0.16f, 0.88f);
                            _lightningLbl.text = $"⚡ 咒力出力 {Mathf.RoundToInt(e.sukunaOutput * 100f)}%  |  贴身 [RMB] 捌 破除看穿！";
                            _lightningLbl.color = new Color(0.68f, 1f, 0.88f);
                        }
                    }
                    else if (isR6)
                    {
                        _lightningBox.GetComponent<Image>().color = e.kusaDomainBrokenT > 0f ? new Color(0.28f, 0.20f, 0.06f, 0.92f) : new Color(0.08f, 0.16f, 0.24f, 0.90f);
                        _lightningLbl.text = e.kusaDomainBrokenT > 0f ? $"★ 简易领域已崩解 ({e.kusaDomainBrokenT:F1}s) — 易伤 +30%！" : "⚔ 闪避骗招打 [RMB] 捌，或 [E][Z][Q] 轰碎简易领域";
                        _lightningLbl.color = e.kusaDomainBrokenT > 0f ? new Color(1f, 0.88f, 0.34f) : new Color(0.60f, 0.94f, 1f);
                    }
                    else if (isR4)
                    {
                        int outPct = Mathf.RoundToInt(e.sukunaOutput * 100f);
                        bool lowOut = outPct < 100;
                        if (e.hwbActive)
                        {
                            _lightningBox.GetComponent<Image>().color = new Color(0.28f, 0.22f, 0.06f, 0.92f);
                            _lightningLbl.text = $"⚡ 咒力出力 {outPct}%  |  🛡 弥虚葛笼 {e.hwbT:F1}s ({Mathf.CeilToInt(e.hwbDurability)}%)";
                            _lightningLbl.color = new Color(1f, 0.90f, 0.36f);
                        }
                        else
                        {
                            _lightningBox.GetComponent<Image>().color = lowOut ? new Color(0.28f, 0.12f, 0.06f, 0.90f) : new Color(0.10f, 0.12f, 0.20f, 0.86f);
                            _lightningLbl.text = lowOut ? $"⚡ 咒力出力 {outPct}%（黑闪可恢复 100%！）" : $"⚡ 咒力出力 100%（[X] 可开弥虚葛笼）";
                            _lightningLbl.color = lowOut ? new Color(1f, 0.78f, 0.30f) : new Color(0.76f, 0.96f, 0.82f);
                        }
                    }
                    else if (isR3)
                    {
                        int outPct = Mathf.RoundToInt(e.sukunaOutput * 100f);
                        bool lowOut = outPct < 100;
                        _lightningBox.GetComponent<Image>().color = lowOut ? new Color(0.28f, 0.12f, 0.06f, 0.90f) : new Color(0.10f, 0.12f, 0.20f, 0.86f);
                        _lightningLbl.text = lowOut ? $"⚡ 咒力出力 {outPct}%（黑闪可瞬间回满 100%！）" : $"⚡ 咒力出力 100%（完整状态）";
                        _lightningLbl.color = lowOut ? new Color(1f, 0.78f, 0.30f) : new Color(0.76f, 0.96f, 0.82f);
                    }
                    else if (isKashimo)
                    {
                        if (e.paralyzeT > 0f)
                        {
                            _lightningBox.GetComponent<Image>().color = new Color(0.28f, 0.14f, 0.04f, 0.92f);
                            _lightningLbl.text = $"⚡ 麻痹 {e.paralyzeT:F1}s（-50%攻 / +30%易伤）";
                            _lightningLbl.color = new Color(1f, 0.84f, 0.25f);
                        }
                        else
                        {
                            _lightningBox.GetComponent<Image>().color = new Color(0.06f, 0.12f, 0.22f, 0.86f);
                            _lightningLbl.text = $"⚡ 雷电印记 {e.lightningStacks} / {ShinjukuEngine.LIGHTNING_STACKS_MAX}（满 5 层麻痹）";
                            _lightningLbl.color = new Color(0.55f, 0.95f, 1f);
                        }
                    }
                }
                if (_chantBox != null)
                {
                    _chantBox.SetActive(e.worldSlashChantT > 0f);
                    if (e.worldSlashChantT > 0f)
                    {
                        _chantLbl.text = $"世界斩吟唱中 ({e.worldSlashChantT:F1}s) — 无法操控且可受击！";
                        _chantFill.anchorMax = new Vector2(1f - Mathf.Clamp01(e.worldSlashChantT / ShinjukuEngine.WORLD_SLASH_Z_CHANT), 1f);
                    }
                }

                _mahoMiniBox.SetActive(e.mahoAlive);
                if (e.mahoAlive)
                {
                    _mahoHpFill.anchorMax = new Vector2(Mathf.Clamp01(e.mahoHp / e.mahoMaxHp), 1f);
                    _mahoHpLbl.text = $"魔虚罗 {Mathf.CeilToInt(e.mahoHp)}/{(int)e.mahoMaxHp} (+10%/s)";
                }
                _agitoMiniBox.SetActive(e.agitoAlive);
                if (e.agitoAlive)
                {
                    _agitoHpFill.anchorMax = new Vector2(Mathf.Clamp01(e.agitoHp / e.agitoMaxHp), 1f);
                    _agitoHpLbl.text = $"嵌合兽·颚吐 {Mathf.CeilToInt(e.agitoHp)}/{(int)e.agitoMaxHp} (+5%/s · 宿主+1%/s)";
                }

                // Adaptation bar (only relevant against Gojo's Infinity!)
                _adaptHintBox.SetActive(!isKashimo && !isR3 && !isR4 && !isR5 && !isR6 && !isR7 && !isR8 && !isR9 && !isR10 && !isR11 && !isR12 && !e.adaptBarVisible && e.infinityActive);
                _adaptBox.SetActive(!isKashimo && !isR3 && !isR4 && !isR5 && !isR6 && !isR7 && !isR8 && !isR9 && !isR10 && !isR11 && !isR12 && e.adaptBarVisible);
                if (e.adaptBarVisible)
                {
                    _adaptFill.anchorMax = new Vector2(Mathf.Clamp01(e.adaptProgress / 100f), 1f);
                    _adaptLbl.text = e.adaptProgress >= 100f
                        ? "★ 魔虚罗适应完成！五条悟「无下限」已解除！"
                        : $"魔虚罗适应进度 {e.adaptProgress:F1}%（每秒 +3%）";
                    _adaptWheelRt.localEulerAngles = new Vector3(0f, 0f, -e.adaptWheelStep * 45f - (e.mahoAlive && e.adaptProgress < 100f ? e.realT * 18f : 0f));
                }

                // Boss bar(s): Gojo / Kashimo / Dual-Boss Rounds 3, 4, 7, 8 & 9 / Yujo R10
                if (_r3SecondBarBox != null) _r3SecondBarBox.SetActive(isDualBoss);
                if (isR12)
                {
                    bool showY12 = e.phase != ShinjukuPhase.CanonEndingOutro && e.phase != ShinjukuPhase.IfEndingOutro;
                    _gojoBarBox.SetActive(showY12);
                    if (showY12)
                    {
                        _gojoBarBgImg.color = new Color(0.10f, 0.16f, 0.26f, 0.94f);
                        _gojoNameLbl.text = "虎杖悠仁 · 领域「神秘农家乐」";
                        _gojoHpFill.anchorMax = new Vector2(Mathf.Clamp01(e.yujiHp / e.yujiMaxHp), 1f);
                        _gojoHpFill.GetComponent<Image>().color = e.phase == ShinjukuPhase.FinaleLastStand ? new Color(1.0f, 0.24f, 0.30f) : new Color(0.56f, 0.82f, 1.0f);
                        _gojoHpLag.anchorMax = new Vector2(Mathf.Clamp01(e.yujiHpLag / e.yujiMaxHp), 1f);
                        _gojoHpLbl.text = $"{Mathf.CeilToInt(e.yujiHp)} / {(int)e.yujiMaxHp} ({Mathf.RoundToInt(e.yujiHp / e.yujiMaxHp * 100f)}%)";
                        _gojoStateBadge.text = e.phase == ShinjukuPhase.FinaleLastStand ? "[终局背水死斗]" : (e.r12MegumiAwakened ? "[伏黑惠影潭反抗]" : "[灵魂境界·必中]");
                        _gojoStateBadge.color = e.phase == ShinjukuPhase.FinaleLastStand ? new Color(1f, 0.42f, 0.42f) : new Color(0.76f, 0.92f, 1f);
                    }
                }
                else if (isR11)
                {
                    _gojoBarBox.SetActive(e.angelAlive);
                    if (e.angelAlive)
                    {
                        _gojoBarBgImg.color = e.r11LockTarget == 0 ? new Color(0.32f, 0.24f, 0.08f, 0.94f) : new Color(0.08f, 0.08f, 0.12f, 0.84f);
                        _gojoNameLbl.text = "来栖华（天使） · 雅各布天梯" + (e.r11LockTarget == 0 ? "  [锁定中]" : "");
                        _gojoHpFill.anchorMax = new Vector2(Mathf.Clamp01(e.angelHp / e.angelMaxHp), 1f);
                        _gojoHpFill.GetComponent<Image>().color = new Color(1.0f, 0.84f, 0.32f);
                        _gojoHpLag.anchorMax = new Vector2(Mathf.Clamp01(e.angelHpLag / e.angelMaxHp), 1f);
                        _gojoHpLbl.text = $"{Mathf.CeilToInt(e.angelHp)} / {(int)e.angelMaxHp} ({Mathf.RoundToInt(e.angelHp / e.angelMaxHp * 100f)}%)";
                        _gojoStateBadge.text = e.angelGroundedT > 0f ? "[坠地破防 +35%伤]" : "[高空悬停 · 逆光攀梯击落]";
                        _gojoStateBadge.color = new Color(1f, 0.90f, 0.46f);
                    }
                    _r3SecondBarBox.SetActive(e.yujiAlive);
                    if (e.yujiAlive)
                    {
                        _r3SecondBarBgImg.color = e.r11LockTarget == 1 ? new Color(0.28f, 0.08f, 0.12f, 0.94f) : new Color(0.08f, 0.05f, 0.08f, 0.84f);
                        _r3SecondNameLbl.text = "觉醒虎杖悠仁 & 东堂葵" + (e.r11LockTarget == 1 ? "  [锁虎杖]" : (e.r11LockTarget == 2 ? "  [锁东堂]" : ""));
                        _r3SecondHpFill.anchorMax = new Vector2(Mathf.Clamp01(e.yujiHp / e.yujiMaxHp), 1f);
                        _r3SecondHpFill.GetComponent<Image>().color = new Color(1.0f, 0.24f, 0.32f);
                        _r3SecondHpLag.anchorMax = new Vector2(Mathf.Clamp01(e.yujiHpLag / e.yujiMaxHp), 1f);
                        _r3SecondHpLbl.text = $"{Mathf.CeilToInt(e.yujiHp)} / {(int)e.yujiMaxHp} ({Mathf.RoundToInt(e.yujiHp / e.yujiMaxHp * 100f)}%)";
                        _r3SecondStateBadge.text = e.todoAlive ? $"[东堂存活 {Mathf.RoundToInt(e.todoHp / e.todoMaxHp * 100)}%]" : "[东堂已退场]";
                        _r3SecondStateBadge.color = new Color(1f, 0.72f, 0.76f);
                    }
                }
                else if (isR10)
                {
                    bool showYujoBar = e.phase != ShinjukuPhase.YujoCollapseOutro;
                    _gojoBarBox.SetActive(showYujoBar);
                    if (showYujoBar)
                    {
                        _gojoBarBgImg.color = e.yujoBurnoutT > 0f ? new Color(0.28f, 0.08f, 0.14f, 0.94f) : new Color(0.08f, 0.14f, 0.30f, 0.94f);
                        _gojoNameLbl.text = "乙骨忧太（骨条悟 · 模造六眼）";
                        _gojoHpFill.anchorMax = new Vector2(Mathf.Clamp01(e.yujoHp / e.yujoMaxHp), 1f);
                        _gojoHpFill.GetComponent<Image>().color = e.yujoBurnoutT > 0f ? new Color(1.0f, 0.42f, 0.30f) : new Color(0.42f, 0.84f, 1.0f);
                        _gojoHpLag.anchorMax = new Vector2(Mathf.Clamp01(e.yujoHpLag / e.yujoMaxHp), 1f);
                        int yp = Mathf.RoundToInt(e.yujoHp / e.yujoMaxHp * 100f);
                        _gojoHpLbl.text = $"{Mathf.CeilToInt(e.yujoHp)} / {(int)e.yujoMaxHp} ({yp}%)";
                        if (e.yujoBurnoutT > 0f)
                        {
                            _gojoStateBadge.text = $"[术式熔断 {e.yujoBurnoutT:F1}s · 全技能 +30%伤]";
                            _gojoStateBadge.color = new Color(1f, 0.82f, 0.30f);
                        }
                        else if (e.yujoClumsyT > 0f)
                        {
                            _gojoStateBadge.text = "[躯壳不适应 · 破绽 +25%伤]";
                            _gojoStateBadge.color = new Color(1f, 0.90f, 0.38f);
                        }
                        else if (e.yujoClashActiveT > 0f)
                        {
                            _gojoStateBadge.text = "[篮球领域对拼中]";
                            _gojoStateBadge.color = new Color(0.76f, 0.62f, 1f);
                        }
                        else
                        {
                            _gojoStateBadge.text = "[无下限开启 · 贴身捌/大招破防]";
                            _gojoStateBadge.color = new Color(0.55f, 0.94f, 1f);
                        }
                    }
                }
                else if (isR9)
                {
                    bool showBars = e.phase != ShinjukuPhase.YujoTeaserOutro;
                    bool lockTodo = e.todoAlive && (e.r9LockTarget == 1 || !e.yujiAlive);
                    bool lockYuji = e.yujiAlive && !lockTodo;
                    _gojoBarBox.SetActive(showBars && e.todoAlive);
                    if (showBars && e.todoAlive)
                    {
                        _gojoBarBgImg.color = lockTodo ? new Color(0.08f, 0.24f, 0.30f, 0.94f) : new Color(0.06f, 0.08f, 0.12f, 0.84f);
                        _gojoNameLbl.text = "东堂葵 · 不义游戏·改（颤音琴）" + (lockTodo ? "  [锁定中]" : "");
                        _gojoHpFill.anchorMax = new Vector2(Mathf.Clamp01(e.todoHp / e.todoMaxHp), 1f);
                        _gojoHpFill.GetComponent<Image>().color = e.sukunaAdaptedTodoT > 0f ? new Color(1.0f, 0.82f, 0.24f) : new Color(0.28f, 0.90f, 1.0f);
                        _gojoHpLag.anchorMax = new Vector2(Mathf.Clamp01(e.todoHpLag / e.todoMaxHp), 1f);
                        _gojoHpLbl.text = $"{Mathf.CeilToInt(e.todoHp)} / {(int)e.todoMaxHp} ({Mathf.RoundToInt(e.todoHp / e.todoMaxHp * 100f)}%)";
                        _gojoStateBadge.text = e.sukunaAdaptedTodoT > 0f ? "[已被看穿 +25%易伤]" : "[硬核 2.5s 换位]";
                        _gojoStateBadge.color = e.sukunaAdaptedTodoT > 0f ? new Color(1f, 0.88f, 0.34f) : new Color(0.62f, 0.96f, 1f);
                    }
                    _r3SecondBarBox.SetActive(showBars && e.yujiAlive);
                    if (showBars && e.yujiAlive)
                    {
                        _r3SecondBarBgImg.color = lockYuji ? new Color(0.28f, 0.08f, 0.08f, 0.94f) : new Color(0.08f, 0.04f, 0.06f, 0.84f);
                        _r3SecondNameLbl.text = $"觉醒虎杖悠仁 · 兄弟连携（黑闪 {e.yujiAwakenBfStacks}/7）" + (lockYuji ? "  [锁定中]" : "");
                        _r3SecondHpFill.anchorMax = new Vector2(Mathf.Clamp01(e.yujiHp / e.yujiMaxHp), 1f);
                        _r3SecondHpFill.GetComponent<Image>().color = new Color(1.0f, 0.16f, 0.26f);
                        _r3SecondHpLag.anchorMax = new Vector2(Mathf.Clamp01(e.yujiHpLag / e.yujiMaxHp), 1f);
                        _r3SecondHpLbl.text = $"{Mathf.CeilToInt(e.yujiHp)} / {(int)e.yujiMaxHp} ({Mathf.RoundToInt(e.yujiHp / e.yujiMaxHp * 100f)}%)";
                        _r3SecondStateBadge.text = "[裁剪·解 / 25%黑闪]";
                        _r3SecondStateBadge.color = new Color(1f, 0.44f, 0.44f);
                    }
                }
                else if (isR7)
                {
                    bool lockLarue = e.larueAlive && (e.larueHeartPullT > 0f || e.r7LockTarget == 1 || !e.miguelAlive);
                    bool lockMiguel = e.miguelAlive && !lockLarue;
                    _gojoBarBox.SetActive(e.larueAlive);
                    if (e.larueAlive)
                    {
                        _gojoBarBgImg.color = lockLarue ? new Color(0.28f, 0.08f, 0.20f, 0.94f) : new Color(0.08f, 0.05f, 0.10f, 0.84f);
                        _gojoNameLbl.text = "拉鲁 · 心抓夺取视线" + (lockLarue ? "  [锁定中]" : "");
                        _gojoHpFill.anchorMax = new Vector2(Mathf.Clamp01(e.larueHp / e.larueMaxHp), 1f);
                        _gojoHpFill.GetComponent<Image>().color = new Color(1.0f, 0.36f, 0.72f);
                        _gojoHpLag.anchorMax = new Vector2(Mathf.Clamp01(e.larueHpLag / e.larueMaxHp), 1f);
                        _gojoHpLbl.text = $"{Mathf.CeilToInt(e.larueHp)} / {(int)e.larueMaxHp} ({Mathf.RoundToInt(e.larueHp / e.larueMaxHp * 100f)}%)";
                        _gojoStateBadge.text = e.larueHeartPullT > 0f ? $"[心抓牵引 {e.larueHeartPullT:F1}s]" : "[灵体巨手]";
                        _gojoStateBadge.color = new Color(1f, 0.72f, 0.88f);
                    }
                    _r3SecondBarBox.SetActive(e.miguelAlive);
                    if (e.miguelAlive)
                    {
                        _r3SecondBarBgImg.color = lockMiguel ? new Color(0.28f, 0.20f, 0.06f, 0.94f) : new Color(0.08f, 0.06f, 0.04f, 0.84f);
                        _r3SecondNameLbl.text = "米格尔 · 祈祷歌" + (lockMiguel ? "  [锁定中]" : "");
                        _r3SecondHpFill.anchorMax = new Vector2(Mathf.Clamp01(e.miguelHp / e.miguelMaxHp), 1f);
                        _r3SecondHpFill.GetComponent<Image>().color = e.miguelPrayerActive ? new Color(1.0f, 0.82f, 0.24f) : new Color(0.84f, 0.62f, 0.28f);
                        _r3SecondHpLag.anchorMax = new Vector2(Mathf.Clamp01(e.miguelHpLag / e.miguelMaxHp), 1f);
                        _r3SecondHpLbl.text = $"{Mathf.CeilToInt(e.miguelHp)} / {(int)e.miguelMaxHp} ({Mathf.RoundToInt(e.miguelHp / e.miguelMaxHp * 100f)}%)";
                        _r3SecondStateBadge.text = e.miguelStunT > 0f ? "[惊愕易伤 +30%]" : (e.miguelPrayerActive ? "[祈祷歌律动]" : "[点爆发]");
                        _r3SecondStateBadge.color = e.miguelStunT > 0f ? new Color(1f, 0.44f, 0.44f) : new Color(1f, 0.90f, 0.42f);
                    }
                }
                else if (isR8)
                {
                    bool lockChoso = e.chosoAlive && (e.r8LockTarget == 1 || !e.yujiAlive);
                    bool lockYuji = e.yujiAlive && !lockChoso;
                    _gojoBarBox.SetActive(e.chosoAlive);
                    if (e.chosoAlive)
                    {
                        _gojoBarBgImg.color = lockChoso ? new Color(0.26f, 0.06f, 0.08f, 0.94f) : new Color(0.08f, 0.04f, 0.06f, 0.84f);
                        _gojoNameLbl.text = "胀相 · 赤血操术" + (lockChoso ? "  [锁定中]" : "");
                        _gojoHpFill.anchorMax = new Vector2(Mathf.Clamp01(e.chosoHp / e.chosoMaxHp), 1f);
                        _gojoHpFill.GetComponent<Image>().color = new Color(0.84f, 0.14f, 0.24f);
                        _gojoHpLag.anchorMax = new Vector2(Mathf.Clamp01(e.chosoHpLag / e.chosoMaxHp), 1f);
                        _gojoHpLbl.text = $"{Mathf.CeilToInt(e.chosoHp)} / {(int)e.chosoMaxHp} ({Mathf.RoundToInt(e.chosoHp / e.chosoMaxHp * 100f)}%)";
                        _gojoStateBadge.text = e.chosoSupernovaTeleT > 0f ? "[超新星蓄力]" : "[穿血 / 护弟血盾]";
                        _gojoStateBadge.color = new Color(1f, 0.56f, 0.58f);
                    }
                    _r3SecondBarBox.SetActive(e.yujiAlive);
                    if (e.yujiAlive)
                    {
                        _r3SecondBarBgImg.color = lockYuji ? new Color(0.28f, 0.08f, 0.08f, 0.94f) : new Color(0.08f, 0.04f, 0.06f, 0.84f);
                        _r3SecondNameLbl.text = "觉醒虎杖悠仁 · 御厨子 & 七连黑闪" + (lockYuji ? "  [锁定中]" : "");
                        _r3SecondHpFill.anchorMax = new Vector2(Mathf.Clamp01(e.yujiHp / e.yujiMaxHp), 1f);
                        _r3SecondHpFill.GetComponent<Image>().color = new Color(1.0f, 0.16f, 0.26f);
                        _r3SecondHpLag.anchorMax = new Vector2(Mathf.Clamp01(e.yujiHpLag / e.yujiMaxHp), 1f);
                        _r3SecondHpLbl.text = $"{Mathf.CeilToInt(e.yujiHp)} / {(int)e.yujiMaxHp} ({Mathf.RoundToInt(e.yujiHp / e.yujiMaxHp * 100f)}%)";
                        _r3SecondStateBadge.text = e.yujiBloodShieldT > 0f ? $"[血盾 -35% · 觉醒 {e.yujiAwakenBfStacks}/7]" : $"[觉醒 {e.yujiAwakenBfStacks}/7]";
                        _r3SecondStateBadge.color = new Color(1f, 0.42f, 0.42f);
                    }
                }
                else if (isR5)
                {
                    _gojoBarBox.SetActive(e.makiAlive);
                    _gojoBarBgImg.color = new Color(0.06f, 0.14f, 0.13f, 0.92f);
                    _gojoNameLbl.text = "禅院真希 · 零咒力天与咒缚";
                    _gojoHpFill.anchorMax = new Vector2(Mathf.Clamp01(e.makiHp / e.makiMaxHp), 1f);
                    _gojoHpFill.GetComponent<Image>().color = new Color(0.32f, 0.92f, 0.78f);
                    _gojoHpLag.anchorMax = new Vector2(Mathf.Clamp01(e.makiHpLag / e.makiMaxHp), 1f);
                    _gojoHpLbl.text = $"{Mathf.CeilToInt(e.makiHp)} / {(int)e.makiMaxHp} ({Mathf.RoundToInt(e.makiHp / e.makiMaxHp * 100f)}%)";
                    _gojoStateBadge.text = e.makiStealthT > 0f ? "[零咒力隐匿]" : "[看穿第3发远程解]";
                    _gojoStateBadge.color = e.makiStealthT > 0f ? new Color(1f, 0.92f, 0.50f) : new Color(0.65f, 1f, 0.88f);
                }
                else if (isR6)
                {
                    _gojoBarBox.SetActive(e.kusaAlive);
                    _gojoBarBgImg.color = new Color(0.06f, 0.10f, 0.18f, 0.92f);
                    _gojoNameLbl.text = "日下部笃也 · 最强一级咒术师";
                    _gojoHpFill.anchorMax = new Vector2(Mathf.Clamp01(e.kusaHp / e.kusaMaxHp), 1f);
                    _gojoHpFill.GetComponent<Image>().color = e.kusaPhase2Blade ? new Color(0.45f, 0.95f, 1.0f) : new Color(0.76f, 0.68f, 0.48f);
                    _gojoHpLag.anchorMax = new Vector2(Mathf.Clamp01(e.kusaHpLag / e.kusaMaxHp), 1f);
                    _gojoHpLbl.text = $"{Mathf.CeilToInt(e.kusaHp)} / {(int)e.kusaMaxHp} ({Mathf.RoundToInt(e.kusaHp / e.kusaMaxHp * 100f)}%)";
                    _gojoStateBadge.text = e.kusaDomainBrokenT > 0f ? $"[领域崩解 {e.kusaDomainBrokenT:F1}s]" : (e.kusaPhase2Blade ? "[咒力刀刃 · 二阶段]" : (e.kusaSimpleDomainActive ? "[新阴流·简易领域]" : "[重整中]"));
                    _gojoStateBadge.color = e.kusaDomainBrokenT > 0f ? new Color(1f, 0.86f, 0.34f) : new Color(0.62f, 0.96f, 1f);
                }
                else if (isR4)
                {
                    bool lockYuta = e.yutaAlive && (e.r4LockTarget == 1 || !e.yujiAlive);
                    bool lockYuji = e.yujiAlive && !lockYuta;
                    _gojoBarBox.SetActive(e.yutaAlive);
                    if (e.yutaAlive)
                    {
                        _gojoBarBgImg.color = lockYuta ? new Color(0.24f, 0.10f, 0.22f, 0.94f) : new Color(0.06f, 0.05f, 0.10f, 0.84f);
                        _gojoNameLbl.text = "乙骨忧太 · 真赝相爱（+里香）" + (lockYuta ? "  [锁定中]" : "");
                        _gojoHpFill.anchorMax = new Vector2(Mathf.Clamp01(e.yutaHp / e.yutaMaxHp), 1f);
                        _gojoHpFill.GetComponent<Image>().color = e.yutaDomainOpen ? new Color(0.95f, 0.42f, 0.72f) : new Color(0.42f, 0.86f, 1.0f);
                        _gojoHpLag.anchorMax = new Vector2(Mathf.Clamp01(e.yutaHpLag / e.yutaMaxHp), 1f);
                        _gojoHpLbl.text = $"{Mathf.CeilToInt(e.yutaHp)} / {(int)e.yutaMaxHp} ({Mathf.RoundToInt(e.yutaHp / e.yutaMaxHp * 100f)}%)";
                        string yBadge = e.yutaDomainSuppressT > 0f ? $"[领域压制 {e.yutaDomainSuppressT:F1}s]"
                            : (!string.IsNullOrEmpty(e.yutaLastMimicName) ? $"[{e.yutaLastMimicName}]"
                            : (e.yutaDomainOpen ? "[真赝相爱]" : "[里香协同]"));
                        _gojoStateBadge.text = yBadge;
                        _gojoStateBadge.color = e.yutaDomainSuppressT > 0f ? new Color(1f, 0.46f, 0.46f) : new Color(1f, 0.78f, 0.92f);
                    }
                    _r3SecondBarBox.SetActive(e.yujiAlive);
                    if (e.yujiAlive)
                    {
                        _r3SecondBarBgImg.color = lockYuji ? new Color(0.26f, 0.08f, 0.10f, 0.94f) : new Color(0.08f, 0.04f, 0.08f, 0.84f);
                        _r3SecondNameLbl.text = "虎杖悠仁 · 灵魂边界打击" + (lockYuji ? "  [锁定中]" : "");
                        _r3SecondHpFill.anchorMax = new Vector2(Mathf.Clamp01(e.yujiHp / e.yujiMaxHp), 1f);
                        _r3SecondHpFill.GetComponent<Image>().color = new Color(1f, 0.18f, 0.28f);
                        _r3SecondHpLag.anchorMax = new Vector2(Mathf.Clamp01(e.yujiHpLag / e.yujiMaxHp), 1f);
                        _r3SecondHpLbl.text = $"{Mathf.CeilToInt(e.yujiHp)} / {(int)e.yujiMaxHp} ({Mathf.RoundToInt(e.yujiHp / e.yujiMaxHp * 100f)}%)";
                        _r3SecondStateBadge.text = "[爆血 / 穿血 / 灵魂打击]";
                        _r3SecondStateBadge.color = new Color(1f, 0.44f, 0.46f);
                    }
                }
                else if (isR3)
                {
                    bool lockHigu = e.higurumaAlive && (e.r3LockTarget == 1 || !e.yujiAlive);
                    bool lockYuji = e.yujiAlive && !lockHigu;
                    // Bottom bar: Higuruma
                    _gojoBarBox.SetActive(e.higurumaAlive);
                    if (e.higurumaAlive)
                    {
                        _gojoBarBgImg.color = lockHigu ? new Color(0.24f, 0.16f, 0.05f, 0.94f) : new Color(0.06f, 0.06f, 0.10f, 0.84f);
                        _gojoNameLbl.text = "日车宽见 · 诛伏赐死" + (lockHigu ? "  [锁定中]" : "");
                        _gojoHpFill.anchorMax = new Vector2(Mathf.Clamp01(e.higuHp / e.higuMaxHp), 1f);
                        _gojoHpFill.GetComponent<Image>().color = e.higuExecSwordActive ? new Color(1f, 0.80f, 0.22f) : new Color(0.76f, 0.56f, 0.28f);
                        _gojoHpLag.anchorMax = new Vector2(Mathf.Clamp01(e.higuHpLag / e.higuMaxHp), 1f);
                        _gojoHpLbl.text = $"{Mathf.CeilToInt(e.higuHp)} / {(int)e.higuMaxHp} ({Mathf.RoundToInt(e.higuHp / e.higuMaxHp * 100f)}%)";
                        _gojoStateBadge.text = e.higuDomainAmpT > 0f ? $"[领域展延 {e.higuDomainAmpT:F1}s]" : (e.higuExecSwordActive ? "[处刑人之剑]" : "[法槌]");
                        _gojoStateBadge.color = e.higuExecSwordActive ? new Color(1f, 0.88f, 0.30f) : new Color(0.86f, 0.78f, 0.62f);
                    }
                    // Top bar: Yuji
                    _r3SecondBarBox.SetActive(e.yujiAlive);
                    if (e.yujiAlive)
                    {
                        _r3SecondBarBgImg.color = lockYuji ? new Color(0.26f, 0.08f, 0.10f, 0.94f) : new Color(0.08f, 0.04f, 0.08f, 0.84f);
                        _r3SecondNameLbl.text = "虎杖悠仁 · 灵魂边界打击" + (lockYuji ? "  [锁定中]" : "");
                        _r3SecondHpFill.anchorMax = new Vector2(Mathf.Clamp01(e.yujiHp / e.yujiMaxHp), 1f);
                        _r3SecondHpFill.GetComponent<Image>().color = e.yujiPhase2 ? new Color(1f, 0.18f, 0.28f) : new Color(0.88f, 0.32f, 0.40f);
                        _r3SecondHpLag.anchorMax = new Vector2(Mathf.Clamp01(e.yujiHpLag / e.yujiMaxHp), 1f);
                        _r3SecondHpLbl.text = $"{Mathf.CeilToInt(e.yujiHp)} / {(int)e.yujiMaxHp} ({Mathf.RoundToInt(e.yujiHp / e.yujiMaxHp * 100f)}%)";
                        _r3SecondStateBadge.text = e.yujiPhase2 ? "[二阶段 · 觉醒]" : "[迳庭拳 / 穿血]";
                        _r3SecondStateBadge.color = e.yujiPhase2 ? new Color(1f, 0.44f, 0.46f) : new Color(1f, 0.78f, 0.68f);
                    }
                }
                else if (isKashimo)
                {
                    _gojoBarBox.SetActive(true);
                    _gojoBarBgImg.color = new Color(0.05f, 0.06f, 0.12f, 0.84f);
                    _gojoNameLbl.text = "鹿紫云一 · 雷神";
                    _gojoHpFill.anchorMax = new Vector2(Mathf.Clamp01(e.kashimoHp / e.kashimoMaxHp), 1f);
                    _gojoHpFill.GetComponent<Image>().color = new Color(0.22f, 0.90f, 1f);
                    _gojoHpLag.anchorMax = new Vector2(Mathf.Clamp01(e.kashimoHpLag / e.kashimoMaxHp), 1f);
                    int kPct = Mathf.RoundToInt(e.kashimoHp / e.kashimoMaxHp * 100f);
                    _gojoHpLbl.text = $"{Mathf.CeilToInt(e.kashimoHp)} / {(int)e.kashimoMaxHp} ({kPct}%)";
                    float mbaLeft = Mathf.Max(0f, ShinjukuEngine.MBA_DURATION - e.mbaElapsed);
                    _gojoStateBadge.text = e.mbaActive ? $"[幻兽琥珀 · 剩余 {mbaLeft:F0}s]" : "[连战第 2 战 · 雷神]";
                    _gojoStateBadge.color = new Color(0.45f, 0.96f, 1f);
                }
                else
                {
                    _gojoBarBox.SetActive(true);
                    _gojoBarBgImg.color = new Color(0.05f, 0.06f, 0.12f, 0.84f);
                    _gojoNameLbl.text = "五条悟 · 现代最强咒术师";
                    _gojoHpFill.anchorMax = new Vector2(Mathf.Clamp01(e.gojoHp / e.gojoMaxHp), 1f);
                    _gojoHpFill.GetComponent<Image>().color = new Color(0.28f, 0.68f, 1f);
                    _gojoHpLag.anchorMax = new Vector2(Mathf.Clamp01(e.gojoHpLag / e.gojoMaxHp), 1f);
                    int gPct = Mathf.RoundToInt(e.gojoHp / e.gojoMaxHp * 100f);
                    _gojoHpLbl.text = $"{Mathf.CeilToInt(e.gojoHp)} / {(int)e.gojoMaxHp} ({gPct}%)";
                    if (e.infinityActive)
                    {
                        _gojoStateBadge.text = "[无下限无敌]";
                        _gojoStateBadge.color = new Color(0.45f, 0.90f, 1f);
                    }
                    else if (e.gojoInvulnT > 0f)
                    {
                        _gojoStateBadge.text = $"[无敌 {e.gojoInvulnT:F1}s]";
                        _gojoStateBadge.color = new Color(0.86f, 0.45f, 1f);
                    }
                    else if (e.gojoFallingBlossom)
                    {
                        _gojoStateBadge.text = "[落花之情 · 免疫御厨子]";
                        _gojoStateBadge.color = new Color(0.55f, 0.96f, 1f);
                    }
                    else
                    {
                        _gojoStateBadge.text = "[可伤害]";
                        _gojoStateBadge.color = new Color(1f, 0.72f, 0.36f);
                    }
                }

                _camBtnLbl.text = isFps ? "第三人称 [V]" : "第一人称 [V]";
                _lockBtnLbl.text = e.lockOn ? "锁定:开 [Tab]" : "锁定:关 [Tab]";
                _cursorHintBox.SetActive(showCursorHint && !e.worldSlashUnlocked);

                // Skill bar (0=Meguna8, 1=Heian7, 2=Round4/10/12 Heian+HWB8)
                int wantLayout = (isR4 || isR10 || isR12) ? 2 : (e.heianForm ? 1 : 0);
                if (_skBarLayoutMode != wantLayout) ApplySkillBarLayout(wantLayout);
                float dist = e.DistSukunaGojo();
                SyncSkill(0, e.cdDismantle, 0.28f, e.shrineActive ? "结印中" : "+25咒力", false);
                SyncSkill(1, e.cdCleave, 0.55f, e.shrineActive ? "结印中" : (dist <= ShinjukuEngine.CLEAVE_RANGE ? "可发动+25!" : "需近身"), !e.shrineActive && dist <= ShinjukuEngine.CLEAVE_RANGE && e.cdCleave <= 0.02f);
                SyncSkill(2, e.cdFuga, 9.0f, e.hwbActive ? "结印中" : ((e.confiscatedSkill == 1 && e.confiscatedT > 0f) ? $"没收{Mathf.CeilToInt(e.confiscatedT)}s" : (e.sukunaCe < ShinjukuEngine.FUGA_CE_COST ? "需100咒力" : "5倍/-100")), false);
                SyncSkill(3, e.cdDomain, 22.0f, e.shrineDisabled ? "黑闪解锁" : (e.uvClashActive || (isR10 && e.yujoClashWarnT > 0f) ? "领域对拼!" : (e.shrineActive ? "-150咒力/s" : (e.sukunaCe < ShinjukuEngine.SHRINE_OPEN_MIN_CE ? "需1000咒力" : "满咒力可开"))), e.uvClashActive || (isR10 && e.yujoClashWarnT > 0f) || (!e.shrineDisabled && e.sukunaCe >= ShinjukuEngine.SHRINE_OPEN_MIN_CE && (e.phase == ShinjukuPhase.KashimoBattle || e.phase == ShinjukuPhase.YujiHigurumaBattle || e.phase == ShinjukuPhase.YutaYujiBattle || e.phase == ShinjukuPhase.MakiBattle || e.phase == ShinjukuPhase.KusakabeBattle || e.phase == ShinjukuPhase.MiguelLarueBattle || e.phase == ShinjukuPhase.AwakenedYujiBattle || e.phase == ShinjukuPhase.TodoYujiBattle || e.phase == ShinjukuPhase.YujoBattle || e.phase == ShinjukuPhase.AngelBattle || e.phase == ShinjukuPhase.YujiDomainBattle || e.phase == ShinjukuPhase.FinaleLastStand) && e.cdDomain <= 0.02f));
                if (!e.heianForm)
                    SyncSkill(4, e.cdTenShadows, 14.0f, e.tenShadowsDestroyed ? "已阵亡" : ((e.mahoAlive && e.agitoAlive) ? "已在场" : "双式神"), false);
                SyncSkill(5, e.cdRct, 12.0f, e.woundedMeguna ? "无法回血" : (e.sukunaCe < ShinjukuEngine.RCT_CE_COST ? "需300咒力" : (e.sukunaHeartWound ? "25%/-300" : "50%/-300")), false);
                SyncSkill(6, e.cdDash, 0.65f, e.sukunaGrabbedT > 0f ? "快挣脱!" : "闪避", e.sukunaGrabbedT > 0f);
                SyncSkill(7, e.cdWorldSlashZ, ShinjukuEngine.WORLD_SLASH_Z_CD, e.hwbActive ? "结印中" : ((e.confiscatedSkill == 2 && e.confiscatedT > 0f) ? $"没收{Mathf.CeilToInt(e.confiscatedT)}s" : (!e.heianForm ? "原身解锁" : (e.worldSlashChantT > 0f ? "吟唱中" : (e.sukunaCe < ShinjukuEngine.WORLD_SLASH_Z_CE_COST ? "需200咒力" : "2s/-200")))), e.heianForm && !e.hwbActive && e.cdWorldSlashZ <= 0.02f && e.sukunaCe >= ShinjukuEngine.WORLD_SLASH_Z_CE_COST && !(e.confiscatedSkill == 2 && e.confiscatedT > 0f));
                if (isR4 || isR10 || isR12)
                    SyncSkill(8, e.cdHwb, isR12 ? 6.0f : ShinjukuEngine.HWB_CD, e.r12HwbShattered ? "已粉碎" : (e.hwbActive ? $"维持{e.hwbT:F1}s" : "防必中"), !e.r12HwbShattered && (e.jacobChargeT > 0f || (isR10 && e.yujoClashWarnT > 0f) || (isR12 && e.phase == ShinjukuPhase.YujiDomainBattle)) && !e.hwbActive && e.cdHwb <= 0.02f);

                // Unlimited Void / Basketball Domain clash & stun
                bool showUvBanner = e.uvClashActive || (isR10 && e.yujoClashWarnT > 0f);
                _uvClashBox.SetActive(showUvBanner);
                if (e.uvClashActive)
                {
                    _uvClashLbl.text = $"「无量空处」！{e.uvClashT:F1} 秒内按 [Q] 开启伏魔御厨子对抗！";
                    _uvClashFill.anchorMax = new Vector2(Mathf.Clamp01(e.uvClashT / 5.0f), 1f);
                }
                else if (isR10 && e.yujoClashWarnT > 0f)
                {
                    _uvClashLbl.text = $"缩壳·无量空处！{e.yujoClashWarnT:F1}s 内按 [Q] 御厨子对拼 (需满1000咒力) 或 [X] 弥虚葛笼！";
                    _uvClashFill.anchorMax = new Vector2(Mathf.Clamp01(e.yujoClashWarnT / ShinjukuEngine.YUJO_CLASH_WARN), 1f);
                }
                _uvStunOverlay.SetActive(e.playerStunT > 0f || (isR10 && e.phase == ShinjukuPhase.YujoPurpleClimax));
                if (isR10 && e.phase == ShinjukuPhase.YujoPurpleClimax)
                {
                    _uvStunLbl.text = e.yujoPurpleStage == 0
                        ? "狗卷棘（录音机）：「别动（动くな）！！」"
                        : "乙骨忧太：「九纲、偏光、乌与声明、表里之间——虚式·『茈』！！」";
                }
                else if (e.playerStunT > 0f)
                {
                    _uvStunLbl.text = $"「无量空处」大脑信息过载 · 无法操作 ({e.playerStunT:F1}s)";
                }
            }

            // Subtitle Banner (lifts cleanly above stacked dual Boss bars in Rounds 3, 4, 7 & 8!)
            bool showSub = !showBlack && !string.IsNullOrEmpty(e.subtitleText) && e.phase != ShinjukuPhase.OpeningDodge;
            _subtitleBox.SetActive(showSub);
            if (showSub)
            {
                RectTransform sRt = _subtitleBox.GetComponent<RectTransform>();
                float subBottom = isDualBoss ? 206f : 152f;
                sRt.offsetMin = new Vector2(-470f, subBottom);
                sRt.offsetMax = new Vector2(470f, subBottom + 66f);
                _subtitleLbl.text = e.subtitleText;
                Color acc = e.subtitleColorKind == 1f ? new Color(0.45f, 0.85f, 1f)
                    : (e.subtitleColorKind == 2f ? new Color(1f, 0.34f, 0.36f)
                    : (e.subtitleColorKind == 3f ? new Color(0.84f, 0.36f, 1f)
                    : (e.subtitleColorKind == 4f ? new Color(1f, 0.22f, 0.28f)
                    : new Color(1f, 0.84f, 0.36f))));
                _subtitleAccent.color = acc;
            }
            if (_toastBox != null && _toastBox.activeSelf)
            {
                RectTransform trt = _toastBox.GetComponent<RectTransform>();
                float tb = showSub ? (isDualBoss ? 280f : 228f) : 206f;
                trt.offsetMin = new Vector2(-260f, tb);
                trt.offsetMax = new Vector2(260f, tb + 34f);
            }

            // Finale Button: 「龙鳞、反发、成双之流星」
            _worldSlashBtnGo.SetActive(e.worldSlashUnlocked && e.phase == ShinjukuPhase.Battle && !paused);
            if (_worldSlashBtnGo.activeSelf)
            {
                float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 7f);
                _worldSlashBtnImg.color = Color.Lerp(new Color(0.14f, 0.02f, 0.05f, 0.96f), new Color(0.32f, 0.04f, 0.08f, 0.98f), pulse);
            }

            _pauseModal.SetActive(paused);
            bool isEnd = e.phase == ShinjukuPhase.Victory || e.phase == ShinjukuPhase.Defeat;
            _endModal.SetActive(isEnd);
            if (isEnd)
            {
                if (e.phase == ShinjukuPhase.Victory)
                {
                    if (e.finaleEndingKind == 3)
                    {
                        _endTitleLbl.text = "漫威联动大胜利 · 宿傩化作宿坨！";
                        _endSubLbl.text = "胖蜘蛛侠高喊「宿傩的爸爸是宿建国！」终结了 250,000 HP 终极宿傩！\n宿傩哭喊「我不跟你们玩了」化作一滩宿坨——多元宇宙与新宿双双获救！";
                    }
                    else if (e.finaleEndingKind == 1)
                    {
                        _endTitleLbl.text = "原著真结局 · 诅咒之王的落幕";
                        _endSubLbl.text = "钉崎野蔷薇「共鸣」贯穿灵魂，虎杖悠仁在「神秘农家乐」以终极黑闪剥离伏黑惠。\n两面宿傩化作黑泥嘶吼消散——《新宿决战》十二连战全章完结！";
                    }
                    else if (e.finaleEndingKind == 2)
                    {
                        _endTitleLbl.text = "IF 隐藏结局 · 天上天下唯我独尊";
                        _endSubLbl.text = "宿傩强撑野蔷薇「共鸣」重创，极限闪避终极黑闪并碾碎「神秘农家乐」领域！\n十二连战全员败北——诅咒之王君临新宿！";
                    }
                    else if (e.r10Active)
                    {
                        _endTitleLbl.text = "十连战制霸 · 宿傩胜";
                        _endSubLbl.text = "五条悟至乙骨忧太（骨条悟）十连战全员击破！新宿决战阶段制霸达成！";
                    }
                    else if (e.r9Active)
                    {
                        _endTitleLbl.text = "九连战制霸 · 宿傩胜";
                        _endSubLbl.text = "五条悟至东堂葵全员败北！第 10 战：乙骨忧太（骨条悟）即将降临！";
                    }
                    else if (e.r8Active)
                    {
                        _endTitleLbl.text = "八连战制霸 · 宿傩胜";
                        _endSubLbl.text = "99 秒伏魔御厨子与究极「灶·开」焚城！第 9 战：东堂葵「不义游戏·改」即将上线！";
                    }
                    else if (e.r6Active)
                    {
                        _endTitleLbl.text = "六连战制霸 · 宿傩胜";
                        _endSubLbl.text = "五条悟、鹿紫云一、日车宽见、乙骨忧太、虎杖悠仁、禅院真希与日下部笃也尽数败北！";
                    }
                    else if (e.r4Active)
                    {
                        _endTitleLbl.text = "四连战制霸 · 宿傩胜";
                        _endSubLbl.text = "五条悟、鹿紫云一、日车宽见、乙骨忧太与虎杖悠仁尽数败北！";
                    }
                    else if (e.r3Active)
                    {
                        _endTitleLbl.text = "三连战制霸 · 宿傩胜";
                        _endSubLbl.text = "五条悟、鹿紫云一、虎杖悠仁与日车宽见尽数败北！";
                    }
                    else if (e.kashimoActive && e.kashimoHp <= 0f)
                    {
                        _endTitleLbl.text = "连战制霸 · 宿傩胜";
                        _endSubLbl.text = "击败五条悟与雷神鹿紫云一，新宿决战连战全胜！";
                    }
                    else
                    {
                        _endTitleLbl.text = "没能让宿傩大人尽兴";
                        _endSubLbl.text = "五条悟败北 · 空间斩「龙鳞、反发、成双之流星」终结了新宿决战";
                    }
                    _endTitleLbl.color = new Color(1f, 0.86f, 0.34f);
                }
                else
                {
                    if (e.marvelActive)
                    {
                        _endTitleLbl.text = "败 北 · 胖蜘蛛侠力竭";
                        _endSubLbl.text = "250,000 HP 全技能宿傩过于强大……半血开启 [Q] 流逝凄惨庭可封印其御厨子并施加30s剧毒！";
                    }
                    else if (e.r12Active)
                    {
                        _endTitleLbl.text = "败 北 · 陨落于「神秘农家乐」";
                        _endSubLbl.text = "灵魂境界的斩击与伏黑惠影潭联手终结了两面宿傩……点击再战新宿重试！";
                    }
                    else if (e.r11Active)
                    {
                        _endTitleLbl.text = "败 北 · 败于雅各布天梯下";
                        _endSubLbl.text = "来栖华（天使）的雅各布天梯与虎杖东堂连携终结了两面宿傩……点击再战新宿重试！";
                    }
                    else if (e.r10Active)
                    {
                        _endTitleLbl.text = "败 北 · 败于乙骨忧太（骨条悟）";
                        _endSubLbl.text = "缩壳无量空处与未完全掌控的虚式·「茈」终结了两面宿傩……点击再战新宿重试！";
                    }
                    else if (e.r9Active)
                    {
                        _endTitleLbl.text = "败 北 · 败于不义游戏兄弟连携";
                        _endSubLbl.text = "东堂葵颤音琴换位与觉醒虎杖的黑闪终结了两面宿傩……点击再战新宿重试！";
                    }
                    else if (e.r8Active)
                    {
                        _endTitleLbl.text = "败 北 · 败于兄弟连携之下";
                        _endSubLbl.text = "觉醒虎杖的七连黑闪与胀相赤血操术终结了两面宿傩……点击再战新宿重试！";
                    }
                    else if (e.r7Active)
                    {
                        _endTitleLbl.text = "败 北 · 败于祈祷歌与心抓";
                        _endSubLbl.text = "米格尔与拉鲁的硬核控场联手终结了两面宿傩……点击再战新宿重试！";
                    }
                    else if (e.r6Active)
                    {
                        _endTitleLbl.text = "败 北 · 败于最强一级之手";
                        _endSubLbl.text = "日下部笃也的新阴流居合终结了两面宿傩……点击再战新宿重试！";
                    }
                    else if (e.r5Active)
                    {
                        _endTitleLbl.text = "败 北 · 陨落于释魂刀下";
                        _endSubLbl.text = "零咒力天与咒缚・禅院真希斩落了宿傩……点击再战新宿重试！";
                    }
                    else if (e.r4Active)
                    {
                        _endTitleLbl.text = "败 北 · 败于真赝相爱围剿";
                        _endSubLbl.text = "雅各布天梯与乙骨、虎杖、里香的连携攻势终结了两面宿傩……点击再战新宿重试！";
                    }
                    else if (e.r3Active)
                    {
                        _endTitleLbl.text = "败 北 · 败于高专双雄之手";
                        _endSubLbl.text = "虎杖悠仁与日车宽见的联手攻势终结了两面宿傩……点击再战新宿重试！";
                    }
                    else if (e.kashimoActive)
                    {
                        _endTitleLbl.text = "败 北 · 陨落于雷神之手";
                        _endSubLbl.text = "幻兽琥珀的雷电吞没了原身宿傩……点击再战新宿重试！";
                    }
                    else
                    {
                        _endTitleLbl.text = "败 北 · 宿傩陨落";
                        _endSubLbl.text = "无量空处与虚式·「茈」吞没了一切。点击再战新宿重试！";
                    }
                    _endTitleLbl.color = new Color(0.95f, 0.26f, 0.34f);
                }
            }
        }

        private void ApplySkillBarLayout(int mode)
        {
            _skBarLayoutMode = mode;
            if (_skBarRt == null || _skBorders[4] == null || _skBorders[8] == null) return;
            if (mode == 3)
            {
                // Marvel Fat Spider-Man 7-slot bar
                string[] mKeys = { "左键", "右键", "E", "Q", "C", "F", "Shift" };
                string[] mNames = { "红肠", "蜘蛛丝", "砸口", "流逝凄惨庭", "蚁人去哪里了", "MJ！", "闪避" };
                _skBarRt.offsetMin = new Vector2(-438f, 10f);
                _skBarRt.offsetMax = new Vector2(438f, 84f);
                for (int i = 0; i < 7; i++)
                {
                    _skBorders[i].gameObject.SetActive(true);
                    if (_skKeyLbls[i] != null) _skKeyLbls[i].text = "[" + mKeys[i] + "]";
                    if (_skNameLbls[i] != null) _skNameLbls[i].text = mNames[i];
                    RectTransform rt = _skBorders[i].rectTransform;
                    float x0 = 0.008f + i * 0.141f;
                    rt.anchorMin = new Vector2(x0, 0.08f);
                    rt.anchorMax = new Vector2(x0 + 0.134f, 0.92f);
                }
                _skBorders[7].gameObject.SetActive(false);
                _skBorders[8].gameObject.SetActive(false);
                return;
            }
            // Restore original Sukuna skill labels
            string[] sKeys = { "左键", "右键", "E", "Q", "C", "F", "Shift", "Z", "X" };
            string[] sNames = { "解", "捌", "灶「开」", "伏魔御厨子", "十种影法术", "反转术式", "闪避", "世界斩", "弥虚葛笼" };
            for (int i = 0; i < 9; i++)
            {
                if (_skKeyLbls[i] != null) _skKeyLbls[i].text = "[" + sKeys[i] + "]";
                if (_skNameLbls[i] != null) _skNameLbls[i].text = sNames[i];
            }
            _skBorders[7].gameObject.SetActive(true);
            bool showTen = (mode == 0);
            bool showHwb = (mode == 2);
            _skBorders[4].gameObject.SetActive(showTen);
            _skBorders[8].gameObject.SetActive(showHwb);

            if (mode == 1)
            {
                _skBarRt.offsetMin = new Vector2(-384f, 10f);
                _skBarRt.offsetMax = new Vector2(384f, 84f);
                int[] visible = { 0, 1, 2, 3, 5, 6, 7 };
                for (int vis = 0; vis < visible.Length; vis++)
                {
                    RectTransform rt = _skBorders[visible[vis]].rectTransform;
                    float x0 = 0.009f + vis * 0.141f;
                    rt.anchorMin = new Vector2(x0, 0.08f);
                    rt.anchorMax = new Vector2(x0 + 0.134f, 0.92f);
                }
            }
            else if (mode == 2)
            {
                _skBarRt.offsetMin = new Vector2(-438f, 10f);
                _skBarRt.offsetMax = new Vector2(438f, 84f);
                int[] visible = { 0, 1, 2, 3, 5, 6, 7, 8 };
                for (int vis = 0; vis < visible.Length; vis++)
                {
                    RectTransform rt = _skBorders[visible[vis]].rectTransform;
                    float x0 = 0.008f + vis * 0.1235f;
                    rt.anchorMin = new Vector2(x0, 0.08f);
                    rt.anchorMax = new Vector2(x0 + 0.117f, 0.92f);
                }
            }
            else
            {
                _skBarRt.offsetMin = new Vector2(-438f, 10f);
                _skBarRt.offsetMax = new Vector2(438f, 84f);
                for (int i = 0; i < 8; i++)
                {
                    RectTransform rt = _skBorders[i].rectTransform;
                    float x0 = 0.008f + i * 0.1235f;
                    rt.anchorMin = new Vector2(x0, 0.08f);
                    rt.anchorMax = new Vector2(x0 + 0.117f, 0.92f);
                }
            }
        }

        private void SyncMarvelHud(ShinjukuEngine e, bool paused, bool isFps, bool showCursorHint)
        {
            if (_heianBannerBox != null) _heianBannerBox.SetActive(false);
            if (_kashimoPlaqueRight != null) _kashimoPlaqueRight.SetActive(false);
            if (_kashimoPlaqueLeft != null) _kashimoPlaqueLeft.SetActive(false);
            if (_trialModal != null) _trialModal.SetActive(false);
            if (_adaptBox != null) _adaptBox.SetActive(false);
            if (_adaptHintBox != null) _adaptHintBox.SetActive(false);
            if (_mahoMiniBox != null) _mahoMiniBox.SetActive(false);
            if (_agitoMiniBox != null) _agitoMiniBox.SetActive(false);
            if (_r3SecondBarBox != null) _r3SecondBarBox.SetActive(false);
            if (_uvClashBox != null) _uvClashBox.SetActive(false);
            if (_uvStunOverlay != null) _uvStunOverlay.SetActive(false);
            if (_worldSlashBtnGo != null) _worldSlashBtnGo.SetActive(false);
            if (_chantBox != null) _chantBox.SetActive(false);
            if (_heartCatchOverlay != null) _heartCatchOverlay.color = new Color(0f, 0f, 0f, 0f);

            bool inBattle = e.phase == ShinjukuPhase.MarvelBattle;
            _hudRoot.SetActive(inBattle);
            if (inBattle)
            {
                _sukunaNameLbl.text = e.spideyClownForm ? "小丑蜘蛛侠 · 流逝凄惨庭" : "胖蜘蛛侠 · 漫威援军";
                _sukunaNameLbl.color = e.spideyClownForm ? new Color(1f, 0.88f, 0.24f) : new Color(1f, 0.42f, 0.46f);
                _sukunaHpFill.anchorMax = new Vector2(Mathf.Clamp01(e.spideyHp / e.spideyMaxHp), 1f);
                _sukunaHpLag.anchorMax = new Vector2(Mathf.Clamp01(e.spideyHpLag / e.spideyMaxHp), 1f);
                int hpPct = Mathf.RoundToInt(e.spideyHp / e.spideyMaxHp * 100f);
                _sukunaHpLbl.text = $"{Mathf.CeilToInt(e.spideyHp)} / {(int)e.spideyMaxHp} ({hpPct}%)";

                if (_sukunaCeFill != null)
                {
                    int mod = e.spideySausageCount % ShinjukuEngine.SAUSAGE_WEB_EVERY;
                    float frac = mod / (float)ShinjukuEngine.SAUSAGE_WEB_EVERY;
                    _sukunaCeFill.anchorMax = new Vector2(frac, 1f);
                    _sukunaCeLag.anchorMax = new Vector2(frac, 1f);
                    bool canUlt = e.spideyHp <= e.spideyMaxHp * 0.50f && e.cdMarvelUlt <= 0.02f;
                    _sukunaCeFillImg.color = canUlt ? new Color(1f, 0.80f, 0.22f) : new Color(0.92f, 0.26f, 0.30f);
                    _sukunaCeLbl.text = canUlt
                        ? "★ 半血已达！按 [Q] 开启「流逝凄惨庭」！"
                        : $"红肠连击 {mod} / 10（满10下发射蜘蛛丝附着3s）";
                }

                if (_lightningBox != null)
                {
                    bool showStat = e.bossSukunaShrinePermDisabled || e.marvelPoisonT > 0f || e.marvelAntManT > 0f || e.mjSpideyAlive;
                    _lightningBox.SetActive(showStat);
                    if (showStat)
                    {
                        if (e.bossSukunaShrinePermDisabled)
                        {
                            _lightningBox.GetComponent<Image>().color = new Color(0.32f, 0.14f, 0.06f, 0.94f);
                            _lightningLbl.text = e.marvelPoisonT > 0f
                                ? $"毒{e.marvelPoisonT:F1}s(-50/0.1s) | {e.bossSukunaShrineSealReason}"
                                : $"御厨子永久失效：{e.bossSukunaShrineSealReason}";
                            _lightningLbl.color = new Color(1f, 0.88f, 0.38f);
                        }
                        else if (e.marvelPoisonT > 0f)
                        {
                            _lightningBox.GetComponent<Image>().color = new Color(0.28f, 0.24f, 0.06f, 0.92f);
                            _lightningLbl.text = $"☠ 屎黄剧毒 {e.marvelPoisonT:F1}s（每0.1秒 -50生命）";
                            _lightningLbl.color = new Color(1f, 0.92f, 0.36f);
                        }
                        else if (e.marvelAntManT > 0f)
                        {
                            _lightningBox.GetComponent<Image>().color = new Color(0.32f, 0.08f, 0.12f, 0.92f);
                            _lightningLbl.text = $"🐜 蚁人潜入定身中 {e.marvelAntManT:F1}s";
                            _lightningLbl.color = new Color(1f, 0.62f, 0.62f);
                        }
                        else
                        {
                            _lightningBox.GetComponent<Image>().color = new Color(0.08f, 0.28f, 0.20f, 0.92f);
                            _lightningLbl.text = $"🕷 MJ！助阵中 {e.mjSpideyT:F1}s（持续回血50%）";
                            _lightningLbl.color = new Color(0.56f, 1f, 0.78f);
                        }
                    }
                }

                if (_execWarnBox != null)
                {
                    bool wShrine = e.bossSukunaShrineActive;
                    bool wWs = e.bossSukunaWorldSlashChantT > 0f;
                    bool wFuga = e.bossSukunaFugaChargeT > 0f;
                    _execWarnBox.SetActive(wShrine || wWs || wFuga);
                    if (wShrine)
                    {
                        _execWarnBox.GetComponent<Image>().color = new Color(0.38f, 0.06f, 0.10f, 0.94f);
                        _execWarnLbl.text = "⚠ 宿傩展开「伏魔御厨子」！半血按 [Q] 流逝凄惨庭对冲消除！";
                    }
                    else if (wWs)
                    {
                        _execWarnBox.GetComponent<Image>().color = new Color(0.36f, 0.12f, 0.06f, 0.94f);
                        _execWarnLbl.text = $"⚠ 宿傩吟唱「世界斩」({e.bossSukunaWorldSlashChantT:F1}s) — 闪避或 [C] 蚁人打断！";
                    }
                    else if (wFuga)
                    {
                        _execWarnBox.GetComponent<Image>().color = new Color(0.38f, 0.18f, 0.04f, 0.94f);
                        _execWarnLbl.text = $"⚠ 宿傩蓄力「灶·开」({e.bossSukunaFugaChargeT:F1}s)！";
                    }
                }

                _gojoBarBox.SetActive(true);
                _gojoBarBgImg.color = new Color(0.14f, 0.04f, 0.08f, 0.88f);
                _gojoNameLbl.text = "终极两面宿傩 · 全技能形态 (10倍五条悟)";
                _gojoHpFill.anchorMax = new Vector2(Mathf.Clamp01(e.bossSukunaHp / e.bossSukunaMaxHp), 1f);
                _gojoHpFill.GetComponent<Image>().color = e.marvelPoisonT > 0f ? new Color(0.76f, 0.62f, 0.14f) : new Color(0.92f, 0.16f, 0.24f);
                _gojoHpLag.anchorMax = new Vector2(Mathf.Clamp01(e.bossSukunaHpLag / e.bossSukunaMaxHp), 1f);
                int bPct = Mathf.RoundToInt(e.bossSukunaHp / e.bossSukunaMaxHp * 100f);
                _gojoHpLbl.text = $"{Mathf.CeilToInt(e.bossSukunaHp)} / {(int)e.bossSukunaMaxHp} ({bPct}%)";
                if (e.bossSukunaShrinePermDisabled)
                {
                    _gojoStateBadge.text = "[御厨子永久失效]";
                    _gojoStateBadge.color = new Color(1f, 0.72f, 0.32f);
                }
                else if (e.marvelAntManT > 0f)
                {
                    _gojoStateBadge.text = $"[定身 {e.marvelAntManT:F1}s]";
                    _gojoStateBadge.color = new Color(1f, 0.42f, 0.42f);
                }
                else if (e.marvelSukunaWebT > 0f)
                {
                    _gojoStateBadge.text = $"[蛛丝减速 {e.marvelSukunaWebT:F1}s]";
                    _gojoStateBadge.color = new Color(0.88f, 0.94f, 1f);
                }
                else
                {
                    _gojoStateBadge.text = "[5%血终结]";
                    _gojoStateBadge.color = new Color(1f, 0.84f, 0.38f);
                }

                if (_skBarLayoutMode != 3) ApplySkillBarLayout(3);
                SyncSkill(0, e.cdSausage, ShinjukuEngine.SAUSAGE_CD, $"{e.spideySausageCount % 10}/10出丝", e.spideySausageCount % 10 == 9);
                SyncSkill(1, e.cdSpideyWeb, ShinjukuEngine.SPIDEY_WEB_CD, "减速/微伤", false);
                SyncSkill(2, e.cdZakou, ShinjukuEngine.ZAKOU_CD, "白袜浣熊×6", false);
                bool canUltNow = e.spideyHp <= e.spideyMaxHp * 0.50f && e.cdMarvelUlt <= 0.02f;
                SyncSkill(3, e.cdMarvelUlt, ShinjukuEngine.MARVEL_ULT_CD, e.marvelDomainActive ? $"维持{e.marvelUltT:F1}s" : (e.spideyHp <= e.spideyMaxHp * 0.50f ? "可开大!" : "需半血"), canUltNow);
                SyncSkill(4, e.cdAntMan, ShinjukuEngine.ANTMAN_CD, e.marvelAntManT > 0f ? $"定身{e.marvelAntManT:F1}s" : "定身5s", false);
                SyncSkill(5, e.cdMj, ShinjukuEngine.MJ_CD, e.mjSpideyAlive ? $"回血{e.mjSpideyT:F1}s" : "回50%血", false);
                SyncSkill(6, e.cdSpideyDash, ShinjukuEngine.SPIDEY_DASH_CD, "闪避", false);

                _camBtnLbl.text = isFps ? "第三人称 [V]" : "第一人称 [V]";
                _lockBtnLbl.text = e.lockOn ? "锁定:开 [Tab]" : "锁定:关 [Tab]";
                _cursorHintBox.SetActive(showCursorHint);
            }

            bool showSub = !string.IsNullOrEmpty(e.subtitleText);
            _subtitleBox.SetActive(showSub);
            if (showSub)
            {
                RectTransform sRt = _subtitleBox.GetComponent<RectTransform>();
                sRt.offsetMin = new Vector2(-470f, 152f);
                sRt.offsetMax = new Vector2(470f, 218f);
                _subtitleLbl.text = e.subtitleText;
                _subtitleAccent.color = e.subtitleColorKind == 4f ? new Color(1f, 0.24f, 0.28f)
                    : (e.subtitleColorKind == 1f ? new Color(0.45f, 0.85f, 1f) : new Color(1f, 0.84f, 0.36f));
            }
            if (_toastBox != null && _toastBox.activeSelf)
            {
                RectTransform trt = _toastBox.GetComponent<RectTransform>();
                float tb = showSub ? 228f : 206f;
                trt.offsetMin = new Vector2(-280f, tb);
                trt.offsetMax = new Vector2(280f, tb + 34f);
            }

            _pauseModal.SetActive(paused);
            _endModal.SetActive(false);
        }

        private void SyncSkill(int idx, float cd, float maxCd, string sub, bool highlightGold)
        {
            bool onCd = cd > 0.02f;
            float frac = onCd ? Mathf.Clamp01(cd / maxCd) : 0f;
            _skMasks[idx].anchorMax = new Vector2(1f, frac);
            _skCdLbls[idx].text = onCd ? (cd >= 10f ? $"{Mathf.CeilToInt(cd)}" : $"{cd:F1}s") : "";
            _skSubLbls[idx].text = onCd ? "冷却" : sub;
            _skBorders[idx].color = highlightGold ? new Color(1f, 0.86f, 0.24f, 1f)
                : (onCd ? new Color(0.45f, 0.26f, 0.26f, 0.82f) : new Color(0.40f, 0.82f, 0.62f, 0.92f));
            _skSubLbls[idx].color = highlightGold ? new Color(1f, 0.92f, 0.36f)
                : (onCd ? new Color(1f, 0.56f, 0.42f) : new Color(0.76f, 0.96f, 0.82f));
        }

        private Image MakeFullImg(Transform parent, string name, Color col)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Image img = go.AddComponent<Image>();
            img.color = col; img.raycastTarget = false;
            RectTransform rt = img.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            return img;
        }

        private GameObject MakePanel(Transform parent, string name, Color bg, Vector2 aMin, Vector2 aMax, Vector2 pMin, Vector2 pMax)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Image img = go.AddComponent<Image>(); img.color = bg;
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = aMin; rt.anchorMax = aMax; rt.offsetMin = pMin; rt.offsetMax = pMax;
            return go;
        }

        private Text MakeLabel(Transform parent, string txt, int size, Color col, TextAnchor align, Vector2 aMin, Vector2 aMax)
        {
            GameObject go = new GameObject("Lbl");
            go.transform.SetParent(parent, false);
            Text t = go.AddComponent<Text>();
            t.font = _font; t.text = txt; t.fontSize = size; t.color = col; t.alignment = align;
            t.raycastTarget = false; t.supportRichText = true;
            RectTransform rt = t.GetComponent<RectTransform>();
            rt.anchorMin = aMin; rt.anchorMax = aMax; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            return t;
        }

        private GameObject MakeBtn(Transform parent, string label, Color bg, Vector2 aMin, Vector2 aMax, Vector2 pMin, Vector2 pMax, Action onClick, int fs)
        {
            GameObject go = MakePanel(parent, "Btn_" + label, bg, aMin, aMax, pMin, pMax);
            Button b = go.AddComponent<Button>();
            b.onClick.AddListener(delegate { onClick?.Invoke(); });
            MakeLabel(go.transform, label, fs, Color.white, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one);
            return go;
        }

        public void SyncInvertMouseX(bool inv)
        {
            if (_pauseInvXLbl != null)
                _pauseInvXLbl.text = inv ? "鼠标水平反转：开（点击切换）" : "鼠标水平反转：关（点击切换）";
        }

        private Slider MakeSlider(Transform parent, string label, float yAnchor, float val)
        {
            MakeLabel(parent, label, 14, new Color(0.95f, 0.88f, 0.72f), TextAnchor.MiddleRight, new Vector2(0.06f, yAnchor), new Vector2(0.24f, yAnchor + 0.08f));
            GameObject slGo = new GameObject("Sl_" + label);
            slGo.transform.SetParent(parent, false);
            RectTransform rt = slGo.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.28f, yAnchor + 0.02f); rt.anchorMax = new Vector2(0.90f, yAnchor + 0.06f); rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            MakePanel(slGo.transform, "BG", new Color(0.24f, 0.16f, 0.24f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            GameObject fill = MakePanel(slGo.transform, "Fill", new Color(1f, 0.76f, 0.26f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Slider sl = slGo.AddComponent<Slider>();
            sl.minValue = 0f; sl.maxValue = 1.5f; sl.value = val; sl.fillRect = fill.GetComponent<RectTransform>();
            sl.onValueChanged.AddListener(delegate
            {
                if (_slMaster != null && _slBgm != null && _slSfx != null)
                    onVolumesChanged?.Invoke(_slMaster.value, _slBgm.value, _slSfx.value);
            });
            return sl;
        }
    }
}
