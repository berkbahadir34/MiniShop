using System.ComponentModel.DataAnnotations;

namespace MiniShop.Application.Dtos;


public record LoginRequest([Required] string Username, [Required] string Password);


