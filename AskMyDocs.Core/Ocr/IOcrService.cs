namespace AskMyDocs.Core.Ocr;

public interface IOcrService
{
    Task<string> ReadTextAsync(byte[] image, CancellationToken cancellationToken = default);
}
