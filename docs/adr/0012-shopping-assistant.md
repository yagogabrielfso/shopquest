# 0012. Shopping assistant

Status: Proposed
Date: 2026-12-20

## Context
A customer should be able to write "2 mugs and 1 keyboard" and buy it. Interpreting free text suits a language model. Prices, limits and payments do not: a wrong answer there charges someone. The purchase also waits for a person, so the process may restart in between.

## Options considered
- LangGraph in a small Python service that calls the public API
- A .NET agent framework inside the monolith
- One prompt with tools, where the model decides when to buy
- No model: fixed text rules

## Decision
A Python service in `agent/`, built with LangGraph. The model only turns the sentence into product names and quantities. Plain code checks them against the catalog, computes the total and buys. The graph stops for approval before any purchase.

## Justification
LangGraph saves the state after every step, so approval can arrive in another process and a crash continues where it stopped. It has no .NET version. Calling the public API keeps the module boundaries of ADR 0005 and leaves the monolith unchanged. Giving the purchase to the model was rejected because approval would depend on it following instructions. Text rules stay as the baseline: they pass 4 of the 10 evaluation cases.

## Consequences
- The repository gains a second language, with its own CI job.
- Payment is retried with one saved idempotency key. `POST /orders` is not idempotent, so it is never retried automatically. A crash after the API creates the order and before the checkpoint can still leave an unpaid duplicate when the thread continues.
- The approved price is the one read when the request was made. The API charges the current price.
- State is a local SQLite file, for one user on one machine. Running several instances needs the PostgreSQL checkpointer.
