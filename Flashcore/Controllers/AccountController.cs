using Microsoft.AspNetCore.Mvc;

namespace Flashcore.Controllers;

public class AccountController : Controller
{
    // GET: /Account/Register adresi çağrıldığında çalışır
    public IActionResult Register()
    {
        return View();
    }

    // GET: /Account/Login adresi çağrıldığında çalışır
    public IActionResult Login()
    {
        return View();
    }
}