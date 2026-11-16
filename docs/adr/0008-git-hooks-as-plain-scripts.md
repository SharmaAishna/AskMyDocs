# 0008 — Run pre-commit checks from a plain script in `.githooks`

**Status:** Accepted
**Date:** 2026-11-16
**Spec:** [006 — Python project setup](../../specs/006-python-project-setup.md)

## Context

The Python checks (format, lint, types, tests, architecture) should run before
every commit, so problems are caught before they reach the history. The repo
already enforces the commit message format with `.githooks/commit-msg`, enabled
by `git config core.hooksPath .githooks`. The common `pre-commit` framework
refuses to install while `core.hooksPath` is set.

## Decision

Add a plain `.githooks/pre-commit` script that runs the five checks through
`uv run` and refuses the commit if any fails. All hooks stay in one folder,
turned on by one setting.

## Alternatives

- **The `pre-commit` framework:** widely known, with ready-made hooks, but it
  means unsetting `core.hooksPath`, moving `commit-msg` into its configuration,
  and adding another tool. That is two ways of configuring hooks for a project
  that needs five commands.

## Consequences

- No extra tool; the script is short and reads like the commands in
  `CONTRIBUTING.md`.
- No ready-made hooks from the framework's ecosystem; if the project needs many
  of them, this decision is revisited.
- Hooks can be skipped with `git commit --no-verify`. CI (Phase 3) runs the same
  commands and is what enforces them; the hook catches mistakes early.
