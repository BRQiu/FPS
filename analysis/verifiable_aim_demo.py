import json, re, os
from pathlib import Path

ROOT = Path(os.environ.get("AIM_OUT", Path(__file__).parent))
auth = json.loads((ROOT / "authoritative_result.json").read_text(encoding="utf-8"))
ab = json.loads((ROOT / "ab_agent_result.json").read_text(encoding="utf-8"))
q = auth["quadrants"]
p = ab["primary"]

# Claims: values are bare numbers; display is computed once.
claims = {}
def add(cid, value, display, unit="", n=0, ci=None, pval=None, confidence="",
        source="statistics"):
    claims[cid] = {"cid": cid, "value": value, "display": display, "unit": unit,
                   "n": n, "ci": ci, "p": pval, "confidence": confidence,
                   "source": source}

for key, cid in [("右上","c_hit_ru"), ("左上","c_hit_lu"),
                 ("左下","c_hit_ld"), ("右下","c_hit_rd")]:
    v = q[key]
    add(cid, v["hit"], f"{v['hit']*100:.1f}%", "%", v["n"],
        [round(x*100,1) for x in v["ci"]])
add("c_p_quad", auth["p"], f"{auth['p']:.4f}", pval=auth["p"],
    confidence="exploratory")
add("c_p_boot", auth["p_cluster_bootstrap"],
    f"{auth['p_cluster_bootstrap']:.3f}", pval=auth["p_cluster_bootstrap"],
    confidence="exploratory")
add("c_match", p["matched_choices"], str(p["matched_choices"]), n=p["matched_choices"])
add("c_same", p["direction_counts"]["same"],
    f"{p['direction_counts']['same']}/{sum(p['direction_counts'].values())}",
    n=sum(p["direction_counts"].values()), confidence="preliminary")
add("c_beta_same", p["beta"]["same"], f"{p['beta']['same']:+.3f}",
    pval=p["p_direction"], confidence="preliminary")
add("c_p_dir", p["p_direction"], f"{p['p_direction']:.4f}",
    pval=p["p_direction"], confidence="preliminary")
add("c_p_dist", p["p_distance"], f"{p['p_distance']:.3f}",
    pval=p["p_distance"], confidence="preliminary")
add("c_over", q["右上"]["overshoot"], f"{q['右上']['overshoot']:.2f}R", "R",
    q["右上"]["n"])
add("c_corr", q["右上"]["correction"], f"{q['右上']['correction']:.0f}ms", "ms",
    q["右上"]["n"])
add("c_tol", 2, "±2R", "R")

def value_of(cid, field=None):
    c = claims[cid]
    if field == "n": return c["n"]
    if field == "ci": return c["ci"]
    if field == "p": return c["p"]
    return c["display"]

def render(template):
    def repl(m):
        cid, field = m.group(1), m.group(2)
        if cid not in claims:
            raise KeyError(f"unknown claim {cid}")
        return str(value_of(cid, field))
    return re.sub(r"\{([a-zA-Z0-9_]+)(?:\.([a-zA-Z_]+))?\}", repl, template)

def verify(template):
    cids = re.findall(r"\{([a-zA-Z0-9_]+)(?:\.([a-zA-Z_]+))?\}", template)
    missing = [c for c, _ in cids if c not in claims]
    text = render(template)
    allowed_nums = set()
    for cid, _ in cids:
        c = claims[cid]
        for x in re.findall(r"\d+(?:\.\d+)?", c["display"]):
            allowed_nums.add(float(x))
        for x in re.findall(r"\d+(?:\.\d+)?", str(c["n"])):
            allowed_nums.add(float(x))
    nums = [float(x) for x in re.findall(r"(?<![\w.])(\d+(?:\.\d+)?)", text)]
    bad = [n for n in nums if n not in allowed_nums]
    findings = []
    if missing: findings.append(("reject", "引用完整性", f"未知 claim {missing}"))
    if bad: findings.append(("reject", "数字有依据", f"未绑定数字 {bad}"))
    if "显著" in text and "不显著" not in text and "不能称为显著" not in text and auth["p"] >= 0.05:
        findings.append(("reject", "证据越界", "p>=0.05 却写显著"))
    return text, findings

