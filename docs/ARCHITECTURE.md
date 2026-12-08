# 架构

## 运行时

```text
GameBootstrap
  ├─ 生成相机 / 灯光 / 房间 / 目标
  ├─ SixTargetsGame      射击、计时、计分
  ├─ AimTelemetry        逐帧轨迹、候选、走廊
  ├─ HudController       HUD、结算、分析页
  └─ DpiCalibration      DPI 校准与 Session
```

分析页的图表由 `DashboardCharts` 在 `Texture2D` 上逐像素绘制，再交给 `RawImage` 显示。不依赖外部图表库。

## 数据流

```text
射击/鼠标事件
  → AimTelemetry.Session
  → aim_session_*.json
  → analysis/json_to_records.py
  → XLSX（Session / Shots / Candidates / Samples / Corridors）
  → analysis/*.py
```

分析层只读原始 JSON/XLSX，不反向写入采集层。

## 页面

分析页分为：

- `History`：历史记录与 DPI
- `AimTerrain`：四方向轨迹/距离
- `Decision`：单次候选决策与 A/B/C/D
- `AI Analysis`：统计摘要与本地 14B
- `Phase Ribbon`：速度曲线与阶段

每个区块使用 `RectMask2D` 裁剪，子元素不能溢出卡片。

## Claim 分析

`analysis/verifiable_llm_analysis.py`：

1. 统计层生成 Claim（值、单位、n、p、CI、来源）
2. LLM 只输出引用 `{cid}` 的分析 JSON
3. 代码替换数字
4. 校验：
   - claim id 存在
   - 没有自由数字
   - 置信度不越界
   - 没有“证明/一定/所有玩家”等词
5. 失败回退确定性模板

这一层的目标不是让 LLM 更保守，而是让数字在结构上无法被改写。
