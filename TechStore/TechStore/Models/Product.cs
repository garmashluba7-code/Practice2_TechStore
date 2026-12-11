using System.ComponentModel.DataAnnotations;

namespace TechStore.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Display(Name = "Назва товару")]
        [Required(ErrorMessage = "Введіть назву товару.")]
        [StringLength(150, MinimumLength = 2,
            ErrorMessage = "Назва повинна містити від 2 до 150 символів.")]
        public string Name { get; set; } = "";

        [Display(Name = "Категорія")]
        [Required(ErrorMessage = "Введіть категорію товару.")]
        public string CategoryName { get; set; } = "";

        [Display(Name = "Ціна")]
        [Range(typeof(decimal), "0.01", "999999999",
    ParseLimitsInInvariantCulture = true,
    ErrorMessage = "Ціна повинна бути більшою за 0.")]
        public decimal Price { get; set; }

        [Display(Name = "Кількість")]
        [Range(0, 100000,
            ErrorMessage = "Кількість повинна бути від 0 до 100000.")]
        public int Quantity { get; set; }

        [Display(Name = "Опис")]
        [StringLength(1000,
            ErrorMessage = "Опис не повинен перевищувати 1000 символів.")]
        public string? Description { get; set; }
        
        [Display(Name = "Артикул SKU")]
        [Required(ErrorMessage = "Введіть артикул.")]
        [RegularExpression(@"^[A-Z]{3}-[0-9]{4}$",
            ErrorMessage = "Артикул повинен мати формат AAA-0000.")]
        public string SKU { get; set; } = "";
    }
}