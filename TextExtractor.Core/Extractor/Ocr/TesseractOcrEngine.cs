using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TesseractOCR;
using TesseractOCR.Enums;
using Image = TesseractOCR.Pix.Image;

namespace TextExtractor.Core.Extractor.Ocr;

public sealed class TesseractOcrEngine : IImageOcrEngine
{
    private readonly Options _options;
    private readonly ILogger<TesseractOcrEngine> _logger;

    public TesseractOcrEngine(IOptions<Options> options, ILogger<TesseractOcrEngine> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public async Task<string> ExtractAsync(Stream imageStream, CancellationToken cancellationToken)
    {
        if (!Directory.Exists(_options.DataPath))
        {
            throw new DirectoryNotFoundException($"Tesseract data path not found: {_options.DataPath}");
        }

        await using var buffer = new MemoryStream();
        await imageStream.CopyToAsync(buffer, cancellationToken);
        buffer.Position = 0;

        using var image = Image.LoadFromMemory(buffer);
        using var engine = new Engine(_options.DataPath, _options.Language, EngineMode.Default);
        using var page = engine.Process(image);

        var text = page.Text ?? string.Empty;
        _logger.LogInformation("OCR extracted {Length} characters", text.Length);

        return text;
    }
}
