using System.Diagnostics;
using ELECTIVE_H1_BSIT_32E2_MirandaRovelynAngel.Models;
using Microsoft.AspNetCore.Mvc;

namespace ELECTIVE_H1_BSIT_32E2_MirandaRovelynAngel.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
