using Microsoft.EntityFrameworkCore;

namespace RulebookBuddy.Api.Data;

public class RulebookBuddyDbContext : DbContext
{
    public RulebookBuddyDbContext(
        DbContextOptions<RulebookBuddyDbContext> options)
        : base(options)
    {
    }
}