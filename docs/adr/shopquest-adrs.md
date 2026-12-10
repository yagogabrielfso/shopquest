<!-- docs/adr/README.md -->
# Architecture Decision Records

- [0001. Deployment style](0001-deployment-style.md) — Modular monolith
- [0002. Repository strategy](0002-repository-strategy.md) — Monorepo
- [0003. Architecture inside each module](0003-architecture-inside-each-module.md) — Hexagonal (ports & adapters)
- [0004. Domain modeling](0004-domain-modeling.md) — DDD tactical where the domain is rich (Orders, Payments), CRUD elsewhere
- [0005. Boundaries (bounded contexts)](0005-boundaries-bounded-contexts.md) — Bounded contexts with public contracts, and an anti-corruption layer for the payment provider
- [0006. Where the data lives](0006-where-the-data-lives.md) — One database, one schema per module
- [0007. Reads and writes (persistence)](0007-reads-and-writes-persistence.md) — Light CQRS: EF Core + repositories for writes, projections (EF or Dapper) for reads, same database
- [0008. Communication between modules](0008-communication-between-modules.md) — Public contracts + mediator, and domain/integration events in process
- [0009. API style and error handling](0009-api-style-and-error-handling.md) — REST + ProblemDetails + Result pattern + validation in the pipeline
- [0010. Cross-cutting concerns and tests](0010-cross-cutting-concerns-and-tests.md) — Pipeline behaviors (logging, validation, transactions), OpenTelemetry, test pyramid with Testcontainers and architecture tests

---

<!-- docs/adr/0001-deployment-style.md -->
# 0001. Deployment style

Status: Accepted
Date: 2026-12-10

## Context
A team of 3 .NET developers, one product, requirements still changing every week, a few thousand daily users.

## Options considered
- Monolith
- Modular monolith
- Microservices
- Serverless functions

## Decision
Modular monolith.

## Justification
We chose Modular monolith because it's a system with 3 devs, and with requirements changing every week, the cost that matters is the cost of change... A modular monolith keeps one database and one deploy so, it's cheap, while de boundaries keep strong we can extract the application to a Microservice if any number justifies it

## Consequences
- One deployable with strong module boundaries: the simplicity of a monolith now, the option of microservices later.
- Boundaries must be enforced by tests, or it decays into a plain monolith.

---

<!-- docs/adr/0002-repository-strategy.md -->
# 0002. Repository strategy

Status: Accepted
Date: 2026-12-10

## Context
All the code is written by the same 3 developers; modules share contracts and build settings.

## Options considered
- Monorepo
- Polyrepo (one per module/service)

## Decision
Monorepo.

## Justification
a modular monolith is one deployable, and its consumers land in one commit and one CI run. Polyrepo pays off when separete teams realease separately.

## Consequences
- One clone, atomic changes across modules, one CI, shared build settings.
- The CI must build only what changed as the repository grows.

---

<!-- docs/adr/0003-architecture-inside-each-module.md -->
# 0003. Architecture inside each module

Status: Accepted
Date: 2026-12-10

## Context
Orders and Payments hold the business rules; Catalog is mostly CRUD.

## Options considered
- N-tier layers (UI → services → data)
- Clean / Onion
- Hexagonal (ports & adapters)
- Vertical slices (one folder per feature)

## Decision
Hexagonal (ports & adapters).

## Justification
we chose hexagonal architeture because orders and payments have rules worth protecting from infrastructure, so put the domain at the center (Hexagonal) makes de core testable without a database

## Consequences
- The core owns its ports; HTTP, database and queues are replaceable adapters. Testable without infrastructure.
- More interfaces; keep ports for real boundaries, not for everything.

---

<!-- docs/adr/0004-domain-modeling.md -->
# 0004. Domain modeling

Status: Accepted
Date: 2026-12-10

## Context
Orders have states and invariants (cannot ship an unpaid order); payments must never be double-charged; the catalog is lists and edits.

## Options considered
- Transaction scripts
- Anemic entities + services
- DDD tactical where the domain is rich (Orders, Payments), CRUD elsewhere
- DDD tactical everywhere

## Decision
DDD tactical where the domain is rich (Orders, Payments), CRUD elsewhere.

## Justification
we chose ddd where the domain is rich (orders, payments) because invariants like "never ship an upaid order" and "never charge twice" belong inside aggregates, where no code path can skip them...

## Consequences
- Aggregates, value objects and domain events where the rules are; simple CRUD where they are not.
- Two styles in one codebase: the team must know which module uses which.

---

<!-- docs/adr/0005-boundaries-bounded-contexts.md -->
# 0005. Boundaries (bounded contexts)

Status: Accepted
Date: 2026-12-10

