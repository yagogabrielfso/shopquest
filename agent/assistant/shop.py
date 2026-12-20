"""HTTP client for the ShopQuest API: the only place that knows its routes."""

import json
from decimal import Decimal
from typing import Protocol

import httpx

from assistant.state import CartLine, Product


class PaymentNotSettled(Exception):
    """The API answered 409: retry with the same key."""


class Shop(Protocol):
    def products(self) -> list[Product]: ...
    def place_order(self, cart: list[CartLine]) -> str: ...
    def pay(self, order_id: str, idempotency_key: str) -> bool: ...


class HttpShop:
    def __init__(self, client: httpx.Client) -> None:
        self._client = client

    def products(self) -> list[Product]:
        response = self._client.get("/products")
        response.raise_for_status()
        rows = json.loads(response.text, parse_float=Decimal)
        return [Product(id=r["id"], name=r["name"], price=str(r["price"])) for r in rows]

    def place_order(self, cart: list[CartLine]) -> str:
        lines = [{"productId": line["product_id"], "quantity": line["quantity"]} for line in cart]
        response = self._client.post("/orders", json={"lines": lines})
        response.raise_for_status()
        return str(response.json()["id"])

    def pay(self, order_id: str, idempotency_key: str) -> bool:
        response = self._client.post(f"/orders/{order_id}/pay", headers={"Idempotency-Key": idempotency_key})
        if response.status_code == httpx.codes.CONFLICT:
            raise PaymentNotSettled(order_id)
        response.raise_for_status()
        return bool(response.json()["status"] == "Paid")
