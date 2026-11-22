using System.Diagnostics;

namespace MiniShop.Api.Middlewares;

public class RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            await next(context);
        }
        finally
        {
            stopwatch.Stop();
            logger.LogInformation("{Method} {Path} → {StatusCode} ({ElapsedMs} ms)",
    context.Request.Method, context.Request.Path,
    context.Response.StatusCode, stopwatch.ElapsedMilliseconds);
        }
    }
}

