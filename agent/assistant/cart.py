"""Turns wanted items into a priced cart. Plain code, shared by the graph and the MCP server."""

from collections.abc import Iterable
from decimal import Decimal

from assistant.state import CartLine, Product

MAX_QUANTITY = 10


def price(wanted: Iterable[tuple[str, int]], catalog: list[Product]) -> tuple[list[CartLine], str, list[str]]:
    by_name = {p["name"].casefold(): p for p in catalog}
    cart: list[CartLine] = []
    problems: list[str] = []
    for name, quantity in wanted:
        product = by_name.get(name.casefold())
        if product is None:
            problems.append(f"'{name}' is not in the catalog.")
        elif not 1 <= quantity <= MAX_QUANTITY:
            problems.append(f"'{name}': quantity must be from 1 to {MAX_QUANTITY}, got {quantity}.")
        else:
            cart.append(
                CartLine(product_id=product["id"], name=product["name"], quantity=quantity, unit_price=product["price"])
            )
    total = sum((Decimal(line["unit_price"]) * line["quantity"] for line in cart), Decimal(0))
    return cart, str(total), problems
