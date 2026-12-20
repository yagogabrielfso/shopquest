"""uv run python -m studio write Mug --notes "350 ml ceramic, goes in the dishwasher" --thread mug
uv run python -m studio approve --thread mug
"""

import argparse
import json
import os
import sys

import httpx
from langchain_core.runnables import RunnableConfig
from langgraph.checkpoint.sqlite import SqliteSaver
from langgraph.types import Command
from opentelemetry.sdk.trace import ReadableSpan, TracerProvider
from opentelemetry.sdk.trace.export import ConsoleSpanExporter, SimpleSpanProcessor

from assistant.shop import HttpShop
from studio import agents
from studio.graph import build


def _line(span: ReadableSpan) -> str:
    ms = ((span.end_time or 0) - (span.start_time or 0)) / 1e6
    values = " ".join(f"{k.removeprefix('studio.')}={v!s}" for k, v in (span.attributes or {}).items())
    return f"{span.name:<16}{ms:8.1f} ms  {values}\n"


def main() -> None:
    parser = argparse.ArgumentParser(prog="studio")
    parser.add_argument("action", choices=["write", "approve", "reject"])
    parser.add_argument("product", nargs="?", default="")
    parser.add_argument("--notes", default="")
    parser.add_argument("--thread", default="default")
    args = parser.parse_args()

    writer, reviewer = os.environ.get("STUDIO_WRITER", ""), os.environ.get("STUDIO_REVIEWER", "")
    provider = TracerProvider()
    provider.add_span_processor(SimpleSpanProcessor(ConsoleSpanExporter(out=sys.stderr, formatter=_line)))
    config: RunnableConfig = {"configurable": {"thread_id": args.thread}}
    url = os.environ.get("SHOPQUEST_URL", "http://localhost:5226")
    with httpx.Client(base_url=url, timeout=10) as client, SqliteSaver.from_conn_string("studio.db") as saver:
        graph = build(
            HttpShop(client),
            agents.model_writer(writer) if writer else agents.template_writer,
            agents.model_reviewer(reviewer) if reviewer else agents.rule_reviewer,
            saver,
            provider.get_tracer("shopquest.studio"),
        )
        waiting = graph.get_state(config).interrupts
        if args.action == "write":
            if not args.product or waiting:
                parser.error("write needs a product and a thread with nothing waiting for approval")
            result = graph.invoke({"product": args.product, "notes": args.notes}, config)
        elif not waiting:
            parser.error("nothing is waiting for approval in this thread")
        else:
            result = graph.invoke(Command(resume=args.action == "approve"), config)
        if pending := graph.get_state(config).interrupts:
            print("Waiting for approval:", json.dumps(pending[0].value, indent=2))
        else:
            print(result["status"], *result.get("feedback", []))


if __name__ == "__main__":
    main()
