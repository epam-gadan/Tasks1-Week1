using CartService.Application.Interfaces.Repositories;
using CartService.Application.Interfaces.Services;
using CartService.Application.Services;
using CartService.Infrastructure.Repositories;
using Microsoft.OpenApi.Models;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Cart Service API",
        Version = "v1",
        Description = "Manages shopping cart items. Cart IDs are generated and maintained on the client side."
    });
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath)) c.IncludeXmlComments(xmlPath);
});

var liteDbPath = builder.Configuration.GetValue<string>("LiteDb:Path") ?? "carts.db";
builder.Services.AddSingleton<ICartRepository>(_ => new LiteDbCartRepository(liteDbPath));
builder.Services.AddScoped<ICartService, CartService.Application.Services.CartService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Cart Service API v1");
    c.RoutePrefix = string.Empty;
});

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
