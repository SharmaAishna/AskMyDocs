namespace AskMyDocs.Core.Chunking;

public record DocumentChunk(string Source, int Index, string Text);
