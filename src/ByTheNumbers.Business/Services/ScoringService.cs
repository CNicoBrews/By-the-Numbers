using Microsoft.Extensions.Logging;
using ByTheNumbers.Domain.Models;
using ByTheNumbers.Domain.Interfaces.Services;

namespace ByTheNumbers.Business.Services;

/// <summary>
/// Computes betting picks using a multi-factor scoring algorithm.
///
/// Algorithm Overview:
/// The confidence score (0-100) is built from four weighted components:
///
///   1. Win Percentage Edge (30% weight)
///   2. Points Differential (20% weight)
///   3. Odds Value (30% weight)
///   4. Market Consensus (20% weight)
/// </summary>
public class ScoringService : IScoringService
{
    private readonly ILogger<ScoringService> _logger;

    private const double WinPctWeight = 0.30;
    private const double PointsDiffWeight = 0.20;
    private const double OddsValueWeight = 0.30;
    private const double ConsensusWeight = 0.20;

    public ScoringService(ILogger<ScoringService> logger)
    {
        _logger = logger;
    }

    public BettingPick ComputePick(SportEvent sportEvent, TeamStats? homeStats, TeamStats? awayStats)
    {
        var factors = new List<string>();

        double winPctScore = ComputeWinPercentageScore(homeStats, awayStats, factors, out bool homeHasWinEdge);
        double pointsDiffScore = ComputePointsDifferentialScore(homeStats, awayStats, factors, out bool homeHasPointsEdge);
        double oddsValueScore = ComputeOddsValueScore(sportEvent, homeStats, awayStats, factors,
            homeHasWinEdge, out double homeImpliedProb, out double awayImpliedProb);
        double consensusScore = ComputeConsensusScore(sportEvent, factors, out bool consensusFavorsHome);

        int homeSignals = (homeHasWinEdge ? 1 : 0) + (homeHasPointsEdge ? 1 : 0) + (consensusFavorsHome ? 1 : 0);
        bool pickHome = homeSignals >= 2;
        string recommendedPick = pickHome ? sportEvent.HomeTeam : sportEvent.AwayTeam;

        double rawScore = (winPctScore * WinPctWeight)
                        + (pointsDiffScore * PointsDiffWeight)
                        + (oddsValueScore * OddsValueWeight)
                        + (consensusScore * ConsensusWeight);

        double confidenceScore = Math.Round(Math.Clamp(rawScore, 0, 100), 1);

        string reasoning = BuildReasoning(recommendedPick, confidenceScore, winPctScore, pointsDiffScore,
            oddsValueScore, consensusScore, homeStats, awayStats);

        _logger.LogInformation(
            "Pick computed for {Home} vs {Away}: {Pick} at {Confidence}%",
            sportEvent.HomeTeam, sportEvent.AwayTeam, recommendedPick, confidenceScore);

        return new BettingPick
        {
            Sport = sportEvent.Sport,
            HomeTeam = sportEvent.HomeTeam,
            AwayTeam = sportEvent.AwayTeam,
            CommenceTime = sportEvent.CommenceTime,
            RecommendedPick = recommendedPick,
            ConfidenceScore = confidenceScore,
            Reasoning = reasoning,
            Factors = factors
        };
    }

    private static double ComputeWinPercentageScore(
        TeamStats? homeStats, TeamStats? awayStats, List<string> factors, out bool homeHasEdge)
    {
        homeHasEdge = true;

        if (homeStats == null || awayStats == null)
        {
            factors.Add("Win percentage data unavailable for one or both teams (neutral score)");
            return 50.0;
        }

        double diff = homeStats.WinPercentage - awayStats.WinPercentage;
        homeHasEdge = diff >= 0;

        double absDiff = Math.Abs(diff);
        double score = Math.Min(absDiff / 0.20 * 100.0, 100.0);

        string favoredTeam = homeHasEdge ? homeStats.TeamName : awayStats.TeamName;
        factors.Add($"Win% edge: {favoredTeam} ({Math.Max(homeStats.WinPercentage, awayStats.WinPercentage):P1}) " +
                     $"vs {(homeHasEdge ? awayStats.TeamName : homeStats.TeamName)} ({Math.Min(homeStats.WinPercentage, awayStats.WinPercentage):P1}) " +
                     $"=> component score {score:F1}");

        return score;
    }

    private static double ComputePointsDifferentialScore(
        TeamStats? homeStats, TeamStats? awayStats, List<string> factors, out bool homeHasEdge)
    {
        homeHasEdge = true;

        if (homeStats == null || awayStats == null)
        {
            factors.Add("Points differential data unavailable (neutral score)");
            return 50.0;
        }

        double homeNetRating = homeStats.PointsPerGame - homeStats.PointsAllowedPerGame;
        double awayNetRating = awayStats.PointsPerGame - awayStats.PointsAllowedPerGame;
        double netDiff = homeNetRating - awayNetRating;
        homeHasEdge = netDiff >= 0;

        double absNetDiff = Math.Abs(netDiff);
        double score = Math.Min(absNetDiff / 10.0 * 100.0, 100.0);

        string favoredTeam = homeHasEdge ? homeStats.TeamName : awayStats.TeamName;
        factors.Add($"Net rating edge: {favoredTeam} (net {(homeHasEdge ? homeNetRating : awayNetRating):+0.0;-0.0}) " +
                     $"vs {(homeHasEdge ? awayStats.TeamName : homeStats.TeamName)} (net {(homeHasEdge ? awayNetRating : homeNetRating):+0.0;-0.0}) " +
                     $"=> component score {score:F1}");

        return score;
    }

