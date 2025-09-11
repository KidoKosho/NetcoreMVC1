namespace Btap3.Models
{    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = "https://via.placeholder.com/300x200";
        public bool IsNew { get; set; } = false;
    }
}
