namespace MVC1.CustomMiddlewares
{
    public class RequestTimingMiddleware
    {
        private readonly RequestDelegate _next;
        public RequestTimingMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)//context is the request context that contains information about the incoming HTTP request and the outgoing HTTP response.
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            await _next.Invoke(context);
            watch.Stop();
            Console.WriteLine($"{context.Request.Path}: {watch.ElapsedMilliseconds} ms");
        }
    }
}
