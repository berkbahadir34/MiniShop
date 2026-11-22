using Microsoft.Extensions.Options;
using MiniShop.Api.Options;
using MiniShop.Api.Services;

namespace MiniShop.Api.Workers;

public class LowStockWorker(IServiceScopeFactory scopeFactory,
                            IOptionsMonitor<StockSettings> options) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using (var scope = scopeFactory.CreateScope())
            {
                var stockReportService = scope.ServiceProvider.GetRequiredService<IStockReportService>();
                await stockReportService.LogLowStockAsync();
            }
            await Task.Delay(TimeSpan.FromSeconds(options.CurrentValue.CheckIntervalSeconds), stoppingToken);
        }
    }
}

