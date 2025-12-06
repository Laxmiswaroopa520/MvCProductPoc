/*
 * Imagine a Shopping Application where:

Each request needs the current user’s shopping cart → Scoped

Every time we calculate discounts, we want fresh logic → Transient

We want a global configuration / product catalog cache stored once for the whole app → Singleton

We will create these 3 services and inject them into the controller.*/

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ShoppingAppTransientScopedSingleton.Data;
using ShoppingAppTransientScopedSingleton.Interfaces;
using ShoppingAppTransientScopedSingleton.Services;

var builder = WebApplication.CreateBuilder(args);

//  Correct — only DbContextFactory (no AddDbContext)
builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MyDb")));

//  Singleton Cache (safe)
builder.Services.AddSingleton<IAppSettingsCache, AppSettingsCacheService>();

//  Other lifetimes
builder.Services.AddTransient<IDiscountCalculator, DiscountCalculatorService>();
builder.Services.AddScoped<IShoppingCart, ShoppingCartService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Shop}/{action=Index}");

app.Run();
