using Flashcore.Core.Configurations;
using Flashcore.Core.Entities;
using Flashcore.Core.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Flashcore.Core.Services;

public class TokenService : ITokenService
{
    private readonly JwtOptions _jwtOptions;

    // appsettings.json'a yazdığımız ayarları buraya enjekte ediyoruz
    public TokenService(IOptions<JwtOptions> jwtOptions)
    {
        _jwtOptions = jwtOptions.Value;
    }

    public string CreateToken(AppUser user, IList<string> roles)
    {
        // Token içinde taşınacak kullanıcı bilgileri (Claims)
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email ?? string.Empty),
            new(ClaimTypes.GivenName, $"{user.FirstName} {user.LastName}")
        };

        // Kullanıcının rollerini de biletin içine ekliyoruz
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        // appsettings'ten gelen gizli anahtarımızı şifreliyoruz
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SecretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // Bileti (Token) oluşturuyoruz
        var token = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtOptions.AccessTokenExpirationMinutes),
            signingCredentials: creds
        );

        // Oluşan bileti okunabilir bir metne dönüştürüp fırlatıyoruz
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}