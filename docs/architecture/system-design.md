# ShopQuest deployment proposal

The API currently runs as a single process with in-memory storage and a simulated payment gateway. The following diagram describes a proposed AWS deployment.

```mermaid
flowchart LR
  Customers --> ALB
  subgraph VPC
    subgraph Public
      ALB[Application Load Balancer]
    end
    subgraph Private
      API[ASP.NET Core on ECS] --> DB[(PostgreSQL on RDS)]
    end
    ALB --> API
  end
  API --> Provider[External payment provider]
```

[Editable diagram](system-design.drawio)

## Deployment trade-offs

One deployment keeps pricing, order placement and payment coordination in process. Separate services would allow independent scaling at the cost of network calls and distributed failure handling. The proposed database uses one schema per module. Orders obtains prices through the Catalog contract so schema changes remain local to Catalog.

## Failure modes

- **Repeated request after completion.** Orders scopes the client key to the order. Payments can look up the saved outcome for that attempt.
- **Concurrent attempts.** Two requests can both miss the initial lookup. A unique index can prevent duplicate records in PostgreSQL, but authorization currently happens before persistence.
- **Timeout after authorization.** The provider may have charged the customer even when the API has no saved outcome. Production deployment requires provider-side deduplication and reconciliation of uncertain outcomes.
