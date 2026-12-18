
using Microsoft.EntityFrameworkCore;

using Pgvector;

using RulebookBuddy.Api.Data;
using RulebookBuddy.Api.Models;

namespace RulebookBuddy.Api.Services;

public class RulebookProcessingService
{
    private const int EmbeddingDimensions = 768;

    private readonly RulebookBuddyDbContext _db;
    private readonly RulebookStorageService _storage;
    private readonly PdfTextExtractionService _extractionService;
    private readonly RulebookChunkingService _chunkingService;
    private readonly IEmbeddingService _embeddingService;
    private readonly ILogger<RulebookProcessingService> _logger;

    public RulebookProcessingService(
        RulebookBuddyDbContext db,
        RulebookStorageService storage,
        PdfTextExtractionService extractionService,
        RulebookChunkingService chunkingService,
        IEmbeddingService embeddingService,
        ILogger<RulebookProcessingService> logger)
    {
        _db = db;
        _storage = storage;
        _extractionService = extractionService;
        _chunkingService = chunkingService;
        _embeddingService = embeddingService;
        _logger = logger;
    }

    public async Task<RulebookProcessingResult> ProcessAsync(
        Guid rulebookId,
        CancellationToken cancellationToken = default)
    {
        // Retrieve the rulebook.
        var rulebook = await _db.Rulebooks
            .FirstOrDefaultAsync(
                r => r.Id == rulebookId,
                cancellationToken
            );

        if (rulebook is null)
        {
            throw new KeyNotFoundException("Rulebook not found.");
        }

        // Resolve the stored PDF path.
        var physicalPath = _storage.GetPhysicalPath(
            rulebook.FilePath
        );

        if (!File.Exists(physicalPath))
        {
            throw new FileNotFoundException(
                "Stored rulebook file was not found.",
                physicalPath
            );
        }

        // Extract text from the PDF.
        var extractedPages = _extractionService.ExtractPages(
            physicalPath
        );

        // Generate chunks from the extracted pages.
        var generatedChunks = _chunkingService.CreateChunks(
            extractedPages
        );

        if (generatedChunks.Count == 0)
        {
            throw new InvalidOperationException(
                "No extractable text was found in the rulebook."
            );
        }

        // Generate embeddings for every chunk.
        var chunks = new List<RulebookChunk>();

        foreach (var generatedChunk in generatedChunks)
        {
            var embedding = await _embeddingService.GenerateEmbeddingAsync(
                generatedChunk.Content,
                cancellationToken
            );

            if (embedding.Length != EmbeddingDimensions)
            {
                throw new InvalidOperationException(
                    $"Expected {EmbeddingDimensions} embedding dimensions, " +
                    $"but received {embedding.Length}."
                );
            }

            chunks.Add(new RulebookChunk
            {
                Id = Guid.NewGuid(),
                RulebookId = rulebookId,
                Content = generatedChunk.Content,
                PageNumber = generatedChunk.PageNumber,
                ChunkIndex = generatedChunk.ChunkIndex,
                Embedding = new Vector(embedding)
            });
        }

        // Replace previously generated chunks.
        var existingChunks = await _db.RulebookChunks
            .Where(c => c.RulebookId == rulebookId)
            .ToListAsync(cancellationToken);

        _db.RulebookChunks.RemoveRange(existingChunks);
        _db.RulebookChunks.AddRange(chunks);

        // Persist the chunks and their embeddings.
        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Processed rulebook {RulebookId}: {PageCount} pages, " +
            "{ChunkCount} chunks with embeddings",
            rulebookId,
            extractedPages.Count,
            chunks.Count
        );

        return new RulebookProcessingResult(
            extractedPages.Count,
            chunks.Count,
            EmbeddingDimensions
        );
    }
}

public record RulebookProcessingResult(
    int TotalPages,
    int TotalChunks,
    int EmbeddingDimensions
);
