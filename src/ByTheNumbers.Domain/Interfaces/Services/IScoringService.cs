using ByTheNumbers.Domain.Models;

namespace ByTheNumbers.Domain.Interfaces.Services;

public interface IScoringService
{
    BettingPick ComputePick(SportEvent sportEvent, TeamStats? homeStats, TeamStats? awayStats);
}
