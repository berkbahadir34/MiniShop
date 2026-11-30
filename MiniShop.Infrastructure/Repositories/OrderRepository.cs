using Microsoft.EntityFrameworkCore;
using MiniShop.Application.Dtos;
using MiniShop.Application.Interfaces;
using MiniShop.Domain.Entities;
using MiniShop.Infrastructure.Data;



namespace MiniShop.Infrastructure.Repositories;

public class OrderRepository(AppDbContext db) : IOrderRepository
{
    public void Add(Order order)
    {
        db.Orders.Add(order);
    }

    public async Task<IReadOnlyList<OrderListItemResponse>> GetAllAsync(int page, int pageSize, CancellationToken ct = default)
    {
        return await db.Orders.AsNoTracking().OrderByDescending(o => o.CreatedAt)
            .ThenByDescending(o => o.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(o => new OrderListItemResponse(
           o.Id,
           o.Product.Name,
           o.Quantity,
           o.TotalPrice,
           o.CreatedAt
           )).ToListAsync(ct);
    }
}

