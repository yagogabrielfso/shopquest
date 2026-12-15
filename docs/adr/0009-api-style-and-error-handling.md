# 0009. API style and error handling

Status: Accepted
Date: 2026-12-10

## Context
A web store and a mobile app consume the API; errors must be understandable by both.

## Options considered
- REST + ProblemDetails + Result pattern + validation in the pipeline
- REST with exceptions for business errors
- GraphQL
- gRPC for the public API

## Decision
REST + ProblemDetails + Result pattern + validation in the pipeline.

## Justification
Web and mobile clients need consistent error responses. Handlers return expected failures as values and the HTTP adapter maps them to Problem Details.

## Consequences
- Predictable errors, no exceptions for control flow, one place for validation.
- A little more code per endpoint.
