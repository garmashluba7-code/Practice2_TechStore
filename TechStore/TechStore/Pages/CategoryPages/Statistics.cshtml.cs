using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TechStore.Data;

namespace TechStore.Pages.CategoryPages;

public class StatisticsModel : PageModel
{
    private readonly AppDbContext _context;

    public StatisticsModel(AppDbContext context)
    {
        _context = context;
    }

    public List<CategoryStatistic> Statistics { get; set; } = new();

    public async Task OnGetAsync()
    {
        Statistics = await _context.Products
            .GroupBy(p => p.Category!.Name)
            .Select(g => new CategoryStatistic
            {
                CategoryName = g.Key,
                ProductCount = g.Count(),
                AveragePrice = g.Average(p => p.Price)
            })
            .OrderBy(s => s.CategoryName)
            .ToListAsync();
    }
}

public class CategoryStatistic
{
    public string CategoryName { get; set; } = "";
    public int ProductCount { get; set; }
    public decimal AveragePrice { get; set; }
}