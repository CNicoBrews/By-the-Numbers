using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ByTheNumbers.Domain.Models;
using ByTheNumbers.Domain.Interfaces.Repositories;

namespace ByTheNumbers.DataAccess.Clients;

public class OddsApiClient : IOddsRepository
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly ILogger<OddsApiClient> _logger;
    private const string BaseUrl = "https://api.the-odds-api.com/v4";

    public OddsApiClient(HttpClient httpClient, IConfiguration configuration, ILogger<OddsApiClient> logger)
    {
        _httpClient = httpClient;
        _apiKey = configuration["OddsApi:ApiKey"] ?? "YOUR_API_KEY_HERE";
        _logger = logger;
    }

    public async Task<List<object>> GetSportsAsync()
    {
        try
        {
            var url = $"{BaseUrl}/sports/?apiKey={_apiKey}";
            _logger.LogInformation("Fetching sports list from The Odds API");

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadFromJsonAsync<List<object>>();
            return json ?? new List<object>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch sports from The Odds API");
            return GetFallbackSports();
        }
    }

    public async Task<List<SportEvent>> GetOddsAsync(string sport)
    {
        try
        {
            var url = $"{BaseUrl}/sports/{sport}/odds/?apiKey={_apiKey}&regions=us&markets=h2h";
            _logger.LogInformation("Fetching odds for sport: {Sport}", sport);

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var events = await response.Content.ReadFromJsonAsync<List<SportEvent>>(options);
            return events ?? new List<SportEvent>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch odds for sport: {Sport}", sport);
            return new List<SportEvent>();
        }
    }

    private static List<object> GetFallbackSports()
    {
        var sports = new[]
        {
            new { key = "basketball_nba", group = "Basketball", title = "NBA", active = true },
            new { key = "americanfootball_nfl", group = "American Football", title = "NFL", active = true },
            new { key = "baseball_mlb", group = "Baseball", title = "MLB", active = true },
            new { key = "icehockey_nhl", group = "Ice Hockey", title = "NHL", active = true },
            new { key = "soccer_epl", group = "Soccer", title = "EPL", active = true },
            new { key = "soccer_usa_mls", group = "Soccer", title = "MLS", active = true },
        };

        return sports.Select(s => (object)s).ToList();
    }
}
