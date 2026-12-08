using System.Collections.Generic;
using UnityEngine;

namespace SixTargets
{
    /// <summary>
    /// Eight equal petals (45 degrees each), one per target direction.
    /// Inside each petal three bars represent:
    ///   1. out-of-capture pointer events (oobCount)
    ///   2. micro-adjustments (adjCount)
    ///   3. click misses
    /// </summary>
    public static class PetalChart
    {
        private const int Size = 1280;
        private const float Center = Size * 0.5f;
        private const float InnerRadius = Size * 0.122f;
        private const float OuterRadius = Size * 0.393f;
        private const int Petals = 8;
        private const float PetalSpan = 45f;
        private const float PetalGap = 6f;
        private const float VisualSpan = PetalSpan - PetalGap;

        private static readonly Color32 Paper = new Color32(0, 0, 0, 0);
        private static readonly Color32 Ink = new Color32(42, 57, 69, 255);
        private static readonly Color32 Grid = AnalysisTheme.ChartGrid;
        private static readonly Color32 HitZone = new Color32(237, 247, 240, 255);
        private static readonly Color32 MissPetal = new Color32(247, 230, 230, 255);
        private static readonly Color32 ShotFill = new Color32(248, 235, 233, 255);
        private static readonly Color32 PaleWarm = new Color32(247, 235, 214, 255);
        private static readonly Color32 Gap = new Color32(0, 0, 0, 0);
        private static readonly Color32 Separator = new Color32(183, 178, 166, 255);

        private static readonly Color32 Oob = new Color32(108, 132, 148, 255);
        private static readonly Color32 OobPale = new Color32(222, 235, 244, 255);
        private static readonly Color32 Adj = new Color32(168, 135, 84, 255);
        private static readonly Color32 AdjPale = new Color32(247, 235, 214, 255);
        private static readonly Color32 Miss = AnalysisTheme.Red;
        private static readonly Color32 MissPale = new Color32(244, 222, 218, 255);

        public static readonly string[] DirectionNames =
        {
            "右", "右上", "上", "左上", "左", "左下", "下", "右下"
        };

        public static Texture2D Render(DpiCalibration.Session session, int selected = -1)
        {
            var pixels = new Color32[Size * Size];
            for (var i = 0; i < pixels.Length; i++) pixels[i] = Paper;
            if (selected >= 0 && selected < Petals)
            {
                var center = selected * PetalSpan;
                FillPetal(pixels, center - VisualSpan * 0.5f,
                    center + VisualSpan * 0.5f, AnalysisTheme.SelectedFill);
            }

            var oob = new int[Petals];
            var adj = new int[Petals];
            var miss = new int[Petals];
            var shots = new int[Petals];
            if (session != null)
            {
                for (var i = 0; i < session.trials.Count; i++)
                {
                    var trial = session.trials[i];
                    var bin = DirectionBin(trial.moveAngleDegrees);
                    shots[bin]++;
                    oob[bin] += trial.oobCount;
                    adj[bin] += trial.adjCount;
                    if (!trial.hit) miss[bin]++;
                }
            }

            var max = 1;
            var maxShots = 1;
            for (var i = 0; i < Petals; i++)
            {
                max = Mathf.Max(max, oob[i]);
                max = Mathf.Max(max, adj[i]);
                max = Mathf.Max(max, miss[i]);
                maxShots = Mathf.Max(maxShots, shots[i]);
            }

            for (var petal = 0; petal < Petals; petal++)
            {
                var center = petal * PetalSpan;
                var left = center - VisualSpan * 0.5f;
                var right = center + VisualSpan * 0.5f;
                Line(pixels, Point(left, InnerRadius), Point(left, OuterRadius), Separator, 8);
                Line(pixels, Point(right, InnerRadius), Point(right, OuterRadius), Separator, 8);
                Arc(pixels, OuterRadius, left, right, Separator, 6, false);
            }

            LineCircle(pixels, InnerRadius, Ink, 8f);
            if (selected >= 0 && selected < Petals)
            {
                var center = selected * PetalSpan;
                Arc(pixels, OuterRadius + 12f, center - VisualSpan * 0.5f,
                    center + VisualSpan * 0.5f, AnalysisTheme.Gold, 8, false);
            }

            var groupWidth = VisualSpan * 0.68f;
            var barWidth = groupWidth / 3.55f;
            for (var petal = 0; petal < Petals; petal++)
            {
                var screenCenter = petal * PetalSpan;
                var values = new[] { oob[petal], adj[petal], miss[petal] };
                var colors = new[] { Oob, Adj, Miss };
                for (var b = 0; b < 3; b++)
                {
                    var angle = screenCenter + (b - 1) * (barWidth + 1.2f);
                    var length = Mathf.Lerp(InnerRadius, OuterRadius,
                        Mathf.Clamp01(values[b] / (float)max));
                    DrawBar(pixels, angle, barWidth * 0.82f, InnerRadius,
                        length, colors[b]);
                }

                // Outer shot total: an arc that grows symmetrically to both sides.
                var halfSpan = VisualSpan * 0.42f *
                    Mathf.Clamp01(shots[petal] / (float)maxShots);
                if (halfSpan > 0.15f)
                {
                    CapsuleArc(pixels, OuterRadius + 40f, 18f,
                        screenCenter - halfSpan, screenCenter + halfSpan,
                        new Color32(63, 92, 82, 255));
                }
            }

            DrawScatter(pixels, session);

            return Finish(pixels);
        }