    private static double ComputeOddsValueScore(
        SportEvent sportEvent, TeamStats? homeStats, TeamStats? awayStats,
        List<string> factors, bool homeHasWinEdge,
        out double homeImpliedProb, out double awayImpliedProb)
    {
        homeImpliedProb = 0.5;
        awayImpliedProb = 0.5;

        var homeOddsList = new List<double>();
        var awayOddsList = new List<double>();

        foreach (var bookmaker in sportEvent.Bookmakers)
        {
            foreach (var market in bookmaker.Markets)
            {
                if (!string.Equals(market.Key, "h2h", StringComparison.OrdinalIgnoreCase))
                    continue;

                foreach (var outcome in market.Outcomes)
                {
                    if (string.Equals(outcome.Name, sportEvent.HomeTeam, StringComparison.OrdinalIgnoreCase))
                        homeOddsList.Add(outcome.Price);
                    else if (string.Equals(outcome.Name, sportEvent.AwayTeam, StringComparison.OrdinalIgnoreCase))
                        awayOddsList.Add(outcome.Price);
                }
            }
        }

        if (homeOddsList.Count == 0 || awayOddsList.Count == 0)
        {
            factors.Add("No bookmaker odds available for value calculation (neutral score)");
            return 50.0;
        }

        double avgHomeOdds = homeOddsList.Average();
        double avgAwayOdds = awayOddsList.Average();
        homeImpliedProb = 1.0 / avgHomeOdds;
        awayImpliedProb = 1.0 / avgAwayOdds;

        double total = homeImpliedProb + awayImpliedProb;
        if (total > 0)
        {
            homeImpliedProb /= total;
            awayImpliedProb /= total;
        }

        double modelHomeProb = 0.5;
        if (homeStats != null && awayStats != null)
        {
            double totalWinPct = homeStats.WinPercentage + awayStats.WinPercentage;
            modelHomeProb = totalWinPct > 0
                ? homeStats.WinPercentage / totalWinPct
                : 0.5;
        }

        bool pickHome = homeHasWinEdge;
        double modelProb = pickHome ? modelHomeProb : (1.0 - modelHomeProb);
        double impliedProb = pickHome ? homeImpliedProb : awayImpliedProb;
        double valueEdge = modelProb - impliedProb;

        double score = valueEdge > 0
            ? Math.Min(valueEdge / 0.10 * 100.0, 100.0)
            : Math.Max(50.0 + valueEdge * 200.0, 0.0);

        string pickedTeam = pickHome ? sportEvent.HomeTeam : sportEvent.AwayTeam;
        factors.Add($"Odds value: {pickedTeam} model prob {modelProb:P1} vs market implied {impliedProb:P1} " +
                     $"(edge {valueEdge:+0.0%;-0.0%}) => component score {score:F1}");

        return score;
    }

    private static double ComputeConsensusScore(
        SportEvent sportEvent, List<string> factors, out bool consensusFavorsHome)
    {
        consensusFavorsHome = true;
        int homeFavored = 0;
        int awayFavored = 0;

        foreach (var bookmaker in sportEvent.Bookmakers)
        {
            foreach (var market in bookmaker.Markets)
            {
                if (!string.Equals(market.Key, "h2h", StringComparison.OrdinalIgnoreCase))
                    continue;

                var homeOutcome = market.Outcomes.FirstOrDefault(o =>
                    string.Equals(o.Name, sportEvent.HomeTeam, StringComparison.OrdinalIgnoreCase));
                var awayOutcome = market.Outcomes.FirstOrDefault(o =>
                    string.Equals(o.Name, sportEvent.AwayTeam, StringComparison.OrdinalIgnoreCase));

                if (homeOutcome != null && awayOutcome != null)
                {
                    if (homeOutcome.Price < awayOutcome.Price)
                        homeFavored++;
                    else
                        awayFavored++;
                }
            }
        }

        int totalBooks = homeFavored + awayFavored;
        if (totalBooks == 0)
        {
            factors.Add("No bookmaker consensus data available (neutral score)");
            return 50.0;
        }

        consensusFavorsHome = homeFavored >= awayFavored;
        double consensusRatio = (double)Math.Max(homeFavored, awayFavored) / totalBooks;

        double score = consensusRatio * 100.0;

        string favoredTeam = consensusFavorsHome ? sportEvent.HomeTeam : sportEvent.AwayTeam;
        factors.Add($"Market consensus: {Math.Max(homeFavored, awayFavored)}/{totalBooks} bookmakers favor {favoredTeam} " +
                     $"=> component score {score:F1}");

        return score;
    }

    private static string BuildReasoning(
        string recommendedPick, double confidence,
        double winPctScore, double pointsDiffScore, double oddsValueScore, double consensusScore,
        TeamStats? homeStats, TeamStats? awayStats)
    {
        string strengthLabel = confidence switch
        {
            >= 75 => "Strong",
            >= 60 => "Moderate",
            >= 45 => "Lean",
            _ => "Low-confidence"
        };

        var parts = new List<string>
        {
            $"{strengthLabel} pick on {recommendedPick} with {confidence}% confidence."
        };

        var maxComponent = new[] {
            (Name: "win percentage edge", Score: winPctScore),
            (Name: "points differential", Score: pointsDiffScore),
            (Name: "odds value", Score: oddsValueScore),
            (Name: "market consensus", Score: consensusScore),
        }.OrderByDescending(c => c.Score).First();

        parts.Add($"Primary driver: {maxComponent.Name} (scored {maxComponent.Score:F0}/100).");

        if (homeStats != null && awayStats != null)
        {
            parts.Add($"Season records: {homeStats.TeamName} {homeStats.Wins}-{homeStats.Losses}, " +
                       $"{awayStats.TeamName} {awayStats.Wins}-{awayStats.Losses}.");
        }

        return string.Join(" ", parts);
    }
}
