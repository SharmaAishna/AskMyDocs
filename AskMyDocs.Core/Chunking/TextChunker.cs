namespace AskMyDocs.Core.Chunking;

// Splits text into chunks of `chunkSize` words, where each chunk repeats the
// last `overlap` words of the previous one so context isn't lost at the edges.
public class TextChunker
{
    private readonly int _chunkSize;
    private readonly int _overlap;

    public TextChunker(int chunkSize, int overlap)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(chunkSize);
        ArgumentOutOfRangeException.ThrowIfNegative(overlap);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(overlap, chunkSize);

        _chunkSize = chunkSize;
        _overlap = overlap;
    }

    public IEnumerable<DocumentChunk> Chunk(string source, string text)
    {
        var words = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        var step = _chunkSize - _overlap;
        var index = 0;

        for (var start = 0; start < words.Length; start += step)
        {
            var chunkWords = words.Skip(start).Take(_chunkSize);
            yield return new DocumentChunk(source, index++, string.Join(' ', chunkWords));

            if (start + _chunkSize >= words.Length)
                break;
        }
    }
}
