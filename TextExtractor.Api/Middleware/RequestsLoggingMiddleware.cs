using System.Diagnostics;

namespace TextExtractor.Api.Middleware;

public class RequestsLoggingMiddleware : IMiddleware
{
    private readonly ILogger<RequestsLoggingMiddleware> _logger;

    public RequestsLoggingMiddleware(ILogger<RequestsLoggingMiddleware> logger)
    {
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var sw = Stopwatch.StartNew();

        var method = context.Request.Method;
        var path = context.Request.Path.Value ?? "";
        var traceId = context.TraceIdentifier;

        _logger.LogInformation("HTTP {Method} {Path} started (TraceId: {TraceId})", method, path, traceId);

        try
        {
            await next(context);
            sw.Stop();

            _logger.LogInformation("HTTP {Method} {Path} finished. Code {StatusCode} in {ElapsedMs} ms (TraceId: {TraceId})", 
                method, path, context.Response.StatusCode, sw.Elapsed.TotalMilliseconds, traceId);
        }
        catch (Exception ex)
        {
            sw.Stop();

            _logger.LogError(ex, "HTTP {Method} {Path} failed in {ElapsedMs} ms (TraceId: {TraceId})",
                method, path, sw.Elapsed.TotalMilliseconds, traceId);

            throw;
        }
    }
}