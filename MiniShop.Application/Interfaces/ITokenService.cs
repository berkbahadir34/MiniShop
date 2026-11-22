using MiniShop.Application.Dtos;

namespace MiniShop.Application.Interfaces;

public interface ITokenService
{
    LoginResponse CreateToken(string username, string role);
}