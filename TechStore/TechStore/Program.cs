using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using TechStore.Data;

var builder = WebApplication.CreateBuilder(args);

// Підключення бази даних
builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddQuickGridEntityFrameworkAdapter();

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Підключення Razor Pages
builder.Services.AddRazorPages();

// Налаштування кошика через Session
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Налаштування HTTP
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found",
    createScopeForStatusCodePages: true);

app.UseHttpsRedirection();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapGet("/ping", () => "TechStore працює!");

app.MapStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();