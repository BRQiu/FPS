# FPS · 六目标射击分析系统

一个面向 **第一人称六目标瞄准训练** 的开源项目：Unity 客户端、运行时数据采集、游戏内可视化分析，以及基于 Claim 的可验证 LLM 分析。

> 目标不是做一个“看起来专业”的图表页，而是把一次射击拆成可回查的指标：落点、路径、阶段、方向候选、统计不确定性和训练建议。

![主界面](docs/images/menu_current.png)

## 特性

- **六目标 FPS 训练**：固定站位、6 个随机目标、60 秒计分、DPI 校准、命中判定与近失记录。
- **运行时 UI**：所有界面由代码生成，不依赖预制体或外部图表库。
- **完整遥测**：逐帧鼠标轨迹、速度、A→B 走廊、候选目标、目标出现/进入/点击时间。
- **游戏内分析页**：历史、DPI 过滤、方向×距离地形、候选决策、轨迹阶段、AI 解释。
- **可验证分析**：Claim 表 + 占位符 + 写入前校验，限制 LLM 编造数字。
- **本地优先**：数据保存在本机；LLM 通过本机 Ollama 调用，不默认上传。

![分析页](docs/images/analysis_dark.png)

## 文档

- [视图规范与联动](docs/VIEWS.md)：每个视图的编码、数据、交互、联动与解释边界
- [分析指标与边界](docs/ANALYSIS.md)：指标定义、来源、局限
- [数据格式](docs/DATA.md)：Session / Shots / Candidates / Samples / Corridors
- [架构](docs/ARCHITECTURE.md)：运行时、数据流、Claim 分析

## 环境

- Unity **2022.3.62f1c1 LTS**
- Windows x64
- 分析脚本：Python 3.10+

## 运行

直接用 Unity Hub 打开本目录，打开：

```text
Assets/Scenes/SampleScene.unity
```

场景本身几乎是空的，游戏对象由 `GameBootstrap` 在运行时生成。

构建：

```text
Unity 菜单：Six Targets → Build Windows x64
```

## 操作

| 输入 | 功能 |
|---|---|
| 鼠标 | 视角 |
| 左键 | 射击 |
| `[` / `]` | 调整灵敏度 |
| `M` | 静音 |
| `F11` | 全屏 |
| `Esc` | 暂停 |

## 数据

每局结束写入 JSON：

```text
%USERPROFILE%\AppData\LocalLow\Six Targets\Six Targets\Users\<player>\AimData
```

核心记录：

- `shots[]`：落点、命中、误差、候选目标、目标出现/进入/点击时间
- `mouseSamples[]`：时间、yaw/pitch、`aimX/aimY`、鼠标增量、速度、命中区域
- `corridors[]`：两次点击之间的路径、效率、偏差、反向微调

仓库不包含玩家数据。发布前请确认 `Analysis/records/`、`data/`、`*.xlsx`、`*.json` 均未提交。

## 分析

```bash
pip install -r requirements.txt
python analysis/json_to_records.py
python analysis/authoritative_analysis.py
```

`json_to_records.py` 会把 `AimData/*.json` 转换为分析用 XLSX；不会修改原始记录。

`authoritative_analysis.py` 计算：

- 命中率、误差、点击间隔
- reaction / primary / correction / click dwell
- LDLJ / SPARC
- 曲率、过冲
- 四方向卡方 + session 聚类 bootstrap

指标来源与限制写在生成报告的 `authoritative_report.md` 中。

## 可验证 LLM 分析

`analysis/verifiable_llm_analysis.py` 采用 Claim 模式：

```text
统计数字 → Claim 表
        → 14B 只输出带 {cid} 的分析 JSON
        → 数字替换
        → 写入前校验
```

LLM 负责分析、解释和训练建议；数字所有权留在 Claim 表。校验失败时回退到确定性模板。

本地模型：

```bash
ollama pull qwen2.5:14b
python analysis/verifiable_llm_analysis.py
```

## 目录

```text
Assets/Scripts/        Unity 运行时代码
Assets/Scenes/         启动场景
ProjectSettings/       Unity 项目设置
Packages/              Unity 包清单
analysis/              可移植的 Python 分析脚本
docs/                  架构、数据格式、指标说明
```

## 设计原则

1. **采集与分析分离**：分析只读原始 JSON，不反向影响游戏采集。
2. **数字与语义分离**：数值、单位、样本量、来源必须绑定。
3. **LLM 不拥有数字所有权**：只引用 Claim，校验后才进入页面。
4. **不确定性显式化**：p 值、CI、样本量、证据等级不能被文案抹掉。
5. **单玩家分析**：不做跨玩家比较，不把群体结论强加到个人。

## 状态

这是研究与工程原型，不是商业瞄准教练。分析指标仍在验证中，尤其是阶段阈值、平滑度和方向选择模型。详见 [docs/ANALYSIS.md](docs/ANALYSIS.md)。

## License

MIT，见 [LICENSE](LICENSE)。
