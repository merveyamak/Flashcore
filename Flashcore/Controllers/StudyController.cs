using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using Flashcore.Core.Services;
using Flashcore.DTOs;
using Flashcore.Core.Dtos; // Veya Web projenizdeki Dtos namespace'i hangisiyse

namespace Flashcore.Web.Controllers;

[Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme)]
[ApiController]
[Route("api/[controller]")]
public class StudyController : ControllerBase
{
    private readonly CardStudyService _cardStudyService;

    public StudyController(CardStudyService cardStudyService)
    {
        _cardStudyService = cardStudyService;
    }

    /// <summary>
    /// Kullanıcının seçtiği kriterlere göre çalışması gereken akıllı kart listesini getirir.
    /// </summary>
    [HttpGet("next-cards")]
    public async Task<IActionResult> GetNextCards([FromQuery] int examId, [FromQuery] int? lessonId = null, [FromQuery] int? topicId = null)
    {
        // JWT Token içinden giriş yapmış kullanıcının ID'sini çekiyoruz
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized("Kullanıcı kimliği doğrulanamadı.");
        }

        var cards = await _cardStudyService.GetNextReviewCardsAsync(userId, examId, lessonId, topicId);
        return Ok(cards);
    }

    /// <summary>
    /// Kullanıcı kartı çalıştıktan sonra butonlara bastığında sonucu akıllı motora işler.
    /// </summary>
    [HttpPost("process-answer")]
    public async Task<IActionResult> ProcessAnswer([FromBody] PredictAnswerRequest request)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized("Kullanıcı kimliği doğrulanamadı.");
        }

        var processed = await _cardStudyService.ProcessCardAnswerAsync(
            userId,
            request.CardId,
            request.IsSuccess,
            request.ElapsedSeconds);

        return processed
            ? Ok(new { message = "İlerleme başarıyla kaydedildi." })
            : NotFound("Kart bulunamadı.");
    }
}

// Controller'ın hemen altında veya Dtos içinde kullanabileceğin küçük istek modeli
public class PredictAnswerRequest
{
    [Range(1, int.MaxValue)]
    public int CardId { get; set; }

    public bool IsSuccess { get; set; }

    [Range(0, 3600)]
    public double ElapsedSeconds { get; set; }
}