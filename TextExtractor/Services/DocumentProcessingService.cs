using TextExtractor.Models;

namespace TextExtractor.Services;

public interface IDocumentProcessingService
{
    Task<ExtractedTextResponse> ProcessAsync(IFormFile file, CancellationToken cancellationToken);
}

public sealed class DocumentProcessingService : IDocumentProcessingService
{
    private readonly IDocumentStore _store;
    private readonly IDocumentTextExtractor _extractor;
    private readonly ILogger<DocumentProcessingService> _logger;

    public DocumentProcessingService(
        IDocumentStore store,
        IDocumentTextExtractor extractor,
        ILogger<DocumentProcessingService> logger)
    {
        _store = store;
        _extractor = extractor;
        _logger = logger;
    }

    public async Task<ExtractedTextResponse> ProcessAsync(IFormFile file, CancellationToken cancellationToken)
    {
        if (file.Length == 0)
        {
            throw new InvalidOperationException("Uploaded document is empty.");
        }

        var stored = await _store.SaveAsync(file, cancellationToken);
        _logger.LogInformation("Processing document {DocumentId} ({Extension})", stored.DocumentId, stored.Extension);

        var text = await _extractor.ExtractAsync(stored, cancellationToken);

        return new ExtractedTextResponse(
            stored.DocumentId,
            stored.OriginalFileName,
            stored.ContentType,
            stored.Size,
            text);
    }
}
