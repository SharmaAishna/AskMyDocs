# 0006 — Format and lint with ruff, on Python files only

**Status:** Accepted
**Date:** 2026-11-16
**Spec:** [006 — Python project setup](../../specs/006-python-project-setup.md)

## Context

The Python code needs one formatting style and a linter that catches likely
bugs, like `dotnet format` and the .NET analyzers do for the C# code. Recent
ruff versions also format code blocks inside Markdown files, so by default
ruff would check the specs, ADRs and `CONTRIBUTING.md` as well.

## Decision

Use ruff as both formatter and linter, with the default rules plus import
sorting, pyupgrade, bugbear, simplify and pytest style
(`E, F, I, UP, B, SIM, PT`), and a line length of 88. Limit it to Python files
in `src` and `tests`.

## Alternatives

- **black, isort and flake8:** the older set of three tools doing the same
  jobs; slower, with three configurations instead of one.
- **Let ruff format Markdown too:** examples in specs would stay tidy, but a
  spec edit could then fail the pre-commit hook over an example's layout,
  and specs are prose, not code.

## Consequences

- One tool and one configuration section for style and lint.
- Python examples in specs and ADRs aren't checked; they are short and
  reviewed by eye.
- New rule groups are added when they catch real problems, not all at once.
