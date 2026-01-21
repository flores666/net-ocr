using TextExtractor.Models;

namespace TextExtractor.Services;

public interface IDocumentStore
{
    Task<DocumentFile> SaveAsync(IFormFile file, CancellationToken cancellationToken);
}
