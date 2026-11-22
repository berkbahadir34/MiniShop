using Microsoft.AspNetCore.Mvc;
using MiniShop.Application.Dtos;
using MiniShop.Api.Services;
using MiniShop.Application.Interfaces;

namespace MiniShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(ITokenService tokenService) : ControllerBase
{
    private static readonly List<(string Username, string Password, string Role)> Users =
[
    ("admin", "admin123", "Admin"),
    ("user",  "user123",  "User")
];

    [HttpPost("login")]
    public ActionResult<LoginResponse> Login(LoginRequest request)
    {
        var user = Users.FirstOrDefault(u => u.Username == request.Username && u.Password == request.Password);

        if (user.Username is null)
            return Unauthorized();

        return tokenService.CreateToken(user.Username, user.Role);
    }
}

