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
REST + ProblemDetails + Result pattern + validation in the pipeline. Two clients (web and mobile) need predictable errors: ProblemDetails is the HTTP standard, and Result keeps expected failures

## Consequences
- Predictable errors, no exceptions for control flow, one place for validation.
- A little more code per endpoint.

