using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetOcr.Data;
using NetOcr.Models;
using NetOcr.Options;
using NetOcr.Services;
using NetOcr.Services.Extractors;
using NetOcr.Services.Imports;
using StackExchange.Redis;

Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<StorageOptions>(builder.Configuration.GetSection("Storage"));
builder.Services.Configure<OcrOptions>(builder.Configuration.GetSection("Ocr"));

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

builder.Services.AddDbContext<AppDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("Default");
    options.UseNpgsql(connectionString);
});

builder.Services.AddSingleton<IConnectionMultiplexer>(_ =>
    ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379"));
builder.Services.AddSingleton<IFunctionAggregationCache, FunctionAggregationCache>();
builder.Services.AddScoped<IExcelImportService, ExcelImportService>();

// todo состояие в бд 
// todo background worker для проверки неудач, retries, dead letter queue

builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 100 * 1024 * 1024; // todo в конфиг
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
    [FromForm] IFormFile file,
    [FromServices] IDocumentProcessingService service,
    CancellationToken cancellationToken) =>
{
    if (file is null || file.Length == 0)
    {
        return Results.BadRequest(new { error = "File is required." });
    }

    var result = await service.ProcessAsync(file, cancellationToken);
    return Results.Ok(result);
}).DisableAntiforgery();

app.MapPost("/imports", async (
    [FromForm] IFormFile file,
    [FromServices] IExcelImportService importService,
    CancellationToken cancellationToken) =>
{
    if (file is null || file.Length == 0)
    {
        return Results.BadRequest(new { error = "File is required." });
    }

    var extension = Path.GetExtension(file.FileName);
    if (!string.Equals(extension, ".xlsx", StringComparison.OrdinalIgnoreCase)
        && !string.Equals(extension, ".xls", StringComparison.OrdinalIgnoreCase))
    {
        return Results.BadRequest(new { error = "Only .xlsx or .xls files are supported." });
    }

    var job = await importService.ImportAsync(file, cancellationToken);
    return Results.Accepted($"/imports/{job.Id}", new
    {
        job.Id,
        job.Status,
        job.FileName,
        job.CreatedAt,
        job.CompletedAt
    });
}).DisableAntiforgery();

app.MapGet("/imports/{importId:guid}", async (
    Guid importId,
    [FromServices] AppDbContext dbContext,
    CancellationToken cancellationToken) =>
{
    var job = await dbContext.ImportJobs
        .AsNoTracking()
        .FirstOrDefaultAsync(j => j.Id == importId, cancellationToken);

    return job is null
        ? Results.NotFound(new { error = "Import job not found." })
        : Results.Ok(new
        {
            job.Id,
            job.Status,
            job.FileName,
            job.CreatedAt,
            job.CompletedAt,
            job.ErrorMessage
        });
});

app.MapGet("/imports/{importId:guid}/rows", async (
    Guid importId,
    [FromServices] AppDbContext dbContext,
    CancellationToken cancellationToken) =>
{
    var jobExists = await dbContext.ImportJobs
        .AsNoTracking()
        .AnyAsync(j => j.Id == importId, cancellationToken);

    if (!jobExists)
    {
        return Results.NotFound(new { error = "Import job not found." });
    }

    var rows = await dbContext.FunctionRows
        .AsNoTracking()
        .Where(row => row.ImportJobId == importId)
        .Select(row => row.DataJson)
        .ToListAsync(cancellationToken);

    var payload = rows
        .Select(row => JsonSerializer.Deserialize<Dictionary<string, string?>>(row)
            ?? new Dictionary<string, string?>())
        .ToList();

    return Results.Ok(new
    {
        ImportId = importId,
        Rows = payload
    });
});

app.Run();
