
namespace MiniShop.Domain.Entities;

public class Order
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }

    public Product Product { get; set; } = null!;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal TotalPrice { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? TrackingNumber { get; set; }   // kargo bildirilemezse null kalır
}

