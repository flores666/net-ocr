namespace NetOcr.Models;

public sealed record ExtractedTextResponse(
    string DocumentId,
    string FileName,
    string ContentType,
    long Size,
    string Text);
