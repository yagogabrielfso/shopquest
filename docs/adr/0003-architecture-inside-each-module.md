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
Orders and Payments own their business rules. Ports let tests exercise those rules without an HTTP server, database or payment provider.

## Consequences
- The core owns its ports; HTTP, database and queues are replaceable adapters. Testable without infrastructure.
- More interfaces; keep ports for real boundaries, not for everything.
