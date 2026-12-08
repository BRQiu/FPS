import json, os
from pathlib import Path
from openpyxl import Workbook

SRC = Path(os.environ.get("AIM_DATA", Path.home() / "AppData/LocalLow/Six Targets/Six Targets/Users"))
OUT = Path(os.environ.get("AIM_RECORDS_OUT", Path(__file__).parent / "records"))
OUT.mkdir(parents=True, exist_ok=True)

def write_sheet(wb, name, rows, preferred):
    ws = wb.create_sheet(name)
    if not rows:
        ws.append(["empty"]); return
    keys = preferred + [k for k in rows[0].keys()
                        if k not in preferred and not isinstance(rows[0][k], (list, dict))]
    ws.append(keys)
    for r in rows:
        ws.append([r.get(k, "") if not isinstance(r.get(k), (list, dict)) else "" for k in keys])

files = sorted(SRC.rglob("aim_session_*.json"), key=lambda p: p.stat().st_mtime, reverse=True)[:3]
for f in files:
    j = json.loads(f.read_text(encoding="utf-8"))
    wb = Workbook(write_only=True)
    meta = {k: v for k, v in j.items() if not isinstance(v, (list, dict))}
    write_sheet(wb, "Session", [meta], list(meta.keys()))
    shots = j.get("shots", [])
    write_sheet(wb, "Shots", shots, ["index","time","hit","movementQuadrant","movementAngleDegrees","reactionMs","shotMs","chosenTargetId","clickTime","previousClickTime","movementOnsetTime","targetBornTime","targetEnterTime","intendedTargetId","intentConfidence","layoutId","layoutCount","offsetNormalized","targetX","targetY","aimX","aimY"])
    cands = []
    for s in shots:
        for c in s.get("candidates", []):
            cands.append({"shotIndex": s.get("index"), **c})
    write_sheet(wb, "Candidates", cands, ["shotIndex","id","x","y","radius","distance","directionDegrees","chosen","born"])
    write_sheet(wb, "Samples", j.get("mouseSamples", []), ["index","time","yaw","pitch","mouseDX","mouseDY","validAim","aimX","aimY","nearestTargetId","distanceToTarget","distanceNormalized","inHitZone","inMissZone","inCorridor","corridorIndex","isShotSample","shotIndex","speedWorld","speedDegPerSec","speedMouse"])
    write_sheet(wb, "Corridors", j.get("corridors", []), ["fromShotIndex","toShotIndex","fromTargetId","toTargetId","duration","sampleStart","sampleEnd","validSamples","insideSamples","maxDeviation","insideRatio","staysInside","pathLength","straightDistance","efficiency","meanSpeedWorld","maxSpeedWorld","p95SpeedWorld","meanSpeedDeg","maxSpeedDeg","meanAbsDeviation","rmsDeviation","meanAbsDeviationRatio","maxAbsDeviationRatio","reverseSampleCount","reverseEpisodeCount","reverseDistance","reverseRatio","reverseMaxSpeed","movementOctant","movementAngleDegrees","reverseOctant","reverseAngleDegrees"])
    target = OUT / (f.stem + ".xlsx")
    wb.save(target)
    print(target.name, len(shots), len(cands))
