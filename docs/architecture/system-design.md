# ShopQuest deployment proposal

The API runs as a single process (a modular monolith) backed by PostgreSQL, with one schema per module, and a simulated payment gateway. The first diagram is the proposed AWS deployment; the second page of the editable diagram shows local development.

```mermaid
flowchart LR
  Customers --> ALB
  subgraph VPC
    subgraph Public
      ALB[Application Load Balancer]
    end
    subgraph Private
      subgraph API[ASP.NET Core on ECS]
        Catalog
        Orders
        Payments
      end
      subgraph DB[PostgreSQL on RDS]
        SC[(schema catalog)]
        SO[(schema orders)]
        SP[(schema payments)]
      end
      Catalog --> SC
      Orders --> SO
      Payments --> SP
    end
    ALB --> API
  end
  Payments --> Provider[External payment provider]
```

[Editable diagram](system-design.drawio) (two pages: AWS deployment proposal and local development)

## Local development

`docker compose up -d` starts PostgreSQL 17 with a persistent volume and a healthcheck. In Development, the API applies each module's migrations at startup; each module keeps its own `__EFMigrationsHistory` table in its own schema. Integration tests start a throwaway PostgreSQL with Testcontainers and run the same migrations. Other environments run a migration bundle in the pipeline before the new version goes live.

## Deployment trade-offs

One deployment keeps pricing, order placement and payment coordination in process. Separate services would allow independent scaling at the cost of network calls and distributed failure handling. The proposed database uses one schema per module. Orders obtains prices through the Catalog contract so schema changes remain local to Catalog.

## Failure modes

- **Repeated request after completion.** Orders scopes the client key to the order. Payments can look up the saved outcome for that attempt.
- **Concurrent attempts.** Two requests can both miss the initial lookup. Payments now reserves the idempotency key with a unique index before calling the provider: the request that loses the insert returns the winner's outcome, or Pending while the winner is still authorizing.
- **Timeout after authorization.** The provider may have charged the customer even when the API has no saved outcome. Production deployment requires provider-side deduplication and reconciliation of uncertain outcomes.
