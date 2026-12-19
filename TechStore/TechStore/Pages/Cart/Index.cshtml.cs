using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TechStore.Data;

namespace TechStore.Pages.Cart;

public class IndexModel : PageModel
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    private const string CartKey = "TechStoreCart";

    public IndexModel(IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public List<CartItem> Items { get; set; } = new();

    public decimal Total => Items.Sum(x => x.Price * x.Quantity);

    private List<CartItem> GetCart()
    {
        var json = HttpContext.Session.GetString(CartKey);

        return string.IsNullOrEmpty(json)
            ? new List<CartItem>()
            : JsonSerializer.Deserialize<List<CartItem>>(json) ?? new();
    }

    private void SaveCart(List<CartItem> cart)
    {
        HttpContext.Session.SetString(
            CartKey,
            JsonSerializer.Serialize(cart));
    }

    public void OnGet()
    {
        Items = GetCart();
    }

    public async Task<IActionResult> OnPostAddAsync(int id)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();

        var product = await db.Products
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
            return NotFound();

        var cart = GetCart();

        var item = cart.FirstOrDefault(x => x.ProductId == id);

        if (item == null)
        {
            cart.Add(new CartItem
            {
                ProductId = product.Id,
                Name = product.Name,
                Price = product.Price,
                Quantity = 1
            });
        }
        else
        {
            item.Quantity++;
        }

        SaveCart(cart);

        return RedirectToPage();
    }

    public IActionResult OnPostUpdate(int id, int quantity)
    {
        var cart = GetCart();

        var item = cart.FirstOrDefault(x => x.ProductId == id);

        if (item != null)
        {
            if (quantity <= 0)
                cart.Remove(item);
            else
                item.Quantity = quantity;
        }

        SaveCart(cart);

        return RedirectToPage();
    }

    public IActionResult OnPostRemove(int id)
    {
        var cart = GetCart();

        cart.RemoveAll(x => x.ProductId == id);

        SaveCart(cart);

        return RedirectToPage();
    }

    public IActionResult OnPostClear()
    {
        SaveCart(new List<CartItem>());

        return RedirectToPage();
    }
}

public class CartItem
{
    public int ProductId { get; set; }

    public string Name { get; set; } = "";

    public decimal Price { get; set; }

    public int Quantity { get; set; }
}