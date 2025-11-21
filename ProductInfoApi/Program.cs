using ProductInfoApi.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Custom Middleware
app.UseRequestLogging();

// Use() Example
app.Use(async (context, next) =>
{
    Console.WriteLine("Inside Use() - before next()");
    await next();
    Console.WriteLine("Inside Use() - after next()");
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Map() Example
app.Map("/appname", async context =>
{
    var appName = builder.Configuration["AppSettings:ApplicationName"];
    await context.Response.WriteAsync($"Application Name: {appName}");
});

// Conventional MVC routing
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=Index}/{id?}");

app.Run();  // here, dont use asynchronous run
