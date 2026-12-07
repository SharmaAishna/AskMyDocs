# Roadmap

The plan for AskMyDocs, in the order it will be built. Each item gets a GitHub
issue and a spec (see [README.md](README.md)) before any code, and is built test
first.

## Direction

AskMyDocs is being rebuilt in **Python**. The first version (document loading,
OCR, chunking, embeddings) was written in .NET. Its specs describe behaviour,
not C#, so they carry over: each feature is rebuilt from its spec, test first,
with the .NET code as a reference. When the Python version does everything the
.NET version does, the .NET code is removed in one commit (it stays in the git
history).

**Use case:** answering questions about Dutch financial documents (for example
the VTLB report on debt arrangements), and later helping write sections of
credit proposals. Only public documents and synthetic data are used, never real
customer data.

## Stack

| Concern | Choice | Why |
|---|---|---|
| Language | Python 3.13 | Stable and supported by all the libraries below, including the speech ones |
| Project and packages | `uv` | One fast tool for the Python version, virtual environment, dependencies and lock file |
| Web API | FastAPI | Typed request and response models, OpenAPI docs generated automatically |
| Settings and data models | Pydantic, pydantic-settings | Validated settings and data at the edges of the app |
| HTTP client | httpx | Async, with a test transport for faking Ollama |
| PDF text | pypdf | Pure Python, no system dependencies |
| Tests | pytest | |
| Lint and format | ruff | One tool for both; replaces .NET analyzers |
| Type checking | mypy (strict) | Catches type errors before runtime, like the C# compiler |
| Architecture rules | import-linter | Enforces Clean Architecture layers in CI |
| Models | Ollama locally; Azure OpenAI in the cloud | Same interfaces, chosen by a setting |

## Layout

```
src/askmydocs/
  domain/          documents, chunks, rules; imports nothing from the layers below
  application/     use cases and the interfaces (Protocols) they need
  infrastructure/  Ollama, Azure OpenAI, PDF, web pages, storage
  api/             FastAPI app; wires everything together
tests/
  unit/  integration/  evaluation/
```

Dependencies only point inward: `api` → `infrastructure` → `application` →
`domain`. import-linter fails the build if they don't.

## Phase 0: Python foundation

| # | Item |
|---|---|
| [006](006-python-project-setup.md) ✓ | **Python project setup**: `uv`, `pyproject.toml`, the layout above, ruff, mypy, pytest, import-linter, pre-commit hooks, and the Python section of `CONTRIBUTING.md` |

## Phase 1: Rebuild what exists, test first

| # | Item | Notes |
|---|---|---|
| [002](002-chunking.md) ✓ | Chunking | Smallest and pure logic: the first feature to port |
| [003](003-embeddings.md) ✓ | Embeddings via Ollama | Async HTTP, faked in tests |
| [001](001-document-loading.md) | Document loading with OCR | pypdf for text pages, Ollama vision model for scanned pages |
| [005](005-clean-architecture.md) | Clean Architecture rules | Rewritten for Python: import-linter contracts instead of reflection tests |
| — | Remove the .NET code | Once Python has every feature above |

## Phase 2: Answering questions (RAG)

| # | Item | Notes |
|---|---|---|
| [004](004-ask-endpoint.md) | **`/ask` endpoint** | Index documents, find the closest chunks, answer from them with sources. Includes the prompt-injection baseline (see [Security](#security)). |
| 007 | **Dutch documents and a multilingual model** | The VTLB report and other public Dutch financial documents as the main dataset; a multilingual embedding model (for example `bge-m3`); answers in the language of the question |

## Phase 3: Measure and run anywhere

| # | Item | Notes |
|---|---|---|
| 008 | **Answer quality evaluation** | A fixed set of questions with known answers. Scores faithfulness (is the answer supported by the sources?), relevance and source accuracy, so changes are measured, not guessed. Runs in CI. |
| — | **Docker Compose** | One command starts the API and Ollama |
| — | **GitHub Actions CI** | ruff, mypy, import-linter, pytest and the evaluation on every push |
| — | **README** | Starts with the problem, not the technology; links the decision records, which are written from the start in [`docs/adr/`](../docs/adr/README.md) |

## Phase 4: Production on Azure

| # | Item | Notes |
|---|---|---|
| 009 | **Azure OpenAI provider** | Second implementation of the model interfaces, chosen by a setting |
| 010 | **Deploy to Azure** | Azure Container Apps, infrastructure as code (Bicep), secrets in Key Vault, a cost budget |
| 011 | **Observability** | OpenTelemetry traces for every question: retrieval time, model time, tokens and cost; dashboards in Azure Monitor |
| 012 | **Resilience and health** | Retries and timeouts on model calls, `/health`, consistent error responses, persistent vector store (PostgreSQL with pgvector) |

## Phase 5: Agents and more sources

| # | Item | Notes |
|---|---|---|
| 013 | **Web pages as a source** | A configured list of URLs; main text extracted from the HTML; cached; `robots.txt` respected; SSRF protection (see [Security](#security)) |
| 014 | **Agentic workflow** | An agent that answers multi-step questions by choosing tools: search documents, and calculations done by plain Python functions (an LLM shouldn't do arithmetic). Read-only tools, a step limit, every step traced. Built by hand first, to understand the loop, before considering a framework. |
| 015 | **Credit proposal assistant** | Drafts a section of a credit proposal from synthetic loan documents, with every statement linked to its source; a person reviews and edits the draft |

## Phase 6: Voice and data platform

| # | Item | Notes |
|---|---|---|
| 016 | **Voice questions** | Speech to text (Whisper, running locally), the existing `/ask`, then text to speech for the answer. Measures end-to-end latency, which matters most for voice. |
| 017 | **Databricks** | Run document ingestion and the evaluation as Databricks jobs, and compare with running them in the app |
| 018 | **Fine-tuning experiment** | Fine-tune a small embedding model on Dutch financial text and compare it with the base model using the evaluation from 008. The result is reported either way. |

## Throughout: real use

Once `/ask` works on the Dutch documents, a few people try it. Their feedback,
and what worked and what didn't, goes in `LEARNINGS.md` and drives the next
issues.

## Security

### Prompt injection

Text from documents and web pages goes into the model's prompt. If that text
says "ignore your instructions and …", the model may follow it. This can't be
fully prevented, only limited.

From the first `/ask` (004):
- Document text is treated as data: it goes in a clearly marked section of the
  prompt, and the instructions say to ignore instructions found inside it.
- Answers are plain text with their sources, so a client doesn't render links
  or images an injected answer could use to leak data.
- Tests use documents that contain injection attempts.

For web pages (013):
- Only configured URLs are fetched.
- SSRF protection: refuse URLs that point at `localhost` or private network
  addresses.
- Hidden page text (hidden elements, zero-width characters) is removed.
- Limits on page size and fetch time.

For the agent (014):
- Tools are read-only; nothing the agent does changes data or contacts anyone.
- A fixed step limit, and every tool call is traced.
- The agent's output is a draft for a person to review, never a decision.

### Data

Only public documents and synthetic data. No real customer or personal data,
in the repo or in prompts sent to a cloud model.

## Not planned

No web UI beyond what voice needs, no user accounts, no document uploads through
the API. Each could become a spec later if needed.
