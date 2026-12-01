using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;


namespace MiniShop.Application.Behaviors;

public class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
: IPipelineBehavior<TRequest, TResponse>
where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {

        var requestName = typeof(TRequest).Name;
        logger.LogInformation("{Request} başladı", requestName);
        var sw = Stopwatch.StartNew();
        var response = await next();
        sw.Stop();
        logger.LogInformation("{Request} {ElapsedMs} milisaniyede Bitti", requestName, sw.ElapsedMilliseconds);
        if (sw.ElapsedMilliseconds > 500)
            logger.LogWarning("{Request} {ElapsedMs} ms sürdü, 500 ms sınırını aştı.", requestName, sw.ElapsedMilliseconds);

        return response;
    }
}

