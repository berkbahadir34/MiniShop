using Microsoft.EntityFrameworkCore;
using MiniShop.Infrastructure.Data;
using MiniShop.Domain.Entities;
using MiniShop.Application.Exceptions;
using MiniShop.Domain.Exceptions;
using MiniShop.Application.Interfaces;

namespace MiniShop.Infrastructure.Services;

public class EfProductService : IProductService
{
    private readonly AppDbContext _db;

    public EfProductService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync()
    {
        return await _db.Products.AsNoTracking().ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(Guid id)
    {
        return await _db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Product> AddAsync(Product product)
    {
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return product;
    }

    public async Task DecreaseStockAsync(Guid productId, int quantity)
    {
        var product = await _db.Products.FindAsync(productId);
        if (product is null)
            throw new NotFoundException($"{productId} Id'li ürün bulunamadı.");

        if (product.Stock < quantity)
            throw new InsufficientStockException($"'{product.Name}' için yeterli stok yok. Kalan: {product.Stock}, istenen: {quantity}");

  
        product.Stock -= quantity;

        await _db.SaveChangesAsync();
    }
    public async Task<IReadOnlyList<Product>> GetLowStockAsync(int threshold)
    {
        return await _db.Products.AsNoTracking()
            .Where(p => p.Stock < threshold)   // ToList'ten ÖNCE → SQL'de WHERE olur
            .ToListAsync();
    }
}