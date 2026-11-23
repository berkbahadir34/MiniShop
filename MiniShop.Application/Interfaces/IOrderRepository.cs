using MiniShop.Application.Dtos;
using MiniShop.Domain.Entities;


namespace MiniShop.Application.Interfaces;

public interface IOrderRepository
{
    void Add(Order order);
    Task<IReadOnlyList<OrderListItemResponse>> GetAllAsync(CancellationToken ct = default);
}
