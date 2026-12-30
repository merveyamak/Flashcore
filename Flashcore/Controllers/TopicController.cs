using Flashcore.Core.Entities;
using Flashcore.Core.Interfaces;
using Flashcore.Models.Topic;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Flashcore.Controllers;

[Authorize(Roles = "Admin", AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
[AutoValidateAntiforgeryToken]
public class TopicController : Controller
{
    private readonly IRepository<Topic> _topicRepository;
    private readonly IRepository<Lesson> _lessonRepository;

    public TopicController(IRepository<Topic> topicRepository, IRepository<Lesson> lessonRepository)
    {
        _topicRepository = topicRepository;
        _lessonRepository = lessonRepository;
    }

    // LISTELEME
    public async Task<IActionResult> Index()
    {
        // Profesyonel Include yapımızla konuyu çekerken dersini de yüklüyoruz
        var topics = await _topicRepository.GetAllWithIncludesAsync(t => t.Lesson);

        var model = topics.Select(t => new TopicViewModel
        {
            Id = t.Id,
            Name = t.Name,
            LessonName = t.Lesson != null ? t.Lesson.Name : "Ders Atanmamış"
        }).ToList();

        return View(model);
    }

    // EKLEME (GET)
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new TopicCreateModel
        {
            LessonList = (await _lessonRepository.GetAllAsync()).Select(l => new SelectListItem
            {
                Text = l.Name,
                Value = l.Id.ToString()
            }).ToList()
        };
        return View(model);
    }

    // EKLEME (POST)
    [HttpPost]
    public async Task<IActionResult> Create(TopicCreateModel model)
    {
        if (ModelState.IsValid)
        {
            var topic = new Topic { Name = model.Name, LessonId = model.LessonId };
            await _topicRepository.AddAsync(topic);
            await _topicRepository.SaveAsync();
            return RedirectToAction(nameof(Index));
        }

        model.LessonList = (await _lessonRepository.GetAllAsync()).Select(l => new SelectListItem
        {
            Text = l.Name,
            Value = l.Id.ToString()
        }).ToList();
        return View(model);
    }

    // DÜZENLEME (GET)
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var topic = await _topicRepository.GetByIdAsync(id);
        if (topic == null) return NotFound();

        var model = new TopicEditModel
        {
            Id = topic.Id,
            Name = topic.Name,
            LessonId = topic.LessonId,
            LessonList = (await _lessonRepository.GetAllAsync()).Select(l => new SelectListItem
            {
                Text = l.Name,
                Value = l.Id.ToString()
            }).ToList()
        };
        return View(model);
    }

    // DÜZENLEME (POST)
    [HttpPost]
    public async Task<IActionResult> Edit(int id, TopicEditModel model)
    {
        if (id != model.Id) return BadRequest();

        if (ModelState.IsValid)
        {
            var topic = await _topicRepository.GetByIdAsync(id);
            if (topic == null) return NotFound();

            topic.Name = model.Name;
            topic.LessonId = model.LessonId;

            _topicRepository.Update(topic);
            await _topicRepository.SaveAsync();
            return RedirectToAction(nameof(Index));
        }

        model.LessonList = (await _lessonRepository.GetAllAsync()).Select(l => new SelectListItem
        {
            Text = l.Name,
            Value = l.Id.ToString()
        }).ToList();
        return View(model);
    }

    // SİLME (POST)
    [HttpPost]
    public async Task<IActionResult> Delete(TopicDeleteModel model)
    {
        var topic = await _topicRepository.GetByIdAsync(model.Id);
        if (topic == null) return NotFound();

        _topicRepository.Delete(topic);
        await _topicRepository.SaveAsync();

        TempData["SuccessMessage"] = $"'{model.Name}' konusu başarıyla silindi.";
        return RedirectToAction(nameof(Index));
    }
}