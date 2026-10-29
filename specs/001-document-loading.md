# 001 — Document loading and OCR

**Status:** Built
**Code:** [DocumentLoader.cs](../AskMyDocs.Core/Documents/DocumentLoader.cs),
[LoadedDocument.cs](../AskMyDocs.Core/Documents/LoadedDocument.cs),
[OllamaOcrService.cs](../AskMyDocs.Core/Ocr/OllamaOcrService.cs)

## Goal

Read every supported document in a folder into plain text, so it can be chunked
and searched. Scanned PDFs must work too, not just PDFs with real text.

## Behaviour

- Loads files with the extensions `.pdf`, `.txt` and `.md` (any letter case) from
  the given folder. Other files are ignored.
- Only the folder itself is read, not subfolders.
- Files are loaded in name order. Each becomes one `LoadedDocument(Name, Text)`,
  where `Name` is the file name without its folder.
- `.txt` and `.md` files are read as they are.
- PDFs are read page by page:
  - A page that contains text uses that text (PdfPig, in reading order).
  - A page with no text (a scanned page) is sent to OCR, one call per image on the
    page.
- OCR uses the Ollama model `granite3.2-vision` with temperature 0, and stops
  after 1,500 tokens so a model that repeats itself can't run for minutes. Each
  call may take up to 5 minutes.
- OCR results are cached per page in a `.ocr-cache` subfolder next to the PDF. A
  cached page is reused unless the PDF has changed since the cache was written.

## Acceptance criteria

- [ ] Given a folder with a `.txt`, a `.md` and a `.png`, when it's loaded, then
  there are 2 documents, and the `.png` is ignored.
- [ ] Given a PDF with real text, when it's loaded, then its text comes back and
  OCR isn't called.
- [ ] Given a scanned PDF, when it's loaded, then each page's text comes from OCR.
- [ ] Given a scanned PDF that was loaded before and hasn't changed, when it's
  loaded again, then OCR isn't called again.
- [ ] Given a folder that already has a `.ocr-cache` subfolder, when it's loaded,
  then the cache files aren't loaded as documents.

Tests use a fake `IOcrService` instead of Ollama, and build their files in a
temporary folder. The scanned-PDF criteria need a small image-only PDF kept in
the test project.

Manual check against real Ollama (not a test): `POST /chunk-test` in
`AskMyDocs.Api.http` loads `AskMyDocs.Api/docs/`.

These criteria come from reading the code. None have been confirmed by a test
yet; tick each one when a test covers it.

## Out of scope

- Other formats (Word, HTML, images on their own).
- Reading subfolders.
- Watching the folder for changes.

## Known limitations

- A scanned page with no images produces empty text, and that empty result is
  cached.
- If Ollama is down or returns an error, loading the whole folder fails.

## Tasks

- [x] Load `.txt` and `.md` files
- [x] Extract text from PDFs with PdfPig
- [x] OCR scanned pages with Ollama
- [x] Cache OCR results per page
- [ ] Add automated tests for the criteria above
