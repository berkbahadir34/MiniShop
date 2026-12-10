
using FluentValidation.TestHelper;
using MiniShop.Application.Features.Orders.Commands.CreateOrder;


namespace MiniShop.UnitTests.Application;

public class CreateOrderCommandValidatorTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(101)]
    public void Validate_InvalidQuantity_HasError(int quantity)
    {
        // Arrange
        var validator = new CreateOrderCommandValidator();
        var command = new CreateOrderCommand(Guid.NewGuid(), quantity);

        // Act
        var result = validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Quantity);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(50)]
    [InlineData(100)]
    public void Validate_ValidQuantity_HasNoError(int quantity)
    {

        // Arrange
        var validator = new CreateOrderCommandValidator();
        var command = new CreateOrderCommand(Guid.NewGuid(), quantity);

        // Act
        var result = validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Quantity);     

    }

    [Fact]
    public void Validate_EmptyProductId_HasError()
    {
        // Arrange
        var validator = new CreateOrderCommandValidator();
        var command = new CreateOrderCommand(Guid.Empty, 1);

        // Act
        var result = validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.ProductId)
        .WithErrorMessage("Ürün Zorunludur.");
    }
}

