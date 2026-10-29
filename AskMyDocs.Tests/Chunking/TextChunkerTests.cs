using AskMyDocs.Core.Chunking;

namespace AskMyDocs.Tests.Chunking;

// Acceptance criteria from specs/002-chunking.md.
public class TextChunkerTests
{
    // "w0 w1 w2 …", so a chunk's first word shows where it starts.
    private static string Words(int count) =>
        string.Join(' ', Enumerable.Range(0, count).Select(i => $"w{i}"));

    private static string[] WordsOf(DocumentChunk chunk) => chunk.Text.Split(' ');

    [Fact]
    public void Splits500WordsInto3OverlappingChunks()
    {
        var chunker = new TextChunker(chunkSize: 200, overlap: 40);

        var chunks = chunker.Chunk("doc.txt", Words(500)).ToList();

        Assert.Equal(3, chunks.Count);
        Assert.Equal(["w0", "w160", "w320"], chunks.Select(c => WordsOf(c)[0]));
        Assert.Equal([200, 200, 180], chunks.Select(c => WordsOf(c).Length));
        Assert.Equal("w499", WordsOf(chunks[^1])[^1]);
    }

    [Fact]
    public void NumbersChunksFromZeroAndKeepsTheSourceName()
    {
        var chunker = new TextChunker(chunkSize: 200, overlap: 40);

        var chunks = chunker.Chunk("doc.txt", Words(500)).ToList();

        Assert.Equal([0, 1, 2], chunks.Select(c => c.Index));
        Assert.All(chunks, c => Assert.Equal("doc.txt", c.Source));
    }

    [Fact]
    public void TextShorterThanOneChunkGivesASingleChunk()
    {
        var chunker = new TextChunker(chunkSize: 200, overlap: 40);

        var chunks = chunker.Chunk("doc.txt", Words(100)).ToList();

        var chunk = Assert.Single(chunks);
        Assert.Equal(Words(100), chunk.Text);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   \n\t  ")]
    public void TextWithNoWordsGivesNoChunks(string text)
    {
        var chunker = new TextChunker(chunkSize: 200, overlap: 40);

        Assert.Empty(chunker.Chunk("doc.txt", text));
    }

    [Theory]
    [InlineData(200, 200)]
    [InlineData(200, 250)]
    [InlineData(0, 0)]
    [InlineData(200, -1)]
    public void SettingsThatCannotWorkAreRefused(int chunkSize, int overlap)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new TextChunker(chunkSize, overlap));
    }
}
