using Flashcore.Core.Entities;
using Flashcore.Core.Interfaces;
using Flashcore.Models.Lesson;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Flashcore.Controllers;

[Authorize(Roles = "Admin", AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
[AutoValidateAntiforgeryToken]
public class LessonController : Controller
{
    private readonly IRepository<Lesson> _lessonRepository;
    private readonly IRepository<Exam> _examRepository;

    public LessonController(IRepository<Lesson> lessonRepository, IRepository<Exam> examRepository)
    {
        _lessonRepository = lessonRepository;
        _examRepository = examRepository;
    }

    public async Task<IActionResult> Index()
    {
        // Dersleri çekerken bağlı oldukları TÜM sınavları da Include ediyoruz
        var lessons = await _lessonRepository.GetAllWithIncludesAsync(l => l.Exams);

        var model = lessons.Select(l => new LessonViewModel
        {
            Id = l.Id,
            Name = l.Name,
            // Sınav isimlerini aralarına virgül koyarak yan yana yazdırıyoruz (Örn: TYT, KPSS)
            ExamName = l.Exams.Any()
                ? string.Join(", ", l.Exams.Select(e => e.Name))
                : "Sınav Atanmamış"
        }).ToList();

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new LessonCreateModel
        {
            ExamList = (await _examRepository.GetAllAsync()).Select(e => new SelectListItem
            {
                Text = e.Name,
                Value = e.Id.ToString()
            }).ToList()
        };
        return View(model);
    }

    // EKLEME (POST)
    [HttpPost]
    public async Task<IActionResult> Create(LessonCreateModel model)
    {
        if (ModelState.IsValid)
        {
            var lesson = new Lesson { Name = model.Name };

            // Seçilen sınavları veritabanından bulup derse bağlıyoruz
            var allExams = await _examRepository.GetAllAsync();
            var selectedExams = allExams.Where(e => model.SelectedExamIds.Contains(e.Id)).ToList();

            foreach (var exam in selectedExams)
            {
                lesson.Exams.Add(exam);
            }

            await _lessonRepository.AddAsync(lesson);
            await _lessonRepository.SaveAsync();
            return RedirectToAction(nameof(Index));
        }

        model.ExamList = (await _examRepository.GetAllAsync()).Select(e => new SelectListItem
        {
            Text = e.Name,
            Value = e.Id.ToString()
        }).ToList();
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var lessons = await _lessonRepository.GetAllWithIncludesAsync(l => l.Exams);
        var lesson = lessons.FirstOrDefault(l => l.Id == id);
        if (lesson == null) return NotFound();

        var allExams = await _examRepository.GetAllAsync();

        var model = new LessonEditModel
        {
            Id = lesson.Id,
            Name = lesson.Name,
            // Dersin şu an bağlı olduğu sınavların ID'lerini seçili getiriyoruz
            SelectedExamIds = lesson.Exams.Select(e => e.Id).ToList(),
            ExamList = allExams.Select(e => new SelectListItem
            {
                Text = e.Name,
                Value = e.Id.ToString()
            }).ToList()
        };

        return View(model);
    }

    // DÜZENLEME (POST)
    [HttpPost]
    public async Task<IActionResult> Edit(int id, LessonEditModel model)
    {
        if (id != model.Id) return BadRequest();

        if (ModelState.IsValid)
        {
            var lessons = await _lessonRepository.GetAllWithIncludesAsync(l => l.Exams);
            var lesson = lessons.FirstOrDefault(l => l.Id == id);
            if (lesson == null) return NotFound();

            lesson.Name = model.Name;

            // Eski ilişkileri temizle, yeni seçilenleri ekle (Many-to-Many güncelleme mantığı)
            lesson.Exams.Clear();
            var allExams = await _examRepository.GetAllAsync();
            var selectedExams = allExams.Where(e => model.SelectedExamIds.Contains(e.Id)).ToList();

            foreach (var exam in selectedExams)
            {
                lesson.Exams.Add(exam);
            }

            _lessonRepository.Update(lesson);
            await _lessonRepository.SaveAsync();
            return RedirectToAction(nameof(Index));
        }

        model.ExamList = (await _examRepository.GetAllAsync()).Select(e => new SelectListItem
        {
            Text = e.Name,
            Value = e.Id.ToString()
        }).ToList();
        return View(model);
    }

    // SİLME İŞLEMİ (POST)
    [HttpPost]
    public async Task<IActionResult> Delete(LessonDeleteModel model)
    {
        var lesson = await _lessonRepository.GetByIdAsync(model.Id);
        if (lesson == null) return NotFound();

        _lessonRepository.Delete(lesson);
        await _lessonRepository.SaveAsync();
        return RedirectToAction(nameof(Index));
    }

}