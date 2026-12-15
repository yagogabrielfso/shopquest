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

## Architecture

- [Architecture decisions](docs/adr/README.md)
- [Deployment proposal and failure modes](docs/architecture/system-design.md)

## React storefront

Run the API and Vite together using the [local setup and interview exercises](web/README.md). The browser uses Vite's development proxy. The .NET service remains unchanged.
