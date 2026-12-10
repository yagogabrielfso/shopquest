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

