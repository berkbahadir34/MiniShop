using MiniShop.Application.Dtos;

namespace MiniShop.Application.Interfaces;

public interface ICargoClient
{
    Task<string> CreateShipmentAsync(ShipmentRequest request, CancellationToken ct);  // takip no döner
}