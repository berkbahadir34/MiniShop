using MiniShop.Domain.Exceptions;
using System.Collections;
using System.ComponentModel.DataAnnotations;

namespace MiniShop.Domain.Entities;

public class Product
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? Color { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; } = default!;

    public int Stock { get; private set; }

    private Product() { }
    public Product(string name, decimal price, int stock, string? color)
    {
        if (stock < 0)
            throw new ArgumentOutOfRangeException(nameof(stock), "Stok negatif olamaz.");

        this.Name = name;
        this.Price = price;
        this.Stock = stock;
        this.Color = color;

    }
    public void DecreaseStock(int quantity)
    {
        if(quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Stok düşürme miktarı pozitif olmalı.");

        if (Stock < quantity)
            throw new InsufficientStockException($"'{Name}' için yeterli stok yok. Kalan: {Stock}, istenen: {quantity}");

        Stock -= quantity;
    }

}

