using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ByTheNumbers.Domain.Interfaces.Repositories;
using ByTheNumbers.Domain.Models;
using ByTheNumbers.Persistence.Data;

namespace ByTheNumbers.Persistence.Repositories;

public class DbTeamStatsRepository : IStatsRepository
{
    private readonly ByTheNumbersDbContext _dbContext;
    private readonly ILogger<DbTeamStatsRepository> _logger;

    public DbTeamStatsRepository(ByTheNumbersDbContext dbContext, ILogger<DbTeamStatsRepository> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<TeamStats?> GetTeamStatsAsync(string teamName)
    {
        _logger.LogInformation("Fetching team stats from database for: {TeamName}", teamName);

        var entity = await _dbContext.TeamStats
            .Where(t => EF.Functions.ILike(t.TeamName, $"%{teamName}%"))
            .OrderByDescending(t => t.LastUpdated)
            .FirstOrDefaultAsync();

        if (entity == null)
        {
            _logger.LogWarning("Team '{TeamName}' not found in database", teamName);
            return null;
        }

        return new TeamStats
        {
            TeamName = entity.TeamName,
            GamesPlayed = entity.GamesPlayed,
            Wins = entity.Wins,
            Losses = entity.Losses,
            WinPercentage = entity.WinPercentage,
            PointsPerGame = entity.PointsPerGame,
            PointsAllowedPerGame = entity.PointsAllowedPerGame,
            HomeWins = entity.HomeWins,
            HomeLosses = entity.HomeLosses,
            HomeWinPercentage = entity.HomeWinPercentage,
            AwayWins = entity.AwayWins,
            AwayLosses = entity.AwayLosses,
            AwayWinPercentage = entity.AwayWinPercentage
        };
    }
}
