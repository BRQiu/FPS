using System.Collections.Generic;
using UnityEngine;

namespace SixTargets
{
    public sealed class Block1Snapshot
    {
        public int historyStart;
        public int historyFocus;
        public int historyFocusSlot;
        public int historyMaxFocus;
        public int dpiStart;
        public int dpiFocus;
        public int dpiFocusSlot;
        public int dpiMaxFocus;
        public int maxScore = 1;
        public int highScore;
        public int lowScore;
        public int highScoreDpi;
        public int lowScoreDpi;
        public int maxDpi = 1;
        public int dpiGroupCount;
    }

    public interface IBlock1Metrics
    {
        Block1Snapshot Build(List<AnalysisHistoryRecord> records, int historyFocus, int dpiFocus);
    }

    /// <summary>
    /// Pure data calculation for block 1: windows, focus and high/low values.
    /// UI code should only render the returned snapshot.
    /// </summary>
    public sealed class Block1Metrics : IBlock1Metrics
    {
        public Block1Snapshot Build(
            List<AnalysisHistoryRecord> records, int historyFocus, int dpiFocus)
        {
            var snapshot = new Block1Snapshot();
            if (records == null) records = new List<AnalysisHistoryRecord>();

            snapshot.historyMaxFocus = Mathf.Max(0, records.Count - 1);
            snapshot.historyFocus = Mathf.Clamp(historyFocus, 0, snapshot.historyMaxFocus);
            snapshot.historyStart = Mathf.Clamp(
                snapshot.historyFocus - 4, 0, Mathf.Max(0, records.Count - 10));
            snapshot.historyFocusSlot = snapshot.historyFocus - snapshot.historyStart;

            var groups = new SortedDictionary<int, List<AnalysisHistoryRecord>>();
            for (var i = 0; i < records.Count; i++)
            {
                var dpi = records[i].dpi > 0 ? records[i].dpi : 0;
                if (!groups.ContainsKey(dpi)) groups[dpi] = new List<AnalysisHistoryRecord>();
                groups[dpi].Add(records[i]);
                snapshot.maxScore = Mathf.Max(snapshot.maxScore, records[i].score);
                snapshot.maxDpi = Mathf.Max(snapshot.maxDpi, dpi);
                if (records[i].score > snapshot.highScore)
                {
                    snapshot.highScore = records[i].score;
                    snapshot.highScoreDpi = dpi;
                }
                if (snapshot.lowScore == 0 || records[i].score < snapshot.lowScore)
                {
                    snapshot.lowScore = records[i].score;
                    snapshot.lowScoreDpi = dpi;
                }
            }

            snapshot.dpiGroupCount = groups.Count;
            snapshot.dpiMaxFocus = Mathf.Max(0, groups.Count - 1);
            snapshot.dpiFocus = Mathf.Clamp(dpiFocus, 0, snapshot.dpiMaxFocus);
            snapshot.dpiStart = Mathf.Clamp(
                snapshot.dpiFocus - 4, 0, Mathf.Max(0, groups.Count - 10));
            snapshot.dpiFocusSlot = snapshot.dpiFocus - snapshot.dpiStart;
            return snapshot;
        }
    }
}
