
using MiniShop.Api.Exceptions;
using MiniShop.Api.Models;

namespace MiniShop.Api.Services
{
    public class InMemoryProductService : IProductService
    {
        private readonly List<Product> _products = new();
        private readonly object _lock = new();
        public InMemoryProductService() 
        {
            _products.Add(new Product { Id = Guid.NewGuid(), Name = "Klavye", Price = 750m, Stock = 10, Color = "Beyaz" });
            _products.Add(new Product { Id = Guid.NewGuid(), Name = "Fare", Price = 645m, Stock = 15, Color = "Mavi" });
            _products.Add(new Product { Id = Guid.NewGuid(), Name = "Monitör", Price = 2350m, Stock = 5, Color = "Siyah" });
        } 
        public Product Add(Product product)
        {
            Product newProduct = new Product();

            newProduct.Name = product.Name;
            newProduct.Price = product.Price;
            newProduct.Color = product.Color;
            newProduct.Stock = product.Stock;
            newProduct.Id = Guid.NewGuid();

            lock (_lock)
            {
                _products.Add(newProduct);
            }
                return newProduct;

        }

        public void DecreaseStock(Guid productId, int quantity)
        {
            lock (_lock)
            {
                Product? product = _products.FirstOrDefault(p => p.Id == productId);
                if (product is null)
                    throw new NotFoundException($"{productId} Id'li ürün bulunamadı.");

                if (product.Stock < quantity)
                    throw new InsufficientStockException($"'{product.Name}' için yeterli stok yok. Kalan: {product.Stock}, istenen: {quantity}");

                product.Stock -= quantity; 
            }
        }

        public IReadOnlyList<Product> GetAll()
        {
            lock (_lock)
            {
                return _products.ToList();
            }
        }

        public Product? GetById(Guid id)
        {
            lock(_lock)
            {
                Product? product = _products.FirstOrDefault(p => p.Id == id);
                return product;
            }
          
        }
    }
}
