using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ByTheNumbers.Infrastructure.Configuration;

namespace ByTheNumbers.Infrastructure.Caching;

public interface ICacheService
{
    Task<T?> GetAsync<T>(string key) where T : class;
    Task SetAsync<T>(string key, T value, TimeSpan? expiration = null) where T : class;
    Task RemoveAsync(string key);
    Task RemoveByPrefixAsync(string prefix);
}

public class RedisCacheService : ICacheService
{
    private readonly IDistributedCache _cache;
    private readonly ILogger<RedisCacheService> _logger;
    private readonly RedisSettings _settings;

    public RedisCacheService(
        IDistributedCache cache,
        IOptions<RedisSettings> settings,
        ILogger<RedisCacheService> logger)
    {
        _cache = cache;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<T?> GetAsync<T>(string key) where T : class
    {
        try
        {
            var fullKey = $"{_settings.InstanceName}{key}";
            var cached = await _cache.GetStringAsync(fullKey);

            if (cached == null)
            {
                _logger.LogDebug("Cache MISS for key: {Key}", key);
                return null;
            }

            _logger.LogDebug("Cache HIT for key: {Key}", key);
            return JsonSerializer.Deserialize<T>(cached, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Redis cache get failed for key: {Key}", key);
            return null;
        }
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null) where T : class
    {
        try
        {
            var fullKey = $"{_settings.InstanceName}{key}";
            var serialized = JsonSerializer.Serialize(value, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var options = new DistributedCacheEntryOptions();
            if (expiration.HasValue)
            {
                options.AbsoluteExpirationRelativeToNow = expiration;
            }

            await _cache.SetStringAsync(fullKey, serialized, options);
            _logger.LogDebug("Cache SET for key: {Key} (TTL: {TTL})", key, expiration);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Redis cache set failed for key: {Key}", key);
        }
    }

    public async Task RemoveAsync(string key)
    {
        try
        {
            var fullKey = $"{_settings.InstanceName}{key}";
            await _cache.RemoveAsync(fullKey);
            _logger.LogDebug("Cache REMOVE for key: {Key}", key);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Redis cache remove failed for key: {Key}", key);
        }
    }

    public async Task RemoveByPrefixAsync(string prefix)
    {
        _logger.LogDebug("Cache REMOVE by prefix: {Prefix} (no-op for distributed cache)", prefix);
        await Task.CompletedTask;
    }
}
