
namespace RulebookBuddy.Api.Models;

public class Game
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Rulebook> Rulebooks { get; set; } = new List<Rulebook>();
}
