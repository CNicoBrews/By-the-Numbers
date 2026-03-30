using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ByTheNumbers.Domain.Interfaces.Repositories;
using ByTheNumbers.Domain.Models;
using ByTheNumbers.Infrastructure.Configuration;

namespace ByTheNumbers.Infrastructure.Caching;

public class CachedStatsRepository : IStatsRepository
{
    private readonly IStatsRepository _inner;
    private readonly ICacheService _cache;
    private readonly ILogger<CachedStatsRepository> _logger;
    private readonly RedisSettings _settings;

    public CachedStatsRepository(
        IStatsRepository inner,
        ICacheService cache,
        IOptions<RedisSettings> settings,
        ILogger<CachedStatsRepository> logger)
    {
        _inner = inner;
        _cache = cache;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<TeamStats?> GetTeamStatsAsync(string teamName)
    {
        var cacheKey = $"stats:{teamName.ToLowerInvariant().Replace(" ", "_")}";

        var cached = await _cache.GetAsync<TeamStats>(cacheKey);
        if (cached != null)
        {
            _logger.LogInformation("Returning cached stats for {TeamName}", teamName);
            return cached;
        }

        var stats = await _inner.GetTeamStatsAsync(teamName);

        if (stats != null)
        {
            await _cache.SetAsync(cacheKey, stats, TimeSpan.FromMinutes(_settings.Expiration.TeamStatsMinutes));
        }

        return stats;
    }
}
