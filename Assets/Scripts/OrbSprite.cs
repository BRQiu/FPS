using UnityEngine;

namespace SixTargets
{
    /// <summary>
    /// Generates the only target texture used by the game:
    /// a soft red halo with a pure radial red-to-white gradient.
    /// </summary>
    public static class OrbSprite
    {
        public const float BallPixels = 100f;
        public const float HalfSize = 128f;

        private static Sprite _sprite;

        public static Sprite Get()
        {
            if (_sprite != null)
            {
                return _sprite;
            }

            const int size = 256;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "RedWhiteOrb",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            var pixels = new Color32[size * size];
            var center = (size - 1) * 0.5f;
            var edge = new Color32(190, 28, 28, 255);
            var glow = new Color32(255, 112, 100, 255);

            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var dx = x - center;
                    var dy = y - center;
                    var distance = Mathf.Sqrt(dx * dx + dy * dy);

                    Color32 color;
                    if (distance <= BallPixels)
                    {
                        var t = Mathf.Clamp01(1f - distance / BallPixels);
                        var rgb = Color.Lerp(edge, Color.white, Mathf.Pow(t, 1.15f));
                        color = rgb;
                        color.a = 255;
                    }
                    else if (distance <= HalfSize)
                    {
                        var t = 1f - (distance - BallPixels) / (HalfSize - BallPixels);
                        color = glow;
                        color.a = (byte)Mathf.RoundToInt(42f * t * t);
                    }
                    else
                    {
                        color = new Color32(0, 0, 0, 0);
                    }

                    pixels[y * size + x] = color;
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, false);

            _sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, size, size),
                new Vector2(0.5f, 0.5f),
                size,
                0,
                SpriteMeshType.FullRect);

            _sprite.name = "RedWhiteOrb";
            return _sprite;
        }
    }
}
