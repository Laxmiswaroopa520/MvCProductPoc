using Microsoft.AspNetCore.Http;
using System.Diagnostics.Metrics;
using System.Threading.Tasks;

namespace IntroExampleMVC.Middlewares
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        //You didn’t call this method manually.  ASP.NET Core calls it for you automatically.
        public async Task InvokeAsync(HttpContext context)      //HttpContext is an object that contains all information about the current HTTP request and response, such as URL,headers,http methods (get/post)
        {
            // 1. BEFORE calling next middleware
            Console.WriteLine($"Incoming Request: {context.Request.Path}");
           

            //context.Request = the HTTP request
            // Path = the part of the URL after the domain

            await _next(context);

            // 2. AFTER next middleware finishes
            Console.WriteLine("Response Sent to Client");
        }
    }
}
