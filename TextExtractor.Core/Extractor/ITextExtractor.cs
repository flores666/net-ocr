using TextExtractor.Core.Extractor.Models;

namespace TextExtractor.Core.Extractor;

public interface ITextExtractor
{
    bool CanHandle(DocumentFile document);
    Task<string> ExtractAsync(DocumentFile document, CancellationToken cancellationToken);
}
