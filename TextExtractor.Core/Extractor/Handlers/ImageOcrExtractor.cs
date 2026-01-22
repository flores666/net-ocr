using TextExtractor.Core.Extractor.Models;

namespace TextExtractor.Core.Extractor.Handlers;

public sealed class ImageOcrExtractor : ITextExtractor
{
    private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".png",
        ".jpg",
        ".jpeg"
    };

    private readonly IImageOcrEngine _ocrEngine;

    public ImageOcrExtractor(IImageOcrEngine ocrEngine)
    {
        _ocrEngine = ocrEngine;
    }

    public bool CanHandle(DocumentFile document) => SupportedExtensions.Contains(document.Extension);

    public async Task<string> ExtractAsync(DocumentFile document, CancellationToken cancellationToken)
    {
        await using var stream = File.OpenRead(document.StoredPath);
        return await _ocrEngine.ExtractAsync(stream, cancellationToken);
    }
}
