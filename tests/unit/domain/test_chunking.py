"""Acceptance criteria from specs/002-chunking.md (Python)."""

import dataclasses

import pytest

from askmydocs.domain.chunking import DocumentChunk, TextChunker


def words(count: int) -> str:
    """Return "w0 w1 w2 …", so a chunk's first word shows where it starts."""
    return " ".join(f"w{i}" for i in range(count))


def words_of(chunk: DocumentChunk) -> list[str]:
    return chunk.text.split(" ")


def test_500_words_split_into_3_overlapping_chunks() -> None:
    chunker = TextChunker(chunk_size=200, overlap=40)

    chunks = list(chunker.chunk("doc.txt", words(500)))

    assert len(chunks) == 3
    assert [words_of(c)[0] for c in chunks] == ["w0", "w160", "w320"]
    assert [len(words_of(c)) for c in chunks] == [200, 200, 180]
    assert words_of(chunks[-1])[-1] == "w499"


def test_chunks_are_numbered_from_0_and_keep_the_document_name() -> None:
    chunker = TextChunker(chunk_size=200, overlap=40)

    chunks = list(chunker.chunk("doc.txt", words(500)))

    assert [c.index for c in chunks] == [0, 1, 2]
    assert all(c.source == "doc.txt" for c in chunks)


def test_text_shorter_than_one_chunk_gives_a_single_chunk() -> None:
    chunker = TextChunker(chunk_size=200, overlap=40)

    chunks = list(chunker.chunk("doc.txt", words(100)))

    assert chunks == [DocumentChunk("doc.txt", 0, words(100))]


@pytest.mark.parametrize("text", ["", "   \n\t  "])
def test_text_with_no_words_gives_no_chunks(text: str) -> None:
    chunker = TextChunker(chunk_size=200, overlap=40)

    assert list(chunker.chunk("doc.txt", text)) == []


@pytest.mark.parametrize(
    ("chunk_size", "overlap", "message"),
    [
        (200, 200, "must be smaller than chunk_size"),
        (200, 250, "must be smaller than chunk_size"),
        (0, 0, "chunk_size must be above 0"),
        (200, -1, "overlap can't be negative"),
    ],
)
def test_settings_that_cannot_work_are_refused(
    chunk_size: int, overlap: int, message: str
) -> None:
    with pytest.raises(ValueError, match=message):
        TextChunker(chunk_size=chunk_size, overlap=overlap)


def test_a_chunk_cannot_be_changed() -> None:
    chunk = DocumentChunk(source="doc.txt", index=0, text="w0")

    with pytest.raises(dataclasses.FrozenInstanceError):
        chunk.text = "changed"  # type: ignore[misc]  # changing it on purpose
