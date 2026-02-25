namespace Learn_DotNetCoreAPI.Middlewares
{
    public class ShortCircuitMiddleware : IMiddleware
    {

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            if (context.Request.Path.StartsWithSegments("/admin"))
            {
                // Stop here - don't call _next
                context.Response.StatusCode = 403;
                await context.Response.WriteAsync("Access Denied");
                return; // Exit without calling _next
            }

            await next(context);
        }

    }
}
