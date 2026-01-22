using System.Text;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using TextExtractor.Middleware;
using TextExtractor.Models;
using TextExtractor.Options;
using TextExtractor.Services;
using TextExtractor.Services.Extractors;

Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<StorageOptions>(builder.Configuration.GetSection("Storage"));
builder.Services.Configure<OcrOptions>(builder.Configuration.GetSection("Ocr"));

builder.Services.AddSingleton<IDocumentStore, FileDocumentLocalStore>();
builder.Services.AddSingleton<IImageOcrEngine, TesseractOcrEngine>();

builder.Services.AddSingleton<ITextExtractor, TextFileExtractor>();
builder.Services.AddSingleton<ITextExtractor, DocTextExtractor>();
builder.Services.AddSingleton<ITextExtractor, DocxTextExtractor>();
builder.Services.AddSingleton<ITextExtractor, OdtTextExtractor>();
builder.Services.AddSingleton<ITextExtractor, PdfTextExtractor>();
builder.Services.AddSingleton<ITextExtractor, ImageOcrExtractor>();

builder.Services.AddSingleton<IDocumentTextExtractor, CompositeTextExtractor>();
builder.Services.AddSingleton<IDocumentProcessingService, DocumentProcessingService>();

builder.Services.AddTransient<RequestsLoggingMiddleware>();

// todo состояие в бд 
// todo background worker для проверки неудач, retries, dead letter queue

builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 100 * 1024 * 1024; // todo в конфиг
});

var app = builder.Build();

app.UseMiddleware<RequestsLoggingMiddleware>();

app.UseExceptionHandler(appBuilder =>
{
    appBuilder.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await context.Response.WriteAsJsonAsync(ApiResponse.WithMessage("Internal server error"));
    });
});

app.MapPost("/extract", async (
    [FromForm] IFormFile file,
    [FromServices] IDocumentProcessingService service,
    CancellationToken cancellationToken) =>
{
    if (file is null || file.Length == 0)
    {
        return Results.BadRequest(ApiResponse.WithMessage("File is required"));
    }

    var result = await service.ProcessAsync(file, cancellationToken);
    if (result.IsSuccess) return Results.Ok(result);

    return Results.Json(result, statusCode: StatusCodes.Status500InternalServerError);
}).DisableAntiforgery();

app.Run();