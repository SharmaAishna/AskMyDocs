"""Splits documents into overlapping chunks of words. See specs/002-chunking.md."""

from collections.abc import Iterator
from dataclasses import dataclass


@dataclass(frozen=True)
class DocumentChunk:
    """A piece of a document: its name, position from 0, and words."""

    source: str
    index: int
    text: str


@dataclass(frozen=True)
class TextChunker:
    """Splits text into chunks of `chunk_size` words, where each chunk repeats the
    last `overlap` words of the previous one so context isn't lost at the edges."""

    chunk_size: int
    overlap: int

    def __post_init__(self) -> None:
        if self.chunk_size <= 0:
            raise ValueError(f"chunk_size must be above 0, got {self.chunk_size}")
        if self.overlap < 0:
            raise ValueError(f"overlap can't be negative, got {self.overlap}")
        if self.overlap >= self.chunk_size:
            raise ValueError(
                f"overlap ({self.overlap}) must be smaller than "
                f"chunk_size ({self.chunk_size})"
            )

    def chunk(self, source: str, text: str) -> Iterator[DocumentChunk]:
        words = text.split()
        step = self.chunk_size - self.overlap

        for index, start in enumerate(range(0, len(words), step)):
            chunk_words = words[start : start + self.chunk_size]
            yield DocumentChunk(source, index, " ".join(chunk_words))

            if start + self.chunk_size >= len(words):
                break
