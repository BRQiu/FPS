using System.Collections.Generic;
using UnityEngine;

namespace SixTargets
{
    /// <summary>
    /// Lightweight raster charts for the in-game analysis page. No external
    /// plotting package, no browser.
    /// </summary>
    public static class AnalysisCharts
    {
        private static readonly Color32 Paper = new Color32(247, 251, 248, 255);
        private static readonly Color32 Grid = new Color32(225, 237, 231, 255);
        private static readonly Color32 Ink = new Color32(7, 20, 14, 255);
        private static readonly Color32 Red = new Color32(192, 57, 43, 255);
        private static readonly Color32 Grey = new Color32(154, 166, 160, 255);
        private static readonly Color32 Brown = new Color32(122, 31, 43, 255);
        private static readonly Color32 Gold = new Color32(184, 137, 45, 255);
        private static readonly Color32 Teal = new Color32(47, 125, 91, 255);
        private static readonly Color32 Blue = new Color32(74, 111, 165, 255);

        public static Texture2D SessionMap(AimTelemetry.Session session, int width = 620, int height = 330)
        {
            var canvas = NewCanvas(width, height);
            const float xmin = -5f, xmax = 5f, ymin = 0.6f, ymax = 4.25f;
            float X(float x) => 26f + (x - xmin) / (xmax - xmin) * (width - 40f);
            float Y(float y) => height - 24f - (y - ymin) / (ymax - ymin) * (height - 44f);

            for (var i = 0; i <= 4; i++)
            {
                var x = 26f + i / 4f * (width - 40f);
                Line(canvas, width, height, (int)x, 20, (int)x, height - 24, Grid, 1);
            }

            for (var i = 0; i <= 4; i++)
            {
                var y = 20f + i / 4f * (height - 44f);
                Line(canvas, width, height, 26, (int)y, width - 14, (int)y, Grid, 1);
            }

            Line(canvas, width, height, (int)X(-5), (int)Y(0.75f), (int)X(5), (int)Y(0.75f), Ink, 2);
            Line(canvas, width, height, (int)X(-5), (int)Y(4.15f), (int)X(5), (int)Y(4.15f), Ink, 2);
            Line(canvas, width, height, (int)X(-5), (int)Y(0.75f), (int)X(-5), (int)Y(4.15f), Ink, 2);
            Line(canvas, width, height, (int)X(5), (int)Y(0.75f), (int)X(5), (int)Y(4.15f), Ink, 2);

            if (session != null)
            {
                for (var i = 0; i < session.corridors.Count; i++)
                {
                    var c = session.corridors[i];
                    Line(canvas, width, height, (int)X(c.fromX), (int)Y(c.fromY),
                        (int)X(c.toX), (int)Y(c.toY), Brown,
                        Mathf.Max(2, Mathf.RoundToInt(c.width / 10f * (width - 40f))));
                }

                var samples = session.mouseSamples;
                if (samples.Count > 1)
                {
                    var maxSpeed = 0.001f;
                    for (var i = 0; i < samples.Count; i++)
                    {
                        if (samples[i].validAim)
                        {
                            maxSpeed = Mathf.Max(maxSpeed, samples[i].speedWorld);
                        }
                    }

                    for (var i = 1; i < samples.Count; i++)
                    {
                        var a = samples[i - 1];
                        var b = samples[i];
                        if (!a.validAim || !b.validAim) continue;
                        var v = Mathf.Clamp01(b.speedWorld / maxSpeed);
                        var color = Color32.Lerp(Blue, Gold, v);
                        Line(canvas, width, height, (int)X(a.aimX), (int)Y(a.aimY),
                            (int)X(b.aimX), (int)Y(b.aimY), color, 2);
                    }
                }

                for (var i = 0; i < session.shots.Count; i++)
                {
                    var shot = session.shots[i];
                    if (shot.hit)
                    {
                        Circle(canvas, width, height, (int)X(shot.targetX), (int)Y(shot.targetY),
                            4, Red, Ink);
                    }
                    else if (shot.missInsideOuterCapture)
                    {
                        Circle(canvas, width, height, (int)X(shot.aimX), (int)Y(shot.aimY),
                            3, Grey, Ink);
                    }
                    else
                    {
                        Circle(canvas, width, height, (int)X(shot.aimX), (int)Y(shot.aimY),
                            2, Ink, null);
                    }
                }

                for (var i = 0; i < session.targets.Count; i++)
                {
                    var t = session.targets[i];
                    var r = Mathf.Max(3, Mathf.RoundToInt(t.radius / 10f * (width - 40f)));
                    Circle(canvas, width, height, (int)X(t.x), (int)Y(t.y), r, Red, Ink);
                }
            }

            return Finish(canvas, width, height);
        }

