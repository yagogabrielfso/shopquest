# 0001. Deployment style

Status: Accepted
Date: 2026-12-10

## Context
A team of 3 .NET developers, one product, requirements still changing every week, a few thousand daily users.

## Options considered
- Monolith
- Modular monolith
- Microservices
- Serverless functions

## Decision
Modular monolith.

## Justification
A team of three can change module contracts and deploy the API together. A separate service becomes worthwhile if a module needs independent scaling or releases.

## Consequences
- One deployable with strong module boundaries: the simplicity of a monolith now, the option of microservices later.
- Boundaries must be enforced by tests, or it decays into a plain monolith.
