using Microsoft.Extensions.Options;
using NetOcr.Options;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using TesseractOCR;
using TesseractOCR.Enums;
using TesseractOCR.Pix;

namespace NetOcr.Services;

public sealed class TesseractOcrEngine : IImageOcrEngine
{
    private readonly OcrOptions _options;
    private readonly ILogger<TesseractOcrEngine> _logger;

    public TesseractOcrEngine(IOptions<OcrOptions> options, ILogger<TesseractOcrEngine> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public async Task<string> ReadAsync(Stream imageStream, CancellationToken cancellationToken)
    {
        if (!Directory.Exists(_options.DataPath))
        {
            throw new DirectoryNotFoundException($"Tesseract data path not found: {_options.DataPath}");
        }

        await using var buffer = new MemoryStream();
        await imageStream.CopyToAsync(buffer, cancellationToken);
        buffer.Position = 0;

        using var image = await Image.LoadAsync<Rgba32>(buffer, cancellationToken);
        using var pix = PixConverter.ToPix(image);
        using var engine = new Engine(_options.DataPath, _options.Language, EngineMode.Default);
        using var page = engine.Process(pix);

        var text = page.Text ?? string.Empty;
        _logger.LogInformation("OCR extracted {Length} characters", text.Length);

        return text;
    }
}
