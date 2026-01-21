using NetOcr.Models;

namespace NetOcr.Services;

public interface IDocumentStore
{
    Task<DocumentFile> SaveAsync(IFormFile file, CancellationToken cancellationToken);
}
