# 0002. Repository strategy

Status: Accepted
Date: 2026-12-10

## Context
All the code is written by the same 3 developers; modules share contracts and build settings.

## Options considered
- Monorepo
- Polyrepo (one per module/service)

## Decision
Monorepo.

## Justification
A contract change and updates to its consumers can land in one commit and run through one CI pipeline. Separate repositories would add coordination overhead for a single deployment.

## Consequences
- One clone, atomic changes across modules, one CI, shared build settings.
- The CI must build only what changed as the repository grows.
