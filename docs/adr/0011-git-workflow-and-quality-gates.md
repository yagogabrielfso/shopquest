# 0011. Git workflow and quality gates

Status: Accepted
Date: 2026-12-10

## Context
Without gates, main accepts code that does not build, is badly formatted, breaks a test, crosses a module boundary (ADR 0005) or brings a vulnerable package.

## Options considered
- Short-lived branch per ticket, draft PR, squash merge, automated quality gates on every PR
- Commits straight to main
- GitFlow with a long-lived develop branch
- Manual review only, no automated gates

## Decision
Short-lived branch per ticket, draft PR, squash merge, linear history. Every PR must pass: format verify, build with warnings as errors and recommended analyzers, unit/architecture/integration tests, CodeQL and dependency review. Dependabot updates NuGet packages and actions weekly.

## Justification
Gates are a definition of done that does not depend on memory. Squash merge keeps main as one commit per ticket, each revertable with one git revert. The architecture test turns ADR 0005 into a failing test instead of a review comment. GitFlow was rejected because long-lived branches integrate late.

## Consequences
- Opening a PR takes longer; main is always green.
- Warnings fail the build: template code had to be adjusted (CA1852, CA1310).
- The architecture test reads assembly metadata (PEReader) instead of loading the DLLs, so it also runs where Windows Smart App Control blocks unsigned assemblies.
- CodeQL and dependency review need a public repo or GitHub Advanced Security.
