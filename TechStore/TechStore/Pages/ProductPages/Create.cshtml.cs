using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechStore.Models;
using TechStore.Data;

namespace TechStore.Pages.ProductPages;

public class CreateModel : PageModel
{
    private readonly AppDbContext _context;

    public CreateModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Product Product { get; set; } = default!;

    public SelectList CategoryOptions { get; set; } = default!;

    private async Task LoadCategoriesAsync()
    {
        CategoryOptions = new SelectList(
            await _context.Categories.OrderBy(c => c.Name).ToListAsync(),
            "Id",
            "Name",
            Product?.CategoryId
        );
    }

    public async Task<IActionResult> OnGetAsync()
    {
        await LoadCategoriesAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync();
            return Page();
        }

        _context.Products.Add(Product);
        await _context.SaveChangesAsync();

        TempData["Message"] = "Товар успішно додано.";

        return RedirectToPage("./Index");
    }
}