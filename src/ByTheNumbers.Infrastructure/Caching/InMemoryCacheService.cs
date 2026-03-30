using System.Collections.Concurrent;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace ByTheNumbers.Infrastructure.Caching;

public class InMemoryCacheService : ICacheService
{
    private readonly ConcurrentDictionary<string, (string Value, DateTime? Expiry)> _cache = new();
    private readonly ILogger<InMemoryCacheService> _logger;

    public InMemoryCacheService(ILogger<InMemoryCacheService> logger)
    {
        _logger = logger;
    }

    public Task<T?> GetAsync<T>(string key) where T : class
    {
        if (_cache.TryGetValue(key, out var entry))
        {
            if (entry.Expiry.HasValue && entry.Expiry.Value < DateTime.UtcNow)
            {
                _cache.TryRemove(key, out _);
                _logger.LogDebug("In-memory cache EXPIRED for key: {Key}", key);
                return Task.FromResult<T?>(null);
            }

            _logger.LogDebug("In-memory cache HIT for key: {Key}", key);
            return Task.FromResult(JsonSerializer.Deserialize<T>(entry.Value, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }));
        }

        _logger.LogDebug("In-memory cache MISS for key: {Key}", key);
        return Task.FromResult<T?>(null);
    }

    public Task SetAsync<T>(string key, T value, TimeSpan? expiration = null) where T : class
    {
        var serialized = JsonSerializer.Serialize(value, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        var expiry = expiration.HasValue ? DateTime.UtcNow.Add(expiration.Value) : (DateTime?)null;
        _cache[key] = (serialized, expiry);
        _logger.LogDebug("In-memory cache SET for key: {Key}", key);

        return Task.CompletedTask;
    }

    public Task RemoveAsync(string key)
    {
        _cache.TryRemove(key, out _);
        return Task.CompletedTask;
    }

    public Task RemoveByPrefixAsync(string prefix)
    {
        var keysToRemove = _cache.Keys.Where(k => k.StartsWith(prefix)).ToList();
        foreach (var key in keysToRemove)
        {
            _cache.TryRemove(key, out _);
        }
        return Task.CompletedTask;
    }
}
