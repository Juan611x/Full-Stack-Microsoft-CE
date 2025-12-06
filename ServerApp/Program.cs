using Microsoft.Extensions.Caching.Memory;
using ServerApp.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowClient", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Add in-memory cache to reduce load for repeated requests
builder.Services.AddMemoryCache();

var app = builder.Build();

app.UseCors("AllowClient");

const string cacheKey = "productList";
var cacheDuration = TimeSpan.FromSeconds(30);

app.MapGet("/api/productList", (IMemoryCache cache) =>
{
    // Try get cached value
    if (cache.TryGetValue<ProductDto[]>(cacheKey, out var cached))
    {
        return Results.Ok(cached);
    }

    // Build response (in real app this would come from DB)
    var products = new ProductDto[]
    {
        new ProductDto(1, "Laptop", 1200.50, 25, new CategoryDto(101, "Electronics")),
        new ProductDto(2, "Headphones", 50.00, 100, new CategoryDto(102, "Accessories"))
    };

    // Cache the result to reduce repeated work and I/O
    cache.Set(cacheKey, products, new MemoryCacheEntryOptions
    {
        AbsoluteExpirationRelativeToNow = cacheDuration
    });

    return Results.Ok(products);
});

app.Run();