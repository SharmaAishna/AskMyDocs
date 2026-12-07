# Contributing

How AskMyDocs is developed. It is a small project built the way a team would
build it: specs first, tests first, and small changes that each explain
themselves.

- `AskMyDocs.Core`: loading, OCR, chunking and embeddings
- `AskMyDocs.Api`: ASP.NET minimal API that wires them together

It is being rebuilt in Python, feature by feature from the specs
([ADR 0001](docs/adr/0001-rebuild-in-python.md)). The Python code is in
`src/askmydocs/`; see [Python](#python) below. The .NET code is removed once
Python does everything it does.

## Clean Architecture

Dependencies only point inward: Api → Infrastructure → Application → Domain.
The full layout is in [specs/005-clean-architecture.md](specs/005-clean-architecture.md).

- Domain has no dependencies: no other project, no NuGet package.
- Application holds use cases and the interfaces they need; it references only
  Domain.
- Anything that talks to the outside world (Ollama, PdfPig, files, databases)
  lives in Infrastructure, behind an Application interface.
- Api only wires things together and maps HTTP to Application.
- Architecture tests in `AskMyDocs.Tests/Architecture` enforce these rules.
  Don't weaken a test to make a change fit; change the design instead.

## Spec-first development

Every feature starts as a spec. See [specs/README.md](specs/README.md).

- Before writing code for a new feature, write or update its spec in `specs/`
  from [specs/000-template.md](specs/000-template.md). Coding starts when the
  spec is `Approved` and has no open questions left.
- A change to how existing code behaves updates its spec in the same change.
- When a feature's criteria all have passing tests, its status becomes
  `Implemented` and the table in `specs/README.md` is updated.

## Test-driven development

Tests are written first. See "Test-driven development" in
[specs/README.md](specs/README.md).

- Red, green, refactor: for each acceptance criterion, write the test first, run
  it and see it fail for the expected reason, then write the least code that
  passes it.
- No production code without a failing test that needs it. Bug fixes start
  with a test that shows the bug.
- Tests run with `dotnet test` without Ollama or the network: they use fakes for
  `IEmbeddingService` and `IOcrService`, or a fake `HttpMessageHandler`.
- This is spec-driven development, not BDD: criteria are confirmed with ordinary
  xUnit tests, without `.feature` files or BDD tools; see "Spec-driven, not BDD"
  in [specs/README.md](specs/README.md).

## Issues first

Every piece of work starts with a GitHub issue, before the spec or any code.

1. **Issue:** the title says what will be done; the body gives the goal, a link
   to the spec (or "spec to write"), and the roadmap phase. Labels: `feature`,
   `bug`, `refactor`, `docs` or `chore`.
2. **Branch:** one branch per issue, named `<number>-<short-name>`, for example
   `12-clean-architecture`. No work happens on `main` directly.
3. **Spec:** the spec's header links back to the issue (`**Issue:** #12`).
4. **Commits:** each commit message ends with `Refs #12`, which links it to the
   issue on GitHub.
5. **Pull request:** the description starts with `Closes #12`, so merging the
   PR closes the issue automatically.
6. **Roadmap:** the item in [specs/ROADMAP.md](specs/ROADMAP.md) is ticked in the
   same PR.

## Commits

- One logical change per commit (setup, one feature with its spec and tests,
  one refactor), and each commit builds.
- Subject: imperative, 72 characters or fewer. Then a blank line, then a body
  saying what changed, why, and how it was checked.
- [.githooks/commit-msg](.githooks/commit-msg) enforces the format. Turn it on
  once after cloning: `git config core.hooksPath .githooks`

## Running

Requires Ollama on `http://localhost:11434` with `nomic-embed-text` and
`granite3.2-vision` pulled.

```
dotnet run --project AskMyDocs.Api
dotnet test
```

Tests live in `AskMyDocs.Tests` (xUnit), in folders matching `AskMyDocs.Core`.
Test names are PascalCase sentences without underscores, for example
`TextWithNoWordsGivesNoChunks`.

## Python

Set up in [specs/006-python-project-setup.md](specs/006-python-project-setup.md);
the reasons for each choice are in [docs/adr/](docs/adr/README.md).

- `uv` manages Python 3.13, the virtual environment and dependencies. Run
  `uv sync` once after cloning; run every tool through `uv run`.
- Code lives in `src/askmydocs/`, one package per layer: `domain`,
  `application`, `infrastructure`, `api`. The same Clean Architecture rules
  apply; an import-linter contract in `pyproject.toml` enforces them.
- Tests live in `tests/unit/` and `tests/integration/`; answer-quality
  evaluations will live in `evals/` (see the Layout in `specs/ROADMAP.md`).
  They are plain functions named as `snake_case` sentences after the `test_`
  prefix, for example `test_text_with_no_words_gives_no_chunks`.
- Tests don't need Ollama or the network: HTTP is faked with
  `httpx.MockTransport`, or a fake matching the `Protocol` the code needs is
  passed in.
- Every function has type hints; mypy runs in strict mode.

The five checks, which [.githooks/pre-commit](.githooks/pre-commit) runs before
every commit:

```
uv run ruff format --check
uv run ruff check
uv run mypy
uv run pytest
uv run lint-imports
```
