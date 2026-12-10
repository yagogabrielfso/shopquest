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
We chose Modular monolith because it's a system with 3 devs, and with requirements changing every week, the cost that matters is the cost of change... A modular monolith keeps one database and one deploy so, it's cheap, while de boundaries keep strong we can extract the application to a Microservice if any number justifies it

## Consequences
- One deployable with strong module boundaries: the simplicity of a monolith now, the option of microservices later.
- Boundaries must be enforced by tests, or it decays into a plain monolith.

