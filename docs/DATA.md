# 数据格式

## Session

一局训练的元数据：玩家、DPI、时长、得分、命中数、目标半径。

## Shots

每次射击一行，关键字段：

```text
index, time, hit, movementQuadrant,
chosenTargetId, targetX/Y, aimX/Y, offsetNormalized,
clickTime, previousClickTime, movementOnsetTime,
targetBornTime, targetEnterTime,
intendedTargetId, intentConfidence,
layoutId, layoutCount
```

## Candidates

每个 shot 对应的候选目标：

```text
shotIndex, id, x, y, radius, distance,
directionDegrees, chosen, born
```

`distance` 为相对目标半径的归一化距离；`directionDegrees` 为相对上一发方向的屏幕角度。

## Samples

逐帧鼠标/准星记录：

```text
time, yaw, pitch, mouseDX, mouseDY,
aimX, aimY, inHitZone, inMissZone, inCorridor,
corridorIndex, isShotSample, shotIndex,
speedWorld, speedDegPerSec, speedMouse
```

## Corridors

两次命中 A→B 之间的路径：

```text
straightDistance, pathLength, efficiency,
meanAbsDeviation, maxDeviation, reverseRatio,
meanSpeedWorld, maxSpeedWorld
```

## 隐私

原始 JSON 包含本机玩家 ID 和操作轨迹，不应提交到公开仓库。仓库的 `.gitignore` 已排除 `AimData` 的常见导出目录。
