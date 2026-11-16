# 0007 — Name Python tests as snake_case sentences

**Status:** Accepted
**Date:** 2026-11-16
**Spec:** [006 — Python project setup](../../specs/006-python-project-setup.md)

## Context

The .NET tests are named as PascalCase sentences without underscores, for
example `TextWithNoWordsGivesNoChunks`, so a failing test reads as the broken
rule. pytest only collects functions whose names start with `test_`, and
Python's style guide (PEP 8) names functions in `snake_case`.

## Decision

Python tests are plain functions named as `snake_case` sentences after the
`test_` prefix, for example `test_text_with_no_words_gives_no_chunks`. The .NET
tests keep PascalCase until they are removed.

## Alternatives

- **PascalCase after `test_`** (`test_TextWithNoWordsGivesNoChunks`): keeps the
  .NET look, but breaks PEP 8 and ruff's naming rules.
- **Test classes** (`class TestTextChunker` with methods): closer to xUnit test
  classes, but pytest doesn't need them; plain functions with fixtures are the
  common style. Classes can still group tests where that helps.

## Consequences

- The names follow the language's convention, so they read naturally to Python
  developers, and a failure still reads as a sentence.
- Two naming styles exist side by side until the .NET code is removed.
