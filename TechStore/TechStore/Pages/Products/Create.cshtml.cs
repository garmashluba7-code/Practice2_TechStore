using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TechStore.Models;

namespace TechStore.Pages.Products
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        public Product Product { get; set; } = new();

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            // Перевірка унікальності артикулу SKU
            if (ProductStore.GetAll().Any(p =>
                p.SKU.Equals(Product.SKU, StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError(
                    "Product.SKU",
                    "Товар з таким артикулом уже існує."
                );
            }

            // Перевірка всіх правил валідації
            if (!ModelState.IsValid)
            {
                return Page();
            }

            ProductStore.Add(Product);

            TempData["Message"] =
                $"Товар {Product.Name} успішно додано!";

            return RedirectToPage("Index");
        }
    }
}