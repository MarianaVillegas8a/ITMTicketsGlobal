using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using YarpGateway.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("control-multitudes", fixOptions =>
    {
        fixOptions.PermitLimit = 10; 
        fixOptions.Window = TimeSpan.FromSeconds(1); 
        fixOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        fixOptions.QueueLimit = 2; 
    });

    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        context.HttpContext.Response.ContentType = "application/json";
        await context.HttpContext.Response.WriteAsync("{\"error\": \"Preventa congestionada. Demasiadas peticiones desde tu dispositivo. Espera 1 segundo.\"}", token);
    };
});

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));


builder.Services.AddSignalR();

var app = builder.Build();

app.UseRateLimiter();

app.MapHub<TicketHub>("/ticketHub");

app.MapReverseProxy();

app.Run();