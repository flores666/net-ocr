using NetOcr.Models;

namespace NetOcr.Services;

public interface IDocumentTextExtractor
{
    Task<string> ExtractAsync(DocumentFile document, CancellationToken cancellationToken);
}