        public static Texture2D RenderPair(
            DpiCalibration.Session primary, DpiCalibration.Session compare, int selected = -1)
        {
            if (primary == null) return Render(compare);
            if (compare == null) return Render(primary);

            var pixels = new Color32[Size * Size];
            for (var i = 0; i < pixels.Length; i++) pixels[i] = Paper;
            if (selected >= 0 && selected < Petals)
            {
                var center = selected * PetalSpan;
                FillPetal(pixels, center - VisualSpan * 0.5f,
                    center + VisualSpan * 0.5f, AnalysisTheme.SelectedFill);
            }

            var aOob = new int[Petals];
            var aAdj = new int[Petals];
            var aMiss = new int[Petals];
            var aShots = new int[Petals];
            var bOob = new int[Petals];
            var bAdj = new int[Petals];
            var bMiss = new int[Petals];
            var bShots = new int[Petals];
            FillCounts(primary, aOob, aAdj, aMiss, aShots);
            FillCounts(compare, bOob, bAdj, bMiss, bShots);

            var max = 1;
            var maxShots = 1;
            for (var i = 0; i < Petals; i++)
            {
                max = Mathf.Max(max, aOob[i]);
                max = Mathf.Max(max, aAdj[i]);
                max = Mathf.Max(max, aMiss[i]);
                max = Mathf.Max(max, bOob[i]);
                max = Mathf.Max(max, bAdj[i]);
                max = Mathf.Max(max, bMiss[i]);
                maxShots = Mathf.Max(maxShots, aShots[i]);
                maxShots = Mathf.Max(maxShots, bShots[i]);
            }

            for (var petal = 0; petal < Petals; petal++)
            {
                var center = petal * PetalSpan;
                var left = center - VisualSpan * 0.5f;
                var right = center + VisualSpan * 0.5f;
                Line(pixels, Point(left, InnerRadius), Point(left, OuterRadius), Separator, 8);
                Line(pixels, Point(right, InnerRadius), Point(right, OuterRadius), Separator, 8);
                Arc(pixels, OuterRadius, left, right, Separator, 6, false);
            }

            LineCircle(pixels, InnerRadius, Ink, 8f);
            if (selected >= 0 && selected < Petals)
            {
                var center = selected * PetalSpan;
                Arc(pixels, OuterRadius + 12f, center - VisualSpan * 0.5f,
                    center + VisualSpan * 0.5f, AnalysisTheme.Gold, 8, false);
            }

            var groupWidth = VisualSpan * 0.66f;
            var barWidth = groupWidth / 5.2f;
            for (var petal = 0; petal < Petals; petal++)
            {
                var center = petal * PetalSpan;
                DrawPairBars(pixels, center, barWidth, InnerRadius, OuterRadius, max,
                    bOob[petal], bAdj[petal], bMiss[petal], OobPale, AdjPale, MissPale, -1.9f);
                DrawPairBars(pixels, center, barWidth, InnerRadius, OuterRadius, max,
                    aOob[petal], aAdj[petal], aMiss[petal], Oob, Adj, Miss, 1.9f);

                var aHalf = VisualSpan * 0.40f * Mathf.Clamp01(aShots[petal] / (float)maxShots);
                var bHalf = VisualSpan * 0.40f * Mathf.Clamp01(bShots[petal] / (float)maxShots);
                if (bHalf > 0.15f)
                    CapsuleArc(pixels, OuterRadius + 64f, 12f,
                        center - bHalf, center + bHalf, new Color32(204, 216, 224, 255));
                if (aHalf > 0.15f)
                    CapsuleArc(pixels, OuterRadius + 40f, 16f,
                        center - aHalf, center + aHalf, new Color32(63, 92, 82, 255));
            }

            DrawScatter(pixels, compare,
                new Color32(143, 184, 211, 255), new Color32(224, 154, 148, 255));
            DrawScatter(pixels, primary, Ink, Miss);
            return Finish(pixels);
        }

