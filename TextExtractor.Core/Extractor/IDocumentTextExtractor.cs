using TextExtractor.Core.Extractor.Models;

namespace TextExtractor.Core.Extractor;

public interface IDocumentTextExtractor
{
    Task<string> ExtractAsync(DocumentFile document, CancellationToken cancellationToken);
}
