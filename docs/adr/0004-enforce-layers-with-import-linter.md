# 0004 — Enforce the layers with import-linter

**Status:** Accepted
**Date:** 2026-11-16
**Spec:** [006 — Python project setup](../../specs/006-python-project-setup.md)

## Context

With one package per layer inside a single package
([0003](0003-src-layout-with-layer-packages.md)), any module can import any
other: `domain` could import `infrastructure` and nothing would complain.
In .NET, project references prevent most of this and architecture tests check
the rest.

## Decision

An import-linter `layers` contract in `pyproject.toml` lists the layers from
the outside in: `api`, `infrastructure`, `application`, `domain`. A layer may
import the layers below it, never the ones above. `uv run lint-imports` checks
it, in the pre-commit hook and later in CI.

## Alternatives

- **Architecture tests written with pytest**, reading imports by hand: the
  closest to the .NET reflection tests, but code to write and maintain for
  what import-linter does in a few lines of configuration.
- **Code review only:** catches it sometimes; a wrong-way import is easy to
  miss in a diff.

## Consequences

- A wrong-way import fails with the module and line that caused it.
- import-linter reads `import` statements without running the code. An import
  built at runtime (for example with `importlib`) would not be seen; such
  imports aren't used.
- The contract only knows layers. Finer rules (for example, only
  `infrastructure` may import `httpx`) would need more contracts, added when a
  feature needs them.
