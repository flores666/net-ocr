namespace TextExtractor.Core.Extractor.Models;

public sealed record DocumentFile(
    Guid DocumentId,
    string OriginalFileName,
    string ContentType,
    string Extension,
    long Size,
    string StoredPath);
