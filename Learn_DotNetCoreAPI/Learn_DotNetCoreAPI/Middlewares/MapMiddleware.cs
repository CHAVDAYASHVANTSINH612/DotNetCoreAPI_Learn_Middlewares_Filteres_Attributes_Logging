namespace Learn_DotNetCoreAPI.Middlewares
{
    public static class MapMiddleware
    {
        public static void MapOtherFIleMiddleware(this IApplicationBuilder app)
        {
            app.Use(async (context, next) =>
            {
                await context.Response.WriteAsync("Map Method From another file \n");
                await next();
            });
        }
    }
}
