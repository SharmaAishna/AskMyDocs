# 003 — Embeddings

**Status:** Built
**Code:** [IEmbeddingService.cs](../AskMyDocs.Core/Embeddings/IEmbeddingService.cs),
[OllamaEmbeddingService.cs](../AskMyDocs.Core/Embeddings/OllamaEmbeddingService.cs)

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
  missing setting.

Manual check against real Ollama (not a test): `POST /embed-test?text=hello world`
in `AskMyDocs.Api.http` returns `{ "length": 768 }`.

## Out of scope

- Embedding several texts in one call (Ollama supports it; we don't use it yet).
- Other embedding providers. The interface leaves room for them.

## Tasks

- [x] `IEmbeddingService` interface
- [x] Ollama implementation
- [x] `/embed-test` endpoint
- [ ] Add automated tests (with a fake `HttpMessageHandler`)
