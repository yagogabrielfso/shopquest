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
A single database keeps operational costs low. Separate schemas make ownership explicit and reduce the work of moving Payments to its own database later.

## Consequences
- Ownership is explicit and enforceable, and it costs one server.
- No foreign keys or joins across schemas: modules integrate through contracts.
