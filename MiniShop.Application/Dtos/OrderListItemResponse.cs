namespace MiniShop.Application.Dtos;

public record OrderListItemResponse(
    Guid Id,
    string ProductName,
    int Quantity,
    decimal TotalPrice,
    DateTime CreatedAt);