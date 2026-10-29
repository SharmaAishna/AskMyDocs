# Roadmap

The plan for AskMyDocs, in the order it will be built. Each feature gets its own
spec (see [README.md](README.md)) before any code, and is built test first.

## Where we are

| Done | |
|---|---|
| Document loading with OCR | [001](001-document-loading.md), tests still to write |
| Chunking | [002](002-chunking.md), fully tested |
| Embeddings | [003](003-embeddings.md), tests still to write |
| Sample documents | `AskMyDocs.Api/docs/` |

AskMyDocs can load and prepare documents, but can't answer questions yet.

## Phase 1: Foundation

Get the structure right before adding features, so every later feature fits into
it.

| # | Item | Why now |
|---|---|---|
| [005](005-clean-architecture.md) | **Clean Architecture** with architecture tests | Every later feature (new sources, new models, storage) is a new Infrastructure class. Moving code later is harder. The architecture tests enforce the layers in the build. |
| — | **Tests for specs 001 and 003**, using fakes for Ollama | All three existing specs reach `Implemented`, and they protect the code during the restructure. |
| 006 | **Configurable models and settings** (`IOptions` with validation at startup) | Model names are hard-coded today. Phase 5 changes the embedding model, so it must be a setting. |

## Phase 2: Answering questions

The core feature: after this phase, AskMyDocs is a working RAG app.

| # | Item | Notes |
|---|---|---|
| [004](004-ask-endpoint.md) | **`/ask` endpoint**: index documents, find the closest chunks, answer from them | Vectors stored in memory at first, behind an interface so storage can change later. Answers cite their sources. |
| 004 | **Prompt-injection baseline** (part of `/ask`) | Needed from the first answer: any document can contain text that tries to give the model instructions. See [Security](#security-prompt-injection) below. |

## Phase 3: Easy to run and to check

| Item | Notes |
|---|---|
| **Docker Compose** | One command starts the API and Ollama, and pulls the models. |
| **README** | What AskMyDocs does, an architecture diagram, how to run it, example questions. |
| **GitHub and CI** | GitHub Actions runs build, tests and the commit-message check on every push. |
| **Code quality in CI** | SonarQube Cloud and a test-coverage report, with badges in the README. |
| **Decision records** | Short notes in `docs/adr/` on the main choices (Ollama, spec-first, Clean Architecture) and their trade-offs. |

## Phase 4: Production quality

| # | Item | Notes |
|---|---|---|
| 007 | **Resilience and health** | Retries and timeouts for Ollama calls (`Microsoft.Extensions.Http.Resilience`), a `/health` endpoint that checks Ollama, consistent error responses (ProblemDetails), structured logging. |
| 008 | **Persistent vector store** | Keep vectors between restarts (SQLite or PostgreSQL with pgvector), and re-index only documents that changed. |
| 009 | **Answer quality evaluation** | A fixed set of questions with known answers from the sample documents. A test reports how many come back right, so a change of model or chunk size can be measured, not guessed. |

## Phase 5: More languages and sources

| # | Item | Notes |
|---|---|---|
| 010 | **Second language (Dutch)** | Switch to a multilingual embedding model (for example `bge-m3`) and answer in the language of the question. Changing the embedding model means re-indexing everything: vectors from different models can't be compared. |
| 011 | **Web pages as a source** | Read a configured list of URLs (for example a Dutch public report), extract the main text from the HTML, cache it, and respect `robots.txt`. Stronger prompt-injection defences and SSRF protection (see below). Page content is fetched at runtime and never committed, because it belongs to its publisher. |

## Optional

| # | Item | Notes |
|---|---|---|
| 012 | **Azure OpenAI provider** | A second implementation of the same interfaces, chosen by a setting. Shows the Clean Architecture paying off. |

## Security: prompt injection

Text from a document or web page goes into the model's prompt. If that text says
"ignore your instructions and …", the model may follow it. This is prompt
injection, and it can't be fully prevented, only limited. The plan:

**From the first `/ask` (spec 004):**
- Document text is treated as data, never as instructions: it goes in a clearly
  marked section of the prompt, and the instructions say to ignore any
  instructions found inside it.
- The model has no tools and can't take actions, so a successful injection can
  only change the text of one answer.
- Answers are returned as plain text with their sources, so a client doesn't
  render links or images that an injected answer could use to leak data.
- Tests use sample documents that contain injection attempts, and check that
  the answer doesn't follow them.

**When web pages are added (spec 011):**
- Only URLs from configuration are fetched; users can't send arbitrary URLs.
- SSRF protection: refuse URLs that point at `localhost` or private network
  addresses, so a URL can't be used to reach internal services such as Ollama.
- Hidden page text is removed before chunking (hidden elements, zero-width
  characters), because it's a common way to hide injected instructions.
- Limits on page size and fetch time.

## Not planned

To keep the scope focused: no web UI, no user accounts, no document uploads
through the API, and no chat history. Each could become a spec later if needed.
