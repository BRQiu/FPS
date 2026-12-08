using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace SixTargets
{
    /// <summary>
    /// DPI calibration data and analysis. The protocol is fixed to a calibrated
    /// cm/360 so DPI changes require inverse sensitivity changes; only hardware
    /// DPI is being compared. SAT is an explicit proxy, not a claim of the full
    /// Frontiers FSA model.
    /// </summary>
    public sealed class DpiCalibration
    {

        [Serializable]
        public sealed class TrialSample
        {
            public float t;
            public float x;
            public float y;
        }

        [Serializable]
        public sealed class TrialCandidate
        {
            public int id;
            public float x;
            public float y;
            public float radius;
            public float distance;
            public float directionDegrees;
            public bool chosen;
        }

        public sealed class Trial
        {
            public int trialIndex;
            public int blockIndex;
            public int dpi;
            public float sensitivity;
            public float cm360;
            public float edpi;
            public string targetSize;
            public float targetRadius;
            public float spawnX;
            public float spawnY;
            public float shotX;
            public float shotY;
            public float offsetX;
            public float offsetY;
            public float errorR;
            public float signedError;
            public string underOver;
            public bool hit;
            public float reactionMs;
            public float shotMs;
            public float movementMs;
            public float peakSpeed;
            public float swipiness;
            public float speedKurtosis;
            public int reversals;
            public int adjCount;
            public int oobCount;
            public float moveAngleDegrees;
            public string movementQuadrant;
            public float shotIntervalMs;
            public float targetDistanceR;
            public float primaryMovementMs;
            public float correctionMs;
            public float clickDwellMs;
            public float movementOnsetTime;
            public float pathEfficiency;
            public float meanDeviationRatio;
            public float maxDeviationRatio;
            public float reverseRatio;
            public int reverseEpisodes;
            public List<TrialCandidate> candidates = new List<TrialCandidate>();
            public List<TrialSample> samples = new List<TrialSample>();
        }

        [Serializable]
        public sealed class Block
        {
            public int index;
            public int dpi;
            public float sensitivity;
            public float cm360;
            public float edpi;
            public string targetSize;
            public float targetRadius;
            public int trials;
            public int hits;
            public float totalShotMs;
        }

        [Serializable]
        public sealed class DpiSummary
        {
            public int dpi;
            public int trials;
            public int hits;
            public float hitRate;
            public float medianShotMs;
            public float medianErrorR;
            public float medianReactionMs;
            public float medianSwipiness;
            public float satScore;
            public float edpi;
            public int adjTotal;
            public int oobTotal;
        }

        [Serializable]
        public sealed class Session
        {
            public string schema = "six-targets/telemetry-v3/dpi-calibration";
            public string sessionId;
            public string startedAtUtc;
            public string endedAtUtc;
            public bool completed;
            public string dpiTiers;
            public string targetSizes;
            public int trialsPerBlock;
            public List<Block> blocks = new List<Block>();
            public List<Trial> trials = new List<Trial>();
            public List<DpiSummary> summaries = new List<DpiSummary>();
        }

        private Session _session;

        public Session Data => _session;
        public string LastDataPath { get; private set; } = string.Empty;
        public bool IsActive => _session != null;

        public void LoadSession(Session session)
        {
            _session = session;
        }

        public void BeginAtSensitivity(
            float sensitivity,
            string[] targetSizes,
            float[] radii,
            int trialsPerBlock)
        {
            var now = DateTime.UtcNow;
            _session = new Session
            {
                sessionId = now.ToString("yyyyMMdd_HHmmss_fff"),
                startedAtUtc = now.ToString("o"),
                    dpiTiers = "CUSTOM",
                targetSizes = string.Join("/", targetSizes),
                trialsPerBlock = trialsPerBlock
            };

            var index = 0;
            for (var s = 0; s < targetSizes.Length; s++)
            {
                _session.blocks.Add(new Block
                {
                    index = index++,
                    dpi = 0,
                    sensitivity = sensitivity,
                    cm360 = 0f,
                    edpi = 0f,
                    targetSize = targetSizes[s],
                    targetRadius = radii[s],
                    trials = 0,
                    hits = 0
                });
            }

            LastDataPath = string.Empty;
        }

        public void AddTrial(Trial trial)
        {
            if (_session == null || trial == null)
            {
                return;
            }

            _session.trials.Add(trial);
            for (var i = 0; i < _session.blocks.Count; i++)
            {
                var block = _session.blocks[i];
                if (block.index != trial.blockIndex)
                {
                    continue;
                }

                block.trials++;
                if (trial.hit)
                {
                    block.hits++;
                }

                block.totalShotMs += trial.shotMs;
                break;
            }
        }

        public List<DpiSummary> Summarize()
        {
            if (_session == null)
            {
                return new List<DpiSummary>();
            }

            var summaries = new List<DpiSummary>();
            var dpiSet = new List<int>();
            for (var i = 0; i < _session.trials.Count; i++)
            {
                if (!dpiSet.Contains(_session.trials[i].dpi))
                {
                    dpiSet.Add(_session.trials[i].dpi);
                }
            }

            dpiSet.Sort();
            for (var d = 0; d < dpiSet.Count; d++)
            {
                var dpi = dpiSet[d];
                var trials = new List<Trial>();
                for (var i = 0; i < _session.trials.Count; i++)
                {
                    if (_session.trials[i].dpi == dpi)
                    {
                        trials.Add(_session.trials[i]);
                    }
                }

                var summary = new DpiSummary { dpi = dpi, trials = trials.Count, edpi = trials.Count > 0 ? trials[0].edpi : 0f };
                var shotTimes = new List<float>();
                var errors = new List<float>();
                var reactions = new List<float>();
                var swipiness = new List<float>();
                for (var i = 0; i < trials.Count; i++)
                {
                    var trial = trials[i];
                    if (trial.hit)
                    {
                        summary.hits++;
                    }

                    summary.adjTotal += trial.adjCount;
                    summary.oobTotal += trial.oobCount;

                    shotTimes.Add(trial.shotMs);
                    errors.Add(trial.errorR);
                    if (trial.reactionMs > 0f)
                    {
                        reactions.Add(trial.reactionMs);
                    }

                    if (trial.swipiness > 0f)
                    {
                        swipiness.Add(trial.swipiness);
                    }
                }

                summary.hitRate = trials.Count > 0 ? (float)summary.hits / trials.Count : 0f;
                summary.medianShotMs = Median(shotTimes);
                summary.medianErrorR = Median(errors);
                summary.medianReactionMs = Median(reactions);
                summary.medianSwipiness = Median(swipiness);

                var seconds = Mathf.Max(0.05f, summary.medianShotMs / 1000f);
                var errorTerm = Mathf.Max(0.05f, summary.medianErrorR + 0.5f);
                summary.satScore = summary.hitRate / (seconds * errorTerm);
                summaries.Add(summary);
            }

            _session.summaries = summaries;
            return summaries;
        }

        public void CompleteAndSave()
        {
            if (_session == null)
            {
                return;
            }

            _session.completed = true;
            _session.endedAtUtc = DateTime.UtcNow.ToString("o");
            Summarize();

            try
            {
                var directory = UserManager.DataDirectory;
                Directory.CreateDirectory(directory);
                var path = Path.Combine(directory,
                    "dpi_calibration_" + _session.sessionId + ".json");
                File.WriteAllText(path, JsonUtility.ToJson(_session, true),
                    new UTF8Encoding(false));
                LastDataPath = path;
                Debug.Log("DPI calibration saved: " + path);
            }
            catch (Exception exception)
            {
                Debug.LogError("DPI calibration save failed: " + exception);
            }
        }

        private static float Median(List<float> values)
        {
            if (values.Count == 0)
            {
                return 0f;
            }

            values.Sort();
            var middle = values.Count / 2;
            return values.Count % 2 == 0
                ? (values[middle - 1] + values[middle]) * 0.5f
                : values[middle];
        }
    }
}
