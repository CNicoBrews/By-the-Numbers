using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ByTheNumbers.Domain.Models;
using ByTheNumbers.Domain.Interfaces.Repositories;

namespace ByTheNumbers.DataAccess.Clients;

public class StatsApiClient : IStatsRepository
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<StatsApiClient> _logger;
    private readonly string _baseUrl;

    public StatsApiClient(HttpClient httpClient, IConfiguration configuration, ILogger<StatsApiClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _baseUrl = configuration["BallDontLie:BaseUrl"] ?? "https://api.balldontlie.io/v1";
    }

    public async Task<TeamStats?> GetTeamStatsAsync(string teamName)
    {
        try
        {
            return await FetchFromApiAsync(teamName);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "balldontlie API call failed for team '{TeamName}', using mock data", teamName);
            return GetMockStats(teamName);
        }
    }

    private async Task<TeamStats?> FetchFromApiAsync(string teamName)
    {
        var searchUrl = $"{_baseUrl}/teams";
        _logger.LogInformation("Fetching teams from balldontlie API");

        var response = await _httpClient.GetAsync(searchUrl);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);

        var dataElement = doc.RootElement.GetProperty("data");
        JsonElement? matchedTeam = null;

        foreach (var team in dataElement.EnumerateArray())
        {
            var fullName = team.GetProperty("full_name").GetString() ?? "";
            var city = team.GetProperty("city").GetString() ?? "";
            var name = team.GetProperty("name").GetString() ?? "";

            if (fullName.Contains(teamName, StringComparison.OrdinalIgnoreCase) ||
                city.Contains(teamName, StringComparison.OrdinalIgnoreCase) ||
                name.Contains(teamName, StringComparison.OrdinalIgnoreCase) ||
                teamName.Contains(fullName, StringComparison.OrdinalIgnoreCase) ||
                teamName.Contains(name, StringComparison.OrdinalIgnoreCase))
            {
                matchedTeam = team;
                break;
            }
        }

        if (matchedTeam == null)
        {
            _logger.LogWarning("Team '{TeamName}' not found in balldontlie API, using mock data", teamName);
            return GetMockStats(teamName);
        }

        var teamFullName = matchedTeam.Value.GetProperty("full_name").GetString() ?? teamName;
        _logger.LogInformation("Found team: {TeamFullName}", teamFullName);

        return GetMockStats(teamFullName);
    }

    private static TeamStats? GetMockStats(string teamName)
    {
        var mockDatabase = new Dictionary<string, TeamStats>(StringComparer.OrdinalIgnoreCase)
        {
            ["Boston Celtics"] = new()
            {
                TeamName = "Boston Celtics", GamesPlayed = 82, Wins = 57, Losses = 25,
                WinPercentage = 0.695, PointsPerGame = 117.2, PointsAllowedPerGame = 109.1
            },
            ["Los Angeles Lakers"] = new()
            {
                TeamName = "Los Angeles Lakers", GamesPlayed = 82, Wins = 47, Losses = 35,
                WinPercentage = 0.573, PointsPerGame = 113.8, PointsAllowedPerGame = 111.5
            },
            ["Golden State Warriors"] = new()
            {
                TeamName = "Golden State Warriors", GamesPlayed = 82, Wins = 44, Losses = 38,
                WinPercentage = 0.537, PointsPerGame = 116.3, PointsAllowedPerGame = 114.0
            },
            ["Milwaukee Bucks"] = new()
            {
                TeamName = "Milwaukee Bucks", GamesPlayed = 82, Wins = 51, Losses = 31,
                WinPercentage = 0.622, PointsPerGame = 118.1, PointsAllowedPerGame = 113.4
            },
            ["Denver Nuggets"] = new()
            {
                TeamName = "Denver Nuggets", GamesPlayed = 82, Wins = 53, Losses = 29,
                WinPercentage = 0.646, PointsPerGame = 115.7, PointsAllowedPerGame = 110.2
            },
            ["Phoenix Suns"] = new()
            {
                TeamName = "Phoenix Suns", GamesPlayed = 82, Wins = 49, Losses = 33,
                WinPercentage = 0.598, PointsPerGame = 114.9, PointsAllowedPerGame = 112.3
            },
            ["Philadelphia 76ers"] = new()
            {
                TeamName = "Philadelphia 76ers", GamesPlayed = 82, Wins = 47, Losses = 35,
                WinPercentage = 0.573, PointsPerGame = 112.4, PointsAllowedPerGame = 110.8
            },
            ["Miami Heat"] = new()
            {
                TeamName = "Miami Heat", GamesPlayed = 82, Wins = 46, Losses = 36,
                WinPercentage = 0.561, PointsPerGame = 110.5, PointsAllowedPerGame = 109.2
            },
            ["New York Knicks"] = new()
            {
                TeamName = "New York Knicks", GamesPlayed = 82, Wins = 50, Losses = 32,
                WinPercentage = 0.610, PointsPerGame = 113.1, PointsAllowedPerGame = 108.9
            },
            ["Dallas Mavericks"] = new()
            {
                TeamName = "Dallas Mavericks", GamesPlayed = 82, Wins = 50, Losses = 32,
                WinPercentage = 0.610, PointsPerGame = 117.5, PointsAllowedPerGame = 113.8
            },
        };

        if (mockDatabase.TryGetValue(teamName, out var stats))
            return stats;

        foreach (var kvp in mockDatabase)
        {
            if (kvp.Key.Contains(teamName, StringComparison.OrdinalIgnoreCase) ||
                teamName.Contains(kvp.Key, StringComparison.OrdinalIgnoreCase))
            {
                return kvp.Value;
            }
        }

        return new TeamStats
        {
            TeamName = teamName,
            GamesPlayed = 82,
            Wins = 41,
            Losses = 41,
            WinPercentage = 0.500,
            PointsPerGame = 112.0,
            PointsAllowedPerGame = 112.0
        };
    }
}
