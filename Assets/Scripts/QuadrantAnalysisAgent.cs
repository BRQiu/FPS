using System;
using System.Collections.Generic;
using System.Text;

namespace SixTargets
{
    public sealed class QuadrantFeature
    {
        public int Index;
        public string Name;
        public int N;
        public int Hits;
        public double HitRate;
        public double HitLow;
        public double HitHigh;
        public double MeanError;
        public double MedianIntervalMs;
        public double MeanEfficiency;
        public double MeanDeviation;
        public double MeanMaxDeviation;
        public double MeanReverse;
    }

    public sealed class SessionFeatureSet
    {
        public int TotalTrials;
        public int ClassifiedTrials;
        public QuadrantFeature[] Quadrants;
    }

    public enum AnalysisIssue
    {
        Insufficient,
        Accuracy,
        PathControl,
        Hesitation,
        Balanced
    }

    public sealed class AnalysisDiagnosis
    {
        public string FocusQuadrant;
        public AnalysisIssue Issue;
        public string Confidence;
        public string Headline;
        public readonly List<string> Evidence = new List<string>();
        public readonly List<string> Recommendations = new List<string>();
        public string TaskPlan;

        public string ToText()
        {
            var sb = new StringBuilder();
            sb.Append(Headline).Append('\n');
            for (var i = 0; i < Evidence.Count; i++)
                sb.Append("· ").Append(Evidence[i]).Append('\n');
            for (var i = 0; i < Recommendations.Count; i++)
                sb.Append("· ").Append(Recommendations[i]).Append('\n');
            if (!string.IsNullOrEmpty(TaskPlan))
                sb.Append("下一轮：").Append(TaskPlan);
            return sb.ToString();
        }
    }

    public static class QuadrantFeatureExtractor
    {
        private static readonly string[] Names =
            { "右上", "左上", "左下", "右下" };

        public static SessionFeatureSet Extract(DpiCalibration.Session session)
        {
            var result = new SessionFeatureSet
            {
                Quadrants = new QuadrantFeature[4]
            };
            for (var q = 0; q < 4; q++)
                result.Quadrants[q] = new QuadrantFeature { Index = q, Name = Names[q] };

            if (session == null || session.trials == null) return result;
            result.TotalTrials = session.trials.Count;
            var buckets = new List<DpiCalibration.Trial>[4];
            for (var i = 0; i < 4; i++) buckets[i] = new List<DpiCalibration.Trial>();

            for (var i = 0; i < session.trials.Count; i++)
            {
                var trial = session.trials[i];
                var q = QuadrantOf(trial);
                if (q < 0) continue;
                buckets[q].Add(trial);
            }

            for (var q = 0; q < 4; q++)
            {
                var list = buckets[q];
                var feature = result.Quadrants[q];
                feature.N = list.Count;
                result.ClassifiedTrials += list.Count;
                if (list.Count == 0) continue;

                var hits = 0;
                var error = 0.0;
                var interval = new List<double>();
                var efficiency = new List<double>();
                var deviation = new List<double>();
                var maxDeviation = new List<double>();
                var reverse = new List<double>();
                for (var i = 0; i < list.Count; i++)
                {
                    var trial = list[i];
                    if (trial.hit) hits++;
                    error += trial.errorR;
                    var ms = trial.shotIntervalMs > 0f
                        ? trial.shotIntervalMs : trial.shotMs;
                    if (ms > 0f) interval.Add(ms);
                    if (trial.pathEfficiency > 0f) efficiency.Add(trial.pathEfficiency);
                    if (trial.meanDeviationRatio > 0f) deviation.Add(trial.meanDeviationRatio);
                    if (trial.maxDeviationRatio > 0f) maxDeviation.Add(trial.maxDeviationRatio);
                    if (trial.reverseRatio > 0f) reverse.Add(trial.reverseRatio);
                }

                feature.Hits = hits;
                feature.HitRate = hits / (double)list.Count;
                Wilson(hits, list.Count, out feature.HitLow, out feature.HitHigh);
                feature.MeanError = error / list.Count;
                feature.MedianIntervalMs = Median(interval);
                feature.MeanEfficiency = Mean(efficiency);
                feature.MeanDeviation = Mean(deviation);
                feature.MeanMaxDeviation = Mean(maxDeviation);
                feature.MeanReverse = Mean(reverse);
            }

            return result;
        }

        private static int QuadrantOf(DpiCalibration.Trial trial)
        {
            var tag = trial.movementQuadrant;
            if (tag == "Q0_right_up") return 0;
            if (tag == "Q1_left_up") return 1;
            if (tag == "Q2_left_down") return 2;
            if (tag == "Q3_right_down") return 3;
            var a = trial.moveAngleDegrees % 360f;
            if (a < 0f) a += 360f;
            return a < 90f ? 0 : a < 180f ? 1 : a < 270f ? 2 : 3;
        }

        private static double Mean(List<double> values)
        {
            if (values.Count == 0) return 0;
            var sum = 0.0;
            for (var i = 0; i < values.Count; i++) sum += values[i];
            return sum / values.Count;
        }

        private static double Median(List<double> values)
        {
            if (values.Count == 0) return 0;
            values.Sort();
            return values[values.Count / 2];
        }

        private static void Wilson(
            int k, int n, out double low, out double high)
        {
            low = 0; high = 0;
            if (n <= 0) return;
            const double z = 1.96;
            var p = k / (double)n;
            var den = 1 + z * z / n;
            var center = (p + z * z / (2 * n)) / den;
            var half = z * Math.Sqrt((p * (1 - p) + z * z / (4 * n)) / n) / den;
            low = Math.Max(0, center - half);
            high = Math.Min(1, center + half);
        }
    }

