using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MiniShop.Application.Dtos;
using MiniShop.Api.Options;

namespace MiniShop.Api.Controllers;

// Dış kargo firmasını TAKLİT eden sahte API. Gerçek projede bu başka bir şirketin sunucusunda olur.
[ApiController]
[Route("fake-cargo")]
public class FakeCargoController(IOptionsMonitor<FakeCargoSettings> options,
                                 ILogger<FakeCargoController> logger) : ControllerBase
{
    [HttpPost("shipments")]
    public async Task<IActionResult> CreateShipment(ShipmentRequest request, CancellationToken ct)
    {
        var settings = options.CurrentValue;   // IOptionsMonitor: appsettings değişince anında güncellenir
        logger.LogInformation("[Sahte Kargo] İstek geldi. Sipariş: {OrderId}", request.OrderId);

        await Task.Delay(settings.DelayMs, ct);                // yavaşlık simülasyonu

        if (Random.Shared.NextDouble() < settings.FailureRate) // bozulma simülasyonu
        {
            logger.LogWarning("[Sahte Kargo] 503 döndü (servis bozuk)");
            return StatusCode(503);                            // 503 = Service Unavailable
        }

        return Ok(new { TrackingNumber = $"MS-{Random.Shared.Next(100000, 999999)}" });
    }
}