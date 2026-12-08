import json, re, os, urllib.request
from pathlib import Path

ROOT = Path(os.environ.get("AIM_OUT", Path(__file__).parent))
auth = json.loads((ROOT / "authoritative_result.json").read_text(encoding="utf-8"))
ab = json.loads((ROOT / "ab_agent_result.json").read_text(encoding="utf-8"))
q = auth["quadrants"]
p = ab["primary"]

claims = {
    "c_hit_lu": {"value": f"{q['左上']['hit']*100:.1f}%", "n": q['左上']['n']},
    "c_hit_rd": {"value": f"{q['右下']['hit']*100:.1f}%", "n": q['右下']['n']},
    "c_p_quad": {"value": f"{auth['p']:.4f}"},
    "c_same": {"value": f"{p['direction_counts']['same']}/{sum(p['direction_counts'].values())}"},
    "c_match": {"value": str(p["matched_choices"])},
    "c_p_dir": {"value": f"{p['p_direction']:.4f}"},
    "c_p_dist": {"value": f"{p['p_distance']:.3f}"},
    "c_over_far": {"value": f"{q['左下']['overshoot']:.2f}R"},
    "c_corr": {"value": f"{q['右上']['correction']:.0f}ms"},
}

def call_llm(prompt):
    url = "http://127.0.0.1:11434/v1/chat/completions"
    body = json.dumps({"model": "qwen2.5:14b", "messages": [
        {"role": "system", "content": "Return only valid JSON."},
        {"role": "user", "content": prompt}], "temperature": 0.2}).encode()
    req = urllib.request.Request(url, data=body, headers={"Content-Type": "application/json"}, method="POST")
    with urllib.request.urlopen(req, timeout=120) as r:
        data = json.loads(r.read().decode())
    text = data["choices"][0]["message"]["content"].strip()
    if text.startswith("```"):
        text = text.split("\n", 1)[1].rsplit("```", 1)[0]
    return json.loads(text)

prompt = f"""你是瞄准训练分析引擎。你只做分析、解释、训练建议，不计算新数字。
所有数字事实只能写成占位符 {{claim_id}}，不得直接写阿拉伯数字。
Claim 表：
{json.dumps(claims, ensure_ascii=False)}
要求：
- 结合目标、距离、方向选择、轨迹阶段进行解释，而不是只复述表格。
- 必须区分“观察”和“统计显著”；c_p_quad=0.2826，不能写“显著”。
- c_match 只有 29，方向结论只能写初步。
- 训练建议要具体、可执行，但不能承诺迁移或因果。
输出 JSON：
{{
 "summary": "2-3句，必须含占位符",
 "findings": [{{"text":"...","claim_ids":["..."],"confidence":"preliminary|medium"}}],
 "recommendations": [{{"text":"...","claim_ids":["..."],"kind":"training"}}]
}}
"""

try:
    analysis = call_llm(prompt)
    mode = "qwen2.5:14b"
except Exception as e:
    analysis = {
        "summary": "左上命中率 {c_hit_lu}，但四方向差异 {c_p_quad}，只能作为观察重点。距离接近时同向为 {c_same}，样本 {c_match}，方向结论初步。",
        "findings": [
            {"text": "左上 {c_hit_lu}，四方向 {c_p_quad}，不能称显著。", "claim_ids": ["c_hit_lu", "c_p_quad"], "confidence": "preliminary"},
            {"text": "等距选择 {c_match} 个，同向 {c_same}，方向 {c_p_dir}。", "claim_ids": ["c_match", "c_same", "c_p_dir"], "confidence": "preliminary"},
            {"text": "远距离过冲 {c_over_far}，修正 {c_corr}。", "claim_ids": ["c_over_far", "c_corr"], "confidence": "medium"},
        ],
        "recommendations": [
            {"text": "先练左上落点稳定性，不追速度。", "claim_ids": ["c_hit_lu"], "kind": "training"},
            {"text": "远距离先练减速和过冲控制。", "claim_ids": ["c_over_far"], "kind": "training"},
        ],
    }
    mode = f"fallback ({e})"

def cid_ok(cid):
    return cid in claims

def render(text):
    return re.sub(r"\{([a-zA-Z0-9_]+)\}", lambda m: claims[m.group(1)]["value"] if cid_ok(m.group(1)) else m.group(0), text)

problems = []
for section in [analysis.get("summary", "")] + [x.get("text", "") for x in analysis.get("findings", [])] + [x.get("text", "") for x in analysis.get("recommendations", [])]:
    for cid in re.findall(r"\{([a-zA-Z0-9_]+)\}", section):
        if not cid_ok(cid): problems.append("未知 claim: " + cid)
    # raw digits outside placeholders are forbidden
    stripped = re.sub(r"\{[a-zA-Z0-9_]+\}", "", section)
    if re.search(r"\d", stripped):
        problems.append("自由数字: " + section)
    for word in ["所有玩家", "证明", "一定", "必然"]:
        if word in section: problems.append("越界词: " + word)
if "显著" in analysis.get("summary", "") and "不显著" not in analysis.get("summary", "") and "不能" not in analysis.get("summary", ""):
    problems.append("证据越界: summary 写显著")

L = [f"# 14B 可验证分析（{mode}）\n", "## Claim 表\n", "| id | value |", "|---|---|"]
for k, v in claims.items():
    L.append(f"| {k} | {v['value']} |")
L += ["\n## 14B 分析\n", "**Summary**：", render(analysis.get("summary", "")), "\n**Findings**："]
for f in analysis.get("findings", []):
    L.append("- " + render(f.get("text", "")) + f"  `{','.join(f.get('claim_ids', []))}`")
L.append("\n**Recommendations**：")
for f in analysis.get("recommendations", []):
    L.append("- " + render(f.get("text", "")) + f"  `{','.join(f.get('claim_ids', []))}`")
L += ["\n## 校验\n", "通过" if not problems else "拒绝：" + "; ".join(problems)]
(ROOT / "verifiable_llm_demo.md").write_text("\n".join(L), encoding="utf-8")
(ROOT / "verifiable_llm_demo.json").write_text(json.dumps({"mode": mode, "analysis": analysis, "problems": problems}, ensure_ascii=False, indent=2), encoding="utf-8")
print("\n".join(L))
