using TextExtractor.Api.Models;
using TextExtractor.Core.Extractor;
using TextExtractor.Core.Store;

namespace TextExtractor.Api.Services;

public interface IDocumentProcessingService
{
    Task<ApiResponse> ProcessAsync(IFormFile file, CancellationToken cancellationToken);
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

    public async Task<ApiResponse> ProcessAsync(IFormFile file, CancellationToken cancellationToken)
    {
        _logger.LogDebug("Started processing document {Name}", file.FileName);

        try
        {
            if (file.Length == 0)
            {
                _logger.LogDebug("File {Name} is empty, responding with error", file.FileName);

                return ApiResponse.WithMessage("Uploaded file is empty");
            }

            await using var stream = file.OpenReadStream();

            var cmd = new UploadFile(
                stream,
                file.FileName,
                file.ContentType ?? "application/octet-stream",
                file.Length
            );
            
            var stored = await _store.SaveAsync(cmd, cancellationToken);
            _logger.LogInformation("Processing document {DocumentId} ({Extension})", stored.DocumentId, stored.Extension);

            var text = await _extractor.ExtractAsync(stored, cancellationToken);

            _logger.LogDebug("Completed processing document {Name}", file.FileName);
            
            return ApiResponse.WithMessage("Success",
                new ExtractedTextResponse(
                    stored.DocumentId,
                    stored.OriginalFileName,
                    stored.ContentType,
                    stored.Size,
                    text), true);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error while processing document {DocumentId}", file.FileName);
        }

        return ApiResponse.WithMessage("Error while processing document");
    }
}