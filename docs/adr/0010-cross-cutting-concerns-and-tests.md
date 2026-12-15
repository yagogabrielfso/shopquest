# 0010. Cross-cutting concerns and tests

Status: Accepted
Date: 2026-12-10

## Context
Changes to checkout must preserve business rules and module boundaries.

## Options considered
- Pipeline behaviors (logging, validation, transactions), OpenTelemetry, test pyramid with Testcontainers and architecture tests
- Unit tests with a mocked DbContext
- Mostly end-to-end tests
- Tests later

## Decision
Pipeline behaviors (logging, validation, transactions), OpenTelemetry, test pyramid with Testcontainers and architecture tests.

## Justification
Architecture tests catch forbidden dependencies. Unit tests exercise domain rules quickly. PostgreSQL integration tests are planned to cover relational constraints that the in-memory provider cannot enforce.

## Consequences
- Cross-cutting code in one place; tests that catch real database behavior and broken boundaries.
- Docker is needed to run the integration tests.
