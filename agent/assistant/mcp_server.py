"""MCP server: lets any MCP client (an IDE, a chat app, another agent) read the shop.

Read-only on purpose. Buying stays in the graph, where a person approves it.

uv run python -m assistant.mcp_server
"""

import os

import httpx
from mcp.server import MCPServer

from assistant import cart
from assistant.shop import HttpShop, Shop
from assistant.state import Product, WantedItem


def build(shop: Shop) -> MCPServer:
    server = MCPServer("shopquest")

    @server.tool()
    def list_products() -> list[Product]:
        """List every product in the shop, with its current price."""
        return shop.products()

    @server.tool()
    def quote(items: list[WantedItem]) -> dict[str, object]:
        """Price a list of items without buying anything. `problems` explains what could not be priced."""
        lines, total, problems = cart.price([(i.product, i.quantity) for i in items], shop.products())
        return {"lines": lines, "total": total, "problems": problems}

    return server


if __name__ == "__main__":
    with httpx.Client(base_url=os.environ.get("SHOPQUEST_URL", "http://localhost:5226"), timeout=10) as client:
        build(HttpShop(client)).run()  # stdio
