
using UglyToad.PdfPig;

namespace RulebookBuddy.Api.Services;

public class PdfTextExtractionService
{
    public IReadOnlyList<ExtractedPdfPage> ExtractPages(
        string physicalPath)
    {
        if (string.IsNullOrWhiteSpace(physicalPath))
        {
            throw new ArgumentException(
                "PDF file path cannot be empty.",
                nameof(physicalPath)
            );
        }

        if (!File.Exists(physicalPath))
        {
            throw new FileNotFoundException(
                "PDF file was not found.",
                physicalPath
            );
        }

        var extractedPages = new List<ExtractedPdfPage>();

        using var document = PdfDocument.Open(physicalPath);

        // PDF page numbers start at 1.
        for (int pageNumber = 1;
             pageNumber <= document.NumberOfPages;
             pageNumber++)
        {
            var page = document.GetPage(pageNumber);

            extractedPages.Add(new ExtractedPdfPage
            {
                PageNumber = pageNumber,
                Text = page.Text
            });
        }

        return extractedPages;
    }
}

public class ExtractedPdfPage
{
    public int PageNumber { get; set; }

    public string Text { get; set; } = string.Empty;
}
