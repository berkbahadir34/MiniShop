using System.ComponentModel.DataAnnotations;

namespace MiniShop.Api.Dtos;

public record LoginResponse(string Token, DateTime ExpiresAt);



