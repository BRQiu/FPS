# 分析指标与边界

## 已实现

| 指标 | 定义 | 来源 |
|---|---|---|
| reaction | t5 − t3 | Warburton et al., PNAS Nexus 2023 |
| primary movement | 运动开始到速度降到峰值 10% | 采样近似 |
| correction | 主运动结束到目标进入 | 采样近似 |
| click dwell | 目标进入到点击 | 采样近似 |
| LDLJ | 归一化时间/速度的 dimensionless jerk 对数 | Balasubramanian et al., JNER 2015 |
| SPARC | 速度谱弧长，20Hz 截止 | Balasubramanian et al., JNER 2015 |
| overshoot | 沿 A→B 方向超过目标中心的最大距离 / R | Meyer et al., 1988 |
| direction effect | 四方向命中率卡方 + session 聚类 bootstrap | 探索性 |

## 方向选择

- 只使用 **AB ± 2R** 的近似等距候选
- 方向/距离条件 logit
- 输出同向/左转/右转/反向与 p 值
- 当前样本量小，结论标注为 `preliminary`

## 不适用

- **ISO throughput**：当前不是受控 A/W 的 Fitts 任务，不报告 throughput。
- **严格目标出现反应时间**：旧数据没有 targetBorn；当前使用 t5−t3，不能冒充目标出现反应。
- **跨玩家比较**：不做群体结论。
- **训练迁移**：没有前测/后测，不承诺训练效果。

## 已知限制

1. 阶段指标受采样率影响，是近似值。
2. 速度峰数对平滑参数敏感。
3. 条件 logit 样本少，方向结论只能作为初步证据。
4. 页面上的候选概率是候选级 softmax 估计，不是完整训练模型的后验概率。
5. LLM 分析必须经过 Claim 校验；未通过时回退模板。

## 参考

- ISO/TS 9241-411: https://www.iso.org/standard/54106.html
- Soukoreff & MacKenzie (2004): https://doi.org/10.1016/j.ijhcs.2004.09.001
- Warburton et al. (2023): https://doi.org/10.1093/pnasnexus/pgad249
- Balasubramanian et al. (2015): https://doi.org/10.1186/s12984-015-0090-9
- Meyer et al. (1988): https://doi.org/10.1037/0033-295X.95.3.340
