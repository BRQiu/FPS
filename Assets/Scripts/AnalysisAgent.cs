using System.Collections.Generic;
using UnityEngine;

namespace SixTargets
{
    public sealed class AnalysisContext
    {
        public DpiCalibration.Session session;
        public int direction;
        public List<ReactionPoint> primaryReactions;
        public List<ReactionPoint> compareReactions;
        public List<DpiCalibration.Session> sessions;
    }

    public interface IAnalysisAgent
    {
        string DirectionComment(AnalysisContext context);
        string ReactionComment(AnalysisContext context);
        string SankeyComment(AnalysisContext context);
        string MultiComment(AnalysisContext context);
        string QuadrantComment(AnalysisContext context);
    }

    /// <summary>
    /// Local, deterministic analysis agent. No network and no external model.
    /// </summary>
    public sealed class LocalAnalysisAgent : IAnalysisAgent
    {
        public string MultiComment(AnalysisContext context)
        {
            if (context == null || context.sessions == null ||
                context.sessions.Count < 2)
                return SankeyComment(context);
            var sb = new System.Text.StringBuilder();
            sb.Append("当前对比 ").Append(context.sessions.Count).Append(" 组数据：");
            for (var i = 0; i < context.sessions.Count; i++)
            {
                var session = context.sessions[i];
                var hits = 0;
                var error = 0f;
                for (var t = 0; t < session.trials.Count; t++)
                {
                    if (session.trials[t].hit) hits++;
                    error += session.trials[t].errorR;
                }
                if (i > 0) sb.Append("；");
                sb.Append("第 ").Append(i + 1).Append(" 组 ")
                  .Append((hits * 100f / Mathf.Max(1, session.trials.Count)).ToString("0.0"))
                  .Append("% 命中，平均误差 ")
                  .Append((error / Mathf.Max(1, session.trials.Count)).ToString("0.00"))
                  .Append("R");
            }
            sb.Append("。");
            var first = context.sessions[0];
            var last = context.sessions[context.sessions.Count - 1];
            var firstError = 0f;
            var lastError = 0f;
            for (var i = 0; i < first.trials.Count; i++) firstError += first.trials[i].errorR;
            for (var i = 0; i < last.trials.Count; i++) lastError += last.trials[i].errorR;
            firstError /= Mathf.Max(1, first.trials.Count);
            lastError /= Mathf.Max(1, last.trials.Count);
            if (lastError < firstError)
                sb.Append("后一组数据落点更稳，可以优先参考它的节奏。");
            else
                sb.Append("前一组数据落点更稳，建议对照两组的起手和微调差异。");
            return sb.ToString();
        }

        public string QuadrantComment(AnalysisContext context)
        {
            if (context == null || context.session == null ||
                context.session.trials.Count == 0)
                return "当前还没有足够的鼠标移动数据。";
            var names = new[] { "右上", "左上", "左下", "右下" };
            var counts = new int[4];
            var hits = new int[4];
            var errors = new float[4];
            for (var i = 0; i < context.session.trials.Count; i++)
            {
                var trial = context.session.trials[i];
                var angle = trial.moveAngleDegrees;
                if (angle < 0f) angle += 360f;
                var q = angle < 90f ? 0 : angle < 180f ? 1 : angle < 270f ? 2 : 3;
                counts[q]++;
                if (trial.hit) hits[q]++;
                errors[q] += trial.errorR;
            }

            var weak = 0;
            var weakRate = 2f;
            var strong = 0;
            var strongRate = -1f;
            for (var i = 0; i < 4; i++)
            {
                if (counts[i] == 0) continue;
                var rate = hits[i] / (float)counts[i];
                if (rate < weakRate) { weakRate = rate; weak = i; }
                if (rate > strongRate) { strongRate = rate; strong = i; }
            }

            var result = new System.Text.StringBuilder();
            result.Append("按鼠标移动象限统计：");
            for (var i = 0; i < 4; i++)
            {
                if (counts[i] == 0) continue;
                result.Append(names[i]).Append(" ").Append(counts[i]).Append(" 次，命中 ")
                    .Append(hits[i]).Append("，平均误差 ")
                    .Append((errors[i] / counts[i]).ToString("0.00")).Append("R；");
            }
            result.Append("当前最弱象限是").Append(names[weak]).Append("，最强象限是")
                .Append(names[strong]).Append("。建议结合 DPI 对比观察该象限的适应变化。");
            return result.ToString();
        }

