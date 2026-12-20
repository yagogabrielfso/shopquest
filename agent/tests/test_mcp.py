import asyncio

from mcp import Client

from assistant.mcp_server import build
from tests.test_graph import FakeShop


def test_another_agent_can_quote_but_not_buy():
    async def session():
        async with Client(build(FakeShop())) as client:
            tools = {t.name for t in (await client.list_tools()).tools}
            items = [{"product": "mug", "quantity": 2}, {"product": "Bicycle", "quantity": 1}]
            return tools, await client.call_tool("quote", {"items": items})

    tools, result = asyncio.run(session())
    assert tools == {"list_products", "quote"}
    assert result.structured_content["total"] == "39.80"
    assert result.structured_content["problems"] == ["'Bicycle' is not in the catalog."]
