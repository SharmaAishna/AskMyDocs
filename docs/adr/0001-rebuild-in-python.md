# 0001 — Rebuild AskMyDocs in Python

**Status:** Accepted
**Date:** 2026-11-02
**Spec:** [ROADMAP.md](../../specs/ROADMAP.md) (Direction)

## Context

The first version of AskMyDocs (document loading, OCR, chunking,
embeddings) is written in .NET. The next phases need retrieval-augmented
answering, answer-quality evaluation, agents, speech, Databricks jobs and
fine-tuning an embedding model. For most of these, the libraries, examples and
model tooling appear in Python first, and some exist only in Python.

## Decision

Rebuild AskMyDocs in Python, one feature at a time. The specs describe
behaviour rather than C#, so each feature is rebuilt from its spec, test first,
with the .NET code as a reference. When the Python version does everything the
.NET version does, the .NET code is removed in one commit; it stays in the git
history.

## Alternatives

- **Stay with .NET:** Microsoft.Extensions.AI and Semantic Kernel cover RAG
  and Azure OpenAI well, but evaluation frameworks, fine-tuning and Databricks
  are Python-first, so later phases would fight the ecosystem.
- **Keep both permanently** (for example .NET API, Python for evaluation and
  training): uses each where it is strongest, but every model interface and
  data format would be maintained twice.
- **Rewrite in one go:** faster to start, but nothing would be tested against
  the specs until the end, and the working .NET version would be abandoned
  midway.

## Consequences

- During the rebuild the repository holds two stacks, each with its own tools
  and checks (for Python, see [0002](0002-manage-python-with-uv.md)).
- Features already built in .NET are built again; the specs and the .NET tests
  limit the risk of the two behaving differently.
- Python gives fewer guarantees than C# by default; strict type checking,
  linting and architecture rules make up for it
  ([0004](0004-enforce-layers-with-import-linter.md),
  [0005](0005-strict-type-checking-with-mypy.md),
  [0006](0006-ruff-for-python-files-only.md)).
- Revisit if the later phases end up not needing the Python-only tools.
