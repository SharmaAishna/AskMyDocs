"""Ollama clients. See specs/003-embeddings.md."""

from dataclasses import dataclass

import httpx
from pydantic import BaseModel, Field


class _EmbedResponse(BaseModel):
    """The part of Ollama's /api/embed reply we use: one vector per input."""

    embeddings: list[list[float]] = Field(min_length=1)


@dataclass(frozen=True)
class OllamaEmbeddingService:
    """Turns text into a vector with an Ollama embedding model.

    `client` must have Ollama's address as its base URL.
    """

    client: httpx.AsyncClient
    model: str = "nomic-embed-text"

    async def embed(self, text: str) -> list[float]:
        response = await self.client.post(
            "/api/embed", json={"model": self.model, "input": text}
        )
        response.raise_for_status()
        reply = _EmbedResponse.model_validate_json(response.content)
        return reply.embeddings[0]
