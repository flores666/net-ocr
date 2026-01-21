using Microsoft.AspNetCore.Http.Features;
using NetOcr.Options;
using NetOcr.Services;
using NetOcr.Services.Extractors;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<StorageOptions>(builder.Configuration.GetSection("Storage"));
builder.Services.Configure<OcrOptions>(builder.Configuration.GetSection("Ocr"));

builder.Services.AddSingleton<IClock, SystemClock>();
builder.Services.AddSingleton<IDocumentStore, FileDocumentStore>();
builder.Services.AddSingleton<IImageOcrEngine, TesseractOcrEngine>();

builder.Services.AddSingleton<ITextExtractor, TextFileExtractor>();
builder.Services.AddSingleton<ITextExtractor, DocTextExtractor>();
builder.Services.AddSingleton<ITextExtractor, DocxTextExtractor>();
builder.Services.AddSingleton<ITextExtractor, OdtTextExtractor>();
builder.Services.AddSingleton<ITextExtractor, PdfTextExtractor>();
builder.Services.AddSingleton<ITextExtractor, ImageOcrExtractor>();

builder.Services.AddSingleton<IDocumentTextExtractor, CompositeTextExtractor>();
builder.Services.AddSingleton<IDocumentProcessingService, DocumentProcessingService>();

builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 100 * 1024 * 1024;
});

var app = builder.Build();

app.UseExceptionHandler(appBuilder =>
{
    appBuilder.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await context.Response.WriteAsJsonAsync(new
        {
            error = "Document processing failed."
        });
    });
});

app.MapPost("/extract", async (
    IFormFile file,
    IDocumentProcessingService service,
    CancellationToken cancellationToken) =>
{
    if (file is null || file.Length == 0)
    {
        return Results.BadRequest(new { error = "File is required." });
    }

    var result = await service.ProcessAsync(file, cancellationToken);
    return Results.Ok(result);
});

app.Run();
