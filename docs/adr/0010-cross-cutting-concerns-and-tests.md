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