        public static Texture2D RenderMany(
            List<DpiCalibration.Session> sessions, int selected = -1)
        {
            if (sessions == null || sessions.Count == 0) return Render(null);
            if (sessions.Count == 1) return Render(sessions[0], selected);
            var pixels = new Color32[Size * Size];
            for (var i = 0; i < pixels.Length; i++) pixels[i] = Paper;
            if (selected >= 0 && selected < Petals)
            {
                var center = selected * PetalSpan;
                FillPetal(pixels, center - VisualSpan * 0.5f,
                    center + VisualSpan * 0.5f, AnalysisTheme.SelectedFill);
            }

            var count = sessions.Count;
            var oob = new int[count][];
            var adj = new int[count][];
            var miss = new int[count][];
            var shots = new int[count][];
            var max = 1;
            var maxShots = 1;
            for (var s = 0; s < count; s++)
            {
                oob[s] = new int[Petals];
                adj[s] = new int[Petals];
                miss[s] = new int[Petals];
                shots[s] = new int[Petals];
                FillCounts(sessions[s], oob[s], adj[s], miss[s], shots[s]);
            }

            for (var petal = 0; petal < Petals; petal++)
            {
                for (var b = 0; b < 3; b++)
                {
                    var total = 0;
                    for (var s = 0; s < count; s++)
                        total += b == 0 ? oob[s][petal] : b == 1 ? adj[s][petal] : miss[s][petal];
                    max = Mathf.Max(max, total);
                }
                for (var s = 0; s < count; s++)
                    maxShots = Mathf.Max(maxShots, shots[s][petal]);
            }

            for (var petal = 0; petal < Petals; petal++)
            {
                var center = petal * PetalSpan;
                var left = center - VisualSpan * 0.5f;
                var right = center + VisualSpan * 0.5f;
                Line(pixels, Point(left, InnerRadius), Point(left, OuterRadius), Separator, 8);
                Line(pixels, Point(right, InnerRadius), Point(right, OuterRadius), Separator, 8);
                Arc(pixels, OuterRadius, left, right, Separator, 6, false);
            }

            LineCircle(pixels, InnerRadius, Ink, 8f);
            if (selected >= 0 && selected < Petals)
            {
                var center = selected * PetalSpan;
                Arc(pixels, OuterRadius + 12f, center - VisualSpan * 0.5f,
                    center + VisualSpan * 0.5f, AnalysisTheme.Gold, 8, false);
            }

            var palette = new[]
            {
                AnalysisTheme.Blue, AnalysisTheme.Gold, AnalysisTheme.Teal,
                AnalysisTheme.Purple
            };
            var groupWidth = VisualSpan * 0.68f;
            var barWidth = groupWidth / 3.55f;
            for (var petal = 0; petal < Petals; petal++)
            {
                for (var b = 0; b < 3; b++)
                {
                    var total = 0;
                    for (var s = 0; s < count; s++)
                        total += b == 0 ? oob[s][petal] : b == 1 ? adj[s][petal] : miss[s][petal];
                    if (total <= 0) continue;
                    var angle = petal * PetalSpan + (b - 1) * (barWidth + 1.2f);
                    var length = Mathf.Lerp(InnerRadius, OuterRadius,
                        Mathf.Clamp01(total / (float)max));
                    var cursor = InnerRadius;
                    for (var s = 0; s < count; s++)
                    {
                        var value = b == 0 ? oob[s][petal] : b == 1 ? adj[s][petal] : miss[s][petal];
                        if (value <= 0) continue;
                        var segment = (length - InnerRadius) * value / (float)total;
                        DrawBar(pixels, angle, barWidth * 0.82f, cursor,
                            cursor + segment, palette[s % palette.Length]);
                        cursor += segment;
                    }
                }

                for (var s = 0; s < count; s++)
                {
                    var baseColor = palette[s % palette.Length];
                    var shotSpan = VisualSpan * 0.40f *
                        Mathf.Clamp01(shots[s][petal] / (float)maxShots);
                    if (shotSpan > 0.15f)
                        CapsuleArc(pixels, OuterRadius + 40f + s * 16f, 12f,
                            petal * PetalSpan - shotSpan, petal * PetalSpan + shotSpan,
                            baseColor);
                }
            }

            for (var s = 0; s < count; s++)
            {
                var hitColor = palette[s % palette.Length];
                var missColor = Color32.Lerp(Miss, hitColor, 0.42f);
                DrawScatter(pixels, sessions[s], hitColor, missColor);
            }

            return Finish(pixels);
        }

