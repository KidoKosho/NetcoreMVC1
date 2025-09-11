namespace Btap3.ViewModels
{
    using Btap3.Models;
    using System.Collections.Generic;

    public class HomeIndexViewModel
    {
        public List<Category> Categories { get; set; } = new();
        public List<Product> Products { get; set; } = new();
    }
}