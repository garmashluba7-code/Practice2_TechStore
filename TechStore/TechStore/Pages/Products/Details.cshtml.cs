using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TechStore.Models;

namespace TechStore.Pages.Products
{
    public class DetailsModel : PageModel
    {
        public Product? Product { get; set; }

        public IActionResult OnGet(int id)
        {
            var product = ProductStore.Find(id);

            if (product == null)
            {
                return NotFound();
            }

            Product = product;

            return Page();
        }

        public IActionResult OnPostAddToCart(int id)
        {
            var product = ProductStore.Find(id);

            if (product == null)
            {
                return NotFound();
            }

            TempData["Message"] = "Додано до кошика";

            return RedirectToPage(new { id });
        }
    }
}