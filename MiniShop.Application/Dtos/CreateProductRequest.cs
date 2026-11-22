using System.ComponentModel.DataAnnotations;

namespace MiniShop.Application.Dtos
{
    public record CreateProductRequest(
    [Required(ErrorMessage = "Ürün adı zorunludur."), StringLength(100, ErrorMessage = "Ürün adı en fazla 100 karakter olabilir.")] string Name,
    [Range(0, double.MaxValue, MinimumIsExclusive = true, ErrorMessage ="Fiyat 0'dan büyük olmalı")] decimal Price,
    [Range(0, int.MaxValue, ErrorMessage="Stok 0 ve üstü olmalı.")] int Stock,
    string? Color);
}
