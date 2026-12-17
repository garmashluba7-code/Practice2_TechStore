using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechStore.Models;
using TechStore.Data;

namespace TechStore.Pages.ProductPages;

public class EditModel : PageModel
{
    private readonly AppDbContext _context;

    public EditModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Product Product { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound();

        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null) return NotFound();

        Product = product;

        ViewData["CategoryId"] = new SelectList(
            _context.Categories, "Id", "Name", Product.CategoryId);

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            ViewData["CategoryId"] = new SelectList(
                _context.Categories, "Id", "Name", Product.CategoryId);
            return Page();
        }

        var productToUpdate = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == Product.Id);

        if (productToUpdate == null) return NotFound();

        // Перевірка версії товару
        if (Product.RowVersion == null ||
            !Product.RowVersion.SequenceEqual(
                productToUpdate.RowVersion ?? Array.Empty<byte>()))
        {
            ModelState.AddModelError(
                string.Empty,
                "Товар було змінено іншим користувачем. " +
                "Оновіть сторінку та повторіть редагування.");

            ViewData["CategoryId"] = new SelectList(
                _context.Categories, "Id", "Name", Product.CategoryId);

            return Page();
        }

        bool updated = await TryUpdateModelAsync<Product>(
            productToUpdate,
            "Product",
            p => p.Name,
            p => p.SKU,
            p => p.Price,
            p => p.Quantity,
            p => p.Description,
            p => p.CategoryId
        );

        if (!updated)
        {
            ViewData["CategoryId"] = new SelectList(
                _context.Categories, "Id", "Name", Product.CategoryId);
            return Page();
        }

        _context.Entry(productToUpdate)
            .Property(p => p.RowVersion).OriginalValue =
            Product.RowVersion;

        try
        {
            await _context.SaveChangesAsync();

            TempData["Message"] = "Товар успішно відредаговано.";
            return RedirectToPage("./Index");
        }
        catch (DbUpdateConcurrencyException)
        {
            ModelState.AddModelError(
                string.Empty,
                "Товар було змінено іншим користувачем. " +
                "Оновіть сторінку та повторіть редагування.");

            ViewData["CategoryId"] = new SelectList(
                _context.Categories, "Id", "Name", Product.CategoryId);

            return Page();
        }
    }
}