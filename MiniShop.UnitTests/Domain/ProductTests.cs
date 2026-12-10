using MiniShop.Domain.Entities;
using MiniShop.Domain.Exceptions;


namespace MiniShop.UnitTests.Domain
{
    public class ProductTests
    {
        [Fact]
        public void DecreaseStock_ValidQuantity_ReducesStock()
        {
            // Arrange
            var product = new Product("MousePad", 250.5m, 10, "Siyah");

            // Act
            product.DecreaseStock(3);

            // Assert
            Assert.Equal(7, product.Stock);
        }

        [Fact]
        public void DecreaseStock_InsufficientStock_ThrowsInsufficientStockException()
        {
            // Arrange
            var product = new Product("MousePad", 250.5m, 10, "Siyah");

            // Act & Assert
            Assert.Throws<InsufficientStockException>(() => product.DecreaseStock(15));

            // Assert
            Assert.Equal(10, product.Stock);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-100)]
        public void DecreaseStock_InvalidQuantity_ThrowsArgumentOutOfRangeException(int quantity)
        {
            // Arrange
            var product = new Product("MousePad", 250.5m, 10, "Siyah");

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => product.DecreaseStock(quantity));

        }


        [Theory]
        [InlineData(-1)]
        [InlineData(-50)]
        public void Constructor_NegativeStock_ThrowsArgumentOutOfRangeException(int stock)
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Product("MousePad", 250.5m, stock, "Siyah"));

        }
    }
}
