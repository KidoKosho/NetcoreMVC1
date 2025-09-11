using Microsoft.AspNetCore.Mvc;

namespace Btap3.ViewComponents
{
    public class BestsellersViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var products = Data.Data.Products;
            return View(products);
        }
    }
}
