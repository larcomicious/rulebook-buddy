using System.Text;
using Microsoft.AspNetCore.Http;

namespace RulebookBuddy.Api.Services;

public class RulebookStorageService
{
    private readonly string _storageRoot;
    private readonly long _maxFileSizeBytes;

    public RulebookStorageService(
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        var rootPath = configuration["FileStorage:RootPath"]
            ?? "Storage";

        _storageRoot = Path.IsPathRooted(rootPath)
            ? rootPath
            : Path.Combine(environment.ContentRootPath, rootPath);

        _maxFileSizeBytes = configuration.GetValue<long>(
            "FileStorage:MaxFileSizeBytes",
            26214400
        );
    }

    public async Task<string> SaveAsync(
        IFormFile file,
        CancellationToken cancellationToken = default)
    {
        // Basic validation
        if (file.Length == 0)
        {
            throw new ArgumentException("The uploaded file is empty.");
        }

        if (file.Length > _maxFileSizeBytes)
        {
            throw new ArgumentException("The uploaded file exceeds the size limit.");
        }

        if (!Path.GetExtension(file.FileName).Equals(
            ".pdf",
            StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Only PDF files are allowed.");
        }

        // Validate PDF file signature
        byte[] expectedSignature = Encoding.ASCII.GetBytes("%PDF-");
        byte[] fileHeader = new byte[expectedSignature.Length];

        using (var stream = file.OpenReadStream())
        {
            int bytesRead = await stream.ReadAsync(
                fileHeader.AsMemory(0, fileHeader.Length),
                cancellationToken
            );

            if (bytesRead != expectedSignature.Length ||
                !fileHeader.SequenceEqual(expectedSignature))
            {
                throw new ArgumentException("The uploaded file is not a valid PDF file.");
            }
        }

        // Create storage directory
        var rulebooksDirectory = Path.Combine(
            _storageRoot,
            "rulebooks"
        );

        Directory.CreateDirectory(rulebooksDirectory);

        // Generate a unique filename
        var storedFileName = $"{Guid.NewGuid()}.pdf";

        var physicalPath = Path.Combine(
            rulebooksDirectory,
            storedFileName
        );

        // Save file
        await using (var stream = new FileStream(
            physicalPath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 81920,
            useAsync: true))
        {
            await file.CopyToAsync(stream, cancellationToken);
        }

        // Return a relative path for PostgreSQL
        return $"rulebooks/{storedFileName}";
    }

    public string GetPhysicalPath(string relativePath)
    {
        const string expectedPrefix = "rulebooks/";

        // Validate the relative path.
        if (string.IsNullOrWhiteSpace(relativePath) ||
            !relativePath.StartsWith(
                expectedPrefix,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Invalid storage path.");
        }

        var fileName = relativePath[expectedPrefix.Length..];

        // Prevent directory traversal.
        if (string.IsNullOrWhiteSpace(fileName) ||
            fileName.Contains('/') ||
            fileName.Contains('\\') ||
            Path.GetFileName(fileName) != fileName)
        {
            throw new ArgumentException("Invalid storage filename.");
        }

        return Path.Combine(
            _storageRoot,
            "rulebooks",
            fileName
        );
    }

    public void Delete(string relativePath)
    {
        var physicalPath = GetPhysicalPath(relativePath);

        if (File.Exists(physicalPath))
        {
            File.Delete(physicalPath);
        }
    }
}