using AskMyDocs.Core.Chunking;
using AskMyDocs.Core.Documents;
using AskMyDocs.Core.Embeddings;
using AskMyDocs.Core.Ocr;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var ollamaBaseUrl = builder.Configuration["Ollama:BaseUrl"]
    ?? throw new InvalidOperationException("Missing configuration value 'Ollama:BaseUrl'.");

builder.Services.AddHttpClient<IEmbeddingService, OllamaEmbeddingService>(c =>
    c.BaseAddress = new Uri(ollamaBaseUrl));

// Reading a page image with a vision model can take a while, so allow more than the default 100 seconds.
builder.Services.AddHttpClient<IOcrService, OllamaOcrService>(c =>
{
    c.BaseAddress = new Uri(ollamaBaseUrl);
    c.Timeout = TimeSpan.FromMinutes(5);
});

// Transient, not singleton: it depends on the OCR typed HttpClient, which shouldn't be held forever.
builder.Services.AddTransient<DocumentLoader>();
builder.Services.AddSingleton(new TextChunker(chunkSize: 200, overlap: 40));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("/embed-test", async (IEmbeddingService embeddings, string text) =>
{
    var vector = await embeddings.EmbedAsync(text);
    return Results.Ok(new { length = vector.Length });
});

app.MapPost("/chunk-test", async (DocumentLoader loader, TextChunker chunker, IWebHostEnvironment env) =>
{
    var folder = Path.Combine(env.ContentRootPath, "docs");
    var docs = await loader.LoadAsync(folder);
    var chunks = docs.SelectMany(d => chunker.Chunk(d.Name, d.Text)).ToList();

    return Results.Ok(new
    {
        documents = docs.Count,
        chunks = chunks.Count,
        first = chunks.FirstOrDefault()
    });
});

await app.RunAsync();
