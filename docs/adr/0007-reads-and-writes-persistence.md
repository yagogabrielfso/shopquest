# 0007. Reads and writes (persistence)

Status: Accepted
Date: 2026-12-10

## Context
Product pages are read about 100× more than they are written; orders have rules on every write.

## Options considered
- CRUD with EF Core everywhere
- Light CQRS: EF Core + repositories for writes, projections (EF or Dapper) for reads, same database
- CQRS with a separate read database
- Event sourcing

## Decision
Light CQRS: EF Core + repositories for writes, projections (EF or Dapper) for reads, same database.

## Justification
Under the assumed read-heavy workload, projections can select just the fields a screen needs. Writes still pass through the aggregate to enforce its invariants.

## Consequences
- Writes protect invariants; reads are fast, flat queries.
- Two code paths per module.
