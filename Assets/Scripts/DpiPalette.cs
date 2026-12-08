using UnityEngine;

namespace SixTargets
{
    /// <summary>
    /// Stable color coding for DPI values across the whole dashboard.
    /// </summary>
    public static class DpiPalette
    {
        private static readonly Color32[] Fallback =
        {
            new Color32(75, 106, 130, 255),
            new Color32(101, 124, 110, 255),
            new Color32(163, 131, 86, 255),
            new Color32(114, 100, 125, 255),
            new Color32(152, 100, 92, 255),
            new Color32(95, 120, 121, 255),
            new Color32(91, 112, 160, 255),
            new Color32(174, 96, 62, 255)
        };

        public static Color32 ForDpi(int dpi)
        {
            switch (dpi)
            {
                case 400: return new Color32(75, 106, 130, 255);
                case 800: return new Color32(101, 124, 110, 255);
                case 1200: return new Color32(163, 131, 86, 255);
                case 1600: return new Color32(114, 100, 125, 255);
                case 2400: return new Color32(152, 100, 92, 255);
                case 3200: return new Color32(95, 120, 121, 255);
            }

            if (dpi <= 0) return new Color32(154, 166, 160, 255);
            var index = Mathf.Abs(dpi / 100) % Fallback.Length;
            return Fallback[index];
        }

        public static Color32 Light(int dpi)
        {
            return Color32.Lerp(ForDpi(dpi), new Color32(255, 255, 255, 255), 0.52f);
        }

        public static Color32 Wash(int dpi)
        {
            return Color32.Lerp(ForDpi(dpi), new Color32(255, 255, 255, 255), 0.84f);
        }

    }
}
