using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace MiniShop.Api.Models;

public class Product
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    [Precision(18, 2)]
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string? Color { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; } = default!;
}

