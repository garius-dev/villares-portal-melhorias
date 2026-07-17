using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PortalMelhorias.Models;

namespace PortalMelhorias.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        // A raiz do site leva ao portal (que exige login).
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Melhorias");

        return RedirectToAction("Login", "Account");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