    public sealed class QuadrantAnalysisAgent
    {
        private const int MinimumQuadrantN = 8;

        public AnalysisDiagnosis Analyze(SessionFeatureSet features)
        {
            var result = new AnalysisDiagnosis { Confidence = "低" };
            if (features == null || features.ClassifiedTrials < 20)
            {
                result.Issue = AnalysisIssue.Insufficient;
                result.Headline = "当前样本不足，先不要下训练结论。";
                result.Evidence.Add("至少需要每个象限 8 发以上，建议每象限 30 发。");
                result.TaskPlan = "继续普通训练，积累同系统 DPI 的重复数据。";
                return result;
            }

            var eligible = new List<QuadrantFeature>();
            for (var i = 0; i < features.Quadrants.Length; i++)
                if (features.Quadrants[i].N >= MinimumQuadrantN)
                    eligible.Add(features.Quadrants[i]);
            if (eligible.Count < 2)
            {
                result.Issue = AnalysisIssue.Insufficient;
                result.Headline = "象限样本分布不均，暂时无法比较。";
                result.TaskPlan = "先补齐各象限样本，再分析。";
                return result;
            }

            var focus = eligible[0];
            var best = eligible[0];
            for (var i = 1; i < eligible.Count; i++)
            {
                if (eligible[i].HitRate < focus.HitRate) focus = eligible[i];
                if (eligible[i].HitRate > best.HitRate) best = eligible[i];
            }

            var averageHit = 0.0;
            var averageEff = 0.0;
            var averageInterval = 0.0;
            for (var i = 0; i < eligible.Count; i++)
            {
                averageHit += eligible[i].HitRate;
                averageEff += eligible[i].MeanEfficiency;
                averageInterval += eligible[i].MedianIntervalMs;
            }
            averageHit /= eligible.Count;
            averageEff /= eligible.Count;
            averageInterval /= eligible.Count;

            result.FocusQuadrant = focus.Name;
            result.Confidence = focus.N >= 30 && focus.HitHigh - focus.HitLow < 0.25
                ? "中" : "低";

            var hitGap = averageHit - focus.HitRate;
            var effGap = averageEff - focus.MeanEfficiency;
            var intervalGap = focus.MedianIntervalMs - averageInterval;

            if (hitGap >= 0.05)
            {
                result.Issue = AnalysisIssue.Accuracy;
                result.Headline = "优先处理" + focus.Name + "的落点准确性问题。";
                result.Evidence.Add(focus.Name + "命中率 " + (focus.HitRate * 100).ToString("0.0") +
                    "%，比可用象限平均低 " + (hitGap * 100).ToString("0.0") + " 个百分点。");
                result.Recommendations.Add("降低速度要求，保持当前目标大小，先练短距离稳定性。");
                result.Recommendations.Add("下一轮以命中率和终点误差为主，不以点击间隔为唯一指标。");
                result.TaskPlan = focus.Name + "比例 50%，短距离，当前目标大小，60 秒。";
            }
            else if (effGap >= 0.04)
            {
                result.Issue = AnalysisIssue.PathControl;
                result.Headline = "优先处理" + focus.Name + "的路径控制问题。";
                result.Evidence.Add(focus.Name + "路径效率 " + focus.MeanEfficiency.ToString("0.000") +
                    "，低于可用象限平均 " + (effGap * 100).ToString("0.0") + "%。");
                result.Evidence.Add("平均横向偏差 " + focus.MeanDeviation.ToString("0.000") +
                    "，反向比例 " + (focus.MeanReverse * 100).ToString("0.0") + "%。");
                result.Recommendations.Add("短距离直线练习，关注过冲和横向偏差，不先提高速度。");
                result.TaskPlan = focus.Name + "比例 50%，短距离，当前目标大小，先稳定路径。";
            }
            else if (intervalGap >= 100)
            {
                result.Issue = AnalysisIssue.Hesitation;
                result.Headline = "优先处理" + focus.Name + "的起手犹豫问题。";
                result.Evidence.Add(focus.Name + "中位点击间隔 " + focus.MedianIntervalMs.ToString("0") +
                    "ms，比可用象限平均高 " + intervalGap.ToString("0") + "ms。");
                result.Recommendations.Add("缩短目标距离或增大目标，先降低犹豫，再逐步压缩间隔。");
                result.TaskPlan = focus.Name + "比例 40%，短距离，略大目标，训练起手。";
            }
            else
            {
                result.Issue = AnalysisIssue.Balanced;
                result.Headline = "当前四象限差异不明显，先保持稳定训练。";
                result.Evidence.Add("命中率 " + (focus.HitRate * 100).ToString("0.0") +
                    "%，与最强象限 " + best.Name + " 的差距未超过当前阈值。");
                result.Recommendations.Add("维持均衡训练，继续积累样本后再做定向强化。");
                result.TaskPlan = "四象限均衡比例，保持当前目标大小和距离。";
            }

            result.Evidence.Add("样本量：" + focus.N + " 发；命中率 95%CI " +
                (focus.HitLow * 100).ToString("0.0") + "%–" +
                (focus.HitHigh * 100).ToString("0.0") + "%。");
            if (result.Confidence == "低")
                result.Evidence.Add("置信区间较宽，结论只能作为候选，不作强判断。");
            return result;
        }
    }
}
