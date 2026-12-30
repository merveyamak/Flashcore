using Flashcore.Core.Entities;
using Flashcore.Core.Interfaces;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Flashcore.Controllers;

[Authorize(Roles = "Admin", AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class AdminController : Controller
{
    private readonly IRepository<Exam> _examRepository;
    private readonly IRepository<Lesson> _lessonRepository;
    private readonly IRepository<Topic> _topicRepository;
    private readonly IRepository<FlashCard> _flashCardRepository;

    public AdminController(
        IRepository<Exam> examRepository,
        IRepository<Lesson> lessonRepository,
        IRepository<Topic> topicRepository,
        IRepository<FlashCard> flashCardRepository)
    {
        _examRepository = examRepository;
        _lessonRepository = lessonRepository;
        _topicRepository = topicRepository;
        _flashCardRepository = flashCardRepository;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.ExamCount = (await _examRepository.GetAllAsync()).Count;
        ViewBag.LessonCount = (await _lessonRepository.GetAllAsync()).Count;
        ViewBag.TopicCount = (await _topicRepository.GetAllAsync()).Count;
        ViewBag.FlashCardCount = (await _flashCardRepository.GetAllAsync()).Count;
        return View();
    }
}
