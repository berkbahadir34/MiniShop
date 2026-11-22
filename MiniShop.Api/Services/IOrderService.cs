using MiniShop.Api.Dtos;
using MiniShop.Domain.Entities;

namespace MiniShop.Api.Services;

public interface IOrderService
{
    Task<Order> CreateAsync(CreateOrderRequest request, CancellationToken ct);
    Task<IReadOnlyList<OrderListItemResponse>> GetAllAsync(CancellationToken ct);
}

