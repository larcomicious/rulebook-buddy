
using System.Text.Json.Serialization;

using Microsoft.Extensions.Options;

using RulebookBuddy.Api.Configuration;

namespace RulebookBuddy.Api.Services;

public class OllamaAnswerGenerationService : IAnswerGenerationService
{
    private readonly HttpClient _httpClient;
    private readonly OllamaOptions _options;

    public OllamaAnswerGenerationService(
        HttpClient httpClient,
        IOptions<OllamaOptions> options
    )
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<string> GenerateAnswerAsync(
        string systemPrompt,
        string userPrompt,
        CancellationToken cancellationToken = default
    )
    {
        if (string.IsNullOrWhiteSpace(systemPrompt))
        {
            throw new ArgumentException(
                "System prompt cannot be empty.",
                nameof(systemPrompt)
            );
        }

        if (string.IsNullOrWhiteSpace(userPrompt))
        {
            throw new ArgumentException(
                "User prompt cannot be empty.",
                nameof(userPrompt)
            );
        }

        // Prepare the chat request.
        var request = new
        {
            model = _options.GenerationModel,
            messages = new[]
            {
                new
                {
                    role = "system",
                    content = systemPrompt
                },
                new
                {
                    role = "user",
                    content = userPrompt
                }
            },
            stream = false
        };

        // Send the request to Ollama.
        using var response = await _httpClient.PostAsJsonAsync(
            "api/chat",
            request,
            cancellationToken
        );

        response.EnsureSuccessStatusCode();

        // Deserialize Ollama's response.
        var result = await response.Content.ReadFromJsonAsync<OllamaChatResponse>(
            cancellationToken
        );

        if (string.IsNullOrWhiteSpace(result?.Message?.Content))
        {
            throw new InvalidOperationException(
                "Ollama returned an empty answer."
            );
        }

        return result.Message.Content;
    }

    private class OllamaChatResponse
    {
        [JsonPropertyName("message")]
        public OllamaMessage? Message { get; set; }
    }

    private class OllamaMessage
    {
        [JsonPropertyName("content")]
        public string? Content { get; set; }
    }
}
