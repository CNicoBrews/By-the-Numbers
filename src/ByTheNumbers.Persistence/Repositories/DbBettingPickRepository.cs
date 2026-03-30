using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ByTheNumbers.Domain.Interfaces.Repositories;
using ByTheNumbers.Domain.Models;
using ByTheNumbers.Persistence.Data;
using ByTheNumbers.Persistence.Entities;

namespace ByTheNumbers.Persistence.Repositories;

public class DbBettingPickRepository : IBettingPickRepository
{
    private readonly ByTheNumbersDbContext _dbContext;
    private readonly ILogger<DbBettingPickRepository> _logger;

    public DbBettingPickRepository(ByTheNumbersDbContext dbContext, ILogger<DbBettingPickRepository> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task SavePickAsync(BettingPick pick)
    {
        var entity = MapToEntity(pick);
        _dbContext.BettingPicks.Add(entity);
        await _dbContext.SaveChangesAsync();
        _logger.LogInformation("Saved pick for {Home} vs {Away} to database", pick.HomeTeam, pick.AwayTeam);
    }

    public async Task SavePicksAsync(IEnumerable<BettingPick> picks)
    {
        var entities = picks.Select(MapToEntity).ToList();
        _dbContext.BettingPicks.AddRange(entities);
        await _dbContext.SaveChangesAsync();
        _logger.LogInformation("Saved {Count} picks to database", entities.Count);
    }

    public async Task<List<BettingPick>> GetRecentPicksAsync(string sport, int count = 20)
    {
        var entities = await _dbContext.BettingPicks
            .Where(p => p.Sport == sport)
            .OrderByDescending(p => p.CreatedAt)
            .Take(count)
            .ToListAsync();

        return entities.Select(MapToDomain).ToList();
    }

    public async Task<List<BettingPick>> GetPickHistoryAsync(string sport, DateTime from, DateTime to)
    {
        var entities = await _dbContext.BettingPicks
            .Where(p => p.Sport == sport && p.CreatedAt >= from && p.CreatedAt <= to)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return entities.Select(MapToDomain).ToList();
    }

    private static BettingPickEntity MapToEntity(BettingPick pick)
    {
        return new BettingPickEntity
        {
            Sport = pick.Sport,
            HomeTeam = pick.HomeTeam,
            AwayTeam = pick.AwayTeam,
            CommenceTime = pick.CommenceTime,
            RecommendedPick = pick.RecommendedPick,
            ConfidenceScore = pick.ConfidenceScore,
            Reasoning = pick.Reasoning,
            FactorsJson = JsonSerializer.Serialize(pick.Factors)
        };
    }

    private static BettingPick MapToDomain(BettingPickEntity entity)
    {
        return new BettingPick
        {
            Sport = entity.Sport,
            HomeTeam = entity.HomeTeam,
            AwayTeam = entity.AwayTeam,
            CommenceTime = entity.CommenceTime,
            RecommendedPick = entity.RecommendedPick,
            ConfidenceScore = entity.ConfidenceScore,
            Reasoning = entity.Reasoning,
            Factors = JsonSerializer.Deserialize<List<string>>(entity.FactorsJson) ?? new()
        };
    }
}
