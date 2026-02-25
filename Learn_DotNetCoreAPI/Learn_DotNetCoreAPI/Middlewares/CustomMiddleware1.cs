namespace Learn_DotNetCoreAPI.Middlewares
{
    public class CustomMiddleware1: IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            //await context.Response.WriteAsync("Custom Middleware Incoming Request \n"); // Exception WriteAsync starts the HTTP response (sends headers + body to client). After that, no middleware down the pipeline can modify headers or status code → exception.
            Console.WriteLine("CustomMiddleware1: Incoming Request");

            await next(context);
            Console.WriteLine("CustomMiddleware1: OutGoing Request");
        }
    }
}