        private static void FillCounts(
            DpiCalibration.Session session, int[] oob, int[] adj, int[] miss, int[] shots)
        {
            if (session == null) return;
            for (var i = 0; i < session.trials.Count; i++)
            {
                var trial = session.trials[i];
                var bin = DirectionBin(trial.moveAngleDegrees);
                shots[bin]++;
                oob[bin] += trial.oobCount;
                adj[bin] += trial.adjCount;
                if (!trial.hit) miss[bin]++;
            }
        }

        private static void DrawPairBars(
            Color32[] pixels, float center, float barWidth,
            float inner, float outer, int max,
            int oob, int adj, int miss,
            Color32 oobColor, Color32 adjColor, Color32 missColor, float offset)
        {
            var values = new[] { oob, adj, miss };
            var colors = new[] { oobColor, adjColor, missColor };
            for (var b = 0; b < 3; b++)
            {
                var angle = center + (b - 1) * (barWidth + 1.0f) + offset;
                var length = Mathf.Lerp(inner, outer, Mathf.Clamp01(values[b] / (float)max));
                DrawBar(pixels, angle, barWidth * 0.78f, inner, length, colors[b]);
            }
        }

        private static void DrawScatter(Color32[] pixels, DpiCalibration.Session session)
        {
            DrawScatter(pixels, session, Ink, Miss);
        }

