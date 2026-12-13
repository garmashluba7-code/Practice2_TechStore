using Microsoft.EntityFrameworkCore;
using TechStore.Data;

var builder = WebApplication.CreateBuilder(args);

// Підключення бази даних
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapGet("/ping", () => "TechStore працює!");

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();