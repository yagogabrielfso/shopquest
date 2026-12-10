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
we chose light cqrs: EF Core + repositories for writes, projections (EF or Dapper) for reads, same database, because reads are about 100x writes, and the screens need flat data: projections serve them fast, while writes still go through aggregates that protect the rules

## Consequences
- Writes protect invariants; reads are fast, flat queries.
- Two code paths per module.

