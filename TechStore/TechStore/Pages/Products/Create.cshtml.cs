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
            if (Product.Quantity < 0)
            {
                ModelState.AddModelError(
                    "Product.Quantity",
                    "Кількість товару не може бути меншою за 0."
                );

                return Page();
            }

            if (string.IsNullOrWhiteSpace(Product.Name))
            {
                ModelState.AddModelError(
                    "Product.Name",
                    "Введіть назву товару."
                );

                return Page();
            }

            ProductStore.Add(Product);

            TempData["Message"] = $"Товар {Product.Name} успішно додано!";

            return RedirectToPage("Index");
        }
    }
}