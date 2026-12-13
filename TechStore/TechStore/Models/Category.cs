using System.ComponentModel.DataAnnotations;

namespace TechStore.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введіть назву категорії.")]
        [StringLength(100)]
        public string Name { get; set; } = "";

        [StringLength(500)]
        public string? Description { get; set; }

        public List<Product> Products { get; set; } = new();
    }
}