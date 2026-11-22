using Microsoft.EntityFrameworkCore;

namespace MiniShop.Api.Models;

public class Order
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }

    public Product Product { get; set; } = null!;

    public int Quantity { get; set; }

    [Precision(18, 2)]
    public decimal UnitPrice { get; set; }

    [Precision(18, 2)]
    public decimal TotalPrice { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? TrackingNumber { get; set; }   // kargo bildirilemezse null kalır
}

