using TextExtractor.Core.Extractor.Models;

namespace TextExtractor.Core.Extractor.Ocr;

public sealed class ImageOcrExtractor : ITextExtractor, IImageTextExtractor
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

    public async Task<string> ExtractAsync(byte[] image, CancellationToken cancellationToken)
    {
        await using var stream = new MemoryStream(image);
        return await _ocrEngine.ExtractAsync(stream, cancellationToken);
    }
}
