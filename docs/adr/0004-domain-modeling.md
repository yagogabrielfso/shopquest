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

