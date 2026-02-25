namespace Learn_DotNetCoreAPI.Middlewares
{
    public class PerformanceMonitoringMiddleware
    {

        private readonly RequestDelegate _next;
        public PerformanceMonitoringMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Start the timer
            var startTime = DateTime.UtcNow;
            // Process the request
            await _next(context);
            // Calculate duration
            var duration = DateTime.UtcNow - startTime;

            // Log the performance
            Console.WriteLine($" {context.Request.Path} took {duration.TotalMilliseconds:F2}ms");
        }
    }
}
