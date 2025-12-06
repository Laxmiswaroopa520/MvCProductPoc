using Microsoft.EntityFrameworkCore;
using System;
using TransientScopedSingleton.Data;
using TransientScopedSingleton.Models;
using TransientScopedSingleton.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Register DI lifetimes
builder.Services.AddTransient<TransientService>();
builder.Services.AddScoped<ScopedService>();
builder.Services.AddSingleton<SingletonService>();

// DbContext (scoped by default)
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseInMemoryDatabase("TestDb");          //Note: In-memory DB stores data only in RAM; restarting the app clears it.
                                                    // No migrations are required with the in-memory provider.
});

var app = builder.Build();

// Configure HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Lifetime}/{action=Index}/{id?}");

app.Run();