        private static void DrawScatter(
            Color32[] pixels, DpiCalibration.Session session,
            Color32 hitColor, Color32 missColor)
        {
            if (session == null) return;
            for (var i = 0; i < session.trials.Count; i++)
            {
                var trial = session.trials[i];
                var rx = trial.offsetX / Mathf.Max(0.0001f, trial.targetRadius);
                var ry = trial.offsetY / Mathf.Max(0.0001f, trial.targetRadius);
                var distance = Mathf.Sqrt(rx * rx + ry * ry);
                float radius;
                if (trial.hit)
                {
                    if (distance > 1.0001f) continue;
                    radius = Mathf.Clamp01(distance) * InnerRadius;
                }
                else
                {
                    var missDistance = Mathf.Clamp(distance, 1f, 3f);
                    radius = Mathf.Lerp(InnerRadius, OuterRadius, (missDistance - 1f) * 0.5f);
                }

                var angle = Mathf.Atan2(ry, rx) * Mathf.Rad2Deg;
                Circle(pixels, Point(angle, radius), 9f, trial.hit ? hitColor : missColor);
            }
        }

        public static int[] Counts(DpiCalibration.Session session, out int max)
        {
            var all = new int[Petals * 3];
            if (session != null)
            {
                for (var i = 0; i < session.trials.Count; i++)
                {
                    var trial = session.trials[i];
                    var bin = DirectionBin(trial.moveAngleDegrees);
                    all[bin * 3] += trial.oobCount;
                    all[bin * 3 + 1] += trial.adjCount;
                    if (!trial.hit) all[bin * 3 + 2]++;
                }
            }

            max = 1;
            for (var i = 0; i < all.Length; i++) max = Mathf.Max(max, all[i]);
            return all;
        }

        public static int[] ShotCounts(DpiCalibration.Session session)
        {
            var result = new int[Petals];
            if (session == null) return result;
            for (var i = 0; i < session.trials.Count; i++)
            {
                var bin = DirectionBin(session.trials[i].moveAngleDegrees);
                result[bin]++;
            }

            return result;
        }

        private static int DirectionBin(float angle)
        {
            angle = Normalize(angle);
            return Mathf.RoundToInt(angle / PetalSpan) % Petals;
        }

        private static void FillPetal(Color32[] pixels, float start, float end, Color32 color)
        {
            for (var y = 0; y < Size; y++)
            {
                for (var x = 0; x < Size; x++)
                {
                    var dx = x - Center;
                    var dy = y - Center;
                    var radius = Mathf.Sqrt(dx * dx + dy * dy);
                    if (radius < InnerRadius || radius > OuterRadius) continue;
                    var angle = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg;
                    if (InSector(angle, start, end))
                    {
                        pixels[y * Size + x] = color;
                    }
                }
            }
        }

        private static bool InSector(float angle, float start, float end)
        {
            angle = Normalize(angle);
            start = Normalize(start);
            end = Normalize(end);
            if (start <= end) return angle >= start && angle <= end;
            return angle >= start || angle <= end;
        }

        private static void DrawBar(
            Color32[] pixels,
            float centerAngle,
            float angularWidth,
            float startRadius,
            float endRadius,
            Color32 color)
        {
            var minR = Mathf.Min(startRadius, endRadius);
            var maxR = Mathf.Max(startRadius, endRadius);
            var outer = Mathf.CeilToInt(maxR) + 2;
            var x0 = Mathf.Max(0, Mathf.FloorToInt(Center - outer));
            var x1 = Mathf.Min(Size - 1, Mathf.CeilToInt(Center + outer));
            var y0 = x0;
            var y1 = x1;
            var half = angularWidth * 0.5f;
            for (var y = y0; y <= y1; y++)
            {
                var dy = y - Center;
                for (var x = x0; x <= x1; x++)
                {
                    var dx = x - Center;
                    var r2 = dx * dx + dy * dy;
                    if (r2 < minR * minR || r2 > maxR * maxR) continue;
                    var angle = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg;
                    if (!InSector(angle, centerAngle - half, centerAngle + half)) continue;
                    pixels[y * Size + x] = color;
                }
            }
        }

        private static void CapsuleArc(
            Color32[] pixels,
            float radius,
            float thickness,
            float start,
            float end,
            Color32 color)
        {
            var half = thickness * 0.5f;
            var steps = Mathf.Max(4, Mathf.CeilToInt(thickness));
            for (var i = 0; i <= steps; i++)
            {
                var r = Mathf.Lerp(radius - half, radius + half, i / (float)steps);
                Arc(pixels, r, start, end, color, 1, false);
            }

            Circle(pixels, Point(start, radius), half, color);
            Circle(pixels, Point(end, radius), half, color);
        }

