# 002 — Text chunking

**Status:** Implemented (.NET and Python)
**Issue:** #7 (Python rebuild)
**Tests:** [TextChunkerTests.cs](../AskMyDocs.Tests/Chunking/TextChunkerTests.cs),
[test_chunking.py](../tests/unit/domain/test_chunking.py)
**Code:** [TextChunker.cs](../AskMyDocs.Core/Chunking/TextChunker.cs),
[DocumentChunk.cs](../AskMyDocs.Core/Chunking/DocumentChunk.cs),
[chunking.py](../src/askmydocs/domain/chunking.py)

## Goal

Split each document into small, overlapping pieces, so search can return the
part of a document that answers a question instead of the whole document.

## Behaviour

- Text is split into words on any whitespace.
- Each chunk holds `chunkSize` words. Each chunk after the first starts with the
  last `overlap` words of the chunk before it, so a sentence cut at the edge
  still appears whole in one chunk.
- The API uses `chunkSize: 200` and `overlap: 40`.
- Each chunk is a `DocumentChunk(Source, Index, Text)`: the document name, its
  position starting from 0, and its words joined by single spaces.
- The last chunk can be shorter than `chunkSize`. No chunk is made only of words
  already in the chunk before it.
- Text with no words produces no chunks.
- Settings that can't work are refused when the chunker is created:
  `chunkSize` must be above 0, `overlap` can't be negative, and `overlap` must be
  smaller than `chunkSize`.

## Acceptance criteria

- [x] Given 500 words, size 200 and overlap 40, then there are 3 chunks, starting
  at words 0, 160 and 320; the last one has 180 words.
- [x] Given 100 words and size 200, then there is 1 chunk with all 100 words.
- [x] Given empty or whitespace-only text, then there are no chunks.
- [x] Given overlap equal to or larger than size, then creating the chunker
  throws `ArgumentOutOfRangeException`.

Each criterion has a test in `TextChunkerTests`. They were written after the
code (see the TDD note in [README.md](README.md)), so they passed straight away.
To check they can catch a bug, the overlap was removed from the code: the
500-word test failed, and passed again once the code was restored.

## Python

The behaviour above is unchanged; the .NET code and tests are the reference.

- It lives in the `domain` layer, `askmydocs.domain.chunking`: pure logic, no
  outside dependencies.
- `DocumentChunk(source, index, text)` and `TextChunker(chunk_size, overlap)`
  are frozen dataclasses: values that can't be changed after they're created,
  like a C# `record`. `TextChunker` checks its settings when it's created.
- `TextChunker.chunk(source, text)` is a generator returning
  `Iterator[DocumentChunk]`: chunks are produced one at a time, like `yield
  return` in C#. Callers use `list(...)` when they need them all.
- Settings that can't work raise `ValueError`, Python's exception for a value
  of the right type that isn't allowed (`ArgumentOutOfRangeException` in .NET).

### Acceptance criteria (Python)

Each one gets a pytest test in `tests/unit/domain/test_chunking.py`, written
and seen failing before the code.

- [x] Given 500 words, size 200 and overlap 40, then there are 3 chunks, starting
  at words 0, 160 and 320; the last one has 180 words and ends with the last word.
- [x] Chunks are numbered from 0 and keep the document name.
- [x] Given 100 words and size 200, then there is 1 chunk with all 100 words.
- [x] Given empty or whitespace-only text, then there are no chunks.
- [x] Given size 0, a negative overlap, or overlap equal to or larger than size,
  then creating the chunker raises `ValueError`.
- [x] A chunk can't be changed after it's created.

Only the settings criterion failed first: the other criteria describe behaviour
the ported code already had, so their tests passed straight away. To check
each one can catch a bug, the code was broken on purpose (numbering from 1,
one word short per chunk, `DocumentChunk` not frozen); every test failed for at
least one of these, and passed again once the code was restored.

## Out of scope

- Splitting on sentences, paragraphs or headings.
- Counting tokens instead of words.

## Known limitations

- Line breaks and indentation are lost, because words are joined with single
  spaces. Code blocks and tables become one long line.

## Tasks

- [x] Word-based chunking with overlap
- [x] Validate the settings
- [x] Add automated tests for the criteria above
- [x] Python: `DocumentChunk` and `TextChunker` in `askmydocs.domain.chunking`,
  test first, one criterion at a time
