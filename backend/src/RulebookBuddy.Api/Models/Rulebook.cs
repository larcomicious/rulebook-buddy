
namespace RulebookBuddy.Api.Models;

public class Rulebook
{
    public Guid Id { get; set; }

    public Guid GameId { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string FilePath { get; set; } = string.Empty;

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Game Game { get; set; } = null!;

    public ICollection<RulebookChunk> Chunks { get; set; }
        = new List<RulebookChunk>();
}