## Context
"Product" means different things to the catalog (description, photos), to orders (price at purchase time) and to payments (an amount). The payment provider has its own model.

## Options considered
- One shared model for everything
- Bounded contexts with public contracts, and an anti-corruption layer for the payment provider
- Large shared kernel

## Decision
Bounded contexts with public contracts, and an anti-corruption layer for the payment provider.

## Justification
we chose bounded contexts with public contracts and an ACL because tthat keeps the payment provider's model from leaking into your domain

## Consequences
- Each module owns its model; the provider’s model never leaks in.
- Some data is copied between contexts (the price at purchase time), on purpose.

---

<!-- docs/adr/0006-where-the-data-lives.md -->
# 0006. Where the data lives

Status: Accepted
Date: 2026-12-10

## Context
One PostgreSQL in production; one budget; no dedicated database administrator.

## Options considered
- One database, modules share tables
- One database, one schema per module
- One database per module

## Decision
One database, one schema per module.

## Justification
We chose one database, one schema per module because one server fits the budget and the absence of a DBA, and a schema per module makes ownership explicit and testable. It is also the step that makes "extract payments to its own database" possible later

## Consequences
- Ownership is explicit and enforceable, and it costs one server.
- No foreign keys or joins across schemas: modules integrate through contracts.

---

<!-- docs/adr/0007-reads-and-writes-persistence.md -->
# 0007. Reads and writes (persistence)

Status: Accepted
Date: 2026-12-10

## Context
Product pages are read about 100× more than they are written; orders have rules on every write.

## Options considered
- CRUD with EF Core everywhere
- Light CQRS: EF Core + repositories for writes, projections (EF or Dapper) for reads, same database
- CQRS with a separate read database
- Event sourcing

## Decision
Light CQRS: EF Core + repositories for writes, projections (EF or Dapper) for reads, same database.

## Justification
we chose light cqrs: EF Core + repositories for writes, projections (EF or Dapper) for reads, same database, because reads are about 100x writes, and the screens need flat data: projections serve them fast, while writes still go through aggregates that protect the rules

## Consequences
- Writes protect invariants; reads are fast, flat queries.
- Two code paths per module.

---

<!-- docs/adr/0008-communication-between-modules.md -->
# 0008. Communication between modules

Status: Accepted
Date: 2026-12-10

## Context
Placing an order must reserve stock, start a payment and send an email.

## Options considered
- Modules call each other’s internal classes
- Public contracts + mediator, and domain/integration events in process
- A message broker between modules from day 1
- HTTP calls between modules

## Decision
Public contracts + mediator, and domain/integration events in process.

## Justification
Public contracts + mediator, and domain/integration events in process. Contracts keep modules independent at compile time; in-process events keep reactions (email, stock) decoupled without running a broker

## Consequences
- Modules depend only on contracts; reactions happen through events that can later move to a broker.
- In-process events are lost if the process dies mid-way: add the outbox when it matters.

---

<!-- docs/adr/0009-api-style-and-error-handling.md -->
# 0009. API style and error handling

Status: Accepted
Date: 2026-12-10

## Context
A web store and a mobile app consume the API; errors must be understandable by both.

## Options considered
- REST + ProblemDetails + Result pattern + validation in the pipeline
- REST with exceptions for business errors
- GraphQL
- gRPC for the public API

## Decision
REST + ProblemDetails + Result pattern + validation in the pipeline.

## Justification
REST + ProblemDetails + Result pattern + validation in the pipeline. Two clients (web and mobile) need predictable errors: ProblemDetails is the HTTP standard, and Result keeps expected failures

## Consequences
- Predictable errors, no exceptions for control flow, one place for validation.
- A little more code per endpoint.

---

<!-- docs/adr/0010-cross-cutting-concerns-and-tests.md -->
# 0010. Cross-cutting concerns and tests

Status: Accepted
Date: 2026-12-10

## Context
The portfolio must prove the system works and that its boundaries hold.

## Options considered
- Pipeline behaviors (logging, validation, transactions), OpenTelemetry, test pyramid with Testcontainers and architecture tests
- Unit tests with a mocked DbContext
- Mostly end-to-end tests
- Tests later

## Decision
Pipeline behaviors (logging, validation, transactions), OpenTelemetry, test pyramid with Testcontainers and architecture tests.

## Justification
Pipeline behaviors (logging, validation, transactions), OpenTelemetry, test pyramid with Testcontainers and architecture tests. A portfolio must prove behavior and boundaries: integration tests on a real PostgreSQL (Testcontainers) catch what mocks hide, and architecture tests fail the build when a module reaches into another

## Consequences
- Cross-cutting code in one place; tests that catch real database behavior and broken boundaries.
- Docker is needed to run the integration tests.
