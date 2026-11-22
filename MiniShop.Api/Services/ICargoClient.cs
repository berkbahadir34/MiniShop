using MiniShop.Api.Dtos;

namespace MiniShop.Api.Services;

public interface ICargoClient
{
    Task<string> CreateShipmentAsync(ShipmentRequest request, CancellationToken ct);  // takip no döner
}