using System.Security.Claims;
using Flashcore.DTOs;
using Flashcore.Core.Configurations;
using Flashcore.Core.Entities;
using Flashcore.Core.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Flashcore.Controllers;

[ApiController]
[Route("api/[controller]")] // İstekler 'api/auth' adresine gelecek
public class AuthController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly ITokenService _tokenService;
    private readonly JwtOptions _jwtOptions;

    public AuthController(
        UserManager<AppUser> userManager,
        ITokenService tokenService,
        IOptions<JwtOptions> jwtOptions)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _jwtOptions = jwtOptions.Value;
    }

    // 1. KAYIT OLMA ENDPOINT'İ (api/auth/register)
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        // E-posta adresi daha önce alınmış mı kontrol et
        var userExists = await _userManager.FindByEmailAsync(dto.Email);
        if (userExists != null)
            return BadRequest("Bu e-posta adresi zaten kullanımda.");

        // Yeni kullanıcı nesnesini oluştur
        AppUser user = new()
        {
            UserName = dto.Email, // Identity için UserName zorunludur, e-posta ile aynı yapıyoruz
            Email = dto.Email,
            FirstName = dto.FirstName,
            LastName = dto.LastName
        };

        // Kullanıcıyı şifresiyle birlikte veritabanına kaydet (Identity şifreyi otomatik hash'ler)
        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
        {
            // Eğer şifre kurallarına uyulmadıysa (örn: kısa şifre), hataları dönüyoruz
            return BadRequest(result.Errors.Select(e => e.Description));
        }

        return Ok("Kullanıcı kaydı başarıyla tamamlandı.");
    }

    // 2. GİRİŞ YAPMA ENDPOINT'İ (api/auth/login)
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        // Kullanıcıyı e-posta adresinden bul
        var user = await _userManager.FindByEmailAsync(dto.Email);

        // Kullanıcı yoksa veya şifre yanlışsa hata dön
        if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
            return Unauthorized("E-posta veya şifre hatalı.");

        // Kullanıcı pasif durumdaysa girişe izin verme
        if (!user.IsActive)
            return Forbid("Kullanıcı hesabı pasif durumdadır.");

        // Kullanıcının rollerini getir (Şimdilik rol eklemedik ama altyapı için hazır dursun)
        var roles = await _userManager.GetRolesAsync(user);

        var token = _tokenService.CreateToken(user, roles);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email ?? string.Empty),
            new(ClaimTypes.Name, $"{user.FirstName} {user.LastName}")
        };
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)),
            new AuthenticationProperties
            {
                IsPersistent = false,
                ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(_jwtOptions.AccessTokenExpirationMinutes)
            });

        var response = new AuthResponseDto(
            Token: token,
            Email: user.Email!,
            Expiration: DateTime.UtcNow.AddMinutes(_jwtOptions.AccessTokenExpirationMinutes));

        return Ok(response);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return NoContent();
    }
}