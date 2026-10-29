using System.Text;
using AskMyDocs.Core.Ocr;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace AskMyDocs.Core.Documents;

public class DocumentLoader(IOcrService ocr)
{
    private static readonly string[] SupportedExtensions = [".pdf", ".txt", ".md"];

    // OCR is slow, so results are cached here (a subfolder, so they aren't loaded as documents).
    private const string OcrCacheFolder = ".ocr-cache";

    public async Task<IReadOnlyList<LoadedDocument>> LoadAsync(string folder, CancellationToken ct = default)
    {
        var documents = new List<LoadedDocument>();

        var files = Directory.EnumerateFiles(folder)
            .Where(f => SupportedExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
            .OrderBy(f => f);

        foreach (var file in files)
        {
            var text = Path.GetExtension(file).Equals(".pdf", StringComparison.OrdinalIgnoreCase)
                ? await ReadPdfAsync(file, ct)
                : await File.ReadAllTextAsync(file, ct);

            documents.Add(new LoadedDocument(Path.GetFileName(file), text));
        }

        return documents;
    }

    private async Task<string> ReadPdfAsync(string path, CancellationToken ct)
    {
        using var pdf = PdfDocument.Open(path);
        var text = new StringBuilder();

        foreach (var page in pdf.GetPages())
        {
            // Pages with real text use it directly; scanned pages (images only) go through OCR.
            var pageText = page.Letters.Count > 0
                ? ContentOrderTextExtractor.GetText(page)
                : await OcrPageAsync(path, page, ct);

            text.AppendLine(pageText);
        }

        return text.ToString();
    }

    private async Task<string> OcrPageAsync(string pdfPath, Page page, CancellationToken ct)
    {
        var cacheDir = Path.Combine(Path.GetDirectoryName(pdfPath)!, OcrCacheFolder);
        var cacheFile = Path.Combine(cacheDir, $"{Path.GetFileName(pdfPath)}.page{page.Number}.txt");

        if (File.Exists(cacheFile) && File.GetLastWriteTimeUtc(cacheFile) >= File.GetLastWriteTimeUtc(pdfPath))
            return await File.ReadAllTextAsync(cacheFile, ct);

        var text = new StringBuilder();
        foreach (var image in page.GetImages())
        {
            // Use PNG when PdfPig can decode the image; otherwise send the raw bytes
            // (scanned pages are usually JPEG, which Ollama accepts as is).
            var bytes = image.TryGetPng(out var png) ? png : image.RawMemory.ToArray();
            text.AppendLine(await ocr.ReadTextAsync(bytes, ct));
        }

        Directory.CreateDirectory(cacheDir);
        await File.WriteAllTextAsync(cacheFile, text.ToString(), ct);
        return text.ToString();
    }
}
