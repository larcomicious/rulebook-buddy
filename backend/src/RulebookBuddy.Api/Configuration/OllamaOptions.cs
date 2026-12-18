
namespace RulebookBuddy.Api.Configuration;

public class OllamaOptions
{
    public const string SectionName = "Ollama";

    public string BaseUrl { get; set; } = "http://localhost:11434";

    public string EmbeddingModel { get; set; } = "nomic-embed-text";

    public string GenerationModel { get; set; } = "qwen2.5:3b";
}
