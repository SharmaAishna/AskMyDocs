# 004 — Ask a question (`/ask`)

**Status:** Draft
**Code:** _not written yet_

## Goal

Let a user ask a question in plain language and get an answer based only on the
documents in the `docs` folder, along with the chunks the answer came from.

## Behaviour

- **Indexing:** load the documents (001), chunk them (002), embed every chunk
  (003), and keep each chunk together with its vector.
- **Asking:** `POST /ask` takes a question.
  1. Embed the question.
  2. Find the chunks whose vectors are closest to it (cosine similarity) and keep
     the top few.
  3. Send the question and those chunks to a chat model in Ollama, with
     instructions to answer only from the chunks and to say so when they don't
     contain the answer.
  4. Return the answer and the chunks used (document name, chunk index, score).
- An empty question is rejected with `400 Bad Request`.
- If there are no documents, the endpoint says so instead of calling the model.

## Acceptance criteria

- [ ] Given `dockerNotes.pdf` is indexed, when asking a question it covers, then
  the answer is about Docker and the sources include `dockerNotes.pdf`.
- [ ] When asking about something the documents don't cover, then the answer
  says it isn't in the documents instead of making something up.
- [ ] Given an empty question, then the response is `400 Bad Request`.
- [ ] Each source in the response has a document name, a chunk index and a
  similarity score, sorted from most to least similar.

## Out of scope

- A web UI. The endpoint is called from `AskMyDocs.Api.http` for now.
- Uploading documents through the API.
- Chat history (follow-up questions that refer to earlier ones).

## Open questions

- **Where are vectors stored?** An in-memory list rebuilt at startup is simplest.
  SQLite or Azure SQL vector search keeps them between restarts.
- **When does indexing run?** At startup, or through a separate
  `POST /index` endpoint?
- **Which chat model?** For example `llama3.2` (small and fast) or a larger one.
- **How many chunks go to the model?** 3 to 5 is typical.
- **Is there a minimum similarity score** below which a chunk isn't used?

## Tasks

_Fill in once the open questions are answered._
