using Microsoft.EntityFrameworkCore;
using ProductInfoApi.Data;          // using DBCOntext class
using ProductInfoApi.Extensions;
using ProductInfoApi.Middleware;


var builder = WebApplication.CreateBuilder(args);       //creates the WebApplicationBuilder which configures host, logging, configuration (appsettings.json, env vars, command-line), and the DI container (IServiceCollection).

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ProductDbContext>(options =>              // Adding DBCONtext
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);



builder.Services.AddAuthentication("MyCookieAuth")          // Adding authentication and authorization..   "MyCookieAuth" is your authentication scheme name"
                                                            //Whenever a user logs in, create a cookie using the scheme MyCookieAuth.
    .AddCookie("MyCookieAuth", options =>
    {
        options.Cookie.Name = "MyAppAuthCookie";
        options.LoginPath = "/Auth/Login";                           // where user goes when not logged in
        options.AccessDeniedPath = "/Auth/Denied";              // for forbidden pages  User logged in but role:: NOT Admin → goes to /Auth/Denied.
        options.ExpireTimeSpan = TimeSpan.FromMinutes(20);      // Session timeout 20 minutes of inactivity
    });

builder.Services.AddAuthorization();



var app = builder.Build();

// Custom Middleware
app.UseRequestLogging();                     //log incoming requests (path, headers, client IP, maybe response status/time).

app.Use(async (context, next) =>
{
    Console.WriteLine("Inside Use() - before next()");
    await next();                                            //transfers control to the next middleware in the pipeline.
    Console.WriteLine("Inside Use() - after next()");
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();              //adds the HSTS header (HTTP Strict Transport Security) telling browsers to use HTTPS for the domain. Only apply in production
}
app.UseHttpsRedirection();              //redirect incoming HTTP requests to HTTPS

app.UseStaticFiles();

app.UseRouting();
//app.UseAuthorization();               //when you put authorization first it is not validating the user data..
app.UseAuthentication();                // enables reading/writing cookies
app.UseAuthorization();                  // enables [Authorize]


app.Map("/appname", async context =>                //This creates a special URL endpoint in your app.   https://localhost:7040/appname
{
    var appName = builder.Configuration["AppSettings:ApplicationName"];
    await context.Response.WriteAsync($"Application Name: {appName}");
});

                                                        // Conventional MVC routing
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=Index}/{id?}");

app.Run();                                            // here, dont use asynchronous run
                                                         //starts the web server and blocks the current thread until the host shuts down. It is a synchronous call that internally runs the host.
