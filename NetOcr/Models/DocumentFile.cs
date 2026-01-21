namespace NetOcr.Models;

public sealed record DocumentFile(
    string DocumentId,
    string OriginalFileName,
    string ContentType,
    string Extension,
    long Size,
    string StoredPath);
