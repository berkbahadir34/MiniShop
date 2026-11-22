using MiniShop.Application.Dtos;
using MiniShop.Domain.Entities;

namespace MiniShop.Application.Interfaces;

public interface IOrderService
{
    Task<Order> CreateAsync(CreateOrderRequest request, CancellationToken ct);
    Task<IReadOnlyList<OrderListItemResponse>> GetAllAsync(CancellationToken ct);
}

