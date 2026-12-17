
namespace RulebookBuddy.Api.Models;

public class RulebookChunk
{
    public Guid Id { get; set; }

    public Guid RulebookId { get; set; }

    public string Content { get; set; } = string.Empty;

    public int PageNumber { get; set; }

    public int ChunkIndex { get; set; }

    // Navigation property
    public Rulebook Rulebook { get; set; } = null!;
}
