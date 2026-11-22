using Microsoft.Extensions.Options;
using MiniShop.Application.Options;
using MiniShop.Application.Interfaces;
using Microsoft.Extensions.Logging;


namespace MiniShop.Application.Services;

public class StockReportService(IProductService productService,
                                ILogger<StockReportService> logger,
                                IOptionsSnapshot<StockSettings> options) : IStockReportService
{
    public async Task LogLowStockAsync()
    {

        var lowStockProducts = await productService.GetLowStockAsync(options.Value.LowStockThreshold); // 2) sonra filtrele

        foreach (var product in lowStockProducts)
        {
            logger.LogWarning("Stok azaldı: {Name} - kalan {Stock}", product.Name, product.Stock);
        }
    }
}