using NetOcr.Models;
// using NPOI.HWPF;

namespace NetOcr.Services.Extractors;

public sealed class DocTextExtractor : ITextExtractor
{
    private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".doc"
    };

    // public bool CanHandle(DocumentFile document) => SupportedExtensions.Contains(document.Extension);
    public bool CanHandle(DocumentFile document) => false;

    public Task<string> ExtractAsync(DocumentFile document, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
        // using var stream = File.OpenRead(document.StoredPath);
        // using var doc = new HWPFDocument(stream);
        // var text = doc.GetRange().Text;
        // return Task.FromResult(text);
    }
}
