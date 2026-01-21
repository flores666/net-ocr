using System.Globalization;
using Microsoft.Extensions.Options;
using NetOcr.Models;
using NetOcr.Options;

namespace NetOcr.Services;

public sealed class FileDocumentStore : IDocumentStore
{
    private readonly StorageOptions _options;
    private readonly IClock _clock;
    private readonly ILogger<FileDocumentStore> _logger;

    public FileDocumentStore(
        IOptions<StorageOptions> options,
        IClock clock,
        ILogger<FileDocumentStore> logger)
    {
        _options = options.Value;
        _clock = clock;
        _logger = logger;
    }

    public async Task<DocumentFile> SaveAsync(IFormFile file, CancellationToken cancellationToken)
    {
        var documentId = Guid.NewGuid().ToString("N", CultureInfo.InvariantCulture);
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var fileName = $"{documentId}{extension}";
        var dateFolder = _clock.UtcNow.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);
        var rootPath = Path.GetFullPath(_options.RootPath);
        var targetFolder = Path.Combine(rootPath, dateFolder);

        Directory.CreateDirectory(targetFolder);

        var tempPath = Path.Combine(targetFolder, $"{fileName}.tmp");
        var finalPath = Path.Combine(targetFolder, fileName);

        await using (var stream = File.Create(tempPath))
        {
            await file.CopyToAsync(stream, cancellationToken);
        }

        File.Move(tempPath, finalPath);

        _logger.LogInformation("Stored document {DocumentId} at {Path}", documentId, finalPath);

        return new DocumentFile(
            documentId,
            file.FileName,
            file.ContentType,
            extension,
            file.Length,
            finalPath);
    }
}
