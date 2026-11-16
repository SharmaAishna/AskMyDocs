# 0005 — Check types with mypy in strict mode

**Status:** Accepted
**Date:** 2026-11-16
**Spec:** [006 — Python project setup](../../specs/006-python-project-setup.md)

## Context

Python ignores type hints at runtime: a function declared to take a `str`
accepts an `int` and fails later, wherever the value is used. In the .NET
version the compiler stops such code from being built. AskMyDocs passes data
between layers and to and from models, where a wrong type would show up far
from its cause.

## Decision

Run mypy in strict mode over `src` and `tests`. Every function declares its
parameter and return types, and values without a known type (`Any`) are not
accepted silently.

## Alternatives

- **mypy with default settings:** easier to start, but functions without hints
  are skipped, so most mistakes would still get through.
- **pyright:** faster, and what VS Code uses for its hints; mypy is the
  reference type checker with the widest support in libraries. Either would
  do; changing later costs little.
- **No type checker:** relies on tests to find every type mistake.

## Consequences

- Type mistakes fail before the code runs, as they would in C#.
- Some libraries ship without type hints; they need stub packages or a
  narrow, commented `ignore` for that library.
- Tests have to be typed too; that is accepted, as tests are code that is read
  and changed like the rest.
