using Btap3.Models;

namespace Btap3.Data
{
    public class Data
    {
        
        public static List<Category> Categories => new()
        {
            new Category{Id=1, Name="Áo dài"},
            new Category{Id=2, Name="Áo đông"},
            new Category{Id=3, Name="Túi xách"},
            new Category{Id=4, Name="Đồng hồ"},
            new Category{Id=5, Name="Ví da"},
            new Category{Id=6, Name="Thắt lưng da"},
            new Category{Id=7, Name="Tủ lạnh"},
            new Category{Id=8, Name="Tivi"},
            new Category{Id=9, Name="Quạt điện"},
            new Category{Id=10, Name="Lò sưởi"},
        };
        public static List<Product> Products => new()
        {
            new Product{ Id=1, Name="Nồi cơm điện Nagakawa NAG0102", Price=890000, IsNew=true },
            new Product{ Id=2, Name="Nồi cơm điện Nagakawa NAG0102", Price=890000, IsNew=true },
            new Product{ Id=3, Name="Nồi cơm điện Nagakawa NAG0102", Price=890000, IsNew=true },
            new Product{ Id=4, Name="Nồi cơm điện Nagakawa NAG0102", Price=890000 },
            new Product{ Id=5, Name="Nồi cơm điện Nagakawa NAG0102", Price=890000 },
            new Product{ Id=6, Name="Nồi cơm điện Nagakawa NAG0102", Price=890000 },
            new Product{ Id=7, Name="Nồi cơm điện Nagakawa NAG0102", Price=890000 },
        };
    }
}
