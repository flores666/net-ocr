using System.Globalization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TextExtractor.Core.Extractor.Models;

namespace TextExtractor.Core.Store;

public sealed class FileDocumentLocalStore : IDocumentStore
{
    private readonly StorageOptions _options;
    private readonly ILogger<FileDocumentLocalStore> _logger;

    public FileDocumentLocalStore(
        IOptions<StorageOptions> options,
        ILogger<FileDocumentLocalStore> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public async Task<DocumentFile> SaveAsync(UploadFile file, CancellationToken cancellationToken)
    {
        _logger.LogDebug("Started saving document to store {Name}", file.FileName);
        
        var documentId = Guid.NewGuid();
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var fileName = $"{documentId.ToString("N", CultureInfo.InvariantCulture)}{extension}";
        var dateFolder = DateTime.UtcNow.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);
        var rootPath = Path.GetFullPath(_options.RootPath);
        var targetFolder = Path.Combine(rootPath, dateFolder);

        Directory.CreateDirectory(targetFolder);
        _logger.LogDebug("Directory for file {Name} created - {Path}", file.FileName, targetFolder);

        var tempPath = Path.Combine(targetFolder, $"{fileName}.tmp");
        var finalPath = Path.Combine(targetFolder, fileName);

        await using (var stream = File.Create(tempPath))
        {
            await file.Content.CopyToAsync(stream, cancellationToken);
        }

        // Нужно для атомарности операции, либо есть готовый файл, либо его нет. Временный можно почистить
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
