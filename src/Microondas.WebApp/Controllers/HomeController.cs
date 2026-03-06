using Microondas.WebApp.Models;
using Microondas.WebApp.Models.Microondas;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Microondas.WebApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View(new MicrowaveViewModel());
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Microwave(MicrowaveViewModel model)
        {
            if (ModelState.IsValid)
            {
                return View("Index", model);
            }
            return View("Index",model);
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
