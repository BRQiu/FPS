using System.Collections.Generic;

namespace SixTargets
{
    public enum ComparisonRow
    {
        History,
        Dpi
    }

    /// <summary>
    /// Owns the up-to-three comparison selection and the DPI comparison mode.
    /// </summary>
    public sealed class ComparisonSelection
    {
        public const int MaxItems = 3;

        private readonly List<int> _history = new List<int>();
        private readonly List<int> _dpi = new List<int>();

        public bool DpiAverage { get; set; } = true;
        public IReadOnlyList<int> History => _history;
        public IReadOnlyList<int> Dpi => _dpi;

        public bool ToggleHistory(int index)
        {
            return Toggle(_history, index);
        }

        public bool ToggleDpi(int dpi)
        {
            return Toggle(_dpi, dpi);
        }

        public bool Contains(ComparisonRow row, int value)
        {
            var list = row == ComparisonRow.History ? _history : _dpi;
            return list.Contains(value);
        }

        public void Clear()
        {
            _history.Clear();
            _dpi.Clear();
        }

        private static bool Toggle(List<int> list, int value)
        {
            if (list.Contains(value))
            {
                list.Remove(value);
                return true;
            }

            if (list.Count >= MaxItems) return false;
            list.Add(value);
            return true;
        }
    }
}
