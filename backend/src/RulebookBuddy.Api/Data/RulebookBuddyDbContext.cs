using Microsoft.EntityFrameworkCore;
using RulebookBuddy.Api.Models;

namespace RulebookBuddy.Api.Data;

public class RulebookBuddyDbContext : DbContext
{
    public RulebookBuddyDbContext(
        DbContextOptions<RulebookBuddyDbContext> options)
        : base(options)
    {
    }

    public DbSet<Game> Games => Set<Game>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Game>(entity =>
        {
            entity.HasKey(g => g.Id);

            entity.Property(g => g.Name).IsRequired().HasMaxLength(200);

            entity.Property(g => g.Description).HasMaxLength(2000);

            entity.Property(g => g.CreatedAt).IsRequired();

            entity.HasIndex(g => g.Name).IsUnique();
        });
    }
}