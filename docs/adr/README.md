# Architecture decision records

Each significant decision is recorded here, one per file, so the reasons stay
with the code after the discussion is forgotten. Specs say what a feature does;
ADRs say why the project is built the way it is.

## Writing one

Copy [0000-template.md](0000-template.md) to the next number and fill it in.
A decision that is replaced isn't edited or deleted: its status becomes
`Superseded by NNNN` and a new ADR records the new decision.

## Status values

| Status | Meaning |
|---|---|
| `Proposed` | Under discussion |
| `Accepted` | Decided; the code follows it |
| `Superseded by NNNN` | Replaced by a later decision |

## Decisions

| # | Decision | Status |
|---|---|---|
| [0001](0001-rebuild-in-python.md) | Rebuild AskMyDocs in Python | Accepted |
| [0002](0002-manage-python-with-uv.md) | Manage the Python project with uv | Accepted |
| [0003](0003-src-layout-with-layer-packages.md) | Use a src layout with one package per layer | Accepted |
| [0004](0004-enforce-layers-with-import-linter.md) | Enforce the layers with import-linter | Accepted |
| [0005](0005-strict-type-checking-with-mypy.md) | Check types with mypy in strict mode | Accepted |
| [0006](0006-ruff-for-python-files-only.md) | Format and lint with ruff, on Python files only | Accepted |
| [0007](0007-python-test-naming.md) | Name Python tests as snake_case sentences | Accepted |
| [0008](0008-git-hooks-as-plain-scripts.md) | Run pre-commit checks from a plain script in `.githooks` | Accepted |
| [0009](0009-pydantic-at-the-edges.md) | Validate data with Pydantic at the edges, use dataclasses inside | Accepted |
| [0010](0010-grow-the-layout-inside-the-layers.md) | Grow the layout by capability, inside the Clean Architecture layers | Accepted |
