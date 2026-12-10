using System.Collections.Generic;
using System.Linq;

namespace TechStore.Models
{
    public static class ProductStore
    {
        private static List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "ASUS VivoBook", CategoryName = "Ноутбуки", Price = 25000, Quantity = 3, Description = "Ноутбук для навчання та роботи" },
            new Product { Id = 2, Name = "Samsung Monitor", CategoryName = "Монітори", Price = 6500, Quantity = 8, Description = "Монітор для комп'ютера" },
            new Product { Id = 3, Name = "Logitech K380", CategoryName = "Клавіатури", Price = 1800, Quantity = 2, Description = "Бездротова клавіатура" },
            new Product { Id = 4, Name = "HP Pavilion", CategoryName = "Ноутбуки", Price = 28000, Quantity = 6, Description = "Сучасний ноутбук" },
            new Product { Id = 5, Name = "Acer Monitor", CategoryName = "Монітори", Price = 7200, Quantity = 4, Description = "Якісний монітор" },
            new Product { Id = 6, Name = "Logitech Mouse", CategoryName = "Миші", Price = 900, Quantity = 10, Description = "Комп'ютерна мишка" },
            new Product { Id = 7, Name = "Lenovo IdeaPad", CategoryName = "Ноутбуки", Price = 23000, Quantity = 1, Description = "Ноутбук для повсякденних завдань" },
            new Product { Id = 8, Name = "A4Tech Mouse", CategoryName = "Миші", Price = 500, Quantity = 7, Description = "Зручна дротова мишка" }
        };

        public static List<Product> GetAll()
        {
            return products;
        }

        public static Product? Find(int id)
        {
            return products.FirstOrDefault(p => p.Id == id);
        }

        public static void Add(Product product)
        {
            product.Id = products.Max(p => p.Id) + 1;
            products.Add(product);
        }

        public static bool Remove(int id)
        {
            var product = Find(id);

            if (product == null)
                return false;

            products.Remove(product);
            return true;
        }
    }
}