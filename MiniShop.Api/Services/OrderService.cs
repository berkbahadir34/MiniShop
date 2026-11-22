using Microsoft.EntityFrameworkCore;
using MiniShop.Infrastructure.Data;
using MiniShop.Application.Dtos;
using MiniShop.Domain.Entities;
using MiniShop.Application.Exceptions;

namespace MiniShop.Api.Services;

public class OrderService(IProductService productService,
                          ICargoClient cargoClient,
                          ILogger<OrderService> logger,
                          AppDbContext db) : IOrderService
{
    public async Task<Order> CreateAsync(CreateOrderRequest request, CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        await productService.DecreaseStockAsync(request.ProductId, request.Quantity);

        var product = await productService.GetByIdAsync(request.ProductId)
    ?? throw new NotFoundException($"{request.ProductId} Id'li ürün bulunamadı.");

        var order =  new Order
        {
            Id = Guid.NewGuid(),
            ProductId = product.Id,
            Quantity = request.Quantity,
            UnitPrice = product.Price,
            TotalPrice = product.Price * request.Quantity,
            CreatedAt = DateTime.UtcNow
        };

        db.Orders.Add(order);
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        // ✍️ 4: Kargoyu çağır. Kargo çökse bile SİPARİŞ BOZULMAMALI:
        try
        {
            order.TrackingNumber = await cargoClient.CreateShipmentAsync(
                new ShipmentRequest(order.Id, order.ProductId, order.Quantity), ct);

            await db.SaveChangesAsync(ct);

            logger.LogInformation("Kargo oluşturuldu. Sipariş: {OrderId}, Takip: {Tracking}", order.Id, order.TrackingNumber);
        }
        catch (Exception ex)
        {
             logger.LogWarning(ex, "Kargo bildirilemedi. Sipariş: {OrderId}", order.Id);
        }

  
        return order;
    }

    public async Task<IReadOnlyList<OrderListItemResponse>> GetAllAsync(CancellationToken ct)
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
