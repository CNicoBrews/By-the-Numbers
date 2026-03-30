using ByTheNumbers.Api.DTOs;
using ByTheNumbers.Domain.Models;

namespace ByTheNumbers.Api.Mapping;

public static class DtoMapper
{
    public static BettingPickDto ToDto(this BettingPick pick)
    {
        return new BettingPickDto
        {
            Sport = pick.Sport,
            HomeTeam = pick.HomeTeam,
            AwayTeam = pick.AwayTeam,
            CommenceTime = pick.CommenceTime,
            RecommendedPick = pick.RecommendedPick,
            ConfidenceScore = pick.ConfidenceScore,
            Reasoning = pick.Reasoning,
            Factors = pick.Factors
        };
    }

    public static TeamStatsDto ToDto(this TeamStats stats)
    {
        return new TeamStatsDto
        {
            TeamName = stats.TeamName,
            GamesPlayed = stats.GamesPlayed,
            Wins = stats.Wins,
            Losses = stats.Losses,
            WinPercentage = stats.WinPercentage,
            PointsPerGame = stats.PointsPerGame,
            PointsAllowedPerGame = stats.PointsAllowedPerGame,
            HomeWins = stats.HomeWins,
            HomeLosses = stats.HomeLosses,
            HomeWinPercentage = stats.HomeWinPercentage,
            AwayWins = stats.AwayWins,
            AwayLosses = stats.AwayLosses,
            AwayWinPercentage = stats.AwayWinPercentage
        };
    }
}
