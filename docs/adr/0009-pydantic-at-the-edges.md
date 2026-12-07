# 0009 — Validate data with Pydantic at the edges, use dataclasses inside

**Status:** Accepted
**Date:** 2026-12-07
**Spec:** [003 — Embeddings](../../specs/003-embeddings.md)

## Context

Python's type hints aren't checked at runtime: mypy checks our own code before
it runs, but data from outside (Ollama's replies, HTTP requests, settings)
arrives as untyped JSON or text. Reading Ollama's embedding reply was the first
place this mattered: `response.json()` returns an untyped value, and a reply in
an unexpected shape would fail later, far from its cause.

## Decision

Data that enters the app from outside is parsed into a Pydantic model, which
validates it on the way in: Ollama replies now, API requests and settings from
[004](../../specs/004-ask-endpoint.md). Code inside the app uses frozen
dataclasses from the standard library. `domain` never imports Pydantic, like
the .NET Domain project has no NuGet packages.

## Alternatives

- **Pydantic everywhere:** one way of declaring data, but every domain type
  would pay for runtime validation it doesn't need, and `domain` would depend
  on an outside package.
- **Check outside data by hand** (`isinstance` checks on `response.json()`):
  no package, but more code and error messages to write for every format.
- **Trust it with `typing.cast`:** satisfies mypy but checks nothing at runtime;
  a bad reply would surface as a confusing error somewhere else.

## Consequences

- A malformed reply fails where it arrives, with an error naming the field.
- Pydantic is a runtime dependency; FastAPI (004) is built on it, so it would
  be needed anyway.
- Two ways of declaring data exist; the rule above says which to use where.
  Pydantic models that only describe an outside format stay private to the
  module that reads it (for example `_EmbedResponse`).
