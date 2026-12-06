using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TechStore.Pages.Categories
{
    public class InfoModel : PageModel
    {
        public string? Category { get; set; }

        public void OnGet(string? category)
        {
            Category = category;
        }
    }
}