using System.ComponentModel.DataAnnotations;

namespace MiniShop.Api.Dtos;


public record LoginRequest([Required] string Username, [Required] string Password);


