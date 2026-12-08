using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SixTargets
{
    public sealed class HudController : MonoBehaviour
    {
        private readonly IAnalysisTextureCache _chartCache = new AnalysisTextureCache(48);
        private readonly IBlock1Metrics _block1Metrics = new Block1Metrics();
        private readonly IAnalysisAgent _analysisAgent = new LocalAnalysisAgent();
        private SixTargetsGame _game;
        private Font _font;
        private Font _latinFont;
        private Font _monoFont;

        private GameObject _hudRoot;
        private GameObject _menuRoot;
        private GameObject _pauseRoot;
        private GameObject _resultRoot;
        private GameObject _userRoot;
        private GameObject _analysisRoot;
        private GameObject _calibSetupRoot;
        private GameObject _calibRoot;
        private GameObject _calibResultRoot;
        private GameObject _countdownRoot;
        private GameObject _crosshairRoot;
        private GameObject _hitMarkerRoot;
        private GameObject _floatingRoot;
        private GameObject _toastRoot;
        private Image _goFlash;
        private CanvasGroup _floatingGroup;
        private CanvasGroup _toastGroup;

        private Text _timer;
        private Text _score;
        private Text _hits;
        private Text _accuracy;
        private Text _targetCount;
        private Text _combo;
        private Text _heading;
        private Text _bestHud;
        private Text _footer;
        private Text _menuControls;
        private Text _pauseHint;
        private Text _countdownNumber;
        private Text _hitMarker;
        private Text _floatingScore;
        private Text _toastText;
        private Text _pauseStats;
        private Text _pauseSens;
        private Text _menuBest;
        private Text _menuSens;
        private Text _menuUser;
        private Text _userCurrent;
        private Text _userError;
        private InputField _userInput;
        private RectTransform _userRowsRoot;
        private Text _analysisHeader;
        private Text _analysisTitle;
        private Text _analysisSub;
        private Text _analysisStats;
        private Text _analysisFindings;
        private Text _analysisTooltip;
        private Image _analysisTooltipBg;
        private Text _analysisSummary;
        private Text _sankeyAiText;
        private Text _petalSelectionLabel;
        private Text _trajectoryLabel;
        private readonly RectTransform[] _nRows = new RectTransform[3];
        private readonly Text[] _nDpiLabels = new Text[3];
        private readonly Image[] _nDots = new Image[3];
        private readonly Image[] _nHighFills = new Image[3];
        private readonly Image[] _nLowFills = new Image[3];
        private readonly Text[,] _nScoreLabels = new Text[3, 6];
        private readonly Image[,] _nScoreRings = new Image[3, 6];
        private readonly RawImage[] _nQuadrants = new RawImage[4];
        private Text _nAiText;
        private RawImage _nProfileChart;
        private List<AnalysisHistoryRecord> _nRecords;
        private DpiCalibration.Session _nSession;
        private int _nSelectedPetal;
        private RawImage _nDecisionChart;
        private RawImage _nPhaseChart;
        private Text _nDecisionText;
        private readonly Image[] _nHistDots = new Image[6];
        private readonly Text[] _nHistScores = new Text[6];
        private readonly Image[] _nDpiBars = new Image[3];
        private readonly Text[] _nDpiBarLabels = new Text[3];
        private readonly string[] _nHistPaths = new string[6];
        private int _nFilterDpi;
        private int _nSelectedQuadrant = -1;
        private Text _nDecisionMode;
        private Text _nDecisionHover;
        private readonly Text[] _nDecisionNodeLabels = new Text[8];
        private Text _nAiMode;
        private Text _nModelText;
        [System.Serializable] private sealed class ModelCi { public float x; public float y; }
        [System.Serializable] private sealed class ModelPrimary { public int matched_choices; public float p_direction; public float p_distance; public float x; public float[] ci; }
        [System.Serializable] private sealed class ModelRoot { public string evidence; public ModelPrimary primary; }
        private Text _nPhaseMode;
        private Text _nTerrainSub;
        private bool _llmBusy;
        private string _llmSignature = "";
        [System.Serializable] private sealed class LlmChoice { public LlmMessage message; }
        [System.Serializable] private sealed class LlmMessage { public string content; }
        [System.Serializable] private sealed class LlmResponse { public LlmChoice[] choices; }
        private float _nDecisionZoom = 1f;
        private Vector2 _nDecisionPan;
        private bool _nDecisionDragging;
        private Vector2 _nDecisionDragLast;
        private readonly Text[] _nPhaseLabels = new Text[5];
        private readonly float[] _nQuadZoom = { 1f, 1f, 1f, 1f };
        private readonly Text[] _nQuadZoomLabels = new Text[4];
        private readonly Text[] _nQuadScaleLabels = new Text[4];
        private readonly int[] _nRowDpi = new int[3];
        private readonly string[,] _nScorePaths = new string[3, 6];
        private readonly bool[] _nRowActive = new bool[3];
        private Slider _nDpiSlider;
        private Text _nDpiWindowText;
        private int _nDpiOffset;
        private readonly Vector2[] _nQuadPan = new Vector2[4];
        private int _nQuadDragging = -1;
        private Vector2 _nQuadDragLast;
        private Texture2D _nProfileTexture;
        private Sprite _nDotSprite;
        private Sprite _nRingSprite;
        private DpiCalibration.Session _hoverSession;
        private int[] _hoverShots;
        private int[] _hoverCounts;
        private int _hoverMaxCount;
        private RawImage _analysisProfileChart;
        private Text _analysisProfileLabel;
        private Text _profileSummaryText;
        private Text _reactionSummaryText;
        private Text _reactionSub;
        private Texture2D _analysisProfileTexture;
        private int _selectedPetal;
        private float _analysisClickReadyAt;
        private RawImage _miniHistoryChart;
        private RawImage _miniDpiChart;
        private Texture2D _miniHistoryTexture;
        private Texture2D _miniDpiTexture;
        private Slider _historySlider;
        private Slider _dpiSlider;
        private int _historyWindowOffset;
        private int _dpiWindowOffset;
        private int _historyFocus;
        private int _dpiFocus;
        private Image _historyFocusImage;
        private Image _dpiFocusImage;
        private int _builtHistoryOffset = -1;
        private int _builtDpiOffset = -1;
        private Image _historyHighFill;
        private Image _historyLowFill;
        private Image _dpiHighFill;
        private Image _dpiLowFill;
        private Text _historyHighLabel;
        private Text _currentDpiLabel;
        private Text _historyLowLabel;
        private Text _dpiHighLabel;
        private Text _dpiLowLabel;
        private readonly Text[] _historyRingLabels = new Text[10];
        private readonly Text[] _dpiRingLabels = new Text[10];
        private readonly ComparisonSelection _comparison = new ComparisonSelection();
        private readonly QuadrantAnalysisAgent _quadrantAgent = new QuadrantAnalysisAgent();
        private readonly Image[] _historyCompareRings = new Image[3];
        private readonly Image[] _dpiCompareRings = new Image[3];
        private List<DpiCalibration.Session> _multiSessions;
        private int[][] _hoverMultiCounts;
        private int[][] _hoverMultiShots;
        private int _hoverMultiMaxTotal = 1;
        private bool _historyQueueMode;
        private bool _dpiQueueMode;
        private Text _comparisonQueueText;
        private RawImage _reactionChart;
        private RawImage _reactionChart2;
        private Texture2D _reactionTexture2;
        private DpiCalibration.Session _compareSession;
        private List<ReactionPoint> _reactionPointsA;
        private List<ReactionPoint> _reactionPointsB;
        private RawImage _trajectoryChart;
        private RawImage _sankeyChart;
        private Texture2D _reactionTexture;
        private Texture2D _trajectoryTexture;
        private Texture2D _sankeyTexture;
        private List<AnalysisHistoryRecord> _dashboardRecords;
        private List<ReactionPoint> _dashboardReaction;
        private string _lastProfileKey;
        private string _lastTrajectoryKey;
        private string _lastSankeyKey;
        private Text _analysisChartALabel;
        private Text _analysisChartBLabel;
        private RawImage _analysisChartA;
        private RawImage _analysisChartB;
        private Text[] _discLabels;
        private Texture2D _analysisTextureA;
        private Texture2D _analysisTextureB;
        private Text _resultRank;
        private Text _resultRankTitle;
        private Text _resultScore;
        private Text _resultBest;
        private Text _resultAccuracy;
        private Text _resultHits;
        private Text _resultMisses;
        private Text _resultCombo;
        private Text _resultAvg;
        private Text _resultTotalHits;
        private Text _resultMessage;
        private Text _resultBestScore;
        private Text _resultBestAccuracy;
        private Text _resultBestCombo;
        private Text _resultGames;
        private Text _resultDataInfo;
        private GameObject _newRecordBadge;
        private Text[] _calibSetupValues;
        private Text _calibSetupHint;
        private Text _calibBlock;
        private Text _calibDpi;
        private Text _calibTrial;
        private Text _calibHint;
        private Text _calibRecommend;
        private Text _calibSub;
        private Text _calibNote;
        private Text[] _calibRowDpi;
        private Text[] _calibRowHit;
        private Text[] _calibRowShot;
        private Text[] _calibRowError;
        private Text[] _calibRowSat;
        private CanvasGroup _resultGroup;
        private float _resultFade;

        private float _hitTimer;
        private float _floatingTime;
        private float _toastTime;
        private float _slowHudTimer;

        private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
        private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
        private static readonly Vector2 TopRight = new Vector2(1f, 1f);
        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 BottomLeft = new Vector2(0f, 0f);
        private static readonly Vector2 BottomCenter = new Vector2(0.5f, 0f);
        private static readonly Vector2 BottomRight = new Vector2(1f, 0f);

        public static HudController Create(SixTargetsGame game)
        {
            var go = new GameObject("HudController");
            var hud = go.AddComponent<HudController>();
            hud._game = game;
            hud.Build();
            return hud;
        }

        private void Build()
        {
            _font = LoadFont();
            _latinFont = LoadLatinFont();
            _monoFont = _latinFont;

            var canvasObject = new GameObject(
                "Canvas",
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);

            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.pixelPerfect = true;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            if (Object.FindObjectOfType<EventSystem>() == null)
            {
                new GameObject(
                    "EventSystem",
                    typeof(EventSystem),
                    typeof(StandaloneInputModule));
            }

            _goFlash = CreateImage(canvasObject.transform, "GoFlash", Palette.White);
            Stretch(_goFlash.rectTransform);
            _goFlash.color = new Color(1f, 1f, 1f, 0f);
            _goFlash.raycastTarget = false;

            _menuRoot = CreateRoot(canvasObject.transform, "Menu");
            _hudRoot = CreateRoot(canvasObject.transform, "Hud");
            _countdownRoot = CreateRoot(canvasObject.transform, "Countdown");
            _pauseRoot = CreateRoot(canvasObject.transform, "Pause");
            _resultRoot = CreateRoot(canvasObject.transform, "Result");
            _resultGroup = _resultRoot.AddComponent<CanvasGroup>();
            _userRoot = CreateRoot(canvasObject.transform, "Users");
            _analysisRoot = CreateRoot(canvasObject.transform, "Analysis");
            _calibSetupRoot = CreateRoot(canvasObject.transform, "CalibrationSetup");
            _calibRoot = CreateRoot(canvasObject.transform, "Calibration");
            _calibResultRoot = CreateRoot(canvasObject.transform, "CalibrationResult");

            BuildHud();
            BuildMenu();
            BuildCountdown();
            BuildPause();
            BuildResult();
            BuildUserManager();
            BuildNewAnalysis();
            BuildCalibrationSetup();
            BuildCalibration();
            BuildCalibrationResult();
            BuildTopLayer(canvasObject.transform);

            _menuRoot.SetActive(false);
            _hudRoot.SetActive(false);
            _pauseRoot.SetActive(false);
            _resultRoot.SetActive(false);
            _userRoot.SetActive(false);
            _analysisRoot.SetActive(false);
            _calibSetupRoot.SetActive(false);
            _calibRoot.SetActive(false);
            _calibResultRoot.SetActive(false);
            _countdownRoot.SetActive(false);
            _hitMarkerRoot.SetActive(false);
            _floatingRoot.SetActive(false);
            _toastRoot.SetActive(false);
        }

        private void BuildHud()
        {
            var root = _hudRoot.transform;

            var brand = TextAt(root, "Brand", "SIX TARGETS", 18, Palette.Ink,
                TopLeft, new Vector2(64f, 26f), new Vector2(360f, 28f), TextAnchor.UpperLeft);
            brand.fontStyle = FontStyle.Bold;

            TextAt(root, "SubBrand", "第一人称 · FIXED POSITION", 10, Palette.Muted,
                TopLeft, new Vector2(66f, 50f), new Vector2(360f, 18f), TextAnchor.UpperLeft);

            TextAt(root, "BestLabel", "BEST", 9, Palette.Dim,
                TopLeft, new Vector2(66f, 70f), new Vector2(80f, 14f), TextAnchor.UpperLeft);
            _bestHud = TextAt(root, "Best", "000000", 13, Palette.Ink,
                TopLeft, new Vector2(108f, 68f), new Vector2(160f, 18f), TextAnchor.UpperLeft);

            TextAt(root, "TimeLabel", "剩余时间  ·  TIME", 10, Palette.Muted,
                TopCenter, new Vector2(0f, 14f), new Vector2(260f, 18f), TextAnchor.UpperCenter);
            _timer = TextAt(root, "Time", "60.0", 44, Palette.Ink,
                TopCenter, new Vector2(0f, 24f), new Vector2(240f, 52f), TextAnchor.UpperCenter);
            _timer.fontStyle = FontStyle.Bold;
            TextAt(root, "Seconds", "SECONDS", 8, Palette.Dim,
                TopCenter, new Vector2(0f, 82f), new Vector2(160f, 14f), TextAnchor.UpperCenter);

            TextAt(root, "ScoreLabel", "分数  ·  SCORE", 10, Palette.Muted,
                TopLeft, new Vector2(900f, 16f), new Vector2(220f, 18f), TextAnchor.UpperLeft);
            _score = TextAt(root, "Score", "000000", 34, Palette.Ink,
                TopLeft, new Vector2(900f, 32f), new Vector2(220f, 40f), TextAnchor.UpperLeft);
            _score.fontStyle = FontStyle.Bold;
            _hits = TextAt(root, "Hits", "命中  0  /  0", 11, Palette.Muted,
                TopLeft, new Vector2(900f, 78f), new Vector2(220f, 18f), TextAnchor.UpperLeft);

            TextAt(root, "AccuracyLabel", "命中率  ·  ACCURACY", 9, Palette.Muted,
                TopRight, new Vector2(48f, 16f), new Vector2(220f, 16f), TextAnchor.UpperRight);
            _accuracy = TextAt(root, "Accuracy", "0.0%", 27, Palette.Dim,
                TopRight, new Vector2(48f, 32f), new Vector2(220f, 34f), TextAnchor.UpperRight);
            _accuracy.fontStyle = FontStyle.Bold;
            _targetCount = TextAt(root, "TargetCount", "目标  6 / 6", 10, Palette.Muted,
                TopRight, new Vector2(48f, 76f), new Vector2(220f, 16f), TextAnchor.UpperRight);

            TextAt(root, "ComboLabel", "COMBO", 9, Palette.Muted,
                BottomLeft, new Vector2(48f, 70f), new Vector2(100f, 14f), TextAnchor.LowerLeft);
            _combo = TextAt(root, "Combo", "×1.00", 30, Palette.Ink,
                BottomLeft, new Vector2(48f, 38f), new Vector2(160f, 36f), TextAnchor.LowerLeft);
            _combo.fontStyle = FontStyle.Bold;

            _footer = TextAt(root, "Footer",
                "移动鼠标 瞄准    ·    左键 射击    ·    [ ] 灵敏度    ·    ESC 暂停    ·    M 静音",
                11, Palette.Ink, BottomCenter, new Vector2(0f, 25f),
                new Vector2(800f, 20f), TextAnchor.LowerCenter);

            _heading = TextAt(root, "Heading", "LOOK +000°  FRONT", 8, Palette.Ink,
                BottomRight, new Vector2(48f, 58f), new Vector2(220f, 16f), TextAnchor.LowerRight);

            for (var i = 0; i < SixTargetsGame.TargetCount; i++)
            {
                var dot = TextAt(root, "Dot" + i, "●", 14, Palette.White,
                    BottomRight, new Vector2(150f - i * 18f, 28f),
                    new Vector2(16f, 16f), TextAnchor.MiddleCenter);
                AddOutline(dot, Palette.Black, 1f);
            }

            _crosshairRoot = new GameObject("Crosshair", typeof(RectTransform));
            var crossRect = _crosshairRoot.GetComponent<RectTransform>();
            crossRect.SetParent(root, false);
            crossRect.anchorMin = Center;
            crossRect.anchorMax = Center;
            crossRect.pivot = Center;
            crossRect.anchoredPosition = Vector2.zero;
            crossRect.sizeDelta = new Vector2(8f, 8f);

            var horizontal = CreateImage(_crosshairRoot.transform, "Horizontal", Palette.Black);
            var horizontalRect = horizontal.rectTransform;
            horizontalRect.anchorMin = Center;
            horizontalRect.anchorMax = Center;
            horizontalRect.pivot = Center;
            horizontalRect.sizeDelta = new Vector2(8f, 1f);
            horizontalRect.anchoredPosition = Vector2.zero;
            horizontal.raycastTarget = false;

            var vertical = CreateImage(_crosshairRoot.transform, "Vertical", Palette.Black);
            var verticalRect = vertical.rectTransform;
            verticalRect.anchorMin = Center;
            verticalRect.anchorMax = Center;
            verticalRect.pivot = Center;
            verticalRect.sizeDelta = new Vector2(1f, 8f);
            verticalRect.anchoredPosition = Vector2.zero;
            vertical.raycastTarget = false;
        }

        private void BuildMenu()
        {
            var root = _menuRoot.transform;

            var brand = TextAt(root, "Brand", "SIX TARGETS", 18, Palette.Ink,
                TopLeft, new Vector2(64f, 30f), new Vector2(360f, 28f), TextAnchor.UpperLeft);
            brand.fontStyle = FontStyle.Bold;
            TextAt(root, "SubBrand", "第一人称 · FIXED POSITION", 10, Palette.Muted,
                TopLeft, new Vector2(66f, 54f), new Vector2(360f, 18f), TextAnchor.UpperLeft);

            TextAt(root, "RangeLabel", "3D RANGE  /  WALL 01", 10, Palette.Dim,
                TopRight, new Vector2(48f, 34f), new Vector2(260f, 16f), TextAnchor.UpperRight);
            _menuBest = TextAt(root, "Best", "BEST  000000", 12, Palette.Ink,
                TopRight, new Vector2(48f, 54f), new Vector2(260f, 18f), TextAnchor.UpperRight);
            _menuSens = TextAt(root, "FovLabel", "FOV 103°   ·   SENS 0.400", 8, Palette.Muted,
                TopRight, new Vector2(48f, 76f), new Vector2(260f, 14f), TextAnchor.UpperRight);
            _menuUser = TextAt(root, "UserLabel", "用户 · 默认用户", 8, Palette.Dim,
                TopRight, new Vector2(48f, 94f), new Vector2(260f, 14f), TextAnchor.UpperRight);

            TextAt(root, "Kicker", "FIRST-PERSON AIM TRAINER", 12, Palette.Ink,
                TopLeft, new Vector2(64f, 118f), new Vector2(520f, 20f), TextAnchor.UpperLeft);
            TextAt(root, "KickerSub", "FIXED POSITION  /  360° LOOK", 10, Palette.Dim,
                TopLeft, new Vector2(64f, 140f), new Vector2(520f, 18f), TextAnchor.UpperLeft);

            var title = TextAt(root, "Title", "六目标射击", 88, Palette.Ink,
                TopLeft, new Vector2(64f, 166f), new Vector2(760f, 112f), TextAnchor.UpperLeft);
            title.fontStyle = FontStyle.Bold;
            AddOutline(title, Palette.White, 2f);

            TextAt(root, "Intro", "固定站位，移动鼠标摆动视角。", 16, Palette.Ink,
                TopLeft, new Vector2(64f, 300f), new Vector2(560f, 24f), TextAnchor.UpperLeft);
            TextAt(root, "Intro2", "整面墙随机分布六个目标，命中后随机换位。", 14, Palette.Muted,
                TopLeft, new Vector2(64f, 328f), new Vector2(580f, 22f), TextAnchor.UpperLeft);
            TextAt(root, "Intro3", "可 360° 转身；60 秒内尽可能快、尽可能准地拿分。", 12, Palette.Muted,
                TopLeft, new Vector2(64f, 354f), new Vector2(600f, 20f), TextAnchor.UpperLeft);

            ButtonAt(root, "StartButton", "进入训练", 60f, 392f, 284f, 56f,
                true, 24, _game.StartRound);

            ButtonAt(root, "CalibrationButton", "能力测试", 360f, 392f, 190f, 56f,
                false, 18, _game.OpenCalibrationSetup);
            ButtonAt(root, "UserButton", "用户", 560f, 392f, 120f, 56f,
                false, 16, _game.OpenUserManager);


            ButtonAt(root, "AnalysisButton", "训练分析", 700f, 392f, 210f, 56f,
                false, 16, _game.OpenLatestAnalysis);

            TextAt(root, "StartHint", "按  空格  开始    ·    鼠标左键  射击", 12, Palette.Muted,
                TopLeft, new Vector2(64f, 458f), new Vector2(420f, 18f), TextAnchor.UpperLeft);

            for (var i = 0; i < 3; i++)
            {
                var panel = PanelAt(root, "Card" + i, 64f + i * 204f, 500f, 190f, 92f);
                var label = i == 0 ? "个人最佳" : i == 1 ? "最佳命中率" : "最高连击";
                TextAt(panel, "Label", label, 11, Palette.Muted,
                    TopLeft, new Vector2(14f, 14f), new Vector2(160f, 16f), TextAnchor.UpperLeft);
                var value = TextAt(panel, "Value", i == 0 ? "0" : "—", 26, Palette.Ink,
                    TopLeft, new Vector2(14f, 38f), new Vector2(160f, 34f), TextAnchor.UpperLeft);
                value.fontStyle = FontStyle.Bold;
                value.name = "CardValue" + i;
            }

            _menuControls = TextAt(root, "Controls",
                "鼠标  视角      左键  射击      空格  开始      ESC  退出      M  静音      F11  全屏",
                11, Palette.Muted, TopLeft, new Vector2(64f, 662f),
                new Vector2(860f, 18f), TextAnchor.UpperLeft);
            TextAt(root, "Controls2", "暂停界面可用 − / + 或 [ ] 调整鼠标灵敏度",
                9, Palette.Dim, TopLeft, new Vector2(64f, 682f),
                new Vector2(620f, 16f), TextAnchor.UpperLeft);
            TextAt(root, "Version", "v4.0  /  VALORANT-STYLE FOV + SENS",
                9, Palette.Dim, TopRight, new Vector2(48f, 690f),
                new Vector2(360f, 16f), TextAnchor.LowerRight);
        }

        private void BuildCountdown()
        {
            var root = _countdownRoot.transform;
            TextAt(root, "Ready", "GET READY", 10, Palette.Ink,
                TopCenter, new Vector2(0f, 222f), new Vector2(260f, 16f), TextAnchor.UpperCenter);
            TextAt(root, "ReadyCn", "准备", 14, Palette.Ink,
                TopCenter, new Vector2(0f, 242f), new Vector2(160f, 20f), TextAnchor.UpperCenter);
            TextAt(root, "Help", "移动鼠标环视；目标在正面墙", 18, Palette.Muted,
                TopCenter, new Vector2(0f, 272f), new Vector2(520f, 24f), TextAnchor.UpperCenter);

            _countdownNumber = TextAt(root, "Number", "3", 150, Palette.Ink,
                Center, new Vector2(0f, 0f), new Vector2(360f, 190f), TextAnchor.MiddleCenter);
            _countdownNumber.fontStyle = FontStyle.Bold;
            AddOutline(_countdownNumber, Palette.White, 3f);

            TextAt(root, "Hint", "鼠标摆动视角  ·  左键射击  ·  按空格跳过",
                12, Palette.Muted, TopCenter, new Vector2(0f, 556f),
                new Vector2(560f, 18f), TextAnchor.UpperCenter);
        }

        private void BuildPause()
        {
            var panel = PanelAt(_pauseRoot.transform, "PausePanel", 410f, 240f, 460f, 330f);

            TextAt(panel, "Header", "训练暂停  ·  PAUSED", 11, Palette.Ink,
                TopCenter, new Vector2(0f, 28f), new Vector2(300f, 16f), TextAnchor.UpperCenter);
            var paused = TextAt(panel, "Paused", "PAUSED", 46, Palette.Ink,
                TopCenter, new Vector2(0f, 48f), new Vector2(320f, 58f), TextAnchor.UpperCenter);
            paused.fontStyle = FontStyle.Bold;

            _pauseStats = TextAt(panel, "Stats", "", 12, Palette.Muted,
                TopCenter, new Vector2(0f, 110f), new Vector2(400f, 18f), TextAnchor.UpperCenter);

            TextAt(panel, "SensLabel", "鼠标灵敏度", 12, Palette.Muted,
                TopLeft, new Vector2(58f, 144f), new Vector2(120f, 18f), TextAnchor.UpperLeft);

            ButtonAt(panel, "SensMinus", "−", 156f, 132f, 38f, 32f,
                false, 20, () => _game.AdjustSensitivity(-SixTargetsGame.SensStep));
            ButtonAt(panel, "SensPlus", "+", 320f, 132f, 38f, 32f,
                false, 20, () => _game.AdjustSensitivity(SixTargetsGame.SensStep));

            _pauseSens = TextAt(panel, "SensValue", "0.400", 20, Palette.Gold,
                TopCenter, new Vector2(27f, 134f), new Vector2(120f, 26f), TextAnchor.UpperCenter);
            _pauseSens.fontStyle = FontStyle.Bold;
            TextAt(panel, "SensRange", "0.10 - 2.00  ·  FOV 103°", 8, Palette.Dim,
                TopCenter, new Vector2(27f, 164f), new Vector2(220f, 14f), TextAnchor.UpperCenter);

            ButtonAt(panel, "Resume", "继续训练", 60f, 192f, 340f, 52f,
                true, 20, _game.Resume);
            ButtonAt(panel, "ReturnMenu", "返回主菜单", 60f, 252f, 340f, 44f,
                false, 17, _game.GoMenu);

            _pauseHint = TextAt(panel, "Hint",
                "空格 / ESC 继续    ·    [ ] 调灵敏度    ·    R 重开    ·    M 静音",
                9, Palette.Dim, TopCenter, new Vector2(0f, 302f),
                new Vector2(500f, 16f), TextAnchor.UpperCenter);
        }

        private void BuildResult()
        {
            var background = CreateImage(_resultRoot.transform, "PageBackground", Palette.Green);
            background.raycastTarget = false;

            var page = PanelAt(_resultRoot.transform, "ResultPage", 100f, 44f, 1080f, 632f);

            TextAt(page, "Header", "ROUND COMPLETE", 10, Palette.Ink,
                TopCenter, new Vector2(0f, 16f), new Vector2(320f, 16f), TextAnchor.UpperCenter);
            TextAt(page, "Title", "训练报告", 26, Palette.Ink,
                TopCenter, new Vector2(0f, 32f), new Vector2(240f, 30f), TextAnchor.UpperCenter);
            TextAt(page, "Sub", "PERFORMANCE REPORT", 9, Palette.Dim,
                TopCenter, new Vector2(0f, 62f), new Vector2(260f, 14f), TextAnchor.UpperCenter);

            TextAt(page, "RankLabel", "评级 / RANK", 10, Palette.Muted,
                TopLeft, new Vector2(50f, 78f), new Vector2(140f, 16f), TextAnchor.UpperLeft);
            _resultRank = TextAt(page, "Rank", "S", 84, Palette.Gold,
                TopLeft, new Vector2(48f, 94f), new Vector2(160f, 96f), TextAnchor.UpperLeft);
            _resultRank.fontStyle = FontStyle.Bold;
            _resultRankTitle = TextAt(page, "RankTitle", "神经枪法", 15, Palette.Gold,
                TopLeft, new Vector2(52f, 190f), new Vector2(220f, 22f), TextAnchor.UpperLeft);

            TextAt(page, "ScoreLabel", "最终得分 / SCORE", 10, Palette.Muted,
                TopLeft, new Vector2(320f, 88f), new Vector2(240f, 16f), TextAnchor.UpperLeft);
            _resultScore = TextAt(page, "Score", "0", 62, Palette.Ink,
                TopLeft, new Vector2(318f, 104f), new Vector2(380f, 74f), TextAnchor.UpperLeft);
            _resultScore.fontStyle = FontStyle.Bold;
            _resultBest = TextAt(page, "Best", "个人最佳  0", 12, Palette.Muted,
                TopLeft, new Vector2(322f, 184f), new Vector2(320f, 18f), TextAnchor.UpperLeft);

            _resultDataInfo = TextAt(page, "DataInfo", "", 8, Palette.Dim,
                TopLeft, new Vector2(322f, 204f), new Vector2(690f, 14f), TextAnchor.UpperLeft);

            _newRecordBadge = new GameObject("NewRecord", typeof(RectTransform));
            var badgeRect = _newRecordBadge.GetComponent<RectTransform>();
            badgeRect.SetParent(page, false);
            badgeRect.anchorMin = TopLeft;
            badgeRect.anchorMax = TopLeft;
            badgeRect.pivot = TopLeft;
            badgeRect.anchoredPosition = new Vector2(830f, -94f);
            badgeRect.sizeDelta = new Vector2(140f, 32f);
            var badge = _newRecordBadge.AddComponent<Image>();
            badge.color = new Color32(252, 244, 220, 255);
            AddOutline(badge, Palette.Gold, 1f);
            TextAt(_newRecordBadge.transform, "Label", "NEW RECORD", 9, Palette.Gold,
                Center, Vector2.zero, new Vector2(130f, 18f), TextAnchor.MiddleCenter);

            var statLabels = new[] { "命中率", "命中 / 射击", "空枪", "最高连击", "平均击杀", "总命中" };
            for (var i = 0; i < statLabels.Length; i++)
            {
                var column = i % 3;
                var row = i / 3;
                var card = PanelAt(page, "Stat" + i, 50f + column * 350f, 222f + row * 112f,
                    300f, 96f);
                TextAt(card, "Label", statLabels[i], 11, Palette.Muted,
                    TopLeft, new Vector2(16f, 13f), new Vector2(260f, 16f), TextAnchor.UpperLeft);
                var value = TextAt(card, "Value", "—", 27, Palette.Ink,
                    TopLeft, new Vector2(16f, 38f), new Vector2(260f, 36f), TextAnchor.UpperLeft);
                value.fontStyle = FontStyle.Bold;

                if (i == 0) _resultAccuracy = value;
                else if (i == 1) _resultHits = value;
                else if (i == 2) _resultMisses = value;
                else if (i == 3) _resultCombo = value;
                else if (i == 4) _resultAvg = value;
                else _resultTotalHits = value;
            }

            TextAt(page, "HistoryLabel", "历史最佳 / PERSONAL BEST", 10, Palette.Muted,
                TopLeft, new Vector2(50f, 444f), new Vector2(340f, 16f), TextAnchor.UpperLeft);

            var historyLabels = new[] { "个人最佳", "最佳命中率", "最高连击", "总场次" };
            for (var i = 0; i < historyLabels.Length; i++)
            {
                var card = PanelAt(page, "History" + i, 50f + i * 255f, 454f, 240f, 70f);
                TextAt(card, "Label", historyLabels[i], 10, Palette.Muted,
                    TopLeft, new Vector2(14f, 10f), new Vector2(210f, 16f), TextAnchor.UpperLeft);
                var value = TextAt(card, "Value", "—", 22, Palette.Ink,
                    TopLeft, new Vector2(14f, 30f), new Vector2(210f, 30f), TextAnchor.UpperLeft);
                value.fontStyle = FontStyle.Bold;
                if (i == 0) _resultBestScore = value;
                else if (i == 1) _resultBestAccuracy = value;
                else if (i == 2) _resultBestCombo = value;
                else _resultGames = value;
            }

            _resultMessage = TextAt(page, "Message", "", 11, Palette.Muted,
                TopCenter, new Vector2(0f, 530f), new Vector2(760f, 18f), TextAnchor.UpperCenter);

            ButtonAt(page, "Retry", "再来一局", 150f, 552f, 220f, 48f,
                true, 19, _game.StartRound);
            ButtonAt(page, "Menu", "返回主菜单", 650f, 552f, 220f, 48f,
                false, 16, _game.GoMenu);

            TextAt(page, "Hint", "空格 / R 再来一局    ·    ESC 返回主菜单",
                9, Palette.Dim, TopCenter, new Vector2(0f, 606f),
                new Vector2(460f, 14f), TextAnchor.UpperCenter);
        }

        private Text CreateSectionHeader(
            Transform parent, string key, string title,
            float x, float y, float width, string right = "")
        {
            var bar = CreateImage(parent, "Header" + key,
                new Color32(219, 234, 248, 255));
            bar.sprite = GetCardSprite();
            bar.type = Image.Type.Sliced;
            bar.raycastTarget = false;
            bar.rectTransform.anchorMin = TopLeft;
            bar.rectTransform.anchorMax = TopLeft;
            bar.rectTransform.pivot = TopLeft;
            bar.rectTransform.anchoredPosition = new Vector2(x, -y);
            bar.rectTransform.sizeDelta = new Vector2(width, 26f);
            AddOutline(bar, AnalysisTheme.CardBorder, 0.25f);

            var badge = CreateImage(bar.transform, "Badge", AnalysisTheme.Blue);
            badge.sprite = GetCardSprite();
            badge.type = Image.Type.Sliced;
            badge.raycastTarget = false;
            badge.rectTransform.anchorMin = TopLeft;
            badge.rectTransform.anchorMax = TopLeft;
            badge.rectTransform.pivot = TopLeft;
            badge.rectTransform.anchoredPosition = new Vector2(7f, -4f);
            badge.rectTransform.sizeDelta = new Vector2(18f, 18f);
            TextAt(bar.transform, "Letter", key, 8, AnalysisTheme.Card,
                TopLeft, new Vector2(7f, 6f), new Vector2(18f, 12f), TextAnchor.MiddleCenter);

            TextAt(bar.transform, "Title", title, 11, AnalysisTheme.Text,
                TopLeft, new Vector2(32f, 5f), new Vector2(width - 180f, 16f),
                TextAnchor.UpperLeft);
            if (string.IsNullOrEmpty(right))
                return TextAt(bar.transform, "Right", "", 7, AnalysisTheme.Muted,
                    TopRight, new Vector2(10f, 6f), new Vector2(180f, 14f),
                    TextAnchor.UpperRight);
            var pill = CreateImage(bar.transform, "RightPill",
                new Color32(255, 248, 229, 255));
            pill.sprite = GetCardSprite();
            pill.type = Image.Type.Sliced;
            pill.raycastTarget = false;
            pill.rectTransform.anchorMin = TopRight;
            pill.rectTransform.anchorMax = TopRight;
            pill.rectTransform.pivot = TopRight;
            pill.rectTransform.anchoredPosition = new Vector2(-8f, -5f);
            pill.rectTransform.sizeDelta = new Vector2(118f, 17f);
            AddOutline(pill, new Color32(183, 151, 92, 255), 0.25f);
            return TextAt(pill.transform, "Right", right, 7, AnalysisTheme.Text,
                TopLeft, new Vector2(8f, 3f), new Vector2(102f, 12f),
                TextAnchor.MiddleCenter);
        }

        private void BuildAnalysis()
        {
            var bg = CreateImage(_analysisRoot.transform, "Background", AnalysisTheme.Background);
            bg.raycastTarget = false;
            var rect = bg.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            var page = rect;
            var grid = RawImageAt(page, "BlueprintGrid", 0f, 0f, 1280f, 720f);
            grid.texture = CreateBlueprintTexture();
            grid.uvRect = new Rect(0f, 0f, 16f, 9f);
            grid.raycastTarget = false;

            _analysisTitle = TextAt(page, "Title", "射击能力分析", 26, AnalysisTheme.Text,
                TopLeft, new Vector2(30f, 16f), new Vector2(420f, 32f), TextAnchor.UpperLeft);
            _analysisTitle.fontStyle = FontStyle.Bold;
            ButtonAt(page, "Back", "返回", 1050f, 14f, 90f, 30f, false, 12, _game.CloseAnalysis, true);
            ButtonAt(page, "Menu", "主菜单", 1148f, 14f, 90f, 30f, false, 12, _game.GoMenu, true);

            var rule = CreateImage(page, "HeaderRule", AnalysisTheme.CardBorder);
            var ruleRect = rule.rectTransform;
            ruleRect.anchorMin = TopLeft;
            ruleRect.anchorMax = TopLeft;
            ruleRect.pivot = TopLeft;
            ruleRect.anchoredPosition = new Vector2(30f, -54f);
            ruleRect.sizeDelta = new Vector2(1220f, 1f);

            BuildAnalysisBlock1(page);
            BuildAnalysisBlock2(page);
            BuildAnalysisBlocks3And4(page);
            BuildAnalysisStaticFields(page);
        }

        private void BuildAnalysisBlock1(RectTransform page)
        {
            var b1 = CardAt(page, "Block1", 20f, 58f, 1240f, 190f, AnalysisTheme.Cyan);
            _currentDpiLabel = CreateSectionHeader(
                b1, "A", "训练历史与 DPI", 0f, 0f, 1240f, "当前 DPI");

            CreateRowPanel(b1, "HistoryLeftPanel", 10f, 34f, 330f, 68f);
            CreateRowPanel(b1, "HistoryRightPanel", 350f, 34f, 880f, 68f);
            CreateRowPanel(b1, "DpiLeftPanel", 10f, 106f, 330f, 68f);
            CreateRowPanel(b1, "DpiRightPanel", 350f, 106f, 880f, 68f);

            var clock = CreateImage(b1, "ClockIcon", Color.white);
            clock.sprite = GetClockIconSprite();
            clock.preserveAspect = true;
            clock.rectTransform.anchorMin = TopLeft;
            clock.rectTransform.anchorMax = TopLeft;
            clock.rectTransform.pivot = TopLeft;
            clock.rectTransform.anchoredPosition = new Vector2(20f, -43f);
            clock.rectTransform.sizeDelta = new Vector2(38f, 38f);

            _historyHighLabel = TextAt(b1, "HistoryHighValue", "", 7, AnalysisTheme.Text,
                TopLeft, new Vector2(76f, 40f), new Vector2(244f, 14f), TextAnchor.UpperLeft);
            _historyHighFill = MiniBarAt(b1, "HistoryHigh", 76f, 54f, 250f, 9f);
            _historyLowLabel = TextAt(b1, "HistoryLowValue", "", 7, AnalysisTheme.Text,
                TopLeft, new Vector2(76f, 64f), new Vector2(244f, 14f), TextAnchor.UpperLeft);
            _historyLowFill = MiniBarAt(b1, "HistoryLow", 76f, 78f, 250f, 9f);

            _miniHistoryChart = RawImageAt(b1, "MiniHistory", 360f, 38f, 860f, 48f);
            _historySlider = DotSliderAt(b1, "HistorySlider", 403f, 90f, 774f, 12f, value =>
            {
                var focus = Mathf.RoundToInt(value);
                if (focus == _historyFocus) return;
                _historyFocus = focus;
                RefreshHistoryChart();
            });

            var mouse = CreateImage(b1, "MouseIcon", Color.white);
            mouse.sprite = GetMouseIconSprite();
            mouse.preserveAspect = true;
            mouse.rectTransform.anchorMin = TopLeft;
            mouse.rectTransform.anchorMax = TopLeft;
            mouse.rectTransform.pivot = TopLeft;
            mouse.rectTransform.anchoredPosition = new Vector2(20f, -115f);
            mouse.rectTransform.sizeDelta = new Vector2(38f, 38f);

            _dpiHighLabel = TextAt(b1, "DpiHighValue", "", 7, AnalysisTheme.Text,
                TopLeft, new Vector2(76f, 112f), new Vector2(244f, 14f), TextAnchor.UpperLeft);
            _dpiHighFill = MiniBarAt(b1, "DpiHigh", 76f, 126f, 250f, 9f);
            _dpiLowLabel = TextAt(b1, "DpiLowValue", "", 7, AnalysisTheme.Text,
                TopLeft, new Vector2(76f, 136f), new Vector2(244f, 14f), TextAnchor.UpperLeft);
            _dpiLowFill = MiniBarAt(b1, "DpiLow", 76f, 150f, 250f, 9f);

            _miniDpiChart = RawImageAt(b1, "MiniDpi", 360f, 110f, 860f, 48f);
            _dpiSlider = DotSliderAt(b1, "DpiSlider", 403f, 162f, 774f, 12f, value =>
            {
                var focus = Mathf.RoundToInt(value);
                if (focus == _dpiFocus) return;
                _dpiFocus = focus;
                RefreshHistoryChart();
            });

            for (var i = 0; i < 3; i++)
            {
                _historyCompareRings[i] = CreateFocusOverlay(
                    b1, "HistoryCompare" + i, 360f, 38f, 860f, 48f);
                _dpiCompareRings[i] = CreateFocusOverlay(
                    b1, "DpiCompare" + i, 360f, 110f, 860f, 48f);
            }

            for (var i = 0; i < 10; i++)
            {
                var cx = 360f + (i + 0.5f) * 86f;
                _historyRingLabels[i] = TextAt(b1, "HistoryRing" + i, "", 7, AnalysisTheme.Text,
                    TopLeft, new Vector2(cx - 22f, 58f), new Vector2(44f, 12f), TextAnchor.MiddleCenter);
                _historyRingLabels[i].font = _monoFont;
                _dpiRingLabels[i] = TextAt(b1, "DpiRing" + i, "", 7, AnalysisTheme.Text,
                    TopLeft, new Vector2(cx - 22f, 130f), new Vector2(44f, 12f), TextAnchor.MiddleCenter);
                _dpiRingLabels[i].font = _monoFont;
            }

            ButtonAt(b1, "AddHistory", "+", 1206f, 38f, 20f, 20f, false, 14,
                AddHistoryComparison, true);
            ButtonAt(b1, "AddDpi", "+", 1206f, 110f, 20f, 20f, false, 14,
                AddDpiComparison, true);
            TextAt(b1, "DpiModeLabel", "DPI 对比", 7, AnalysisTheme.Muted,
                TopLeft, new Vector2(820f, 174f), new Vector2(60f, 14f), TextAnchor.UpperLeft);
            ButtonAt(b1, "DpiAverage", "平均", 886f, 172f, 54f, 18f, false, 8,
                () => SetDpiCompareMode(true), true);
            ButtonAt(b1, "DpiHighest", "最高", 946f, 172f, 54f, 18f, false, 8,
                () => SetDpiCompareMode(false), true);
            _comparisonQueueText = TextAt(b1, "CompareQueue", "", 7, AnalysisTheme.Gold,
                TopLeft, new Vector2(1010f, 174f), new Vector2(210f, 14f), TextAnchor.UpperLeft);
        }

        private void BuildAnalysisBlock2(RectTransform page)
        {
            var b2 = CardAt(page, "Block2", 20f, 256f, 548f, 280f, AnalysisTheme.Purple);
            _analysisSummary = CreateSectionHeader(b2, "B", "桑基图", 0f, 0f, 548f, "");
            if (_analysisSummary != null) _analysisSummary.gameObject.SetActive(false);
            _sankeyChart = RawImageAt(b2, "Sankey", 10f, 32f, 400f, 240f);
            _sankeyAiText = TextAt(b2, "SankeyAi", "", 7, AnalysisTheme.Muted,
                TopLeft, new Vector2(420f, 34f), new Vector2(118f, 230f), TextAnchor.UpperLeft);
            _sankeyAiText.horizontalOverflow = HorizontalWrapMode.Wrap;

            var b3 = CardAt(page, "Block3", 576f, 256f, 326f, 280f, AnalysisTheme.Gold);
            _petalSelectionLabel = CreateSectionHeader(
                b3, "C", "方向分布", 0f, 0f, 326f, "当前方向");
            _analysisChartA = RawImageAt(page, "ChartA", 629f, 292f, 220f, 220f);

            var b4 = CardAt(page, "Block4", 910f, 256f, 350f, 280f, AnalysisTheme.Teal);
            _trajectoryLabel = CreateSectionHeader(
                b4, "D", "鼠标轨迹", 0f, 0f, 350f, "当前方向");
            _trajectoryChart = RawImageAt(b4, "Trajectory", 10f, 32f, 330f, 240f);
        }

        private void BuildAnalysisBlocks3And4(RectTransform page)
        {
            var b5 = CardAt(page, "Block5", 20f, 544f, 758f, 156f, AnalysisTheme.Gold);
            _analysisProfileLabel = CreateSectionHeader(
                b5, "E", "方向速度变化 · AI 分析", 0f, 0f, 758f, "当前方向");
            _analysisProfileChart = RawImageAt(b5, "ProfileChart", 10f, 34f, 560f, 116f);
            _profileSummaryText = TextAt(b5, "ProfileSummary", "", 7, AnalysisTheme.Muted,
                TopLeft, new Vector2(580f, 34f), new Vector2(168f, 116f), TextAnchor.UpperLeft);
            _profileSummaryText.horizontalOverflow = HorizontalWrapMode.Wrap;

            var b6 = CardAt(page, "Block6", 786f, 544f, 474f, 156f, AnalysisTheme.Teal);
            _reactionSub = CreateSectionHeader(
                b6, "F", "反应时间分布 · AI 分析", 0f, 0f, 474f, "当前方向");
            _reactionChart = RawImageAt(b6, "ReactionChart", 10f, 34f, 300f, 116f);
            _reactionChart2 = RawImageAt(b6, "ReactionChart2", 10f, 34f, 145f, 116f);
            _reactionSummaryText = TextAt(b6, "ReactionSummary", "", 7, AnalysisTheme.Muted,
                TopLeft, new Vector2(320f, 34f), new Vector2(145f, 116f), TextAnchor.UpperLeft);
            _reactionSummaryText.horizontalOverflow = HorizontalWrapMode.Wrap;
            _reactionChart2.gameObject.SetActive(false);
        }

        private void BuildAnalysisStaticFields(RectTransform page)
        {
            _analysisTooltipBg = CreateImage(page, "HoverTooltipBg", AnalysisTheme.Card);
            _analysisTooltipBg.sprite = GetCardSprite();
            _analysisTooltipBg.type = Image.Type.Sliced;
            _analysisTooltipBg.raycastTarget = false;
            var tipBgRect = _analysisTooltipBg.rectTransform;
            tipBgRect.anchorMin = TopLeft;
            tipBgRect.anchorMax = TopLeft;
            tipBgRect.pivot = TopLeft;
            tipBgRect.sizeDelta = new Vector2(400f, 96f);
            _analysisTooltipBg.gameObject.SetActive(false);

            _analysisTooltip = TextAt(page, "HoverTooltip", "", 12, AnalysisTheme.Text,
                TopLeft, new Vector2(0f, 0f), new Vector2(384f, 88f), TextAnchor.UpperLeft);
            _analysisTooltip.raycastTarget = false;
            _analysisTooltip.horizontalOverflow = HorizontalWrapMode.Wrap;
            _analysisTooltip.verticalOverflow = VerticalWrapMode.Overflow;
            _analysisTooltip.gameObject.SetActive(false);
            AddOutline(_analysisTooltip, AnalysisTheme.Background, 1.5f);

            _analysisHeader = HiddenAnalysisText(page, "Header");
            _analysisSub = HiddenAnalysisText(page, "Sub");
            _analysisChartALabel = HiddenAnalysisText(page, "ChartALabel");
            _analysisChartB = RawImageAt(page, "ChartB", 0f, 0f, 1f, 1f);
            _analysisChartB.gameObject.SetActive(false);
            _analysisChartBLabel = HiddenAnalysisText(page, "ChartBLabel");
            _discLabels = new Text[8];
            for (var i = 0; i < 8; i++)
                _discLabels[i] = HiddenAnalysisText(page, "DiscDir" + i);
            _analysisStats = HiddenAnalysisText(page, "Stats");
            _analysisFindings = HiddenAnalysisText(page, "Findings");

            if (_historyHighLabel != null) _historyHighLabel.font = _monoFont;
            if (_historyLowLabel != null) _historyLowLabel.font = _monoFont;
            if (_dpiHighLabel != null) _dpiHighLabel.font = _monoFont;
            if (_dpiLowLabel != null) _dpiLowLabel.font = _monoFont;

            TextAt(page, "Hint", "ESC / SPACE 返回", 8, AnalysisTheme.Dim,
                BottomLeft, new Vector2(20f, 4f), new Vector2(360f, 14f), TextAnchor.LowerLeft);
        }

        private Text HiddenAnalysisText(RectTransform page, string name)
        {
            var text = TextAt(page, name, "", 8, AnalysisTheme.Muted,
                TopLeft, new Vector2(0f, 0f), new Vector2(1f, 1f), TextAnchor.UpperLeft);
            text.gameObject.SetActive(false);
            return text;
        }

        private void BuildUserManager()
        {
            var bg = CreateImage(_userRoot.transform, "Background", Palette.Green);
            bg.raycastTarget = false;
            var page = PanelAt(_userRoot.transform, "Page", 300f, 50f, 680f, 620f);

            TextAt(page, "Header", "USER PROFILE", 10, Palette.Ink,
                TopCenter, new Vector2(0f, 18f), new Vector2(320f, 16f), TextAnchor.UpperCenter);
            TextAt(page, "Title", "用户管理", 26, Palette.Ink,
                TopCenter, new Vector2(0f, 36f), new Vector2(300f, 32f), TextAnchor.UpperCenter);
            _userCurrent = TextAt(page, "Current", "当前用户：默认用户", 13, Palette.Muted,
                TopCenter, new Vector2(0f, 78f), new Vector2(560f, 20f), TextAnchor.UpperCenter);

            _userInput = InputAt(page, "NameInput", "输入新用户名称", 70f, 116f, 330f, 42f);
            ButtonAt(page, "Create", "新建并切换", 420f, 116f, 180f, 42f,
                true, 15, () => _game.CreateUser(_userInput.text));
            _userError = TextAt(page, "Error", "每个用户拥有独立的记录、灵敏度、会话与校准数据。",
                9, Palette.Dim, TopCenter, new Vector2(0f, 166f), new Vector2(560f, 16f),
                TextAnchor.UpperCenter);

            TextAt(page, "ListLabel", "已有用户", 10, Palette.Muted,
                TopLeft, new Vector2(70f, 196f), new Vector2(160f, 16f), TextAnchor.UpperLeft);

            var rows = new GameObject("Rows", typeof(RectTransform));
            _userRowsRoot = rows.GetComponent<RectTransform>();
            _userRowsRoot.SetParent(page, false);
            _userRowsRoot.anchorMin = TopLeft;
            _userRowsRoot.anchorMax = TopLeft;
            _userRowsRoot.pivot = TopLeft;
            _userRowsRoot.anchoredPosition = new Vector2(64f, -220f);
            _userRowsRoot.sizeDelta = new Vector2(552f, 300f);

            ButtonAt(page, "Back", "返回主菜单", 190f, 542f, 300f, 48f,
                false, 17, _game.GoMenu);
            TextAt(page, "Hint", "ESC 返回主菜单", 9, Palette.Dim,
                TopCenter, new Vector2(0f, 602f), new Vector2(300f, 14f), TextAnchor.UpperCenter);
        }

        private void BuildLegacyAnalysisPage()
        {
            var pageImage = CreateImage(_analysisRoot.transform, "NewAnalysis",
                AnalysisTheme.Background);
            pageImage.raycastTarget = false;
            var page = pageImage.rectTransform;
            page.anchorMin = Vector2.zero;
            page.anchorMax = Vector2.one;
            page.offsetMin = Vector2.zero;
            page.offsetMax = Vector2.zero;

            TextAt(page, "Title", "训练分析", 22, AnalysisTheme.Text,
                TopLeft, new Vector2(24f, 10f), new Vector2(320f, 28f), TextAnchor.UpperLeft);
            ButtonAt(page, "Back", "返回", 1060f, 8f, 90f, 28f, false, 11,
                _game.CloseAnalysis, true);
            ButtonAt(page, "Menu", "主菜单", 1156f, 8f, 90f, 28f, false, 11,
                _game.GoMenu, true);

            var top = CardAt(page, "NTop", 20f, 48f, 1240f, 292f, AnalysisTheme.DpiRed);
            for (var r = 0; r < 3; r++)
            {
                var row = new GameObject("NRow" + r, typeof(RectTransform));
                var rt = row.GetComponent<RectTransform>();
                rt.SetParent(top.transform, false);
                rt.anchorMin = TopLeft;
                rt.anchorMax = TopLeft;
                rt.pivot = TopLeft;
                rt.anchoredPosition = new Vector2(0f, -8f - r * 92f);
                rt.sizeDelta = new Vector2(1240f, 84f);
                _nRows[r] = rt;

                var dot = CreateImage(rt, "DpiDot", AnalysisTheme.DpiRed);
                dot.sprite = GetFilledDotSprite();
                dot.rectTransform.anchorMin = TopLeft;
                dot.rectTransform.anchorMax = TopLeft;
                dot.rectTransform.pivot = TopLeft;
                dot.rectTransform.anchoredPosition = new Vector2(24f, -24f);
                dot.rectTransform.sizeDelta = new Vector2(34f, 34f);
                _nDots[r] = dot;

                _nDpiLabels[r] = TextAt(rt, "DpiLabel", "", 10, AnalysisTheme.Text,
                    TopLeft, new Vector2(70f, 20f), new Vector2(180f, 16f),
                    TextAnchor.UpperLeft);

                _nHighFills[r] = MiniBarAt(rt, "High", 70f, 44f, 240f, 9f);
                _nLowFills[r] = MiniBarAt(rt, "Low", 70f, 60f, 240f, 9f);

                for (var c = 0; c < 6; c++)
                {
                    var ring = CreateImage(rt, "Score" + c, Color.white);
                    ring.sprite = GetScoreRingSprite();
                    ring.rectTransform.anchorMin = TopLeft;
                    ring.rectTransform.anchorMax = TopLeft;
                    ring.rectTransform.pivot = TopLeft;
                    ring.rectTransform.anchoredPosition = new Vector2(360f + c * 140f, -20f);
                    ring.rectTransform.sizeDelta = new Vector2(42f, 42f);
                    _nScoreRings[r, c] = ring;
                    _nScoreLabels[r, c] = TextAt(rt, "ScoreText" + c, "", 8, AnalysisTheme.Text,
                        TopLeft, new Vector2(360f + c * 140f, 34f), new Vector2(42f, 14f),
                        TextAnchor.MiddleCenter);
                }
            }

            var ai = CardAt(page, "NAi", 20f, 350f, 330f, 196f, AnalysisTheme.AiGreen);
            TextAt(ai.transform, "Title", "AI 分析", 10, AnalysisTheme.Text,
                TopLeft, new Vector2(10f, 6f), new Vector2(150f, 14f), TextAnchor.UpperLeft);
            _nAiText = TextAt(ai.transform, "Body", "", 8, AnalysisTheme.Text,
                TopLeft, new Vector2(10f, 28f), new Vector2(310f, 158f), TextAnchor.UpperLeft);
            _nAiText.horizontalOverflow = HorizontalWrapMode.Wrap;

            var profile = CardAt(page, "NProfile", 20f, 556f, 330f, 144f, AnalysisTheme.ProfileBlue);
            TextAt(profile.transform, "Title", "方向剖面", 10, AnalysisTheme.Text,
                TopLeft, new Vector2(10f, 6f), new Vector2(150f, 14f), TextAnchor.UpperLeft);
            _nProfileChart = RawImageAt(profile.transform, "Chart", 10f, 28f, 310f, 106f);

            for (var i = 0; i < 4; i++)
            {
                var card = CardAt(page, "NQuad" + i, 360f + i * 225f, 420f, 210f, 230f,
                    AnalysisTheme.QuadPurple);
                var names = new[] { "右上", "左上", "左下", "右下" };
                TextAt(card.transform, "Title", names[i], 10, AnalysisTheme.Text,
                    TopLeft, new Vector2(10f, 6f), new Vector2(120f, 14f),
                    TextAnchor.UpperLeft);
                _nQuadZoomLabels[i] = TextAt(card.transform, "Zoom", "x1.0", 7,
                    AnalysisTheme.Muted, TopRight, new Vector2(8f, 6f),
                    new Vector2(50f, 12f), TextAnchor.UpperRight);
                _nQuadScaleLabels[i] = TextAt(card.transform, "Scale", "1格 = 1R", 6,
                    AnalysisTheme.Muted, BottomLeft, new Vector2(10f, 3f),
                    new Vector2(90f, 10f), TextAnchor.LowerLeft);
                _nQuadrants[i] = RawImageAt(card.transform, "Chart", 10f, 28f, 190f, 190f);
            }

            var sliderRoot = CreateImage(top.transform, "DpiPager", Color.clear);
            sliderRoot.raycastTarget = true;
            var sr = sliderRoot.rectTransform;
            sr.anchorMin = TopLeft;
            sr.anchorMax = TopLeft;
            sr.pivot = TopLeft;
            sr.anchoredPosition = new Vector2(1200f, -22f);
            sr.sizeDelta = new Vector2(16f, 260f);
            var track = CreateImage(sliderRoot.transform, "Track", AnalysisTheme.TrackBorder);
            track.raycastTarget = false;
            var tr = track.rectTransform;
            tr.anchorMin = new Vector2(0.5f, 0f);
            tr.anchorMax = new Vector2(0.5f, 1f);
            tr.pivot = new Vector2(0.5f, 0.5f);
            tr.anchoredPosition = Vector2.zero;
            tr.sizeDelta = new Vector2(2f, 0f);
            var handle = CreateImage(sliderRoot.transform, "Handle", AnalysisTheme.ProfileBlue);
            handle.raycastTarget = false;
            var hr = handle.rectTransform;
            hr.anchorMin = new Vector2(0f, 0.5f);
            hr.anchorMax = new Vector2(1f, 0.5f);
            hr.pivot = new Vector2(0.5f, 0.5f);
            hr.sizeDelta = new Vector2(-2f, 16f);
            _nDpiSlider = sliderRoot.gameObject.AddComponent<Slider>();
            _nDpiSlider.direction = Slider.Direction.BottomToTop;
            _nDpiSlider.targetGraphic = handle;
            _nDpiSlider.handleRect = hr;
            _nDpiSlider.minValue = 0f;
            _nDpiSlider.maxValue = 0f;
            _nDpiSlider.wholeNumbers = true;
            _nDpiSlider.onValueChanged.AddListener(value =>
            {
                _nDpiOffset = Mathf.RoundToInt(value);
                RefreshNewAnalysis();
            });
            _nDpiWindowText = TextAt(top.transform, "DpiWindow", "DPI 1-3", 7,
                AnalysisTheme.Muted, TopLeft, new Vector2(1125f, 282f),
                new Vector2(115f, 10f), TextAnchor.UpperRight);
        }

        private static void ClipToBlock(Component root)
        {
            if (root == null) return;
            if (root.GetComponent<RectMask2D>() == null)
                root.gameObject.AddComponent<RectMask2D>();
        }

        private void BuildNewAnalysis()
        {
            var pageImage = CreateImage(_analysisRoot.transform, "NewAnalysisV4", AnalysisTheme.Background);
            pageImage.raycastTarget = false;
            var page = pageImage.rectTransform;
            page.anchorMin = Vector2.zero;
            page.anchorMax = Vector2.one;
            page.offsetMin = Vector2.zero;
            page.offsetMax = Vector2.zero;

            TextAt(page, "Title", "训练分析", 22, AnalysisTheme.Text,
                TopLeft, new Vector2(18f, 6f), new Vector2(220f, 24f), TextAnchor.UpperLeft);
            ButtonAt(page, "Back", "返回", 1140f, 4f, 58f, 24f, false, 10,
                _game.CloseAnalysis, true);
            ButtonAt(page, "Menu", "主菜单", 1204f, 4f, 58f, 24f, false, 10,
                _game.GoMenu, true);

            // 1 history
            var hist = CardAt(page, "History", 18f, 34f, 530f, 82f, AnalysisTheme.DpiRed);
            ClipToBlock(hist);
            TextAt(hist.transform, "Title", "历史 / 最近记录", 11, AnalysisTheme.Text,
                TopLeft, new Vector2(10f, 4f), new Vector2(180f, 14f), TextAnchor.UpperLeft);
            ButtonAt(hist.transform, "All", "历史", 455f, 2f, 64f, 20f, false, 9,
                () =>
                {
                    _nFilterDpi = 0;
                    if (_nRecords != null && _nRecords.Count > 0)
                        _game.OpenNewAnalysisPath(_nRecords[_nRecords.Count - 1].path);
                    else RefreshNewAnalysis();
                }, true);
            for (var i = 0; i < 6; i++)
            {
                var dot = CreateImage(hist.transform, "HistDot" + i, AnalysisTheme.DpiRed);
                dot.sprite = GetFilledDotSprite();
                dot.raycastTarget = true;
                var rt = dot.rectTransform;
                rt.anchorMin = TopLeft; rt.anchorMax = TopLeft; rt.pivot = TopLeft;
                rt.anchoredPosition = new Vector2(32f + i * 78f, -20f);
                rt.sizeDelta = new Vector2(30f, 30f);
                _nHistDots[i] = dot;
                _nHistScores[i] = TextAt(dot.transform, "Score", "", 9,
                    Color.white, new Vector2(0.5f, 0.5f), Vector2.zero,
                    new Vector2(34f, 12f), TextAnchor.MiddleCenter);
                var b = dot.gameObject.AddComponent<Button>();
                var nav = b.navigation; nav.mode = Navigation.Mode.None; b.navigation = nav;
                var capture = i;
                b.onClick.AddListener(() =>
                {
                    if (!string.IsNullOrEmpty(_nHistPaths[capture]))
                        _game.OpenNewAnalysisPath(_nHistPaths[capture]);
                });
            }

            // 2 dpi order
            var dpi = CardAt(page, "DpiOrder", 556f, 34f, 706f, 82f, AnalysisTheme.DpiRed);
            ClipToBlock(dpi);
            TextAt(dpi.transform, "Title", "DPI 排序 / 系统 DPI", 11, AnalysisTheme.Text,
                TopLeft, new Vector2(10f, 4f), new Vector2(220f, 14f), TextAnchor.UpperLeft);
            TextAt(dpi.transform, "Hint", "点红条 → ①只显示该 DPI；点历史回退", 8,
                AnalysisTheme.Muted, TopLeft, new Vector2(10f, 18f), new Vector2(350f, 10f), TextAnchor.UpperLeft);
            for (var i = 0; i < 3; i++)
            {
                var bar = MiniBarAt(dpi.transform, "DpiBar" + i, 70f,
                    34f + i * 13f, 220f, 7f);
                bar.raycastTarget = true;
                bar.color = AnalysisTheme.DpiRed;
                _nDpiBars[i] = bar;
                _nDpiBarLabels[i] = TextAt(dpi.transform, "DpiBarLabel" + i, "", 9,
                    AnalysisTheme.Text, TopLeft, new Vector2(10f, 31f + i * 13f),
                    new Vector2(58f, 10f), TextAnchor.UpperLeft);
                var b = bar.gameObject.AddComponent<Button>();
                var nav = b.navigation; nav.mode = Navigation.Mode.None; b.navigation = nav;
                var capture = i;
                b.onClick.AddListener(() =>
                {
                    if (_nDpiBarLabels[capture].text.Length > 4)
                    {
                        int value;
                        var text = _nDpiBarLabels[capture].text.Replace("DPI ", "");
                        if (int.TryParse(text, out value))
                        {
                            _nFilterDpi = value;
                            _game.OpenNewAnalysisDpi(value);
                        }
                    }
                });
            }
            TextAt(dpi.transform, "Note", "红条长度 = 该 DPI 的局数", 8,
                AnalysisTheme.Muted, TopLeft, new Vector2(500f, 54f), new Vector2(180f, 10f), TextAnchor.UpperRight);

            // 3 terrain
            var terrain = CardAt(page, "AimTerrain", 18f, 126f, 706f, 360f, AnalysisTheme.QuadPurple);
            ClipToBlock(terrain);
            TextAt(terrain.transform, "Title", "AIM TERRAIN / 方向 × 距离地形", 12,
                AnalysisTheme.Text, TopLeft, new Vector2(10f, 4f), new Vector2(330f, 14f), TextAnchor.UpperLeft);
            _nTerrainSub = TextAt(terrain.transform, "Sub", "同心圆 1R/2R/3R；虚线越密速度越稳", 8,
                AnalysisTheme.Muted, TopLeft, new Vector2(10f, 18f), new Vector2(540f, 10f), TextAnchor.UpperLeft);
            ButtonAt(terrain.transform, "ResetTerrain", "重置", 610f, 2f, 86f, 22f, false, 9,
                () => { for (var qi = 0; qi < 4; qi++) { _nQuadZoom[qi] = 1f; _nQuadPan[qi] = Vector2.zero; } RefreshNewAnalysis(); }, true);
            // visual order: top-left LU, top-right RU, bottom-left LD, bottom-right RD
            var qOrder = new[] { 1, 0, 2, 3 };
            var qNames = new[] { "右上", "左上", "左下", "右下" };
            for (var i = 0; i < 4; i++)
            {
                var col = i % 2; var row = i / 2;
                var card = CardAt(terrain.transform, "TQuad" + i, 8f + col * 348f,
                    34f + row * 166f, 340f, 158f, AnalysisTheme.QuadPurple);
                ClipToBlock(card);
                var q = qOrder[i];
                TextAt(card.transform, "Title", qNames[q], 10, AnalysisTheme.Text,
                    TopLeft, new Vector2(8f, 3f), new Vector2(100f, 12f), TextAnchor.UpperLeft);
                _nQuadZoomLabels[q] = TextAt(card.transform, "Zoom", "x1.00", 8,
                    AnalysisTheme.Muted, TopRight, new Vector2(4f, 3f), new Vector2(48f, 10f), TextAnchor.UpperRight);
                var chart = RawImageAt(card.transform, "Chart", 8f, 20f, 324f, 132f);
                _nQuadrants[q] = chart;
                var b = chart.gameObject.AddComponent<Button>();
                var nav = b.navigation; nav.mode = Navigation.Mode.None; b.navigation = nav;
                var capture = q;
                b.onClick.AddListener(() => { _nSelectedQuadrant = capture; RefreshNewAnalysis(); });
            }

            // 4 decision + readout
            var dec = CardAt(page, "Decision", 732f, 126f, 530f, 250f, AnalysisTheme.QuadPurple);
            ClipToBlock(dec);
            TextAt(dec.transform, "Title", "DECISION / 候选决策 + 数据", 12, AnalysisTheme.Text,
                TopLeft, new Vector2(10f, 4f), new Vector2(300f, 14f), TextAnchor.UpperLeft);
            _nDecisionMode = TextAt(dec.transform, "Mode", "总览", 8, AnalysisTheme.Purple, TopRight,
                new Vector2(10f, 4f), new Vector2(50f, 12f), TextAnchor.UpperRight);
            ButtonAt(dec.transform, "ResetDecision", "重置", 340f, 2f, 84f, 22f, false, 9,
                () => { _nDecisionZoom = 1f; _nDecisionPan = Vector2.zero; RefreshDecision(); }, true);
            _nDecisionText = TextAt(dec.transform, "Readout", "", 9, AnalysisTheme.Text,
                TopLeft, new Vector2(10f, 32f), new Vector2(176f, 208f), TextAnchor.UpperLeft);
            _nDecisionText.horizontalOverflow = HorizontalWrapMode.Wrap;
            // All decision visuals live in one clipped viewport. The chart,
            // letters and hover hit-testing share this block's bounds.
            var decisionViewport = CreateImage(dec.transform, "DecisionViewport", Color.clear);
            var vp = decisionViewport.rectTransform;
            vp.anchorMin = TopLeft; vp.anchorMax = TopLeft; vp.pivot = TopLeft;
            vp.anchoredPosition = new Vector2(194f, -26f);
            vp.sizeDelta = new Vector2(322f, 214f);
            decisionViewport.raycastTarget = false;
            decisionViewport.gameObject.AddComponent<RectMask2D>();
            _nDecisionChart = RawImageAt(decisionViewport.transform, "Chart", 0f, 0f, 322f, 214f);
            _nDecisionHover = TextAt(dec.transform, "Hover", "悬停查看 B 与候选的关系",
                8, AnalysisTheme.Purple, TopLeft, new Vector2(196f, 228f),
                new Vector2(318f, 16f), TextAnchor.LowerLeft);
            for (var i = 0; i < _nDecisionNodeLabels.Length; i++)
            {
                _nDecisionNodeLabels[i] = TextAt(decisionViewport.transform, "Node" + i, "", 10,
                    AnalysisTheme.QuadPurple, TopLeft, new Vector2(0f, 0f),
                    new Vector2(52f, 14f), TextAnchor.UpperLeft);
                _nDecisionNodeLabels[i].raycastTarget = false;
                _nDecisionNodeLabels[i].gameObject.SetActive(false);
            }

            // 6 ai
            var ai = CardAt(page, "AiAnalysis", 732f, 386f, 530f, 110f, AnalysisTheme.AiGreen);
            ClipToBlock(ai);
            TextAt(ai.transform, "Title", "AI ANALYSIS / 14B 解释", 12, AnalysisTheme.Text,
                TopLeft, new Vector2(10f, 4f), new Vector2(260f, 14f), TextAnchor.UpperLeft);
            _nAiMode = TextAt(ai.transform, "Mode", "总览", 8, AnalysisTheme.AiGreen, TopRight,
                new Vector2(10f, 4f), new Vector2(50f, 12f), TextAnchor.UpperRight);
            _nAiText = TextAt(ai.transform, "Body", "", 10, AnalysisTheme.Text,
                TopLeft, new Vector2(10f, 26f), new Vector2(510f, 60f), TextAnchor.UpperLeft);
            _nModelText = TextAt(ai.transform, "Model", "模型：加载中", 8,
                AnalysisTheme.Purple, TopLeft, new Vector2(10f, 89f),
                new Vector2(510f, 14f), TextAnchor.UpperLeft);
            _nAiText.horizontalOverflow = HorizontalWrapMode.Wrap;

            // 7 phase
            var phase = CardAt(page, "Phase", 18f, 506f, 1244f, 180f, AnalysisTheme.ProfileBlue);
            ClipToBlock(phase);
            TextAt(phase.transform, "Title", "PHASE RIBBON / 时间结构", 12, AnalysisTheme.Text,
                TopLeft, new Vector2(10f, 4f), new Vector2(300f, 14f), TextAnchor.UpperLeft);
            TextAt(phase.transform, "Sub", "等待 → 启动 → 主运动 → 修正 → 停留", 8,
                AnalysisTheme.Muted, TopLeft, new Vector2(10f, 18f), new Vector2(360f, 10f), TextAnchor.UpperLeft);
            _nPhaseMode = TextAt(phase.transform, "Mode", "总览", 8, AnalysisTheme.ProfileBlue, TopRight,
                new Vector2(10f, 4f), new Vector2(50f, 12f), TextAnchor.UpperRight);
            _nPhaseChart = RawImageAt(phase.transform, "Chart", 10f, 30f, 1224f, 124f);
            var segNames = new[] { "等待", "启动", "主运动", "修正", "停留" };
            var segFractions = new[] { 0f, 0.14f, 0.22f, 0.66f, 0.88f };
            for (var i = 0; i < 5; i++)
                _nPhaseLabels[i] = TextAt(phase.transform, "Seg" + i, segNames[i], 8,
                    AnalysisTheme.Muted, TopLeft,
                    new Vector2(10f + 1224f * segFractions[i], 156f),
                    new Vector2(90f, 10f), TextAnchor.UpperLeft);
        }

        private int FirstQuadrantWithCandidates()
        {
            if (_nSession == null || _nSession.trials == null) return 0;
            for (var q = 0; q < 4; q++)
            {
                var tag = q == 0 ? "Q0_right_up" : q == 1 ? "Q1_left_up" :
                    q == 2 ? "Q2_left_down" : "Q3_right_down";
                for (var i = 0; i < _nSession.trials.Count; i++)
                {
                    var tr = _nSession.trials[i];
                    if ((tag == null || tr.movementQuadrant == tag) && tr.candidates != null && tr.candidates.Count >= 2)
                        return q;
                }
            }
            return 0;
        }

        private string BuildDecisionHover(int quadrant)
        {
            if (_nSession == null || _nSession.trials == null) return "当前记录没有候选集合";
            var tag = quadrant < 0 ? null :
                quadrant == 0 ? "Q0_right_up" : quadrant == 1 ? "Q1_left_up" :
                quadrant == 2 ? "Q2_left_down" : "Q3_right_down";
            for (var i = _nSession.trials.Count - 1; i >= 0; i--)
            {
                var tr = _nSession.trials[i];
                if ((tag != null && tr.movementQuadrant != tag) || tr.candidates == null || tr.candidates.Count < 2) continue;
                DpiCalibration.TrialCandidate chosen = null;
                for (var c = 0; c < tr.candidates.Count; c++)
                    if (tr.candidates[c].chosen) { chosen = tr.candidates[c]; break; }
                if (chosen == null) chosen = tr.candidates[0];
                DpiCalibration.TrialCandidate alt = null; var best = float.MaxValue;
                for (var c = 0; c < tr.candidates.Count; c++)
                {
                    var x = tr.candidates[c];
                    if (x == chosen || x.chosen) continue;
                    var d = Vector2.Distance(new Vector2(x.x, x.y), new Vector2(chosen.x, chosen.y));
                    if (d < best) { best = d; alt = x; }
                }
                if (alt == null) return "B 为实际选择；没有其他候选";
                var angle = Mathf.Abs(Mathf.DeltaAngle(chosen.directionDegrees, alt.directionDegrees));
                var diff = alt.distance - chosen.distance;
                return "B 与 C：距离差 " + (diff >= 0 ? "+" : "") + diff.ToString("0.0") +
                       "R · Δθ " + angle.ToString("0") + "° · " +
                       (diff <= 0 ? "B 更近" : "B 更远");
            }
            return "当前记录没有候选集合";
        }

        private string BuildDecisionReadout(int quadrant)
        {
            if (_nSession == null || _nSession.trials == null)
                return "当前记录没有候选集合";
            var tag = quadrant < 0 ? null :
                quadrant == 0 ? "Q0_right_up" : quadrant == 1 ? "Q1_left_up" :
                quadrant == 2 ? "Q2_left_down" : "Q3_right_down";
            DpiCalibration.Trial trial = null;
            for (var i = _nSession.trials.Count - 1; i >= 0; i--)
            {
                var tr = _nSession.trials[i];
                if ((tag == null || tr.movementQuadrant == tag) && tr.candidates != null && tr.candidates.Count >= 2)
                { trial = tr; break; }
            }
            if (trial == null)
                return "当前记录没有候选集合\n请用新版采集器重新记录";
            DpiCalibration.TrialCandidate chosen = null;
            for (var i = 0; i < trial.candidates.Count; i++)
                if (trial.candidates[i].chosen) { chosen = trial.candidates[i]; break; }
            if (chosen == null) chosen = trial.candidates[0];
            var radius = Mathf.Max(0.001f, chosen.radius);
            var ab = chosen.distance * radius;
            var ax = chosen.x - Mathf.Cos(chosen.directionDegrees * Mathf.Deg2Rad) * ab;
            var ay = chosen.y - Mathf.Sin(chosen.directionDegrees * Mathf.Deg2Rad) * ab;
            DpiCalibration.TrialCandidate alt = null;
            var best = float.MaxValue;
            for (var i = 0; i < trial.candidates.Count; i++)
            {
                var c = trial.candidates[i];
                if (c == chosen || c.chosen) continue;
                var d = Vector2.Distance(new Vector2(c.x, c.y), new Vector2(chosen.x, chosen.y));
                if (d < best) { best = d; alt = c; }
            }
            var lines = "A 上一发点击\nB 实际选择  ○ C/D 候选\n\n" +
                        "候选  " + trial.candidates.Count + " 个\n" +
                        "AB    " + chosen.distance.ToString("0.0") + "R\n";
            if (alt != null)
            {
                var angle = Mathf.Abs(Mathf.DeltaAngle(chosen.directionDegrees, alt.directionDegrees));
                var diff = alt.distance - chosen.distance;
                lines += "AC    " + alt.distance.ToString("0.0") + "R\n" +
                         "距离差 " + (diff >= 0 ? "+" : "") + diff.ToString("0.0") + "R\n" +
                         "Δθ    " + angle.ToString("0") + "°\n";
                lines += diff >= 0 ? "B 比 C 近\n" : "B 比 C 远\n";
                lines += angle < 45f ? "方向：同向" : "方向：转向";
            }
            return lines;
        }

        private void RefreshDecisionLabels()
        {
            if (_nDecisionChart == null) return;
            var q = _nSelectedQuadrant >= 0 ? _nSelectedQuadrant : -1;
            var nodes = DashboardCharts.DecisionNodes(_nSession, q, 966, 642,
                _nDecisionZoom, _nDecisionPan.x, _nDecisionPan.y);
            for (var i = 0; i < _nDecisionNodeLabels.Length; i++)
            {
                var node = i < nodes.Count ? nodes[i] : null;
                _nDecisionNodeLabels[i].gameObject.SetActive(node != null);
                if (node == null) continue;
                var x = node.X / 966f * 322f + 6f;
                var y = node.Y / 642f * 214f - 12f;
                _nDecisionNodeLabels[i].rectTransform.anchoredPosition = new Vector2(x, -y);
            }
        }

        private void RefreshDecision()
        {
            if (_nDecisionChart == null) return;
            var q = _nSelectedQuadrant >= 0 ? _nSelectedQuadrant : -1;
            _nDecisionChart.texture = _chartCache.GetOrCreate(
                "decision:" + q + ":" + _nDecisionZoom.ToString("0.00") + ":" +
                _nDecisionPan.x.ToString("0.0") + ":" + _nDecisionPan.y.ToString("0.0") + ":" +
                (_nSession != null ? _nSession.sessionId : ""),
                () => DashboardCharts.DecisionMicroscope(_nSession, q, 966, 642,
                    _nDecisionZoom, _nDecisionPan.x, _nDecisionPan.y));
            if (_nTerrainSub != null && _nSession != null && _nSession.trials != null)
            {
                var bn = new int[3]; var bh = new int[3];
                for (var i = 0; i < _nSession.trials.Count; i++)
                {
                    var tr = _nSession.trials[i];
                    if (tr.targetDistanceR <= 0.01f) continue;
                    var b = tr.targetDistanceR <= 30f ? 0 : tr.targetDistanceR <= 60f ? 1 : 2;
                    bn[b]++; if (tr.hit) bh[b]++;
                }
                var bnames = new[] { "短", "中", "长" };
                var btext = "距离段 ";
                for (var b = 0; b < 3; b++)
                    btext += bnames[b] + " " + (bn[b] > 0 ? bh[b] * 100f / bn[b] : 0f).ToString("0") +
                             "%(" + bn[b] + ")  ";
                _nTerrainSub.text = btext;
            }
            RefreshDecisionLabels();
        }

        private void RefreshNewAnalysis()
        {
            var records = new List<AnalysisHistoryRecord>();
            if (_nRecords != null)
            {
                for (var i = 0; i < _nRecords.Count; i++)
                    if (_nFilterDpi == 0 || _nRecords[i].dpi == _nFilterDpi) records.Add(_nRecords[i]);
            }
            var start = Mathf.Max(0, records.Count - 6);
            for (var i = 0; i < 6; i++)
            {
                var has = start + i < records.Count;
                _nHistDots[i].gameObject.SetActive(has);
                _nHistScores[i].gameObject.SetActive(has);
                if (!has) continue;
                var rec = records[start + i];
                _nHistPaths[i] = rec.path;
                _nHistScores[i].text = rec.score.ToString();
                var dpiScale = Mathf.Clamp(rec.dpi / 1200f, 0.6f, 1.1f);
                var size = 20f + 12f * dpiScale;
                var dot = _nHistDots[i].rectTransform;
                dot.sizeDelta = new Vector2(size, size);

            }

            var groups = new SortedDictionary<int, int>();
            if (_nRecords != null)
                for (var i = 0; i < _nRecords.Count; i++)
                    if (_nRecords[i].dpi > 0)
                        groups[_nRecords[i].dpi] = groups.ContainsKey(_nRecords[i].dpi) ? groups[_nRecords[i].dpi] + 1 : 1;
            var keys = new List<int>(groups.Keys);
            for (var i = 0; i < 3; i++)
            {
                var has = i < keys.Count;
                _nDpiBars[i].gameObject.SetActive(has);
                _nDpiBarLabels[i].gameObject.SetActive(has);
                if (!has) continue;
                var dpi = keys[i];
                _nDpiBarLabels[i].text = "DPI " + dpi;
                var maxGroup = 1;
                for (var g = 0; g < keys.Count; g++) maxGroup = Mathf.Max(maxGroup, groups[keys[g]]);
                SetMiniBar(_nDpiBars[i], groups[dpi] / (float)maxGroup, AnalysisTheme.DpiRed);
            }

            var detailed = _nSelectedQuadrant >= 0 && _nSelectedQuadrant < 4;
            if (_nDecisionMode != null) _nDecisionMode.text = detailed ? "详细" : "总览";
            if (_nAiMode != null) _nAiMode.text = detailed ? "详细" : "总览";
            if (_nPhaseMode != null) _nPhaseMode.text = detailed ? "详细" : "总览";
            for (var i = 0; i < 4; i++)
            {
                if (_nQuadrants[i] == null) continue;
                var q = i;
                var qz = _nQuadZoom[q];
                if (_nQuadZoomLabels[q] != null)
                    _nQuadZoomLabels[q].text = "x" + qz.ToString("0.00");
                _nQuadrants[i].texture = _chartCache.GetOrCreate(
                    "terrain:" + q + ":" + (_nSession != null ? _nSession.sessionId : "") +
                    ":" + qz.ToString("0.00") + ":" + _nQuadPan[q].x.ToString("0.0") +
                    ":" + _nQuadPan[q].y.ToString("0.0"),
                    () => DashboardCharts.MouseQuadrant(_nSession, q, 680, 280, qz,
                        _nQuadPan[q].x, _nQuadPan[q].y));
            }

            if (_nDecisionChart != null)
            {
                var q = detailed ? _nSelectedQuadrant : -1;
                _nDecisionChart.texture = _chartCache.GetOrCreate(
                    "decision:" + q + ":" + (detailed ? "d" : "o") + ":" +
                    _nDecisionZoom.ToString("0.00") + ":" + _nDecisionPan.x.ToString("0.0") + ":" +
                    _nDecisionPan.y.ToString("0.0") + ":" +
                    (_nSession != null ? _nSession.sessionId : ""),
                    () => DashboardCharts.DecisionMicroscope(_nSession, q, 966, 642,
                        _nDecisionZoom, _nDecisionPan.x, _nDecisionPan.y));
            }
            if (_nDecisionText != null)
            {
                var features = QuadrantFeatureExtractor.Extract(_nSession);
                _nDecisionText.text = BuildDecisionReadout(detailed ? _nSelectedQuadrant : -1);
            }
            if (_nAiText != null)
            {
                var features = QuadrantFeatureExtractor.Extract(_nSession);
                var diagnosis = _quadrantAgent.Analyze(features);
                if (detailed)
                {
                    var f = features.Quadrants[_nSelectedQuadrant];
                    _nAiText.text = "当前象限：" + f.Name + "\n" +
                        "命中 " + (f.HitRate * 100f).ToString("0.0") + "% · 误差 " +
                        f.MeanError.ToString("0.000") + "\n" +
                        "效率 " + f.MeanEfficiency.ToString("0.000") + " · 偏差 " +
                        f.MeanDeviation.ToString("0.000") + "\n" +
                        "反向 " + (f.MeanReverse * 100f).ToString("0.0") + "% · 间隔 " +
                        f.MedianIntervalMs.ToString("0") + "ms\n" +
                        "判断：该象限的落点/路径是否需要优先训练。";
                }
                else
                {
                    var summary = diagnosis.Headline;
                    for (var i = 0; i < diagnosis.Evidence.Count && i < 2; i++)
                        summary += "\n· " + diagnosis.Evidence[i];
                    if (diagnosis.Recommendations.Count > 0)
                        summary += "\n· " + diagnosis.Recommendations[0];
                    _nAiText.text = summary;
                }
            }
            if (_nModelText != null)
            {
                try
                {
                    var modelPath = Path.GetFullPath(Path.Combine(
                        Application.dataPath, "..", "..", "Analysis", "ab_agent_result.json"));
                    if (File.Exists(modelPath))
                    {
                        var root = JsonUtility.FromJson<ModelRoot>(File.ReadAllText(modelPath));
                        if (root != null && root.primary != null)
                            _nModelText.text = "模型  n=" + root.primary.matched_choices +
                                "  p=" + root.primary.p_direction.ToString("0.0000") +
                                "  distance p=" + root.primary.p_distance.ToString("0.00") +
                                "  " + root.evidence;
                        else _nModelText.text = "模型：解析失败";
                    }
                    else _nModelText.text = "模型：未运行（缺少 ab_agent_result.json）";
                }
                catch { _nModelText.text = "模型：加载失败"; }
            }
            if (_nPhaseChart != null)
            {
                var q = detailed ? _nSelectedQuadrant : 0;
                _nPhaseChart.texture = _chartCache.GetOrCreate(
                    "phase:" + q + ":" + (detailed ? "d" : "o") + ":" +
                    (_nSession != null ? _nSession.sessionId : ""),
                    () => DashboardCharts.PhaseRibbon(_nSession, q, 2400, 300));
            }
            RefreshDecision();
            var phaseQ = _nSelectedQuadrant >= 0 ? _nSelectedQuadrant : 0;
            var phaseTag = phaseQ == 0 ? "Q0_right_up" : phaseQ == 1 ? "Q1_left_up" :
                phaseQ == 2 ? "Q2_left_down" : "Q3_right_down";
            DpiCalibration.Trial phaseTrial = null;
            if (_nSession != null && _nSession.trials != null)
                for (var i = _nSession.trials.Count - 1; i >= 0; i--)
                {
                    var tr = _nSession.trials[i];
                    if (tr.movementQuadrant == phaseTag && tr.primaryMovementMs > 0f)
                    { phaseTrial = tr; break; }
                }
            if (phaseTrial != null)
            {
                var r = Mathf.Max(0f, phaseTrial.reactionMs);
                var p1 = Mathf.Max(0f, phaseTrial.primaryMovementMs);
                var c1 = Mathf.Max(0f, phaseTrial.correctionMs);
                var d1 = Mathf.Max(0f, phaseTrial.clickDwellMs);
                var total = Mathf.Max(0.001f, r + p1 + c1 + d1);
                var startPhase = 0.08f * (p1 + c1 + d1);
                var vals = new[] { r, startPhase, Mathf.Max(0f, p1 - startPhase), c1, d1 };
                var names = new[] { "等待 ", "启动 ", "主运动 ", "修正 ", "停留 " };
                var cum = 0f;
                for (var i = 0; i < 5; i++)
                {
                    var frac = vals[i] / total;
                    var segStart = 10f + 1224f * cum;
                    var segMid = segStart + 1224f * frac * 0.5f;
                    var labelWidth = Mathf.Clamp(1224f * frac - 6f, 52f, 180f);
                    _nPhaseLabels[i].text = names[i] + "\n" + vals[i].ToString("0") + "ms";
                    _nPhaseLabels[i].alignment = TextAnchor.MiddleCenter;
                    _nPhaseLabels[i].rectTransform.pivot = new Vector2(0.5f, 0.5f);
                    _nPhaseLabels[i].rectTransform.anchoredPosition =
                        new Vector2(segMid, -158f);
                    _nPhaseLabels[i].rectTransform.sizeDelta = new Vector2(labelWidth, 22f);
                    _nPhaseLabels[i].gameObject.SetActive(frac >= 0.02f);
                    cum += frac;
                }
            }
            var signature = (_nSession != null ? _nSession.sessionId : "") + ":" + _nSelectedQuadrant;
            if (!_llmBusy && signature != _llmSignature)
            {
                _llmSignature = signature;
                StartCoroutine(RequestLlm(signature));
            }
        }

        private System.Collections.IEnumerator RequestLlm(string signature)
        {
            _llmBusy = true;
            var features = QuadrantFeatureExtractor.Extract(_nSession);
            var f = _nSelectedQuadrant >= 0 ? features.Quadrants[_nSelectedQuadrant] : null;
            var prompt = "你是瞄准训练分析助手。只用以下统计事实，不得编造数字，输出3条中文结论，每条不超过40字。\n";
            if (f != null)
                prompt += "象限 " + f.Name + " 命中率" + (f.HitRate*100f).ToString("0.0") +
                          "% 误差" + f.MeanError.ToString("0.000") +
                          " 效率" + f.MeanEfficiency.ToString("0.000") +
                          " 偏差" + f.MeanDeviation.ToString("0.000") +
                          " 反向往" + (f.MeanReverse*100f).ToString("0.0") + "%\n";
            else
                prompt += "当前为总体分析。\n";
            prompt += "结论必须注明证据不足时不要下强结论。";
            var json = "{\"model\":\"qwen2.5:14b\",\"messages\":[{\"role\":\"user\",\"content\":\"" +
                       EscapeJson(prompt) + "\"}],\"temperature\":0.2}";
            var request = new UnityEngine.Networking.UnityWebRequest(
                "http://127.0.0.1:11434/v1/chat/completions", "POST");
            request.uploadHandler = new UnityEngine.Networking.UploadHandlerRaw(
                System.Text.Encoding.UTF8.GetBytes(json));
            request.downloadHandler = new UnityEngine.Networking.DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.timeout = 30;
            yield return request.SendWebRequest();
            if (request.result == UnityEngine.Networking.UnityWebRequest.Result.Success &&
                signature == _llmSignature && _nAiText != null)
            {
                try
                {
                    var response = JsonUtility.FromJson<LlmResponse>(request.downloadHandler.text);
                    if (response != null && response.choices != null && response.choices.Length > 0)
                        _nAiText.text = response.choices[0].message.content;
                }
                catch { }
            }
            request.Dispose();
            _llmBusy = false;
        }

        private static string EscapeJson(string value)
        {
            return value.Replace("\\", "\\\\").Replace("\"", "\\\"")
                .Replace("\n", "\\n").Replace("\r", "");
        }

        public void AnalysisPointerDown(Vector2 screenPoint)
        {
            if (_nDecisionChart != null && RectTransformUtility.RectangleContainsScreenPoint(
                    _nDecisionChart.rectTransform, screenPoint, null))
            {
                _nDecisionDragging = true;
                _nDecisionDragLast = screenPoint;
                return;
            }
            for (var i = 0; i < 4; i++)
            {
                if (_nQuadrants[i] == null) continue;
                if (!RectTransformUtility.RectangleContainsScreenPoint(
                        _nQuadrants[i].rectTransform, screenPoint, null)) continue;
                _nSelectedQuadrant = i;
                _nQuadDragging = i;
                _nQuadDragLast = screenPoint;
                RefreshNewAnalysis();
                return;
            }
            _nQuadDragging = -1;
        }

        public void AnalysisDrag(Vector2 screenPoint)
        {
            if (_nDecisionDragging)
            {
                var d = screenPoint - _nDecisionDragLast;
                _nDecisionDragLast = screenPoint;
                var panLimit = 600f + 700f * _nDecisionZoom;
                var panSpeed = 2f * Mathf.Clamp(_nDecisionZoom, 1f, 4f);
                _nDecisionPan = new Vector2(
                    Mathf.Clamp(_nDecisionPan.x + d.x * panSpeed, -panLimit, panLimit),
                    Mathf.Clamp(_nDecisionPan.y + d.y * panSpeed, -panLimit, panLimit));
                RefreshDecision();
                return;
            }
            if (_nQuadDragging < 0 || _nQuadDragging >= 4) return;
            var delta = screenPoint - _nQuadDragLast;
            if (delta.sqrMagnitude < 0.01f) return;
            _nQuadDragLast = screenPoint;
            var pan = _nQuadPan[_nQuadDragging];
            // Pan is in 384px texture space, while the card displays at 190px.
            // Scale the mouse delta so the trajectory follows the cursor 1:1.
            pan.x = Mathf.Clamp(pan.x + delta.x * 2f, -900f, 900f);
            pan.y = Mathf.Clamp(pan.y + delta.y * 2f, -900f, 900f);
            _nQuadPan[_nQuadDragging] = pan;
            RefreshNewQuadrant(_nQuadDragging);
        }

        public void AnalysisPointerUp()
        {
            _nQuadDragging = -1;
            _nDecisionDragging = false;
        }

        public void AnalysisScroll(Vector2 screenPoint, float delta)
        {
            if (Mathf.Abs(delta) < 0.01f) return;
            if (_nDecisionChart != null && RectTransformUtility.RectangleContainsScreenPoint(
                    _nDecisionChart.rectTransform, screenPoint, null))
            {
                _nDecisionZoom = Mathf.Clamp(_nDecisionZoom * Mathf.Exp(delta * 0.12f), 0.4f, 4f);
                RefreshDecision();
                return;
            }
            for (var i = 0; i < 4; i++)
            {
                if (_nQuadrants[i] == null) continue;
                if (!RectTransformUtility.RectangleContainsScreenPoint(
                        _nQuadrants[i].rectTransform, screenPoint, null)) continue;
                var next = _nQuadZoom[i] * Mathf.Exp(delta * 0.12f);
                _nQuadZoom[i] = Mathf.Clamp(next, 0.35f, 5f);
                RefreshNewQuadrant(i);
                return;
            }
        }

        private void RefreshNewQuadrant(int index)
        {
            if (_nQuadrants[index] == null) return;
            var zoom = _nQuadZoom[index];
            if (_nQuadZoomLabels[index] != null)
                _nQuadZoomLabels[index].text = "x" + zoom.ToString("0.00");
            _nQuadrants[index].texture = _chartCache.GetOrCreate(
                "quad:" + index + ":" + (_nSession != null ? _nSession.sessionId : "") +
                ":" + zoom.ToString("0.00") + ":" +
                _nQuadPan[index].x.ToString("0.0") + ":" +
                _nQuadPan[index].y.ToString("0.0"),
                () => DashboardCharts.MouseQuadrant(_nSession, index, 384, 384, zoom,
                    _nQuadPan[index].x, _nQuadPan[index].y));
        }

        public void ShowNewAnalysis(
            List<AnalysisHistoryRecord> records, DpiCalibration primary)
        {
            _nRecords = records;
            _nSession = primary != null ? primary.Data : null;
            _hoverSession = _nSession;
            _nSelectedPetal = DefaultPetal(_nSession);
            _selectedPetal = _nSelectedPetal;
            _nSelectedQuadrant = -1;
            _nDecisionZoom = 1f;
            _nDecisionPan = Vector2.zero;
            for (var qi = 0; qi < 4; qi++) { _nQuadZoom[qi] = 1f; _nQuadPan[qi] = Vector2.zero; }
            _menuRoot.SetActive(false);
            _hudRoot.SetActive(false);
            _pauseRoot.SetActive(false);
            _resultRoot.SetActive(false);
            _userRoot.SetActive(false);
            _calibSetupRoot.SetActive(false);
            _calibRoot.SetActive(false);
            _calibResultRoot.SetActive(false);
            _analysisRoot.SetActive(true);
            _countdownRoot.SetActive(false);
            _hitMarkerRoot.SetActive(false);
            _floatingRoot.SetActive(false);
            _toastRoot.SetActive(false);
            RefreshNewAnalysis();
        }

        private void RefreshLegacyAnalysisPage()
        {
            var groups = new SortedDictionary<int, List<AnalysisHistoryRecord>>();
            if (_nRecords != null)
            {
                for (var i = 0; i < _nRecords.Count; i++)
                {
                    var dpi = _nRecords[i].dpi > 0 ? _nRecords[i].dpi : 0;
                    if (!groups.ContainsKey(dpi)) groups[dpi] = new List<AnalysisHistoryRecord>();
                    groups[dpi].Add(_nRecords[i]);
                }
            }

            var keys = new List<int>(groups.Keys);
            _nDpiOffset = Mathf.Clamp(_nDpiOffset, 0, Mathf.Max(0, keys.Count - 3));
            if (_nDpiSlider != null)
            {
                _nDpiSlider.maxValue = Mathf.Max(0, keys.Count - 3);
                _nDpiSlider.SetValueWithoutNotify(_nDpiOffset);
                _nDpiSlider.interactable = keys.Count > 3;
            }
            if (_nDpiWindowText != null)
                _nDpiWindowText.text = keys.Count == 0
                    ? "DPI 0"
                    : "DPI " + (_nDpiOffset + 1) + "-" +
                      Mathf.Min(keys.Count, _nDpiOffset + 3) + " / " + keys.Count;

            var maxScore = 1;
            if (_nRecords != null)
                for (var i = 0; i < _nRecords.Count; i++)
                    maxScore = Mathf.Max(maxScore, _nRecords[i].score);

            for (var r = 0; r < 3; r++)
            {
                var keyIndex = _nDpiOffset + r;
                var active = keyIndex < keys.Count;
                _nRowActive[r] = active;
                _nRows[r].gameObject.SetActive(active);
                if (!active) continue;
                _nRowDpi[r] = keys[keyIndex];
                var list = groups[keys[keyIndex]];
                _nDpiLabels[r].text = "DPI " + keys[r];
                var high = 0;
                var low = int.MaxValue;
                for (var i = 0; i < list.Count; i++)
                {
                    high = Mathf.Max(high, list[i].score);
                    low = Mathf.Min(low, list[i].score);
                }
                if (low == int.MaxValue) low = 0;
                var rowMax = Mathf.Max(1, high);
                SetMiniBar(_nHighFills[r], high / (float)rowMax, AnalysisTheme.ProfileBlue);
                SetMiniBar(_nLowFills[r], low / (float)rowMax, AnalysisTheme.DpiRed);

                var start = Mathf.Max(0, list.Count - 6);
                for (var c = 0; c < 6; c++)
                {
                    var has = start + c < list.Count;
                    _nScoreRings[r, c].gameObject.SetActive(has);
                    _nScoreLabels[r, c].gameObject.SetActive(has);
                    if (!has) continue;
                    _nScorePaths[r, c] = list[start + c].path;
                    _nScoreLabels[r, c].text = list[start + c].score.ToString();
                }
            }

            if (_nAiText != null)
            {
                var features = QuadrantFeatureExtractor.Extract(_nSession);
                _nAiText.text = _quadrantAgent.Analyze(features).ToText();
            }

            if (_nProfileChart != null && _nSession != null)
            {
                ReplaceAnalysisTexture(ref _nProfileTexture,
                    DirectionProfile.Render(_nSession, _nSelectedPetal, 620, 212));
                _nProfileChart.texture = _nProfileTexture;
            }

            for (var i = 0; i < 4; i++)
            {
                if (_nQuadrants[i] == null) continue;
                var zoom = _nQuadZoom[i];
                if (_nQuadZoomLabels[i] != null)
                    _nQuadZoomLabels[i].text = "x" + zoom.ToString("0.00");
                _nQuadrants[i].texture = _chartCache.GetOrCreate(
                    "quad:" + i + ":" + (_nSession != null ? _nSession.sessionId : "") +
                    ":" + zoom.ToString("0.00") + ":" +
                    _nQuadPan[i].x.ToString("0.0") + ":" + _nQuadPan[i].y.ToString("0.0"),
                    () => DashboardCharts.MouseQuadrant(_nSession, i, 384, 384, zoom,
                        _nQuadPan[i].x, _nQuadPan[i].y));
            }
        }

        private void BuildCalibrationSetup()
        {
            var bg = CreateImage(_calibSetupRoot.transform, "Background", Palette.Green);
            bg.raycastTarget = false;
            var page = PanelAt(_calibSetupRoot.transform, "Page", 240f, 100f, 800f, 520f);

            TextAt(page, "Header", "ABILITY TEST SETUP", 10, Palette.Ink,
                TopCenter, new Vector2(0f, 18f), new Vector2(420f, 16f), TextAnchor.UpperCenter);
            TextAt(page, "Title", "调整鼠标灵敏度", 26, Palette.Ink,
                TopCenter, new Vector2(0f, 36f), new Vector2(420f, 32f), TextAnchor.UpperCenter);
            TextAt(page, "Sub", "使用你自己的灵敏度进行测试，不再比较三档 DPI", 10, Palette.Muted,
                TopCenter, new Vector2(0f, 72f), new Vector2(620f, 16f), TextAnchor.UpperCenter);

            _calibSetupValues = new Text[1];
            TextAt(page, "L0", "当前灵敏度", 13, Palette.Muted,
                TopLeft, new Vector2(80f, 154f), new Vector2(140f, 20f), TextAnchor.UpperLeft);
            _calibSetupValues[0] = TextAt(page, "V0", "0.400", 34, Palette.Ink,
                TopLeft, new Vector2(230f, 144f), new Vector2(160f, 44f), TextAnchor.UpperLeft);
            _calibSetupValues[0].fontStyle = FontStyle.Bold;
            ButtonAt(page, "Minus", "−", 430f, 146f, 48f, 40f,
                false, 22, () => _game.AdjustCalibrationSensitivity(-SixTargetsGame.SensStep));
            ButtonAt(page, "Plus", "+", 600f, 146f, 48f, 40f,
                false, 22, () => _game.AdjustCalibrationSensitivity(SixTargetsGame.SensStep));

            _calibSetupHint = TextAt(page, "Hint",
                "范围 0.100–2.000，步进 0.010。测试和结算都会使用这个灵敏度。",
                9, Palette.Dim, TopCenter, new Vector2(0f, 224f), new Vector2(660f, 30f),
                TextAnchor.UpperCenter);

            ButtonAt(page, "Start", "开始测试", 110f, 292f, 270f, 52f,
                true, 21, _game.StartCalibration);
            ButtonAt(page, "Back", "返回主菜单", 420f, 292f, 270f, 52f,
                false, 17, _game.GoMenu);

            TextAt(page, "Foot", "SPACE / ENTER 开始    ·    ESC 返回",
                9, Palette.Dim, TopCenter, new Vector2(0f, 372f),
                new Vector2(460f, 14f), TextAnchor.UpperCenter);
        }

        private void BuildCalibration()
        {
            var root = _calibRoot.transform;

            TextAt(root, "Brand", "ABILITY TEST", 16, Palette.Ink,
                TopLeft, new Vector2(64f, 28f), new Vector2(360f, 24f), TextAnchor.UpperLeft)
                .fontStyle = FontStyle.Bold;
            TextAt(root, "Sub", "CUSTOM SENSITIVITY  ·  SINGLE TARGET", 9, Palette.Muted,
                TopLeft, new Vector2(66f, 52f), new Vector2(420f, 16f), TextAnchor.UpperLeft);

            _calibBlock = TextAt(root, "Block", "BLOCK 1 / 6", 11, Palette.Ink,
                TopCenter, new Vector2(0f, 26f), new Vector2(360f, 18f), TextAnchor.UpperCenter);
            _calibDpi = TextAt(root, "Dpi", "400 DPI  ·  SMALL", 26, Palette.Ink,
                TopCenter, new Vector2(0f, 48f), new Vector2(520f, 34f), TextAnchor.UpperCenter);
            _calibDpi.fontStyle = FontStyle.Bold;
            _calibTrial = TextAt(root, "Trial", "TRIAL 1 / 8", 10, Palette.Muted,
                TopCenter, new Vector2(0f, 88f), new Vector2(260f, 16f), TextAnchor.UpperCenter);

            _calibHint = TextAt(root, "Hint", "移动到目标 · 左键射击 · ESC 退出校准", 12, Palette.Ink,
                BottomCenter, new Vector2(0f, 42f), new Vector2(700f, 20f), TextAnchor.LowerCenter);

            var h = CreateImage(root, "CrossH", Palette.Black);
            var hr = h.rectTransform;
            hr.anchorMin = Center;
            hr.anchorMax = Center;
            hr.pivot = Center;
            hr.sizeDelta = new Vector2(8f, 1f);
            hr.anchoredPosition = Vector2.zero;
            h.raycastTarget = false;

            var v = CreateImage(root, "CrossV", Palette.Black);
            var vr = v.rectTransform;
            vr.anchorMin = Center;
            vr.anchorMax = Center;
            vr.pivot = Center;
            vr.sizeDelta = new Vector2(1f, 8f);
            vr.anchoredPosition = Vector2.zero;
            v.raycastTarget = false;
        }

        private void BuildCalibrationResult()
        {
            var background = CreateImage(_calibResultRoot.transform, "Background", Palette.Green);
            background.raycastTarget = false;
            var page = PanelAt(_calibResultRoot.transform, "Page", 100f, 44f, 1080f, 632f);

            TextAt(page, "Header", "ABILITY TEST REPORT", 10, Palette.Ink,
                TopCenter, new Vector2(0f, 14f), new Vector2(420f, 16f), TextAnchor.UpperCenter);
            TextAt(page, "Title", "能力测试报告", 26, Palette.Ink,
                TopCenter, new Vector2(0f, 30f), new Vector2(300f, 32f), TextAnchor.UpperCenter);

            _calibRecommend = TextAt(page, "Recommend", "当前灵敏度 0.400", 38, Palette.Ink,
                TopCenter, new Vector2(0f, 76f), new Vector2(700f, 48f), TextAnchor.UpperCenter);
            _calibRecommend.fontStyle = FontStyle.Bold;
            _calibSub = TextAt(page, "Sub", "", 10, Palette.Muted,
                TopCenter, new Vector2(0f, 128f), new Vector2(760f, 16f), TextAnchor.UpperCenter);

            var headers = new[] { "条件", "命中率", "中位射击", "中位误差", "SAT" };
            var xs = new[] { 74f, 258f, 430f, 636f, 828f };
            for (var i = 0; i < headers.Length; i++)
            {
                TextAt(page, "Head" + i, headers[i], 10, Palette.Muted,
                    TopLeft, new Vector2(xs[i], 176f), new Vector2(170f, 16f), TextAnchor.UpperLeft);
            }

            _calibRowDpi = new Text[3];
            _calibRowHit = new Text[3];
            _calibRowShot = new Text[3];
            _calibRowError = new Text[3];
            _calibRowSat = new Text[3];
            for (var i = 0; i < 3; i++)
            {
                var y = 206f + i * 58f;
                _calibRowDpi[i] = TextAt(page, "Dpi" + i, "—", 20, Palette.Ink,
                    TopLeft, new Vector2(xs[0], y), new Vector2(160f, 26f), TextAnchor.UpperLeft);
                _calibRowHit[i] = TextAt(page, "Hit" + i, "—", 18, Palette.Ink,
                    TopLeft, new Vector2(xs[1], y), new Vector2(150f, 26f), TextAnchor.UpperLeft);
                _calibRowShot[i] = TextAt(page, "Shot" + i, "—", 18, Palette.Ink,
                    TopLeft, new Vector2(xs[2], y), new Vector2(180f, 26f), TextAnchor.UpperLeft);
                _calibRowError[i] = TextAt(page, "Error" + i, "—", 18, Palette.Ink,
                    TopLeft, new Vector2(xs[3], y), new Vector2(160f, 26f), TextAnchor.UpperLeft);
                _calibRowSat[i] = TextAt(page, "Sat" + i, "—", 18, Palette.Gold,
                    TopLeft, new Vector2(xs[4], y), new Vector2(150f, 26f), TextAnchor.UpperLeft);
                _calibRowSat[i].fontStyle = FontStyle.Bold;
            }

            _calibNote = TextAt(page, "Note", "", 9, Palette.Muted,
                TopLeft, new Vector2(74f, 394f), new Vector2(900f, 52f), TextAnchor.UpperLeft);

            ButtonAt(page, "Retry", "重新校准", 150f, 500f, 220f, 48f,
                true, 17, _game.StartCalibration);
            ButtonAt(page, "Menu", "返回主菜单", 650f, 500f, 220f, 48f,
                false, 16, _game.GoMenu);

            TextAt(page, "Hint", "空格 / R 重新校准    ·    ESC 返回主菜单",
                9, Palette.Dim, TopCenter, new Vector2(0f, 566f),
                new Vector2(460f, 14f), TextAnchor.UpperCenter);
        }

        private void BuildTopLayer(Transform canvas)
        {
            _hitMarkerRoot = new GameObject("HitMarker", typeof(RectTransform));
            var hitRect = _hitMarkerRoot.GetComponent<RectTransform>();
            hitRect.SetParent(canvas, false);
            hitRect.anchorMin = Center;
            hitRect.anchorMax = Center;
            hitRect.pivot = Center;
            hitRect.anchoredPosition = Vector2.zero;
            hitRect.sizeDelta = new Vector2(80f, 80f);
            _hitMarker = TextAt(_hitMarkerRoot.transform, "Mark", "×", 36, Palette.Ink,
                Center, Vector2.zero, new Vector2(80f, 80f), TextAnchor.MiddleCenter);
            _hitMarker.fontStyle = FontStyle.Bold;

            _floatingRoot = new GameObject("FloatingScore", typeof(RectTransform));
            var floatRect = _floatingRoot.GetComponent<RectTransform>();
            floatRect.SetParent(canvas, false);
            floatRect.anchorMin = Center;
            floatRect.anchorMax = Center;
            floatRect.pivot = Center;
            floatRect.anchoredPosition = new Vector2(0f, 34f);
            floatRect.sizeDelta = new Vector2(300f, 42f);
            _floatingGroup = _floatingRoot.AddComponent<CanvasGroup>();
            _floatingScore = TextAt(_floatingRoot.transform, "Text", "+100", 26, Palette.White,
                Center, Vector2.zero, new Vector2(300f, 42f), TextAnchor.MiddleCenter);
            _floatingScore.fontStyle = FontStyle.Bold;
            AddOutline(_floatingScore, Palette.Black, 1f);

            var toast = PanelAt(canvas, "SensToast", 522f, 596f, 236f, 34f);
            _toastRoot = toast.gameObject.transform.parent.gameObject;
            _toastGroup = _toastRoot.AddComponent<CanvasGroup>();
            _toastText = TextAt(toast, "Text", "", 12, Palette.Ink,
                Center, Vector2.zero, new Vector2(220f, 20f), TextAnchor.MiddleCenter);
        }

        public void ShowMenu()
        {
            _menuRoot.SetActive(true);
            _hudRoot.SetActive(false);
            _pauseRoot.SetActive(false);
            _resultRoot.SetActive(false);
            _userRoot.SetActive(false);
            _analysisRoot.SetActive(false);
            _calibSetupRoot.SetActive(false);
            _calibRoot.SetActive(false);
            _calibResultRoot.SetActive(false);
            _countdownRoot.SetActive(false);
            _hitMarkerRoot.SetActive(false);
            _floatingRoot.SetActive(false);
            _toastRoot.SetActive(false);
            _goFlash.color = new Color(1f, 1f, 1f, 0f);
            RefreshMenu();
            RefreshAudio();
        }

        public void ShowGame()
        {
            _menuRoot.SetActive(false);
            _hudRoot.SetActive(true);
            _countdownRoot.SetActive(false);
            _pauseRoot.SetActive(false);
            _resultRoot.SetActive(false);
            _calibRoot.SetActive(false);
            _calibResultRoot.SetActive(false);
            _hitMarkerRoot.SetActive(false);
            _floatingRoot.SetActive(false);
        }

        public void ShowCountdown(int number)
        {
            _countdownRoot.SetActive(true);
            _countdownNumber.text = number.ToString();
            _crosshairRoot.SetActive(false);
        }

        public void HideCountdown()
        {
            _countdownRoot.SetActive(false);
        }

        public void ShowPause()
        {
            _pauseRoot.SetActive(true);
            _countdownRoot.SetActive(false);
            _crosshairRoot.SetActive(false);
            _hitMarkerRoot.SetActive(false);
            _floatingRoot.SetActive(false);
            _toastRoot.SetActive(false);
            _goFlash.color = new Color(1f, 1f, 1f, 0f);
            RefreshPause();
        }

        public void HidePause()
        {
            _pauseRoot.SetActive(false);
        }

        public void ShowResult(bool newRecord)
        {
            _menuRoot.SetActive(false);
            _hudRoot.SetActive(false);
            _resultRoot.SetActive(true);
            _pauseRoot.SetActive(false);
            _userRoot.SetActive(false);
            _analysisRoot.SetActive(false);
            _calibSetupRoot.SetActive(false);
            _calibRoot.SetActive(false);
            _calibResultRoot.SetActive(false);
            _countdownRoot.SetActive(false);
            _crosshairRoot.SetActive(false);
            _hitMarkerRoot.SetActive(false);
            _floatingRoot.SetActive(false);
            _toastRoot.SetActive(false);
            _goFlash.color = new Color(1f, 1f, 1f, 0f);
            _resultFade = 0f;
            _resultGroup.alpha = 0f;
            RefreshResult(newRecord);
        }

        public void HideResult()
        {
            _resultRoot.SetActive(false);
        }

        public void ShowSessionAnalysis(AimTelemetry.Session session)
        {
            ShowAnalysisShell("六目标数据分析", "墙面轨迹 · 速度剖面 · 诊断建议");
            _hoverSession = null;
            _hoverShots = null;
            _hoverCounts = null;
            _analysisTooltip.gameObject.SetActive(false);
            _analysisHeader.gameObject.SetActive(true);
            _analysisSub.gameObject.SetActive(true);
            _analysisHeader.text = "SESSION ANALYSIS";
            _analysisClickReadyAt = Time.unscaledTime + 0.25f;
            _analysisProfileChart.gameObject.SetActive(false);
            _analysisProfileLabel.gameObject.SetActive(false);
            _analysisChartA.gameObject.SetActive(true);
            _analysisChartALabel.gameObject.SetActive(true);
            _analysisChartA.rectTransform.anchoredPosition = new Vector2(300f, -96f);
            _analysisChartALabel.rectTransform.anchoredPosition = new Vector2(300f, -76f);
            _analysisChartA.rectTransform.sizeDelta = new Vector2(660f, 300f);
            _analysisChartB.rectTransform.anchoredPosition = new Vector2(300f, -428f);
            _analysisChartBLabel.rectTransform.anchoredPosition = new Vector2(300f, -408f);
            _analysisChartB.gameObject.SetActive(true);
            _analysisChartBLabel.gameObject.SetActive(true);
            for (var i = 0; i < _discLabels.Length; i++) _discLabels[i].gameObject.SetActive(false);
            ReplaceAnalysisTexture(ref _analysisTextureA, AnalysisCharts.SessionMap(session, 1320, 600));
            ReplaceAnalysisTexture(ref _analysisTextureB, AnalysisCharts.SpeedProfile(session, 1320, 340));
            _analysisChartA.texture = _analysisTextureA;
            _analysisChartB.texture = _analysisTextureB;
            _analysisChartALabel.text = "墙面轨迹 / 红=目标 灰=3R 近失 褐=A→B 走廊";
            _analysisChartBLabel.text = "速度剖面 / 蓝→金 = 慢→快";
            _analysisStats.text = SessionStats(session);
            _analysisFindings.text = SessionFindings(session);
            if (_analysisSummary != null) _analysisSummary.text = "";
        }

        public void ShowCalibrationAnalysis(DpiCalibration calibration)
        {
            ShowAnalysisShell("射击能力分析", "六区块能力画像");
            _hoverSession = calibration.Data;
            _hoverShots = PetalChart.ShotCounts(calibration.Data);
            _hoverCounts = PetalChart.Counts(calibration.Data, out _hoverMaxCount);
            _analysisTooltip.gameObject.SetActive(false);
            _analysisHeader.gameObject.SetActive(false);
            _analysisSub.gameObject.SetActive(false);
            _analysisHeader.text = "PLAYER ABILITY / PETAL";
            _analysisChartA.gameObject.SetActive(true);
            _analysisChartALabel.gameObject.SetActive(false);
            _analysisChartA.rectTransform.anchoredPosition = new Vector2(629f, -292f);
            _analysisChartA.rectTransform.sizeDelta = new Vector2(220f, 220f);
            _analysisProfileLabel.gameObject.SetActive(true);
            _analysisProfileChart.gameObject.SetActive(true);
            if (_miniHistoryChart != null) _miniHistoryChart.gameObject.SetActive(true);
            if (_miniDpiChart != null) _miniDpiChart.gameObject.SetActive(true);
            if (_reactionChart != null) _reactionChart.gameObject.SetActive(true);
            if (_trajectoryChart != null) _trajectoryChart.gameObject.SetActive(true);
            if (_sankeyChart != null) _sankeyChart.gameObject.SetActive(true);
            _selectedPetal = DefaultPetal(_hoverSession);
            _analysisClickReadyAt = Time.unscaledTime + 0.25f;
            RefreshDirectionProfile();
            _analysisChartB.gameObject.SetActive(false);
            _analysisChartBLabel.gameObject.SetActive(false);
            RefreshSankeyChart();
            RefreshPetalTexture();
            UpdatePetalSelectionLabel();
            _analysisChartALabel.text = "八方向花瓣 / 黑点=命中 红点=落空 / 内三柱：浅蓝=未捕捉 深蓝=微调 红=落空 / 外弧=射击次数";
            for (var i = 0; i < _discLabels.Length; i++) _discLabels[i].gameObject.SetActive(false);
            _analysisStats.text = CalibrationStats(calibration);
            _analysisFindings.text = CalibrationFindings(calibration);
            if (calibration.Data != null && calibration.Data.trials.Count > 0)
            {
                var hits = 0;
                var error = 0f;
                for (var i = 0; i < calibration.Data.trials.Count; i++)
                {
                    if (calibration.Data.trials[i].hit) hits++;
                    error += calibration.Data.trials[i].errorR;
                }

                _analysisSummary.text = "命中 " +
                    (hits * 100f / calibration.Data.trials.Count).ToString("0.0") +
                    "%   ·   平均误差 " + (error / calibration.Data.trials.Count).ToString("0.00") + "R";
            }
        }

        private AnalysisContext BuildAnalysisContext()
        {
            return new AnalysisContext
            {
                session = _hoverSession,
                direction = _selectedPetal,
                primaryReactions = _reactionPointsA,
                compareReactions = _reactionPointsB,
                sessions = _multiSessions
            };
        }

        public void SetMultiSessions(List<DpiCalibration.Session> sessions)
        {
            _multiSessions = sessions;
            RebuildMultiHoverCache();
        }

        private void RebuildMultiHoverCache()
        {
            _hoverMultiCounts = null;
            _hoverMultiShots = null;
            _hoverMultiMaxTotal = 1;
            if (_multiSessions == null || _multiSessions.Count < 2) return;

            var count = _multiSessions.Count;
            _hoverMultiCounts = new int[count][];
            _hoverMultiShots = new int[count][];
            for (var s = 0; s < count; s++)
            {
                _hoverMultiCounts[s] = PetalChart.Counts(_multiSessions[s], out _);
                _hoverMultiShots[s] = PetalChart.ShotCounts(_multiSessions[s]);
            }

            for (var p = 0; p < 8; p++)
            {
                for (var b = 0; b < 3; b++)
                {
                    var total = 0;
                    for (var s = 0; s < count; s++)
                        total += _hoverMultiCounts[s][p * 3 + b];
                    _hoverMultiMaxTotal = Mathf.Max(_hoverMultiMaxTotal, total);
                }
            }
        }

        public void ShowMultiAnalysis(
            DpiCalibration primary, List<DpiCalibration.Session> sessions, string scope)
        {
            _multiSessions = sessions;
            RebuildMultiHoverCache();
            _compareSession = sessions != null && sessions.Count > 1 ? sessions[1] : null;
            ShowCalibrationAnalysis(primary);
            SetAnalysisScope(scope);
        }

        private void AddHistoryComparison()
        {
            if (_historyQueueMode)
            {
                _historyQueueMode = false;
                _comparison.Clear();
                RefreshHistoryChart();
                UpdateComparisonLabel();
                var index = DashboardCharts.MiniRingRecordIndex(_dashboardRecords,
                    _historyFocus - _historyWindowOffset, _historyWindowOffset);
                if (index >= 0) _game.OpenAnalysisRecord(index);
                return;
            }

            _historyQueueMode = true;
            _dpiQueueMode = false;
            _comparison.Clear();
            RefreshHistoryChart();
            UpdateComparisonLabel();
        }

        private void AddDpiComparison()
        {
            if (_dpiQueueMode)
            {
                _dpiQueueMode = false;
                _comparison.Clear();
                RefreshHistoryChart();
                UpdateComparisonLabel();
                var dpi = DashboardCharts.DpiGroupValueAt(_dashboardRecords,
                    _dpiFocus - _dpiWindowOffset, _dpiWindowOffset);
                var index = BestRecordForDpi(dpi);
                if (index >= 0) _game.OpenAnalysisRecord(index);
                return;
            }

            _dpiQueueMode = true;
            _historyQueueMode = false;
            _comparison.Clear();
            RefreshHistoryChart();
            UpdateComparisonLabel();
        }

        private static int EstimateDpi(float sensitivity)
        {
            if (sensitivity <= 0.0001f) return 0;
            return Mathf.RoundToInt(914.4f / (0.07f * sensitivity * 50f));
        }

        private int BestRecordForDpi(int dpi)
        {
            if (_dashboardRecords == null || dpi <= 0) return -1;
            var index = -1;
            var score = int.MinValue;
            for (var i = 0; i < _dashboardRecords.Count; i++)
            {
                if (_dashboardRecords[i].dpi != dpi || _dashboardRecords[i].score <= score) continue;
                score = _dashboardRecords[i].score;
                index = i;
            }
            return index;
        }

        private void UpdateComparisonLabel()
        {
            if (_comparisonQueueText == null) return;
            var count = _historyQueueMode ? _comparison.History.Count : _comparison.Dpi.Count;
            _comparisonQueueText.text = _historyQueueMode
                ? "对比队列 " + count + " / 3"
                : _dpiQueueMode ? "DPI 队列 " + count + " / 3" : "";
        }

        private void SetDpiCompareMode(bool average)
        {
            _comparison.DpiAverage = average;
            UpdateComparisonLabel();
            if (_comparison.Dpi.Count > 0)
                _game.OpenMultiDpi(new List<int>(_comparison.Dpi), average);
        }

        private bool TryClickMiniRing(RawImage chart, Vector2 screenPoint, bool dpi)
        {
            if (chart == null || !chart.gameObject.activeInHierarchy ||
                _dashboardRecords == null) return false;
            var rect = chart.rectTransform;
            if (!RectTransformUtility.RectangleContainsScreenPoint(rect, screenPoint, null))
                return false;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    rect, screenPoint, null, out var local)) return false;
            var nx = Mathf.Clamp01((local.x - rect.rect.xMin) /
                                   Mathf.Max(1f, rect.rect.width));
            var slot = Mathf.Clamp(Mathf.RoundToInt(nx * 10f - 0.5f), 0, 9);
            if (!dpi && _historyQueueMode)
            {
                var queueIndex = DashboardCharts.MiniRingRecordIndex(
                    _dashboardRecords, slot, _historyWindowOffset);
                if (queueIndex < 0) return false;
                _comparison.ToggleHistory(queueIndex);
                _historyFocus = Mathf.Clamp(_historyWindowOffset + 4, 0,
                    Mathf.Max(0, _dashboardRecords.Count - 1));
                RefreshHistoryChart();
                UpdateComparisonLabel();
                if (_comparison.History.Count > 0)
                    _game.OpenMultiHistory(new List<int>(_comparison.History));
                return true;
            }

            if (dpi && _dpiQueueMode)
            {
                var queueDpi = DashboardCharts.DpiGroupValueAt(
                    _dashboardRecords, slot, _dpiWindowOffset);
                if (queueDpi <= 0) return false;
                _comparison.ToggleDpi(queueDpi);
                _dpiFocus = _dpiWindowOffset + 4;
                RefreshHistoryChart();
                UpdateComparisonLabel();
                if (_comparison.Dpi.Count > 0)
                    _game.OpenMultiDpi(new List<int>(_comparison.Dpi), _comparison.DpiAverage);
                return true;
            }

            if (dpi)
            {
                var dpiValue = DashboardCharts.DpiGroupValueAt(_dashboardRecords, slot, _dpiWindowOffset);
                if (dpiValue <= 0) return false;
                _dpiFocus = slot + _dpiWindowOffset;
                RefreshHistoryChart();
                _game.OpenAnalysisDpi(dpiValue);
                return true;
            }

            var recordIndex = DashboardCharts.MiniRingRecordIndex(_dashboardRecords, slot, _historyWindowOffset);
            if (recordIndex < 0) return false;
            _historyFocus = slot + _historyWindowOffset;
            RefreshHistoryChart();
            _game.OpenAnalysisRecord(recordIndex);
            return true;
        }

        public void AnalysisClick(Vector2 screenPoint)
        {
            if (Time.unscaledTime < _analysisClickReadyAt) return;
            if (TryClickNewAnalysis(screenPoint)) return;
            if (TryClickMiniRing(_miniHistoryChart, screenPoint, false)) return;
            if (TryClickMiniRing(_miniDpiChart, screenPoint, true)) return;
            if (_hoverSession == null || _analysisChartA == null ||
                !_analysisChartA.gameObject.activeInHierarchy) return;
            var chartRect = _analysisChartA.rectTransform;
            if (!RectTransformUtility.RectangleContainsScreenPoint(chartRect, screenPoint, null))
            {
                if (_analysisTooltip != null && _analysisTooltip.gameObject.activeSelf) _analysisTooltip.gameObject.SetActive(false);
                return;
            }

            var centreWorld = chartRect.TransformPoint(chartRect.rect.center);
            var centreScreen = RectTransformUtility.WorldToScreenPoint(null, centreWorld);
            var dx = screenPoint.x - centreScreen.x;
            var dy = screenPoint.y - centreScreen.y;
            var halfSize = chartRect.rect.width * chartRect.lossyScale.x * 0.5f;
            if (halfSize <= 1f) return;
            var radius = Mathf.Sqrt(dx * dx + dy * dy) / halfSize;
            if (radius <= 0.245f || radius >= 0.96f) return;
            var mathAngle = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg;
            mathAngle = NormalizeAngle(mathAngle);
            var petal = Mathf.RoundToInt(mathAngle / 45f) % 8;
            var delta = Mathf.Abs(Mathf.DeltaAngle(mathAngle, petal * 45f));
            if (delta > 22.5f) return;
            _selectedPetal = petal;
            RefreshPetalTexture();
            UpdatePetalSelectionLabel();
            RefreshDirectionProfile();
        }

        private bool TryClickNewAnalysis(Vector2 screenPoint)
        {
            if (_nRows[0] == null) return false;
            for (var r = 0; r < 3; r++)
            {
                if (!_nRowActive[r]) continue;
                if (_nDots[r] != null &&
                    RectTransformUtility.RectangleContainsScreenPoint(
                        _nDots[r].rectTransform, screenPoint, null))
                {
                    _game.OpenNewAnalysisDpi(_nRowDpi[r]);
                    return true;
                }

                for (var c = 0; c < 6; c++)
                {
                    if (_nScoreRings[r, c] == null ||
                        !_nScoreRings[r, c].gameObject.activeSelf) continue;
                    if (!RectTransformUtility.RectangleContainsScreenPoint(
                            _nScoreRings[r, c].rectTransform, screenPoint, null)) continue;
                    var path = _nScorePaths[r, c];
                    if (!string.IsNullOrEmpty(path))
                    {
                        _game.OpenNewAnalysisPath(path);
                        return true;
                    }
                }
            }
            return false;
        }

        private static int DefaultPetal(DpiCalibration.Session session)
        {
            if (session == null) return 0;
            var counts = new int[8];
            for (var i = 0; i < session.trials.Count; i++)
            {
                var trial = session.trials[i];
                if (trial.samples == null || trial.samples.Count < 2) continue;
                var angle = trial.moveAngleDegrees;
                var bin = Mathf.RoundToInt(angle / 45f) % 8;
                if (bin < 0) bin += 8;
                counts[bin]++;
            }

            var best = 0;
            for (var i = 1; i < 8; i++)
            {
                if (counts[i] > counts[best]) best = i;
            }

            return best;
        }

        private void RefreshPetalTexture()
        {
            if (_hoverSession == null || _analysisChartA == null) return;
            var multi = _multiSessions != null && _multiSessions.Count > 1;
            var ids = new System.Text.StringBuilder();
            if (multi)
                for (var i = 0; i < _multiSessions.Count; i++)
                    ids.Append(_multiSessions[i].sessionId).Append(';');
            var key = "petal:" + _hoverSession.sessionId +
                      "|" + (_compareSession != null ? _compareSession.sessionId : "") +
                      "|" + ids + "|" + _selectedPetal;
            if (_multiSessions == null && _compareSession != null)
                _multiSessions = new List<DpiCalibration.Session>
                {
                    _hoverSession, _compareSession
                };
            var many = _multiSessions != null && _multiSessions.Count > 1;
            _analysisTextureA = _chartCache.GetOrCreate(key,
                () => many
                    ? PetalChart.RenderMany(_multiSessions, _selectedPetal)
                    : PetalChart.Render(_hoverSession, _selectedPetal));
            _analysisChartA.texture = _analysisTextureA;
        }

        private void UpdatePetalSelectionLabel()
        {
            var directionName = PetalChart.DirectionNames[_selectedPetal];
            if (_petalSelectionLabel != null)
            {
                _petalSelectionLabel.text = "当前方向: " + directionName;
                _petalSelectionLabel.color = AnalysisTheme.Gold;
            }
            if (_trajectoryLabel != null)
                _trajectoryLabel.text = "当前方向: " + directionName;
            if (_analysisProfileLabel != null)
                _analysisProfileLabel.text = "当前方向: " + directionName;
            if (_reactionSub != null && _reactionPointsA == null)
                _reactionSub.text = "当前方向: " + directionName;
        }

        private void RefreshDirectionProfile()
        {
            if (_hoverSession == null || _analysisProfileChart == null ||
                !_analysisProfileChart.gameObject.activeInHierarchy) return;
            var key = (_hoverSession != null ? _hoverSession.sessionId : "") +
                      "|" + _selectedPetal +
                      "|" + (_compareSession != null ? _compareSession.sessionId : "");
            if (key == _lastProfileKey && _analysisProfileTexture != null) return;
            _lastProfileKey = key;
            _analysisProfileTexture = _chartCache.GetOrCreate(
                "profile:" + key,
                () => DirectionProfile.Render(_hoverSession, _selectedPetal, 1120, 232));
            _analysisProfileChart.texture = _analysisProfileTexture;
            _analysisProfileLabel.text = "当前方向: " +
                PetalChart.DirectionNames[_selectedPetal];
            if (_profileSummaryText != null)
                _profileSummaryText.text = _analysisAgent.DirectionComment(BuildAnalysisContext());
            RefreshTrajectoryChart();
            RefreshReactionChart();
        }

        private bool TryShowMiniRingTooltip(Vector2 screenPoint)
        {
            if (TryMiniHit(_miniHistoryChart, screenPoint, false)) return true;
            if (TryMiniHit(_miniDpiChart, screenPoint, true)) return true;
            return false;
        }

        private bool TryMiniHit(RawImage chart, Vector2 screenPoint, bool dpi)
        {
            if (chart == null || !chart.gameObject.activeInHierarchy) return false;
            var rect = chart.rectTransform;
            if (!RectTransformUtility.RectangleContainsScreenPoint(rect, screenPoint, null))
                return false;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    rect, screenPoint, null, out var local)) return false;
            var nx = Mathf.Clamp01((local.x - rect.rect.xMin) /
                                   Mathf.Max(1f, rect.rect.width));
            var slot = Mathf.Clamp(Mathf.RoundToInt(nx * 10f - 0.5f), 0, 9);
            var text = DashboardCharts.MiniRingInfo(_dashboardRecords, dpi, slot, dpi ? _dpiWindowOffset : _historyWindowOffset);
            if (string.IsNullOrEmpty(text)) return false;
            ShowTooltipText(text, screenPoint);
            return true;
        }

        private bool TryShowProfileTooltip(Vector2 screenPoint)
        {
            if (_analysisProfileChart == null ||
                !_analysisProfileChart.gameObject.activeInHierarchy) return false;
            var rect = _analysisProfileChart.rectTransform;
            if (!RectTransformUtility.RectangleContainsScreenPoint(rect, screenPoint, null))
                return false;
            var position = "—";
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    rect, screenPoint, null, out var local))
            {
                var nx = Mathf.Clamp01((local.x - rect.rect.xMin) /
                                       Mathf.Max(1f, rect.rect.width));
                position = (nx * 100f).ToString("0") + "%";
            }

            var summary = DirectionProfile.Advice(_hoverSession, _selectedPetal);
            ShowTooltipText(
                "方向 " + PetalChart.DirectionNames[_selectedPetal] + " · 瞄准进度 " + position +
                "\n" + summary,
                screenPoint);
            return true;
        }

        private bool TryShowReactionTooltip(Vector2 screenPoint)
        {
            if (_reactionChart == null ||
                !_reactionChart.gameObject.activeInHierarchy) return false;
            var chart = _reactionChart;
            var points = _reactionPointsA;
            var chartWidth = 1200f;
            if (_reactionPointsB != null && _reactionChart2 != null &&
                _reactionChart2.gameObject.activeInHierarchy)
            {
                if (RectTransformUtility.RectangleContainsScreenPoint(
                        _reactionChart2.rectTransform, screenPoint, null))
                {
                    chart = _reactionChart2;
                    points = _reactionPointsB;
                    chartWidth = 600f;
                }
                else if (RectTransformUtility.RectangleContainsScreenPoint(
                             _reactionChart.rectTransform, screenPoint, null))
                {
                    chartWidth = 600f;
                }
                else
                {
                    return false;
                }
            }
            else if (!RectTransformUtility.RectangleContainsScreenPoint(
                         chart.rectTransform, screenPoint, null))
            {
                return false;
            }

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    chart.rectTransform, screenPoint, null, out var local)) return false;
            var nx = Mathf.Clamp01((local.x - chart.rectTransform.rect.xMin) /
                                   Mathf.Max(1f, chart.rectTransform.rect.width));
            var text = DashboardCharts.ReactionHitTest(points, nx, chartWidth);
            if (string.IsNullOrEmpty(text)) return false;
            ShowTooltipText("反应速度分布\n" + text, screenPoint);
            return true;
        }

        private bool TryShowSankeyTooltip(Vector2 screenPoint)
        {
            if (_hoverSession == null || _sankeyChart == null ||
                !_sankeyChart.gameObject.activeInHierarchy) return false;
            var rect = _sankeyChart.rectTransform;
            if (!RectTransformUtility.RectangleContainsScreenPoint(rect, screenPoint, null))
                return false;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    rect, screenPoint, null, out var local))
                return false;
            var nx = Mathf.Clamp01(local.x / Mathf.Max(1f, rect.rect.width));
            var ny = Mathf.Clamp01(-local.y / Mathf.Max(1f, rect.rect.height));
            var text = _multiSessions != null && _multiSessions.Count > 1
                ? DashboardCharts.SankeyMultiHitTest(_multiSessions, nx, ny)
                : DashboardCharts.SankeyHitTest(_hoverSession, nx, ny);
            if (string.IsNullOrEmpty(text))
            {
                if (_analysisTooltip != null &&
                    _analysisTooltip.gameObject.activeSelf) _analysisTooltip.gameObject.SetActive(false);
                return false;
            }

            ShowTooltipText(text, screenPoint);
            return true;
        }

        private static float EstimateTooltipWidth(string text)
        {
            var max = 0;
            var parts = text.Split('\n');
            for (var i = 0; i < parts.Length; i++) max = Mathf.Max(max, parts[i].Length);
            return Mathf.Clamp(44f + max * 11f, 220f, 400f);
        }

        private static float EstimateTooltipHeight(string text, float width)
        {
            var lines = 0;
            var charsPerLine = Mathf.Max(10, Mathf.FloorToInt((width - 20f) / 11f));
            var parts = text.Split('\n');
            for (var i = 0; i < parts.Length; i++)
            {
                var count = Mathf.Max(1, Mathf.CeilToInt(parts[i].Length / (float)charsPerLine));
                lines += count;
            }

            lines = Mathf.Clamp(lines, 1, 8);
            return Mathf.Clamp(26f + lines * 16f, 44f, 132f);
        }

        private void ShowTooltipText(string text, Vector2 screenPoint)
        {
            if (_analysisTooltip == null) return;
            _analysisTooltip.text = text;
            _analysisTooltip.gameObject.SetActive(true);
            var canvas = _analysisTooltip.canvas;
            var scale = canvas != null ? canvas.scaleFactor : 1f;
            var visualWidth = EstimateTooltipWidth(text);
            var visualHeight = EstimateTooltipHeight(text, visualWidth);
            var width = visualWidth * scale;
            var height = visualHeight * scale;
            var x = Mathf.Clamp(screenPoint.x + 14f, 8f, Screen.width - width - 8f);
            var y = Mathf.Clamp(screenPoint.y - 14f, height + 8f, Screen.height - 8f);
            if (_analysisTooltipBg != null)
            {
                _analysisTooltipBg.gameObject.SetActive(true);
                _analysisTooltipBg.transform.SetAsLastSibling();
                _analysisTooltipBg.rectTransform.sizeDelta = new Vector2(visualWidth, visualHeight);
                _analysisTooltipBg.rectTransform.position = new Vector3(x, y, 0f);
            }

            _analysisTooltip.transform.SetAsLastSibling();
            _analysisTooltip.rectTransform.sizeDelta = new Vector2(
                Mathf.Max(120f, visualWidth - 16f) * 4f,
                Mathf.Max(24f, visualHeight - 10f) * 4f);
            _analysisTooltip.rectTransform.position = new Vector3(
                x + 10f * scale, y - 7f * scale, 0f);
        }

        public void UpdateAnalysisHover(Vector2 screenPoint)
        {
            HideAnalysisTooltip();
            if (TryShowMiniRingTooltip(screenPoint)) return;
            if (TryShowSankeyTooltip(screenPoint)) return;
            if (TryShowProfileTooltip(screenPoint)) return;
            if (TryShowReactionTooltip(screenPoint)) return;
            if (!TryGetPetalHover(screenPoint, out var text)) return;
            ShowAnalysisTooltip(text, screenPoint);
        }

        private void HideAnalysisTooltip()
        {
            if (_analysisTooltipBg != null) _analysisTooltipBg.gameObject.SetActive(false);
            if (_analysisTooltip != null && _analysisTooltip.gameObject.activeSelf)
                _analysisTooltip.gameObject.SetActive(false);
        }

        private bool TryGetPetalHover(Vector2 screenPoint, out string text)
        {
            text = string.Empty;
            if (_analysisTooltip == null || _hoverSession == null ||
                _analysisChartA == null || !_analysisChartA.gameObject.activeInHierarchy)
                return false;

            var chartRect = _analysisChartA.rectTransform;
            if (!RectTransformUtility.RectangleContainsScreenPoint(chartRect, screenPoint, null))
                return false;

            var centreWorld = chartRect.TransformPoint(chartRect.rect.center);
            var centreScreen = RectTransformUtility.WorldToScreenPoint(null, centreWorld);
            var dx = screenPoint.x - centreScreen.x;
            var dy = screenPoint.y - centreScreen.y;
            var halfSize = chartRect.rect.width * chartRect.lossyScale.x * 0.5f;
            if (halfSize <= 1f) return false;

            var radius = Mathf.Sqrt(dx * dx + dy * dy) / halfSize;
            var mathAngle = NormalizeAngle(Mathf.Atan2(dy, dx) * Mathf.Rad2Deg);
            var petal = Mathf.RoundToInt(mathAngle / 45f) % 8;
            var delta = Mathf.Abs(Mathf.DeltaAngle(mathAngle, petal * 45f));
            if (_multiSessions != null && _multiSessions.Count > 1)
            {
                text = PetalMultiHoverText(radius, mathAngle, petal);
                if (string.IsNullOrEmpty(text)) text = PetalMultiSummary(petal);
            }
            else
            {
                text = PetalHoverText(radius, mathAngle, petal, delta);
            }
            return !string.IsNullOrEmpty(text);
        }

        private string PetalHoverText(float radius, float mathAngle, int petal, float delta)
        {
            if (radius <= 0.25f) return "命中区";
            if (radius >= 0.80f && radius <= 0.85f) return ShotHoverText(petal, delta);

            if (radius <= 0.245f || delta > 19.5f) return string.Empty;

            var name = PetalChart.DirectionNames[petal];
            var screenAngle = NormalizeAngle(mathAngle);
            var screenCentre = NormalizeAngle(petal * 45f);
            var screenDelta = Mathf.DeltaAngle(screenAngle, screenCentre);
            var barWidth = 39f * 0.68f / 3.55f;
            var step = barWidth + 1.2f;
            var inner = 250f / 1024f;
            var outer = 806f / 1024f;
            var maxCount = Mathf.Max(1, _hoverMaxCount);
            var barNames = new[] { "未捕捉次数", "微调次数", "落空次数" };
            for (var b = 0; b < 3; b++)
            {
                var offset = (b - 1) * step;
                if (Mathf.Abs(screenDelta - offset) > barWidth * 0.42f + 1f) continue;
                var count = _hoverCounts[petal * 3 + b];
                var length = Mathf.Lerp(inner, outer, Mathf.Clamp01(count / (float)maxCount));
                if (radius < inner - 0.005f || radius > length + 0.012f) continue;
                return "方向 " + name + " · " + barNames[b] + " " + count;
            }

            return string.Empty;
        }

        private string PetalMultiHoverText(float radius, float mathAngle, int petal)
        {
            var name = PetalChart.DirectionNames[petal];
            if (_hoverMultiCounts == null) RebuildMultiHoverCache();
            if (_hoverMultiCounts == null) return string.Empty;
            var count = _hoverMultiCounts.Length;

            if (radius >= 0.80f && radius <= 0.96f)
            {
                var shotIndex = Mathf.Clamp(
                    Mathf.RoundToInt((radius - 0.845f) / 0.025f), 0, count - 1);
                return "方向 " + name + " · 数据" + (shotIndex + 1) +
                       " 射击次数 " + _hoverMultiShots[shotIndex][petal];
            }

            if (radius <= 0.245f || radius >= 0.79f) return string.Empty;

            var barWidth = 39f * 0.68f / 3.55f;
            var step = barWidth + 1.2f;
            var screenAngle = NormalizeAngle(mathAngle);
            var screenCentre = NormalizeAngle(petal * 45f);
            var screenDelta = Mathf.DeltaAngle(screenAngle, screenCentre);
            var metric = -1;
            var best = float.MaxValue;
            for (var b = 0; b < 3; b++)
            {
                var distance = Mathf.Abs(screenDelta - (b - 1) * step);
                if (distance >= best || distance > barWidth * 0.62f) continue;
                best = distance;
                metric = b;
            }
            if (metric < 0) return string.Empty;

            var totalBar = 0;
            for (var s = 0; s < count; s++)
                totalBar += _hoverMultiCounts[s][petal * 3 + metric];
            if (totalBar <= 0) return string.Empty;

            var inner = 250f / 1024f;
            var outer = 806f / 1024f;
            var length = Mathf.Lerp(inner, outer,
                Mathf.Clamp01(totalBar / (float)_hoverMultiMaxTotal));
            if (radius > length + 0.012f) return string.Empty;

            var radial = Mathf.Clamp01((radius - inner) /
                Mathf.Max(0.0001f, length - inner));
            var cursor = 0f;
            var selected = 0;
            for (var s = 0; s < count; s++)
            {
                cursor += _hoverMultiCounts[s][petal * 3 + metric] / (float)totalBar;
                if (radial <= cursor) { selected = s; break; }
            }

            var barNames = new[] { "未捕捉次数", "微调次数", "落空次数" };
            return "方向 " + name + " · 数据" + (selected + 1) + " · " +
                   barNames[metric] + " " +
                   _hoverMultiCounts[selected][petal * 3 + metric] + " 次";
        }

        private string PetalMultiSummary(int petal)
        {
            var name = PetalChart.DirectionNames[petal];
            var lines = new List<string> { "方向 " + name + " · 对比数据" };
            for (var s = 0; s < _multiSessions.Count; s++)
            {
                var session = _multiSessions[s];
                var hits = 0;
                var misses = 0;
                for (var i = 0; i < session.trials.Count; i++)
                {
                    var bin = Mathf.RoundToInt(session.trials[i].moveAngleDegrees / 45f) % 8;
                    if (bin < 0) bin += 8;
                    if (bin != petal) continue;
                    if (session.trials[i].hit) hits++;
                    else misses++;
                }
                lines.Add("数据" + (s + 1) + "  命中 " + hits + " · 落空 " + misses);
            }
            return string.Join("\n", lines);
        }

        private string ShotHoverText(int petal, float delta)
        {
            if (_hoverShots == null) return string.Empty;
            var maxShots = 1;
            for (var i = 0; i < _hoverShots.Length; i++)
                maxShots = Mathf.Max(maxShots, _hoverShots[i]);
            var halfSpan = 39f * 0.42f * (_hoverShots[petal] / (float)maxShots);
            if (_hoverShots[petal] <= 0 || delta > halfSpan) return string.Empty;
            return "方向 " + PetalChart.DirectionNames[petal] +
                   " 射击次数 " + _hoverShots[petal];
        }

        private void ShowAnalysisTooltip(string text, Vector2 screenPoint)
        {
            _analysisTooltip.text = text;
            _analysisTooltip.gameObject.SetActive(true);
            var parent = _analysisTooltip.rectTransform.parent as RectTransform;
            if (parent == null) return;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    parent, screenPoint, null, out var pagePoint)) return;

            var pageWidth = parent.rect.width;
            var pageHeight = parent.rect.height;
            var x = Mathf.Clamp(pagePoint.x + pageWidth * 0.5f + 16f, 8f, pageWidth - 330f);
            var y = pagePoint.y - pageHeight * 0.5f - 26f;
            _analysisTooltip.rectTransform.anchoredPosition = new Vector2(x, y);
        }

        private static float NormalizeAngle(float angle)
        {
            while (angle < 0f) angle += 360f;
            while (angle >= 360f) angle -= 360f;
            return angle;
        }

        public void SetAnalysisComparison(DpiCalibration.Session compare)
        {
            _compareSession = compare;
        }

        public void SetAnalysisScope(string text)
        {
            if (_analysisSummary != null) _analysisSummary.text = text;
        }

        public void SetAnalysisHistory(
            List<AnalysisHistoryRecord> records, int selected, List<ReactionPoint> reaction)
        {
            var newRecords = !ReferenceEquals(records, _dashboardRecords);
            var newReaction = !ReferenceEquals(reaction, _dashboardReaction);
            _dashboardRecords = records;
            _dashboardReaction = reaction;
            if (newRecords)
            {
                _builtHistoryOffset = int.MinValue;
                _builtDpiOffset = int.MinValue;
            }
            RefreshHistoryChart();
            if (newReaction) RefreshReactionChart();
            RefreshTrajectoryChart();
            RefreshSankeyChart();
        }

        private void RefreshHistoryChart()
        {
            if (_miniHistoryChart == null) return;
            var records = _dashboardRecords ?? new List<AnalysisHistoryRecord>();
            var state = _block1Metrics.Build(records, _historyFocus, _dpiFocus);
            _historyFocus = state.historyFocus;
            _historyWindowOffset = state.historyStart;
            _dpiFocus = state.dpiFocus;
            _dpiWindowOffset = state.dpiStart;

            if (_historySlider != null)
            {
                _historySlider.maxValue = state.historyMaxFocus;
                _historySlider.SetValueWithoutNotify(_historyFocus);
                _historySlider.interactable = state.historyMaxFocus > 0;
            }

            if (_dpiSlider != null)
            {
                _dpiSlider.maxValue = state.dpiMaxFocus;
                _dpiSlider.SetValueWithoutNotify(_dpiFocus);
                _dpiSlider.interactable = state.dpiMaxFocus > 0;
            }

            if (_miniHistoryTexture == null || _builtHistoryOffset != _historyWindowOffset)
            {
                ReplaceAnalysisTexture(ref _miniHistoryTexture,
                    DashboardCharts.MiniRingRow(records, false, 1840, 92,
                        _historyWindowOffset, -1));
                _miniHistoryChart.texture = _miniHistoryTexture;
                _builtHistoryOffset = _historyWindowOffset;
            }

            if (_miniDpiTexture == null || _builtDpiOffset != _dpiWindowOffset)
            {
                ReplaceAnalysisTexture(ref _miniDpiTexture,
                    DashboardCharts.MiniRingRow(records, true, 1840, 92,
                        _dpiWindowOffset, -1));
                _miniDpiChart.texture = _miniDpiTexture;
                _builtDpiOffset = _dpiWindowOffset;
            }

            UpdateSelectionRings(_historyCompareRings, _comparison.History,
                _historyWindowOffset, 360f, 38f, 860f, 48f);
            var historyDpis = DashboardCharts.MiniRingDpis(records, false, _historyWindowOffset);
            var dpiDpis = DashboardCharts.MiniRingDpis(records, true, _dpiWindowOffset);
            var dpiSlots = new List<int>();
            for (var i = 0; i < 10; i++)
            {
                if (dpiDpis[i] > 0 && _comparison.Contains(ComparisonRow.Dpi, dpiDpis[i]))
                    dpiSlots.Add(i);
            }
            UpdateSelectionRings(_dpiCompareRings, dpiSlots, 0,
                360f, 110f, 860f, 48f);
            for (var i = 0; i < 10; i++)
            {
                _historyRingLabels[i].text = historyDpis[i] > 0 ? historyDpis[i].ToString("000") : "";
                var historySelected = i + _historyWindowOffset < (_dashboardRecords != null ? _dashboardRecords.Count : 0) &&
                    _comparison.Contains(ComparisonRow.History, i + _historyWindowOffset);
                _historyRingLabels[i].color = historySelected || i == state.historyFocusSlot
                    ? AnalysisTheme.SelectionRed : AnalysisTheme.Text;
                _dpiRingLabels[i].text = dpiDpis[i] > 0 ? dpiDpis[i].ToString("000") : "";
                var dpiSelected = dpiDpis[i] > 0 &&
                    _comparison.Contains(ComparisonRow.Dpi, dpiDpis[i]);
                _dpiRingLabels[i].color = dpiSelected || i == state.dpiFocusSlot
                    ? AnalysisTheme.SelectionRed : AnalysisTheme.Text;
            }
            RefreshBlock1Bars(state);
        }

        private void RefreshBlock1Bars(Block1Snapshot state)
        {
            if (_historyHighLabel != null)
                _historyHighLabel.text = "暴击 " + state.highScore;
            if (_historyLowLabel != null)
                _historyLowLabel.text = "落点 " + state.lowScore;
            SetMiniBar(_historyHighFill, state.highScore / (float)state.maxScore,
                AnalysisTheme.Blue);
            SetMiniBar(_historyLowFill, state.lowScore / (float)state.maxScore,
                AnalysisTheme.Gold);

            if (_currentDpiLabel != null)
                _currentDpiLabel.text = "DPI " + EstimateDpi(_game.Sensitivity);
            if (_dpiHighLabel != null)
                _dpiHighLabel.text = "装备 DPI " +
                    (state.highScoreDpi > 0 ? state.highScoreDpi.ToString() : "—");
            if (_dpiLowLabel != null)
                _dpiLowLabel.text = "基线 DPI " +
                    (state.lowScoreDpi > 0 ? state.lowScoreDpi.ToString() : "—");
            SetMiniBar(_dpiHighFill, state.highScoreDpi / (float)state.maxDpi,
                DpiPalette.ForDpi(state.highScoreDpi));
            SetMiniBar(_dpiLowFill, state.lowScoreDpi / (float)state.maxDpi,
                DpiPalette.Light(state.lowScoreDpi));
        }

        private void RefreshReactionChart()
        {
            if (_reactionChart == null) return;
            _reactionPointsA = DirectionReactionPoints(_hoverSession, _selectedPetal);
            _reactionPointsB = _compareSession != null
                ? DirectionReactionPoints(_compareSession, _selectedPetal)
                : null;

            if (_reactionPointsB != null)
            {
                _reactionChart.rectTransform.anchoredPosition = new Vector2(10f, -34f);
                _reactionChart.rectTransform.sizeDelta = new Vector2(145f, 116f);
                _reactionChart2.rectTransform.anchoredPosition = new Vector2(160f, -34f);
                _reactionChart2.rectTransform.sizeDelta = new Vector2(145f, 116f);
                _reactionChart2.gameObject.SetActive(true);
                ReplaceAnalysisTexture(ref _reactionTexture,
                    DashboardCharts.ReactionViolin(_reactionPointsA, 700, 270));
                ReplaceAnalysisTexture(ref _reactionTexture2,
                    DashboardCharts.ReactionViolin(_reactionPointsB, 700, 270));
                _reactionChart.texture = _reactionTexture;
                _reactionChart2.texture = _reactionTexture2;
                if (_reactionSub != null) _reactionSub.text =
                    "当前方向: " + PetalChart.DirectionNames[_selectedPetal];
            }
            else
            {
                _reactionChart.rectTransform.anchoredPosition = new Vector2(10f, -34f);
                _reactionChart.rectTransform.sizeDelta = new Vector2(300f, 116f);
                if (_reactionChart2 != null) _reactionChart2.gameObject.SetActive(false);
                ReplaceAnalysisTexture(ref _reactionTexture,
                    DashboardCharts.ReactionViolin(_reactionPointsA, 700, 270));
                _reactionChart.texture = _reactionTexture;
                if (_reactionSub != null)
                    _reactionSub.text = "当前方向 · 反应时间";
            }

            if (_reactionSummaryText != null)
                _reactionSummaryText.text = _analysisAgent.ReactionComment(BuildAnalysisContext());
        }

        private static List<ReactionPoint> DirectionReactionPoints(
            DpiCalibration.Session session, int direction)
        {
            var points = new List<ReactionPoint>();
            if (session == null) return points;
            for (var i = 0; i < session.trials.Count; i++)
            {
                var trial = session.trials[i];
                if (trial.reactionMs <= 0f) continue;
                var bin = Mathf.RoundToInt(trial.moveAngleDegrees / 45f) % 8;
                if (bin < 0) bin += 8;
                if (bin != direction) continue;
                points.Add(new ReactionPoint { dpi = 1, reactionMs = trial.reactionMs });
            }

            return points;
        }

        private void RefreshTrajectoryChart()
        {
            if (_trajectoryChart == null) return;
            var key = (_hoverSession != null ? _hoverSession.sessionId : "") +
                      "|" + _selectedPetal;
            if (key == _lastTrajectoryKey && _trajectoryTexture != null) return;
            _lastTrajectoryKey = key;
            _trajectoryTexture = _chartCache.GetOrCreate(
                "trajectory:" + key,
                () => DashboardCharts.CartesianTrajectory(_hoverSession, _selectedPetal, 660, 480));
            _trajectoryChart.texture = _trajectoryTexture;
        }

        private void RefreshSankeyChart()
        {
            if (_sankeyChart == null) return;
            var baseKey = _hoverSession != null ? _hoverSession.sessionId : "";
            var multi = _multiSessions != null && _multiSessions.Count > 1;
            var multiKey = "";
            if (multi)
            {
                var ids = new System.Text.StringBuilder();
                for (var i = 0; i < _multiSessions.Count; i++)
                    ids.Append(_multiSessions[i].sessionId).Append(';');
                multiKey = "|" + ids;
            }
            var key = baseKey + multiKey;
            if (key == _lastSankeyKey && _sankeyTexture != null) return;
            _lastSankeyKey = key;
            _sankeyTexture = _chartCache.GetOrCreate(
                "sankey:" + key,
                () => multi
                    ? DashboardCharts.SankeyMulti(_multiSessions, 800, 480)
                    : DashboardCharts.Sankey(_hoverSession, 800, 480));
            _sankeyChart.texture = _sankeyTexture;
            if (_sankeyAiText != null)
            {
                var context = BuildAnalysisContext();
                _sankeyAiText.text = context.sessions != null && context.sessions.Count > 1
                    ? _analysisAgent.MultiComment(context)
                    : _analysisAgent.SankeyComment(context);
            }
        }

        public void ShowAnalysisEmpty()
        {
            ShowAnalysisShell("可视化分析", "当前用户还没有可分析的数据");
            _hoverSession = null;
            _hoverShots = null;
            if (_analysisTooltip != null && _analysisTooltip.gameObject.activeSelf) _analysisTooltip.gameObject.SetActive(false);
            _analysisHeader.gameObject.SetActive(true);
            _analysisSub.gameObject.SetActive(true);
            _analysisHeader.text = "PLAYER ANALYSIS";
            _analysisChartA.gameObject.SetActive(false);
            _analysisChartALabel.gameObject.SetActive(false);
            if (_analysisProfileChart != null)
            {
                _analysisProfileChart.gameObject.SetActive(false);
                _analysisProfileLabel.gameObject.SetActive(false);
                    if (_miniHistoryChart != null) _miniHistoryChart.gameObject.SetActive(false);
                if (_miniDpiChart != null) _miniDpiChart.gameObject.SetActive(false);
                if (_reactionChart != null) _reactionChart.gameObject.SetActive(false);
                if (_trajectoryChart != null) _trajectoryChart.gameObject.SetActive(false);
                    if (_sankeyChart != null) _sankeyChart.gameObject.SetActive(false);
            }
            _analysisChartB.gameObject.SetActive(false);
            _analysisChartBLabel.gameObject.SetActive(false);
            for (var i = 0; i < _discLabels.Length; i++) _discLabels[i].gameObject.SetActive(false);
            if (_analysisSummary != null) _analysisSummary.text = "";
            if (_profileSummaryText != null) _profileSummaryText.text = "暂无方向样本";
            if (_reactionSummaryText != null) _reactionSummaryText.text = "暂无反应时间样本";
            _analysisStats.text = "完成一次训练或 DPI 校准后，这里会显示能力画像。";
            _analysisFindings.text = "没有数据时无法生成花瓣图、轨迹图和问题诊断。";
        }

        private void ShowAnalysisShell(string title, string sub)
        {
            if (_analysisTooltip != null && _analysisTooltip.gameObject.activeSelf) _analysisTooltip.gameObject.SetActive(false);
            _menuRoot.SetActive(false);
            _hudRoot.SetActive(false);
            _pauseRoot.SetActive(false);
            _resultRoot.SetActive(false);
            _userRoot.SetActive(false);
            _analysisRoot.SetActive(false);
            _calibSetupRoot.SetActive(false);
            _calibRoot.SetActive(false);
            _calibResultRoot.SetActive(false);
            _analysisRoot.SetActive(true);
            _countdownRoot.SetActive(false);
            _hitMarkerRoot.SetActive(false);
            _floatingRoot.SetActive(false);
            _toastRoot.SetActive(false);
            _goFlash.color = new Color(1f, 1f, 1f, 0f);
            _analysisTitle.text = title;
            _analysisSub.text = sub;
        }

        private static void ReplaceAnalysisTexture(ref Texture2D slot, Texture2D next)
        {
            if (slot != null)
            {
                Object.Destroy(slot);
            }

            slot = next;
        }

        private static string SessionStats(AimTelemetry.Session session)
        {
            if (session == null) return "—";
            var hits = 0;
            var near = 0;
            var reverse = 0;
            var reverseRatio = 0f;
            var baseline = 0f;
            var baselineCount = 0;
            for (var i = 0; i < session.shots.Count; i++)
            {
                if (session.shots[i].hit) hits++;
                if (session.shots[i].missInsideOuterCapture) near++;
            }

            for (var i = 0; i < session.corridors.Count; i++)
            {
                reverse += session.corridors[i].reverseEpisodeCount;
                reverseRatio += session.corridors[i].reverseRatio;
            }

            for (var i = 0; i < session.mouseSamples.Count; i++)
            {
                var sample = session.mouseSamples[i];
                if (sample.validAim && sample.baselineOffset != 0f)
                {
                    baseline += Mathf.Abs(sample.baselineOffset);
                    baselineCount++;
                }
            }

            var accuracy = session.shots.Count > 0 ? (float)hits / session.shots.Count : 0f;
            return "命中率  " + (accuracy * 100f).ToString("0.0") + "%  (" + hits + "/" +
                   session.shots.Count + ")\n" +
                   "3R 近失  " + near + "\n" +
                   "A→B 走廊  " + session.corridors.Count + " 段\n" +
                   "反向微调  " + reverse + " 段  ·  平均占比 " +
                   (session.corridors.Count > 0 ? (reverseRatio / session.corridors.Count * 100f).ToString("0.0") : "0.0") + "%\n" +
                   "平均 |基线偏移|  " + (baselineCount > 0 ? (baseline / baselineCount).ToString("0.000") : "0.000") + " m";
        }

        private static string SessionFindings(AimTelemetry.Session session)
        {
            if (session == null || session.shots.Count == 0) return "没有射击数据。";
            var hits = 0;
            var near = 0;
            var over = 0;
            var shortCount = 0;
            foreach (var shot in session.shots)
            {
                if (shot.hit) hits++;
                if (shot.missInsideOuterCapture) near++;
                if (shot.shortLong == "over") over++;
                else if (shot.shortLong == "short") shortCount++;
            }

            var accuracy = (float)hits / session.shots.Count;
            var reverse = 0;
            for (var i = 0; i < session.corridors.Count; i++) reverse += session.corridors[i].reverseEpisodeCount;
            var sb = new StringBuilder();
            sb.AppendLine("主要问题");
            if (session.shots.Count < 20) sb.AppendLine("· 样本量偏少（" + session.shots.Count + " 发），先积累数据。");
            if (accuracy < 0.55f) sb.AppendLine("· 命中率 " + (accuracy * 100f).ToString("0.0") + "%，先降速保证命中。");
            else if (accuracy < 0.75f) sb.AppendLine("· 命中率 " + (accuracy * 100f).ToString("0.0") + "%，还有提升空间。");
            if (over >= 3 && over > shortCount * 1.5f) sb.AppendLine("· 过冲 " + over + " 发，建议降灵敏度或缩短甩枪。");
            else if (shortCount >= 3 && shortCount > over * 1.5f) sb.AppendLine("· 欠冲 " + shortCount + " 发，建议加灵敏度或加大甩枪。");
            if (reverse >= 2) sb.AppendLine("· 反向微调 " + reverse + " 段，减少二次修正。");
            if (accuracy >= 0.75f && over <= shortCount + 2) sb.AppendLine("· 精度与修正未发现明显短板。");
            sb.AppendLine();
            sb.AppendLine("建议");
            sb.AppendLine("· 一次只改一个变量：先稳落点，再提速。");
            sb.AppendLine("· 用 A→B 直线甩枪练路径，再练微调。");
            return sb.ToString();
        }

        private static string CalibrationStats(DpiCalibration calibration)
        {
            if (calibration == null || calibration.Data == null) return "—";
            var trials = calibration.Data.trials;
            if (trials.Count == 0) return "—";
            var hits = 0;
            var error = 0f;
            var adj = 0f;
            var oob = 0f;
            for (var i = 0; i < trials.Count; i++)
            {
                if (trials[i].hit) hits++;
                error += trials[i].errorR;
                adj += trials[i].adjCount;
                oob += trials[i].oobCount;
            }

            return "试次  " + trials.Count + "\n" +
                   "命中  " + hits + " / " + trials.Count + "  (" +
                   (hits * 100f / trials.Count).ToString("0.0") + "%)\n" +
                   "平均误差  " + (error / trials.Count).ToString("0.00") + " R\n" +
                   "平均微调  " + (adj / trials.Count).ToString("0.00") + " 次/靶\n" +
                   "平均未捕捉  " + (oob / trials.Count).ToString("0.00") + " 次/靶";
        }

        private static string CalibrationFindings(DpiCalibration calibration)
        {
            if (calibration == null || calibration.Data == null) return "没有能力数据。";
            var trials = calibration.Data.trials;
            if (trials.Count == 0) return "没有能力数据。";
            var hits = 0;
            var error = 0f;
            var adj = 0f;
            var oob = 0f;
            for (var i = 0; i < trials.Count; i++)
            {
                if (trials[i].hit) hits++;
                error += trials[i].errorR;
                adj += trials[i].adjCount;
                oob += trials[i].oobCount;
            }

            var hitRate = (float)hits / trials.Count;
            error /= trials.Count;
            adj /= trials.Count;
            oob /= trials.Count;
            var sb = new StringBuilder();
            sb.AppendLine("主要问题");
            if (trials.Count < 30) sb.AppendLine("· 样本量偏少，能力画像还不稳定。");
            if (hitRate < 0.6f) sb.AppendLine("· 命中率 " + (hitRate * 100f).ToString("0.0") + "%，先降速保证命中。");
            if (error > 1f) sb.AppendLine("· 平均落点误差 " + error.ToString("0.00") + "R，优先练落点控制。");
            if (adj > 1.5f) sb.AppendLine("· 平均微调 " + adj.ToString("0.00") + " 次/靶，减少二次修正。");
            if (oob > 1.5f) sb.AppendLine("· 平均未捕捉 " + oob.ToString("0.00") + " 次/靶，降低甩枪幅度。");
            if (hitRate >= 0.75f && error <= 1f && adj <= 1.5f && oob <= 1.5f)
                sb.AppendLine("· 当前能力画像未发现明显短板。");
            sb.AppendLine();
            sb.AppendLine("建议");
            sb.AppendLine("· 一次只改一个变量；先稳落点，再提速。");
            sb.AppendLine("· 用八方向花瓣图看方向短板，优先练红色落空集中的方向。");
            return sb.ToString();
        }

        public void ShowUserManager()
        {
            _menuRoot.SetActive(false);
            _hudRoot.SetActive(false);
            _pauseRoot.SetActive(false);
            _resultRoot.SetActive(false);
            _calibSetupRoot.SetActive(false);
            _calibRoot.SetActive(false);
            _calibResultRoot.SetActive(false);
            _analysisRoot.SetActive(false);
            _userRoot.SetActive(true);
            _countdownRoot.SetActive(false);
            _hitMarkerRoot.SetActive(false);
            _floatingRoot.SetActive(false);
            _toastRoot.SetActive(false);
            _goFlash.color = new Color(1f, 1f, 1f, 0f);
            _userInput.text = string.Empty;
            RefreshUserManager();
        }

        public void RefreshUserManager()
        {
            _userCurrent.text = "当前用户：" + _game.CurrentUserName;
            _userError.text = "每个用户拥有独立的记录、灵敏度、会话与校准数据。";
            for (var i = _userRowsRoot.childCount - 1; i >= 0; i--)
            {
                Destroy(_userRowsRoot.GetChild(i).gameObject);
            }

            var users = _game.UserProfiles;
            for (var i = 0; i < users.Count && i < 5; i++)
            {
                var user = users[i];
                var row = new GameObject("UserRow" + i, typeof(RectTransform));
                var rr = row.GetComponent<RectTransform>();
                rr.SetParent(_userRowsRoot, false);
                rr.anchorMin = TopLeft;
                rr.anchorMax = TopLeft;
                rr.pivot = TopLeft;
                rr.anchoredPosition = new Vector2(0f, -i * 54f);
                rr.sizeDelta = new Vector2(546f, 46f);
                var bg = row.AddComponent<Image>();
                bg.color = user.id == _game.CurrentUserId
                    ? new Color32(236, 246, 241, 255)
                    : Palette.White;
                bg.raycastTarget = false;
                AddOutline(bg, new Color32(217, 230, 223, 255), 1f);

                var nameText = TextAt(row.transform, "Name", user.name, 14, Palette.Ink,
                    TopLeft, new Vector2(14f, 12f), new Vector2(330f, 22f),
                    TextAnchor.UpperLeft);
                nameText.fontStyle = FontStyle.Bold;
                if (user.id == _game.CurrentUserId)
                {
                    TextAt(row.transform, "Current", "当前", 10, Palette.Gold,
                        TopLeft, new Vector2(420f, 14f), new Vector2(100f, 18f),
                        TextAnchor.UpperRight);
                }
                else
                {
                    var id = user.id;
                    ButtonAt(row.transform, "Switch", "切换", 400f, 7f, 120f, 32f,
                        false, 12, () => _game.SwitchUser(id));
                }
            }

            if (users.Count > 5)
            {
                TextAt(_userRowsRoot, "More", "仅显示前 5 个用户", 9, Palette.Dim,
                    TopLeft, new Vector2(0f, -5 * 54f), new Vector2(300f, 16f),
                    TextAnchor.UpperLeft);
            }
        }

        public void ShowCalibrationSetup()
        {
            _menuRoot.SetActive(false);
            _hudRoot.SetActive(false);
            _pauseRoot.SetActive(false);
            _resultRoot.SetActive(false);
            _calibRoot.SetActive(false);
            _calibResultRoot.SetActive(false);
            _userRoot.SetActive(false);
            _calibSetupRoot.SetActive(true);
            _countdownRoot.SetActive(false);
            _hitMarkerRoot.SetActive(false);
            _floatingRoot.SetActive(false);
            _toastRoot.SetActive(false);
            _goFlash.color = new Color(1f, 1f, 1f, 0f);
            RefreshCalibrationSetup();
        }

        public void RefreshCalibrationSetup()
        {
            _calibSetupValues[0].text = _game.CalibrationSensitivity.ToString("0.000");
            _calibSetupHint.text = "范围 0.100–2.000，步进 0.010。" +
                                   " 测试和结算都会使用这个灵敏度。";
        }

        public void ShowCalibration()
        {
            _menuRoot.SetActive(false);
            _hudRoot.SetActive(false);
            _pauseRoot.SetActive(false);
            _resultRoot.SetActive(false);
            _userRoot.SetActive(false);
            _analysisRoot.SetActive(false);
            _calibSetupRoot.SetActive(false);
            _calibResultRoot.SetActive(false);
            _calibRoot.SetActive(true);
            _countdownRoot.SetActive(false);
            _hitMarkerRoot.SetActive(false);
            _floatingRoot.SetActive(false);
            _toastRoot.SetActive(false);
            _goFlash.color = new Color(1f, 1f, 1f, 0f);
        }

        public void ShowCalibrationBlock(
            DpiCalibration.Block block,
            int blockIndex,
            int blockCount,
            int trial,
            int trials)
        {
            _calibBlock.text = "BLOCK " + (blockIndex + 1) + " / " + blockCount;
            _calibDpi.text = "SENS " + block.sensitivity.ToString("0.000") + "  ·  " + block.targetSize;
            _calibTrial.text = "TRIAL " + trial + " / " + trials;
            _calibHint.text = "移动到目标 · 左键射击 · ESC 退出校准    |    SENS " +
                              block.sensitivity.ToString("0.000") + " · " + block.targetSize;
        }

        public void UpdateCalibrationTrial(int trial, int trials)
        {
            _calibTrial.text = "TRIAL " + trial + " / " + trials;
        }

        public void ShowCalibrationResult(DpiCalibration calibration)
        {
            _menuRoot.SetActive(false);
            _hudRoot.SetActive(false);
            _pauseRoot.SetActive(false);
            _resultRoot.SetActive(false);
            _userRoot.SetActive(false);
            _analysisRoot.SetActive(false);
            _calibSetupRoot.SetActive(false);
            _calibRoot.SetActive(false);
            _calibResultRoot.SetActive(true);
            _countdownRoot.SetActive(false);
            _hitMarkerRoot.SetActive(false);
            _floatingRoot.SetActive(false);
            _toastRoot.SetActive(false);
            _goFlash.color = new Color(1f, 1f, 1f, 0f);

            var summaries = calibration.Data.summaries;
            for (var i = 0; i < 3; i++)
            {
                var has = i < summaries.Count;
                _calibRowDpi[i].text = has ? "当前" : "—";
                _calibRowHit[i].text = has ? (summaries[i].hitRate * 100f).ToString("0.0") + "%" : "—";
                _calibRowShot[i].text = has ? summaries[i].medianShotMs.ToString("0") + " ms" : "—";
                _calibRowError[i].text = has ? summaries[i].medianErrorR.ToString("0.00") + " R" : "—";
                _calibRowSat[i].text = has ? summaries[i].satScore.ToString("0.00") : "—";
                _calibRowSat[i].color = Palette.Ink;
            }

            var sensitivity = calibration.Data.blocks.Count > 0
                ? calibration.Data.blocks[0].sensitivity
                : 0f;
            _calibRecommend.text = "当前灵敏度 " + sensitivity.ToString("0.000");
            _calibSub.text = "自定义灵敏度 × 2 种靶径  ·  每块 " +
                             calibration.Data.trialsPerBlock + " 发  ·  不再比较三档 DPI";
            _calibNote.text = "灵敏度由玩家自己调整；测试数据只反映该设置下的表现。" +
                              "\n数据已保存到 AimData：dpi_calibration_" +
                              calibration.Data.sessionId + ".json";
        }

        public void RefreshSensitivity()
        {
            _pauseSens.text = _game.Sensitivity.ToString("0.000");
            _toastText.text = "鼠标灵敏度  " + _game.Sensitivity.ToString("0.000");
            if (_menuSens != null)
            {
                _menuSens.text = "FOV 103°   ·   SENS " + _game.Sensitivity.ToString("0.000");
            }
        }

        public void RefreshAudio()
        {
            if (_footer != null)
            {
                _footer.text = "移动鼠标 瞄准    ·    左键 射击    ·    [ ] 灵敏度    ·    ESC 暂停    ·    M " +
                               (_game.AudioMuted ? "恢复声音" : "静音");
            }

            if (_menuControls != null)
            {
                _menuControls.text = "鼠标  视角      左键  射击      空格  开始      ESC  退出      M  " +
                                     (_game.AudioMuted ? "恢复声音" : "静音") +
                                     "      F11  全屏";
            }

            if (_pauseHint != null)
            {
                _pauseHint.text = "空格 / ESC 继续    ·    [ ] 调灵敏度    ·    R 重开    ·    M " +
                                  (_game.AudioMuted ? "恢复声音" : "静音");
            }
        }

        public void ShowSensitivityToast()
        {
            _toastRoot.SetActive(true);
            _toastTime = 1.2f;
            _toastGroup.alpha = 1f;
        }

        public void ShowHit(int gain, bool fast)
        {
            _hitMarkerRoot.SetActive(true);
            _hitMarker.text = "×";
            _hitMarker.color = Palette.Ink;
            _hitTimer = 0.18f;

            _floatingRoot.SetActive(true);
            _floatingTime = 0.7f;
            _floatingGroup.alpha = 1f;
            _floatingScore.text = "+" + gain;
            _floatingScore.color = fast ? Palette.Gold : Palette.White;
        }

        public void ShowMiss()
        {
            _hitMarkerRoot.SetActive(true);
            _hitMarker.text = "×";
            _hitMarker.color = Palette.Orange;
            _hitTimer = 0.2f;
        }

        public void UpdateHud()
        {
            if (_game == null || _hudRoot == null || !_hudRoot.activeSelf)
            {
                return;
            }

            _slowHudTimer += Time.unscaledDeltaTime;
            var slowHud = _slowHudTimer >= 0.1f;
            if (slowHud)
            {
                _slowHudTimer = 0f;
                SetText(_timer, FormatTime(_game.TimeLeft));
                SetColor(_timer, _game.TimeLeft <= 10f ? Palette.Orange : Palette.Ink);
            }

            SetText(_score, _game.Score.ToString("D6"));
            SetText(_hits, "命中  " + _game.Hits + "  /  " + _game.Shots);

            var accuracy = _game.Accuracy;
            SetText(_accuracy, (accuracy * 100f).ToString("0.0") + "%");
            SetColor(_accuracy, _game.Shots == 0
                ? Palette.Dim
                : accuracy >= 0.8f
                    ? Palette.Ink
                    : accuracy >= 0.6f
                        ? Palette.Muted
                        : Palette.Orange);

            SetText(_targetCount, "目标  " + _game.TargetCountActive + " / " +
                                  SixTargetsGame.TargetCount);
            SetText(_bestHud, _game.BestScore.ToString("D6"));
            SetText(_combo, "×" + (1f + Mathf.Min(Mathf.Max(_game.Combo - 1, 0), 20) * 0.05f)
                .ToString("0.00"));

            if (slowHud)
            {
                var yaw = _game.ViewYawDegrees();
                var facing = Mathf.Abs(yaw) < 90f;
                var sign = yaw >= 0f ? "+" : "-";
                SetText(_heading, "LOOK " + sign + Mathf.Abs(Mathf.RoundToInt(yaw)).ToString("00") +
                                  "°  " + (facing ? "FRONT" : "BEHIND"));
                SetColor(_heading, facing ? Palette.Ink : Palette.Orange);
            }

            var crosshair = _game.CurrentState == SixTargetsGame.State.Playing;
            if (_crosshairRoot.activeSelf != crosshair) _crosshairRoot.SetActive(crosshair);
            var flash = _game.GoFlashAmount() * 0.16f;
            var flashColor = _goFlash.color;
            if (flash > 0.001f || flashColor.a > 0.001f)
            {
                flashColor.a = flash;
                _goFlash.color = flashColor;
            }
        }

        private static void SetText(Text text, string value)
        {
            if (text != null && text.text != value) text.text = value;
        }

        private static void SetColor(Text text, Color color)
        {
            if (text != null && text.color != color) text.color = color;
        }

        private void Update()
        {
            var dt = Time.unscaledDeltaTime;
            if (_analysisRoot != null && _analysisRoot.activeSelf && _nDecisionChart != null)
            {
                var over = RectTransformUtility.RectangleContainsScreenPoint(
                    _nDecisionChart.rectTransform, Input.mousePosition, null);
                if (_nDecisionHover != null)
                {
                    if (over)
                    {
                        Vector2 local;
                        RectTransformUtility.ScreenPointToLocalPointInRectangle(
                            _nDecisionChart.rectTransform, Input.mousePosition, null, out local);
                        var rect = _nDecisionChart.rectTransform.rect;
                        // RawImageAt uses TopLeft pivot: local x runs 0..w,
                        // local y runs -h..0. Convert to texture pixel space.
                        var tx = Mathf.Clamp01(local.x / Mathf.Max(1f, rect.width)) * 966f;
                        var ty = Mathf.Clamp01(-local.y / Mathf.Max(1f, rect.height)) * 642f;
                        var q = _nSelectedQuadrant >= 0 ? _nSelectedQuadrant : -1;
                        var nodes = DashboardCharts.DecisionNodes(
                            _nSession, q, 966, 642, _nDecisionZoom, _nDecisionPan.x, _nDecisionPan.y);
                        var best = 28f; var found = false;
                        for (var i = 0; i < nodes.Count; i++)
                        {
                            var d = Vector2.Distance(new Vector2(tx, ty), new Vector2(nodes[i].X, nodes[i].Y));
                            if (d < best)
                            {
                                best = d; found = true;
                                _nDecisionHover.text = nodes[i].Label + "：" + nodes[i].Info;
                            }
                        }
                        if (!found) _nDecisionHover.text = "A 起点 · B 实际选择 · C/D 等距候选";
                    }
                    else _nDecisionHover.text = "A 起点 · B 实际选择 · C/D 等距候选 · 悬停查看距离差/Δθ";
                }
            }

            if (_hitTimer > 0f)
            {
                _hitTimer -= dt;
                if (_hitTimer <= 0f)
                {
                    _hitMarkerRoot.SetActive(false);
                }
            }

            if (_floatingTime > 0f)
            {
                _floatingTime -= dt;
                var t = Mathf.Clamp01(_floatingTime / 0.7f);
                _floatingGroup.alpha = t;
                var rect = _floatingRoot.GetComponent<RectTransform>();
                rect.anchoredPosition = new Vector2(0f, 34f + (1f - t) * 44f);
                if (_floatingTime <= 0f)
                {
                    _floatingRoot.SetActive(false);
                }
            }

            if (_toastTime > 0f)
            {
                _toastTime -= dt;
                if (_toastTime <= 0f)
                {
                    _toastRoot.SetActive(false);
                }
            }

            if (_resultRoot.activeSelf && _resultFade < 1f)
            {
                _resultFade = Mathf.MoveTowards(_resultFade, 1f, dt * 4f);
                _resultGroup.alpha = _resultFade;
            }
        }

        private void RefreshMenu()
        {
            _menuBest.text = "BEST  " + _game.BestScore.ToString("D6");
            if (_menuSens != null)
            {
                _menuSens.text = "FOV 103°   ·   SENS " + _game.Sensitivity.ToString("0.000");
            }
            var cards = GetComponentsInChildren<Text>(true);
            foreach (var text in cards)
            {
                if (text.name == "CardValue0")
                {
                    text.text = _game.BestScore.ToString("N0");
                }
                else if (text.name == "CardValue1")
                {
                    text.text = _game.Games > 0
                        ? (_game.BestAccuracy * 100f).ToString("0.0") + "%"
                        : "—";
                }
                else if (text.name == "CardValue2")
                {
                    text.text = _game.Games > 0 ? "×" + _game.BestCombo : "—";
                }
            }

            _bestHud.text = _game.BestScore.ToString("D6");
            if (_menuUser != null)
            {
                _menuUser.text = "用户 · " + _game.CurrentUserName;
            }
        }

        private void RefreshPause()
        {
            var accuracy = _game.Accuracy;
            _pauseStats.text = "已进行 " + (SixTargetsGame.GameDuration - _game.TimeLeft)
                .ToString("00.0") + "s   ·   当前 " + _game.Score.ToString("N0") +
                " 分   ·   命中率 " + (accuracy * 100f).ToString("0.0") + "%";
            _pauseSens.text = _game.Sensitivity.ToString("0.000");
        }

        private void RefreshResult(bool newRecord)
        {
            _resultRank.text = _game.RankLabel();
            _resultRank.color = _game.RankColor();
            _resultRankTitle.text = _game.RankTitle();
            _resultRankTitle.color = _game.RankColor();
            _resultScore.text = _game.Score.ToString("N0");
            _resultBest.text = "个人最佳  " + _game.BestScore.ToString("N0");
            _resultAccuracy.text = (_game.Accuracy * 100f).ToString("0.0") + "%";
            _resultHits.text = _game.Hits + " / " + _game.Shots;
            _resultMisses.text = Mathf.Max(0, _game.Shots - _game.Hits).ToString();
            _resultCombo.text = "×" + _game.MaxCombo;
            _resultTotalHits.text = _game.Hits.ToString();
            _resultAvg.text = _game.Hits > 0
                ? ((SixTargetsGame.GameDuration - _game.TimeLeft) / _game.Hits).ToString("0.00") + "s"
                : "—";
            _resultBestScore.text = _game.BestScore.ToString("N0");
            _resultBestAccuracy.text = _game.Games > 0
                ? (_game.BestAccuracy * 100f).ToString("0.0") + "%"
                : "—";
            _resultBestCombo.text = _game.Games > 0 ? "×" + _game.BestCombo : "—";
            _resultGames.text = _game.Games.ToString();
            _resultDataInfo.text = string.IsNullOrEmpty(_game.TelemetryPath)
                ? "数据保存失败，请检查磁盘权限。"
                : "数据已保存  ·  " + _game.TelemetryShots + " 发  ·  " +
                  _game.TelemetrySamples + " 个鼠标采样  ·  " +
                  _game.TelemetryCorridors + " 段命中走廊";
            _newRecordBadge.SetActive(newRecord);
            _resultMessage.text = newRecord
                ? "刷新了个人最佳，这一轮状态不错。"
                : "稳住准星，减少空枪，下一轮会更准。";
            _resultMessage.color = newRecord ? new Color32(145, 103, 28, 255) : Palette.Muted;
        }

        private Text TextAt(
            Transform parent,
            string name,
            string content,
            int size,
            Color color,
            Vector2 anchor,
            Vector2 position,
            Vector2 box,
            TextAnchor alignment)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            const float textSupersample = 4f;
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = new Vector2(
                Mathf.Approximately(anchor.x, 1f) ? -position.x : position.x,
                Mathf.Approximately(anchor.y, 1f) ? -position.y : position.y);
            rect.sizeDelta = box * textSupersample;
            rect.localScale = Vector3.one / textSupersample;

            var text = go.AddComponent<Text>();
            text.font = ContainsChinese(content) ? _font : _latinFont;
            text.fontSize = Mathf.RoundToInt(size * textSupersample);
            text.fontStyle = FontStyle.Bold;
            text.text = content;
            text.color = color;
            text.alignment = alignment;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            text.supportRichText = false;
            return text;
        }

        private static Sprite _aaBorderSprite;
        private static Sprite _aaPrimaryButtonSprite;
        private static Sprite _aaSecondaryButtonSprite;

        private static Sprite GetAaBorderSprite()
        {
            if (_aaBorderSprite == null) _aaBorderSprite = BuildAaBox(0);
            return _aaBorderSprite;
        }

        private static Sprite GetAaButtonSprite(bool primary)
        {
            if (primary)
            {
                if (_aaPrimaryButtonSprite == null) _aaPrimaryButtonSprite = BuildAaBox(1);
                return _aaPrimaryButtonSprite;
            }

            if (_aaSecondaryButtonSprite == null) _aaSecondaryButtonSprite = BuildAaBox(2);
            return _aaSecondaryButtonSprite;
        }

        private static Sprite BuildAaBox(int mode)
        {
            const int size = 64;
            const int inset = 3;
            var pixels = new Color32[size * size];
            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var coverage = 0;
                    for (var sy = 0; sy < 4; sy++)
                    {
                        for (var sx = 0; sx < 4; sx++)
                        {
                            var px = x + (sx + 0.5f) / 4f;
                            var py = y + (sy + 0.5f) / 4f;
                            if (px < inset || px > size - inset ||
                                py < inset || py > size - inset) continue;
                            coverage++;
                        }
                    }

                    if (coverage == 0)
                    {
                        pixels[y * size + x] = new Color32(0, 0, 0, 0);
                        continue;
                    }

                    var alpha = (byte)(coverage * 255 / 16);
                    var inner = x >= inset + 4 && x <= size - inset - 5 &&
                                y >= inset + 4 && y <= size - inset - 5;
                    if (mode == 0 && inner)
                    {
                        pixels[y * size + x] = new Color32(0, 0, 0, 0);
                    }
                    else if (mode == 1)
                    {
                        pixels[y * size + x] = new Color32(0, 0, 0, alpha);
                    }
                    else if (mode == 2 && inner)
                    {
                        pixels[y * size + x] = new Color32(255, 255, 255, alpha);
                    }
                    else
                    {
                        pixels[y * size + x] = new Color32(0, 0, 0, alpha);
                    }
                }
            }

            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            var sprite = Sprite.Create(texture, new Rect(0f, 0f, size, size),
                new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect,
                new Vector4(8f, 8f, 8f, 8f));
            return sprite;
        }

        private static Sprite _clockIcon;
        private static Sprite _mouseIcon;
        private static Sprite _dotSprite;
        private static Sprite _ringSprite;
        private static Sprite _arrowSprite;

        private static Sprite GetFocusRingSprite()
        {
            const int size = 64;
            var pixels = new Color32[size * size];
            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var dx = x - 31.5f;
                    var dy = y - 31.5f;
                    var r = Mathf.Sqrt(dx * dx + dy * dy);
                    pixels[y * size + x] = r > 26f && r < 31f
                        ? AnalysisTheme.SelectionRed : new Color32(0, 0, 0, 0);
                }
            }
            return BuildIconSprite(pixels, size);
        }

        private static void CreateRowPanel(
            Transform parent, string name, float x, float y, float width, float height)
        {
            var panel = CreateImage(parent, name, new Color32(248, 248, 243, 255));
            panel.sprite = GetCardSprite();
            panel.type = Image.Type.Sliced;
            panel.raycastTarget = false;
            panel.rectTransform.anchorMin = TopLeft;
            panel.rectTransform.anchorMax = TopLeft;
            panel.rectTransform.pivot = TopLeft;
            panel.rectTransform.anchoredPosition = new Vector2(x, -y);
            panel.rectTransform.sizeDelta = new Vector2(width, height);
            // Border is baked into the card sprite.
        }

        private Sprite GetFilledDotSprite()
        {
            if (_nDotSprite != null) return _nDotSprite;
            const int size = 64;
            var pixels = new Color32[size * size];
            for (var y = 0; y < size; y++)
            for (var x = 0; x < size; x++)
            {
                var dx = x - 31.5f;
                var dy = y - 31.5f;
                pixels[y * size + x] = dx * dx + dy * dy < 27f * 27f
                    ? AnalysisTheme.DpiRed : new Color32(0, 0, 0, 0);
            }
            _nDotSprite = BuildIconSprite(pixels, size);
            return _nDotSprite;
        }

        private Sprite GetScoreRingSprite()
        {
            if (_nRingSprite != null) return _nRingSprite;
            const int size = 64;
            var pixels = new Color32[size * size];
            for (var y = 0; y < size; y++)
            for (var x = 0; x < size; x++)
            {
                var dx = x - 31.5f;
                var dy = y - 31.5f;
                var r = Mathf.Sqrt(dx * dx + dy * dy);
                pixels[y * size + x] = r > 27f && r < 31f
                    ? AnalysisTheme.Text : new Color32(0, 0, 0, 0);
            }
            _nRingSprite = BuildIconSprite(pixels, size);
            return _nRingSprite;
        }

        private Image CreateFocusOverlay(
            Transform parent, string name, float x, float y, float width, float height)
        {
            var image = CreateImage(parent, name, Color.white);
            image.sprite = GetFocusRingSprite();
            image.raycastTarget = false;
            image.rectTransform.anchorMin = TopLeft;
            image.rectTransform.anchorMax = TopLeft;
            image.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            image.rectTransform.sizeDelta = new Vector2(46f, 46f);
            image.gameObject.SetActive(false);
            return image;
        }

        private static void UpdateSelectionRings(
            Image[] rings, IReadOnlyList<int> values, int start,
            float chartX, float chartY, float chartWidth, float chartHeight)
        {
            for (var i = 0; i < rings.Length; i++)
            {
                if (rings[i] == null) continue;
                rings[i].gameObject.SetActive(false);
            }

            if (values == null) return;
            for (var i = 0; i < values.Count && i < rings.Length; i++)
            {
                var slot = values[i] - start;
                if (slot < 0 || slot >= 10) continue;
                var centerX = chartX + (slot + 0.5f) * chartWidth / 10f;
                var centerY = chartY + chartHeight * 0.5f;
                rings[i].rectTransform.anchoredPosition = new Vector2(centerX, -centerY);
                rings[i].gameObject.SetActive(true);
            }
        }

        private static void UpdateFocusOverlay(
            Image image, float chartX, float chartY, float chartWidth, float chartHeight, int slot)
        {
            if (image == null) return;
            if (slot < 0 || slot >= 10)
            {
                image.gameObject.SetActive(false);
                return;
            }

            var centerX = chartX + (slot + 0.5f) * chartWidth / 10f;
            var centerY = chartY + chartHeight * 0.5f;
            image.rectTransform.anchoredPosition = new Vector2(centerX, -centerY);
            image.gameObject.SetActive(true);
        }

        private static Texture2D CreateBlueprintTexture()
        {
            const int size = 64;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear
            };
            var paper = AnalysisTheme.Background;
            var fine = new Color32(232, 228, 218, 255);
            var bold = new Color32(219, 214, 202, 255);
            var pixels = new Color32[size * size];
            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var line = x % 8 == 0 || y % 8 == 0;
                    var major = x % 32 == 0 || y % 32 == 0;
                    pixels[y * size + x] = major ? bold : line ? fine : paper;
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            return texture;
        }

        private static Sprite LoadStreamingIcon(string fileName)
        {
            var path = Path.Combine(Application.streamingAssetsPath, "Icons", fileName);
            if (!File.Exists(path)) return null;
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            if (!texture.LoadImage(File.ReadAllBytes(path))) return null;
            var pixels = texture.GetPixels32();
            for (var i = 0; i < pixels.Length; i++)
            {
                if (pixels[i].a == 0) continue;
                pixels[i] = new Color32(14, 38, 62, pixels[i].a);
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            return Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f), 100f);
        }

        private static Sprite GetClockIconSprite()
        {
            if (_clockIcon != null) return _clockIcon;
            var loaded = LoadStreamingIcon("clock.png");
            if (loaded != null) return _clockIcon = loaded;
            const int size = 64;
            var pixels = new Color32[size * size];
            var center = (size - 1) * 0.5f;
            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var dx = x - center;
                    var dy = y - center;
                    var r = Mathf.Sqrt(dx * dx + dy * dy);
                    var onRing = r > 22f && r < 26f;
                    var onHand = (Mathf.Abs(dx) < 1.5f && dy > -2f && dy < 14f) ||
                                 (Mathf.Abs(dy) < 1.5f && dx > 0f && dx < 10f);
                    pixels[y * size + x] = onRing || onHand
                        ? new Color32(7, 20, 14, 255) : new Color32(0, 0, 0, 0);
                }
            }
            return _clockIcon = BuildIconSprite(pixels, size);
        }

        private static Sprite GetMouseIconSprite()
        {
            if (_mouseIcon != null) return _mouseIcon;
            var loaded = LoadStreamingIcon("mouse.png");
            if (loaded != null) return _mouseIcon = loaded;
            const int size = 64;
            var pixels = new Color32[size * size];
            for (var y = 8; y < 56; y++)
            {
                for (var x = 18; x < 46; x++)
                {
                    if (x < 21 || x > 42 || y < 11 || y > 52) continue;
                    var border = x < 24 || x > 39 || y < 14 || y > 49;
                    var wheel = Mathf.Abs(x - 32) < 2 && y > 21 && y < 31;
                    pixels[y * size + x] = border || wheel
                        ? new Color32(7, 20, 14, 255) : new Color32(0, 0, 0, 0);
                }
            }
            return _mouseIcon = BuildIconSprite(pixels, size);
        }

        private static Sprite BuildIconSprite(Color32[] pixels, int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            return Sprite.Create(texture, new Rect(0f, 0f, size, size),
                new Vector2(0.5f, 0.5f), 100f);
        }

        private static Sprite _arrowSpriteCache;

        private static Sprite GetArrowSprite()
        {
            if (_arrowSpriteCache != null) return _arrowSpriteCache;
            const int size = 16;
            var pixels = new Color32[size * size];
            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var inside = x >= 2 && x <= 13 && y >= 3 && y <= 12 &&
                                 (x - 2) * 2 >= Mathf.Abs(y - 7.5f) * 3f;
                    pixels[y * size + x] = inside
                        ? AnalysisTheme.Cyan : new Color32(32, 32, 32, 0);
                }
            }
            return _arrowSpriteCache = BuildIconSprite(pixels, size);
        }

        private static Sprite GetDotSprite()
        {
            if (_dotSprite != null) return _dotSprite;
            const int size = 16;
            var pixels = new Color32[size * size];
            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var dx = x - 7.5f;
                    var dy = y - 7.5f;
                    pixels[y * size + x] = dx * dx + dy * dy <= 30f
                        ? new Color32(255, 255, 255, 255) : new Color32(0, 0, 0, 0);
                }
            }
            return _dotSprite = BuildIconSprite(pixels, size);
        }

        private static Image MiniBarAt(
            Transform parent, string name, float x, float y, float width, float height)
        {
            var background = CreateImage(parent, name, new Color32(232, 230, 222, 255));
            var rect = background.rectTransform;
            rect.anchorMin = TopLeft;
            rect.anchorMax = TopLeft;
            rect.pivot = TopLeft;
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(width, height);
            var fill = CreateImage(background.transform, "Fill", AnalysisTheme.Blue);
            var fillRect = fill.rectTransform;
            fillRect.anchorMin = new Vector2(0f, 0.5f);
            fillRect.anchorMax = new Vector2(0f, 0.5f);
            fillRect.pivot = new Vector2(0f, 0.5f);
            fillRect.anchoredPosition = new Vector2(1f, 0f);
            fillRect.sizeDelta = new Vector2(1f, height - 2f);
            return fill;
        }

        private static void SetMiniBar(Image fill, float ratio, Color color)
        {
            if (fill == null) return;
            fill.color = color;
            var parent = fill.rectTransform.parent as RectTransform;
            if (parent == null) return;
            var width = Mathf.Max(2f, (parent.rect.width - 2f) * Mathf.Clamp01(ratio));
            fill.rectTransform.sizeDelta = new Vector2(width, parent.rect.height - 2f);
        }

        private static void AddSliderDrag(
            EventTrigger trigger, EventTriggerType type, Slider slider, RectTransform rect)
        {
            var entry = new EventTrigger.Entry { eventID = type };
            entry.callback.AddListener(data =>
            {
                var eventData = data as PointerEventData;
                if (eventData == null) return;
                if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                        rect, eventData.position, null, out var local)) return;
                var normalized = Mathf.Clamp01(
                    (local.x - rect.rect.xMin) / Mathf.Max(1f, rect.rect.width));
                slider.value = Mathf.Lerp(slider.minValue, slider.maxValue, normalized);
            });
            trigger.triggers.Add(entry);
        }

        private Slider DotSliderAt(
            Transform parent, string name, float x, float y, float width, float height,
            UnityEngine.Events.UnityAction<float> changed)
        {
            var root = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Slider));
            root.transform.SetParent(parent, false);
            var rect = root.GetComponent<RectTransform>();
            rect.anchorMin = TopLeft;
            rect.anchorMax = TopLeft;
            rect.pivot = TopLeft;
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(width, height);
            var hit = root.GetComponent<Image>();
            hit.color = new Color(1f, 1f, 1f, 0.02f);
            hit.raycastTarget = true;

            var borderColor = AnalysisTheme.TrackBorder;
            var top = CreateImage(root.transform, "TrackTop", borderColor);
            top.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            top.rectTransform.anchorMax = new Vector2(1f, 0.5f);
            top.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            top.rectTransform.offsetMin = new Vector2(2f, 6f);
            top.rectTransform.offsetMax = new Vector2(-2f, 7f);
            var bottom = CreateImage(root.transform, "TrackBottom", borderColor);
            bottom.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            bottom.rectTransform.anchorMax = new Vector2(1f, 0.5f);
            bottom.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            bottom.rectTransform.offsetMin = new Vector2(2f, -7f);
            bottom.rectTransform.offsetMax = new Vector2(-2f, -6f);
            var left = CreateImage(root.transform, "TrackLeft", borderColor);
            left.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            left.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            left.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            left.rectTransform.offsetMin = new Vector2(2f, -7f);
            left.rectTransform.offsetMax = new Vector2(3f, 7f);
            var right = CreateImage(root.transform, "TrackRight", borderColor);
            right.rectTransform.anchorMin = new Vector2(1f, 0.5f);
            right.rectTransform.anchorMax = new Vector2(1f, 0.5f);
            right.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            right.rectTransform.offsetMin = new Vector2(-3f, -7f);
            right.rectTransform.offsetMax = new Vector2(-2f, 7f);

            var progress = CreateImage(root.transform, "Progress", new Color32(204, 223, 236, 255));
            progress.sprite = GetCardSprite();
            progress.type = Image.Type.Sliced;
            progress.gameObject.SetActive(false);
            var progressRect = progress.rectTransform;
            progressRect.anchorMin = new Vector2(0f, 0.5f);
            progressRect.anchorMax = new Vector2(0f, 0.5f);
            progressRect.offsetMin = new Vector2(5f, -3f);
            progressRect.offsetMax = new Vector2(-5f, 3f);

            for (var i = 0; i < 25; i++)
            {
                var dot = CreateImage(root.transform, "Dot" + i,
                    i % 4 == 0 ? new Color32(46, 88, 116, 255)
                               : AnalysisTheme.Muted);
                dot.sprite = GetDotSprite();
                dot.rectTransform.anchorMin = new Vector2((i + 0.5f) / 25f, 0.5f);
                dot.rectTransform.anchorMax = new Vector2((i + 0.5f) / 25f, 0.5f);
                dot.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                dot.rectTransform.sizeDelta = new Vector2(
                    i % 4 == 0 ? 4f : 5f, i % 4 == 0 ? 4f : 5f);
            }

            var visual = CreateImage(root.transform, "HandleVisual", AnalysisTheme.Cyan);
            visual.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            visual.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            visual.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            visual.rectTransform.sizeDelta = new Vector2(12f, 12f);

            var slider = root.GetComponent<Slider>();
            slider.handleRect = null;
            slider.targetGraphic = hit;
            slider.fillRect = null;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 0f;
            slider.wholeNumbers = true;
            slider.transition = Selectable.Transition.None;
            slider.navigation = new Navigation { mode = Navigation.Mode.None };
            slider.onValueChanged.AddListener(changed);
            var trigger = root.AddComponent<EventTrigger>();
            AddSliderDrag(trigger, EventTriggerType.PointerDown, slider, rect);
            AddSliderDrag(trigger, EventTriggerType.Drag, slider, rect);

            var arrow = CreateImage(parent, "SliderArrow", Color.white);
            arrow.sprite = GetArrowSprite();
            arrow.rectTransform.anchorMin = TopLeft;
            arrow.rectTransform.anchorMax = TopLeft;
            arrow.rectTransform.pivot = TopLeft;
            arrow.rectTransform.anchoredPosition = new Vector2(x + width + 3f, -y - 1f);
            arrow.rectTransform.sizeDelta = new Vector2(13f, 13f);

            var follower = root.AddComponent<SliderSquareHandle>();
            follower.slider = slider;
            follower.handle = visual.rectTransform;
            follower.progress = progressRect;
            follower.handleSize = 12f;
            return slider;
        }

        private static Image CreateImage(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            Stretch(rect);
            var image = go.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static GameObject CreateRoot(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            Stretch(go.GetComponent<RectTransform>());
            return go;
        }

        private static Sprite _aaCardSprite;

        private static Sprite GetCardSprite()
        {
            if (_aaCardSprite != null) return _aaCardSprite;
            const int size = 64;
            const float radius = 10f;
            const float edge = 2f;
            var pixels = new Color32[size * size];
            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var inside = 0;
                    var border = 0;
                    for (var sy = 0; sy < 4; sy++)
                    {
                        for (var sx = 0; sx < 4; sx++)
                        {
                            var px = x + (sx + 0.5f) / 4f;
                            var py = y + (sy + 0.5f) / 4f;
                            if (!InsideRounded(px, py, edge, size - edge, size - edge, edge, radius))
                                continue;
                            inside++;
                            if (!InsideRounded(px, py, edge + 2f, size - edge - 2f,
                                    size - edge - 2f, edge + 2f, radius - 1f))
                                border++;
                        }
                    }

                    if (inside == 0)
                    {
                        pixels[y * size + x] = new Color32(0, 0, 0, 0);
                    }
                    else if (border == 0)
                    {
                        pixels[y * size + x] = new Color32(255, 255, 255, 255);
                    }
                    else
                    {
                        var a = (byte)(inside * 255 / 16);
                        pixels[y * size + x] = new Color32(218, 232, 224, a);
                    }
                }
            }

            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            tex.SetPixels32(pixels);
            tex.Apply(false, false);
            _aaCardSprite = Sprite.Create(tex, new Rect(0f, 0f, size, size),
                new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect,
                new Vector4(14f, 14f, 14f, 14f));
            return _aaCardSprite;
        }

        private static bool InsideRounded(
            float x, float y, float left, float right, float top, float bottom, float radius)
        {
            if (x < left || x > right || y > top || y < bottom) return false;
            var cx = Mathf.Clamp(x, left + radius, right - radius);
            var cy = Mathf.Clamp(y, bottom + radius, top - radius);
            var dx = x - cx;
            var dy = y - cy;
            return dx * dx + dy * dy <= radius * radius;
        }

        private RectTransform CardAt(
            Transform parent, string name,
            float x, float y, float width, float height, Color32 accent)
        {
            var shadow = CreateImage(parent, name + "Shadow", new Color32(31, 45, 58, 8));
            shadow.sprite = GetCardSprite();
            shadow.type = Image.Type.Sliced;
            shadow.rectTransform.anchorMin = TopLeft;
            shadow.rectTransform.anchorMax = TopLeft;
            shadow.rectTransform.pivot = TopLeft;
            shadow.rectTransform.anchoredPosition = new Vector2(x + 2f, -y - 3f);
            shadow.rectTransform.sizeDelta = new Vector2(width, height);

            var root = new GameObject(name, typeof(RectTransform), typeof(Image));
            root.transform.SetParent(parent, false);
            var rect = root.GetComponent<RectTransform>();
            rect.anchorMin = TopLeft;
            rect.anchorMax = TopLeft;
            rect.pivot = TopLeft;
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(width, height);
            var image = root.GetComponent<Image>();
            image.sprite = GetCardSprite();
            image.type = Image.Type.Sliced;
            image.color = AnalysisTheme.Card;
            image.raycastTarget = false;
            // Light border is baked into the card sprite; no second dark outline.
            var stripe = CreateImage(root.transform, "Accent", accent);
            var stripeRect = stripe.rectTransform;
            stripeRect.anchorMin = new Vector2(0f, 0f);
            stripeRect.anchorMax = new Vector2(0f, 1f);
            stripeRect.pivot = new Vector2(0f, 0.5f);
            stripeRect.offsetMin = new Vector2(0f, 18f);
            stripeRect.offsetMax = new Vector2(2f, -18f);
            return rect;
        }

        private RectTransform PanelAt(
            Transform parent,
            string name,
            float x,
            float y,
            float width,
            float height)
        {
            var border = new GameObject(name, typeof(RectTransform));
            border.transform.SetParent(parent, false);
            var borderRect = border.GetComponent<RectTransform>();
            borderRect.anchorMin = TopLeft;
            borderRect.anchorMax = TopLeft;
            borderRect.pivot = TopLeft;
            borderRect.anchoredPosition = new Vector2(x, -y);
            borderRect.sizeDelta = new Vector2(width, height);
            var borderImage = border.AddComponent<Image>();
            borderImage.sprite = GetAaBorderSprite();
            borderImage.type = Image.Type.Sliced;
            borderImage.color = Color.white;
            borderImage.raycastTarget = false;

            var inner = new GameObject("Inner", typeof(RectTransform));
            inner.transform.SetParent(border.transform, false);
            var innerRect = inner.GetComponent<RectTransform>();
            innerRect.anchorMin = Vector2.zero;
            innerRect.anchorMax = Vector2.one;
            innerRect.offsetMin = new Vector2(2f, 2f);
            innerRect.offsetMax = new Vector2(-2f, -2f);
            var image = inner.AddComponent<Image>();
            image.color = Palette.White;
            image.raycastTarget = false;

            return innerRect;
        }

        private RawImage RawImageAt(
            Transform parent,
            string name,
            float x,
            float y,
            float width,
            float height)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = TopLeft;
            rect.anchorMax = TopLeft;
            rect.pivot = TopLeft;
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(width, height);
            var raw = go.AddComponent<RawImage>();
            raw.color = Color.white;
            raw.raycastTarget = false;
            return raw;
        }

        private InputField InputAt(
            Transform parent,
            string name,
            string placeholderText,
            float x,
            float y,
            float width,
            float height)
        {
            var root = new GameObject(name, typeof(RectTransform));
            root.transform.SetParent(parent, false);
            var rect = root.GetComponent<RectTransform>();
            rect.anchorMin = TopLeft;
            rect.anchorMax = TopLeft;
            rect.pivot = TopLeft;
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(width, height);

            var background = root.AddComponent<Image>();
            background.color = Palette.White;
            AddOutline(background, Palette.Black, 1.5f);

            var input = root.AddComponent<InputField>();
            input.targetGraphic = background;
            input.characterLimit = 16;
            input.lineType = InputField.LineType.SingleLine;

            var text = TextAt(root.transform, "Text", "", 14, Palette.Ink,
                TopLeft, new Vector2(12f, 10f), new Vector2(width - 24f, height - 16f),
                TextAnchor.MiddleLeft);
            text.supportRichText = false;
            input.textComponent = text;

            var placeholder = TextAt(root.transform, "Placeholder", placeholderText, 12, Palette.Dim,
                TopLeft, new Vector2(12f, 10f), new Vector2(width - 24f, height - 16f),
                TextAnchor.MiddleLeft);
            placeholder.supportRichText = false;
            input.placeholder = placeholder;

            return input;
        }

        private void ButtonAt(
            Transform parent,
            string name,
            string label,
            float x,
            float y,
            float width,
            float height,
            bool primary,
            int fontSize,
            UnityAction action,
            bool dark = false)
        {
            var root = new GameObject(name, typeof(RectTransform));
            root.transform.SetParent(parent, false);
            var rect = root.GetComponent<RectTransform>();
            rect.anchorMin = TopLeft;
            rect.anchorMax = TopLeft;
            rect.pivot = TopLeft;
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(width, height);

            var image = root.AddComponent<Image>();
            if (dark)
            {
                image.sprite = GetCardSprite();
                image.type = Image.Type.Sliced;
                image.color = AnalysisTheme.Card;
                AddOutline(image, AnalysisTheme.CardBorder, 0.35f);
            }
            else
            {
                image.sprite = GetAaButtonSprite(primary);
                image.type = Image.Type.Sliced;
                image.color = Color.white;
            }

            var button = root.AddComponent<Button>();
            button.targetGraphic = image;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = primary
                ? new Color(0.88f, 0.95f, 0.92f, 1f)
                : new Color(0.84f, 0.94f, 0.89f, 1f);
            colors.pressedColor = new Color(0.72f, 0.86f, 0.79f, 1f);
            button.colors = colors;
            button.onClick.AddListener(action);

            TextAt(root.transform, "Label", label, fontSize,
                dark ? AnalysisTheme.Text : primary ? Palette.White : Palette.Ink,
                Center, Vector2.zero, new Vector2(width - 12f, height - 4f),
                TextAnchor.MiddleCenter);
        }

        private static void AddOutline(Graphic graphic, Color color, float distance)
        {
            var outline = graphic.gameObject.AddComponent<Outline>();
            outline.effectColor = color;
            outline.effectDistance = new Vector2(distance, -distance);
            outline.useGraphicAlpha = true;

            var outline2 = graphic.gameObject.AddComponent<Outline>();
            outline2.effectColor = color;
            outline2.effectDistance = new Vector2(-distance, distance);
            outline2.useGraphicAlpha = true;
        }

        private static string FormatTime(float value)
        {
            if (value < 0f)
            {
                value = 0f;
            }

            return value.ToString("00.0");
        }

        private static bool ContainsChinese(string value)
        {
            if (string.IsNullOrEmpty(value)) return false;
            for (var i = 0; i < value.Length; i++)
            {
                var c = value[i];
                if (c >= 0x4E00 && c <= 0x9FFF) return true;
            }
            return false;
        }

        private static Font LoadLatinFont()
        {
            var font = Font.CreateDynamicFontFromOSFont(
                new[] { "Times New Roman", "TimesNewRoman", "Liberation Serif" }, 32);
            if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            return font;
        }

        private static Font LoadFont()
        {
            var font = Font.CreateDynamicFontFromOSFont(
                new[] { "SimSun", "宋体", "NSimSun" },
                32);
            if (font == null)
            {
                font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            return font;
        }
    }
}
