using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TechStore.Models;
using System.Linq;
using System.Text;
using System.Globalization;

namespace TechStore.Pages.Products
{
    public class IndexModel : PageModel
    {
        public List<Product> Products { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? Search { get; set; }

        public void OnGet()
        {
            var products = ProductStore.GetAll();

            if (!string.IsNullOrWhiteSpace(Search))
            {
                products = products
                    .Where(p => p.Name.Contains(Search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            Products = products;
        }

        public IActionResult OnPostDelete(int id)
        {
            TempData["Message"] = ProductStore.Remove(id)
                ? "Товар видалено."
                : "Товар не знайдено.";

            return RedirectToPage();
        }

        public IActionResult OnGetExport()
        {
            var products = ProductStore.GetAll();

            var csv = new StringBuilder();

            csv.AppendLine("Id;Name;CategoryName;Price;Quantity;Description");

            foreach (var product in products)
            {
                csv.AppendLine(
                    $"{product.Id};" +
                    $"{Escape(product.Name)};" +
                    $"{Escape(product.CategoryName)};" +
                    $"{product.Price.ToString(CultureInfo.InvariantCulture)};" +
                    $"{product.Quantity};" +
                    $"{Escape(product.Description)}"
                );
            }

            var encoding = new UTF8Encoding(true);

            var bytes = encoding.GetPreamble()
                .Concat(encoding.GetBytes(csv.ToString()))
                .ToArray();

            return File(bytes, "text/csv; charset=utf-8", "products.csv");
        }

        private static string Escape(string? value)
        {
            return "\"" + (value ?? "").Replace("\"", "\"\"") + "\"";
        }
    }
}