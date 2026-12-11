using Microsoft.Extensions.Logging.Abstractions;
using MiniShop.Application.Dtos;
using MiniShop.Application.Features.Orders.Commands.CreateOrder;
using MiniShop.Application.Interfaces;
using MiniShop.Domain.Entities;
using MiniShop.Domain.Exceptions;
using Moq;



namespace MiniShop.UnitTests.Application;

public class CreateOrderCommandHandlerTests
{
    [Fact]
    public async Task Handle_CargoApiFails_OrderIsStillSaved()
    {
        //Arrange
        var cargoClient = new Mock<ICargoClient>();
        var productService = new Mock<IProductService>();
        var orderRepository = new Mock<IOrderRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        var product = new Product("MousePad", 250.5m, 10, "Siyah");
        var productId = product.Id;
        productService.Setup(x => x.GetByIdAsync(productId)).ReturnsAsync(product);

        cargoClient.Setup(x => x.CreateShipmentAsync(It.IsAny<ShipmentRequest>(), It.IsAny<CancellationToken>()))
                   .ThrowsAsync(new HttpRequestException("Kargo servisi çöktü"));

        var handler =  new CreateOrderCommandHandler(productService.Object, cargoClient.Object,
           NullLogger<CreateOrderCommandHandler>.Instance, orderRepository.Object, unitOfWork.Object);

        var command = new CreateOrderCommand(productId, 2);
        // Act
        var order = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(order);
        Assert.Null(order.TrackingNumber);

        orderRepository.Verify(x => x.Add(It.IsAny<Order>()), Times.Once);
        unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(x => x.RollbackAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_InsufficientStock_RollsBackAndThrows()
    {
        // Arrange
        var cargoClient = new Mock<ICargoClient>();
        var productService = new Mock<IProductService>();
        var orderRepository = new Mock<IOrderRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        var productId = Guid.NewGuid();

        productService.Setup(x => x.DecreaseStockAsync(productId, It.IsAny<int>()))
                      .ThrowsAsync(new InsufficientStockException("Yeterli stok yok."));

        var handler = new CreateOrderCommandHandler(productService.Object, cargoClient.Object,
            NullLogger<CreateOrderCommandHandler>.Instance, orderRepository.Object, unitOfWork.Object);

        var command = new CreateOrderCommand(productId, 2);

        // Act & Assert
        await Assert.ThrowsAsync<InsufficientStockException>(() => handler.Handle(command, CancellationToken.None));

        unitOfWork.Verify(x => x.RollbackAsync(It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
        orderRepository.Verify(x => x.Add(It.IsAny<Order>()), Times.Never);
        cargoClient.Verify(x => x.CreateShipmentAsync(It.IsAny<ShipmentRequest>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}

