using Btap3.Data;
using Btap3.Models;
using Btap3.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Btap3.Controllers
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
            var vm = new HomeIndexViewModel
            {
                Categories = Data.Data.Categories,
                Products = Data.Data.Products.Where(p => p.IsNew).Take(3).ToList()
            };
            return View(vm);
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
