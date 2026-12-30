using Flashcore.Core.Dtos;
using Flashcore.Core.Entities;
using Flashcore.Core.Interfaces;
using Flashcore.Core.Services; 
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Flashcore.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Üst düzey JWT Güvenlik Kilidi
public class FlashCardApiController : ControllerBase
{
    private readonly IRepository<Topic> _topicRepository;
    private readonly CardStudyService _cardStudyService;

    public FlashCardApiController(
        IRepository<Topic> topicRepository,
        CardStudyService cardStudyService)
    {
        _topicRepository = topicRepository;
        _cardStudyService = cardStudyService;
    }

    // 1. AJAX UCU: DERS ID'SİNE GÖRE KONULARI GETİRİR
    [HttpGet("get-topics/{lessonId}")]
    public async Task<IActionResult> GetTopicsByLesson(int lessonId)
    {
        var topics = await _topicRepository.GetAllAsync(t => t.LessonId == lessonId);
        var result = topics.Select(t => new { id = t.Id, name = t.Name });

        return Ok(result);
    }

    // 2. QUILL RESİM YÜKLEME UCU
    [HttpPost("upload-image")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UploadImage(IFormFile image)
    {
        if (image == null || image.Length == 0) return BadRequest("Geçersiz dosya.");

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
        var extension = Path.GetExtension(image.FileName).ToLower();

        if (!allowedExtensions.Contains(extension))
        {
            return BadRequest("Sadece resim dosyaları yüklenebilir.");
        }

        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "flashcards");
        if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

        var fileName = Guid.NewGuid().ToString() + extension;
        var filePath = Path.Combine(uploadsFolder, fileName);

        using (var fileStream = new FileStream(filePath, FileMode.Create))
        {
            await image.CopyToAsync(fileStream);
        }

        return Ok(new { url = $"/uploads/flashcards/{fileName}" });
    }

    // 3. SM-2 KART DURUM GÜNCELLEME UCU
    [HttpPost("update-status")]
    public async Task<IActionResult> UpdateCardStatus([FromBody] CardResultDto model)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdString, out int userId))
        {
            return Unauthorized("Geçersiz kullanıcı oturumu.");
        }

        var processed = await _cardStudyService.ProcessCardAnswerAsync(
            userId,
            model.CardId,
            model.IsKnown,
            model.TimeSpent);

        return processed
            ? Ok(new { success = true })
            : NotFound("Kart bulunamadı.");
    }
}