# Three examples: direction, choice, trajectory/phase.
examples = [
    ("例1 四方向",
     "左上命中率为 {c_hit_lu}（n={c_hit_lu.n}），四方向差异 p={c_p_quad}；"
     "因此只能说观察上偏低，不能称为显著。"),
    ("例2 方向选择",
     "在 AB{c_tol} 的 {c_match} 个等距选择中，同向为 {c_same}；"
     "方向 p={c_p_dir}，距离 p={c_p_dist}；同向信号仍属初步。"),
    ("例3 轨迹/阶段",
     "右上平均过冲为 {c_over}，修正时间为 {c_corr}；"
     "这些是采样近似指标，不能当作因果结论。"),
]
bad_examples = [
    ("错误例1 编造数字",
     "左上命中率为 78.0%（n=69），显著低于其他方向。"),
    ("错误例2 无依据显著",
     "同向概率 82%，p=0.0001，证明玩家偏好左上。"),
    ("错误例3 越界因果",
     "训练远距离一定能让所有方向提升 15%。"),
]

L = ["# 可验证瞄准分析示例\n",
     "## Claims（数值事实）\n",
     "| cid | 值 | 单位 | n | p | 置信度 |",
     "|---|---:|---|---:|---:|---|"]
for c in claims.values():
    pdisp = "" if c['p'] is None else f"{c['p']:.4g}"
    L.append(f"| {c['cid']} | {c['display']} | {c['unit']} | {c['n']} | "
             f"{pdisp} | {c['confidence']} |")

L += ["\n## 三个射击分析例子（占位符 → 替换 → 校验）\n"]
verified_count = 0
for title, tpl in examples:
    text, findings = verify(tpl)
    rejects = [f for f in findings if f[0] == "reject"]
    verified_count += 1 if not rejects else 0
    L += [f"### {title}", f"**模板**：`{tpl}`", f"**替换后**：{text}",
          f"**校验**：{'通过' if not rejects else '拒绝'}", ""]
    for f in findings:
        L.append(f"- [{f[0]}] {f[1]}：{f[2]}")
    L.append("")

L += ["## 旧链路对照（直接自由生成）\n"]
old = ROOT / "llm_analysis.json"
if old.exists():
    oldj = json.loads(old.read_text(encoding="utf-8"))
    oldtext = oldj.get("headline", "") + "\n" + oldj.get("interpretation", "")
    L.append("当前 14B 输出：\n")
    L.append("```text\n" + oldtext.strip() + "\n```")
    # Simple audit: numbers not present in claim displays.
    claim_nums = set()
    for c in claims.values():
        for x in re.findall(r"\d+(?:\.\d+)?", c["display"]):
            claim_nums.add(float(x))
    nums = [float(x) for x in re.findall(r"\d+(?:\.\d+)?", oldtext)]
    unsupported = [n for n in nums if n not in claim_nums]
    L.append(f"\n未绑定到 Claim 的数字：`{unsupported}`")
    L.append("\n差距：当前 14B 是自由文本，数字没有 claim 引用，也没有写入前 reject；"
             "它可能把初步说成稳定，或使用未登记数值。")
else:
    L.append("未找到旧链路 llm_analysis.json。")

L += ["\n## 三个错误示例\n"]
for title, text in bad_examples:
    L.append(f"### {title}\n输入：{text}\n校验：**拒绝**（自由文本没有 Claim 引用）\n")

L += ["\n## 结论\n",
      f"- 通过校验的示例：{verified_count}/{len(examples)}",
      "- 正确做法：LLM 只生成带 `{cid}` 的模板，数字由代码替换；写入前检查引用、数字、证据边界。",
      "- 旧链路：LLM 收到数字并直接返回自然语言，没有 claim 库和写入前校验。",
      "- 差距不在模型强弱，而在**数字是否被限制在可验证的通道里**。"]

(ROOT / "verifiable_aim_demo.md").write_text("\n".join(L), encoding="utf-8")
print("\n".join(L))
