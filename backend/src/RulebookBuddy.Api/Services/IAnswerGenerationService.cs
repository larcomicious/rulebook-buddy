
namespace RulebookBuddy.Api.Services;

public interface IAnswerGenerationService
{
    Task<string> GenerateAnswerAsync(
        string systemPrompt,
        string userPrompt,
        CancellationToken cancellationToken = default
    );
}
