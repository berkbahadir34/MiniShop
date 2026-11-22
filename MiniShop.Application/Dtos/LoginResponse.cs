using System.ComponentModel.DataAnnotations;

namespace MiniShop.Application.Dtos;

public record LoginResponse(string Token, DateTime ExpiresAt);



