
namespace RulebookBuddy.Api.Services;

public class RulebookChunkingService
{
    private const int ChunkSize = 500;
    private const int ChunkOverlap = 75;

    public IReadOnlyList<GeneratedRulebookChunk> CreateChunks(
        IReadOnlyList<ExtractedPdfPage> pages)
    {
        var chunks = new List<GeneratedRulebookChunk>();

        int chunkIndex = 0;

        foreach (var page in pages)
        {
            if (string.IsNullOrWhiteSpace(page.Text))
            {
                continue;
            }

            // Split the page into individual words.
            var words = page.Text.Split(
                (char[]?)null,
                StringSplitOptions.RemoveEmptyEntries
            );

            // Generate chunks from the current page.
            for (int start = 0;
                 start < words.Length;
                 start += ChunkSize - ChunkOverlap)
            {
                int wordCount = Math.Min(
                    ChunkSize,
                    words.Length - start
                );

                var content = string.Join(
                    " ",
                    words.Skip(start).Take(wordCount)
                );

                chunks.Add(new GeneratedRulebookChunk
                {
                    Content = content,
                    PageNumber = page.PageNumber,
                    ChunkIndex = chunkIndex++
                });

                // Stop when we've reached the end of the page.
                if (start + wordCount >= words.Length)
                {
                    break;
                }
            }
        }

        return chunks;
    }
}

public class GeneratedRulebookChunk
{
    public string Content { get; set; } = string.Empty;

    public int PageNumber { get; set; }

    public int ChunkIndex { get; set; }
}
