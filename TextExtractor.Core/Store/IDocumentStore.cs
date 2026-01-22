using TextExtractor.Core.Extractor.Models;

namespace TextExtractor.Core.Store;

public interface IDocumentStore
{
    Task<DocumentFile> SaveAsync(UploadFile file, CancellationToken cancellationToken);
}
