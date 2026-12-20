"""Writer and reviewer: load -> write -> check -> review -> approve, going back to write while there are problems.

Cheap checks come first: code looks for wrong facts before a model is paid to judge the text.
"""

from typing import Any, Literal

from langgraph.checkpoint.base import BaseCheckpointSaver
from langgraph.graph import END, START, StateGraph
from langgraph.graph.state import CompiledStateGraph
from langgraph.types import interrupt
from opentelemetry.trace import Tracer

from assistant.shop import Shop
from studio import guard
from studio.agents import Reviewer, Writer
from studio.state import Copy, Facts, State
from studio.telemetry import traced

MIN_SCORE = 7
MAX_DRAFTS = 3
MAX_TOKENS = 20_000


def build(
    shop: Shop, write_copy: Writer, review_copy: Reviewer, checkpointer: BaseCheckpointSaver[Any], tracer: Tracer
) -> CompiledStateGraph[State, None, State, State]:
    def load(state: State) -> State:
        for p in shop.products():
            if p["name"].casefold() == state["product"].casefold():
                facts = Facts(name=p["name"], price=p["price"], notes=state.get("notes", ""))
                return {"facts": facts, "feedback": [], "drafts": 0, "tokens": 0, "status": "writing"}
        return {"status": "not_found"}

    def write(state: State) -> State:
        copy, used = write_copy(state["facts"], state["feedback"])
        return {"copy": copy.model_dump(), "drafts": state["drafts"] + 1, "tokens": state["tokens"] + used}

    def check(state: State) -> State:
        return {"feedback": guard.problems(Copy(**state["copy"]), state["facts"])}

    def review(state: State) -> State:
        result, used = review_copy(state["facts"], Copy(**state["copy"]))
        return {"score": result.score, "feedback": result.problems, "tokens": state["tokens"] + used}

    def approve(state: State) -> State:
        answer = interrupt({"copy": state["copy"], "score": state["score"]})
        return {"status": "approved" if answer is True else "rejected"}

    def give_up(state: State) -> State:
        return {"status": "gave_up"}

    def again(state: State) -> Literal["write", "give_up"]:
        spent = state["drafts"] >= MAX_DRAFTS or state["tokens"] >= MAX_TOKENS
        return "give_up" if spent else "write"

    def after_check(state: State) -> Literal["write", "give_up", "review"]:
        return again(state) if state["feedback"] else "review"

    def after_review(state: State) -> Literal["write", "give_up", "approve"]:
        return "approve" if state["score"] >= MIN_SCORE else again(state)

    graph = StateGraph(State)
    for name, node in (
        ("load", load),
        ("write", write),
        ("check", check),
        ("review", review),
        ("approve", approve),
        ("give_up", give_up),
    ):
        graph.add_node(name, traced(tracer, name, node))
    graph.add_edge(START, "load")
    graph.add_conditional_edges("load", lambda s: END if s.get("status") == "not_found" else "write", ["write", END])
    graph.add_edge("write", "check")
    graph.add_conditional_edges("check", after_check)
    graph.add_conditional_edges("review", after_review)
    graph.add_edge("approve", END)
    graph.add_edge("give_up", END)
    return graph.compile(checkpointer=checkpointer)
