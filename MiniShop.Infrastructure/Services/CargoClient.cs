using System.Net.Http.Json;
using MiniShop.Application.Dtos;
using MiniShop.Application.Interfaces;

namespace MiniShop.Infrastructure.Services;

public class CargoClient(HttpClient httpClient) : ICargoClient
{
    public async Task<string> CreateShipmentAsync(ShipmentRequest request, CancellationToken ct)
    {
        // Fabrikadan gelen httpClient: BaseAddress ve Timeout zaten ayarlı
        var response = await httpClient.PostAsJsonAsync("fake-cargo/shipments", request, ct);

        response.EnsureSuccessStatusCode();   // 2xx değilse HttpRequestException (durum kodu içinde)

        var body = await response.Content.ReadFromJsonAsync<ShipmentResponse>(ct);
        return body!.TrackingNumber;
    }
}

public record ShipmentResponse(string TrackingNumber);