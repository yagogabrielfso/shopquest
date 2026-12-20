# ShopQuest

A modular ASP.NET Core checkout API built with .NET 11. Catalog supplies prices, Orders owns order state, and Payments records authorization outcomes. The modules communicate through public contracts in a single process.

## Run locally

With the .NET 11 SDK installed, run these commands from the repository root.

```sh
dotnet test ShopQuest.slnx
dotnet run --project src/ShopQuest.Api
```

## Payment retries

After placing an order with `POST /orders`, send `POST /orders/{id}/pay` with an `Idempotency-Key` header of up to 64 characters. Reuse the same key for a retry of the same attempt. An omitted or blank key generates a new attempt identifier.

The [integration tests](tests/ShopQuest.IntegrationTests/Orders/IdempotentPayTests.cs) exercise this behavior. The current implementation uses EF Core InMemory and a simulated gateway. State is lost on restart. Concurrent requests can reach the gateway before a result is saved.

## Shopping assistant

[`agent/`](agent) is a small [LangGraph](https://docs.langchain.com/oss/python/langgraph/overview) service that turns a sentence into an order. It stops and waits for approval before buying, and it survives a restart while waiting. With the API running and [uv](https://docs.astral.sh/uv/) installed:

```sh
cd agent
uv run python -m assistant ask "2 mugs and 1 keyboard" --thread demo
uv run python -m assistant approve --thread demo
uv run python -m assistant history --thread demo
uv run pytest
uv run python -m evals.run
```

The products must exist in the catalog (`POST /products`). By default it uses text rules and needs no key. To use a model, set `ASSISTANT_MODEL` (for example `anthropic:claude-haiku-5-5`) and the provider's API key.

```mermaid
graph LR
    load_catalog --> understand --> check
    check -- problems, first attempt --> understand
    check -- still wrong --> not_understood
    check -- cart is valid --> approve
    approve -- approved --> place_order --> pay
    approve -- rejected --> finish([end])
```

## Product copy agents

[`agent/studio`](agent/studio) has two agents that check each other. One writes the product text, code checks the facts, and the other gives a score. Below 7, the text goes back with the reasons. A person approves the result. Every step prints its time, tokens and score.

```sh
cd agent
uv run python -m studio write Mug --notes "350 ml ceramic, goes in the dishwasher" --thread mug
uv run python -m studio approve --thread mug
uv run python -m evals.studio
```

It needs no key by default. To use models, set `STUDIO_WRITER` and `STUDIO_REVIEWER` (for example `anthropic:claude-haiku-5-5`) and the provider's API key.

```mermaid
graph LR
    load --> write --> check
    check -- wrong facts --> write
    check -- facts are right --> review
    review -- below 7 --> write
    review -- 7 or more --> approve --> finish([end])
    check & review -- 3 drafts or token limit --> give_up
```

## MCP server

`uv run python -m assistant.mcp_server` (in `agent/`) lets any MCP client list products and get a quote over stdio. It cannot buy.

## Architecture

- [Architecture decisions](docs/adr/README.md)
- [Deployment proposal and failure modes](docs/architecture/system-design.md)
