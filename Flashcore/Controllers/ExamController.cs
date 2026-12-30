using Flashcore.Core.Entities;
using Flashcore.Core.Interfaces;
using Flashcore.Models;
using Flashcore.Models.Exam;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Flashcore.Controllers;

[Authorize(Roles = "Admin", AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
[AutoValidateAntiforgeryToken]
public class ExamController : Controller
{
    private readonly IRepository<Exam> _examRepository;

    public ExamController(IRepository<Exam> examRepository)
    {
        _examRepository = examRepository;
    }

    // Sınavları Listele
    public async Task<IActionResult> Index()
    {
        var exams = await _examRepository.GetAllAsync();

        // Entity'den ViewModel'e dönüştürme
        var model = exams.Select(e => new ExamViewModel
        {
            Id = e.Id,
            Name = e.Name,
            Description = e.Description,
            CreatedDate = e.CreatedDate
        }).ToList();

        return View(model);
    }

    // Yeni Sınav Ekleme Sayfası
    [HttpGet]
    public IActionResult Create() => View();

    // Yeni Sınavı Kaydet
    [HttpPost]
    public async Task<IActionResult> Create(ExamCreateModel model)
    {
        if (ModelState.IsValid)
        {
            var exam = new Exam
            {
                Name = model.Name,
                Description = model.Description
            };

            await _examRepository.AddAsync(exam);
            await _examRepository.SaveAsync();

            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    // DÜZENLEME (Sayfayı Açma)
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var exam = await _examRepository.GetByIdAsync(id);
        if (exam == null) return NotFound();

        // Entity'den Edit modeline çeviriyoruz
        var model = new ExamCreateModel // Edit için de aynı modeli kullanabiliriz
        {
            Name = exam.Name,
            Description = exam.Description
        };

        return View(model);
    }

    // DÜZENLEME (Kaydetme)
    [HttpPost]
    public async Task<IActionResult> Edit(int id, ExamCreateModel model)
    {
        if (ModelState.IsValid)
        {
            var exam = await _examRepository.GetByIdAsync(id);
            if (exam == null) return NotFound();

            exam.Name = model.Name;
            exam.Description = model.Description;

            _examRepository.Update(exam);
            await _examRepository.SaveAsync();

            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    // SİLME İŞLEMİ
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        // 1. Sınavı bul
        var exam = await _examRepository.GetByIdAsync(id);
        if (exam == null) return NotFound();

        // 2. Güvenlik Kontrolü: Bu sınava bağlı dersler (Lessons) var mı?
        // Not: Gerçek projede LessonRepository üzerinden "AnyAsync(l => l.ExamId == id)" kontrolü yapılır.
        // Şimdilik sınavın içindeki Lessons listesinin sayısına bakıyoruz.
        if (exam.Lessons != null && exam.Lessons.Any())
        {
            // Kullanıcıya uyarı gönder (TempData ile)
            TempData["ErrorMessage"] = $"Bu sınav silinemez! İçerisinde {exam.Lessons.Count} adet ders bulunuyor. Lütfen önce dersleri silin veya başka bir sınava taşıyın.";
            return RedirectToAction(nameof(Index));
        }

        // 3. Eğer bağlı veri yoksa sil
        _examRepository.Delete(exam);
        await _examRepository.SaveAsync();

        TempData["SuccessMessage"] = "Sınav başarıyla silindi.";
        return RedirectToAction(nameof(Index));
    }
}