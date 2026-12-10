# 0008. Communication between modules

Status: Accepted
Date: 2026-12-10

## Context
Placing an order must reserve stock, start a payment and send an email.

## Options considered
- Modules call each otherâ€™s internal classes
- Public contracts + mediator, and domain/integration events in process
- A message broker between modules from day 1
- HTTP calls between modules

## Decision
Public contracts + mediator, and domain/integration events in process.

## Justification
Public contracts + mediator, and domain/integration events in process. Contracts keep modules independent at compile time; in-process events keep reactions (email, stock) decoupled without running a broker

## Consequences
- Modules depend only on contracts; reactions happen through events that can later move to a broker.
- In-process events are lost if the process dies mid-way: add the outbox when it matters.
