using TextExtractor.Core.Extractor.Models;

namespace TextExtractor.Core.Extractor.Handlers;

public sealed class TextFileExtractor : ITextExtractor
{
    private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".txt"
    };

    public bool CanHandle(DocumentFile document) => SupportedExtensions.Contains(document.Extension);

    public async Task<string> ExtractAsync(DocumentFile document, CancellationToken cancellationToken)
    {
        await using var stream = File.OpenRead(document.StoredPath);
        using var reader = new StreamReader(stream, leaveOpen: false);
        return await reader.ReadToEndAsync(cancellationToken);
    }
}
