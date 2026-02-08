using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace PokemonBlazor.Services.Caching;

/// <summary>
/// Multi-layer cache service with in-memory (fast) and local storage (persistent) support.
/// Note: This base implementation uses only MemoryCache.
/// Browser-specific persistent storage will be added in Client project using Blazored.LocalStorage.
/// </summary>
public class HybridCacheService(IMemoryCache memoryCache) : ICacheService
{
    private static readonly TimeSpan DefaultExpiration = TimeSpan.FromHours(1);

    public Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        // Try in-memory cache first
        if (memoryCache.TryGetValue(key, out T? value))
        {
            return Task.FromResult(value);
        }

        return Task.FromResult<T?>(default);
    }

    public Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
    {
        var cacheExpiration = expiration ?? DefaultExpiration;
        memoryCache.Set(key, value, cacheExpiration);
        return Task.CompletedTask;
    }

    public Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        memoryCache.Remove(key);
        return Task.CompletedTask;
    }

    public Task<bool> ExistsAsync(string key, CancellationToken cancellationToken = default)
    {
        var exists = memoryCache.TryGetValue(key, out _);
        return Task.FromResult(exists);
    }

    public Task ClearAsync(CancellationToken cancellationToken = default)
    {
        // MemoryCache doesn't have a built-in clear method
        // In practice, we'd track keys or recreate the cache
        // For now, this is a no-op; specific keys can be removed as needed
        return Task.CompletedTask;
    }
}
