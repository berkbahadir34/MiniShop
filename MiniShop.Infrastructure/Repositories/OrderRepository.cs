using MiniShop.Application.Dtos;
using MiniShop.Application.Interfaces;
using MiniShop.Domain.Entities;
using MiniShop.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace MiniShop.Infrastructure.Repositories;

public class OrderRepository(AppDbContext db) : IOrderRepository
{
    public void Add(Order order)
    {
        db.Orders.Add(order);
    }

    public async Task<IReadOnlyList<OrderListItemResponse>> GetAllAsync(CancellationToken ct = default)
    {
        return await db.Orders.AsNoTracking().OrderByDescending(o => o.CreatedAt).Select(o => new OrderListItemResponse(
           o.Id,
           o.Product.Name,
           o.Quantity,
           o.TotalPrice,
           o.CreatedAt
           )).ToListAsync(ct);
    }
}

