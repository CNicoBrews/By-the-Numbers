using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ByTheNumbers.Domain.Interfaces.Repositories;
using ByTheNumbers.Domain.Models;
using ByTheNumbers.Persistence.Data;
using ByTheNumbers.Persistence.Entities;

namespace ByTheNumbers.Persistence.Repositories;

public class DbSportEventRepository : ISportEventRepository
{
    private readonly ByTheNumbersDbContext _dbContext;
    private readonly ILogger<DbSportEventRepository> _logger;

    public DbSportEventRepository(ByTheNumbersDbContext dbContext, ILogger<DbSportEventRepository> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task SaveEventsAsync(List<SportEvent> events)
    {
        foreach (var sportEvent in events)
        {
            var existing = await _dbContext.SportEvents.FindAsync(sportEvent.Id);

            if (existing != null)
            {
                existing.Sport = sportEvent.Sport;
                existing.HomeTeam = sportEvent.HomeTeam;
                existing.AwayTeam = sportEvent.AwayTeam;
                existing.CommenceTime = sportEvent.CommenceTime;
                existing.OddsJson = JsonSerializer.Serialize(sportEvent.Bookmakers);
                existing.LastUpdated = DateTime.UtcNow;
            }
            else
            {
                _dbContext.SportEvents.Add(new SportEventEntity
                {
                    ExternalId = sportEvent.Id,
                    Sport = sportEvent.Sport,
                    HomeTeam = sportEvent.HomeTeam,
                    AwayTeam = sportEvent.AwayTeam,
                    CommenceTime = sportEvent.CommenceTime,
                    OddsJson = JsonSerializer.Serialize(sportEvent.Bookmakers),
                    LastUpdated = DateTime.UtcNow
                });
            }
        }

        await _dbContext.SaveChangesAsync();
        _logger.LogInformation("Saved/updated {Count} sport events to database", events.Count);
    }

    public async Task<List<SportEvent>> GetEventsBySportAsync(string sport)
    {
        var entities = await _dbContext.SportEvents
            .Where(e => e.Sport == sport && e.CommenceTime > DateTime.UtcNow)
            .OrderBy(e => e.CommenceTime)
            .ToListAsync();

        return entities.Select(e => new SportEvent
        {
            Id = e.ExternalId,
            Sport = e.Sport,
            HomeTeam = e.HomeTeam,
            AwayTeam = e.AwayTeam,
            CommenceTime = e.CommenceTime,
            Bookmakers = JsonSerializer.Deserialize<List<Bookmaker>>(e.OddsJson) ?? new()
        }).ToList();
    }
}
