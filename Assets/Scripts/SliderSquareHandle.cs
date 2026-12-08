using UnityEngine;
using UnityEngine.UI;

namespace SixTargets
{
    public sealed class SliderSquareHandle : MonoBehaviour
    {
        public Slider slider;
        public RectTransform handle;
        public RectTransform progress;
        public float handleSize = 12f;

        private void LateUpdate()
        {
            if (slider == null || handle == null) return;
            var t = Mathf.Clamp01(slider.normalizedValue);
            handle.anchorMin = new Vector2(t, 0.5f);
            handle.anchorMax = new Vector2(t, 0.5f);
            handle.anchoredPosition = Vector2.zero;
            handle.sizeDelta = new Vector2(handleSize, handleSize);

            if (progress == null) return;
            progress.anchorMin = new Vector2(0f, 0.5f);
            progress.anchorMax = new Vector2(t, 0.5f);
            progress.offsetMin = new Vector2(5f, -3f);
            progress.offsetMax = new Vector2(-5f, 3f);
        }
    }
}
