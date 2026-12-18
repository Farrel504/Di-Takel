using DiTakel.Contracts.V1.Auth;
using Microsoft.AspNetCore.Mvc;

namespace DiTakel.Web.Controllers;

[Route("dashboard")]
public sealed class HomeController : Controller
{
    [HttpGet("")]
    public IActionResult Index()
    {
        if (HttpContext.Items["DiTakel.Actor"] is not Actor actor) return RedirectToAction("Login", "Auth");
        return View(actor);
    }
}
