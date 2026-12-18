using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechStore.Models;
using TechStore.Data;

namespace TechStore.Pages.ProductPages;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;
    private const int DefaultPageSize = 5;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty(SupportsGet = true)]
    public string? SearchString { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? CategoryId { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool OnlyInStock { get; set; }

    public string? CurrentSort { get; set; }
    public string NameSort { get; set; } = "";
    public string PriceSort { get; set; } = "";

    public int PageSize { get; set; } = DefaultPageSize;

    public SelectList CategoryOptions { get; set; } = default!;

    public PaginatedList<Product> Products { get; set; } = default!;

    public async Task OnGetAsync(
        string? sortOrder,
        int? pageIndex,
        int? pageSize)
    {
        CurrentSort = sortOrder;

        NameSort = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
        PriceSort = sortOrder == "price" ? "price_desc" : "price";

        PageSize = pageSize is 5 or 10 or 20
            ? pageSize.Value
            : DefaultPageSize;

        CategoryOptions = new SelectList(
            await _context.Categories
                .OrderBy(c => c.Name)
                .ToListAsync(),
            "Id",
            "Name");

        IQueryable<Product> query = _context.Products
            .Include(p => p.Category)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(SearchString))
        {
            query = query.Where(p =>
                p.Name.Contains(SearchString));
        }

        if (CategoryId.HasValue)
        {
            query = query.Where(p =>
                p.CategoryId == CategoryId.Value);
        }

        if (OnlyInStock)
        {
            query = query.Where(p => p.Quantity > 0);
        }

        query = sortOrder switch
        {
            "name_desc" => query.OrderByDescending(p => p.Name),
            "price" => query.OrderBy(p => p.Price),
            "price_desc" => query.OrderByDescending(p => p.Price),
            _ => query.OrderBy(p => p.Name)
        };

        Products = await PaginatedList<Product>.CreateAsync(
            query,
            pageIndex ?? 1,
            PageSize);
    }
}