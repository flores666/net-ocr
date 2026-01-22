using TextExtractor.Core.Extractor.Models;
using UglyToad.PdfPig;

namespace TextExtractor.Core.Extractor.Handlers;

public sealed class PdfTextExtractor : ITextExtractor
{
    private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf"
    };

    public bool CanHandle(DocumentFile document) => SupportedExtensions.Contains(document.Extension);

    public Task<string> ExtractAsync(DocumentFile document, CancellationToken cancellationToken)
    {
        using var pdf = PdfDocument.Open(document.StoredPath);
        var text = string.Join(Environment.NewLine, pdf.GetPages().Select(page => page.Text));
        return Task.FromResult(text);
    }
}
