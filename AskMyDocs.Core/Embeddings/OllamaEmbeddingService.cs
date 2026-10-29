using System.Net.Http.Json;

namespace AskMyDocs.Core.Embeddings;

public class OllamaEmbeddingService(HttpClient http) : IEmbeddingService
{
    private const string Model = "nomic-embed-text";

    public async Task<float[]> EmbedAsync(string text, CancellationToken cancellationToken = default)
    {
        var response = await http.PostAsJsonAsync("/api/embed",
            new { model = Model, input = text }, cancellationToken);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<EmbedResponse>(cancellationToken);
        return result!.Embeddings[0];
    }
}

internal sealed record EmbedResponse(float[][] Embeddings);
