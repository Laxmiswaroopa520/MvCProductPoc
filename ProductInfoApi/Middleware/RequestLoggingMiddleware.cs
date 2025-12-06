namespace ProductInfoApi.Middleware
{
    //is used to log every incoming request and outgoing response.
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            Console.WriteLine($"[Middleware] Incoming Request: {context.Request.Path}");
            await _next(context);
            Console.WriteLine($"[Middleware] Outgoing Response: {context.Response.StatusCode}");
        }
    }

}
