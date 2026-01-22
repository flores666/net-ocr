namespace TextExtractor.Api.Models;

public sealed class ExtractedTextResponse
{
    public Guid DocumentId { get; private set; }
    public string FileName { get; private set; }
    public string ContentType { get; private set; }
    public long Size { get; private set; }
    public string Text { get; private set; }

    public ExtractedTextResponse(Guid documentId, string fileName, string contentType, long size, string text)
    {
        DocumentId = documentId;
        FileName = fileName;
        ContentType = contentType;
        Size = size;
        Text = text;
    }
}