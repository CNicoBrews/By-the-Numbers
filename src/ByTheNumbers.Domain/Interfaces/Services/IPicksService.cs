using ByTheNumbers.Domain.Models;

namespace ByTheNumbers.Domain.Interfaces.Services;

public interface IPicksService
{
    Task<List<object>> GetSportsAsync();
    Task<List<SportEvent>> GetOddsAsync(string sport);
    Task<List<BettingPick>> GetPicksAsync(string sport);
    Task<TeamStats?> GetTeamStatsAsync(string teamName);
    Task<List<BettingPick>> GetPickHistoryAsync(string sport, int count = 20);
}
