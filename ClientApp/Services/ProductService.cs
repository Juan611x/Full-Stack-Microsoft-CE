using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace ClientApp.Services;

public class ProductService
{
    private readonly HttpClient _http;
    private Product[]? _cache;
    private DateTime _cacheExpiry = DateTime.MinValue;
    private Task<Product[]>? _inflight;
    private readonly object _lock = new();
    private readonly TimeSpan _cacheDuration;

    public ProductService(HttpClient http)
    {
        _http = http;
        _cacheDuration = TimeSpan.FromSeconds(30); // adjust as needed
    }

    // Returns cached data when fresh, coalesces concurrent requests, and supports forced refresh
    public Task<Product[]> GetProductsAsync(bool forceRefresh = false)
    {
        if (!forceRefresh && _cache is not null && DateTime.UtcNow < _cacheExpiry)
        {
            return Task.FromResult(_cache);
        }

        lock (_lock)
        {
            if (_inflight is not null)
                return _inflight;

            _inflight = FetchAndCacheAsync();
        }

        return _inflight;
    }

    private async Task<Product[]> FetchAndCacheAsync()
    {
        try
        {
            var result = await _http.GetFromJsonAsync<Product[]>("http://localhost:5200/api/productList")
                         ?? Array.Empty<Product>();

            lock (_lock)
            {
                _cache = result;
                _cacheExpiry = DateTime.UtcNow + _cacheDuration;
            }

            return result;
        }
        finally
        {
            lock (_lock)
            {
                _inflight = null;
            }
        }
    }

    public void InvalidateCache()
    {
        lock (_lock)
        {
            _cache = null;
            _cacheExpiry = DateTime.MinValue;
        }
    }
}

// Client-side models (match server DTO shape)
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Price { get; set; }
    public int Stock { get; set; }
    public Category Category { get; set; } = new();
}

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}