        private static void Arc(
            Color32[] pixels,
            float radius,
            float start,
            float end,
            Color32 color,
            int thickness,
            bool dashed)
        {
            var steps = Mathf.Max(32, Mathf.RoundToInt(
                Mathf.Abs(end - start) * Mathf.Deg2Rad * radius * 1.5f));
            for (var i = 0; i <= steps; i++)
            {
                if (dashed && (i / 3) % 2 == 1) continue;
                var angle = Mathf.Lerp(start, end, i / (float)steps);
                Circle(pixels, Point(angle, radius), Mathf.Max(0.7f, thickness * 0.7f), color);
            }
        }

        private static void LineCircle(Color32[] pixels, float radius, Color32 color, float thickness)
        {
            var count = Mathf.RoundToInt(radius * 8f);
            for (var i = 0; i < count; i++)
            {
                var angle = i / (float)count * 360f;
                Circle(pixels, Point(angle, radius), Mathf.Max(1f, thickness * 0.6f), color);
            }
        }

        private static void Line(Color32[] pixels, Vector2 a, Vector2 b, Color32 color, int thickness)
        {
            var steps = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(a, b)));
            for (var i = 0; i <= steps; i++)
            {
                Circle(pixels, Vector2.Lerp(a, b, i / (float)steps),
                    Mathf.Max(0.7f, thickness * 0.6f), color);
            }
        }

        private static Vector2 Point(float angleDegrees, float radius)
        {
            var a = angleDegrees * Mathf.Deg2Rad;
            return new Vector2(Center + Mathf.Cos(a) * radius, Center + Mathf.Sin(a) * radius);
        }

        private static void Circle(Color32[] pixels, Vector2 center, float radius, Color32 color)
        {
            var r = Mathf.CeilToInt(radius);
            for (var y = -r; y <= r; y++)
            {
                for (var x = -r; x <= r; x++)
                {
                    if (x * x + y * y > radius * radius) continue;
                    Plot(pixels, new Vector2(center.x + x, center.y + y), color);
                }
            }
        }

        private static void Plot(Color32[] pixels, Vector2 p, Color32 color)
        {
            var x = Mathf.RoundToInt(p.x);
            var y = Mathf.RoundToInt(p.y);
            if (x < 0 || x >= Size || y < 0 || y >= Size) return;
            pixels[y * Size + x] = color;
        }

        private static float Normalize(float angle)
        {
            while (angle < 0f) angle += 360f;
            while (angle >= 360f) angle -= 360f;
            return angle;
        }

        private static Texture2D Finish(Color32[] pixels)
        {
            var finalSize = Size / 2;
            var finalPixels = new Color32[finalSize * finalSize];
            for (var y = 0; y < finalSize; y++)
            {
                for (var x = 0; x < finalSize; x++)
                {
                    var x0 = x * 2;
                    var y0 = y * 2;
                    var a = pixels[y0 * Size + x0];
                    var b = pixels[y0 * Size + x0 + 1];
                    var c = pixels[(y0 + 1) * Size + x0];
                    var d = pixels[(y0 + 1) * Size + x0 + 1];
                    finalPixels[y * finalSize + x] = new Color32(
                        (byte)((a.r + b.r + c.r + d.r) / 4),
                        (byte)((a.g + b.g + c.g + d.g) / 4),
                        (byte)((a.b + b.b + c.b + d.b) / 4),
                        (byte)((a.a + b.a + c.a + d.a) / 4));
                }
            }

            var texture = new Texture2D(finalSize, finalSize, TextureFormat.RGBA32, true);
            texture.filterMode = FilterMode.Trilinear;
            texture.anisoLevel = 4;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.SetPixels32(finalPixels);
            texture.Apply(true, false);
            return texture;
        }
    }
}
