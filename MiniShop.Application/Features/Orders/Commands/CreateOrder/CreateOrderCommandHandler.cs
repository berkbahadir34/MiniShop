using MediatR;
using Microsoft.Extensions.Logging;
using MiniShop.Application.Dtos;
using MiniShop.Application.Exceptions;
using MiniShop.Application.Interfaces;
using MiniShop.Domain.Entities;


namespace MiniShop.Application.Features.Orders.Commands.CreateOrder;

public class CreateOrderCommandHandler(IProductService productService,
                      ICargoClient cargoClient,
                      ILogger<CreateOrderCommandHandler> logger,
                      IOrderRepository orders,
                      IUnitOfWork uow) : IRequestHandler<CreateOrderCommand, Order>
{
    public async Task<Order> Handle(CreateOrderCommand request, CancellationToken ct)
    {
        await uow.BeginTransactionAsync(ct);
        Order order;
        try
        {
            await productService.DecreaseStockAsync(request.ProductId, request.Quantity);

            var product = await productService.GetByIdAsync(request.ProductId)
        ?? throw new NotFoundException($"{request.ProductId} Id'li ürün bulunamadı.");

            order = new Order
            {
                Id = Guid.NewGuid(),
                ProductId = product.Id,
                Quantity = request.Quantity,
                UnitPrice = product.Price,
                TotalPrice = product.Price * request.Quantity,
                CreatedAt = DateTime.UtcNow
            };

            orders.Add(order);
            await uow.SaveChangesAsync(ct);
            await uow.CommitAsync(ct);
        }
        catch
        {
            await uow.RollbackAsync(ct);
            throw;
        }

        // ✍️ 4: Kargoyu çağır. Kargo çökse bile SİPARİŞ BOZULMAMALI:
        try
        {
            order.TrackingNumber = await cargoClient.CreateShipmentAsync(
                new ShipmentRequest(order.Id, order.ProductId, order.Quantity), ct);

            await uow.SaveChangesAsync(ct);

            logger.LogInformation("Kargo oluşturuldu. Sipariş: {OrderId}, Takip: {Tracking}", order.Id, order.TrackingNumber);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Kargo bildirilemedi. Sipariş: {OrderId}", order.Id);
        }


        return order;
    }
}
