using MiniShop.Api.Dtos;

namespace MiniShop.Api.Services;

public interface ITokenService
{
    LoginResponse CreateToken(string username, string role);
}