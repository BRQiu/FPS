using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SixTargets
{
    public interface IAnalysisRecordRepository
    {
        List<AnalysisHistoryRecord> History { get; }
        List<ReactionPoint> Reactions { get; }
        DpiCalibration LoadRecord(AnalysisHistoryRecord record);
        DpiCalibration LoadDpiPair(int dpi, out DpiCalibration.Session compare);
        void Invalidate();
    }

    /// <summary>
    /// Owns analysis file discovery, JSON loading and the small in-memory caches.
    /// The game controller should not parse telemetry files directly.
    /// </summary>
    public sealed class AnalysisRecordRepository : IAnalysisRecordRepository
    {
        private readonly List<AnalysisHistoryRecord> _history = new List<AnalysisHistoryRecord>();
        private readonly List<ReactionPoint> _reactions = new List<ReactionPoint>();
        private readonly Dictionary<string, DpiCalibration> _recordCache =
            new Dictionary<string, DpiCalibration>();
        private bool _dirty = true;

        public List<AnalysisHistoryRecord> History
        {
            get
            {
                EnsureLoaded();
                return _history;
            }
        }

        public List<ReactionPoint> Reactions
        {
            get
            {
                EnsureLoaded();
                return _reactions;
            }
        }

        public void Invalidate()
        {
            _dirty = true;
            _recordCache.Clear();
        }

        public DpiCalibration LoadRecord(AnalysisHistoryRecord record)
        {
            if (_recordCache.TryGetValue(record.path, out var cached) && cached != null)
                return cached;

            DpiCalibration calibration;
            if (record.kind == 1)
            {
                var data = JsonUtility.FromJson<DpiCalibration.Session>(
                    File.ReadAllText(record.path));
                if (data == null) return null;
                calibration = new DpiCalibration();
                calibration.LoadSession(data);
            }
            else
            {
                var session = JsonUtility.FromJson<AimTelemetry.Session>(
                    File.ReadAllText(record.path));
                if (session == null) return null;
                calibration = BuildFromTraining(session);
            }

            if (_recordCache.Count >= 24) _recordCache.Clear();
            _recordCache[record.path] = calibration;
            return calibration;
        }

        public DpiCalibration LoadDpiPair(
            int dpi, out DpiCalibration.Session compare)
        {
            compare = null;
            var candidates = new List<AnalysisHistoryRecord>();
            var history = History;
            for (var i = 0; i < history.Count; i++)
            {
                if (history[i].dpi == dpi) candidates.Add(history[i]);
            }

            if (candidates.Count == 0) return null;
            candidates.Sort((a, b) => b.score.CompareTo(a.score));
            var best = LoadRecord(candidates[0]);
            if (best == null) return null;
            if (candidates.Count == 1) return best;

            var worst = LoadRecord(candidates[candidates.Count - 1]);
            if (worst != null) compare = worst.Data;
            return best;
        }

        private void EnsureLoaded()
        {
            if (!_dirty) return;
            _dirty = false;
            _history.Clear();
            _reactions.Clear();
            LoadHistory();
            LoadReactions();
        }

        private void LoadHistory()
        {
            try
            {
                var directory = UserManager.DataDirectory;
                Directory.CreateDirectory(directory);
                var sessions = Directory.GetFiles(directory, "aim_session_*.json");
                Array.Sort(sessions, (a, b) =>
                    File.GetLastWriteTime(b).CompareTo(File.GetLastWriteTime(a)));
                var limit = Mathf.Min(8, sessions.Length);
                for (var i = 0; i < limit; i++)
                {
                    var data = JsonUtility.FromJson<AimTelemetry.Session>(
                        File.ReadAllText(sessions[i]));
                    if (data == null || data.shots == null || data.shots.Count == 0) continue;
                    var time = File.GetLastWriteTime(sessions[i]);
                    _history.Add(new AnalysisHistoryRecord
                    {
                        path = sessions[i],
                        label = time.ToString("MM-dd HH:mm"),
                        score = data.score,
                        accuracy = data.accuracy,
                        dpi = data.dpi > 0 ? data.dpi : EstimateDpi(data.sensitivity),
                        kind = 0,
                        time = time
                    });
                }

                var calibrations = Directory.GetFiles(directory, "dpi_calibration_*.json");
                Array.Sort(calibrations, (a, b) =>
                    File.GetLastWriteTime(b).CompareTo(File.GetLastWriteTime(a)));
                limit = Mathf.Min(6, calibrations.Length);
                for (var i = 0; i < limit; i++)
                {
                    var data = JsonUtility.FromJson<DpiCalibration.Session>(
                        File.ReadAllText(calibrations[i]));
                    if (data == null || data.trials == null || data.trials.Count == 0) continue;
                    var hits = 0;
                    for (var t = 0; t < data.trials.Count; t++)
                    {
                        if (data.trials[t].hit) hits++;
                    }

                    var time = File.GetLastWriteTime(calibrations[i]);
                    var dpi = data.blocks != null && data.blocks.Count > 0
                        ? data.blocks[0].dpi : 0;
                    _history.Add(new AnalysisHistoryRecord
                    {
                        path = calibrations[i],
                        label = time.ToString("MM-dd HH:mm"),
                        score = Mathf.RoundToInt(hits * 1000f / data.trials.Count),
                        accuracy = hits / (float)data.trials.Count,
                        dpi = dpi,
                        kind = 1,
                        time = time
                    });
                }

                _history.Sort((a, b) => a.time.CompareTo(b.time));
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Build history failed: " + exception.Message);
            }
        }

        private void LoadReactions()
        {
            try
            {
                var files = Directory.GetFiles(UserManager.DataDirectory,
                    "dpi_calibration_*.json");
                for (var f = 0; f < files.Length; f++)
                {
                    var data = JsonUtility.FromJson<DpiCalibration.Session>(
                        File.ReadAllText(files[f]));
                    if (data == null || data.trials == null) continue;
                    var dpi = data.blocks != null && data.blocks.Count > 0
                        ? data.blocks[0].dpi : 0;
                    for (var i = 0; i < data.trials.Count; i++)
                    {
                        var rt = data.trials[i].reactionMs;
                        if (rt > 0f)
                            _reactions.Add(new ReactionPoint { dpi = dpi, reactionMs = rt });
                    }
                }
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Build reaction points failed: " + exception.Message);
            }
        }

        private static int EstimateDpi(float sensitivity)
        {
            return AimTelemetry.EstimateSystemDpi(sensitivity);
        }

        private static DpiCalibration BuildFromTraining(AimTelemetry.Session session)
        {
            var calibration = new DpiCalibration();
            var data = new DpiCalibration.Session
            {
                sessionId = session.sessionId,
                startedAtUtc = session.startedAtUtc,
                endedAtUtc = session.endedAtUtc,
                completed = session.completed,
                dpiTiers = "SESSION",
                targetSizes = "TRAINING",
                trialsPerBlock = session.shots.Count
            };

            var corridorsByShot = new Dictionary<int, AimTelemetry.CorridorSegment>();
            for (var c = 0; c < session.corridors.Count; c++)
            {
                var corridor = session.corridors[c];
                corridorsByShot[corridor.toShotIndex] = corridor;
            }

            for (var i = 0; i < session.shots.Count; i++)
            {
                var shot = session.shots[i];
                corridorsByShot.TryGetValue(shot.index, out var corridor);
                var dx = shot.targetX - shot.aimX;
                var dy = shot.targetY - shot.aimY;
                var angle = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg;
                if (angle < 0f) angle += 360f;
                var radius = Mathf.Max(0.0001f, session.targetRadius);
                var error = shot.offsetNormalized;
                if (error <= 0f)
                {
                    error = Mathf.Sqrt(shot.offsetX * shot.offsetX +
                                       shot.offsetY * shot.offsetY) / radius;
                }

                var samples = new List<DpiCalibration.TrialSample>();
                var previousShotTime = i == 0 ? 0f : session.shots[i - 1].time;
                var clickIntervalMs = i == 0
                    ? 0f
                    : Mathf.Max(0f, (shot.time - previousShotTime) * 1000f);
                var windowStart = shot.time;
                for (var s = 0; s < session.mouseSamples.Count; s++)
                {
                    var sample = session.mouseSamples[s];
                    if (sample.time < previousShotTime || sample.time > shot.time) continue;
                    if (!sample.validAim) continue;
                    if (windowStart > sample.time) windowStart = sample.time;
                    samples.Add(new DpiCalibration.TrialSample
                    {
                        t = (sample.time - windowStart) * 1000f,
                        x = (sample.aimX - shot.targetX) / radius,
                        y = (sample.aimY - shot.targetY) / radius
                    });
                }

                samples.Sort((a, b) => a.t.CompareTo(b.t));
                var phase = ComputePhase(session, shot, i);
                data.trials.Add(new DpiCalibration.Trial
                {
                    trialIndex = i,
                    dpi = 0,
                    sensitivity = session.sensitivity,
                    targetSize = "TRAINING",
                    targetRadius = radius,
                    offsetX = shot.offsetX,
                    offsetY = shot.offsetY,
                    errorR = error,
                    hit = shot.hit,
                    reactionMs = shot.reactionMs > 0f ? shot.reactionMs : clickIntervalMs,
                    shotMs = clickIntervalMs > 0f ? clickIntervalMs : shot.shotMs,
                    shotIntervalMs = clickIntervalMs,
                    targetDistanceR = corridor != null
                        ? corridor.straightDistance / Mathf.Max(0.0001f, radius) : 0f,
                    primaryMovementMs = phase.x,
                    correctionMs = phase.y,
                    clickDwellMs = phase.z,
                    movementOnsetTime = phase.w,
                    movementQuadrant = shot.movementQuadrant,
                    pathEfficiency = corridor != null ? corridor.efficiency : 0f,
                    meanDeviationRatio = corridor != null ? corridor.meanAbsDeviationRatio : 0f,
                    maxDeviationRatio = corridor != null ? corridor.maxAbsDeviationRatio : 0f,
                    reverseRatio = corridor != null ? corridor.reverseRatio : 0f,
                    reverseEpisodes = corridor != null ? corridor.reverseEpisodeCount : 0,
                    moveAngleDegrees = angle,
                    adjCount = 0,
                    oobCount = !shot.hit && !shot.missInsideOuterCapture ? 1 : 0,
                    samples = samples,
                    candidates = BuildCandidates(shot)
                });
            }

            calibration.LoadSession(data);
            return calibration;
        }
        private static Vector4 ComputePhase(
            AimTelemetry.Session session, AimTelemetry.ShotEvent shot, int index)
        {
            if (session == null || shot == null) return Vector4.zero;
            var prevClick = index > 0 && session.shots.Count > index
                ? session.shots[index - 1].time : 0f;
            var t3 = shot.time;
            var onset = shot.movementOnsetTime;
            if (onset <= 0f && prevClick > 0f)
            {
                for (var i = 0; i < session.mouseSamples.Count; i++)
                {
                    var sm = session.mouseSamples[i];
                    if (sm.time <= prevClick + 0.005f) continue;
                    if (Mathf.Abs(sm.mouseDX) + Mathf.Abs(sm.mouseDY) > 0.01f)
                    { onset = sm.time; break; }
                }
            }
            var enter = shot.targetEnterTime;
            if (enter <= 0f)
            {
                var last = -1;
                for (var i = 0; i < session.mouseSamples.Count; i++)
                    if (session.mouseSamples[i].time <= t3 && session.mouseSamples[i].inHitZone)
                        last = i;
                if (last >= 0)
                {
                    var first = last;
                    while (first > 0 && session.mouseSamples[first - 1].inHitZone) first--;
                    enter = session.mouseSamples[first].time;
                }
            }
            var primary = 0f;
            if (onset > 0f)
            {
                var peak = 0f; var peakTime = onset;
                for (var i = 0; i < session.mouseSamples.Count; i++)
                {
                    var sm = session.mouseSamples[i];
                    if (sm.time < onset || sm.time > t3) continue;
                    if (sm.speedDegPerSec > peak) { peak = sm.speedDegPerSec; peakTime = sm.time; }
                }
                var end = t3;
                for (var i = 0; i < session.mouseSamples.Count; i++)
                {
                    var sm = session.mouseSamples[i];
                    if (sm.time <= peakTime) continue;
                    if (sm.speedDegPerSec < peak * 0.1f) { end = sm.time; break; }
                }
                primary = Mathf.Max(0f, (end - onset) * 1000f);
            }
            var dwell = enter > 0f ? Mathf.Max(0f, (t3 - enter) * 1000f) : 0f;
            var correction = enter > 0f && onset > 0f
                ? Mathf.Max(0f, (enter - (onset + primary * 0.001f)) * 1000f) : 0f;
            return new Vector4(primary, correction, dwell, onset);
        }

        private static List<DpiCalibration.TrialCandidate> BuildCandidates(AimTelemetry.ShotEvent shot)
        {
            var result = new List<DpiCalibration.TrialCandidate>();
            if (shot == null || shot.candidates == null) return result;
            for (var i = 0; i < shot.candidates.Count; i++)
            {
                var c = shot.candidates[i];
                result.Add(new DpiCalibration.TrialCandidate
                {
                    id = c.id, x = c.x, y = c.y, radius = c.radius,
                    distance = c.distance, directionDegrees = c.directionDegrees,
                    chosen = c.chosen
                });
            }
            return result;
        }

    }
}
