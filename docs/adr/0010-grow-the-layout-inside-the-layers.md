# 0010 — Grow the layout by capability, inside the Clean Architecture layers

**Status:** Accepted
**Date:** 2026-12-07
**Spec:** [ROADMAP.md](../../specs/ROADMAP.md) (Layout)

## Context

Production AI applications tend to share a recognisable layout: model
providers behind one boundary, versioned prompts, retrieval and ingestion,
evaluation datasets and scorers, observability, persistence, agents and tools,
deployment and CI. Published blueprints usually group these by capability
(`providers/`, `rag/`, `prompts/`, `agents/`) and advise adding each only when
the product needs it.

AskMyDocs is organised by Clean Architecture layers
([0003](0003-src-layout-with-layer-packages.md)), enforced by an import-linter
contract ([0004](0004-enforce-layers-with-import-linter.md)). Most of these
capabilities arrive in later phases of the roadmap.

## Decision

- Name folders by capability **inside** the layers: for example
  `application/rag/`, `application/prompts/`, `infrastructure/providers/`,
  `infrastructure/persistence/`.
- Add each folder in the spec that first needs it; never create empty
  placeholders. The roadmap's Layout section lists every planned folder and the
  spec that adds it.
- Keep answer-quality evaluation in a top-level `evals/` (datasets, scorers,
  runners), separate from `tests/`: evaluations call real models, take longer
  and produce scores, while tests are fast, offline and pass or fail.
- Leave out what the product deliberately doesn't do: authentication (no user
  accounts), background job queues, and a web UI.

## Alternatives

- **Adopt a capability layout at the top** (`src/askmydocs/rag/`,
  `providers/`, …): familiar to Python GenAI teams, but nothing would stop
  `rag/` importing `api/`; the enforced dependency direction would be lost.
- **Create the full structure now:** shows the target at a glance, but empty
  folders (git doesn't track them anyway) claim capabilities that don't exist.
- **Keep evaluations under `tests/`:** one folder fewer, but slow, model-calling
  runs would mix with the fast checks that run before every commit.

## Consequences

- One capability can span layers: retrieval has its rules in `domain`, its use
  case in `application/rag/` and its storage in `infrastructure/persistence/`.
- The layout always matches what the product does; the roadmap shows where it
  is going.
- If the project grows into many independent features, splitting by feature
  first, with layers inside each, would scale better; that would be a new
  decision.
