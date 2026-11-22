using System.ComponentModel.DataAnnotations;

namespace MiniShop.Domain.Entities;

public class Product
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string? Color { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; } = default!;
}

