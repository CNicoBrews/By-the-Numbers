using ByTheNumbers.Domain.Models;

namespace ByTheNumbers.Domain.Interfaces.Repositories;

public interface IStatsRepository
{
    Task<TeamStats?> GetTeamStatsAsync(string teamName);
}
