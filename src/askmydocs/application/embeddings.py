"""What the application needs from an embedding model. See specs/003-embeddings.md."""

from typing import Protocol


class EmbeddingService(Protocol):
    """Turns a piece of text into a vector, so texts can be compared by meaning.

    Any class with a matching `embed` method satisfies it; implementations live
    in `infrastructure` (for example `OllamaEmbeddingService`).
    """

    async def embed(self, text: str) -> list[float]: ...
