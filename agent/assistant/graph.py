"""The graph: load_catalog -> understand <-> check -> approve -> place_order -> pay.

The model only interprets the sentence (understand). Prices, limits and the purchase are plain code.
"""

from decimal import Decimal
from typing import Any, Literal

import httpx
from langgraph.checkpoint.base import BaseCheckpointSaver
from langgraph.graph import END, START, StateGraph
from langgraph.graph.state import CompiledStateGraph
from langgraph.types import Command, RetryPolicy, interrupt

from assistant.extractors import Extractor
from assistant.shop import PaymentNotSettled, Shop
from assistant.state import CartLine, State

MAX_ATTEMPTS = 2
MAX_QUANTITY = 10


def build(
    shop: Shop, extract: Extractor, checkpointer: BaseCheckpointSaver[Any]
) -> CompiledStateGraph[State, None, State, State]:
    def load_catalog(state: State) -> State:
        return {"catalog": shop.products(), "attempts": 0, "problems": []}

    def understand(state: State) -> State:
        names = [p["name"] for p in state["catalog"]]
        found = extract(state["request"], names, state["problems"])
        return {"wanted": [i.model_dump() for i in found.items], "attempts": state["attempts"] + 1}

    def check(state: State) -> State:
        by_name = {p["name"].casefold(): p for p in state["catalog"]}
        cart: list[CartLine] = []
        problems: list[str] = []
        for item in state["wanted"]:
            name, quantity = str(item["product"]), int(str(item["quantity"]))
            product = by_name.get(name.casefold())
            if product is None:
                problems.append(f"'{name}' is not in the catalog.")
            elif not 1 <= quantity <= MAX_QUANTITY:
                problems.append(f"'{name}': quantity must be from 1 to {MAX_QUANTITY}, got {quantity}.")
            else:
                cart.append(
                    CartLine(
                        product_id=product["id"],
                        name=product["name"],
                        quantity=quantity,
                        unit_price=product["price"],
                    )
                )
        if not state["wanted"]:
            problems.append("No product was found in the request.")
        total = sum((Decimal(line["unit_price"]) * line["quantity"] for line in cart), Decimal(0))
        return {"cart": cart, "total": str(total), "problems": problems}

    def after_check(state: State) -> Literal["approve", "understand", "not_understood"]:
        if not state["problems"]:
            return "approve"
        return "understand" if state["attempts"] < MAX_ATTEMPTS else "not_understood"

    def not_understood(state: State) -> State:
        return {"status": "not_understood"}

    def approve(state: State) -> Command[Literal["place_order", "__end__"]]:
        # On resume this node runs again from its first line, so nothing with an effect may come before interrupt().
        approved = interrupt({"cart": state["cart"], "total": state["total"]})
        if approved is True:
            return Command(goto="place_order")
        return Command(goto="__end__", update={"status": "rejected"})

    def place_order(state: State) -> State:
        return {"order_id": shop.place_order(state["cart"])}

    def pay(state: State) -> State:
        # The key comes from saved state: a retry, or a new process, sends the same one and is charged once.
        paid = shop.pay(state["order_id"], f"assistant-{state['order_id']}")
        return {"status": "paid" if paid else "declined"}

    graph = StateGraph(State)
    graph.add_node("load_catalog", load_catalog)
    graph.add_node("understand", understand)
    graph.add_node("check", check)
    graph.add_node("not_understood", not_understood)
    graph.add_node("approve", approve)
    graph.add_node("place_order", place_order)
    # Only pay is retried: it is idempotent. POST /orders is not, so a retry there could create a second order.
    graph.add_node(
        "pay",
        pay,
        retry_policy=RetryPolicy(
            initial_interval=0.2, max_attempts=3, retry_on=(httpx.TransportError, PaymentNotSettled)
        ),
    )
    graph.add_edge(START, "load_catalog")
    graph.add_edge("load_catalog", "understand")
    graph.add_edge("understand", "check")
    graph.add_conditional_edges("check", after_check)
    graph.add_edge("not_understood", END)
    graph.add_edge("place_order", "pay")
    graph.add_edge("pay", END)
    return graph.compile(checkpointer=checkpointer)
