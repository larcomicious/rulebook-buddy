using Microsoft.EntityFrameworkCore;
using Pgvector.EntityFrameworkCore;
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

    public DbSet<Rulebook> Rulebooks => Set<Rulebook>();

    public DbSet<RulebookChunk> RulebookChunks => Set<RulebookChunk>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasPostgresExtension("vector");

        modelBuilder.Entity<Game>(entity =>
        {
            entity.HasKey(g => g.Id);

            entity.Property(g => g.Name).IsRequired().HasMaxLength(200);

            entity.Property(g => g.Description).HasMaxLength(2000);

            entity.Property(g => g.CreatedAt).IsRequired();

            entity.HasIndex(g => g.Name).IsUnique();
        });

        modelBuilder.Entity<Rulebook>(entity =>
        {
            entity.HasKey(r => r.Id);

            entity.Property(r => r.FileName).IsRequired().HasMaxLength(255);

            entity.Property(r => r.FilePath).IsRequired().HasMaxLength(1000);

            entity.Property(r => r.UploadedAt).IsRequired();
            
            // Game -> Rulebooks (one-to-many)
            entity.HasOne(r => r.Game)
                .WithMany(g => g.Rulebooks)
                .HasForeignKey(r => r.GameId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RulebookChunk>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.Property(c => c.Content)
                .IsRequired();

            entity.Property(c => c.PageNumber)
                .IsRequired();

            entity.Property(c => c.ChunkIndex)
                .IsRequired();
            
            entity.Property(c => c.Embedding).HasColumnType("vector(768)");

            // Rulebook -> RulebookChunks (one-to-many)
            entity.HasOne(c => c.Rulebook)
                .WithMany(r => r.Chunks)
                .HasForeignKey(c => c.RulebookId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            // Efficient retrieval and ordering of chunks
            entity.HasIndex(c => new
            {
                c.RulebookId,
                c.ChunkIndex
            }).IsUnique();
        });

    }
}