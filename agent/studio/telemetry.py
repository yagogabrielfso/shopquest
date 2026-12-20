"""One OpenTelemetry span per node: time, drafts, tokens and score. The texts are never recorded."""

from functools import wraps
from typing import Any, Protocol, cast

from langgraph.errors import GraphBubbleUp
from opentelemetry.trace import Tracer

from studio.state import State


class Node(Protocol):
    def __call__(self, state: State) -> State: ...


RECORDED = ("drafts", "tokens", "score", "status")


def traced(tracer: Tracer, name: str, node: Node) -> Node:
    @wraps(node)
    def run(state: State) -> State:
        paused: GraphBubbleUp | None = None
        update: dict[str, Any] = {}
        with tracer.start_as_current_span(f"studio.{name}") as span:
            try:
                update = dict(node(state))
            except GraphBubbleUp as pause:  # interrupt() stops a node with an exception: waiting is not an error
                span.set_attribute("studio.waiting", True)
                paused = pause
            for key in RECORDED:
                if key in update:
                    span.set_attribute(f"studio.{key}", update[key])
            if "feedback" in update:
                span.set_attribute("studio.problems", len(update["feedback"]))
        if paused is not None:
            raise paused
        return cast(State, update)

    return run
