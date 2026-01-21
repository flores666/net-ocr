using TextExtractor.Models;

namespace TextExtractor.Services;

public interface IDocumentTextExtractor
{
    Task<string> ExtractAsync(DocumentFile document, CancellationToken cancellationToken);
}
