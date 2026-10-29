using System.Net.Http.Json;

namespace AskMyDocs.Core.Ocr;

public class OllamaOcrService(HttpClient http) : IOcrService
{
    private const string Model = "granite3.2-vision";

    private const string Prompt =
        "Transcribe all text in this image exactly as written. " +
        "Keep headings, lists and code on their own lines. " +
        "Return only the transcribed text, with no comments.";

    public async Task<string> ReadTextAsync(byte[] image, CancellationToken cancellationToken = default)
    {
        var response = await http.PostAsJsonAsync("/api/generate", new
        {
            model = Model,
            prompt = Prompt,
            images = new[] { Convert.ToBase64String(image) },
            stream = false,
            // num_predict caps the output, so a model that starts repeating itself
            // stops after a page's worth of text instead of running for minutes.
            options = new { temperature = 0, num_predict = 1500, repeat_penalty = 1.2 }
        }, cancellationToken);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<GenerateResponse>(cancellationToken);
        return result!.Response.Trim();
    }
}

internal sealed record GenerateResponse(string Response);
