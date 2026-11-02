# AskMyDocs

A local "ask your documents" (RAG) API in .NET 10. It uses Ollama for OCR,
embeddings and, later, answering.

- `AskMyDocs.Core`: loading, OCR, chunking and embeddings
- `AskMyDocs.Api`: ASP.NET minimal API that wires them together

## Clean Architecture (required)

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

This project is built spec first. See [specs/README.md](specs/README.md).

- Before writing code for a new feature, write or update its spec in `specs/`
  from [specs/000-template.md](specs/000-template.md). Don't start coding until
  the spec is `Approved` and has no open questions left.
- When changing how existing code behaves, update its spec in the same change.
- When a feature's criteria all have passing tests, set its status to
  `Implemented` and update the table in `specs/README.md`.

## Test-driven development (required)

TDD is required, not optional. See "Test-driven development" in
[specs/README.md](specs/README.md).

- Red, green, refactor: for each acceptance criterion, write the test first, run
  it and see it fail for the expected reason, then write the least code that
  passes it.
- Never write production code without a failing test that needs it. Bug fixes
  start with a test that shows the bug.
- Tests must run with `dotnet test` without Ollama or the network. Use fakes for
  `IEmbeddingService` and `IOcrService`, or a fake `HttpMessageHandler`.
- This is spec-driven development, not BDD. Confirm criteria with ordinary xUnit
  tests. Don't add `.feature` files, Reqnroll or SpecFlow unless asked; see
  "Spec-driven, not BDD" in [specs/README.md](specs/README.md).

## Issues first

Every piece of work starts with a GitHub issue, before the spec or any code.

1. **Issue:** create it with `gh issue create`. Title says what will be done;
   the body gives the goal, a link to the spec (or "spec to write"), and the
   roadmap phase. Labels: `feature`, `bug`, `refactor`, `docs` or `chore`.
2. **Branch:** one branch per issue, named `<number>-<short-name>`, for example
   `12-clean-architecture`. Never work on `main` directly.
3. **Spec:** the spec's header links back to the issue (`**Issue:** #12`).
4. **Commits:** each commit message ends with `Refs #12`, which links it to the
   issue on GitHub.
5. **Pull request:** open it with `gh pr create`. The description starts with
   `Closes #12`, so merging the PR closes the issue automatically.
6. **Roadmap:** tick the item in [specs/ROADMAP.md](specs/ROADMAP.md) in the same
   PR.

## Commits

- One logical change per commit (setup, one feature with its spec and tests,
  one refactor), and each commit builds.
- Subject: imperative, 72 characters or fewer. Then a blank line, then a body
  saying what changed, why, and how it was checked.
- [.githooks/commit-msg](.githooks/commit-msg) enforces the format. Turn it on
  once after cloning: `git config core.hooksPath .githooks`
- Never commit, push or rewrite history unless asked. Git commands that change
  history always ask first ([.claude/settings.json](.claude/settings.json)).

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
