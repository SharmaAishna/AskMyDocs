# 003 — Embeddings

**Status:** Implemented in Python; built in .NET (its tests are still to write)
**Issue:** #9 (Python rebuild)
**Decisions:** [ADR 0009](../docs/adr/0009-pydantic-at-the-edges.md) (Pydantic at the edges)
**Tests:** [test_ollama_embeddings.py](../tests/unit/infrastructure/test_ollama_embeddings.py)
**Code:** [IEmbeddingService.cs](../AskMyDocs.Core/Embeddings/IEmbeddingService.cs),
[OllamaEmbeddingService.cs](../AskMyDocs.Core/Embeddings/OllamaEmbeddingService.cs),
[embeddings.py](../src/askmydocs/application/embeddings.py),
[ollama.py](../src/askmydocs/infrastructure/ollama.py)

## Goal

Turn a piece of text into a vector of numbers, so chunks and questions can be
compared by meaning.

## Behaviour

- `IEmbeddingService.EmbedAsync(text)` returns one vector for the text.
- The Ollama implementation calls `POST /api/embed` with the model
  `nomic-embed-text`, which returns 768 numbers per text.
- The Ollama address comes from the setting `Ollama:BaseUrl`
  (`http://localhost:11434` in `appsettings.json`). The app refuses to start if
  it's missing.
- If Ollama returns an error status, `EmbedAsync` throws `HttpRequestException`.

## Acceptance criteria

Tests use a fake `HttpMessageHandler` in place of Ollama.

- [ ] Given some text, when it's embedded, then the request goes to
  `POST /api/embed` with the model `nomic-embed-text` and that text as `input`.
- [ ] Given Ollama replies with one embedding, then `EmbedAsync` returns that
  vector unchanged.
- [ ] Given Ollama replies with an error status, then `EmbedAsync` throws
  `HttpRequestException`.
- [ ] Starting the API without `Ollama:BaseUrl` fails with a message naming the
  missing setting. (Python: moved to [004](004-ask-endpoint.md), where the API
  and its settings are built.)

Manual check against real Ollama (not a test): `POST /embed-test?text=hello world`
in `AskMyDocs.Api.http` returns `{ "length": 768 }`.

## Python

The behaviour above is unchanged; the .NET code is the reference.

- `EmbeddingService` is a `Protocol` in `askmydocs.application.embeddings`, the
  Python form of an interface: `async def embed(self, text: str) ->
  list[float]`. Code that needs embeddings depends on it, not on Ollama.
- `OllamaEmbeddingService(client, model="nomic-embed-text")` in
  `askmydocs.infrastructure.ollama` implements it with an `httpx.AsyncClient`
  whose base URL points at Ollama. The model is a constructor parameter, so
  [007](ROADMAP.md) can switch to a multilingual model with a setting.
- Ollama's reply is read into a private Pydantic model, so a reply in an
  unexpected shape fails with an error naming the field
  ([ADR 0009](../docs/adr/0009-pydantic-at-the-edges.md)).
- An error status from Ollama raises `httpx.HTTPStatusError` (the
  `HttpRequestException` of httpx).
- Tests replace Ollama with `httpx.MockTransport` (a fake
  `HttpMessageHandler`) and run async with the anyio pytest plugin, which comes
  with httpx.

### Acceptance criteria (Python)

Each one gets a test in `tests/unit/infrastructure/test_ollama_embeddings.py`,
written and seen failing before the code.

- [x] Given some text, when it's embedded, then the request is
  `POST /api/embed` with JSON `{"model": "nomic-embed-text", "input": text}`.
- [x] Given Ollama replies with one embedding, then `embed` returns that vector
  unchanged.
- [x] Given Ollama replies with an error status, then `embed` raises
  `httpx.HTTPStatusError`.
- [x] Given Ollama replies with no embedding (`{"embeddings": []}`), then
  `embed` raises a `pydantic.ValidationError` naming `embeddings`, not an
  `IndexError`.
- [x] Given another model name, then the request uses that model.
- [x] `OllamaEmbeddingService` satisfies the `EmbeddingService` protocol (checked
  by mypy).
- [x] import-linter refuses `httpx` or `pydantic` imported in `domain`, and
  `httpx` imported in `application`, as
  [ADR 0009](../docs/adr/0009-pydantic-at-the-edges.md) requires.

## Out of scope

- Embedding several texts in one call (Ollama supports it; we don't use it yet).
- Other embedding providers. The interface leaves room for them.

## Tasks

- [x] `IEmbeddingService` interface
- [x] Ollama implementation
- [x] `/embed-test` endpoint
- [ ] Add automated tests (with a fake `HttpMessageHandler`)
- [ ] Python: `EmbeddingService` protocol and `OllamaEmbeddingService`, test
  first, one criterion at a time
