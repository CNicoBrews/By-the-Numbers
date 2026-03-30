using Microsoft.Extensions.Logging;
using ByTheNumbers.Domain.Models;
using ByTheNumbers.Domain.Interfaces.Repositories;
using ByTheNumbers.Domain.Interfaces.Services;
using ByTheNumbers.Domain.Interfaces.Messaging;
using ByTheNumbers.Domain.Events;

namespace ByTheNumbers.Business.Services;

public class PicksService : IPicksService
{
    private readonly IOddsRepository _oddsRepository;
    private readonly IStatsRepository _statsRepository;
    private readonly IScoringService _scoringService;
    private readonly IBettingPickRepository _pickRepository;
    private readonly ISportEventRepository _sportEventRepository;
    private readonly IEventPublisher _eventPublisher;
    private readonly ILogger<PicksService> _logger;

    public PicksService(
        IOddsRepository oddsRepository,
        IStatsRepository statsRepository,
        IScoringService scoringService,
        IBettingPickRepository pickRepository,
        ISportEventRepository sportEventRepository,
        IEventPublisher eventPublisher,
        ILogger<PicksService> logger)
    {
        _oddsRepository = oddsRepository;
        _statsRepository = statsRepository;
        _scoringService = scoringService;
        _pickRepository = pickRepository;
        _sportEventRepository = sportEventRepository;
        _eventPublisher = eventPublisher;
        _logger = logger;
    }

    public async Task<List<object>> GetSportsAsync()
    {
        return await _oddsRepository.GetSportsAsync();
    }

    public async Task<List<SportEvent>> GetOddsAsync(string sport)
    {
        var events = await _oddsRepository.GetOddsAsync(sport);

        // Persist events to database
        if (events.Count > 0)
        {
            try
            {
                await _sportEventRepository.SaveEventsAsync(events);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to persist sport events to database");
            }
        }

        // Publish odds-updated events to Kafka
        foreach (var sportEvent in events)
        {
            await _eventPublisher.PublishAsync("btn.odds.updated", new OddsUpdatedEvent
            {
                EventId = sportEvent.Id,
                Sport = sportEvent.Sport,
                HomeTeam = sportEvent.HomeTeam,
                AwayTeam = sportEvent.AwayTeam,
                CommenceTime = sportEvent.CommenceTime,
                BookmakerCount = sportEvent.Bookmakers.Count
            });
        }

        return events;
    }

    public async Task<List<BettingPick>> GetPicksAsync(string sport)
    {
        _logger.LogInformation("Computing picks for sport: {Sport}", sport);

        var events = await _oddsRepository.GetOddsAsync(sport);

        if (events.Count == 0)
        {
            return new List<BettingPick>();
        }

        var picks = new List<BettingPick>();

        foreach (var sportEvent in events)
        {
            var homeStatsTask = _statsRepository.GetTeamStatsAsync(sportEvent.HomeTeam);
            var awayStatsTask = _statsRepository.GetTeamStatsAsync(sportEvent.AwayTeam);

            await Task.WhenAll(homeStatsTask, awayStatsTask);

            var homeStats = await homeStatsTask;
            var awayStats = await awayStatsTask;

            var pick = _scoringService.ComputePick(sportEvent, homeStats, awayStats);
            picks.Add(pick);

            // Publish pick-computed event to Kafka
            await _eventPublisher.PublishAsync("btn.picks.computed", new PickComputedEvent
            {
                Sport = pick.Sport,
                HomeTeam = pick.HomeTeam,
                AwayTeam = pick.AwayTeam,
                RecommendedPick = pick.RecommendedPick,
                ConfidenceScore = pick.ConfidenceScore,
                CommenceTime = pick.CommenceTime
            });
        }

        var sortedPicks = picks.OrderByDescending(p => p.ConfidenceScore).ToList();

        // Persist picks to database
        try
        {
            await _pickRepository.SavePicksAsync(sortedPicks);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to persist picks to database");
        }

        return sortedPicks;
    }

    public async Task<TeamStats?> GetTeamStatsAsync(string teamName)
    {
        var stats = await _statsRepository.GetTeamStatsAsync(teamName);

        // Publish stats-requested event to Kafka
        await _eventPublisher.PublishAsync("btn.stats.requested", new StatsRequestedEvent
        {
            TeamName = teamName,
            Found = stats != null
        });

        return stats;
    }

    public async Task<List<BettingPick>> GetPickHistoryAsync(string sport, int count = 20)
    {
        return await _pickRepository.GetRecentPicksAsync(sport, count);
    }
}
