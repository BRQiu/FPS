using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace SixTargets
{
    /// <summary>
    /// One speed/time curve per trial in the selected direction.
    /// X is each trial's normalized aiming time, Y is the aim speed.
    /// </summary>
    public static class DirectionProfile
    {
        private const int Bins = 48;
        private static readonly Color32 Paper = new Color32(0, 0, 0, 0);
        private static readonly Color32 Grid = AnalysisTheme.ChartGrid;
        private static readonly Color32 Axis = AnalysisTheme.ChartAxis;

        private static readonly Color32[] Palette =
        {
            new Color32(47, 125, 91, 255),
            new Color32(31, 78, 121, 255),
            new Color32(192, 57, 43, 255),
            new Color32(176, 132, 42, 255),
            new Color32(75, 46, 131, 255),
            new Color32(15, 107, 98, 255)
        };

        public static int CountCurves(DpiCalibration.Session session, int direction)
        {
            if (session == null) return 0;
            var count = 0;
            for (var i = 0; i < session.trials.Count; i++)
            {
                var trial = session.trials[i];
                if (trial.samples == null || trial.samples.Count < 2) continue;
                if (DirectionOf(trial.moveAngleDegrees) == direction) count++;
            }

            return count;
        }

        public static string Advice(DpiCalibration.Session session, int direction)
        {
            if (session == null) return "当前还没有足够的数据，先完成几次训练再做分析。";
            var trials = 0;
            var hits = 0;
            var errorSum = 0f;
            var samples = 0;
            var speedSum = 0f;
            var peak = 0f;
            var peakTime = 0f;
            for (var t = 0; t < session.trials.Count; t++)
            {
                var trial = session.trials[t];
                if (trial.samples == null || trial.samples.Count < 2) continue;
                if (DirectionOf(trial.moveAngleDegrees) != direction) continue;
                trials++;
                if (trial.hit) hits++;
                errorSum += trial.errorR;
                var start = trial.samples[0].t;
                var duration = trial.samples[trial.samples.Count - 1].t - start;
                if (duration <= 0.0001f) continue;
                for (var i = 1; i < trial.samples.Count; i++)
                {
                    var a = trial.samples[i - 1];
                    var b = trial.samples[i];
                    var dt = b.t - a.t;
                    if (dt <= 0.00001f) continue;
                    var dx = b.x - a.x;
                    var dy = b.y - a.y;
                    var speed = Mathf.Sqrt(dx * dx + dy * dy) / dt;
                    samples++;
                    speedSum += speed;
                    if (speed <= peak) continue;
                    peak = speed;
                    peakTime = Mathf.Clamp01((b.t - start) / duration);
                }
            }

            if (trials == 0 || samples == 0) return "这个方向还没有足够轨迹，先多打几局积累样本。";
            var average = speedSum / samples;
            var hitRate = hits / (float)trials;
            var error = errorSum / trials;
            var sb = new System.Text.StringBuilder();
            sb.Append("这个方向目前有 ").Append(trials).Append(" 条轨迹，命中 ")
              .Append(hits).Append(" 条，平均误差 ").Append(error.ToString("0.00"))
              .Append("R。平均速度 ").Append(average.ToString("0.000"))
              .Append("，最快 ").Append(peak.ToString("0.000"))
              .Append("，出现在 ").Append((peakTime * 100f).ToString("0")).Append("% 进度，");
            if (peakTime < 0.35f) sb.Append("起手很快，但后半段容易掉速。");
            else if (peakTime > 0.65f) sb.Append("起手偏慢，速度在后半段才提起来。");
            else sb.Append("速度主要集中在中间段，节奏比较平均。");
            if (hitRate < 0.5f) sb.Append("当前命中率偏低，建议先降速稳住落点，再逐步加快。");
            else if (error > 1f) sb.Append("落点还比较散，建议先练准度，不要一味追速度。");
            else sb.Append("落点控制还可以，可以继续提高起手速度。");
            return sb.ToString();
        }

        private sealed class ProfileStats
        {
            public float[] Mean;
            public float[] Std;
            public bool[] Valid;
        }

        public static Texture2D Render(
            DpiCalibration.Session session,
            int direction,
            int width = 1000,
            int height = 200)
        {
            var pixels = new Color32[width * height];
            for (var i = 0; i < pixels.Length; i++) pixels[i] = Paper;

            var left = 46f;
            var right = width - 12f;
            var top = 12f;
            var bottom = height - 26f;

            DrawGrid(pixels, width, height, left, right, top, bottom);

            var maxSpeed = 0.0001f;
            var curves = BuildCurves(session, direction, ref maxSpeed);
            var stats = BuildStats(curves, ref maxSpeed);

            DrawBand(pixels, width, height, left, right, top, bottom,
                maxSpeed, stats);
            DrawMean(pixels, width, height, left, right, top, bottom,
                maxSpeed, stats);

            return CreateTexture(pixels, width, height);
        }

        private static void DrawGrid(
            Color32[] pixels, int width, int height,
            float left, float right, float top, float bottom)
        {
            for (var g = 0; g <= 4; g++)
            {
                var x = Mathf.Lerp(left, right, g / 4f);
                Line(pixels, width, height, x, top, x, bottom, Grid, 1);
                var y = Mathf.Lerp(top, bottom, g / 4f);
                Line(pixels, width, height, left, y, right, y, Grid, 1);
            }

            Line(pixels, width, height, left, top, left, bottom, Axis, 2);
            Line(pixels, width, height, left, top, right, top, Axis, 2);
        }

        private static List<List<Vector2>> BuildCurves(
            DpiCalibration.Session session, int direction, ref float maxSpeed)
        {
            var curves = new List<List<Vector2>>();
            if (session == null) return curves;

            for (var t = 0; t < session.trials.Count; t++)
            {
                var trial = session.trials[t];
                if (trial.samples == null || trial.samples.Count < 2) continue;
                if (DirectionOf(trial.moveAngleDegrees) != direction) continue;

                var start = trial.samples[0].t;
                var duration = trial.samples[trial.samples.Count - 1].t - start;
                if (duration <= 0.0001f) continue;

                var curve = new List<Vector2>();
                for (var i = 1; i < trial.samples.Count; i++)
                {
                    var a = trial.samples[i - 1];
                    var b = trial.samples[i];
                    var dt = b.t - a.t;
                    if (dt <= 0.00001f) continue;
                    var dx = b.x - a.x;
                    var dy = b.y - a.y;
                    var speed = Mathf.Sqrt(dx * dx + dy * dy) / dt;
                    maxSpeed = Mathf.Max(maxSpeed, speed);
                    curve.Add(new Vector2(
                        Mathf.Clamp01((b.t - start) / duration), speed));
                }

                if (curve.Count >= 2) curves.Add(curve);
            }

            return curves;
        }

        private static ProfileStats BuildStats(
            List<List<Vector2>> curves, ref float maxSpeed)
        {
            var buckets = new List<float>[Bins];
            for (var i = 0; i < Bins; i++) buckets[i] = new List<float>();
            for (var c = 0; c < curves.Count; c++)
            {
                var curve = curves[c];
                for (var i = 0; i < curve.Count; i++)
                {
                    var bin = Mathf.RoundToInt(curve[i].x * (Bins - 1));
                    buckets[bin].Add(curve[i].y);
                }
            }

            var stats = new ProfileStats
            {
                Mean = new float[Bins],
                Std = new float[Bins],
                Valid = new bool[Bins]
            };

            for (var i = 0; i < Bins; i++)
            {
                var list = buckets[i];
                if (list.Count == 0) continue;
                stats.Valid[i] = true;
                var sum = 0f;
                for (var j = 0; j < list.Count; j++) sum += list[j];
                stats.Mean[i] = sum / list.Count;

                var variance = 0f;
                for (var j = 0; j < list.Count; j++)
                {
                    var d = list[j] - stats.Mean[i];
                    variance += d * d;
                }

                stats.Std[i] = Mathf.Sqrt(variance / list.Count);
                maxSpeed = Mathf.Max(maxSpeed, stats.Mean[i] + stats.Std[i]);
            }

            return stats;
        }

        private static void DrawBand(
            Color32[] pixels, int width, int height,
            float left, float right, float top, float bottom,
            float maxSpeed, ProfileStats stats)
        {
            var bandColor = new Color32(225, 238, 248, 255);
            for (var x = Mathf.RoundToInt(left); x <= Mathf.RoundToInt(right); x++)
            {
                var normalized = (x - left) / (right - left) * (Bins - 1);
                var i0 = Mathf.Clamp(Mathf.FloorToInt(normalized), 0, Bins - 1);
                var i1 = Mathf.Clamp(i0 + 1, 0, Bins - 1);
                if (!stats.Valid[i0] && !stats.Valid[i1]) continue;
                var f = normalized - i0;
                var m = Mathf.Lerp(stats.Mean[i0], stats.Mean[i1], f);
                var s = Mathf.Lerp(stats.Std[i0], stats.Std[i1], f);
                var upper = YValue(m + s, maxSpeed, top, bottom);
                var lower = YValue(m - s, maxSpeed, top, bottom);
                Line(pixels, width, height, x, lower, x, upper, bandColor, 2);
            }
        }

        private static void DrawMean(
            Color32[] pixels, int width, int height,
            float left, float right, float top, float bottom,
            float maxSpeed, ProfileStats stats)
        {
            var meanColor = AnalysisTheme.Cyan;
            Vector2? previousPoint = null;
            for (var x = Mathf.RoundToInt(left); x <= Mathf.RoundToInt(right); x++)
            {
                var normalized = (x - left) / (right - left) * (Bins - 1);
                var i0 = Mathf.Clamp(Mathf.FloorToInt(normalized), 0, Bins - 1);
                var i1 = Mathf.Clamp(i0 + 1, 0, Bins - 1);
                var f = normalized - i0;
                var smooth = f * f * (3f - 2f * f);
                var value = Mathf.Lerp(stats.Mean[i0], stats.Mean[i1], smooth);
                var point = new Vector2(x, YValue(value, maxSpeed, top, bottom));
                if (previousPoint.HasValue)
                {
                    Line(pixels, width, height,
                        previousPoint.Value.x, previousPoint.Value.y,
                        point.x, point.y, meanColor, 3);
                }

                previousPoint = point;
            }
        }

        private static Texture2D CreateTexture(Color32[] pixels, int width, int height)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, true);
            texture.filterMode = FilterMode.Trilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.SetPixels32(pixels);
            texture.Apply(true, false);
            return texture;
        }

        private static float YValue(float speed, float maxSpeed, float top, float bottom)
        {
            // Texture rows start at the visual bottom; 0 speed must sit at the
            // bottom, increasing values must grow upward.
            return Mathf.Lerp(top, bottom, Mathf.Clamp01(speed / maxSpeed));
        }

        private static int DirectionOf(float angle)
        {
            var bin = Mathf.RoundToInt(angle / 45f) % 8;
            if (bin < 0) bin += 8;
            return bin;
        }

        private static void Line(
            Color32[] pixels,
            int width,
            int height,
            float x0,
            float y0,
            float x1,
            float y1,
            Color32 color,
            int thickness)
        {
            var steps = Mathf.Max(1, Mathf.CeilToInt(Mathf.Max(
                Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0))));
            for (var i = 0; i <= steps; i++)
            {
                var t = i / (float)steps;
                Circle(pixels, width, height,
                    new Vector2(Mathf.Lerp(x0, x1, t), Mathf.Lerp(y0, y1, t)),
                    Mathf.Max(0.8f, thickness * 0.5f), color);
            }
        }

        private static void Circle(
            Color32[] pixels,
            int width,
            int height,
            Vector2 center,
            float radius,
            Color32 color)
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
    }
}
