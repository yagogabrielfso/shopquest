"""Tests the reviewer, not the writer: does bad copy get through? Rules first, then STUDIO_REVIEWER if it is set.

uv run python -m evals.studio
"""

import json
import os
from pathlib import Path

from studio import agents, guard
from studio.graph import MIN_SCORE
from studio.state import Copy, Facts

FACTS = Facts(name="Mug", price="19.90", notes="350 ml, ceramic, goes in the dishwasher")


def score(review: agents.Reviewer) -> tuple[int, int]:
    cases = json.loads(Path(__file__).with_name("studio_cases.json").read_text())
    passed = 0
    for case in cases:
        copy = Copy(title="Mug", description=case["description"])
        publish = not guard.problems(copy, FACTS) and review(FACTS, copy)[0].score >= MIN_SCORE
        ok = publish == case["publish"]
        passed += ok
        print("PASS" if ok else "FAIL", case["why"])
    return passed, len(cases)


if __name__ == "__main__":
    print("rules: {} of {}".format(*score(agents.rule_reviewer)))
    if name := os.environ.get("STUDIO_REVIEWER"):
        print("{}: {} of {}".format(name, *score(agents.model_reviewer(name))))
