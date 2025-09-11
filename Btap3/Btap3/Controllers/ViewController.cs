using Microsoft.AspNetCore.Mvc;
using Btap3.Data;
namespace Btap3.Controllers
{
    public class ViewController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult ViewCategory()
        {
            return PartialView("ViewCategory", Data.Data.Categories);

        }
    }
}
