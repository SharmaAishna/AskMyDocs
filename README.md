# AskMyDocs

Ask questions about long documents and get answers with their sources, running
locally.

[![roadmap](https://img.shields.io/badge/roadmap-Phase_1_in_progress-orange)](specs/ROADMAP.md)
[![specs](https://img.shields.io/badge/specs-2_implemented_·_2_built_·_2_draft-blue)](specs/README.md#specs)
[![python rebuild](https://img.shields.io/badge/python_rebuild-setup_✓_chunking_✓_embeddings_in_progress-yellowgreen)](#status)
[![.NET v1](https://img.shields.io/badge/.NET_v1-loading_·_OCR_·_chunking_·_embeddings-512BD4)](#status)

[![Python](https://img.shields.io/badge/Python-3.13-3776AB?logo=python&logoColor=white)](.python-version)
[![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)](Directory.Build.props)
[![uv](https://img.shields.io/badge/packages-uv-DE5FE9)](docs/adr/0002-manage-python-with-uv.md)
[![ruff](https://img.shields.io/badge/lint-ruff-D7FF64)](docs/adr/0006-ruff-for-python-files-only.md)
[![mypy](https://img.shields.io/badge/types-mypy_strict-2A6DB2)](docs/adr/0005-strict-type-checking-with-mypy.md)
[![pytest](https://img.shields.io/badge/tests-pytest-0A9EDC?logo=pytest&logoColor=white)](tests/)
[![Ollama](https://img.shields.io/badge/models-Ollama_(local)-000000?logo=ollama&logoColor=white)](https://ollama.com)

[![spec-first](https://img.shields.io/badge/process-spec--first-555)](specs/README.md)
[![TDD](https://img.shields.io/badge/tests-written_first_(TDD)-555)](specs/README.md#test-driven-development-required)
[![Clean Architecture](https://img.shields.io/badge/architecture-Clean_(import--linter)-555)](docs/adr/0004-enforce-layers-with-import-linter.md)
[![ADRs](https://img.shields.io/badge/decision_records-8-555)](docs/adr/README.md)

[![open issues](https://img.shields.io/github/issues/SharmaAishna/AskMyDocs)](https://github.com/SharmaAishna/AskMyDocs/issues)
[![open PRs](https://img.shields.io/github/issues-pr/SharmaAishna/AskMyDocs)](https://github.com/SharmaAishna/AskMyDocs/pulls)
[![last commit](https://img.shields.io/github/last-commit/SharmaAishna/AskMyDocs)](https://github.com/SharmaAishna/AskMyDocs/commits/main)

## The problem

Financial documents such as the Dutch VTLB report on debt arrangements are long,
dense and full of exceptions. Finding the paragraph that answers a specific
question takes time, and a chat model asked directly may answer confidently
from memory instead of from the document.

AskMyDocs answers from the documents themselves (retrieval-augmented
generation, RAG):

1. **Index:** load each document (with OCR for scanned pages), split it into
   overlapping chunks, and turn each chunk into a vector with an embedding
   model.
2. **Retrieve:** turn the question into a vector and find the chunks closest to
   it in meaning.
3. **Answer:** a chat model answers from those chunks only, says when they don't
   contain the answer, and returns the sources it used.

Everything runs locally with [Ollama](https://ollama.com); only public
documents and synthetic data are used.

## Status

The first version was built in **.NET** (document loading with OCR, chunking,
embeddings). It is being **rebuilt in Python**, feature by feature from the same
specs, because the later phases (evaluation, agents, speech, fine-tuning) are
Python-first ([ADR 0001](docs/adr/0001-rebuild-in-python.md)). The .NET code
stays as the reference until Python does everything it does.

| Feature | Spec | .NET | Python |
|---|---|---|---|
| Project setup and checks | [006](specs/006-python-project-setup.md) | — | ✓ |
| Text chunking | [002](specs/002-chunking.md) | ✓ tested | ✓ tested |
| Embeddings | [003](specs/003-embeddings.md) | built | in progress ([#10](https://github.com/SharmaAishna/AskMyDocs/pull/10)) |
| Document loading and OCR | [001](specs/001-document-loading.md) | built | planned |
| Ask a question (`/ask`) | [004](specs/004-ask-endpoint.md) | — | planned |

What comes next, phase by phase, is in the [roadmap](specs/ROADMAP.md).

## Architecture

Clean Architecture: dependencies only point inward, and the build fails if they
don't.

```mermaid
flowchart LR
    api["api<br/>FastAPI, wiring"] --> infrastructure["infrastructure<br/>Ollama, PDF, storage"]
    infrastructure --> application["application<br/>use cases, Protocols"]
    application --> domain["domain<br/>documents, chunks, rules"]
```

- `domain` is pure logic with no outside packages (for example
  [chunking](src/askmydocs/domain/chunking.py)).
- `infrastructure` talks to the outside world behind interfaces defined in
  `application`, so a model provider can be swapped without touching the core.
- An [import-linter contract](pyproject.toml) enforces the layers; the .NET
  version has the same layers as separate projects.

## How it's built

- **Spec first:** every feature starts as a [spec](specs/README.md) with
  acceptance criteria, before any code.
- **Test first:** each criterion gets a test that is seen failing, then the
  least code that passes it. Tests need no network: Ollama is faked.
- **Decisions are recorded:** the reasons behind each technical choice are in
  [architecture decision records](docs/adr/README.md).
- **Checked before every commit:** formatting and linting (ruff), strict type
  checking (mypy), tests (pytest) and the architecture contract (import-linter)
  run in a [pre-commit hook](.githooks/pre-commit).
- **Small, reviewed changes:** each piece of work has an issue, a branch and a
  pull request; `main` only changes through pull requests.

## Running it

Requires [Ollama](https://ollama.com) with `nomic-embed-text` and
`granite3.2-vision` pulled.

**Python** (needs [uv](https://docs.astral.sh/uv/)):

```
uv sync
uv run pytest
```

**.NET** (needs the .NET 10 SDK):

```
dotnet test
dotnet run --project AskMyDocs.Api
```

To turn on the commit checks after cloning:
`git config core.hooksPath .githooks`

## Security

Prompt injection (instructions hidden inside documents) is limited by design;
see [Security in the roadmap](specs/ROADMAP.md#security) and the
[security policy](SECURITY.md) for how to report a problem privately.

## License

Copyright (c) 2026 Aishna Sharma. All rights reserved: you're welcome to read
and evaluate the code, but not to reuse or redistribute it without permission.
See [LICENSE](LICENSE).
