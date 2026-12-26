using BonusPlus.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace BonusPlus.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Help()
        {
            return View();
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        // Страниците за грешки се показват и след POST заявка, затова тук токенът не се проверява.
        [IgnoreAntiforgeryToken]
        public IActionResult Status(int id)
        {
            return View(id);
        }

        [IgnoreAntiforgeryToken]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
