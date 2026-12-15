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
An order controls its own state transitions. Payment retries also require coordination with storage and the provider. Simple catalog operations can use CRUD without that extra modeling.

## Consequences
- Aggregates, value objects and domain events where the rules are; simple CRUD where they are not.
- Two styles in one codebase: the team must know which module uses which.
