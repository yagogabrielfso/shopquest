from collections.abc import Iterator
from pathlib import Path

import httpx
import pytest
from langgraph.checkpoint.memory import InMemorySaver
from langgraph.checkpoint.sqlite import SqliteSaver
from langgraph.types import Command

from assistant import extractors
from assistant.graph import build
from assistant.state import CartLine, Extraction, Product, WantedItem

CONFIG = {"configurable": {"thread_id": "t"}}


class FakeShop:
    def __init__(self, failures: int = 0, approved: bool = True) -> None:
        self.orders: list[list[CartLine]] = []
        self.keys: list[str] = []
        self.failures, self.approved = failures, approved

    def products(self) -> list[Product]:
        return [Product(id="p1", name="Mug", price="19.90"), Product(id="p2", name="Keyboard", price="250.00")]

    def place_order(self, cart: list[CartLine]) -> str:
        self.orders.append(cart)
        return f"order-{len(self.orders)}"

    def pay(self, order_id: str, idempotency_key: str) -> bool:
        self.keys.append(idempotency_key)
        if len(self.keys) <= self.failures:
            raise httpx.ConnectError("connection lost")
        return self.approved


def test_stops_for_approval_before_any_purchase():
    shop = FakeShop()
    result = build(shop, extractors.rules, InMemorySaver()).invoke({"request": "2 mugs"}, CONFIG)
    assert result["__interrupt__"][0].value["total"] == "39.80"
    assert shop.orders == [] and shop.keys == []


def test_approval_places_and_pays_once():
    shop = FakeShop()
    graph = build(shop, extractors.rules, InMemorySaver())
    graph.invoke({"request": "2 mugs"}, CONFIG)
    result = graph.invoke(Command(resume=True), CONFIG)
    assert result["status"] == "paid" and len(shop.orders) == 1 and shop.keys == ["assistant-order-1"]


@pytest.mark.parametrize("answer", [False, "yes", 1])
def test_anything_but_true_buys_nothing(answer: object):
    shop = FakeShop()
    graph = build(shop, extractors.rules, InMemorySaver())
    graph.invoke({"request": "2 mugs"}, CONFIG)
    graph.invoke(Command(resume=answer), CONFIG)
    assert shop.orders == [] and shop.keys == []


def test_another_process_resumes_from_disk(tmp_path: Path):
    db = str(tmp_path / "state.db")
    with SqliteSaver.from_conn_string(db) as saver:
        build(FakeShop(), extractors.rules, saver).invoke({"request": "2 mugs"}, CONFIG)
    shop = FakeShop()
    with SqliteSaver.from_conn_string(db) as saver:
        result = build(shop, extractors.rules, saver).invoke(Command(resume=True), CONFIG)
    assert result["status"] == "paid" and shop.orders[0][0]["quantity"] == 2


def test_payment_retry_reuses_the_same_key():
    shop = FakeShop(failures=2)
    graph = build(shop, extractors.rules, InMemorySaver())
    graph.invoke({"request": "2 mugs"}, CONFIG)
    assert graph.invoke(Command(resume=True), CONFIG)["status"] == "paid"
    assert shop.keys == ["assistant-order-1"] * 3 and len(shop.orders) == 1


def test_crash_while_paying_continues_without_a_second_order():
    shop = FakeShop(failures=3)
    graph = build(shop, extractors.rules, InMemorySaver())
    graph.invoke({"request": "2 mugs"}, CONFIG)
    with pytest.raises(httpx.ConnectError):
        graph.invoke(Command(resume=True), CONFIG)
    assert graph.get_state(CONFIG).next == ("pay",)
    assert graph.invoke(None, CONFIG)["status"] == "paid"
    assert len(shop.orders) == 1 and set(shop.keys) == {"assistant-order-1"}


def test_declined_payment():
    graph = build(FakeShop(approved=False), extractors.rules, InMemorySaver())
    graph.invoke({"request": "2 mugs"}, CONFIG)
    assert graph.invoke(Command(resume=True), CONFIG)["status"] == "declined"


def scripted(*answers: list[WantedItem]) -> tuple[extractors.Extractor, list[list[str]]]:
    """A stand-in for the model that returns these answers and records the problems it was told about."""
    seen: list[list[str]] = []
    queue: Iterator[list[WantedItem]] = iter(answers)

    def extract(request: str, catalog: list[str], problems: list[str]) -> Extraction:
        seen.append(problems)
        return Extraction(items=next(queue))

    return extract, seen


def test_a_wrong_answer_goes_back_with_the_reason():
    extract, seen = scripted([WantedItem(product="Cup", quantity=1)], [WantedItem(product="Mug", quantity=1)])
    result = build(FakeShop(), extract, InMemorySaver()).invoke({"request": "a cup"}, CONFIG)
    assert seen == [[], ["'Cup' is not in the catalog."]]
    assert result["__interrupt__"][0].value["total"] == "19.90"


@pytest.mark.parametrize("quantity", [0, -1, 11, 999])
def test_gives_up_after_two_attempts(quantity: int):
    bad = [WantedItem(product="Mug", quantity=quantity)]
    extract, seen = scripted(bad, bad)
    result = build(FakeShop(), extract, InMemorySaver()).invoke({"request": "many mugs"}, CONFIG)
    assert result["status"] == "not_understood" and len(seen) == 2
