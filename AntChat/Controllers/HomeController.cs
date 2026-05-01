using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AntChat.Models;
using Microsoft.AspNetCore.Authorization;

namespace AntChat.Controllers;

public class HomeController : Controller
{
    public IActionResult Index(Guid? sessionId)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            ViewBag.SessionId = sessionId;
            return View();
        }
        return RedirectToAction("Landing");
    }

    public IActionResult Landing()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index");
        }
        return View();
    }

    [Authorize]
    public IActionResult Settings()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
