# Specs

AskMyDocs is built spec first: every feature gets a written spec before any code.
A spec says **what** the feature must do and how we'll know it works. It doesn't
say how to build it line by line; that's what the code is for.

## Workflow

1. **Write the spec.** Copy [000-template.md](000-template.md) to the next number
   (`004-…`, `005-…`) and fill it in. Status: `Draft`.
2. **Resolve open questions.** Anything under *Open questions* gets decided and
   moved into the spec. When none are left, set the status to `Approved`.
3. **Build it test first.** Work through the *Tasks* list using test-driven
   development (see below). Every acceptance criterion gets a test before the code
   that makes it pass.
4. **Close it.** When every acceptance criterion has a passing test, set the
   status to `Implemented`.

If the code needs to behave differently from the spec, update the spec first,
then the code. The spec and the code should never disagree.

## Test-driven development (required)

TDD is required, not optional. The spec says what to build; the tests are written
from the spec, before the code.

For each acceptance criterion:

1. **Red.** Write a test that checks the criterion. Run it and watch it fail,
   for the reason you expect. A test you haven't seen fail proves nothing.
2. **Green.** Write the least code that makes the test pass.
3. **Refactor.** Tidy the code and the test while every test stays green.

Then tick the criterion in the spec and move to the next one.

Rules:

- No production code without a failing test that needs it. That includes bug
  fixes: first write a test that shows the bug, then fix it.
- Tests run with `dotnet test` for .NET and `uv run pytest` for Python, and
  must not need Ollama or the network. Use fakes for `IEmbeddingService` and
  `IOcrService`, or a fake `HttpMessageHandler` for the Ollama clients; in
  Python, `httpx.MockTransport` or a fake matching the `Protocol`.
- A request in `AskMyDocs.Api.http` is a useful manual check against real
  Ollama, but it doesn't replace a test.
- Specs 001–003 were built before this rule. Their tests are written after the
  fact, to pin down what the code does now. If a test shows the code is wrong,
  fix it the TDD way: the failing test comes first.

## Spec-driven, not BDD

This project uses spec-driven development, not Behaviour-Driven Development
(BDD). That's a deliberate choice: the aim is to practise writing technical specs
and building from them.

- Specs are Markdown files for developers. They can be technical: name types,
  endpoints, models and settings.
- Some acceptance criteria are worded "Given …, when …, then …" because it's a
  clear way to state a check. They aren't Gherkin, and nothing runs them as-is.
  They're confirmed by ordinary xUnit tests, written first (see above).
- There are no `.feature` files, step definitions or BDD tools (such as Reqnroll
  or SpecFlow).

BDD can be added later if it's needed, for example if non-technical people need
to read or write the acceptance criteria. The criteria are already written so
they could become Gherkin scenarios. Until that's decided, don't add BDD tooling.

## Status values

| Status | Meaning |
|---|---|
| `Draft` | Being written; open questions remain |
| `Approved` | Agreed; ready to build |
| `Built` | Code written before TDD was required; its criteria still need tests |
| `Implemented` | Every acceptance criterion has a passing test |

## Specs

What's planned next, and in what order, is in [ROADMAP.md](ROADMAP.md).

| # | Feature | Status |
|---|---|---|
| [001](001-document-loading.md) | Document loading and OCR | Built |
| [002](002-chunking.md) | Text chunking | Implemented (.NET and Python) |
| [003](003-embeddings.md) | Embeddings | Implemented (Python); built (.NET) |
| [004](004-ask-endpoint.md) | Ask a question (`/ask`) | Draft |
| [005](005-clean-architecture.md) | Clean Architecture | Draft |
| [006](006-python-project-setup.md) | Python project setup | Implemented |
