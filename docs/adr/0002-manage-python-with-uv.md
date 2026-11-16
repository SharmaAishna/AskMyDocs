# 0002 — Manage the Python project with uv

**Status:** Accepted
**Date:** 2026-11-16
**Spec:** [006 — Python project setup](../../specs/006-python-project-setup.md)

## Context

AskMyDocs is being rebuilt in Python. Every machine, and later CI, needs the
same Python version and the same dependency versions, or tests that pass in one
place fail in another. Python traditionally splits this across several tools:
one for the interpreter, one for the virtual environment, one for installing
packages and one for locking versions.

## Decision

Use `uv` for all of it: it installs Python 3.13 (pinned in `.python-version`),
creates the virtual environment, manages dependencies in `pyproject.toml`, and
pins exact versions in `uv.lock`, which is committed. Every command runs
through `uv run`. On developer machines it is installed with Homebrew.

## Alternatives

- **pip with venv and a requirements file:** built in, but no proper lock file
  and no Python version management; several tools to keep in step.
- **Poetry:** mature, with a lock file, but slower and doesn't install Python
  itself.
- **pyenv plus pip-tools:** works, but two more tools to learn and configure.

## Consequences

- One tool and one command (`uv sync`) set up a working environment.
- `uv` is younger than pip and Poetry; if it stopped being maintained,
  `pyproject.toml` is standard and would move to another tool with little
  change, though the lock file would be regenerated.
- Contributors must install `uv`; plain `pip install` still works from
  `pyproject.toml` but without the locked versions.
