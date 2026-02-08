using Blazored.LocalStorage;
using Microsoft.Extensions.Caching.Memory;
using PokemonBlazor.Services.Caching;
using System.Text.Json;

namespace PokemonBlazor.Client.Services;

/// <summary>
/// Browser-specific cache service with IndexedDB persistence via LocalStorage
/// and in-memory cache for performance.
/// </summary>
public class BrowserCacheService(IMemoryCache memoryCache, ILocalStorageService localStorage) : ICacheService
{
    private static readonly TimeSpan DefaultMemoryCacheExpiration = TimeSpan.FromHours(1);
    private static readonly TimeSpan DefaultPersistentCacheExpiration = TimeSpan.FromDays(7);

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        // Try in-memory cache first (fastest)
        if (memoryCache.TryGetValue(key, out T? memoryValue))
        {
            return memoryValue;
        }

        // Try persistent storage (IndexedDB via LocalStorage)
        try
        {
            var cachedItem = await localStorage.GetItemAsync<CachedItem<T>>(key, cancellationToken);
            if (cachedItem != null)
            {
                // Check if expired
                if (cachedItem.ExpiresAt > DateTime.UtcNow)
                {
                    // Restore to memory cache for faster subsequent access
                    var remainingTime = cachedItem.ExpiresAt - DateTime.UtcNow;
                    memoryCache.Set(key, cachedItem.Value, remainingTime < DefaultMemoryCacheExpiration
                        ? remainingTime
                        : DefaultMemoryCacheExpiration);

                    return cachedItem.Value;
                }
                else
                {
                    // Expired, remove it
                    await localStorage.RemoveItemAsync(key, cancellationToken);
                }
            }
        }
        catch
        {
            // LocalStorage might be unavailable, continue without it
        }

        return default;
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
    {
        var persistentExpiration = expiration ?? DefaultPersistentCacheExpiration;
        var memoryExpiration = expiration ?? DefaultMemoryCacheExpiration;

        // Set in memory cache
        memoryCache.Set(key, value, memoryExpiration < DefaultMemoryCacheExpiration
            ? memoryExpiration
            : DefaultMemoryCacheExpiration);

        // Set in persistent storage
        try
        {
            var cachedItem = new CachedItem<T>
            {
                Value = value,
                ExpiresAt = DateTime.UtcNow.Add(persistentExpiration)
            };

            await localStorage.SetItemAsync(key, cachedItem, cancellationToken);
        }
        catch
        {
            // LocalStorage might be full or unavailable, continue without it
        }
    }

    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        memoryCache.Remove(key);

        try
        {
            await localStorage.RemoveItemAsync(key, cancellationToken);
        }
        catch
        {
            // Ignore errors
        }
    }

    public async Task<bool> ExistsAsync(string key, CancellationToken cancellationToken = default)
    {
        if (memoryCache.TryGetValue(key, out _))
        {
            return true;
        }

        try
        {
            return await localStorage.ContainKeyAsync(key, cancellationToken);
        }
        catch
        {
            return false;
        }
    }

    public async Task ClearAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await localStorage.ClearAsync(cancellationToken);
        }
        catch
        {
            // Ignore errors
        }
    }

    private class CachedItem<T>
    {
        public T? Value { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