        public static Texture2D SpeedProfile(AimTelemetry.Session session, int width = 620, int height = 180)
        {
            var canvas = NewCanvas(width, height);
            Line(canvas, width, height, 28, height - 22, width - 14, height - 22, Ink, 1);
            Line(canvas, width, height, 28, 16, 28, height - 22, Ink, 1);
            if (session == null || session.mouseSamples.Count < 2)
            {
                return Finish(canvas, width, height);
            }

            var maxTime = 0.001f;
            var maxSpeed = 0.001f;
            for (var i = 0; i < session.mouseSamples.Count; i++)
            {
                if (!session.mouseSamples[i].validAim) continue;
                maxTime = Mathf.Max(maxTime, session.mouseSamples[i].time);
                maxSpeed = Mathf.Max(maxSpeed, session.mouseSamples[i].speedWorld);
            }

            var previous = Vector2.zero;
            var has = false;
            for (var i = 0; i < session.mouseSamples.Count; i++)
            {
                var sample = session.mouseSamples[i];
                if (!sample.validAim) continue;
                var p = new Vector2(
                    28f + sample.time / maxTime * (width - 42f),
                    height - 22f - sample.speedWorld / maxSpeed * (height - 38f));
                if (has)
                {
                    Line(canvas, width, height, (int)previous.x, (int)previous.y,
                        (int)p.x, (int)p.y, Teal, 2);
                }

                previous = p;
                has = true;
            }

            return Finish(canvas, width, height);
        }

        private static Color32[] NewCanvas(int width, int height)
        {
            var pixels = new Color32[width * height];
            for (var i = 0; i < pixels.Length; i++) pixels[i] = Paper;
            return pixels;
        }

        private static Texture2D Finish(Color32[] pixels, int width, int height)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, true);
            texture.filterMode = FilterMode.Trilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.SetPixels32(pixels);
            texture.Apply(true, false);
            return texture;
        }

        private static float NiceMax(float value)
        {
            if (value <= 0f) return 1f;
            var magnitude = Mathf.Pow(10f, Mathf.Floor(Mathf.Log10(value)));
            var normalized = value / magnitude;
            var nice = normalized <= 1f ? 1f : normalized <= 2f ? 2f : normalized <= 5f ? 5f : 10f;
            return nice * magnitude;
        }

        private static void FillRect(Color32[] c, int w, int h, int x, int y, int width, int height, Color32 color)
        {
            for (var yy = y; yy < y + height; yy++)
            {
                if (yy < 0 || yy >= h) continue;
                for (var xx = x; xx < x + width; xx++)
                {
                    if (xx < 0 || xx >= w) continue;
                    c[yy * w + xx] = color;
                }
            }
        }

        private static void Circle(Color32[] c, int w, int h, int cx, int cy, int radius, Color32 fill, Color32? stroke)
        {
            for (var y = -radius; y <= radius; y++)
            {
                for (var x = -radius; x <= radius; x++)
                {
                    if (x * x + y * y > radius * radius) continue;
                    var px = cx + x;
                    var py = cy + y;
                    if (px < 0 || px >= w || py < 0 || py >= h) continue;
                    c[py * w + px] = (stroke.HasValue && x * x + y * y > (radius - 1) * (radius - 1))
                        ? stroke.Value
                        : fill;
                }
            }
        }

        private static void Line(Color32[] c, int w, int h, int x0, int y0, int x1, int y1, Color32 color, int thickness)
        {
            var dx = Mathf.Abs(x1 - x0);
            var sx = x0 < x1 ? 1 : -1;
            var dy = -Mathf.Abs(y1 - y0);
            var sy = y0 < y1 ? 1 : -1;
            var error = dx + dy;
            while (true)
            {
                for (var ox = -thickness / 2; ox <= thickness / 2; ox++)
                {
                    for (var oy = -thickness / 2; oy <= thickness / 2; oy++)
                    {
                        var px = x0 + ox;
                        var py = y0 + oy;
                        if (px < 0 || px >= w || py < 0 || py >= h) continue;
                        c[py * w + px] = color;
                    }
                }

                if (x0 == x1 && y0 == y1) break;
                var e2 = 2 * error;
                if (e2 >= dy)
                {
                    error += dy;
                    x0 += sx;
                }

                if (e2 <= dx)
                {
                    error += dx;
                    y0 += sy;
                }
            }
        }
    }
}
