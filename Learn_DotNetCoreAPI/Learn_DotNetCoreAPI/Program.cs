using System.Runtime.CompilerServices;
using Learn_DotNetCoreAPI.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen();

//senario 1: service requires connection string :

//Way 1:
// Get connection string from configuration
//string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;

// Register your service with the connection string
//builder.Services.AddScoped<IMyService, MyService>(provider => new MyService(connectionString));
//OR (Direct Constructor Injection)
//builder.Services.AddScoped<MyService>(sp => new MyService(connectionString));

//Way2:  Inject IConfiguration in Constructor
//builder.Services.AddScoped<IMyService, MyService>();
// In MyService class, you can inject IConfiguration and get the connection string there.
/*MyService.cs
    public class MyService : IMyService
    {
        private readonly string _connectionString;

        public MyService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }
    }*/

// Way 3: Using Options Pattern  (Best Way) (Recommended for Testability, Decoupling, Type safety):
/* 
    Step1: Define a class to hold your settings
        DatabaseSettings.cs:
        public class DatabaseSettings
        {
            public string ConnectionString { get; set; } = string.Empty;
        }

    Step2: Program.cs
        // Register options
        builder.Services.Configure<DatabaseSettings>(
            builder.Configuration.GetSection("DatabaseSettings"));
        
        // Simple registration
        builder.Services.AddScoped<IMyService, MyService>();
        
    Step3: Inject IOptions<DatabaseSettings> in MyService
        MySertvice.cs:
        
        using Microsoft.Extensions.Options;
        public class MyService : IMyService
        {
            private readonly string _connectionString;
        
            public MyService(IOptions<DatabaseSettings> options)
            {
                _connectionString = options.Value.ConnectionString;
            }
        }
*/


builder.Services.AddTransient<CustomMiddleware1>(); // Registering custom middleware as a service (for IMiddleware based middleware)
builder.Services.AddTransient<ShortCircuitMiddleware>();


var app = builder.Build();   //y after this line we can add middleware. above this line we can add services (dependency injection).


Console.WriteLine("Hello World!"); // this only runs once when the application starts, not on every request.


//Middleware: is a software component that is assembled into an application pipeline to handle requests and responses. Each component chooses whether to pass the request

/* Use()   The Use Extension Method in ASP.NET Core Application allows us to add a new middleware component which may call the next middleware component in the request processing pipeline.
        * public static IApplicationBuilder Use(this IApplicationBuilder app, Func<HttpContext, RequestDelegate, Task> middleware);
        * public static IApplicationBuilder Use(this IApplicationBuilder app, Func<HttpContext, Func<Task>, Task> middleware);

Run():   middleware which will not call the next middleware components in the request processing pipeline.
        * public static void Run(this IApplicationBuilder app, RequestDelegate handler);

Map() : insert some specific middleware logic for some specific URL
        * public static IApplicationBuilder Map(this IApplicationBuilder app, string pathMatch, Action<IApplicationBuilder> configuration);
        * public static IApplicationBuilder Map(this IApplicationBuilder app, PathString pathMatch, bool preserveMatchedPathSegment, Action<IApplicationBuilder> configuration);
            * 
            * pathMatch: The request path to match.
            * preserveMatchedPathSegment: if false, matched path would be removed from Request.Path and added to Request.PathBase.
*/

//Program 1: inline mmultiple middleware Use() and Run()
/*
app.Use(async (context, next) =>
    {
        await context.Response.WriteAsync("Use Middleware1 Incoming Request \n");
        await next();
        await context.Response.WriteAsync("Use Middleware1 Outgoing Response \n"); //executed in LIFO order after Run() middleware is executed
    });
    app.Use(async (context, next) =>
    {
        await context.Response.WriteAsync("Use Middleware2 Incoming Request \n");
        await next();
        await context.Response.WriteAsync("Use Middleware2 Outgoing Response \n"); //executed in LIFO order after Run() middleware is executed
    });

    app.Run(async context => {
        await context.Response.WriteAsync("Run Middleware3 Request Handled and Response Generated\n");
    });
*/
/* Output : 
    Use Middleware1 Incoming Request 
    Use Middleware2 Incoming Request 
    Run Middleware3 Request Handled and Response Generated
    Use Middleware2 Outgoing Response 
    Use Middleware1 Outgoing Response  */


// Program 2: Map middleware for specific URL

app.Map("/inlineMap", app =>
{
    app.Use(async (context, next) =>
    {
        await context.Response.WriteAsync("Specific URL Logic Middleware using In Line Map Method \n");
        await next();
    });
});

app.Map("/infileMap", MapInFileMiddleware);

app.Map("/otherfileMap", app =>
{
    app.MapOtherFIleMiddleware();
});



//Program3: Custom Middleware in separate file 

//Type 1: Using IMiddleware Interface (Recommended for better testability and DI support)

// 1. create middelware  2. registered service above :services.AddTransient<MyCustomMiddleware1>(); 3.use it in pipeline
app.UseMiddleware<CustomMiddleware1>();

// Type 2: Using RequestDelegate 
//app.UseMiddleware<CustomMiddleware2>();

// Type2 way2 for using middlewares : Using Extension Method (Recommended for better readability and reusability)
app.UseCustomMiddleware2(); // Extension method for CustomMiddleware2


app.UsePerformanceMiddleware();

//Short circute middleware: where we don't call next middleware

app.UseShortCircuitMiddleware();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();   // add custom middlewares before MapControllers()

app.Run();

void MapInFileMiddleware(IApplicationBuilder builder)
{
    builder.Use(async (context, next) =>
    {
        await context.Response.WriteAsync("In File Map Method \n");
        await next();
    });
}
