using Microsoft.AspNetCore.Mvc;

namespace Btap3.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View(Data.Data.Products);
        }
    }
}
