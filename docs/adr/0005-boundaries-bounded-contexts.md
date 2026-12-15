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
Each module publishes a narrow contract. The payment adapter translates provider responses so a change in provider terminology stays local to the adapter.

## Consequences
- Each module owns its model; the provider’s model never leaks in.
- Some data is copied between contexts (the price at purchase time), on purpose.
