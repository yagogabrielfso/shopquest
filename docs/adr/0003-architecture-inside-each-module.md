# 0003. Architecture inside each module

Status: Accepted
Date: 2026-12-10

## Context
Orders and Payments hold the business rules; Catalog is mostly CRUD.

## Options considered
- N-tier layers (UI â†’ services â†’ data)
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
