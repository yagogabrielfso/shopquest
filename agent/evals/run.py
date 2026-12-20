"""Scores an extractor on the same cases: first the rules, then a model if ASSISTANT_MODEL is set.

uv run python -m evals.run
"""

import json
import os
from pathlib import Path

from assistant import extractors

CATALOG = ["Mug", "Keyboard", "Mouse Pad"]


def score(extract: extractors.Extractor) -> tuple[int, int]:
    cases = json.loads(Path(__file__).with_name("cases.json").read_text())
    passed = 0
    for case in cases:
        got = {i.product: i.quantity for i in extract(case["request"], CATALOG, []).items}
        ok = got == case["expected"]
        passed += ok
        print("PASS" if ok else "FAIL", case["request"], "" if ok else f"-> {got}")
    return passed, len(cases)


if __name__ == "__main__":
    print("rules: {} of {}".format(*score(extractors.rules)))
    if name := os.environ.get("ASSISTANT_MODEL"):
        print("{}: {} of {}".format(name, *score(extractors.model(name))))
