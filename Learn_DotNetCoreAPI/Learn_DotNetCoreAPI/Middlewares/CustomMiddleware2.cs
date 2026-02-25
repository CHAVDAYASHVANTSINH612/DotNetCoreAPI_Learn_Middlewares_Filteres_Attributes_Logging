namespace Learn_DotNetCoreAPI.Middlewares
{
    public class CustomMiddleware2
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<CustomMiddleware2> _logger;
        public CustomMiddleware2(RequestDelegate next, ILogger<CustomMiddleware2> logger) 
        {
            _next = next;
            _logger = logger;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            _logger.LogInformation("CustomMiddleware2: Incoming Request");
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError( "CustomMiddleware2: An error occurred Exception:  ", ex.Message);
            }
            
            _logger.LogInformation("CustomMiddleware2: OutGoing Request");
        }
    }
}
