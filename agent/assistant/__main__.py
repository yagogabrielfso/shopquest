"""Command line. Each call is a new process: the conversation continues from the checkpoint on disk.

uv run python -m assistant ask "2 mugs and 1 keyboard" --thread demo
uv run python -m assistant approve --thread demo
"""

import argparse
import json
import os

import httpx
from langchain_core.runnables import RunnableConfig
from langgraph.checkpoint.sqlite import SqliteSaver
from langgraph.types import Command

from assistant import extractors
from assistant.graph import build
from assistant.shop import HttpShop


def main() -> None:
    parser = argparse.ArgumentParser(prog="assistant")
    parser.add_argument("action", choices=["ask", "approve", "reject", "continue", "history", "draw"])
    parser.add_argument("request", nargs="?", default="")
    parser.add_argument("--thread", default="default")
    args = parser.parse_args()

    model = os.environ.get("ASSISTANT_MODEL", "")  # empty: rules, with no model and no key
    extract = extractors.model(model) if model else extractors.rules
    url = os.environ.get("SHOPQUEST_URL", "http://localhost:5226")
    config: RunnableConfig = {"configurable": {"thread_id": args.thread}}
    with httpx.Client(base_url=url, timeout=10) as client, SqliteSaver.from_conn_string("assistant.db") as saver:
        graph = build(HttpShop(client), extract, saver)
        if args.action == "draw":
            print(graph.get_graph().draw_mermaid())
            return
        if args.action == "history":
            for step in reversed(list(graph.get_state_history(config))):
                print(step.metadata.get("step") if step.metadata else "", "next:", step.next or "end")
            return
        saved = graph.get_state(config)
        if args.action == "ask":
            if not args.request:
                parser.error("ask needs the request text")
            if saved.next:
                parser.error(f"thread '{args.thread}' is stopped at {saved.next[0]}; finish it or use another thread")
            # A finished thread starts clean: a key left from the last purchase must not leak into this one.
            result = graph.invoke({"request": args.request, "cart": [], "wanted": []}, config)
        elif args.action == "continue":  # after a crash: None means "go on from the last checkpoint"
            if not saved.next or saved.interrupts:
                parser.error("nothing to continue in this thread")
            result = graph.invoke(None, config)
        else:
            if not saved.interrupts:
                parser.error("nothing is waiting for approval in this thread")
            result = graph.invoke(Command(resume=args.action == "approve"), config)
        if pending := graph.get_state(config).interrupts:
            print("Waiting for approval:", json.dumps(pending[0].value, indent=2))
        else:
            print(result["status"], result.get("order_id", ""), *result["problems"])


if __name__ == "__main__":
    main()
