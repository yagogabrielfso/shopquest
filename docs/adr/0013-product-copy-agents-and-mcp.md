# 0013. Product copy agents and read-only MCP server

Status: Proposed
Date: 2026-12-20

## Context
Products need a title and a description. A model writes them quickly, but it can invent a size, change a price or follow an instruction hidden in the seller's notes. Other assistants should also be able to read the shop without a custom integration.

## Options considered
- One model that writes and checks its own text
- A writer and a separate reviewer, with code checks between them
- A person writes or reviews everything
- For integration: an MCP server, or one client per assistant

## Decision
A second LangGraph flow in `agent/studio`. The writer drafts, code checks the facts, and a separate reviewer gives a score. Below 7, the draft goes back with the reasons. After 3 drafts or 20,000 tokens the flow gives up. A person approves what is left. `assistant.mcp_server` exposes `list_products` and `quote`, and nothing that buys.

## Justification
The reviewer does not see the writer's instructions, so it judges the text as a customer would. Code runs first because it is free and cannot be persuaded: prices, numbers and forbidden offers are checked even if both models were fooled. Both agents have a version made of rules, so tests and CI need no key. Buying stays out of MCP because approval belongs to the graph.

## Consequences
- The rules pass 6 of the 8 reviewer cases. The two they miss are invented facts with no number, which need a model. No model has been measured yet.
- The token limit is checked between steps, so the last call can go over it.
- Each node produces an OpenTelemetry span with time, drafts, tokens and score. Texts are not recorded. Spans go to the terminal until a collector exists.
- The Catalog has no description field, so approved copy stays in the graph state for now.
