using ByTheNumbers.Domain.Models;

namespace ByTheNumbers.Domain.Interfaces.Repositories;

public interface IOddsRepository
{
    Task<List<object>> GetSportsAsync();
    Task<List<SportEvent>> GetOddsAsync(string sport);
}
