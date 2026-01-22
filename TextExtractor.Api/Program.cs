using System.Text;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using TextExtractor.Api.Middleware;
using TextExtractor.Api.Models;
using TextExtractor.Api.Services;
using TextExtractor.Core;

Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

var builder = WebApplication.CreateBuilder(args);

builder.Services.RegisterExtractor(builder.Configuration.GetSection("Ocr"));
builder.Services.RegisterStore(builder.Configuration.GetSection("Storage"));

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