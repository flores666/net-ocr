using NetOcr.Models;

namespace NetOcr.Services;

public interface ITextExtractor
{
    bool CanHandle(DocumentFile document);
    Task<string> ExtractAsync(DocumentFile document, CancellationToken cancellationToken);
}
