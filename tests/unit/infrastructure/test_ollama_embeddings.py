"""Acceptance criteria from specs/003-embeddings.md (Python).

Ollama is replaced by httpx.MockTransport, so the tests need no network.
"""

import json

import httpx
import pytest
from pydantic import ValidationError

from askmydocs.application.embeddings import EmbeddingService
from askmydocs.infrastructure.ollama import OllamaEmbeddingService

ONE_EMBEDDING = {"embeddings": [[0.1, 0.2, 0.3]]}


def fake_ollama(
    reply: httpx.Response, requests: list[httpx.Request] | None = None
) -> httpx.AsyncClient:
    """Return a client whose calls go to a fake Ollama that always sends `reply`.

    Each request is added to `requests`, when given, so a test can check it.
    """

    def handle(request: httpx.Request) -> httpx.Response:
        if requests is not None:
            requests.append(request)
        return reply

    return httpx.AsyncClient(
        transport=httpx.MockTransport(handle), base_url="http://ollama"
    )


@pytest.mark.anyio
async def test_embedding_posts_the_text_and_model_to_ollama() -> None:
    requests: list[httpx.Request] = []

    async with fake_ollama(httpx.Response(200, json=ONE_EMBEDDING), requests) as client:
        await OllamaEmbeddingService(client).embed("hello world")

    assert len(requests) == 1
    assert requests[0].method == "POST"
    assert requests[0].url.path == "/api/embed"
    assert json.loads(requests[0].content) == {
        "model": "nomic-embed-text",
        "input": "hello world",
    }


@pytest.mark.anyio
async def test_embedding_returns_the_vector_from_ollama() -> None:
    async with fake_ollama(httpx.Response(200, json=ONE_EMBEDDING)) as client:
        vector = await OllamaEmbeddingService(client).embed("hello world")

    assert vector == [0.1, 0.2, 0.3]


@pytest.mark.anyio
async def test_an_error_from_ollama_raises_an_http_error() -> None:
    not_found = httpx.Response(
        404, json={"error": 'model "nomic-embed-text" not found'}
    )

    async with fake_ollama(not_found) as client:
        with pytest.raises(httpx.HTTPStatusError, match="404"):
            await OllamaEmbeddingService(client).embed("hello world")


@pytest.mark.anyio
async def test_a_reply_without_an_embedding_is_rejected_clearly() -> None:
    async with fake_ollama(httpx.Response(200, json={"embeddings": []})) as client:
        with pytest.raises(ValidationError, match="embeddings"):
            await OllamaEmbeddingService(client).embed("hello world")


@pytest.mark.anyio
async def test_embedding_uses_the_configured_model() -> None:
    requests: list[httpx.Request] = []

    async with fake_ollama(httpx.Response(200, json=ONE_EMBEDDING), requests) as client:
        await OllamaEmbeddingService(client, model="bge-m3").embed("hello world")

    assert json.loads(requests[0].content)["model"] == "bge-m3"


@pytest.mark.anyio
async def test_the_ollama_service_is_an_embedding_service() -> None:
    async with fake_ollama(httpx.Response(200, json=ONE_EMBEDDING)) as client:
        service: EmbeddingService = OllamaEmbeddingService(client)

        assert await service.embed("hello world") == [0.1, 0.2, 0.3]
