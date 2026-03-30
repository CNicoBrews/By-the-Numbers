using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ByTheNumbers.Domain.Interfaces.Repositories;
using ByTheNumbers.Domain.Models;
using ByTheNumbers.Infrastructure.Configuration;

namespace ByTheNumbers.Infrastructure.Caching;

public class CachedOddsRepository : IOddsRepository
{
    private readonly IOddsRepository _inner;
    private readonly ICacheService _cache;
    private readonly ILogger<CachedOddsRepository> _logger;
    private readonly RedisSettings _settings;

    public CachedOddsRepository(
        IOddsRepository inner,
        ICacheService cache,
        IOptions<RedisSettings> settings,
        ILogger<CachedOddsRepository> logger)
    {
        _inner = inner;
        _cache = cache;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<List<object>> GetSportsAsync()
    {
        const string cacheKey = "sports:list";

        var cached = await _cache.GetAsync<List<object>>(cacheKey);
        if (cached != null)
        {
            _logger.LogInformation("Returning cached sports list");
            return cached;
        }

        var sports = await _inner.GetSportsAsync();
        await _cache.SetAsync(cacheKey, sports, TimeSpan.FromMinutes(_settings.Expiration.SportsListMinutes));

        return sports;
    }

    public async Task<List<SportEvent>> GetOddsAsync(string sport)
    {
        var cacheKey = $"odds:{sport}";

        var cached = await _cache.GetAsync<List<SportEvent>>(cacheKey);
        if (cached != null)
        {
            _logger.LogInformation("Returning cached odds for {Sport}", sport);
            return cached;
        }

        var odds = await _inner.GetOddsAsync(sport);
        await _cache.SetAsync(cacheKey, odds, TimeSpan.FromMinutes(_settings.Expiration.OddsMinutes));

        return odds;
    }
}
