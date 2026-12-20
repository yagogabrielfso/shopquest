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
- [0011. Git workflow and quality gates](0011-git-workflow-and-quality-gates.md) - Branch per ticket, squash merge, automated quality gates on every PR
- [0012. Shopping assistant](0012-shopping-assistant.md) - Separate Python service built with LangGraph, calling the public API
- [0013. Product copy agents and read-only MCP server](0013-product-copy-agents-and-mcp.md) - Writer and reviewer agents with code checks between them; MCP tools that read and never buy
