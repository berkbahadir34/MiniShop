namespace MiniShop.Application.Dtos;

public record ShipmentRequest(Guid OrderId, Guid ProductId, int Quantity);