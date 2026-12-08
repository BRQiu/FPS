using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace SixTargets
{
    /// <summary>
    /// Per-round analysis data:
    /// - exact hit point on the ball (radius R)
    /// - near-miss point inside the 3R capture ring
    /// - every mouse/aim sample
    /// - corridor evaluation between consecutive hits (width = 2 * ball diameter = 4R)
    /// </summary>
    public sealed class AimTelemetry
    {
        [Serializable]
        public sealed class TargetSnapshot
        {
            public int id;
            public float x;
            public float y;
            public float radius;
            public float born;
        }

        [Serializable]
        public sealed class MouseSample
        {
            public int index;
            public float time;
            public float yaw;
            public float pitch;
            public float mouseDX;
            public float mouseDY;
            public bool validAim;
            public float aimX;
            public float aimY;

            // Zone tags: red = ball, grey = 3R miss ring, brown = hit-to-hit corridor.
            public int nearestTargetId;
            public float distanceToTarget;
            public float distanceNormalized;
            public bool inHitZone;
            public bool inMissZone;
            public bool inCorridor;
            public int corridorIndex;
            public bool isShotSample;
            public int shotIndex;

            // Instantaneous speed at this sample.
            public float speedWorld;
            public float speedDegPerSec;
            public float speedMouse;

            // A->B baseline geometry. Offset is signed: +left, -right.
            public float baselineOffset;
            public float baselineOffsetRatio;
            public float alongProgress;
            public float alongDelta;
            public bool isReverse;
            public int reverseEpisodeIndex;
            public string reverseOctant;
            public float reverseAngleDegrees;
        }

        [Serializable]
        public sealed class TargetCandidate
        {
            public int id;
            public float x;
            public float y;
            public float radius;
            public float distance;
            public float directionDegrees;
            public bool chosen;
            public float born;
        }

        [Serializable]
        public sealed class ShotEvent
        {
            public int index;
            public float time;
            public bool validAim;
            public bool hit;
            public string result;
            public float aimX;
            public float aimY;
            public int targetId;
            public float targetX;
            public float targetY;
            public float offsetX;
            public float offsetY;
            public float offsetNormalized;
            public float hitAngleDegrees;
            public string hitPart;
            public int nearestTargetId;
            public float nearestDistance;
            public float nearestDistanceNormalized;
            public bool missInsideOuterCapture;
            public float outerCaptureRadius;

            // Directional near-miss classification, relative to the last hit A
            // and the target B that owns the grey ring.
            public int fromTargetId;
            public float fromX;
            public float fromY;
            public float moveX;
            public float moveY;
            public string missAxis;
            public string missSide;
            public string missQuadrant;
            public string horizontalPull;
            public string verticalPull;
            public string shortLong;

            // Movement-relative frame: forward = A -> B, lateral = left of forward.
            public float alongError;
            public float lateralError;
            public float alongRatio;
            public float lateralRatio;
            public string alongPull;
            public string lateralPull;
            public string missSector;
            public string relativeQuadrant;
            public string movementOctant;
            public float movementAngleDegrees;
            public string movementQuadrant;
            public string movementAngleSource;
            public float reactionMs;
            public float shotMs;
            public int chosenTargetId;
            public float clickTime;
            public float previousClickTime;
            public float movementOnsetTime;
            public float targetBornTime;
            public float targetEnterTime;
            public int intendedTargetId;
            public float intentConfidence;
            public string layoutId;
            public int layoutCount;
            public float previousMovementAngle;
            public float previousMovementDistance;
            public List<TargetCandidate> candidates = new List<TargetCandidate>();
        }

        [Serializable]
        public sealed class ReverseEpisode
        {
            public int index;
            public int startSample;
            public int endSample;
            public float startTime;
            public float endTime;
            public float duration;
            public float reverseDistance;
            public float pathLength;
            public float meanSpeed;
            public float maxSpeed;
            public float startX;
            public float startY;
            public float endX;
            public float endY;
            public string reverseOctant;
            public float reverseAngleDegrees;
        }

        [Serializable]
        public sealed class CorridorSegment
        {
            public int fromShotIndex;
            public int toShotIndex;
            public int fromTargetId;
            public int toTargetId;
            public float fromX;
            public float fromY;
            public float toX;
            public float toY;
            public float width;
            public float halfWidth;
            public float fromShotTime;
            public float toShotTime;
            public float duration;
            public int sampleStart;
            public int sampleEnd;
            public int validSamples;
            public int insideSamples;
            public float maxDeviation;
            public float insideRatio;
            public bool staysInside;
            public float pathLength;
            public float straightDistance;
            public float efficiency;
            public float meanSpeedWorld;
            public float maxSpeedWorld;
            public float p95SpeedWorld;
            public float meanSpeedDeg;
            public float maxSpeedDeg;

            // Deviation from the green A->B baseline.
            public float meanAbsDeviation;
            public float rmsDeviation;
            public float meanAbsDeviationRatio;
            public float maxAbsDeviationRatio;

            // Reverse (backward-along-A->B) micro-adjustments.
            public int reverseSampleCount;
            public int reverseEpisodeCount;
            public float reverseDistance;
            public float reverseRatio;
            public float reverseMaxSpeed;
            public string movementOctant;
            public float movementAngleDegrees;
            public string reverseOctant;
            public float reverseAngleDegrees;
            public List<ReverseEpisode> reverseEpisodes = new List<ReverseEpisode>();
        }

        [Serializable]
        public sealed class Session
        {
            public string schema = "six-targets/telemetry/v2";
            public string sessionId;
            public string startedAtUtc;
            public string endedAtUtc;
            public bool completed;
            public float durationSeconds;
            public float sensitivity;
            public float horizontalFov;
            public float targetRadius;
            public float outerCaptureRadius;
            public float corridorWidth;
            public int dpi;
            public string dpiSource;
            public string mode;
            public string agentVersion;
            public int totalShots;
            public int totalHits;
            public float accuracy;
            public int score;
            public int maxCombo;
            public string rank;
            public int redSamples;
            public int greySamples;
            public int brownSamples;
            public float greyMeanSpeedWorld;
            public float greyMaxSpeedWorld;
            public float greyP95SpeedWorld;
            public float greyMeanSpeedDeg;
            public float greyMaxSpeedDeg;
            public List<TargetSnapshot> targets = new List<TargetSnapshot>();
            public List<ShotEvent> shots = new List<ShotEvent>();
            public List<MouseSample> mouseSamples = new List<MouseSample>();
            public List<CorridorSegment> corridors = new List<CorridorSegment>();
        }

        private Session _session;
        private int _lastHitSampleIndex;
        private int _lastHitTargetId;
        private int _lastHitShotIndex;
        private float _lastHitTime;
        private Vector2 _lastHitCenter;
        private bool _hasLastHit;
        private Vector2 _lastShotCenter;
        private bool _hasLastShotCenter;
        private float _lastShotAngle;
        private bool _hasLastShotAngle;
        private float _lastShotAmplitude;
        private bool _hasLastShotAmplitude;
        private float _lastShotTime;
        private bool _hasLastShotTime;

        public Session Data => _session;
        public bool IsActive => _session != null;
        public int ShotCount => _session != null ? _session.shots.Count : 0;
        public int SampleCount => _session != null ? _session.mouseSamples.Count : 0;
        public int CorridorCount => _session != null ? _session.corridors.Count : 0;
        public string LastDataPath { get; private set; } = string.Empty;

        public void LoadSession(Session session)
        {
            _session = session;
        }

        public static int EstimateSystemDpi(float sensitivity)
        {
            if (sensitivity <= 0.0001f) return 0;
            return Mathf.RoundToInt(914.4f / (0.07f * sensitivity * 50f));
        }

        public void BeginSession(
            List<TargetOrb> targets,
            float sensitivity,
            float horizontalFov,
            float targetRadius,
            int dpi = 0,
            string dpiSource = "sensitivity-estimated",
            string mode = "normal",
            string agentVersion = "")
        {
            var now = DateTime.UtcNow;
            _session = new Session
            {
                sessionId = now.ToString("yyyyMMdd_HHmmss_fff"),
                startedAtUtc = now.ToString("o"),
                durationSeconds = SixTargetsGame.GameDuration,
                sensitivity = sensitivity,
                horizontalFov = horizontalFov,
                targetRadius = targetRadius,
                dpi = dpi > 0 ? dpi : EstimateSystemDpi(sensitivity),
                dpiSource = dpi > 0 ? dpiSource : "system-sensitivity",
                mode = mode,
                agentVersion = agentVersion,
                outerCaptureRadius = targetRadius * 3f,
                corridorWidth = targetRadius * 4f
            };

            for (var i = 0; i < targets.Count; i++)
            {
                var target = targets[i];
                if (target == null)
                {
                    continue;
                }

                var center = target.PlanePosition;
                _session.targets.Add(new TargetSnapshot
                {
                    id = target.Id,
                    x = center.x,
                    y = center.y,
                    radius = target.Radius
                });
            }

            _lastHitSampleIndex = 0;
            _lastHitTargetId = 0;
            _lastHitShotIndex = 0;
            _lastHitTime = 0f;
            _lastHitCenter = Vector2.zero;
            _hasLastHit = false;
            _lastShotCenter = Vector2.zero;
            _hasLastShotCenter = false;
            _lastShotAngle = 0f;
            _hasLastShotAngle = false;
            _lastShotAmplitude = 0f;
            _hasLastShotAmplitude = false;
            _lastShotTime = 0f;
            _hasLastShotTime = false;
            LastDataPath = string.Empty;
        }

        public void RecordMouse(
            float time,
            float yaw,
            float pitch,
            float mouseDX,
            float mouseDY,
            Vector2 aim,
            bool validAim,
            List<TargetOrb> targets,
            int shotIndex = 0)
        {
            if (_session == null)
            {
                return;
            }

            var sample = new MouseSample
            {
                index = _session.mouseSamples.Count,
                time = time,
                yaw = yaw,
                pitch = pitch,
                mouseDX = mouseDX,
                mouseDY = mouseDY,
                validAim = validAim,
                aimX = validAim ? aim.x : 0f,
                aimY = validAim ? aim.y : 0f,
                nearestTargetId = -1,
                corridorIndex = -1,
                isShotSample = shotIndex > 0,
                shotIndex = shotIndex
            };

            if (validAim && targets != null)
            {
                TargetOrb nearest = null;
                var nearestDistance = float.MaxValue;
                for (var i = 0; i < targets.Count; i++)
                {
                    var target = targets[i];
                    if (target == null)
                    {
                        continue;
                    }

                    var distance = Vector2.Distance(aim, target.PlanePosition);
                    if (distance < nearestDistance)
                    {
                        nearest = target;
                        nearestDistance = distance;
                    }
                }

                if (nearest != null)
                {
                    sample.nearestTargetId = nearest.Id;
                    sample.distanceToTarget = nearestDistance;
                    sample.distanceNormalized = nearestDistance / Mathf.Max(0.0001f, nearest.Radius);
                    sample.inHitZone = nearestDistance <= nearest.Radius;
                    sample.inMissZone = !sample.inHitZone &&
                                        nearestDistance <= _session.outerCaptureRadius;
                }
            }

            if (_session.mouseSamples.Count > 0)
            {
                var previous = _session.mouseSamples[_session.mouseSamples.Count - 1];
                var dt = time - previous.time;
                if (dt > 0.0001f)
                {
                    sample.speedMouse = Mathf.Sqrt(
                        mouseDX * mouseDX + mouseDY * mouseDY) / dt;
                    var deltaYaw = Mathf.DeltaAngle(previous.yaw, yaw);
                    var deltaPitch = pitch - previous.pitch;
                    sample.speedDegPerSec = Mathf.Sqrt(
                        deltaYaw * deltaYaw + deltaPitch * deltaPitch) / dt;

                    if (validAim && previous.validAim)
                    {
                        var previousAim = new Vector2(previous.aimX, previous.aimY);
                        sample.speedWorld = Vector2.Distance(previousAim, aim) / dt;
                    }
                }
            }

            _session.mouseSamples.Add(sample);
        }

        public void RecordShot(
            int shotIndex,
            float time,
            bool validAim,
            Vector2 aim,
            TargetOrb hitTarget,
            TargetOrb nearestTarget,
            float nearestDistance,
            List<TargetOrb> candidates = null,
            float reactionMs = 0f,
            float shotMs = 0f)
        {
            if (_session == null)
            {
                return;
            }

            // Project definition:
            // reaction = previous click -> next movement onset (t5 - t3).
            // Target respawn delay t4 - t3 is treated as negligible.
            var previousClick = _hasLastShotTime ? _lastShotTime : 0f;
            var onset = 0f;
            if (_hasLastShotTime)
            {
                for (var s = 0; s < _session.mouseSamples.Count; s++)
                {
                    var sample = _session.mouseSamples[s];
                    if (sample.time <= previousClick + 0.005f) continue;
                    if (Mathf.Abs(sample.mouseDX) + Mathf.Abs(sample.mouseDY) > 0.01f)
                    {
                        onset = sample.time;
                        break;
                    }
                }
            }
            reactionMs = onset > previousClick
                ? Mathf.Max(0f, (onset - previousClick) * 1000f)
                : 0f;
            shotMs = reactionMs;
            _lastShotTime = time;
            _hasLastShotTime = true;

            var radius = _session.targetRadius;
            var shot = new ShotEvent
            {
                index = shotIndex,
                time = time,
                validAim = validAim,
                hit = hitTarget != null,
                aimX = validAim ? aim.x : 0f,
                aimY = validAim ? aim.y : 0f,
                outerCaptureRadius = _session.outerCaptureRadius,
                reactionMs = reactionMs,
                shotMs = shotMs,
                chosenTargetId = hitTarget != null ? hitTarget.Id : 0,
                clickTime = time,
                previousClickTime = previousClick,
                movementOnsetTime = onset,
                targetBornTime = (hitTarget != null ? hitTarget : nearestTarget) != null
                    ? (hitTarget != null ? hitTarget : nearestTarget).Born : 0f,
                intendedTargetId = (hitTarget != null ? hitTarget : nearestTarget) != null
                    ? (hitTarget != null ? hitTarget : nearestTarget).Id : 0,
                intentConfidence = hitTarget != null ? 1f :
                    Mathf.Clamp01(1f - nearestDistance / Mathf.Max(0.0001f, _session.targetRadius * 4f)),
                layoutId = LayoutId(candidates),
                layoutCount = candidates != null ? candidates.Count : 0,
                previousMovementAngle = _hasLastShotAngle ? _lastShotAngle : 0f,
                previousMovementDistance = _hasLastShotAmplitude
                    ? _lastShotAmplitude / Mathf.Max(0.0001f, _session.targetRadius)
                    : 0f
            };

            var previousCenter = _lastShotCenter;
            var hasPreviousCenter = _hasLastShotCenter;
            var shotCenter = hitTarget != null
                ? hitTarget.PlanePosition
                : nearestTarget != null ? nearestTarget.PlanePosition : Vector2.zero;
            if ((hitTarget != null || nearestTarget != null) && !hasPreviousCenter)
            {
                // The first shot has no previous target. Its direction is the
                // vector from the screen center to the first target.
                if (shotCenter.magnitude > MovementEpsilon)
                {
                    var firstAngle = Mathf.Atan2(shotCenter.y, shotCenter.x) * Mathf.Rad2Deg;
                    if (firstAngle < 0f) firstAngle += 360f;
                    shot.movementAngleDegrees = firstAngle;
                    shot.movementOctant = OctantName(firstAngle);
                    shot.movementQuadrant = QuadrantName(firstAngle);
                    shot.movementAngleSource = "first-target";
                    _lastShotAngle = firstAngle;
                    _hasLastShotAngle = true;
                }
            }
            else if ((hitTarget != null || nearestTarget != null) && hasPreviousCenter)
            {
                var move = shotCenter - previousCenter;
                if (move.magnitude > MovementEpsilon)
                {
                    var angle = Mathf.Atan2(move.y, move.x) * Mathf.Rad2Deg;
                    if (angle < 0f) angle += 360f;
                    shot.movementAngleDegrees = angle;
                    shot.movementOctant = OctantName(angle);
                    shot.movementQuadrant = QuadrantName(angle);
                    shot.movementAngleSource = "target-sequence";
                    _lastShotAngle = angle;
                    _hasLastShotAngle = true;
                }
            }

            if ((hitTarget != null || nearestTarget != null) &&
                string.IsNullOrEmpty(shot.movementQuadrant) && _hasLastShotAngle)
            {
                shot.movementAngleDegrees = _lastShotAngle;
                shot.movementOctant = OctantName(_lastShotAngle);
                shot.movementQuadrant = QuadrantName(_lastShotAngle);
                shot.movementAngleSource = "last-known";
            }

            if (hitTarget != null || nearestTarget != null)
            {
                _lastShotCenter = shotCenter;
                _hasLastShotCenter = true;
            }

            if (hitTarget != null)
            {
                var center = hitTarget.PlanePosition;
                var offset = aim - center;
                var distance = offset.magnitude;
                shot.result = "hit";
                shot.targetId = hitTarget.Id;
                shot.targetX = center.x;
                shot.targetY = center.y;
                shot.offsetX = offset.x;
                shot.offsetY = offset.y;
                shot.offsetNormalized = distance / radius;
                shot.hitAngleDegrees = Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg;
                shot.hitPart = distance <= radius * 0.3333f
                    ? "center"
                    : distance <= radius * 0.6666f
                        ? "middle"
                        : "edge";
                shot.nearestTargetId = hitTarget.Id;
                shot.nearestDistance = distance;
                shot.nearestDistanceNormalized = distance / radius;
            }
            else
            {
                var insideOuter = validAim && nearestTarget != null &&
                                  nearestDistance <= _session.outerCaptureRadius;
                shot.result = insideOuter ? "miss-near" : "miss-far";
                shot.missInsideOuterCapture = insideOuter;

                if (nearestTarget != null)
                {
                    var center = nearestTarget.PlanePosition;
                    var offset = aim - center;
                    shot.targetId = nearestTarget.Id;
                    shot.targetX = center.x;
                    shot.targetY = center.y;
                    shot.offsetX = offset.x;
                    shot.offsetY = offset.y;
                    shot.offsetNormalized = nearestDistance / radius;
                    shot.hitAngleDegrees = Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg;
                    shot.nearestTargetId = nearestTarget.Id;
                    shot.nearestDistance = nearestDistance;
                    shot.nearestDistanceNormalized = nearestDistance / radius;

                    if (insideOuter)
                    {
                        ClassifyNearMiss(shot, center, offset);
                    }
                }
            }

            var origin = hasPreviousCenter ? previousCenter : Vector2.zero;
            if (candidates != null)
            {
                for (var i = 0; i < candidates.Count; i++)
                {
                    var target = candidates[i];
                    if (target == null) continue;
                    var point = target.PlanePosition;
                    var delta = point - origin;
                    shot.candidates.Add(new TargetCandidate
                    {
                        id = target.Id,
                        x = point.x,
                        y = point.y,
                        radius = target.Radius,
                        distance = delta.magnitude / Mathf.Max(0.0001f, _session.targetRadius),
                        directionDegrees = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg,
                        chosen = hitTarget != null && target.Id == hitTarget.Id,
                        born = target.Born
                    });
                }
            }

            var chosenOrb = hitTarget != null ? hitTarget : nearestTarget;
            if (chosenOrb != null)
            {
                var born = chosenOrb.Born;
                for (var s = 0; s < _session.mouseSamples.Count; s++)
                {
                    var sample = _session.mouseSamples[s];
                    if (sample.time >= born && sample.nearestTargetId == chosenOrb.Id && sample.inHitZone)
                    {
                        shot.targetEnterTime = sample.time;
                        break;
                    }
                }
            }

            _session.shots.Add(shot);
            _lastShotCenter = shotCenter;
            _hasLastShotCenter = hitTarget != null || nearestTarget != null;
            _lastShotAmplitude = hasPreviousCenter ? (shotCenter - previousCenter).magnitude : 0f;
            _hasLastShotAmplitude = hasPreviousCenter;
        }

        private static string LayoutId(List<TargetOrb> targets)
        {
            if (targets == null || targets.Count == 0) return "none";
            uint hash = 2166136261u;
            for (var i = 0; i < targets.Count; i++)
            {
                var target = targets[i];
                if (target == null) continue;
                var p = target.PlanePosition;
                var text = target.Id + ":" + Mathf.RoundToInt(p.x * 100f) + ":" +
                           Mathf.RoundToInt(p.y * 100f) + ";";
                for (var c = 0; c < text.Length; c++)
                    hash = (hash ^ text[c]) * 16777619u;
            }
            return hash.ToString("x8");
        }

        private const float MovementEpsilon = 0.0001f;
        private const float PullThresholdRatio = 0.05f;

        private void ClassifyNearMiss(ShotEvent shot, Vector2 targetCenter, Vector2 offset)
        {
            ResetDirectionalFields(shot);
            if (!_hasLastHit) return;

            var move = targetCenter - _lastHitCenter;
            var movementLength = move.magnitude;
            if (movementLength <= MovementEpsilon) return;

            shot.fromTargetId = _lastHitTargetId;
            shot.fromX = _lastHitCenter.x;
            shot.fromY = _lastHitCenter.y;
            shot.moveX = move.x;
            shot.moveY = move.y;

            var forward = move / movementLength;
            var left = new Vector2(-forward.y, forward.x);
            var radius = _session.targetRadius;
            var threshold = radius * PullThresholdRatio;

            ClassifyRelativeToMovement(shot, offset, forward, left, radius, threshold);
            ClassifyScreenAxis(shot, offset, threshold);
            ClassifyMovementPull(shot, move, offset, threshold);

            // Movement-relative short/over is the primary value.
            shot.shortLong = shot.alongPull;
        }

        private static void ResetDirectionalFields(ShotEvent shot)
        {
            shot.missSide = "none";
            shot.missAxis = "none";
            shot.missQuadrant = "none";
            shot.horizontalPull = "none";
            shot.verticalPull = "none";
            shot.shortLong = "none";
            shot.alongPull = "none";
            shot.lateralPull = "none";
            shot.missSector = "none";
            shot.relativeQuadrant = "none";
            shot.movementOctant = "none";
        }

        private static void ClassifyRelativeToMovement(
            ShotEvent shot, Vector2 offset, Vector2 forward, Vector2 left,
            float radius, float threshold)
        {
            var along = Vector2.Dot(offset, forward);
            var lateral = Vector2.Dot(offset, left);
            shot.alongError = along;
            shot.lateralError = lateral;
            shot.alongRatio = along / radius;
            shot.lateralRatio = lateral / radius;

            var angle = Mathf.Atan2(forward.y, forward.x) * Mathf.Rad2Deg;
            if (angle < 0f) angle += 360f;
            shot.movementAngleDegrees = angle;
            shot.movementOctant = OctantName(angle);
            shot.movementQuadrant = QuadrantName(angle);
            shot.movementAngleSource = "last-hit";

            shot.alongPull = along > threshold ? "over" : along < -threshold ? "short" : "none";
            shot.lateralPull = lateral > threshold ? "left" : lateral < -threshold ? "right" : "none";

            if (Mathf.Abs(along) >= Mathf.Abs(lateral))
            {
                shot.missSector = shot.alongPull == "none"
                    ? "none"
                    : shot.alongPull == "over" ? "over" : "short";
            }
            else
            {
                shot.missSector = shot.lateralPull;
            }

            var frontBack = along > threshold ? "front" : along < -threshold ? "back" : "center";
            var leftRight = lateral > threshold ? "left" : lateral < -threshold ? "right" : "center";
            shot.relativeQuadrant = frontBack + "-" + leftRight;
        }

        private static void ClassifyScreenAxis(ShotEvent shot, Vector2 offset, float threshold)
        {
            var absX = Mathf.Abs(offset.x);
            var absY = Mathf.Abs(offset.y);
            if (absX >= absY)
            {
                shot.missAxis = "horizontal";
                shot.missSide = offset.x < 0f ? "left" : "right";
            }
            else
            {
                shot.missAxis = "vertical";
                shot.missSide = offset.y > 0f ? "up" : "down";
            }

            var horizontal = offset.x < -threshold
                ? "left"
                : offset.x > threshold ? "right" : "center";
            var vertical = offset.y > threshold
                ? "top"
                : offset.y < -threshold ? "bottom" : "center";
            shot.missQuadrant = vertical + "-" + horizontal;
        }

        private static void ClassifyMovementPull(
            ShotEvent shot, Vector2 move, Vector2 offset, float threshold)
        {
            var absX = Mathf.Abs(offset.x);
            var absY = Mathf.Abs(offset.y);

            if (Mathf.Abs(move.x) > threshold && absX > threshold)
            {
                shot.horizontalPull = move.x > 0f
                    ? (offset.x < 0f ? "short" : "over")
                    : (offset.x > 0f ? "short" : "over");
            }

            if (Mathf.Abs(move.y) > threshold && absY > threshold)
            {
                shot.verticalPull = move.y < 0f
                    ? (offset.y > 0f ? "short" : "over")
                    : (offset.y < 0f ? "short" : "over");
            }
        }

        private static string QuadrantName(float angle)
        {
            var a = angle % 360f;
            if (a < 0f) a += 360f;
            if (a < 90f) return "Q0_right_up";
            if (a < 180f) return "Q1_left_up";
            if (a < 270f) return "Q2_left_down";
            return "Q3_right_down";
        }

        private static string OctantName(float angle)
        {
            var index = Mathf.RoundToInt(angle / 45f) % 8;
            switch (index)
            {
                case 0: return "E";
                case 1: return "NE";
                case 2: return "N";
                case 3: return "NW";
                case 4: return "W";
                case 5: return "SW";
                case 6: return "S";
                default: return "SE";
            }
        }

        public void RecordHitCorridor(int shotIndex, TargetOrb target, float shotTime)
        {
            if (_session == null || target == null)
            {
                return;
            }

            var center = target.PlanePosition;
            var hitSampleIndex = Mathf.Max(0, _session.mouseSamples.Count - 1);
            if (!_hasLastHit)
            {
                _lastHitTargetId = target.Id;
                _lastHitCenter = center;
                _lastHitSampleIndex = hitSampleIndex;
                _lastHitShotIndex = shotIndex;
                _lastHitTime = shotTime;
                _hasLastHit = true;
                return;
            }

            var startIndex = Mathf.Clamp(_lastHitSampleIndex, 0, hitSampleIndex);
            var endIndex = hitSampleIndex;
            var segment = new CorridorSegment
            {
                fromShotIndex = _lastHitShotIndex,
                toShotIndex = shotIndex,
                fromTargetId = _lastHitTargetId,
                toTargetId = target.Id,
                fromX = _lastHitCenter.x,
                fromY = _lastHitCenter.y,
                toX = center.x,
                toY = center.y,
                width = _session.corridorWidth,
                halfWidth = _session.corridorWidth * 0.5f,
                fromShotTime = _lastHitTime,
                toShotTime = shotTime,
                duration = Mathf.Max(0f, shotTime - _lastHitTime),
                sampleStart = startIndex,
                sampleEnd = endIndex
            };

            EvaluateCorridor(segment);
            _session.corridors.Add(segment);

            _lastHitTargetId = target.Id;
            _lastHitCenter = center;
            _lastHitSampleIndex = hitSampleIndex;
            _lastHitShotIndex = shotIndex;
            _lastHitTime = shotTime;
        }

        public void CompleteAndSave(
            int score,
            int hits,
            int shots,
            int maxCombo,
            float accuracy,
            string rank)
        {
            if (_session == null)
            {
                return;
            }

            _session.completed = true;
            _session.endedAtUtc = DateTime.UtcNow.ToString("o");
            _session.score = score;
            _session.totalHits = hits;
            _session.totalShots = shots;
            _session.maxCombo = maxCombo;
            _session.accuracy = accuracy;
            _session.rank = rank;
            ComputeZoneStats();

            try
            {
                var directory = UserManager.DataDirectory;
                Directory.CreateDirectory(directory);
                var path = Path.Combine(directory, "aim_session_" + _session.sessionId + ".json");
                File.WriteAllText(path, JsonUtility.ToJson(_session, true),
                    new UTF8Encoding(false));
                LastDataPath = path;
                Debug.Log("Aim telemetry saved: " + path);
            }
            catch (Exception exception)
            {
                Debug.LogError("Aim telemetry save failed: " + exception);
            }
        }

        private void EvaluateCorridor(CorridorSegment segment)
        {
            var a = new Vector2(segment.fromX, segment.fromY);
            var b = new Vector2(segment.toX, segment.toY);
            var delta = b - a;
            var straight = delta.magnitude;
            var forward = straight > 0.0001f ? delta / straight : Vector2.right;
            var left = new Vector2(-forward.y, forward.x);
            var movementAngle = Mathf.Atan2(forward.y, forward.x) * Mathf.Rad2Deg;
            if (movementAngle < 0f)
            {
                movementAngle += 360f;
            }

            var reverseAngle = movementAngle + 180f;
            if (reverseAngle >= 360f)
            {
                reverseAngle -= 360f;
            }

            segment.movementAngleDegrees = movementAngle;
            segment.movementOctant = OctantName(movementAngle);
            segment.reverseAngleDegrees = reverseAngle;
            segment.reverseOctant = OctantName(reverseAngle);

            var radius = _session.targetRadius;
            var stepThreshold = radius * 0.08f;
            var episodeThreshold = radius * 0.5f;

            var pathLength = 0f;
            var maxDeviation = 0f;
            var sumAbsDeviation = 0f;
            var sumSqDeviation = 0f;
            var insideCount = 0;
            var validCount = 0;
            var reverseSampleCount = 0;
            var previous = Vector2.zero;
            var previousIndex = -1;
            var hasPrevious = false;
            var insideWorldSpeeds = new List<float>();
            var insideDegSpeeds = new List<float>();
            ReverseEpisode currentEpisode = null;

            for (var i = segment.sampleStart; i <= segment.sampleEnd; i++)
            {
                if (i < 0 || i >= _session.mouseSamples.Count)
                {
                    continue;
                }

                var sample = _session.mouseSamples[i];
                if (!sample.validAim)
                {
                    continue;
                }

                var point = new Vector2(sample.aimX, sample.aimY);
                var relative = point - a;
                var along = Vector2.Dot(relative, forward);
                var lateral = Vector2.Dot(relative, left);
                var deviation = Mathf.Abs(lateral);
                sample.baselineOffset = lateral;
                sample.baselineOffsetRatio = lateral / radius;
                sample.alongProgress = straight > 0.0001f
                    ? Mathf.Clamp01(along / straight)
                    : 0f;
                sample.alongDelta = 0f;
                sample.isReverse = false;
                sample.reverseEpisodeIndex = -1;
                sample.reverseOctant = "none";
                sample.reverseAngleDegrees = 0f;

                maxDeviation = Mathf.Max(maxDeviation, deviation);
                sumAbsDeviation += deviation;
                sumSqDeviation += deviation * deviation;
                validCount++;

                if (deviation <= segment.halfWidth)
                {
                    insideCount++;
                    sample.inCorridor = true;
                    sample.corridorIndex = _session.corridors.Count;
                    insideWorldSpeeds.Add(sample.speedWorld);
                    insideDegSpeeds.Add(sample.speedDegPerSec);
                }

                if (hasPrevious)
                {
                    var step = Vector2.Distance(previous, point);
                    pathLength += step;
                    var deltaAlong = Vector2.Dot(point - previous, forward);
                    sample.alongDelta = deltaAlong;

                    if (deltaAlong < -stepThreshold)
                    {
                        sample.isReverse = true;
                        reverseSampleCount++;
                        var stepVector = point - previous;
                        var stepAngle = Mathf.Atan2(stepVector.y, stepVector.x) * Mathf.Rad2Deg;
                        if (stepAngle < 0f)
                        {
                            stepAngle += 360f;
                        }

                        sample.reverseAngleDegrees = stepAngle;
                        sample.reverseOctant = OctantName(stepAngle);
                        if (currentEpisode == null)
                        {
                            currentEpisode = new ReverseEpisode
                            {
                                startSample = previousIndex,
                                startTime = _session.mouseSamples[previousIndex].time,
                                startX = previous.x,
                                startY = previous.y
                            };
                        }

                        currentEpisode.endSample = i;
                        currentEpisode.endTime = sample.time;
                        currentEpisode.endX = point.x;
                        currentEpisode.endY = point.y;
                        currentEpisode.reverseDistance += -deltaAlong;
                        currentEpisode.pathLength += step;
                    }
                    else if (currentEpisode != null)
                    {
                        CommitReverseEpisode(segment, currentEpisode, episodeThreshold);
                        currentEpisode = null;
                    }
                }

                previous = point;
                previousIndex = i;
                hasPrevious = true;
            }

            if (currentEpisode != null)
            {
                CommitReverseEpisode(segment, currentEpisode, episodeThreshold);
            }

            segment.validSamples = validCount;
            segment.insideSamples = insideCount;
            segment.maxDeviation = maxDeviation;
            segment.insideRatio = validCount > 0 ? (float)insideCount / validCount : 0f;
            segment.staysInside = validCount > 0 && insideCount == validCount;
            segment.pathLength = pathLength;
            segment.straightDistance = straight;
            segment.efficiency = pathLength > 0.0001f
                ? Mathf.Clamp01(straight / pathLength)
                : 0f;
            segment.meanAbsDeviation = validCount > 0 ? sumAbsDeviation / validCount : 0f;
            segment.rmsDeviation = validCount > 0
                ? Mathf.Sqrt(sumSqDeviation / validCount)
                : 0f;
            segment.meanAbsDeviationRatio = segment.meanAbsDeviation / radius;
            segment.maxAbsDeviationRatio = segment.maxDeviation / radius;
            segment.reverseSampleCount = reverseSampleCount;

            var reverseDistance = 0f;
            var reverseMaxSpeed = 0f;
            for (var i = 0; i < segment.reverseEpisodes.Count; i++)
            {
                reverseDistance += segment.reverseEpisodes[i].reverseDistance;
                reverseMaxSpeed = Mathf.Max(reverseMaxSpeed, segment.reverseEpisodes[i].maxSpeed);
            }

            segment.reverseEpisodeCount = segment.reverseEpisodes.Count;
            segment.reverseDistance = reverseDistance;
            segment.reverseRatio = pathLength > 0.0001f
                ? Mathf.Clamp01(reverseDistance / pathLength)
                : 0f;
            segment.reverseMaxSpeed = reverseMaxSpeed;

            if (insideWorldSpeeds.Count > 0)
            {
                segment.meanSpeedWorld = Mean(insideWorldSpeeds);
                segment.maxSpeedWorld = Max(insideWorldSpeeds);
                segment.p95SpeedWorld = Percentile(insideWorldSpeeds, 0.95f);
                segment.meanSpeedDeg = Mean(insideDegSpeeds);
                segment.maxSpeedDeg = Max(insideDegSpeeds);
            }
        }

        private void CommitReverseEpisode(
            CorridorSegment segment,
            ReverseEpisode episode,
            float minDistance)
        {
            if (episode == null || episode.reverseDistance < minDistance)
            {
                return;
            }

            var speedSum = 0f;
            var speedCount = 0;
            var maxSpeed = 0f;
            for (var i = episode.startSample; i <= episode.endSample; i++)
            {
                if (i < 0 || i >= _session.mouseSamples.Count)
                {
                    continue;
                }

                var sample = _session.mouseSamples[i];
                if (!sample.validAim)
                {
                    continue;
                }

                speedSum += sample.speedWorld;
                speedCount++;
                maxSpeed = Mathf.Max(maxSpeed, sample.speedWorld);
            }

            episode.index = segment.reverseEpisodes.Count;
            episode.duration = Mathf.Max(0f, episode.endTime - episode.startTime);
            episode.meanSpeed = speedCount > 0 ? speedSum / speedCount : 0f;
            episode.maxSpeed = maxSpeed;

            var episodeVector = new Vector2(
                episode.endX - episode.startX,
                episode.endY - episode.startY);
            if (episodeVector.sqrMagnitude > 0.000001f)
            {
                var episodeAngle = Mathf.Atan2(episodeVector.y, episodeVector.x) * Mathf.Rad2Deg;
                if (episodeAngle < 0f)
                {
                    episodeAngle += 360f;
                }

                episode.reverseAngleDegrees = episodeAngle;
                episode.reverseOctant = OctantName(episodeAngle);
            }
            else
            {
                episode.reverseAngleDegrees = segment.reverseAngleDegrees;
                episode.reverseOctant = segment.reverseOctant;
            }

            segment.reverseEpisodes.Add(episode);

            for (var i = episode.startSample; i <= episode.endSample; i++)
            {
                if (i >= 0 && i < _session.mouseSamples.Count)
                {
                    _session.mouseSamples[i].reverseEpisodeIndex = episode.index;
                }
            }
        }

        private void ComputeZoneStats()
        {
            var greyWorld = new List<float>();
            var greyDeg = new List<float>();
            _session.redSamples = 0;
            _session.greySamples = 0;
            _session.brownSamples = 0;

            for (var i = 0; i < _session.mouseSamples.Count; i++)
            {
                var sample = _session.mouseSamples[i];
                if (sample.inHitZone)
                {
                    _session.redSamples++;
                }

                if (sample.inMissZone)
                {
                    _session.greySamples++;
                    if (sample.validAim)
                    {
                        greyWorld.Add(sample.speedWorld);
                        greyDeg.Add(sample.speedDegPerSec);
                    }
                }

                if (sample.inCorridor)
                {
                    _session.brownSamples++;
                }
            }

            if (greyWorld.Count > 0)
            {
                _session.greyMeanSpeedWorld = Mean(greyWorld);
                _session.greyMaxSpeedWorld = Max(greyWorld);
                _session.greyP95SpeedWorld = Percentile(greyWorld, 0.95f);
                _session.greyMeanSpeedDeg = Mean(greyDeg);
                _session.greyMaxSpeedDeg = Max(greyDeg);
            }
        }

        private static float Mean(List<float> values)
        {
            if (values.Count == 0)
            {
                return 0f;
            }

            var sum = 0f;
            for (var i = 0; i < values.Count; i++)
            {
                sum += values[i];
            }

            return sum / values.Count;
        }

        private static float Max(List<float> values)
        {
            var max = 0f;
            for (var i = 0; i < values.Count; i++)
            {
                max = Mathf.Max(max, values[i]);
            }

            return max;
        }

        private static float Percentile(List<float> values, float percentile)
        {
            if (values.Count == 0)
            {
                return 0f;
            }

            values.Sort();
            var index = Mathf.Clamp(
                Mathf.RoundToInt((values.Count - 1) * percentile), 0, values.Count - 1);
            return values[index];
        }

        private static float PointSegmentDistance(Vector2 point, Vector2 a, Vector2 b)
        {
            var ab = b - a;
            var lengthSquared = ab.sqrMagnitude;
            if (lengthSquared <= 0.000001f)
            {
                return Vector2.Distance(point, a);
            }

            var t = Mathf.Clamp01(Vector2.Dot(point - a, ab) / lengthSquared);
            return Vector2.Distance(point, a + ab * t);
        }
    }
}
