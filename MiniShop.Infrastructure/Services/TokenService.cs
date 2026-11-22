using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MiniShop.Application.Dtos;
using MiniShop.Infrastructure.Options;
using MiniShop.Application.Interfaces;

namespace MiniShop.Infrastructure.Services;

public class TokenService(IOptions<JwtSettings> options) : ITokenService
{
    public LoginResponse CreateToken(string username, string role)
    {
        var settings = options.Value;

        // ① Claim'ler: token'ın içine yazılacak bilgiler (bilekliğin üstündeki yazılar)
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Role, role)     // [Authorize(Roles = "Admin")] buna bakacak
        };

        // ② İmza anahtarı: gizli yazıdan bir anahtar ve mühür oluştur
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SecretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // ③ Son geçerlilik zamanı
        var expiresAt = DateTime.UtcNow.AddMinutes(settings.ExpiryMinutes);

        // ④ Token'ı oluştur: kim üretti, kimin için, içinde ne var, ne zaman bitiyor, nasıl mühürlendi
        var token = new JwtSecurityToken(
            issuer: settings.Issuer,
            audience: settings.Audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        // ⑤ Nesneyi "xxx.yyy.zzz" formatındaki yazıya çevir
        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        return new LoginResponse(tokenString, expiresAt);
    }
}