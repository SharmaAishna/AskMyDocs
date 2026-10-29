# 002 — Text chunking

**Status:** Implemented
**Tests:** [TextChunkerTests.cs](../AskMyDocs.Tests/Chunking/TextChunkerTests.cs)
**Code:** [TextChunker.cs](../AskMyDocs.Core/Chunking/TextChunker.cs),
[DocumentChunk.cs](../AskMyDocs.Core/Chunking/DocumentChunk.cs)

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
