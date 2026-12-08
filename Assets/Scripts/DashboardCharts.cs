using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace SixTargets
{
    public sealed class ReactionPoint
    {
        public int dpi;
        public float reactionMs;
    }

    /// <summary>Charts used by the six-block analysis dashboard.</summary>
    public static class DashboardCharts
    {
        private static readonly Color32 Paper = new Color32(0, 0, 0, 0);
        private static readonly Color32 Grid = AnalysisTheme.ChartGrid;
        private static readonly Color32 Axis = AnalysisTheme.ChartAxis;
        private static readonly Color32 Teal = AnalysisTheme.Teal;
        private static readonly Color32 LightTeal = new Color32(143, 166, 168, 255);
        private static readonly Color32 Red = AnalysisTheme.Red;
        private static readonly Color32 PaleRed = new Color32(244, 218, 214, 255);
        private static readonly Color32 Navy = AnalysisTheme.Blue;
        private static readonly Color32 Purple = AnalysisTheme.Purple;

        // ---------------------------------------------------------------- block 1
        public static Texture2D ReactionViolin(
            List<ReactionPoint> points, int width = 600, int height = 300)
        {
            var pixels = NewCanvas(width, height);
            var left = 36f;
            var right = width - 12f;
            var top = 16f;
            var bottom = height - 24f;
            DrawAxes(pixels, width, height, left, top, right, bottom);
            if (points == null || points.Count == 0) return Finish(pixels, width, height);

            var groups = new SortedDictionary<int, List<float>>();
            var minRt = float.MaxValue;
            var maxRt = 0f;
            for (var i = 0; i < points.Count; i++)
            {
                var group = points[i].dpi > 0 ? points[i].dpi : 0;
                if (!groups.ContainsKey(group)) groups[group] = new List<float>();
                groups[group].Add(points[i].reactionMs);
                minRt = Mathf.Min(minRt, points[i].reactionMs);
                maxRt = Mathf.Max(maxRt, points[i].reactionMs);
            }

            if (maxRt - minRt < 1f)
            {
                maxRt = minRt + 1f;
            }

            var keys = new List<int>(groups.Keys);
            for (var g = 0; g < keys.Count; g++)
            {
                var values = groups[keys[g]];
                values.Sort();
                var cx = Mathf.Lerp(left, right, (g + 0.5f) / keys.Count);
                var groupColor = DpiPalette.ForDpi(keys[g]);
                var groupWash = DpiPalette.Wash(keys[g]);
                var maxWidth = Mathf.Min(34f, (right - left) / keys.Count * 0.32f);
                var bandwidth = Mathf.Max(2f, (maxRt - minRt) * 0.07f);

                for (var y = Mathf.RoundToInt(top); y <= Mathf.RoundToInt(bottom); y++)
                {
                    var value = Mathf.Lerp(maxRt, minRt, (y - top) / (bottom - top));
                    var density = 0f;
                    for (var i = 0; i < values.Count; i++)
                    {
                        var d = (value - values[i]) / bandwidth;
                        density += Mathf.Exp(-0.5f * d * d);
                    }

                    var half = 2f + maxWidth * Mathf.Clamp01(density / Mathf.Max(1f, values.Count));
                    Rect(pixels, width, height, cx - half, y, cx + half, y + 1,
                        groupWash);
                }

                var q1 = Quantile(values, 0.25f);
                var q2 = Quantile(values, 0.5f);
                var q3 = Quantile(values, 0.75f);
                var min = values[0];
                var max = values[values.Count - 1];
                var q1y = MapY(q1, minRt, maxRt, top, bottom);
                var q2y = MapY(q2, minRt, maxRt, top, bottom);
                var q3y = MapY(q3, minRt, maxRt, top, bottom);
                var miny = MapY(min, minRt, maxRt, top, bottom);
                var maxy = MapY(max, minRt, maxRt, top, bottom);
                Rect(pixels, width, height, cx - 8f, q1y, cx + 8f, q3y, new Color32(247, 251, 249, 255));
                Outline(pixels, width, height, cx - 8f, q1y, cx + 8f, q3y, groupColor);
                Line(pixels, width, height, cx, miny, cx, q1y, groupColor, 2);
                Line(pixels, width, height, cx, q3y, cx, maxy, groupColor, 2);
                Line(pixels, width, height, cx - 8f, q2y, cx + 8f, q2y, groupColor, 3);
            }

            return Finish(pixels, width, height);
        }

        public static string ReactionHitTest(
            List<ReactionPoint> points, float normalizedX, float chartWidth = 1200f)
        {
            if (points == null || points.Count == 0) return string.Empty;
            var groups = new SortedDictionary<int, List<float>>();
            for (var i = 0; i < points.Count; i++)
            {
                var dpi = points[i].dpi > 0 ? points[i].dpi : 0;
                if (!groups.ContainsKey(dpi)) groups[dpi] = new List<float>();
                groups[dpi].Add(points[i].reactionMs);
            }

            var keys = new List<int>(groups.Keys);
            if (keys.Count == 0) return string.Empty;
            var left = 36f;
            var right = chartWidth - 12f;
            var x = normalizedX * chartWidth;
            var slot = -1;
            var best = float.MaxValue;
            for (var g = 0; g < keys.Count; g++)
            {
                var cx = Mathf.Lerp(left, right, (g + 0.5f) / keys.Count);
                var distance = Mathf.Abs(x - cx);
                if (distance < best)
                {
                    best = distance;
                    slot = g;
                }
            }

            if (slot < 0 || best > (right - left) / keys.Count * 0.45f)
                return string.Empty;

            var values = groups[keys[slot]];
            values.Sort();
            var prefix = keys.Count == 1 ? "" : "DPI " + keys[slot] + " · ";
            return prefix + values.Count + " 次测试\n" +
                   "反应时间中位数 " + Quantile(values, 0.5f).ToString("0") + " ms\n" +
                   "一半测试在 " + Quantile(values, 0.25f).ToString("0") +
                   "–" + Quantile(values, 0.75f).ToString("0") + " ms\n" +
                   "数字越小，反应越快";
        }

        // ---------------------------------------------------------------- block 3
        // block 3 uses DirectionProfile directly.

        // ---------------------------------------------------------------- block 5
        public static int MiniRingRecordIndex(
            List<AnalysisHistoryRecord> records, int slot, int offset = 0)
        {
            if (records == null || slot < 0) return -1;
            var maxStart = Mathf.Max(0, records.Count - 10);
            var start = Mathf.Clamp(offset, 0, maxStart);
            var index = start + slot;
            return index < records.Count ? index : -1;
        }

        public static int DpiGroupValueAt(
            List<AnalysisHistoryRecord> records, int slot, int offset = 0)
        {
            if (records == null || slot < 0) return 0;
            var groups = new SortedDictionary<int, List<AnalysisHistoryRecord>>();
            for (var i = 0; i < records.Count; i++)
            {
                var dpi = records[i].dpi > 0 ? records[i].dpi : 0;
                if (!groups.ContainsKey(dpi)) groups[dpi] = new List<AnalysisHistoryRecord>();
                groups[dpi].Add(records[i]);
            }

            var index = 0;
            var startIndex = Mathf.Clamp(offset, 0, Mathf.Max(0, groups.Count - 10));
            foreach (var pair in groups)
            {
                if (index == slot + startIndex) return pair.Key;
                index++;
            }

            return 0;
        }

        public static int[] MiniRingDpis(
            List<AnalysisHistoryRecord> records, bool dpiMode, int offset = 0)
        {
            var result = new int[10];
            if (records == null || records.Count == 0) return result;
            if (dpiMode)
            {
                var groups = new SortedDictionary<int, List<AnalysisHistoryRecord>>();
                for (var i = 0; i < records.Count; i++)
                {
                    var dpi = records[i].dpi > 0 ? records[i].dpi : 0;
                    if (!groups.ContainsKey(dpi)) groups[dpi] = new List<AnalysisHistoryRecord>();
                    groups[dpi].Add(records[i]);
                }

                var keys = new List<int>(groups.Keys);
                var start = Mathf.Clamp(offset, 0, Mathf.Max(0, keys.Count - 10));
                for (var i = 0; i < 10 && start + i < keys.Count; i++)
                    result[i] = keys[start + i];
                return result;
            }

            var maxStart = Mathf.Max(0, records.Count - 10);
            var windowStart = Mathf.Clamp(offset, 0, maxStart);
            for (var i = 0; i < 10 && windowStart + i < records.Count; i++)
                result[i] = records[windowStart + i].dpi;
            return result;
        }

        public static string MiniRingInfo(
            List<AnalysisHistoryRecord> records, bool dpiMode, int slot, int offset = 0)
        {
            if (records == null || records.Count == 0 || slot < 0) return string.Empty;
            if (!dpiMode)
            {
                var index = MiniRingRecordIndex(records, slot, offset);
                if (index < 0) return string.Empty;
                var record = records[index];
                return "历史记录 · " + record.label +
                       "\n得分 " + record.score +
                       " · DPI " + record.dpi +
                       " · 命中率 " + (record.accuracy * 100f).ToString("0.0") + "%";
            }

            var groups = new SortedDictionary<int, List<AnalysisHistoryRecord>>();
            for (var i = 0; i < records.Count; i++)
            {
                var dpi = records[i].dpi > 0 ? records[i].dpi : 0;
                if (!groups.ContainsKey(dpi)) groups[dpi] = new List<AnalysisHistoryRecord>();
                groups[dpi].Add(records[i]);
            }

            var keys = new List<int>(groups.Keys);
            var startIndex = Mathf.Clamp(offset, 0, Mathf.Max(0, keys.Count - 10));
            slot += startIndex;
            if (slot >= keys.Count) return string.Empty;
            var list = groups[keys[slot]];
            var min = int.MaxValue;
            var max = 0;
            for (var i = 0; i < list.Count; i++)
            {
                min = Mathf.Min(min, list[i].score);
                max = Mathf.Max(max, list[i].score);
            }

            return "DPI " + keys[slot] + " · " + list.Count + " 条记录" +
                   "\n最高分 " + max + " · 最低分 " + min +
                   "\n深色圆环=最高分  浅色圆环=最低分";
        }

        public static Texture2D MiniRingRow(
            List<AnalysisHistoryRecord> records, bool dpiMode,
            int width = 1240, int height = 70, int offset = 0, int focusSlot = -1)
        {
            var pixels = NewCanvas(width, height);
            if (records == null || records.Count == 0) return Finish(pixels, width, height);

            const int count = 10;
            var scoreValues = new float[count];
            var dpiValues = new float[count];
            var ringDpi = new int[count];
            if (dpiMode)
            {
                var groups = new SortedDictionary<int, List<AnalysisHistoryRecord>>();
                for (var i = 0; i < records.Count; i++)
                {
                    var dpi = records[i].dpi > 0 ? records[i].dpi : 0;
                    if (!groups.ContainsKey(dpi)) groups[dpi] = new List<AnalysisHistoryRecord>();
                    groups[dpi].Add(records[i]);
                }

                var keys = new List<int>(groups.Keys);
                var startIndex = Mathf.Clamp(offset, 0, Mathf.Max(0, keys.Count - 10));
                var available = Mathf.Min(10, keys.Count - startIndex);
                for (var i = 0; i < available; i++)
                {
                    var list = groups[keys[startIndex + i]];
                    var min = int.MaxValue;
                    var max = 0;
                    for (var j = 0; j < list.Count; j++)
                    {
                        min = Mathf.Min(min, list[j].score);
                        max = Mathf.Max(max, list[j].score);
                    }

                    scoreValues[i] = max;
                    dpiValues[i] = min;
                    ringDpi[i] = keys[startIndex + i];
                }
            }
            else
            {
                var available = Mathf.Min(10, records.Count);
                var maxStart = Mathf.Max(0, records.Count - 10);
                var start = Mathf.Clamp(offset, 0, maxStart);
                available = Mathf.Min(10, records.Count - start);
                for (var i = 0; i < available; i++)
                {
                    scoreValues[i] = records[start + i].score;
                    dpiValues[i] = records[start + i].dpi;
                    ringDpi[i] = records[start + i].dpi;
                }
            }

            var maxScore = 1f;
            var maxDpi = 1f;
            for (var i = 0; i < count; i++)
            {
                maxScore = Mathf.Max(maxScore, scoreValues[i]);
                maxDpi = Mathf.Max(maxDpi, dpiValues[i]);
            }

            var step = width / (float)Mathf.Max(1, count);
            var radius = Mathf.Min(height * 0.38f, step * 0.30f);
            var scale = Mathf.Max(1f, height / 54f);
            for (var i = 0; i < count; i++)
            {
                var cx = step * (i + 0.5f);
                var cy = height * 0.5f;
                if (focusSlot == i)
                {
                    Circle(pixels, width, height, new Vector2(cx, cy), radius + 8f,
                        new Color32(231, 242, 249, 255));
                }
                CircleOutline(pixels, width, height, cx, cy, radius, Grid,
                    Mathf.Max(2, Mathf.RoundToInt(2f * scale)));
                CircleOutline(pixels, width, height, cx, cy, radius * 0.66f, Grid,
                    Mathf.Max(2, Mathf.RoundToInt(2f * scale)));
                var score = Mathf.Sqrt(Mathf.Clamp01(scoreValues[i] / (maxScore * 1.8f)));
                var dpi = Mathf.Sqrt(Mathf.Clamp01(dpiValues[i] / (maxDpi * 1.8f)));
                var innerColor = DpiPalette.ForDpi(ringDpi[i]);
                ArcStroke(pixels, width, height, cx, cy, radius, -90f,
                    -90f + 360f * score, Navy, Mathf.Max(3, Mathf.RoundToInt(5f * scale)));
                ArcStroke(pixels, width, height, cx, cy, radius * 0.66f, -90f,
                    -90f + 360f * dpi, innerColor,
                    Mathf.Max(3, Mathf.RoundToInt(4f * scale)));
                if (focusSlot == i)
                {
                    CircleOutline(pixels, width, height, cx, cy, radius + 7f,
                        new Color32(31, 78, 121, 255),
                        Mathf.Max(3, Mathf.RoundToInt(3f * scale)));
                }
            }

            return Finish(pixels, width, height);
        }

        public static Texture2D CartesianTrajectory(
            DpiCalibration.Session session, int direction,
            int width = 1000, int height = 420)
        {
            var pixels = NewCanvas(width, height);
            var left = 44f;
            var right = width - 24f;
            var top = 24f;
            var bottom = height - 34f;
            var cx = (left + right) * 0.5f;
            var cy = (top + bottom) * 0.5f;

            DrawTrajectoryGrid(pixels, width, height, left, right, top, bottom, cx, cy);

            var paths = BuildTrajectoryPaths(session, direction);
            var maxAbs = ComputeTrajectoryScale(paths, left, right, top, bottom);
            DrawTrajectoryPaths(pixels, width, height, paths,
                left, right, top, bottom, cx, cy, maxAbs);

            return Finish(pixels, width, height);
        }

        private static void DrawTrajectoryGrid(
            Color32[] pixels, int width, int height,
            float left, float right, float top, float bottom,
            float cx, float cy)
        {
            for (var i = 0; i <= 4; i++)
            {
                var x = Mathf.Lerp(left, right, i / 4f);
                Line(pixels, width, height, x, top, x, bottom, Grid, 1);
                var y = Mathf.Lerp(top, bottom, i / 4f);
                Line(pixels, width, height, left, y, right, y, Grid, 1);
            }

            Line(pixels, width, height, left, cy, right, cy, Axis, 2);
            Line(pixels, width, height, cx, top, cx, bottom, Axis, 2);
        }

        private static List<List<Vector2>> BuildTrajectoryPaths(
            DpiCalibration.Session session, int direction)
        {
            var paths = new List<List<Vector2>>();
            if (session == null) return paths;

            var desiredAngle = direction * 45f * Mathf.Deg2Rad;
            for (var t = 0; t < session.trials.Count; t++)
            {
                var trial = session.trials[t];
                if (trial.samples == null || trial.samples.Count < 2) continue;
                var bin = Mathf.RoundToInt(trial.moveAngleDegrees / 45f) % 8;
                if (bin < 0) bin += 8;
                if (bin != direction) continue;

                var path = BuildRotatedPath(trial.samples, desiredAngle);
                if (path.Count >= 2) paths.Add(path);
            }

            return paths;
        }

        private static List<Vector2> BuildRotatedPath(
            List<DpiCalibration.TrialSample> samples, float desiredAngle)
        {
            var origin = samples[0];
            var raw = new List<Vector2>(samples.Count);
            for (var s = 0; s < samples.Count; s++)
            {
                raw.Add(new Vector2(
                    samples[s].x - origin.x,
                    samples[s].y - origin.y));
            }

            var last = raw[raw.Count - 1];
            var actualAngle = Mathf.Abs(last.x) + Mathf.Abs(last.y) < 0.0001f
                ? desiredAngle
                : Mathf.Atan2(last.y, last.x);
            var rotation = desiredAngle - actualAngle;
            var cos = Mathf.Cos(rotation);
            var sin = Mathf.Sin(rotation);

            var path = new List<Vector2>(raw.Count);
            for (var s = 0; s < raw.Count; s++)
            {
                path.Add(new Vector2(
                    raw[s].x * cos - raw[s].y * sin,
                    raw[s].x * sin + raw[s].y * cos));
            }

            return path;
        }

        private static float ComputeTrajectoryScale(
            List<List<Vector2>> paths,
            float left, float right, float top, float bottom)
        {
            var maxAbs = 1f;
            if (paths.Count == 0) return maxAbs;

            var pathMax = new List<float>(paths.Count);
            for (var i = 0; i < paths.Count; i++)
            {
                var max = 0f;
                for (var j = 0; j < paths[i].Count; j++)
                    max = Mathf.Max(max, paths[i][j].magnitude);
                if (max > 0.0001f) pathMax.Add(max);
            }

            if (pathMax.Count == 0) return maxAbs;
            pathMax.Sort();
            var typical = pathMax[Mathf.Clamp(
                Mathf.FloorToInt(pathMax.Count * 0.75f), 0, pathMax.Count - 1)];
            maxAbs = Mathf.Clamp(typical * 1.15f, 0.45f, 3.5f);
            return maxAbs;
        }

        private static void DrawTrajectoryPaths(
            Color32[] pixels, int width, int height,
            List<List<Vector2>> paths,
            float left, float right, float top, float bottom,
            float cx, float cy, float maxAbs)
        {
            var scale = Mathf.Min((right - left) * 0.46f, (bottom - top) * 0.46f) / maxAbs;
            for (var p = 0; p < paths.Count; p++)
            {
                var path = paths[p];
                var color = p % 2 == 0 ? Navy : Teal;
                Vector2? last = null;
                for (var i = 0; i < path.Count; i++)
                {
                    // Every path starts at the origin; the plotted samples are the
                    // path shape, rotated into the selected petal direction.
                    var point = new Vector2(
                        Mathf.Clamp(cx + path[i].x * scale, left, right),
                        Mathf.Clamp(cy - path[i].y * scale, top, bottom));
                    if (!last.HasValue) point = new Vector2(cx, cy);
                    var from = last ?? point;
                    DashedLine(pixels, width, height,
                        from.x, from.y, point.x, point.y, color, 2);
                    last = point;
                }
            }
        }

        private sealed class QuadPath
        {
            public List<Vector2> Points = new List<Vector2>();
            public List<float> Speeds = new List<float>();
            public bool Hit;
            public bool CleanHit;
            public int TrialIndex;
        }

        public static Texture2D DecisionMicroscope(
            DpiCalibration.Session session, int quadrant, int width = 576, int height = 348,
            float zoom = 1f, float panX = 0f, float panY = 0f)
        {
            var pixels = NewCanvas(width, height);
            var left = 18f; var right = width - 18f;
            var top = 18f; var bottom = height - 18f;
            var cx = (left + right) * 0.5f + panX;
            var cy = (top + bottom) * 0.5f + panY;
            for (var i = 1; i < 4; i++)
            {
                var x = Mathf.Lerp(left, right, i / 4f);
                var y = Mathf.Lerp(top, bottom, i / 4f);
                Line(pixels, width, height, x, top, x, bottom, Grid, 1);
                Line(pixels, width, height, left, y, right, y, Grid, 1);
            }
            if (session == null || session.trials == null) return Finish(pixels, width, height);
            var tag = quadrant < 0 ? null :
                quadrant == 0 ? "Q0_right_up" : quadrant == 1 ? "Q1_left_up" :
                quadrant == 2 ? "Q2_left_down" : "Q3_right_down";
            DpiCalibration.Trial trial = null;
            for (var i = session.trials.Count - 1; i >= 0; i--)
            {
                var candidate = session.trials[i];
                if (tag != null && candidate.movementQuadrant != tag) continue;
                if (candidate.candidates == null || candidate.candidates.Count < 2) continue;
                trial = candidate; break;
            }
            if (trial == null) return Finish(pixels, width, height);
            DpiCalibration.TrialCandidate chosen = null;
            for (var i = 0; i < trial.candidates.Count; i++)
                if (trial.candidates[i].chosen) { chosen = trial.candidates[i]; break; }
            if (chosen == null) chosen = trial.candidates[0];
            var radius = Mathf.Max(0.001f, chosen.radius);
            var abWorld = Mathf.Max(0.0001f, chosen.distance * radius);
            var ax = chosen.x - Mathf.Cos(chosen.directionDegrees * Mathf.Deg2Rad) * abWorld;
            var ay = chosen.y - Mathf.Sin(chosen.directionDegrees * Mathf.Deg2Rad) * abWorld;
            var maxDistance = 0.001f;
            for (var i = 0; i < trial.candidates.Count; i++)
            {
                var c = trial.candidates[i];
                var dx = c.x - ax; var dy = c.y - ay;
                maxDistance = Mathf.Max(maxDistance, Mathf.Sqrt(dx * dx + dy * dy));
            }
            // Focus the decision view on the near-distance candidates instead
            // of shrinking everything to fit the farthest outlier.
            maxDistance = Mathf.Min(maxDistance, abWorld * 2.2f);
            var scale = Mathf.Min(right - left, bottom - top) * 0.40f / maxDistance *
                        Mathf.Clamp(zoom, 0.4f, 4f);
            var ab = abWorld * scale;
            CircleOutline(pixels, width, height, cx, cy, ab,
                new Color32(91, 45, 110, 110), 2);
            Circle(pixels, width, height, new Vector2(cx, cy), 4f, AnalysisTheme.Text);
            DrawGlyph(pixels, width, height, "A", cx - 24f, cy + 18f, AnalysisTheme.Text, 24f);
            var chosenPoint = new Vector2(cx, cy);
            var probs = CandidateProbabilities(trial, chosen);
            var letter = 0;
            for (var i = 0; i < trial.candidates.Count; i++)
            {
                var c = trial.candidates[i];
                var p = new Vector2(cx + (c.x - ax) * scale, cy - (c.y - ay) * scale);
                if (c == chosen || c.chosen)
                {
                    chosenPoint = p;
                    Line(pixels, width, height, cx, cy, p.x, p.y, Purple, 3);
                    FillTriangle(pixels, width, height, p, 18f, AnalysisTheme.AiGreen);
                    DrawGlyph(pixels, width, height, "B", p.x + 14f, p.y - 52f,
                        AnalysisTheme.AiGreen, 24f);
                }
                else
                {
                    Line(pixels, width, height, cx, cy, p.x, p.y,
                        new Color32(190, 178, 204, 190), 1);
                    var prob = probs[i];
                    var nodeRadius = 12f + 30f * prob;
                    var nodeColor = new Color32(Purple.r, Purple.g, Purple.b,
                        (byte)(90 + 165 * prob));
                    CircleOutline(pixels, width, height, p.x, p.y, nodeRadius + 3f, new Color32(255,255,255,190), 2);
                    CircleOutline(pixels, width, height, p.x, p.y, nodeRadius, nodeColor, 4);
                    letter++;
                    var label = letter == 1 ? "C" : letter == 2 ? "D" : letter == 3 ? "E" : "F";
                    DrawGlyph(pixels, width, height, label, p.x + 14f, p.y - 52f, Purple, 24f);
                }
            }
            // relative-turn arc between B and the nearest alternative
            var chosenAngle = Mathf.Atan2(chosenPoint.y - cy, chosenPoint.x - cx) * Mathf.Rad2Deg;
            var alternativeAngle = chosenAngle;
            var best = 361f;
            for (var i = 0; i < trial.candidates.Count; i++)
            {
                var c = trial.candidates[i];
                if (c.chosen) continue;
                var p = new Vector2(cx + (c.x - ax) * scale, cy - (c.y - ay) * scale);
                var a = Mathf.Atan2(p.y - cy, p.x - cx) * Mathf.Rad2Deg;
                var d = Mathf.Abs(Mathf.DeltaAngle(chosenAngle, a));
                if (d < best) { best = d; alternativeAngle = a; }
            }
            if (best < 180f)
                ArcStroke(pixels, width, height, cx, cy, Mathf.Min(ab * 0.55f, 34f),
                    chosenAngle, alternativeAngle, new Color32(183, 137, 55, 255), 2);
            return Finish(pixels, width, height);
        }

        public sealed class DecisionNode
        {
            public string Label;
            public float X;
            public float Y;
            public float DistanceR;
            public float DeltaAngle;
            public string Info;
            public float Probability;
        }

        private static float[] CandidateProbabilities(
            DpiCalibration.Trial trial, DpiCalibration.TrialCandidate chosen)
        {
            var probs = new float[trial.candidates.Count];
            var sum = 0f;
            for (var i = 0; i < trial.candidates.Count; i++)
            {
                var c = trial.candidates[i];
                var dd = Mathf.Abs(c.distance - chosen.distance);
                var da = Mathf.Abs(Mathf.DeltaAngle(c.directionDegrees, chosen.directionDegrees));
                var w = Mathf.Exp(-0.8f * dd - 0.02f * da);
                probs[i] = w; sum += w;
            }
            if (sum <= 0f) return probs;
            for (var i = 0; i < probs.Length; i++) probs[i] /= sum;
            return probs;
        }

        public static List<DecisionNode> DecisionNodes(
            DpiCalibration.Session session, int quadrant, int width, int height,
            float zoom, float panX, float panY)
        {
            var result = new List<DecisionNode>();
            if (session == null || session.trials == null) return result;
            var tag = quadrant < 0 ? null :
                quadrant == 0 ? "Q0_right_up" : quadrant == 1 ? "Q1_left_up" :
                quadrant == 2 ? "Q2_left_down" : "Q3_right_down";
            DpiCalibration.Trial trial = null;
            for (var i = session.trials.Count - 1; i >= 0; i--)
            {
                var tr = session.trials[i];
                if ((tag == null || tr.movementQuadrant == tag) &&
                    tr.candidates != null && tr.candidates.Count >= 2)
                { trial = tr; break; }
            }
            if (trial == null) return result;
            DpiCalibration.TrialCandidate chosen = null;
            for (var i = 0; i < trial.candidates.Count; i++)
                if (trial.candidates[i].chosen) { chosen = trial.candidates[i]; break; }
            if (chosen == null) chosen = trial.candidates[0];
            var radius = Mathf.Max(0.001f, chosen.radius);
            var abWorld = Mathf.Max(0.0001f, chosen.distance * radius);
            var ax = chosen.x - Mathf.Cos(chosen.directionDegrees * Mathf.Deg2Rad) * abWorld;
            var ay = chosen.y - Mathf.Sin(chosen.directionDegrees * Mathf.Deg2Rad) * abWorld;
            var maxDistance = 0.001f;
            for (var i = 0; i < trial.candidates.Count; i++)
            {
                var c = trial.candidates[i];
                maxDistance = Mathf.Max(maxDistance, Vector2.Distance(
                    new Vector2(c.x, c.y), new Vector2(ax, ay)));
            }
            maxDistance = Mathf.Min(maxDistance, abWorld * 2.2f);
            var scale = Mathf.Min(width - 36f, height - 36f) * 0.40f / maxDistance *
                        Mathf.Clamp(zoom, 0.4f, 4f);
            var cx = width * 0.5f + panX;
            var cy = height * 0.5f + panY;
            result.Add(new DecisionNode { Label = "A", X = cx, Y = cy, Info = "上一发点击 / 候选原点" });
            var probs = CandidateProbabilities(trial, chosen);
            var altIndex = 0;
            for (var i = 0; i < trial.candidates.Count; i++)
            {
                var c = trial.candidates[i];
                var px = cx + (c.x - ax) * scale;
                var py = cy - (c.y - ay) * scale;
                if (c.chosen || c == chosen)
                    result.Add(new DecisionNode { Label = "B", X = px, Y = py,
                        DistanceR = c.distance, DeltaAngle = 0f, Probability = probs[i],
                        Info = "实际选择  概率 " + (probs[i] * 100f).ToString("0") + "%" });
                else
                {
                    altIndex++;
                    var label = altIndex == 1 ? "C" : altIndex == 2 ? "D" : "E";
                    var diff = c.distance - chosen.distance;
                    var angle = Mathf.Abs(Mathf.DeltaAngle(chosen.directionDegrees, c.directionDegrees));
                    result.Add(new DecisionNode { Label = label, X = px, Y = py,
                        DistanceR = c.distance, DeltaAngle = angle, Probability = probs[i],
                        Info = "候选 距离差 " + (diff >= 0 ? "+" : "") + diff.ToString("0.0") +
                               "R  Δθ " + angle.ToString("0") + "°  概率 " +
                               (probs[i] * 100f).ToString("0") + "%" });
                }
            }
            return result;
        }

        public static string DecisionHoverText(
            DpiCalibration.Session session, int quadrant, float tx, float ty,
            int width = 966, int height = 642, float zoom = 1f,
            float panX = 0f, float panY = 0f)
        {
            if (session == null || session.trials == null) return "当前记录没有候选集合";
            var tag = quadrant < 0 ? null :
                quadrant == 0 ? "Q0_right_up" : quadrant == 1 ? "Q1_left_up" :
                quadrant == 2 ? "Q2_left_down" : "Q3_right_down";
            DpiCalibration.Trial trial = null;
            for (var i = session.trials.Count - 1; i >= 0; i--)
            {
                var tr = session.trials[i];
                if ((tag == null || tr.movementQuadrant == tag) &&
                    tr.candidates != null && tr.candidates.Count >= 2)
                { trial = tr; break; }
            }
            if (trial == null) return "当前记录没有候选集合";
            DpiCalibration.TrialCandidate chosen = null;
            for (var i = 0; i < trial.candidates.Count; i++)
                if (trial.candidates[i].chosen) { chosen = trial.candidates[i]; break; }
            if (chosen == null) chosen = trial.candidates[0];
            var radius = Mathf.Max(0.001f, chosen.radius);
            var abWorld = Mathf.Max(0.0001f, chosen.distance * radius);
            var ax = chosen.x - Mathf.Cos(chosen.directionDegrees * Mathf.Deg2Rad) * abWorld;
            var ay = chosen.y - Mathf.Sin(chosen.directionDegrees * Mathf.Deg2Rad) * abWorld;
            var maxDistance = 0.001f;
            for (var i = 0; i < trial.candidates.Count; i++)
            {
                var c = trial.candidates[i];
                maxDistance = Mathf.Max(maxDistance, Vector2.Distance(
                    new Vector2(c.x, c.y), new Vector2(ax, ay)));
            }
            maxDistance = Mathf.Min(maxDistance, abWorld * 2.2f);
            var scale = Mathf.Min(width - 36f, height - 36f) * 0.40f / maxDistance *
                        Mathf.Clamp(zoom, 0.4f, 4f);
            var cx = width * 0.5f + panX;
            var cy = height * 0.5f + panY;
            if (Vector2.Distance(new Vector2(tx, ty), new Vector2(cx, cy)) < 20f)
                return "A：上一发点击位置 / 候选原点";
            var closest = 9999f; var label = ""; var info = "";
            for (var i = 0; i < trial.candidates.Count; i++)
            {
                var c = trial.candidates[i];
                var p = new Vector2(cx + (c.x - ax) * scale, cy - (c.y - ay) * scale);
                var d = Vector2.Distance(new Vector2(tx, ty), p);
                if (d >= closest || d > 22f) continue;
                closest = d;
                if (c.chosen || c == chosen) { label = "B"; info = "实际选择"; }
                else
                {
                    var alt = 0;
                    for (var k = 0; k < trial.candidates.Count; k++)
                        if (trial.candidates[k] != chosen && trial.candidates[k] != c) alt++;
                    label = alt == 0 ? "C" : alt == 1 ? "D" : "E";
                    var diff = c.distance - chosen.distance;
                    var angle = Mathf.Abs(Mathf.DeltaAngle(chosen.directionDegrees, c.directionDegrees));
                    info = "候选  AC=" + c.distance.ToString("0.0") + "R  距离差 " +
                           (diff >= 0 ? "+" : "") + diff.ToString("0.0") + "R  Δθ " +
                           angle.ToString("0") + "°";
                }
            }
            if (closest < 9999f) return label + "：" + info;
            return "A 起点 · B 实际选择 · C/D 等距候选 · 圆环=AB 容差";
        }

        public static Texture2D MouseQuadrant(
            DpiCalibration.Session session, int quadrant,
            int width = 420, int height = 420, float zoom = 1f,
            float panX = 0f, float panY = 0f)
        {
            var pixels = NewCanvas(width, height);
            var left = 22f;
            var right = width - 14f;
            var top = 14f;
            var bottom = height - 18f;

            for (var i = 0; i <= 4; i++)
            {
                var x = Mathf.Lerp(left, right, i / 4f);
                var y = Mathf.Lerp(top, bottom, i / 4f);
                Line(pixels, width, height, x, top, x, bottom, Grid, 1);
                Line(pixels, width, height, left, y, right, y, Grid, 1);
            }

            // Origin is the corner opposite the named quadrant.
            // q0 右上 -> bottom-left, q1 左上 -> bottom-right,
            // q2 左下 -> top-right,    q3 右下 -> top-left.
            var originX = quadrant == 0 || quadrant == 3 ? left : right;
            var originY = quadrant == 2 || quadrant == 3 ? top : bottom;
            var dirX = quadrant == 0 || quadrant == 3 ? 1f : -1f;
            var dirY = quadrant == 0 || quadrant == 1 ? -1f : 1f;
            var viewX = originX + panX;
            var viewY = originY + panY;
            // Keep the terrain clean: the rings carry the distance scale.
            // Full-panel axes read as artificial diagonal lines in the small cards.
            CircleOutline(pixels, width, height, viewX, viewY, 3f,
                AnalysisTheme.QuadPurple, 2);

            if (session == null) return Finish(pixels, width, height);

            var paths = new List<QuadPath>();
            var pathMaximums = new List<float>();
            for (var i = 0; i < session.trials.Count; i++)
            {
                var trial = session.trials[i];
                if (trial.samples == null || trial.samples.Count < 2) continue;
                var angle = trial.moveAngleDegrees;
                if (angle < 0f) angle += 360f;
                var q = angle < 90f ? 0 : angle < 180f ? 1 : angle < 270f ? 2 : 3;
                if (q != quadrant) continue;

                var path = new QuadPath
                {
                    Hit = trial.hit,
                    CleanHit = trial.hit && trial.adjCount == 0,
                    TrialIndex = i
                };
                var origin = trial.samples[0];
                for (var s = 0; s < trial.samples.Count; s++)
                {
                    path.Points.Add(new Vector2(
                        Mathf.Abs(trial.samples[s].x - origin.x),
                        Mathf.Abs(trial.samples[s].y - origin.y)));
                }

                for (var s = 1; s < trial.samples.Count; s++)
                {
                    var dt = trial.samples[s].t - trial.samples[s - 1].t;
                    var dx = trial.samples[s].x - trial.samples[s - 1].x;
                    var dy = trial.samples[s].y - trial.samples[s - 1].y;
                    path.Speeds.Add(dt > 0.00001f
                        ? Mathf.Sqrt(dx * dx + dy * dy) / dt
                        : path.Speeds.Count > 0 ? path.Speeds[path.Speeds.Count - 1] : 0f);
                }

                if (path.Points.Count < 2) continue;
                paths.Add(path);
                var pathMax = 0f;
                for (var p = 0; p < path.Points.Count; p++)
                    pathMax = Mathf.Max(pathMax, path.Points[p].magnitude);
                if (pathMax > 0.0001f) pathMaximums.Add(pathMax);
            }

            var typical = 1f;
            if (pathMaximums.Count > 0)
            {
                pathMaximums.Sort();
                typical = pathMaximums[Mathf.Clamp(
                    Mathf.FloorToInt(pathMaximums.Count * 0.75f),
                    0, pathMaximums.Count - 1)];
                typical = Mathf.Max(0.01f, typical * 1.08f);
            }
            var scale = Mathf.Min(right - left, bottom - top) * 0.95f / typical *
                        Mathf.Clamp(zoom, 0.25f, 6f);

            // Distance ruler: one ring = one target radius R. Zoom and pan
            // transform the rings together with the trajectories.
            var radiusUnit = 0f;
            if (session != null)
            {
                for (var i = 0; i < session.trials.Count; i++)
                {
                    if (session.trials[i].targetRadius > radiusUnit)
                        radiusUnit = session.trials[i].targetRadius;
                }
            }
            if (radiusUnit > 0.0001f)
            {
                var ringStep = radiusUnit * scale;
                var ringColor = new Color32(164, 146, 178, 130);
                for (var ring = 1; ring <= 6; ring++)
                {
                    var radius = ringStep * ring;
                    if (radius < 4f || radius > (right - left) * 1.5f) continue;
                    CircleOutline(pixels, width, height, viewX, viewY,
                        radius, ringColor, 1);
                    var tickX = viewX + dirX * radius;
                    var tickY = viewY + dirY * radius;
                    Line(pixels, width, height,
                        tickX - 3f, tickY, tickX + 3f, tickY, ringColor, 1);
                    Line(pixels, width, height,
                        tickX, tickY - 3f, tickX, tickY + 3f, ringColor, 1);
                    if (ring == 1)
                    {
                        Line(pixels, width, height,
                            viewX, viewY, tickX, tickY, ringColor, 1);
                    }
                }
            }

            for (var p = 0; p < paths.Count; p++)
            {
                var path = paths[p];
                var recency = paths.Count > 1
                    ? path.TrialIndex / (float)(paths.Count - 1) : 0.7f;
                var lineColor = Color32.Lerp(
                    new Color32(214, 186, 220, 255),
                    new Color32(62, 28, 76, 255), Mathf.Clamp01(recency));
                var previous = new Vector2(viewX, viewY);
                var averageSpeed = 0f;
                for (var s = 0; s < path.Speeds.Count; s++) averageSpeed += path.Speeds[s];
                averageSpeed /= Mathf.Max(1, path.Speeds.Count);

                for (var i = 0; i < path.Points.Count; i++)
                {
                    // Do not clamp path points to the panel edge. Clamping
                    // creates artificial straight lines along the border;
                    // instead let the texture clip naturally and let the user
                    // pan to inspect the off-screen part.
                    var point = new Vector2(
                        viewX + path.Points[i].x * dirX * scale,
                        viewY + path.Points[i].y * dirY * scale);
                    // Every trajectory is dashed. A stable local speed
                    // produces a dense dash pattern; rapid speed changes
                    // produce larger gaps.
                    var gap = 4f;
                    if (i > 1 && i - 1 < path.Speeds.Count)
                    {
                        var delta = Mathf.Abs(path.Speeds[i - 1] - path.Speeds[i - 2]);
                        var relative = delta / Mathf.Max(0.0001f, averageSpeed);
                        var instability = Mathf.Clamp01(relative / 0.6f);
                        gap = Mathf.Lerp(1f, 8f, instability);
                    }
                    DashedLine(pixels, width, height,
                        previous.x, previous.y, point.x, point.y,
                        lineColor, 2, gap);
                    previous = point;
                }

                if (path.CleanHit)
                    FillTriangle(pixels, width, height, previous, 6f, AnalysisTheme.AiGreen);
                else if (path.Hit)
                    Circle(pixels, width, height, previous, 4.5f, AnalysisTheme.ProfileBlue);
                else
                    Circle(pixels, width, height, previous, 4f, AnalysisTheme.DpiRed);
            }

            return Finish(pixels, width, height);
        }

        public static Texture2D PhaseRibbon(
            DpiCalibration.Session session, int quadrant, int width = 1600, int height = 220)
        {
            var pixels = NewCanvas(width, height);
            var left = 24f; var right = width - 24f;
            var top = 18f; var bottom = height - 36f;
            for (var i = 0; i <= 4; i++)
            {
                var y = Mathf.Lerp(top, bottom, i / 4f);
                Line(pixels, width, height, left, y, right, y, Grid, 1);
            }
            if (session == null || session.trials == null) return Finish(pixels, width, height);
            var tag = quadrant < 0 ? null :
                quadrant == 0 ? "Q0_right_up" : quadrant == 1 ? "Q1_left_up" :
                quadrant == 2 ? "Q2_left_down" : "Q3_right_down";
            DpiCalibration.Trial chosen = null;
            for (var i = 0; i < session.trials.Count; i++)
            {
                var trial = session.trials[i];
                if (trial.movementQuadrant == tag && trial.samples != null && trial.samples.Count > 2)
                {
                    chosen = trial;
                    break;
                }
            }
            if (chosen == null) return Finish(pixels, width, height);
            var samples = chosen.samples;
            var speeds = new List<float>();
            for (var i = 0; i < samples.Count; i++)
            {
                var s = samples[i];
                var v = 0f;
                if (i > 0)
                {
                    var dt = Mathf.Max(0.0001f, s.t - samples[i - 1].t);
                    v = Vector2.Distance(new Vector2(s.x, s.y),
                        new Vector2(samples[i - 1].x, samples[i - 1].y)) / dt;
                }
                speeds.Add(v);
            }
            var peak = 0.001f;
            for (var i = 0; i < speeds.Count; i++) peak = Mathf.Max(peak, speeds[i]);
            var previous = new Vector2(left, bottom);
            for (var i = 1; i < speeds.Count; i++)
            {
                var x = Mathf.Lerp(left, right, i / (float)(speeds.Count - 1));
                var y = bottom - (bottom - top) * (speeds[i] / peak);
                Line(pixels, width, height, previous.x, previous.y, x, y,
                    AnalysisTheme.ProfileBlue, 3);
                previous = new Vector2(x, y);
            }
            // phase strip: proportional segments
            var y0 = bottom + 12f; var y1 = height - 12f;
            var r = Mathf.Max(0f, chosen.reactionMs);
            var p1 = Mathf.Max(0f, chosen.primaryMovementMs);
            var c1 = Mathf.Max(0f, chosen.correctionMs);
            var d1 = Mathf.Max(0f, chosen.clickDwellMs);
            var total = Mathf.Max(0.001f, r + p1 + c1 + d1);
            var start = 0.08f * (p1 + c1 + d1);
            var fractions = new[] { r / total, start / total,
                Mathf.Max(0f, p1 - start) / total, c1 / total, d1 / total };
            var colors = new[]
            {
                new Color32(165, 150, 180, 255), new Color32(194, 160, 85, 255),
                AnalysisTheme.QuadPurple, new Color32(76, 140, 120, 255),
                new Color32(170, 95, 80, 255)
            };
            var x0 = left;
            for (var i = 0; i < fractions.Length; i++)
            {
                var x1 = x0 + (right - left) * fractions[i];
                Rect(pixels, width, height, x0, y0, x1 - 3f, y1, colors[i]);
                x0 = x1;
            }
            return Finish(pixels, width, height);
        }

        private static bool IsFastSpeedChange(
            List<float> speeds, int index, float averageSpeed)
        {
            if (index <= 0 || index >= speeds.Count) return false;
            var delta = Mathf.Abs(speeds[index] - speeds[index - 1]);
            return delta > Mathf.Max(0.25f, averageSpeed * 0.55f);
        }

        private static void FillTriangle(
            Color32[] pixels, int width, int height,
            Vector2 center, float radius, Color32 color)
        {
            var r = Mathf.CeilToInt(radius);
            for (var y = -r; y <= r; y++)
            {
                var half = Mathf.Max(1, r - Mathf.Abs(y));
                for (var x = -half; x <= half; x++)
                {
                    var px = Mathf.RoundToInt(center.x + x);
                    var py = Mathf.RoundToInt(center.y + y);
                    if (px < 0 || px >= width || py < 0 || py >= height) continue;
                    pixels[py * width + px] = color;
                }
            }
        }

        private static void ArcStroke(
            Color32[] pixels, int width, int height,
            float cx, float cy, float radius,
            float start, float end, Color32 color, int thickness)
        {
            var steps = Mathf.Max(24, Mathf.RoundToInt(Mathf.Abs(end - start) * 1.5f));
            for (var i = 0; i <= steps; i++)
            {
                var a = Mathf.Lerp(start, end, i / (float)steps) * Mathf.Deg2Rad;
                Circle(pixels, width, height,
                    new Vector2(cx + Mathf.Cos(a) * radius, cy + Mathf.Sin(a) * radius),
                    Mathf.Max(1f, thickness * 0.6f), color);
            }
        }

        public static Texture2D Sankey(
            DpiCalibration.Session session, int width = 760, int height = 500)
        {
            var pixels = NewCanvas(width, height);
            if (session == null || session.trials.Count == 0) return Finish(pixels, width, height);

            var directionCounts = new int[8];
            var distanceCounts = new int[3];
            var hitCounts = new int[4];
            var dirDist = new int[8, 3];
            var distHit = new int[3, 4];
            for (var i = 0; i < session.trials.Count; i++)
            {
                var trial = session.trials[i];
                var dir = Mathf.RoundToInt(trial.moveAngleDegrees / 45f) % 8;
                if (dir < 0) dir += 8;
                var dist = trial.errorR < 1f ? 0 : trial.errorR < 2f ? 1 : 2;
                int hit;
                if (trial.hit && trial.adjCount > 0) hit = 3;
                else if (trial.hit) hit = 0;
                else if (trial.errorR < 2f) hit = 1;
                else hit = 2;
                directionCounts[dir]++;
                distanceCounts[dist]++;
                hitCounts[hit]++;
                dirDist[dir, dist]++;
                distHit[dist, hit]++;
            }

            var left = width * 0.16f;
            var middle = width * 0.50f;
            var right = width * 0.84f;
            var top = height * 0.08f;
            var bottom = height * 0.92f;
            var topNodes = LayoutVertical(directionCounts, top, bottom);
            var midNodes = LayoutVertical(distanceCounts, top, bottom);
            var bottomNodes = LayoutVertical(hitCounts, top, bottom);

            for (var d = 0; d < 8; d++)
            {
                for (var m = 0; m < 3; m++)
                {
                    var count = dirDist[d, m];
                    if (count <= 0) continue;
                    HorizontalRibbon(pixels, width, height,
                        topNodes[d], midNodes[m], count, left, middle,
                        DirectionColor(d), 0.24f);
                }
            }

            for (var m = 0; m < 3; m++)
            {
                for (var h = 0; h < 4; h++)
                {
                    var count = distHit[m, h];
                    if (count <= 0) continue;
                    HorizontalRibbon(pixels, width, height,
                        midNodes[m], bottomNodes[h], count, middle, right,
                        HitColor(h), 0.24f);
                }
            }

            for (var i = 0; i < topNodes.Length; i++)
                NodeVertical(pixels, width, height, topNodes[i], left, DirectionColor(i));
            for (var i = 0; i < midNodes.Length; i++)
                NodeVertical(pixels, width, height, midNodes[i], middle,
                    new Color32(158, 199, 183, 255));
            for (var i = 0; i < bottomNodes.Length; i++)
                NodeVertical(pixels, width, height, bottomNodes[i], right, HitColor(i));

            return Finish(pixels, width, height);
        }

        private sealed class SankeyMultiData
        {
            public int[] SourceCounts;
            public int[,] SessionDir;
            public int[] DirCounts;
            public int[,] DirDist;
            public int[] DistCounts;
            public int[] HitCounts;
            public int[,] DistHit;
        }

        private static SankeyMultiData BuildSankeyMultiData(
            List<DpiCalibration.Session> sessions)
        {
            var data = new SankeyMultiData
            {
                SourceCounts = new int[sessions.Count],
                SessionDir = new int[sessions.Count, 8],
                DirCounts = new int[8],
                DirDist = new int[8, 3],
                DistCounts = new int[3],
                HitCounts = new int[4],
                DistHit = new int[3, 4]
            };

            for (var s = 0; s < sessions.Count; s++)
            {
                var trials = sessions[s].trials;
                data.SourceCounts[s] = trials.Count;
                for (var i = 0; i < trials.Count; i++)
                {
                    var trial = trials[i];
                    var dir = Mathf.RoundToInt(trial.moveAngleDegrees / 45f) % 8;
                    if (dir < 0) dir += 8;
                    var dist = trial.errorR < 1f ? 0 : trial.errorR < 2f ? 1 : 2;
                    var hit = HitCategory(trial);
                    data.SessionDir[s, dir]++;
                    data.DirCounts[dir]++;
                    data.DirDist[dir, dist]++;
                    data.DistCounts[dist]++;
                    data.HitCounts[hit]++;
                    data.DistHit[dist, hit]++;
                }
            }

            return data;
        }

        private static int HitCategory(DpiCalibration.Trial trial)
        {
            if (trial.hit && trial.adjCount > 0) return 3;
            if (trial.hit) return 0;
            return trial.errorR < 2f ? 1 : 2;
        }

        public static Texture2D SankeyMulti(
            List<DpiCalibration.Session> sessions, int width = 680, int height = 500)
        {
            var pixels = NewCanvas(width, height);
            if (sessions == null || sessions.Count == 0) return Finish(pixels, width, height);
            if (sessions.Count == 1) return Sankey(sessions[0], width, height);

            var data = BuildSankeyMultiData(sessions);
            var xData = width * 0.08f;
            var xDir = width * 0.36f;
            var xDist = width * 0.64f;
            var xHit = width * 0.92f;
            var top = height * 0.06f;
            var bottom = height * 0.94f;
            var dataNodes = LayoutVertical(data.SourceCounts, top, bottom);
            var dirNodes = LayoutVertical(data.DirCounts, top, bottom);
            var distNodes = LayoutVertical(data.DistCounts, top, bottom);
            var hitNodes = LayoutVertical(data.HitCounts, top, bottom);

            var dataColors = new[]
            {
                AnalysisTheme.Blue, AnalysisTheme.Gold, AnalysisTheme.Teal
            };
            for (var s = 0; s < sessions.Count; s++)
            {
                for (var d = 0; d < 8; d++)
                {
                    var count = data.SessionDir[s, d];
                    if (count <= 0) continue;
                    HorizontalRibbon(pixels, width, height,
                        dataNodes[s], dirNodes[d], count, xData, xDir,
                        dataColors[s % dataColors.Length], 0.30f);
                }
            }

            for (var d = 0; d < 8; d++)
            {
                for (var m = 0; m < 3; m++)
                {
                    var count = data.DirDist[d, m];
                    if (count <= 0) continue;
                    HorizontalRibbon(pixels, width, height,
                        dirNodes[d], distNodes[m], count, xDir, xDist,
                        new Color32(120, 138, 150, 255), 0.20f);
                }
            }

            for (var m = 0; m < 3; m++)
            {
                for (var h = 0; h < 4; h++)
                {
                    var count = data.DistHit[m, h];
                    if (count <= 0) continue;
                    HorizontalRibbon(pixels, width, height,
                        distNodes[m], hitNodes[h], count, xDist, xHit,
                        HitColor(h), 0.24f);
                }
            }

            for (var s = 0; s < dataNodes.Length; s++)
                NodeVertical(pixels, width, height, dataNodes[s], xData,
                    dataColors[s % dataColors.Length]);
            for (var i = 0; i < dirNodes.Length; i++)
                NodeVertical(pixels, width, height, dirNodes[i], xDir,
                    new Color32(93, 118, 136, 255));
            for (var i = 0; i < distNodes.Length; i++)
                NodeVertical(pixels, width, height, distNodes[i], xDist,
                    new Color32(158, 170, 165, 255));
            for (var i = 0; i < hitNodes.Length; i++)
                NodeVertical(pixels, width, height, hitNodes[i], xHit, HitColor(i));

            return Finish(pixels, width, height);
        }

        public static string SankeyMultiHitTest(
            List<DpiCalibration.Session> sessions, float normalizedX, float normalizedY)
        {
            if (sessions == null || sessions.Count < 2) return string.Empty;
            const float width = 680f;
            const float height = 500f;
            var data = BuildSankeyMultiData(sessions);
            var xData = width * 0.08f;
            var xDir = width * 0.36f;
            var xDist = width * 0.64f;
            var xHit = width * 0.92f;
            var top = height * 0.06f;
            var bottom = height * 0.94f;
            var x = normalizedX * width;
            var y = normalizedY * height;
            var tolerance = width * 0.035f;

            if (Mathf.Abs(x - xData) < tolerance)
            {
                var nodes = LayoutVertical(data.SourceCounts, top, bottom);
                for (var i = 0; i < nodes.Length; i++)
                    if (y >= nodes[i].Top - 8f && y <= nodes[i].Bottom + 8f)
                        return "对比数据 " + (i + 1) + " · " + data.SourceCounts[i] + " 发";
            }
            if (Mathf.Abs(x - xDir) < tolerance)
            {
                var nodes = LayoutVertical(data.DirCounts, top, bottom);
                for (var i = 0; i < nodes.Length; i++)
                    if (y >= nodes[i].Top - 8f && y <= nodes[i].Bottom + 8f)
                        return "方位 " + PetalChart.DirectionNames[i] + " · " + data.DirCounts[i] + " 发";
            }
            if (Mathf.Abs(x - xDist) < tolerance)
            {
                var nodes = LayoutVertical(data.DistCounts, top, bottom);
                var names = new[] { "短距离", "中距离", "长距离" };
                for (var i = 0; i < nodes.Length; i++)
                    if (y >= nodes[i].Top - 8f && y <= nodes[i].Bottom + 8f)
                        return names[i] + " · " + data.DistCounts[i] + " 发";
            }
            if (Mathf.Abs(x - xHit) < tolerance)
            {
                var nodes = LayoutVertical(data.HitCounts, top, bottom);
                var names = new[] { "一次命中", "少数落空", "多次落空", "微调且命中" };
                for (var i = 0; i < nodes.Length; i++)
                    if (y >= nodes[i].Top - 8f && y <= nodes[i].Bottom + 8f)
                        return names[i] + " · " + data.HitCounts[i] + " 发";
            }
            return string.Empty;
        }

        private static void HorizontalRibbon(
            Color32[] pixels, int width, int height,
            NodeSpan from, NodeSpan to, int count,
            float x0, float x1, Color32 color, float alpha)
        {
            var thickness = Mathf.Clamp(4f + count * 0.8f, 5f, 18f);
            var control = (x1 - x0) * 0.45f;
            var xStart = Mathf.RoundToInt(Mathf.Min(x0, x1));
            var xEnd = Mathf.RoundToInt(Mathf.Max(x0, x1));
            for (var x = xStart; x <= xEnd; x++)
            {
                var t = Mathf.Clamp01((x - x0) / (x1 - x0));
                var it = 1f - t;
                var y = it * it * it * from.Center +
                        3f * it * it * t * (from.Center) +
                        3f * it * t * t * to.Center +
                        t * t * t * to.Center;
                var half = thickness * Mathf.Lerp(0.8f, 1.1f, t) * 0.5f;
                var y0 = Mathf.RoundToInt(y - half);
                var y1 = Mathf.RoundToInt(y + half);
                for (var py = y0; py <= y1; py++)
                {
                    if (x < 0 || x >= width || py < 0 || py >= height) continue;
                    var index = py * width + x;
                    var dst = pixels[index];
                    var baseColor = new Color32(251, 250, 245, 255);
                    pixels[index] = new Color32(
                        (byte)Mathf.Lerp(baseColor.r, color.r, alpha),
                        (byte)Mathf.Lerp(baseColor.g, color.g, alpha),
                        (byte)Mathf.Lerp(baseColor.b, color.b, alpha), 255);
                }
            }
        }

        public static string SankeyHitTest(
            DpiCalibration.Session session, float normalizedX, float normalizedY)
        {
            if (session == null || session.trials.Count == 0) return string.Empty;
            var directionCounts = new int[8];
            var distanceCounts = new int[3];
            var hitCounts = new int[4];
            for (var i = 0; i < session.trials.Count; i++)
            {
                var trial = session.trials[i];
                var dir = Mathf.RoundToInt(trial.moveAngleDegrees / 45f) % 8;
                if (dir < 0) dir += 8;
                var dist = trial.errorR < 1f ? 0 : trial.errorR < 2f ? 1 : 2;
                int hit;
                if (trial.hit && trial.adjCount > 0) hit = 3;
                else if (trial.hit) hit = 0;
                else if (trial.errorR < 2f) hit = 1;
                else hit = 2;
                directionCounts[dir]++;
                distanceCounts[dist]++;
                hitCounts[hit]++;
            }

            const float width = 760f;
            const float height = 500f;
            var left = width * 0.16f;
            var middle = width * 0.50f;
            var right = width * 0.84f;
            var top = height * 0.08f;
            var bottom = height * 0.92f;
            var x = normalizedX * width;
            var y = normalizedY * height;
            var topNodes = LayoutVertical(directionCounts, top, bottom);
            var midNodes = LayoutVertical(distanceCounts, top, bottom);
            var bottomNodes = LayoutVertical(hitCounts, top, bottom);
            var tolerance = width * 0.035f;

            if (Mathf.Abs(x - left) < tolerance)
            {
                for (var i = 0; i < topNodes.Length; i++)
                {
                    if (y >= topNodes[i].Top - 8f && y <= topNodes[i].Bottom + 8f)
                        return "方位 " + PetalChart.DirectionNames[i] + " · " + directionCounts[i] + " 发";
                }
            }

            if (Mathf.Abs(x - middle) < tolerance)
            {
                var names = new[] { "短距离", "中距离", "长距离" };
                for (var i = 0; i < midNodes.Length; i++)
                {
                    if (y >= midNodes[i].Top - 8f && y <= midNodes[i].Bottom + 8f)
                        return names[i] + " · " + distanceCounts[i] + " 发";
                }
            }

            if (Mathf.Abs(x - right) < tolerance)
            {
                var names = new[] { "一次命中", "少数落空", "多次落空", "微调且命中" };
                for (var i = 0; i < bottomNodes.Length; i++)
                {
                    if (y >= bottomNodes[i].Top - 8f && y <= bottomNodes[i].Bottom + 8f)
                        return names[i] + " · " + hitCounts[i] + " 发";
                }
            }

            return string.Empty;
        }

        private struct NodeSpan
        {
            public float Top;
            public float Bottom;
            public float Center;
        }

        private static NodeSpan[] LayoutVertical(int[] counts, float top, float bottom)
        {
            var result = new NodeSpan[counts.Length];
            var total = 0;
            for (var i = 0; i < counts.Length; i++) total += counts[i];
            total = Mathf.Max(1, total);
            var gap = 10f;
            var available = bottom - top - gap * (counts.Length - 1);
            var y = top;
            for (var i = 0; i < counts.Length; i++)
            {
                var h = available * counts[i] / total;
                if (h < 5f) h = 5f;
                result[i] = new NodeSpan { Top = y, Bottom = y + h, Center = y + h * 0.5f };
                y += h + gap;
            }

            return result;
        }

        private static void NodeVertical(
            Color32[] pixels, int width, int height, NodeSpan span, float x, Color32 color)
        {
            var half = 7f;
            Rect(pixels, width, height, x - half, span.Top, x + half, span.Bottom, color);
            Circle(pixels, width, height, new Vector2(x, span.Top), half, color);
            Circle(pixels, width, height, new Vector2(x, span.Bottom), half, color);
        }

        private static Color32 DirectionColor(int direction)
        {
            var colors = new[]
            {
                new Color32(31, 78, 121, 255), new Color32(75, 46, 131, 255),
                new Color32(15, 107, 98, 255), new Color32(47, 125, 91, 255),
                new Color32(176, 132, 42, 255), new Color32(192, 57, 43, 255),
                new Color32(104, 74, 50, 255), new Color32(93, 112, 104, 255)
            };
            return colors[direction % colors.Length];
        }

        private static Color32 HitColor(int hit)
        {
            return hit == 0 ? Teal : hit == 1 ? new Color32(176, 132, 42, 255)
                : hit == 2 ? Red : Purple;
        }

        private static Color32 DpiShade(int dpi, int minDpi, int maxDpi)
        {
            if (maxDpi <= 0 || maxDpi == minDpi) return LightTeal;
            var t = Mathf.InverseLerp(minDpi, maxDpi, dpi);
            return Color32.Lerp(LightTeal, Navy, t);
        }

        private static float Quantile(List<float> values, float q)
        {
            if (values.Count == 0) return 0f;
            var index = Mathf.Clamp(Mathf.RoundToInt(q * (values.Count - 1)), 0, values.Count - 1);
            return values[index];
        }

        private static float MapY(float value, float min, float max, float top, float bottom)
        {
            return Mathf.Lerp(bottom, top, Mathf.InverseLerp(min, max, value));
        }

        private static Color32[] NewCanvas(int width, int height)
        {
            var pixels = new Color32[width * height];
            for (var i = 0; i < pixels.Length; i++) pixels[i] = Paper;
            return pixels;
        }

        private static void DrawAxes(
            Color32[] pixels, int width, int height, float left, float top, float right, float bottom)
        {
            for (var i = 0; i <= 4; i++)
            {
                var x = Mathf.Lerp(left, right, i / 4f);
                Line(pixels, width, height, x, top, x, bottom, Grid, 1);
                var y = Mathf.Lerp(top, bottom, i / 4f);
                Line(pixels, width, height, left, y, right, y, Grid, 1);
            }

            Line(pixels, width, height, left, top, left, bottom, Axis, 2);
            Line(pixels, width, height, left, bottom, right, bottom, Axis, 2);
        }

        private static void Outline(
            Color32[] pixels, int width, int height,
            float x0, float y0, float x1, float y1, Color32 color)
        {
            Line(pixels, width, height, x0, y0, x1, y0, color, 1);
            Line(pixels, width, height, x1, y0, x1, y1, color, 1);
            Line(pixels, width, height, x1, y1, x0, y1, color, 1);
            Line(pixels, width, height, x0, y1, x0, y0, color, 1);
        }

        private static void RoundedBar(
            Color32[] pixels, int width, int height,
            float x0, float y0, float x1, float y1, Color32 color)
        {
            var radius = Mathf.Min(4f, Mathf.Abs(x1 - x0) * 0.35f);
            Rect(pixels, width, height, x0 + radius, y0, x1 - radius, y1, color);
            Circle(pixels, width, height, new Vector2(x0 + radius, y0 + radius), radius, color);
            Circle(pixels, width, height, new Vector2(x1 - radius, y0 + radius), radius, color);
        }

        private static void Rect(
            Color32[] pixels, int width, int height,
            float x0, float y0, float x1, float y1, Color32 color)
        {
            var ax = Mathf.RoundToInt(Mathf.Min(x0, x1));
            var bx = Mathf.RoundToInt(Mathf.Max(x0, x1));
            var ay = Mathf.RoundToInt(Mathf.Min(y0, y1));
            var by = Mathf.RoundToInt(Mathf.Max(y0, y1));
            for (var y = Mathf.Max(0, ay); y <= Mathf.Min(height - 1, by); y++)
            {
                for (var x = Mathf.Max(0, ax); x <= Mathf.Min(width - 1, bx); x++)
                {
                    pixels[y * width + x] = color;
                }
            }
        }

        private static void DashedLine(
            Color32[] pixels, int width, int height,
            float x0, float y0, float x1, float y1, Color32 color, int thickness,
            float gap = 4f)
        {
            var steps = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(
                new Vector2(x0, y0), new Vector2(x1, y1))));
            const float dash = 3f;
            var period = Mathf.Max(1f, dash + Mathf.Clamp(gap, 0.5f, 12f));
            for (var i = 0; i <= steps; i++)
            {
                if (i % period > dash) continue;
                var t = i / (float)steps;
                Circle(pixels, width, height,
                    new Vector2(Mathf.Lerp(x0, x1, t), Mathf.Lerp(y0, y1, t)),
                    Mathf.Max(0.7f, thickness * 0.5f), color);
            }
        }

        private static void Line(
            Color32[] pixels, int width, int height,
            float x0, float y0, float x1, float y1, Color32 color, int thickness)
        {
            var steps = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(
                new Vector2(x0, y0), new Vector2(x1, y1))));
            for (var i = 0; i <= steps; i++)
            {
                var t = i / (float)steps;
                Circle(pixels, width, height,
                    new Vector2(Mathf.Lerp(x0, x1, t), Mathf.Lerp(y0, y1, t)),
                    Mathf.Max(0.7f, thickness * 0.5f), color);
            }
        }

        private static void CircleOutline(
            Color32[] pixels, int width, int height,
            float cx, float cy, float radius, Color32 color, int thickness)
        {
            var steps = Mathf.Max(48, Mathf.RoundToInt(radius * 4f));
            for (var i = 0; i < steps; i++)
            {
                var a = i / (float)steps * Mathf.PI * 2f;
                Circle(pixels, width, height,
                    new Vector2(cx + Mathf.Cos(a) * radius, cy + Mathf.Sin(a) * radius),
                    Mathf.Max(0.7f, thickness * 0.5f), color);
            }
        }

        private static void Circle(
            Color32[] pixels, int width, int height,
            Vector2 center, float radius, Color32 color)
        {
            var r = Mathf.CeilToInt(radius);
            for (var y = -r; y <= r; y++)
            {
                for (var x = -r; x <= r; x++)
                {
                    if (x * x + y * y > radius * radius) continue;
                    var px = Mathf.RoundToInt(center.x + x);
                    var py = Mathf.RoundToInt(center.y + y);
                    if (px < 0 || px >= width || py < 0 || py >= height) continue;
                    pixels[py * width + px] = color;
                }
            }
        }

        private static readonly string[] GlyphA = { "01110","10001","10001","11111","10001","10001","10001" };
        private static readonly string[] GlyphB = { "11110","10001","10001","11110","10001","10001","11110" };
        private static readonly string[] GlyphC = { "01111","10000","10000","10000","10000","10000","01111" };
        private static readonly string[] GlyphD = { "11110","10001","10001","10001","10001","10001","11110" };
        private static readonly string[] GlyphE = { "11111","10000","10000","11110","10000","10000","11111" };
        private static readonly string[] GlyphF = { "11111","10000","10000","11110","10000","10000","10000" };

        private static void DrawGlyph(
            Color32[] pixels, int width, int height, string letter,
            float x, float y, Color32 color, float scale)
        {
            string[] glyph;
            switch (letter)
            {
                case "A": glyph = GlyphA; break;
                case "B": glyph = GlyphB; break;
                case "C": glyph = GlyphC; break;
                case "D": glyph = GlyphD; break;
                case "E": glyph = GlyphE; break;
                default: glyph = GlyphF; break;
            }
            for (var row = 0; row < glyph.Length; row++)
            {
                for (var col = 0; col < glyph[row].Length; col++)
                {
                    if (glyph[row][col] != '1') continue;
                    var px = Mathf.RoundToInt(x + col * scale);
                    var py = Mathf.RoundToInt(y + row * scale);
                    if (px >= 0 && px < width && py >= 0 && py < height)
                        pixels[py * width + px] = color;
                }
            }
        }

        private static Texture2D Finish(Color32[] pixels, int width, int height)
        {
            // Texture rows start at the visual bottom. All dashboard charts are
            // drawn in screen coordinates (top = small row), so flip once here.
            for (var y = 0; y < height / 2; y++)
            {
                var oy = height - 1 - y;
                for (var x = 0; x < width; x++)
                {
                    var a = y * width + x;
                    var b = oy * width + x;
                    var tmp = pixels[a];
                    pixels[a] = pixels[b];
                    pixels[b] = tmp;
                }
            }

            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.SetPixels32(pixels);
            texture.Apply(true, false);
            return texture;
        }
    }
}
