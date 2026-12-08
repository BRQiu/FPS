using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SixTargets
{
    public sealed class AnalysisHistoryRecord
    {
        public string path;
        public string label;
        public int score;
        public float accuracy;
        public int dpi;
        public int kind;
        public System.DateTime time;
    }


    public sealed class SixTargetsGame : MonoBehaviour
    {
        public enum State
        {
            Menu,
            Countdown,
            Playing,
            Paused,
            Result,
            Analysis,
            UserManager,
            CalibrationSetup,
            Calibration,
            CalibrationResult
        }

        public const int TargetCount = 6;
        public const float TargetRadius = 0.053333f;
        public const float TargetZ = 5.38f;
        public const float WallHalfWidth = 5f;
        public const float CeilingHeight = 3.4f;
        public const float WallZ = 5.5f;
        public const float RoomBackZ = -5.5f;
        public const float HorizontalFov = 103f;
        public const float GameDuration = 60f;
        public const float SensMin = 0.1f;
        public const float SensMax = 2f;
        public const float SensStep = 0.01f;

        private const float SpawnLeft = -4.5f;
        private const float SpawnRight = 4.5f;
        private const float SpawnBottom = 0.42f;
        private const float SpawnTop = 2.95f;
        private const float MinGap = 0.34f;

        // Raise the whole 12-edge room so the front wall's lower edge lines up
        // with the menu's "进入训练" button bottom (y=448 at 1280x720).
        private const float RoomYOffset = 0.75f;
        private const string SensKey = "sixTargets.sensitivity";
        private const string BestScoreKey = "sixTargets.bestScore";
        private const string BestAccuracyKey = "sixTargets.bestAccuracy";
        private const string BestComboKey = "sixTargets.bestCombo";
        private const string GamesKey = "sixTargets.games";

        private readonly List<TargetOrb> _targets = new List<TargetOrb>();
        private State _state = State.Menu;
        private State _stateBeforePause = State.Playing;
        private Camera _camera;
        private HudController _hud;
        private GameAudio _audio;
        private AimTelemetry _telemetry;
        private DpiCalibration _calibration;
        private Transform _targetsRoot;
        private int _nextTargetId;

        private TargetOrb _calibTarget;
        private int _calibBlockIndex;
        private int _calibTrialInBlock;
        private int _calibTrialIndex;
        private float _calibTrialStart;
        private float _calibNextAt;
        private float _calibFirstMoveAt = -1f;
        private float _calibPeakAt;
        private float _calibPeakSpeed;
        private Vector2 _calibStartAim;
        private Vector2 _calibLastAim;
        private float _calibLastSampleAt;
        private float _calibSavedSensitivity;
        private float _calibSensitivity = 0.4f;
        private readonly List<Vector2> _calibTrail = new List<Vector2>();
        private readonly List<float> _calibSpeeds = new List<float>();
        private readonly List<DpiCalibration.TrialSample> _calibSamples =
            new List<DpiCalibration.TrialSample>();
        private bool _calibAdvancing;
        private State _analysisReturnState = State.Result;
        private bool _lastNewRecord;
        private readonly IAnalysisRecordRepository _analysisRepository =
            new AnalysisRecordRepository();

        private float _yaw;
        private float _pitch;
        private float _mouseDeltaX;
        private float _mouseDeltaY;
        private float _timeLeft = GameDuration;
        private float _countdownLeft;
        private float _sensitivity = 0.4f;
        private float _goFlash;
        private int _score;
        private int _hits;
        private int _shots;
        private int _combo;
        private int _maxCombo;

        public State CurrentState => _state;
        public Camera Cam => _camera;
        public float Sensitivity => _sensitivity;
        public int Score => _score;
        public int Hits => _hits;
        public int Shots => _shots;
        public int Combo => _combo;
        public int MaxCombo => _maxCombo;
        public float TimeLeft => _timeLeft;
        public float CountdownLeft => _countdownLeft;
        public int TargetCountActive => _targets.Count;
        public float Accuracy => _shots > 0 ? (float)_hits / _shots : 0f;

        public int BestScore => UserPrefs.GetInt(BestScoreKey, 0);
        public float BestAccuracy => UserPrefs.GetFloat(BestAccuracyKey, 0f);
        public int BestCombo => UserPrefs.GetInt(BestComboKey, 0);
        public int Games => UserPrefs.GetInt(GamesKey, 0);
        public bool AudioMuted => _audio != null && _audio.Muted;
        public string TelemetryPath => _telemetry != null ? _telemetry.LastDataPath : string.Empty;
        public int TelemetryShots => _telemetry != null ? _telemetry.ShotCount : 0;
        public int TelemetrySamples => _telemetry != null ? _telemetry.SampleCount : 0;
        public int TelemetryCorridors => _telemetry != null ? _telemetry.CorridorCount : 0;
        public AimTelemetry.Session TelemetryData => _telemetry != null ? _telemetry.Data : null;
        public DpiCalibration CalibrationData => _calibration;

        private void Awake()
        {
#if !UNITY_EDITOR
            Screen.SetResolution(1920, 1080, FullScreenMode.Windowed);
#endif
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 1;
            QualitySettings.antiAliasing = 8;
            UserManager.EnsureInitialized();

            _camera = Camera.main;
            if (_camera == null)
            {
                var cameraObject = new GameObject("Main Camera");
                cameraObject.tag = "MainCamera";
                _camera = cameraObject.AddComponent<Camera>();
                cameraObject.AddComponent<AudioListener>();
            }

            _camera.transform.SetParent(null);
            _camera.transform.position = new Vector3(0f, 1.7f, 0f);
            _camera.transform.rotation = Quaternion.identity;
            _camera.clearFlags = CameraClearFlags.SolidColor;
            _camera.backgroundColor = Palette.Green;
            _camera.nearClipPlane = 0.05f;
            _camera.farClipPlane = 100f;
            _camera.allowHDR = false;
            _camera.allowMSAA = true;

            var root = new GameObject("Targets").transform;
            root.SetParent(transform, false);
            _targetsRoot = root;

            var audioObject = new GameObject("Audio");
            audioObject.transform.SetParent(transform, false);
            _audio = audioObject.AddComponent<GameAudio>();
            _audio.Initialize();

            _telemetry = new AimTelemetry();

            BuildRoomEdges();
            LoadSensitivity();

            _hud = HudController.Create(this);
            GoMenu();
        }

        private void Update()
        {
            UpdateFieldOfView();
            if (_state == State.Analysis)
            {
                _hud.UpdateAnalysisHover(Input.mousePosition);
                var scroll = Input.mouseScrollDelta.y;
                if (Mathf.Abs(scroll) > 0.01f)
                    _hud.AnalysisScroll(Input.mousePosition, scroll);
                if (Input.GetMouseButtonDown(0))
                {
                    _hud.AnalysisPointerDown(Input.mousePosition);
                    _hud.AnalysisClick(Input.mousePosition);
                }
                if (Input.GetMouseButton(0))
                    _hud.AnalysisDrag(Input.mousePosition);
                if (Input.GetMouseButtonUp(0))
                    _hud.AnalysisPointerUp();
            }

            var dt = Time.deltaTime;

            if (Input.GetKeyDown(KeyCode.M))
            {
                _audio.ToggleMute();
                _hud.RefreshAudio();
            }

            if (Input.GetKeyDown(KeyCode.F11) ||
                (Input.GetKeyDown(KeyCode.Return) &&
                 (Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt))))
            {
                Screen.fullScreen = !Screen.fullScreen;
            }

            if (Input.GetKeyDown(KeyCode.F10))
            {
                Screen.fullScreenMode = FullScreenMode.Windowed;
                Screen.SetResolution(1600, 900, FullScreenMode.Windowed);
            }

            switch (_state)
            {
                case State.Analysis:
                    if (Input.GetKeyDown(KeyCode.Escape) ||
                        Input.GetKeyDown(KeyCode.Space))
                    {
                        CloseAnalysis();
                    }
                    break;

                case State.UserManager:
                    if (Input.GetKeyDown(KeyCode.Escape))
                    {
                        GoMenu();
                    }
                    break;

                case State.CalibrationSetup:
                    if (Input.GetKeyDown(KeyCode.Escape))
                    {
                        GoMenu();
                    }
                    else if (Input.GetKeyDown(KeyCode.Space) ||
                             Input.GetKeyDown(KeyCode.Return))
                    {
                        StartCalibration();
                    }
                    break;

                case State.Calibration:
                    if (Input.GetKeyDown(KeyCode.Escape))
                    {
                        AbortCalibration();
                        break;
                    }

                    Look();
                    TrackCalibrationAim();
                    if (Input.GetMouseButtonDown(0))
                    {
                        CalibrationShoot();
                    }
                    break;

                case State.CalibrationResult:
                    if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.R))
                    {
                        StartCalibration();
                    }
                    else if (Input.GetKeyDown(KeyCode.Escape))
                    {
                        GoMenu();
                    }
                    break;

                case State.Menu:
                    if (Input.GetKeyDown(KeyCode.Space))
                    {
                        StartRound();
                    }
                    break;

                case State.Countdown:
                    if (Input.GetKeyDown(KeyCode.Escape))
                    {
                        Pause();
                        break;
                    }

                    if (Input.GetKeyDown(KeyCode.Space))
                    {
                        BeginPlay();
                        break;
                    }

                    _countdownLeft -= dt;
                    if (_countdownLeft <= 0f)
                    {
                        BeginPlay();
                    }
                    else
                    {
                        _hud.ShowCountdown(Mathf.CeilToInt(_countdownLeft));
                    }
                    break;

                case State.Playing:
                    if (Input.GetKeyDown(KeyCode.Escape))
                    {
                        Pause();
                        break;
                    }

                    Look();
                    if (Input.GetMouseButtonDown(0))
                    {
                        Shoot();
                    }

                    if (Mathf.Abs(_mouseDeltaX) + Mathf.Abs(_mouseDeltaY) > 0.01f)
                    {
                        for (var i = 0; i < _targets.Count; i++)
                        {
                            var target = _targets[i];
                            if (target != null && !target.HasFirstMove)
                                target.MarkFirstMove(Time.time);
                        }
                    }

                    HandleSensitivityKeys();
                    _timeLeft -= dt;
                    if (_goFlash > 0f)
                    {
                        _goFlash -= dt;
                    }

                    if (_timeLeft <= 0f)
                    {
                        _timeLeft = 0f;
                        FinishRound();
                    }
                    break;

                case State.Paused:
                    if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Space))
                    {
                        Resume();
                    }
                    else if (Input.GetKeyDown(KeyCode.R))
                    {
                        StartRound();
                    }
                    else
                    {
                        HandleSensitivityKeys();
                    }
                    break;

                case State.Result:
                    if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.R))
                    {
                        StartRound();
                    }
                    else if (Input.GetKeyDown(KeyCode.Escape))
                    {
                        GoMenu();
                    }
                    break;
            }

            _hud.UpdateHud();
        }

        private void LateUpdate()
        {
            if (_camera == null)
            {
                return;
            }

            switch (_state)
            {
                case State.Menu:
                    // Face the wall straight-on so its lower edge is horizontal
                    // and can align exactly with the start button's lower edge.
                    _camera.transform.rotation = Quaternion.identity;
                    break;

                case State.Paused:
                case State.Result:
                case State.Analysis:
                case State.UserManager:
                case State.CalibrationSetup:
                case State.CalibrationResult:
                    _camera.transform.rotation = Quaternion.identity;
                    break;

                default:
                    _camera.transform.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
                    break;
            }

            if (_state == State.Playing && _telemetry != null && _telemetry.IsActive)
            {
                var hasAim = TryGetAimPoint(out var aimPoint);
                _telemetry.RecordMouse(
                    GameDuration - _timeLeft,
                    _yaw,
                    _pitch,
                    _mouseDeltaX,
                    _mouseDeltaY,
                    aimPoint,
                    hasAim,
                    _targets);
            }
        }

        private void UpdateFieldOfView()
        {
            if (_camera == null)
            {
                return;
            }

            var aspect = Mathf.Max(0.1f, (float)Screen.width / Mathf.Max(1, Screen.height));
            var vertical = 2f * Mathf.Atan(Mathf.Tan(HorizontalFov * Mathf.Deg2Rad * 0.5f) / aspect);
            _camera.fieldOfView = Mathf.Clamp(vertical * Mathf.Rad2Deg, 20f, 120f);
        }

        private void Look()
        {
            _mouseDeltaX = Input.GetAxisRaw("Mouse X");
            _mouseDeltaY = Input.GetAxisRaw("Mouse Y");
            var factor = _sensitivity * 0.07f;
            _yaw += _mouseDeltaX * factor;
            _pitch -= _mouseDeltaY * factor;
            _pitch = Mathf.Clamp(_pitch, -83f, 83f);
        }

        private bool TryGetAimPoint(out Vector2 aimPoint)
        {
            aimPoint = Vector2.zero;
            if (_camera == null)
            {
                return false;
            }

            var ray = _camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            if (Mathf.Abs(ray.direction.z) < 0.0001f)
            {
                return false;
            }

            var distance = (TargetZ - ray.origin.z) / ray.direction.z;
            if (distance <= 0f)
            {
                return false;
            }

            var point = ray.origin + ray.direction * distance;
            aimPoint = new Vector2(point.x, point.y);
            return true;
        }

        private void Shoot()
        {
            _shots++;
            var shotIndex = _shots;
            var shotTime = GameDuration - _timeLeft;
            _audio.PlayShot();

            var hasAim = TryGetAimPoint(out var planePoint);
            // Click-time sample: this is the inclusive start/end boundary for
            // the A-to-B data window.
            _telemetry.RecordMouse(shotTime, _yaw, _pitch, _mouseDeltaX, _mouseDeltaY,
                planePoint, hasAim, _targets, shotIndex);

            if (!hasAim)
            {
                _telemetry.RecordShot(shotIndex, shotTime, false, Vector2.zero,
                    null, null, 0f);
                RegisterMiss(Vector3.zero);
                return;
            }

            TargetOrb best = null;
            var bestDistance = float.MaxValue;
            TargetOrb nearest = null;
            var nearestDistance = float.MaxValue;

            for (var i = 0; i < _targets.Count; i++)
            {
                var target = _targets[i];
                if (target == null)
                {
                    continue;
                }

                var d = Vector2.Distance(planePoint, target.PlanePosition);
                if (d < nearestDistance)
                {
                    nearest = target;
                    nearestDistance = d;
                }

                // The ball itself is the hit volume. The 3R ring is only for
                // recording near misses, never for scoring a hit.
                if (d <= target.Radius && d < bestDistance)
                {
                    best = target;
                    bestDistance = d;
                }
            }

            var timingTarget = best != null ? best : nearest;
            var shotMs = timingTarget != null
                ? Mathf.Max(0f, (Time.time - timingTarget.Born) * 1000f) : 0f;
            var reactionMs = timingTarget != null && timingTarget.HasFirstMove
                ? Mathf.Max(0f, (timingTarget.FirstMoveAt - timingTarget.Born) * 1000f) : 0f;

            if (best != null)
            {
                _telemetry.RecordShot(shotIndex, shotTime, true, planePoint,
                    best, best, bestDistance, _targets, 0f, 0f);
                _telemetry.RecordHitCorridor(shotIndex, best, shotTime);
                HitTarget(best);
            }
            else
            {
                _telemetry.RecordShot(shotIndex, shotTime, true, planePoint,
                    null, nearest, nearestDistance, _targets, 0f, 0f);
                RegisterMiss(new Vector3(planePoint.x, planePoint.y, TargetZ));
            }
        }

        private void HitTarget(TargetOrb target)
        {
            _hits++;
            _combo++;
            _maxCombo = Mathf.Max(_maxCombo, _combo);

            var age = Time.time - target.Born;
            var speedBonus = Mathf.RoundToInt(50f * Mathf.Clamp01(1f - age / 1.15f));
            var multiplier = 1f + Mathf.Min(Mathf.Max(_combo - 1, 0), 20) * 0.05f;
            var gain = Mathf.RoundToInt((100 + speedBonus) * multiplier);
            _score += gain;
            _audio.PlayHit();

            _hud.ShowHit(gain, speedBonus >= 38);

            _targets.Remove(target);
            Destroy(target.gameObject);
            SpawnOneTarget();
        }

        private void RegisterMiss(Vector3 point)
        {
            _combo = 0;
            _audio.PlayMiss();
            _hud.ShowMiss();
        }

        public string CurrentUserName => UserManager.Current != null
            ? UserManager.Current.name
            : "默认用户";

        public IReadOnlyList<UserProfile> UserProfiles => UserManager.Users;
        public string CurrentUserId => UserManager.Current != null ? UserManager.Current.id : string.Empty;

        public void OpenUserManager()
        {
            if (_state == State.Calibration)
            {
                return;
            }

            _state = State.UserManager;
            _yaw = 0f;
            _pitch = 0f;
            SetCursorLocked(false);
            _hud.ShowUserManager();
        }

        public void SwitchUser(string id)
        {
            InvalidateAnalysisHistory();
            if (!UserManager.Switch(id))
            {
                return;
            }

            LoadSensitivity();
            _hud.RefreshSensitivity();
            _state = State.UserManager;
            _hud.ShowUserManager();
        }

        public void CreateUser(string name)
        {
            InvalidateAnalysisHistory();
            var profile = UserManager.Create(name);
            UserManager.Switch(profile.id);
            LoadSensitivity();
            _hud.RefreshSensitivity();
            _state = State.UserManager;
            _hud.ShowUserManager();
        }

        public void OpenSessionAnalysis()
        {
            if (TelemetryData == null || _state != State.Result)
            {
                return;
            }

            _analysisReturnState = State.Result;
            _state = State.Analysis;
            SetCursorLocked(false);
            _hud.ShowSessionAnalysis(TelemetryData);
        }

        public void OpenCalibrationAnalysis()
        {
            if (_calibration == null || _calibration.Data == null ||
                _state != State.CalibrationResult)
            {
                return;
            }

            _analysisReturnState = State.CalibrationResult;
            _state = State.Analysis;
            SetCursorLocked(false);
            _hud.ShowCalibrationAnalysis(_calibration);
        }

        public void OpenLatestAnalysis()
        {
            if (_state != State.Menu) return;
            var history = _analysisRepository.History;
            if (history.Count > 0)
            {
                var calibration = _analysisRepository.LoadRecord(history[history.Count - 1]);
                if (calibration == null) return;
                _calibration = calibration;
                _analysisReturnState = State.Menu;
                EnterAnalysis();
                _hud.ShowNewAnalysis(history, calibration);
                return;
            }

            try
            {
                var calibrationFile = LatestFile(UserManager.DataDirectory, "dpi_calibration_*.json");
                if (calibrationFile != null)
                {
                    var data = JsonUtility.FromJson<DpiCalibration.Session>(
                        File.ReadAllText(calibrationFile));
                    if (data != null && data.trials != null && data.trials.Count > 0)
                    {
                        _calibration = new DpiCalibration();
                        _calibration.LoadSession(data);
                        _hud.SetAnalysisComparison(null);
                        EnterAnalysis();
                        _hud.ShowCalibrationAnalysis(_calibration);
                        _hud.SetAnalysisHistory(history, -1, _analysisRepository.Reactions);
                        return;
                    }
                }
            }
            catch (System.Exception exception)
            {
                Debug.LogWarning("Open latest analysis failed: " + exception.Message);
            }

            EnterAnalysis();
            _hud.ShowAnalysisEmpty();
            _hud.SetAnalysisHistory(history, -1, _analysisRepository.Reactions);
        }

        public void OpenNewAnalysisPath(string path)
        {
            var history = _analysisRepository.History;
            for (var i = 0; i < history.Count; i++)
            {
                if (history[i].path != path) continue;
                var calibration = _analysisRepository.LoadRecord(history[i]);
                if (calibration == null) return;
                _calibration = calibration;
                EnterAnalysis();
                _hud.ShowNewAnalysis(history, calibration);
                return;
            }
        }

        public void OpenNewAnalysisDpi(int dpi)
        {
            var history = _analysisRepository.History;
            var merged = new DpiCalibration.Session
            {
                sessionId = "dpi-all-" + dpi,
                trials = new List<DpiCalibration.Trial>()
            };
            for (var i = 0; i < history.Count; i++)
            {
                if (history[i].dpi != dpi) continue;
                var calibration = _analysisRepository.LoadRecord(history[i]);
                if (calibration == null) continue;
                merged.trials.AddRange(calibration.Data.trials);
            }

            if (merged.trials.Count == 0) return;
            var combined = new DpiCalibration();
            combined.LoadSession(merged);
            _calibration = combined;
            EnterAnalysis();
            _hud.ShowNewAnalysis(history, combined);
        }

        public void OpenAnalysisRecord(int index)
        {
            var history = _analysisRepository.History;
            if (index < 0 || index >= history.Count) return;
            var record = history[index];
            try
            {
                _calibration = _analysisRepository.LoadRecord(record);
                if (_calibration == null) return;
                _hud.SetMultiSessions(null);
                _hud.SetAnalysisComparison(null);
                EnterAnalysis();
                _hud.ShowCalibrationAnalysis(_calibration);
                _hud.SetAnalysisScope("历史 · " + record.label);
                _hud.SetAnalysisHistory(history, index, _analysisRepository.Reactions);
            }
            catch (System.Exception exception)
            {
                Debug.LogWarning("Open analysis record failed: " + exception);
            }
        }

        public void OpenAnalysisDpi(int dpi)
        {
            var history = _analysisRepository.History;
            var bestIndex = -1;
            var worstIndex = -1;
            var bestScore = int.MinValue;
            var worstScore = int.MaxValue;
            for (var i = 0; i < history.Count; i++)
            {
                if (history[i].dpi != dpi) continue;
                if (history[i].score > bestScore) { bestScore = history[i].score; bestIndex = i; }
                if (history[i].score < worstScore) { worstScore = history[i].score; worstIndex = i; }
            }

            if (bestIndex < 0) return;
            if (bestIndex == worstIndex)
            {
                OpenAnalysisRecord(bestIndex);
                return;
            }

            try
            {
                var primary = _analysisRepository.LoadDpiPair(dpi, out var compare);
                if (primary == null) return;
                _calibration = primary;
                _hud.SetMultiSessions(null);
                _hud.SetAnalysisComparison(compare);
                EnterAnalysis();
                _hud.ShowCalibrationAnalysis(_calibration);
                _hud.SetAnalysisScope("DPI " + dpi + " · 深色=最高分 浅色=最低分");
                _hud.SetAnalysisHistory(history, bestIndex, _analysisRepository.Reactions);
            }
            catch (System.Exception exception)
            {
                Debug.LogWarning("Open DPI analysis failed: " + exception);
            }
        }

        public void OpenMultiHistory(List<int> indices)
        {
            if (indices == null || indices.Count == 0) return;
            var history = _analysisRepository.History;
            var sessions = new List<DpiCalibration.Session>();
            DpiCalibration primary = null;
            for (var i = 0; i < indices.Count && i < ComparisonSelection.MaxItems; i++)
            {
                var index = indices[i];
                if (index < 0 || index >= history.Count) continue;
                var calibration = _analysisRepository.LoadRecord(history[index]);
                if (calibration == null) continue;
                if (primary == null) primary = calibration;
                sessions.Add(calibration.Data);
            }

            if (primary == null) return;
            _calibration = primary;
            EnterAnalysis();
            _hud.ShowMultiAnalysis(primary, sessions, "历史对比 · " + sessions.Count + " 条");
            _hud.SetAnalysisHistory(history, -1, _analysisRepository.Reactions);
        }

        public void OpenMultiDpi(List<int> dpis, bool average)
        {
            if (dpis == null || dpis.Count == 0) return;
            var history = _analysisRepository.History;
            var sessions = new List<DpiCalibration.Session>();
            for (var d = 0; d < dpis.Count && d < ComparisonSelection.MaxItems; d++)
            {
                var dpi = dpis[d];
                DpiCalibration.Session session = null;
                if (average)
                {
                    var merged = new DpiCalibration.Session
                    {
                        sessionId = "avg-dpi-" + dpi + "-" + d,
                        trials = new List<DpiCalibration.Trial>()
                    };
                    for (var i = 0; i < history.Count; i++)
                    {
                        if (history[i].dpi != dpi) continue;
                        var calibration = _analysisRepository.LoadRecord(history[i]);
                        if (calibration == null) continue;
                        merged.trials.AddRange(calibration.Data.trials);
                    }
                    if (merged.trials.Count > 0) session = merged;
                }
                else
                {
                    var bestIndex = -1;
                    var bestScore = int.MinValue;
                    for (var i = 0; i < history.Count; i++)
                    {
                        if (history[i].dpi != dpi || history[i].score <= bestScore) continue;
                        bestScore = history[i].score;
                        bestIndex = i;
                    }
                    if (bestIndex >= 0)
                    {
                        var calibration = _analysisRepository.LoadRecord(history[bestIndex]);
                        if (calibration != null) session = calibration.Data;
                    }
                }

                if (session != null) sessions.Add(session);
            }

            if (sessions.Count == 0) return;
            var primary = new DpiCalibration();
            primary.LoadSession(sessions[0]);
            _calibration = primary;
            EnterAnalysis();
            _hud.ShowMultiAnalysis(primary, sessions,
                "DPI 对比 · " + (average ? "平均" : "最高") + " · " + sessions.Count + " 组");
            _hud.SetAnalysisHistory(history, -1, _analysisRepository.Reactions);
        }

        private void EnterAnalysis()
        {
            _analysisReturnState = State.Menu;
            _state = State.Analysis;
            SetCursorLocked(false);
        }

        private static string LatestFile(string directory, string pattern)
        {
            var files = Directory.GetFiles(directory, pattern);
            if (files.Length == 0) return null;
            System.Array.Sort(files, (a, b) =>
                File.GetLastWriteTimeUtc(a).CompareTo(File.GetLastWriteTimeUtc(b)));
            return files[files.Length - 1];
        }

        public void CloseAnalysis()
        {
            if (_analysisReturnState == State.Menu)
            {
                GoMenu();
                return;
            }

            if (_analysisReturnState == State.CalibrationResult && _calibration != null)
            {
                _state = State.CalibrationResult;
                _hud.ShowCalibrationResult(_calibration);
            }
            else
            {
                _state = State.Result;
                _hud.ShowResult(_lastNewRecord);
            }
        }

        public void OpenCalibrationSetup()
        {
            if (_state == State.Calibration)
            {
                return;
            }

            _state = State.CalibrationSetup;
            _calibSensitivity = _sensitivity;
            _yaw = 0f;
            _pitch = 0f;
            SetCursorLocked(false);
            _hud.ShowCalibrationSetup();
        }

        public float CalibrationSensitivity => _calibSensitivity;

        public void AdjustCalibrationSensitivity(float delta)
        {
            _calibSensitivity = Mathf.Clamp(
                Mathf.Round((_calibSensitivity + delta) * 100f) / 100f,
                SensMin, SensMax);
            _hud.RefreshCalibrationSetup();
        }

        public void StartCalibration()
        {
            if (_state == State.Calibration)
            {
                return;
            }

            _calibSavedSensitivity = _sensitivity;
            _sensitivity = Mathf.Clamp(_calibSensitivity, SensMin, SensMax);
            _calibration = new DpiCalibration();
            _calibration.BeginAtSensitivity(
                _sensitivity,
                new[] { "SMALL", "LARGE" },
                new[] { TargetRadius, TargetRadius * 2f },
                8);

            // Randomize block order without changing block identity.
            var random = new System.Random();
            var blocks = _calibration.Data.blocks;
            for (var i = blocks.Count - 1; i > 0; i--)
            {
                var j = random.Next(i + 1);
                var swap = blocks[i];
                blocks[i] = blocks[j];
                blocks[j] = swap;
            }

            _calibBlockIndex = 0;
            _calibTrialInBlock = 0;
            _calibTrialIndex = 0;
            _calibAdvancing = false;
            _yaw = 0f;
            _pitch = 0f;
            ClearTargets();
            _state = State.Calibration;
            SetCursorLocked(true);
            _hud.ShowCalibration();
            BeginCalibrationBlock();
        }

        private void BeginCalibrationBlock()
        {
            ClearTargets();
            _calibTrialInBlock = 0;
            var block = _calibration.Data.blocks[_calibBlockIndex];
            _sensitivity = Mathf.Clamp(block.sensitivity, SensMin, SensMax);
            _hud.ShowCalibrationBlock(block, _calibBlockIndex,
                _calibration.Data.blocks.Count, _calibTrialInBlock + 1,
                _calibration.Data.trialsPerBlock);
            SpawnCalibrationTarget();
        }

        private void SpawnCalibrationTarget()
        {
            ClearTargets();
            var block = _calibration.Data.blocks[_calibBlockIndex];
            var point = new Vector2(
                UnityEngine.Random.Range(SpawnLeft + block.targetRadius, SpawnRight - block.targetRadius),
                UnityEngine.Random.Range(SpawnBottom + RoomYOffset + block.targetRadius,
                    SpawnTop + RoomYOffset - block.targetRadius));

            var targetObject = new GameObject("CalibrationTarget");
            targetObject.transform.SetParent(_targetsRoot, false);
            var target = targetObject.AddComponent<TargetOrb>();
            target.Initialize(point, block.targetRadius, Time.time, ++_nextTargetId);
            _targets.Add(target);
            _calibTarget = target;

            _calibTrialStart = Time.time;
            _calibFirstMoveAt = -1f;
            _calibPeakAt = 0f;
            _calibPeakSpeed = 0f;
            _calibStartAim = GetAimPointOrZero();
            _calibLastAim = _calibStartAim;
            _calibLastSampleAt = Time.time;
            _calibTrail.Clear();
            _calibSpeeds.Clear();
            _calibSamples.Clear();
            AddCalibrationSample(0f, _calibStartAim, target);
            _calibAdvancing = false;
            _hud.UpdateCalibrationTrial(_calibTrialInBlock + 1,
                _calibration.Data.trialsPerBlock);
        }

        private void TrackCalibrationAim()
        {
            if (_calibTarget == null || _calibAdvancing)
            {
                return;
            }

            if (!TryGetAimPoint(out var aim))
            {
                return;
            }

            var now = Time.time;
            var dt = now - _calibLastSampleAt;
            if (dt > 0.0001f)
            {
                var speed = Vector2.Distance(_calibLastAim, aim) / dt;
                if (_calibFirstMoveAt < 0f && speed > 0.02f)
                {
                    _calibFirstMoveAt = now;
                }

                if (speed > _calibPeakSpeed)
                {
                    _calibPeakSpeed = speed;
                    _calibPeakAt = now;
                }

                _calibSpeeds.Add(speed);
            }

            _calibTrail.Add(aim);
            AddCalibrationSample((now - _calibTrialStart) * 1000f, aim, _calibTarget);
            _calibLastAim = aim;
            _calibLastSampleAt = now;
        }

        private void CalibrationShoot()
        {
            if (_calibTarget == null || _calibAdvancing)
            {
                return;
            }

            var target = _calibTarget;
            var block = _calibration.Data.blocks[_calibBlockIndex];
            var trialTime = Time.time - _calibTrialStart;
            var hasAim = TryGetAimPoint(out var aim);
            if (!hasAim)
            {
                aim = target.PlanePosition;
            }

            var center = target.PlanePosition;
            var offset = aim - center;
            var distance = offset.magnitude;
            var radius = target.Radius;
            var hit = distance <= radius;
            var forward = (center - _calibStartAim);
            if (forward.sqrMagnitude < 0.000001f)
            {
                forward = Vector2.right;
            }

            forward.Normalize();
            var signed = Vector2.Dot(offset, forward);
            var underOver = signed < -radius * 0.25f
                ? "short"
                : signed > radius * 0.25f ? "over" : "center";
            var reaction = _calibFirstMoveAt > 0f
                ? (_calibFirstMoveAt - _calibTrialStart) * 1000f
                : 0f;
            var movement = _calibFirstMoveAt > 0f
                ? (trialTime - (_calibFirstMoveAt - _calibTrialStart)) * 1000f
                : 0f;
            var peakElapsed = _calibPeakAt > 0f ? _calibPeakAt - _calibTrialStart : 0f;
            var swipiness = peakElapsed > 0.0001f
                ? trialTime / (2f * peakElapsed)
                : 0f;

            AddCalibrationSample(trialTime * 1000f, aim, target);
            var discSamples = new List<DpiCalibration.TrialSample>(_calibSamples);
            _calibration.AddTrial(new DpiCalibration.Trial
            {
                trialIndex = _calibTrialIndex++,
                blockIndex = block.index,
                dpi = block.dpi,
                sensitivity = block.sensitivity,
                cm360 = block.cm360,
                edpi = block.edpi,
                targetSize = block.targetSize,
                targetRadius = radius,
                spawnX = center.x,
                spawnY = center.y,
                shotX = aim.x,
                shotY = aim.y,
                offsetX = offset.x,
                offsetY = offset.y,
                errorR = distance / radius,
                signedError = signed,
                underOver = underOver,
                hit = hit,
                reactionMs = reaction,
                shotMs = trialTime * 1000f,
                movementMs = movement,
                peakSpeed = _calibPeakSpeed,
                swipiness = swipiness,
                speedKurtosis = Kurtosis(_calibSpeeds),
                reversals = CountCalibrationReversals(forward),
                adjCount = ComputeAdjustmentCount(discSamples),
                oobCount = ComputeOobCount(discSamples),
                moveAngleDegrees = ComputeMoveAngle(discSamples),
                samples = discSamples
            });

            if (hit)
            {
                _audio.PlayHit();
            }
            else
            {
                _audio.PlayMiss();
                _hud.ShowMiss();
            }

            _calibTarget = null;
            _calibTrialInBlock++;
            Destroy(target.gameObject);
            _targets.Remove(target);
            StartCoroutine(AdvanceCalibration());
        }

        private IEnumerator AdvanceCalibration()
        {
            _calibAdvancing = true;
            yield return new WaitForSeconds(0.25f);
            if (_calibTrialInBlock >= _calibration.Data.trialsPerBlock)
            {
                _calibBlockIndex++;
                if (_calibBlockIndex >= _calibration.Data.blocks.Count)
                {
                    FinishCalibration();
                    yield break;
                }

                BeginCalibrationBlock();
                _calibAdvancing = false;
                yield break;
            }

            SpawnCalibrationTarget();
            _calibAdvancing = false;
        }

        private void InvalidateAnalysisHistory()
        {
            _analysisRepository.Invalidate();
        }

        private void FinishCalibration()
        {
            InvalidateAnalysisHistory();
            _calibration.CompleteAndSave();
            _sensitivity = Mathf.Clamp(_calibSensitivity, SensMin, SensMax);
            UserPrefs.SetFloat(SensKey, _sensitivity);
            PlayerPrefs.Save();
            _state = State.CalibrationResult;
            SetCursorLocked(false);
            _hud.ShowCalibrationResult(_calibration);
        }

        private void AbortCalibration()
        {
            _sensitivity = _calibSavedSensitivity;
            _calibration = null;
            _state = State.Menu;
            SetCursorLocked(false);
            ClearTargets();
            ResetTargets();
            _hud.ShowMenu();
        }

        private void ClearTargets()
        {
            for (var i = _targets.Count - 1; i >= 0; i--)
            {
                if (_targets[i] != null)
                {
                    Destroy(_targets[i].gameObject);
                }
            }

            _targets.Clear();
            _calibTarget = null;
        }

        private void AddCalibrationSample(float timeMs, Vector2 aim, TargetOrb target)
        {
            if (target == null)
            {
                return;
            }

            var radius = Mathf.Max(0.0001f, target.Radius);
            var offset = aim - target.PlanePosition;
            _calibSamples.Add(new DpiCalibration.TrialSample
            {
                t = timeMs,
                x = offset.x / radius,
                y = offset.y / radius
            });
        }

        private static int ComputeAdjustmentCount(List<DpiCalibration.TrialSample> samples)
        {
            if (samples == null || samples.Count < 3)
            {
                return 1;
            }

            var duration = samples[samples.Count - 1].t;
            if (duration < 20f)
            {
                return 1;
            }

            var resampled = new List<Vector2>();
            var cursor = 0;
            for (var t = 0f; t <= duration; t += 20f)
            {
                while (cursor < samples.Count - 1 && samples[cursor + 1].t < t)
                {
                    cursor++;
                }

                var a = samples[cursor];
                var b = samples[Mathf.Min(cursor + 1, samples.Count - 1)];
                var span = Mathf.Max(0.0001f, b.t - a.t);
                var k = Mathf.Clamp01((t - a.t) / span);
                resampled.Add(new Vector2(
                    Mathf.Lerp(a.x, b.x, k),
                    Mathf.Lerp(a.y, b.y, k)));
            }

            if (resampled.Count < 3)
            {
                return 1;
            }

            var speeds = new List<float>();
            for (var i = 1; i < resampled.Count; i++)
            {
                speeds.Add(Vector2.Distance(resampled[i - 1], resampled[i]) / 0.02f);
            }

            var smooth = new float[speeds.Count];
            for (var i = 0; i < speeds.Count; i++)
            {
                var sum = 0f;
                var count = 0;
                for (var j = -2; j <= 2; j++)
                {
                    var index = i + j;
                    if (index < 0 || index >= speeds.Count) continue;
                    sum += speeds[index];
                    count++;
                }

                smooth[i] = count > 0 ? sum / count : 0f;
            }

            var peak = 0f;
            for (var i = 0; i < smooth.Length; i++) peak = Mathf.Max(peak, smooth[i]);
            var threshold = peak * 0.28f;
            var countAdj = 0;
            for (var i = 1; i < smooth.Length - 1; i++)
            {
                if (smooth[i] > threshold && smooth[i] >= smooth[i - 1] &&
                    smooth[i] > smooth[i + 1])
                {
                    countAdj++;
                }
            }

            return Mathf.Max(1, countAdj);
        }

        private static int ComputeOobCount(List<DpiCalibration.TrialSample> samples)
        {
            if (samples == null)
            {
                return 0;
            }

            var count = 0;
            var wasOutside = false;
            for (var i = 0; i < samples.Count; i++)
            {
                var outside = Mathf.Sqrt(samples[i].x * samples[i].x +
                                          samples[i].y * samples[i].y) > 1.6f;
                if (outside && !wasOutside)
                {
                    count++;
                }

                wasOutside = outside;
            }

            return count;
        }

        private static float ComputeMoveAngle(List<DpiCalibration.TrialSample> samples)
        {
            if (samples == null || samples.Count < 2)
            {
                return 0f;
            }

            var a = samples[0];
            var b = samples[samples.Count - 1];
            var angle = Mathf.Atan2(b.y - a.y, b.x - a.x) * Mathf.Rad2Deg;
            if (angle < 0f)
            {
                angle += 360f;
            }

            return angle;
        }

        private Vector2 GetAimPointOrZero()
        {
            return TryGetAimPoint(out var point) ? point : Vector2.zero;
        }

        private int CountCalibrationReversals(Vector2 forward)
        {
            var threshold = TargetRadius * 0.1f;
            var lastSign = 0;
            var reversals = 0;
            for (var i = 1; i < _calibTrail.Count; i++)
            {
                var delta = Vector2.Dot(_calibTrail[i] - _calibTrail[i - 1], forward);
                if (Mathf.Abs(delta) < threshold)
                {
                    continue;
                }

                var sign = delta > 0f ? 1 : -1;
                if (lastSign != 0 && sign != lastSign)
                {
                    reversals++;
                }

                lastSign = sign;
            }

            return reversals;
        }

        private static float Kurtosis(List<float> values)
        {
            if (values.Count < 4)
            {
                return 0f;
            }

            var mean = 0f;
            for (var i = 0; i < values.Count; i++)
            {
                mean += values[i];
            }

            mean /= values.Count;
            var m2 = 0f;
            var m4 = 0f;
            for (var i = 0; i < values.Count; i++)
            {
                var d = values[i] - mean;
                var d2 = d * d;
                m2 += d2;
                m4 += d2 * d2;
            }

            m2 /= values.Count;
            m4 /= values.Count;
            return m2 > 0.0000001f ? m4 / (m2 * m2) - 3f : 0f;
        }

        public void StartRound()
        {
            _score = 0;
            _hits = 0;
            _shots = 0;
            _combo = 0;
            _maxCombo = 0;
            _timeLeft = GameDuration;
            _countdownLeft = 3f;
            _goFlash = 0f;
            _state = State.Countdown;

            ResetTargets();
            _telemetry.BeginSession(_targets, _sensitivity, HorizontalFov, TargetRadius);
            SetCursorLocked(true);
            _hud.ShowGame();
            _hud.ShowCountdown(3);
            _hud.HidePause();
            _hud.HideResult();
        }

        private void BeginPlay()
        {
            _state = State.Playing;
            _timeLeft = GameDuration;
            _goFlash = 0.5f;
            _audio.PlayGo();
            for (var i = 0; i < _targets.Count; i++)
            {
                if (_targets[i] != null)
                {
                    _targets[i].MarkBorn(Time.time);
                }
            }

            _hud.HideCountdown();
            _hud.ShowGame();
        }

        private void Pause()
        {
            _stateBeforePause = _state;
            _state = State.Paused;
            SetCursorLocked(false);
            _hud.ShowPause();
        }

        public void Resume()
        {
            _state = _stateBeforePause;
            SetCursorLocked(true);
            _hud.HidePause();
            _hud.ShowGame();
            if (_state == State.Countdown)
            {
                _hud.ShowCountdown(Mathf.CeilToInt(_countdownLeft));
            }
        }

        private void FinishRound()
        {
            InvalidateAnalysisHistory();
            _state = State.Result;
            _audio.PlayFinish();
            SetCursorLocked(false);

            var accuracy = Accuracy;
            UserPrefs.SetInt(GamesKey, Games + 1);
            var newRecord = _score > BestScore;
            if (newRecord)
            {
                UserPrefs.SetInt(BestScoreKey, _score);
            }

            if (accuracy > BestAccuracy)
            {
                UserPrefs.SetFloat(BestAccuracyKey, accuracy);
            }

            if (_maxCombo > BestCombo)
            {
                UserPrefs.SetInt(BestComboKey, _maxCombo);
            }

            PlayerPrefs.Save();
            _telemetry.CompleteAndSave(
                _score, _hits, _shots, _maxCombo, accuracy, RankLabel());
            _lastNewRecord = newRecord;
            _hud.ShowResult(newRecord);
        }

        public void GoMenu()
        {
            _state = State.Menu;
            SetCursorLocked(false);
            ResetTargets();
            _hud.ShowMenu();
            _hud.HideCountdown();
            _hud.HidePause();
            _hud.HideResult();
        }

        private void HandleSensitivityKeys()
        {
            if (Input.GetKeyDown(KeyCode.LeftBracket))
            {
                AdjustSensitivity(-SensStep);
            }
            else if (Input.GetKeyDown(KeyCode.RightBracket))
            {
                AdjustSensitivity(SensStep);
            }
        }

        public void AdjustSensitivity(float delta)
        {
            _sensitivity = Mathf.Clamp(_sensitivity + delta, SensMin, SensMax);
            UserPrefs.SetFloat(SensKey, _sensitivity);
            PlayerPrefs.Save();
            _hud.RefreshSensitivity();
            _hud.ShowSensitivityToast();
        }

        private void LoadSensitivity()
        {
            _sensitivity = Mathf.Clamp(
                UserPrefs.GetFloat(SensKey, 0.4f), SensMin, SensMax);
        }

        private void ResetTargets()
        {
            for (var i = _targets.Count - 1; i >= 0; i--)
            {
                if (_targets[i] != null)
                {
                    Destroy(_targets[i].gameObject);
                }
            }

            _targets.Clear();
            _nextTargetId = 0;
            for (var i = 0; i < TargetCount; i++)
            {
                SpawnOneTarget();
            }
        }

        private void SpawnOneTarget()
        {
            var point = new Vector2(
                UnityEngine.Random.Range(SpawnLeft, SpawnRight),
                UnityEngine.Random.Range(SpawnBottom + RoomYOffset, SpawnTop + RoomYOffset));

            for (var attempt = 0; attempt < 200; attempt++)
            {
                point = new Vector2(
                    UnityEngine.Random.Range(SpawnLeft, SpawnRight),
                    UnityEngine.Random.Range(SpawnBottom + RoomYOffset, SpawnTop + RoomYOffset));

                var valid = true;
                for (var i = 0; i < _targets.Count; i++)
                {
                    if (_targets[i] != null &&
                        Vector2.Distance(point, _targets[i].PlanePosition) < MinGap)
                    {
                        valid = false;
                        break;
                    }
                }

                if (valid)
                {
                    break;
                }
            }

            var targetObject = new GameObject("TargetOrb");
            targetObject.transform.SetParent(_targetsRoot, false);
            var target = targetObject.AddComponent<TargetOrb>();
            target.Initialize(point, TargetRadius, Time.time, ++_nextTargetId);
            _targets.Add(target);
        }

        private void SetCursorLocked(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        public string RankLabel()
        {
            var accuracy = Accuracy;
            if (_score >= 15000 && accuracy >= 0.85f)
            {
                return "S";
            }

            if (_score >= 9000 && accuracy >= 0.75f)
            {
                return "A";
            }

            if (_score >= 4500 && accuracy >= 0.6f)
            {
                return "B";
            }

            return "C";
        }

        public string RankTitle()
        {
            switch (RankLabel())
            {
                case "S": return "神经枪法";
                case "A": return "精准射手";
                case "B": return "稳定发挥";
                default: return "继续热身";
            }
        }

        public Color RankColor()
        {
            switch (RankLabel())
            {
                case "S": return Palette.Gold;
                case "A": return Palette.Ink;
                case "B": return new Color32(20, 85, 58, 255);
                default: return new Color32(92, 118, 108, 255);
            }
        }

        private void BuildRoomEdges()
        {
            var root = new GameObject("RoomEdges").transform;
            root.SetParent(transform, false);

            var x0 = -WallHalfWidth;
            var x1 = WallHalfWidth;
            var y0 = RoomYOffset;
            var y1 = RoomYOffset + CeilingHeight;
            var z0 = WallZ;
            var z1 = RoomBackZ;

            var fbl = new Vector3(x0, y0, z0);
            var fbr = new Vector3(x1, y0, z0);
            var ftl = new Vector3(x0, y1, z0);
            var ftr = new Vector3(x1, y1, z0);
            var bbl = new Vector3(x0, y0, z1);
            var bbr = new Vector3(x1, y0, z1);
            var btl = new Vector3(x0, y1, z1);
            var btr = new Vector3(x1, y1, z1);

            var edges = new[]
            {
                new[] { fbl, fbr }, new[] { bbl, bbr },
                new[] { fbl, bbl }, new[] { fbr, bbr },
                new[] { ftl, ftr }, new[] { btl, btr },
                new[] { ftl, btl }, new[] { ftr, btr },
                new[] { fbl, ftl }, new[] { fbr, ftr },
                new[] { bbl, btl }, new[] { bbr, btr }
            };

            var shader = Shader.Find("Sprites/Default");
            if (shader == null)
            {
                shader = Shader.Find("Unlit/Color");
            }

            var material = new Material(shader)
            {
                name = "BlackRoomEdge",
                color = Color.black,
                mainTexture = Texture2D.whiteTexture
            };

            for (var i = 0; i < edges.Length; i++)
            {
                var lineObject = new GameObject("Edge" + (i + 1));
                lineObject.transform.SetParent(root, false);
                var line = lineObject.AddComponent<LineRenderer>();
                line.useWorldSpace = true;
                line.positionCount = 2;
                line.SetPosition(0, edges[i][0]);
                line.SetPosition(1, edges[i][1]);
                line.startWidth = 0.030f;
                line.endWidth = 0.030f;
                line.numCapVertices = 4;
                line.numCornerVertices = 0;
                line.material = material;
                line.startColor = Color.black;
                line.endColor = Color.black;
                line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                line.receiveShadows = false;
            }
        }

        public float ViewYawDegrees()
        {
            if (_camera == null)
            {
                return 0f;
            }

            return Mathf.DeltaAngle(0f, _camera.transform.eulerAngles.y);
        }

        public float GoFlashAmount()
        {
            return Mathf.Clamp01(_goFlash / 0.5f);
        }
    }
}