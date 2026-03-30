using ByTheNumbers.Domain.Models;

namespace ByTheNumbers.Domain.Interfaces.Repositories;

public interface IBettingPickRepository
{
    Task SavePickAsync(BettingPick pick);
    Task SavePicksAsync(IEnumerable<BettingPick> picks);
    Task<List<BettingPick>> GetRecentPicksAsync(string sport, int count = 20);
    Task<List<BettingPick>> GetPickHistoryAsync(string sport, DateTime from, DateTime to);
}
