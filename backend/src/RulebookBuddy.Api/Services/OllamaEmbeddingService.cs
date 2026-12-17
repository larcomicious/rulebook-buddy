using System.Net.Http.Json;
using System.Text.Json.Serialization;

using Microsoft.Extensions.Options;

using RulebookBuddy.Api.Configuration;

namespace RulebookBuddy.Api.Services;

public class OllamaEmbeddingService : IEmbeddingService
{
    private readonly HttpClient _httpClient;
    private readonly OllamaOptions _options;

    public OllamaEmbeddingService(
        HttpClient httpClient,
        IOptions<OllamaOptions> options
    )
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<float[]> GenerateEmbeddingAsync(
        string text,
        CancellationToken cancellationToken = default
    )
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException(
                "Text cannot be empty.",
                nameof(text)
            );
        }

        // Prepare the request body.
        var request = new
        {
            model = _options.EmbeddingModel,
            input = text
        };

        // Send the request to Ollama.
        using var response = await _httpClient.PostAsJsonAsync(
            "api/embed",
            request,
            cancellationToken
        );

        response.EnsureSuccessStatusCode();

        // Deserialize Ollama's response.
        var result = await response.Content.ReadFromJsonAsync<OllamaEmbedResponse>(
            cancellationToken
        );

        if (result?.Embeddings is not { Length: 1 } ||
            result.Embeddings[0].Length == 0)
        {
            throw new InvalidOperationException(
                "Ollama returned an invalid embedding response."
            );
        }

        return result.Embeddings[0];
    }

    private class OllamaEmbedResponse
    {
        [JsonPropertyName("embeddings")]
        public float[][] Embeddings { get; set; } = [];
    }
}