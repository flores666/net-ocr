using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using TextExtractor.Core.Extractor.Models;

namespace TextExtractor.Core.Extractor.Handlers;

public sealed class DocxTextExtractor : ITextExtractor
{
    private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".docx"
    };

    public bool CanHandle(DocumentFile document) => SupportedExtensions.Contains(document.Extension);

    public Task<string> ExtractAsync(DocumentFile document, CancellationToken cancellationToken)
    {
        using var wordDoc = WordprocessingDocument.Open(document.StoredPath, false);
        var body = wordDoc.MainDocumentPart?.Document.Body;

        if (body is null)
        {
            return Task.FromResult(string.Empty);
        }

        var text = string.Join(Environment.NewLine, body.Descendants<Text>().Select(node => node.Text));
        return Task.FromResult(text);
    }
}
