using Flashcore.Core.Dtos;
using Flashcore.Core.Entities;
using Flashcore.Core.Interfaces;
using Flashcore.Core.Services;
using Flashcore.Models.FlashCard;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Security.Claims;

namespace Flashcore.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
[AutoValidateAntiforgeryToken]
public class FlashCardController : Controller
{
    private readonly IRepository<FlashCard> _flashCardRepository;
    private readonly IRepository<Lesson> _lessonRepository;
    private readonly IRepository<Topic> _topicRepository;
    private readonly IRepository<Exam> _examRepository;
    private readonly CardStudyService _cardStudyService;

    public FlashCardController(
        IRepository<FlashCard> flashCardRepository,
        IRepository<Lesson> lessonRepository,
        IRepository<Topic> topicRepository,
        IRepository<Exam> examRepository,
        CardStudyService cardStudyService)
    {
        _flashCardRepository = flashCardRepository;
        _lessonRepository = lessonRepository;
        _topicRepository = topicRepository;
        _examRepository = examRepository;
        _cardStudyService = cardStudyService;
    }


    // 1. KART LİSTELEME (INDEX) - [PERFORMANS OPTİMİZASYONU YAPILDI]
    // 1. KART LİSTELEME (INDEX) - [DÜZELTİLMİŞ VE GÜVENLİ VERSİYON]
    [Authorize(Roles = "Admin", AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    public async Task<IActionResult> Index()
    {
        // Hata veren .Select ifadesini kaldırdık. 
        // Sadece birinci seviye ilişkileri (Topic ve Köprü Tablo olan FlashCardExams) Include ediyoruz.
        var cards = await _flashCardRepository.GetAllWithIncludesAsync(
            c => c.Topic,
            c => c.FlashCardExams
        );

        // Tüm sınav kategorilerini hafızaya çekiyoruz (Sayıları az olduğu için performans kaybı yaratmaz)
        var allExams = await _examRepository.GetAllAsync();

        var model = cards.Select(c => new FlashCardViewModel
        {
            Id = c.Id,
            FrontContentPreview = c.FrontContent,
            Type = c.Type,
            TopicName = c.Topic != null ? c.Topic.Name : "Konu Yok",

            // Hafızadaki tüm sınavlar arasından, bu kartın köprü tablosunda (FlashCardExams) 
            // eşleşen ID'ye sahip olanları bulup isimlerini virgülle birleştiriyoruz.
            ConnectedExams = string.Join(", ", allExams
                .Where(e => c.FlashCardExams.Any(fce => fce.ExamId == e.Id))
                .Select(e => e.Name))
        }).ToList();

        return View(model);
    }
    // 2. KART EKLEME (GET)
    [HttpGet]
    [Authorize(Roles = "Admin", AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    public async Task<IActionResult> Create()
    {
        var model = new FlashCardCreateModel
        {
            LessonList = (await _lessonRepository.GetAllAsync()).Select(l => new SelectListItem
            {
                Text = l.Name,
                Value = l.Id.ToString()
            }).ToList(),

            ExamList = (await _examRepository.GetAllAsync()).Select(e => new SelectListItem
            {
                Text = e.Name,
                Value = e.Id.ToString()
            }).ToList(),

            TopicList = new List<SelectListItem>() // Başta boş, ders seçilince AJAX ile dolacak
        };

        return View(model);
    }

    // 3. KART EKLEME (POST)
    [HttpPost]
    [Authorize(Roles = "Admin", AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    public async Task<IActionResult> Create(FlashCardCreateModel model)
    {
        if (ModelState.IsValid)
        {
            var flashCard = new FlashCard
            {
                FrontContent = model.FrontContent,
                BackContent = model.BackContent,
                Type = model.Type,
                TopicId = model.TopicId
            };

            // Çoka-Çok sınav eşleşmelerini köprü tabloya ekliyoruz
            if (model.SelectedExamIds != null)
            {
                foreach (var examId in model.SelectedExamIds)
                {
                    flashCard.FlashCardExams.Add(new FlashCardExam
                    {
                        ExamId = examId,
                        FlashCard = flashCard
                    });
                }
            }

            await _flashCardRepository.AddAsync(flashCard);
            await _flashCardRepository.SaveAsync();

            return RedirectToAction(nameof(Index));
        }

        // Hata varsa listeleri yeniden doldur
        model.LessonList = (await _lessonRepository.GetAllAsync()).Select(l => new SelectListItem { Text = l.Name, Value = l.Id.ToString() }).ToList();
        model.ExamList = (await _examRepository.GetAllAsync()).Select(e => new SelectListItem { Text = e.Name, Value = e.Id.ToString() }).ToList();
        model.TopicList = model.SelectedLessonId > 0
            ? (await _topicRepository.GetAllAsync()).Where(t => t.LessonId == model.SelectedLessonId).Select(t => new SelectListItem { Text = t.Name, Value = t.Id.ToString() }).ToList()
            : new List<SelectListItem>();

        return View(model);
    }


    // 5. KART DÜZENLEME (GET)
    [HttpGet]
    [Authorize(Roles = "Admin", AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    public async Task<IActionResult> Edit(int id)
    {
        var cards = await _flashCardRepository.GetAllWithIncludesAsync(c => c.Topic, c => c.FlashCardExams);
        var flashCard = cards.FirstOrDefault(c => c.Id == id);

        if (flashCard == null) return NotFound();

        var allLessons = await _lessonRepository.GetAllAsync();
        var allExams = await _examRepository.GetAllAsync();

        var currentLessonId = flashCard.Topic?.LessonId ?? 0;
        var currentLessonTopics = currentLessonId > 0
            ? (await _topicRepository.GetAllAsync()).Where(t => t.LessonId == currentLessonId).ToList()
            : new List<Topic>();

        var model = new FlashCardEditModel
        {
            Id = flashCard.Id,
            FrontContent = flashCard.FrontContent,
            BackContent = flashCard.BackContent,
            Type = flashCard.Type,
            SelectedLessonId = currentLessonId,
            TopicId = flashCard.TopicId,
            SelectedExamIds = flashCard.FlashCardExams.Select(fce => fce.ExamId).ToList(),

            LessonList = allLessons.Select(l => new SelectListItem { Text = l.Name, Value = l.Id.ToString() }).ToList(),
            ExamList = allExams.Select(e => new SelectListItem { Text = e.Name, Value = e.Id.ToString() }).ToList(),
            TopicList = currentLessonTopics.Select(t => new SelectListItem { Text = t.Name, Value = t.Id.ToString() }).ToList()
        };

        return View(model);
    }

    // 6. KART DÜZENLEME (POST) 
    [HttpPost]
    [Authorize(Roles = "Admin", AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    public async Task<IActionResult> Edit(int id, FlashCardEditModel model)
    {
        if (id != model.Id) return BadRequest();

        // 1. REÇETE: EF Core Takip (Tracking) hatası almamak için kartı veritabanından ilişkileriyle çekiyoruz
        var cards = await _flashCardRepository.GetAllWithIncludesAsync(c => c.FlashCardExams);
        var existCard = cards.FirstOrDefault(c => c.Id == id);

        if (existCard == null) return NotFound();

        if (ModelState.IsValid)
        {
            // 2. Mevcut kartın alanlarını güncelliyoruz
            existCard.FrontContent = model.FrontContent;
            existCard.BackContent = model.BackContent;
            existCard.Type = model.Type;
            existCard.TopicId = model.TopicId;

            // 3. ÇOKA-ÇOK İLİŞKİ SENKRONİZASYONU: Eski sınav bağlarını köprü tablodan temizliyoruz
            existCard.FlashCardExams.Clear();

            // Yeni seçilen sınavları köprü tabloya güvenli bir şekilde ekliyoruz
            if (model.SelectedExamIds != null)
            {
                foreach (var examId in model.SelectedExamIds)
                {
                    existCard.FlashCardExams.Add(new FlashCardExam
                    {
                        ExamId = examId,
                        FlashCardId = existCard.Id
                    });
                }
            }

            // 4. Veritabanına değişiklikleri yansıtıyoruz
            _flashCardRepository.Update(existCard);

            try
            {
                await _flashCardRepository.SaveAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"---> VERİTABANI HATASI: {ex.Message}");
                ModelState.AddModelError("", "Veritabanına kaydedilirken bir hata oluştu: " + ex.Message);
            }
        }

        // Hata durumunda form listelerini korumak için yeniden dolduruyoruz
        model.LessonList = (await _lessonRepository.GetAllAsync()).Select(l => new SelectListItem { Text = l.Name, Value = l.Id.ToString() }).ToList();
        model.ExamList = (await _examRepository.GetAllAsync()).Select(e => new SelectListItem { Text = e.Name, Value = e.Id.ToString() }).ToList();
        model.TopicList = model.SelectedLessonId > 0
            ? (await _topicRepository.GetAllAsync()).Where(t => t.LessonId == model.SelectedLessonId).Select(t => new SelectListItem { Text = t.Name, Value = t.Id.ToString() }).ToList()
            : new List<SelectListItem>();

        return View(model);
    }

    [HttpPost]
    [Authorize(Roles = "Admin", AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    public async Task<IActionResult> Delete(int id)
    {
        var cards = await _flashCardRepository.GetAllWithIncludesAsync(c => c.FlashCardExams);
        var flashCard = cards.FirstOrDefault(c => c.Id == id);
        if (flashCard == null) return NotFound();

        flashCard.FlashCardExams.Clear();
        _flashCardRepository.Delete(flashCard);
        await _flashCardRepository.SaveAsync();

        TempData["SuccessMessage"] = "Flashcard başarıyla silindi.";
        return RedirectToAction(nameof(Index));
    }

    // 7. QUILL RESİM YÜKLEME (POST) - [GÜVENLİ HALE GETİRİLDİ]

    // 1. Çalışma Sayfasını Açan Aksiyon (Örn: Konu bazlı giriş yapıyoruz)
    // GET: /FlashCard/Study
    // GET: /FlashCard/Study
    public async Task<IActionResult> Study()
    {
        // 1. Çoka çok ilişkiyi (Exams) dahil ederek tüm dersleri çekiyoruz
        var allLessons = await _lessonRepository.GetAllWithIncludesAsync(l => l.Exams);

        // 2. Bellek üzerinde KPSS sınavına ait olanları ayıklayıp temiz DTO'ya aktarıyoruz
        var dtoList = allLessons
            .Where(l => l.Exams.Any(e => e.Name == "KPSS"))
            .Select(l => new LessonListDto
            {
                Id = l.Id,
                Name = l.Name
            }).ToList();

        return View(dtoList);
    }

    [HttpGet]
    public async Task<IActionResult> StudySession(int topicId, int mode)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Unauthorized();
        }

        if (mode is < 0 or > 2)
        {
            return BadRequest();
        }

        var cards = await _cardStudyService.GetNextReviewCardsAsync(userId, topicId: topicId);
        if (mode == 1)
        {
            cards = cards.Where(card => card.CardType == (int)CardType.Note).ToList();
        }
        else if (mode == 2)
        {
            cards = cards.Where(card => card.CardType == (int)CardType.QuestionAnswer).ToList();
        }

        return View(cards);
    }



}