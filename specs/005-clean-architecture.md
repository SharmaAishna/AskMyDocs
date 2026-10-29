# 005 — Clean Architecture

**Status:** Draft
**Code:** _all projects; this spec moves existing code, it adds no features_

## Goal

Split the code into layers whose dependencies only point inward, so the core of
AskMyDocs (documents, chunks, use cases) doesn't depend on Ollama, PdfPig, the
file system or ASP.NET. Swapping Ollama for another provider should then mean
adding code to Infrastructure, without touching Domain or Application.

## Behaviour

### Projects and what may depend on what

```
AskMyDocs.Api ──────────────┐
   │                        ▼
   │                AskMyDocs.Infrastructure
   │                        │
   ▼                        ▼
AskMyDocs.Application ◄─────┘
   │
   ▼
AskMyDocs.Domain
```

| Project | Contains | May reference |
|---|---|---|
| `AskMyDocs.Domain` | Core types and pure rules | Nothing: no other project, no NuGet package |
| `AskMyDocs.Application` | Use cases, and the interfaces they need from the outside world | Domain |
| `AskMyDocs.Infrastructure` | Implementations of those interfaces: Ollama, PdfPig, files | Application, Domain, outside libraries |
| `AskMyDocs.Api` | HTTP endpoints; wires everything together at startup | Application, Infrastructure |

`AskMyDocs.Core` is removed.

### Where the existing code goes

| Today (`AskMyDocs.Core`) | Moves to |
|---|---|
| `LoadedDocument`, `DocumentChunk` | Domain (`Documents`, `Chunking`) |
| `TextChunker` | Domain (`Chunking`): pure logic with no outside dependencies |
| `IEmbeddingService`, `IOcrService` | Application (`Abstractions`) |
| new `IDocumentLoader` (extracted from `DocumentLoader`) | Application (`Abstractions`) |
| `OllamaEmbeddingService`, `OllamaOcrService` | Infrastructure (`Ollama`) |
| `DocumentLoader` (files, PdfPig, OCR cache) | Infrastructure (`Documents`), implementing `IDocumentLoader` |

- Namespaces match the project and folder, for example
  `AskMyDocs.Infrastructure.Ollama`.
- Infrastructure registers its services in one extension method,
  `AddInfrastructure(IConfiguration)`. `Program.cs` calls it, so the Ollama
  setup (base URL, 5-minute OCR timeout) moves out of `Program.cs` unchanged.
- Endpoints depend on Application interfaces (`IDocumentLoader`,
  `IEmbeddingService`), not on Infrastructure classes.
- No behaviour changes. `/embed-test` and `/chunk-test` work exactly as before.

### Tests

- `AskMyDocs.Tests` stays one project, with folders per layer (`Domain/`,
  `Application/`, `Infrastructure/`) plus `Architecture/` for the rules below.
- Architecture tests read each assembly's references with plain reflection, so
  no extra package is needed.

## Acceptance criteria

- [ ] `AskMyDocs.Domain` references no other AskMyDocs project and no assembly
  outside .NET itself.
- [ ] `AskMyDocs.Application` references `AskMyDocs.Domain` and nothing outside
  .NET itself.
- [ ] `AskMyDocs.Infrastructure` doesn't reference `AskMyDocs.Api`.
- [ ] Only `AskMyDocs.Infrastructure` references PdfPig.
- [ ] The `AskMyDocs.Core` project no longer exists in the solution.
- [ ] The 9 chunking tests from spec 002 still pass, now against
  `AskMyDocs.Domain.Chunking.TextChunker`.
- [ ] `dotnet build` has 0 warnings and 0 errors.

Manual check against real Ollama (not a test): `/embed-test` and `/chunk-test`
in `AskMyDocs.Api.http` return the same results as before.

## Out of scope

- New features. `/ask` (spec 004) is built afterwards, on top of this structure.
- CQRS, MediatR, repositories or other patterns. Add them only if a spec needs
  them.
- Splitting the tests into one project per layer.

## Known limitations

- The compiler leaves out project references that no code uses, so the
  architecture tests only catch a forbidden dependency once code actually uses
  it. That's the case that matters, but an unused `<ProjectReference>` in a
  `.csproj` won't fail a test.

## Tasks

- [ ] Write the architecture tests; run them and see them fail against the
  current code
- [ ] Create the Domain, Application and Infrastructure projects
- [ ] Move the code as in the table above; extract `IDocumentLoader`
- [ ] Add `AddInfrastructure` and update `Program.cs`
- [ ] Point the chunking tests at the new namespace
- [ ] Remove `AskMyDocs.Core`
- [ ] Update the code links in specs 001–003 and the project list in `CONTRIBUTING.md`