        public string DirectionComment(AnalysisContext context)
        {
            if (context == null || context.session == null)
                return "当前没有足够的方向数据，先完成几次训练再做分析。";
            return DirectionProfile.Advice(context.session, context.direction);
        }

        public string SankeyComment(AnalysisContext context)
        {
            if (context == null || context.session == null ||
                context.session.trials.Count == 0)
                return "当前还没有足够的桑基流程数据。";

            var directions = new int[8];
            var distances = new int[3];
            var hits = 0;
            for (var i = 0; i < context.session.trials.Count; i++)
            {
                var trial = context.session.trials[i];
                var dir = Mathf.RoundToInt(trial.moveAngleDegrees / 45f) % 8;
                if (dir < 0) dir += 8;
                directions[dir]++;
                distances[trial.errorR < 1f ? 0 : trial.errorR < 2f ? 1 : 2]++;
                if (trial.hit) hits++;
            }

            var dominant = 0;
            for (var i = 1; i < directions.Length; i++)
                if (directions[i] > directions[dominant]) dominant = i;
            var dominantDistance = 0;
            for (var i = 1; i < distances.Length; i++)
                if (distances[i] > distances[dominantDistance]) dominantDistance = i;

            var total = context.session.trials.Count;
            var distanceName = dominantDistance == 0 ? "短距离"
                : dominantDistance == 1 ? "中距离" : "长距离";
            var missRate = 1f - hits / (float)total;
            var advice = missRate > 0.5f
                ? "当前失误偏多，建议先在短距离稳定命中，再练中长距离。"
                : missRate > 0.25f
                    ? "命中已经过六成，下一步重点压缩落点误差。"
                    : "命中率比较健康，可以把重点放到起手速度和长距离控制。";
            return "当前 " + total + " 次流程中，" +
                   PetalChart.DirectionNames[dominant] + "方向出现最多（" +
                   directions[dominant] + " 次），" + distanceName + "占主要部分。" +
                   "命中 " + hits + " 次，失误 " + (total - hits) + " 次。" + advice;
        }

        public string ReactionComment(AnalysisContext context)
        {
            if (context == null) return "当前没有反应时间数据。";
            if (context.compareReactions != null && context.compareReactions.Count > 0)
            {
                var a = Median(context.primaryReactions);
                var b = Median(context.compareReactions);
                var diff = Mathf.Abs(a - b);
                var faster = a <= b ? "最高分记录" : "最低分记录";
                return "同一 DPI 下，最高分记录的反应中位数是 " + a.ToString("0") +
                       " ms，最低分记录是 " + b.ToString("0") + " ms，相差约 " +
                       diff.ToString("0") + " ms。" + faster + "反应更快，" +
                       (diff < 15f
                           ? "两者差距不大，优先选择手感更稳的那一局作为参考。"
                           : "建议优先参考反应更快的那一局，同时确认命中率没有下降。");
            }

            if (context.primaryReactions != null && context.primaryReactions.Count > 0)
            {
                var median = Median(context.primaryReactions);
                var advice = median > 300f
                    ? "反应偏慢，先练预瞄和起手，不要急着追求速度。"
                    : median < 180f
                        ? "反应不错，接下来重点练稳定性和落点。"
                        : "反应处于正常范围，保持稳定练习即可。";
                return "当前方向共有 " + context.primaryReactions.Count +
                       " 次反应测试，中位数 " + median.ToString("0") + " ms。" + advice;
            }

            return "当前方向还没有反应时间样本，先多打几局。";
        }

        private static float Median(List<ReactionPoint> points)
        {
            if (points == null || points.Count == 0) return 0f;
            var values = new List<float>();
            for (var i = 0; i < points.Count; i++) values.Add(points[i].reactionMs);
            values.Sort();
            var mid = values.Count / 2;
            return values.Count % 2 == 0
                ? (values[mid - 1] + values[mid]) * 0.5f
                : values[mid];
        }

    }
}
