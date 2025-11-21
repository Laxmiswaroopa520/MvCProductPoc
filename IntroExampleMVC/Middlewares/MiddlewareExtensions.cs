using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace IntroExampleMVC.Middlewares
{
    public static class MiddlewareExtensions
    {
        public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder app)
        {
            return app.UseMiddleware<RequestLoggingMiddleware>(); // calls requestloggingmiddleware.cs
      /*  UseMiddleware<T> tells ASP.NET Core:

            1. Add this middleware to the pipeline.
            2. When a request comes, execute this middleware before the next one.

        */


        }
    }
}

// IApplicationBuilder is a Core interface that is used to build the request pipeline.
// It lets you add middlewares using: Use(), Map(), Run(), UseMiddleware()