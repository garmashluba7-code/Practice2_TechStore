using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TechStore.Models;
using TechStore.Data;
using System.Text;
using System.Globalization;

namespace TechStore.Pages.Products
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public List<Product> Products { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? Search { get; set; }

        public async Task OnGetAsync()
        {
            var query = _context.Products
                .Include(p => p.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(Search))
            {
                query = query.Where(p =>
                    p.Name.Contains(Search));
            }

            Products = await query.ToListAsync();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Товар видалено.";
            }
            else
            {
                TempData["Message"] = "Товар не знайдено.";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnGetExportAsync()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .ToListAsync();

            var csv = new StringBuilder();

            csv.AppendLine("Id;Name;CategoryName;Price;Quantity;Description");

            foreach (var product in products)
            {
                csv.AppendLine(
                    $"{product.Id};" +
                    $"{Escape(product.Name)};" +
                    $"{Escape(product.Category?.Name)};" +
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