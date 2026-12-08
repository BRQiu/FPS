"""
One-click local analysis pipeline for AB choice data.

Usage:
  python run_local_analysis.py --data "D:/projects/aim lab/data" --out "D:/projects/aim lab/UnitySixTargets/Analysis"

Requires:
  - Ollama running with qwen2.5:14b
  - Python packages: openpyxl, scipy
"""
from __future__ import annotations

import argparse
import os
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent


def run(script: str, env: dict[str, str]) -> None:
    path = ROOT / script
    if not path.exists():
        raise FileNotFoundError(path)
    print(f"\n=== {script} ===")
    subprocess.run([sys.executable, str(path)], env=env, check=True)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--data", default=r"D:\projects\aim lab\data")
    parser.add_argument("--out", default=str(ROOT))
    parser.add_argument("--model", default="qwen2.5:14b")
    parser.add_argument("--url", default="http://127.0.0.1:11434/v1/chat/completions")
    parser.add_argument("--api-key", default="ollama")
    parser.add_argument("--num-ctx", default="4096")
    parser.add_argument("--no-llm", action="store_true")
    args = parser.parse_args()

    data = Path(args.data)
    out = Path(args.out)
    if not data.exists():
        raise SystemExit(f"Data directory not found: {data}")
    out.mkdir(parents=True, exist_ok=True)

    env = os.environ.copy()
    env["AB_DATA"] = str(data)
    env["AB_OUT"] = str(out)
    env["LLM_API_URL"] = args.url
    env["LLM_API_KEY"] = args.api_key
    env["LLM_MODEL"] = args.model
    env["OLLAMA_NUM_CTX"] = args.num_ctx

    run("ab_choice_agent.py", env)
    run("comprehensive_analysis.py", env)
    run("advanced_analysis.py", env)
    if not args.no_llm:
        run("llm_analyst.py", env)
        run("comprehensive_llm.py", env)
    run("fusion_agent.py", env)
    run("comprehensive_fusion.py", env)
    print(f"\nFinal plan: {out / 'comprehensive_final_plan.md'}")


if __name__ == "__main__":
    main()
