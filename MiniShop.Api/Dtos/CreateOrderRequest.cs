using System.ComponentModel.DataAnnotations;

namespace MiniShop.Api.Dtos;

public record CreateOrderRequest(Guid ProductId, [Range(1, 100)] int Quantity);

