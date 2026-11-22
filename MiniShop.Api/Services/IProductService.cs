using MiniShop.Domain.Entities;

namespace MiniShop.Api.Services;

public interface IProductService
{

    Task<IReadOnlyList<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(Guid id);
    Task<Product> AddAsync(Product product);
    Task DecreaseStockAsync(Guid productId, int quantity);
    Task<IReadOnlyList<Product>> GetLowStockAsync(int threshold);
}

