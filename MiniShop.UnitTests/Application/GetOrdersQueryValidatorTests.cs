using FluentValidation.TestHelper;
using MiniShop.Application.Features.Orders.Queries.GetOrders;

namespace MiniShop.UnitTests.Application;

public class GetOrdersQueryValidatorTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validate_InvalidPage_HasError(int page)
    {
        // Arrange
        var validator = new GetOrdersQueryValidator();
        var query = new GetOrdersQuery(Page: page, PageSize: 20);

        // Act
        var result = validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Page);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    public void Validate_ValidPage_HasNoError(int page)
    {
        // Arrange
        var validator = new GetOrdersQueryValidator();
        var query = new GetOrdersQuery(Page: page, PageSize: 20);

        // Act
        var result = validator.TestValidate(query);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Page);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void Validate_InvalidPageSize_HasError(int pageSize)
    {
        // Arrange
        var validator = new GetOrdersQueryValidator();
        var query = new GetOrdersQuery(Page: 1, PageSize: pageSize);

        // Act
        var result = validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.PageSize);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(100)]
    public void Validate_ValidPageSize_HasNoError(int pageSize)
    {
        // Arrange
        var validator = new GetOrdersQueryValidator();
        var query = new GetOrdersQuery(Page: 1, PageSize: pageSize);

        // Act
        var result = validator.TestValidate(query);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.PageSize);
    }
}

