namespace Learn_DotNetCoreAPI.Middlewares
{
    public static class MiddlewareExtensions
    {
        public static IApplicationBuilder UseCustomMiddleware2(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<CustomMiddleware2>();
        }

        public static IApplicationBuilder UsePerformanceMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<PerformanceMonitoringMiddleware>();

        }

        public static IApplicationBuilder UseShortCircuitMiddleware(this IApplicationBuilder builder) 
        {
                return builder.UseMiddleware<ShortCircuitMiddleware>();
        }
    }
}
