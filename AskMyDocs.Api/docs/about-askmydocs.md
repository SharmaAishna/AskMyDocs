# About AskMyDocs

AskMyDocs is an API that answers questions about your own documents. You put
files in a folder, and AskMyDocs reads them, splits them into small pieces and
turns each piece into numbers that capture its meaning. When you ask a question,
it finds the pieces closest to your question and uses only those to answer.
This approach is called retrieval-augmented generation (RAG).

Everything runs on your own machine. AskMyDocs uses Ollama to run the AI models
locally, so documents never leave your computer.

## Supported files

AskMyDocs reads PDF files, plain text files (.txt) and Markdown files (.md) from
the docs folder. Subfolders are not read.

For PDFs, pages that contain text are read directly. Pages that are scanned
images go through OCR (optical character recognition) instead. OCR is slow, so
the text of each scanned page is saved in a .ocr-cache folder and reused until
the PDF changes.

## How documents are prepared

1. **Loading:** each file is read into plain text.
2. **Chunking:** the text is split into chunks of 200 words. Each chunk starts
   with the last 40 words of the chunk before it, so a sentence that falls on
   the edge of two chunks still appears whole in one of them.
3. **Embedding:** each chunk is turned into a vector of 768 numbers that
   represents its meaning.

## Models

AskMyDocs uses two Ollama models:

- **nomic-embed-text** turns text into embeddings.
- **granite3.2-vision** reads text from scanned pages (OCR).

The Ollama address is set with the Ollama:BaseUrl setting. By default it is
http://localhost:11434.

## Project status

Loading, OCR, chunking and embeddings are built. Answering questions through an
/ask endpoint is the next feature.
