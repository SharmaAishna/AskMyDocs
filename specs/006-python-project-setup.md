# 006 — Python project setup

**Status:** Implemented
**Issue:** #3
**Code:** [pyproject.toml](../pyproject.toml), [uv.lock](../uv.lock),
[src/askmydocs/](../src/askmydocs/), [.githooks/pre-commit](../.githooks/pre-commit)
**Tests:** [tests/unit/test_smoke.py](../tests/unit/test_smoke.py)
**Decisions:** [ADR 0001](../docs/adr/0001-rebuild-in-python.md) (Python rebuild),
[0002](../docs/adr/0002-manage-python-with-uv.md) (uv),
[0003](../docs/adr/0003-src-layout-with-layer-packages.md) (src layout),
[0004](../docs/adr/0004-enforce-layers-with-import-linter.md) (import-linter),
[0005](../docs/adr/0005-strict-type-checking-with-mypy.md) (mypy strict),
[0006](../docs/adr/0006-ruff-for-python-files-only.md) (ruff),
[0007](../docs/adr/0007-python-test-naming.md) (test names),
[0008](../docs/adr/0008-git-hooks-as-plain-scripts.md) (pre-commit hook)

## Goal

Create the Python project that AskMyDocs is rebuilt in, with the checks that
keep it healthy from the first line of code: formatting, linting, strict type
checking, tests and the Clean Architecture rules. No features are ported here;
chunking (002) is the first, in its own issue.

## Behaviour

### Project

- `uv` manages the Python version, the virtual environment and dependencies.
  `pyproject.toml` describes the project; `uv.lock` pins every dependency and is
  committed, so every machine and CI installs the same versions.
- Python 3.13, pinned in `.python-version` and `requires-python = ">=3.13,<3.14"`.
- The package is `askmydocs`, in a `src/` layout, so tests import the installed
  package and not files that happen to sit next to them.
- Development tools (ruff, mypy, pytest, import-linter) are a `dev` dependency
  group, not runtime dependencies.
- The Python project sits at the repository root, next to the .NET solution,
  until the .NET code is removed. The two don't share any files.

### Layout

```
src/askmydocs/
  __init__.py
  py.typed
  domain/__init__.py
  application/__init__.py
  infrastructure/__init__.py
  api/__init__.py
tests/
  unit/  integration/
```

Each layer folder starts empty apart from `__init__.py`. `py.typed` tells mypy
the package ships its own type hints. `tests/integration/` is created with its
first test, since git doesn't track empty folders; answer-quality evaluations
get a top-level `evals/` instead
([ADR 0010](../docs/adr/0010-grow-the-layout-inside-the-layers.md)).

### Checks

Each runs with one command, and each passes on the empty project:

| Check | Command | Fails when |
|---|---|---|
| Format | `uv run ruff format --check` | A file isn't formatted |
| Lint | `uv run ruff check` | A rule from the selected set is broken |
| Types | `uv run mypy` | Any type error; strict mode, over `src` and `tests` |
| Tests | `uv run pytest` | A test fails |
| Architecture | `uv run lint-imports` | A layer imports from a layer outside it |

- ruff selects the default rules plus import sorting, pyupgrade, bugbear,
  simplify and pytest style (`E, F, I, UP, B, SIM, PT`). Line length 88.
  It checks only Python files in `src` and `tests`: ruff can also format code
  blocks in Markdown, but specs and ADRs are prose and shouldn't fail a commit.
- import-linter has one `layers` contract: `api` → `infrastructure` →
  `application` → `domain`. A layer may import the layers below it, never above.
- pytest finds tests in `tests/`, and turns warnings into errors
  (`filterwarnings = ["error"]`), so a deprecation fails the run instead of
  scrolling past.

### Pre-commit hook

- A plain `.githooks/pre-commit` script runs the five checks and refuses the
  commit if any fails. It sits next to `commit-msg`, so there is one place for
  hooks (`core.hooksPath = .githooks`) and no extra tool.
- Each check runs with `uv run --locked`: a `uv.lock` that doesn't match
  `pyproject.toml` fails the commit, instead of being rewritten so the checks
  pass against packages the commit doesn't contain.
- The `pre-commit` framework isn't used: it refuses to install while
  `core.hooksPath` is set, and would add a second way to configure hooks.
- Hooks can be skipped with `--no-verify`; CI (Phase 3) runs the same commands
  and is what enforces them.

### Project rules

`CONTRIBUTING.md` gains a Python section: how to run the checks, where tests live,
and that tests must not need Ollama or the network (faked with
`httpx.MockTransport`). Python tests are functions named as `snake_case`
sentences with the `test_` prefix pytest needs, for example
`test_text_with_no_words_gives_no_chunks`; .NET tests keep PascalCase. The
.NET rules stay until the .NET code is removed. `specs/README.md` describes
running the Python tests alongside `dotnet test`.

## Acceptance criteria

Setup has no behaviour of its own, so each criterion is a check that is first
seen failing, then passing.

- [x] Given a fresh clone, when `uv sync` runs, then Python 3.13 and every
  locked dependency are installed, and `uv run pytest` passes.
- [x] A smoke test imports `askmydocs`; it fails before the package exists and
  passes after.
- [x] Given a module in `domain` that imports from `infrastructure`, then
  `uv run lint-imports` fails; with the import removed, it passes.
- [x] Given a function with a parameter that has no type hint, then
  `uv run mypy` fails (strict mode is on); with the hint added, it passes.
- [x] Given an unformatted file, then `uv run ruff format --check` fails.
- [x] Given a failing check, when committing, then the commit is refused.

## Out of scope

- Porting any feature (002 chunking is next).
- CI on GitHub Actions (Phase 3); the checks are built so CI can call the same
  commands.
- FastAPI, httpx and pypdf: each is added by the first feature that needs it.

## Tasks

- [x] Install `uv` (`brew install uv`); `uv init` with the `src/` layout and
  Python 3.13
- [x] Smoke test, seen failing, then the package
- [x] ruff, with the rule set above
- [x] mypy strict over `src` and `tests`
- [x] import-linter layers contract, seen failing with a bad import
- [x] `.githooks/pre-commit` running the five checks
- [x] `.gitignore` entries for `.venv/`, `.mypy_cache/`, `.ruff_cache/`,
  `.pytest_cache/`
- [x] Python section in `CONTRIBUTING.md`; update `specs/README.md`
- [x] Tick 006 in `ROADMAP.md`
