using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ByTheNumbers.Persistence.Entities;

namespace ByTheNumbers.Persistence.Data;

public class ByTheNumbersDbContext : IdentityDbContext<ApplicationUser>
{
    public ByTheNumbersDbContext(DbContextOptions<ByTheNumbersDbContext> options)
        : base(options)
    {
    }

    public DbSet<TeamStatsEntity> TeamStats => Set<TeamStatsEntity>();
    public DbSet<BettingPickEntity> BettingPicks => Set<BettingPickEntity>();
    public DbSet<SportEventEntity> SportEvents => Set<SportEventEntity>();
    public DbSet<UserPickHistoryEntity> UserPickHistory => Set<UserPickHistoryEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Customize Identity table names to use lowercase
        modelBuilder.Entity<ApplicationUser>(b => b.ToTable("users"));
        modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityRole>(b => b.ToTable("roles"));
        modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityUserRole<string>>(b => b.ToTable("user_roles"));
        modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityUserClaim<string>>(b => b.ToTable("user_claims"));
        modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityUserLogin<string>>(b => b.ToTable("user_logins"));
        modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityRoleClaim<string>>(b => b.ToTable("role_claims"));
        modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityUserToken<string>>(b => b.ToTable("user_tokens"));

        // ApplicationUser additional indexes
        modelBuilder.Entity<ApplicationUser>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // TeamStats: unique constraint on team name + sport + season
        modelBuilder.Entity<TeamStatsEntity>()
            .HasIndex(t => new { t.TeamName, t.Sport, t.Season })
            .IsUnique();

        // BettingPicks: index on sport and commence time
        modelBuilder.Entity<BettingPickEntity>()
            .HasIndex(p => new { p.Sport, p.CommenceTime });

        modelBuilder.Entity<BettingPickEntity>()
            .HasIndex(p => p.CreatedAt);

        // SportEvents: index on sport
        modelBuilder.Entity<SportEventEntity>()
            .HasIndex(e => e.Sport);

        modelBuilder.Entity<SportEventEntity>()
            .HasIndex(e => e.CommenceTime);

        // Seed data for team stats
        SeedTeamStats(modelBuilder);
    }

    private static void SeedTeamStats(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TeamStatsEntity>().HasData(
            new TeamStatsEntity { Id = 1, TeamName = "Boston Celtics", Sport = "basketball_nba", GamesPlayed = 82, Wins = 57, Losses = 25, WinPercentage = 0.695, PointsPerGame = 117.2, PointsAllowedPerGame = 109.1, HomeWins = 33, HomeLosses = 8, HomeWinPercentage = 0.805, AwayWins = 24, AwayLosses = 17, AwayWinPercentage = 0.585, Season = "2024-25" },
            new TeamStatsEntity { Id = 2, TeamName = "Los Angeles Lakers", Sport = "basketball_nba", GamesPlayed = 82, Wins = 47, Losses = 35, WinPercentage = 0.573, PointsPerGame = 113.8, PointsAllowedPerGame = 111.5, HomeWins = 28, HomeLosses = 13, HomeWinPercentage = 0.683, AwayWins = 19, AwayLosses = 22, AwayWinPercentage = 0.463, Season = "2024-25" },
            new TeamStatsEntity { Id = 3, TeamName = "Golden State Warriors", Sport = "basketball_nba", GamesPlayed = 82, Wins = 44, Losses = 38, WinPercentage = 0.537, PointsPerGame = 116.3, PointsAllowedPerGame = 114.0, HomeWins = 27, HomeLosses = 14, HomeWinPercentage = 0.659, AwayWins = 17, AwayLosses = 24, AwayWinPercentage = 0.415, Season = "2024-25" },
            new TeamStatsEntity { Id = 4, TeamName = "Milwaukee Bucks", Sport = "basketball_nba", GamesPlayed = 82, Wins = 51, Losses = 31, WinPercentage = 0.622, PointsPerGame = 118.1, PointsAllowedPerGame = 113.4, HomeWins = 30, HomeLosses = 11, HomeWinPercentage = 0.732, AwayWins = 21, AwayLosses = 20, AwayWinPercentage = 0.512, Season = "2024-25" },
            new TeamStatsEntity { Id = 5, TeamName = "Denver Nuggets", Sport = "basketball_nba", GamesPlayed = 82, Wins = 53, Losses = 29, WinPercentage = 0.646, PointsPerGame = 115.7, PointsAllowedPerGame = 110.2, HomeWins = 32, HomeLosses = 9, HomeWinPercentage = 0.780, AwayWins = 21, AwayLosses = 20, AwayWinPercentage = 0.512, Season = "2024-25" },
            new TeamStatsEntity { Id = 6, TeamName = "Phoenix Suns", Sport = "basketball_nba", GamesPlayed = 82, Wins = 49, Losses = 33, WinPercentage = 0.598, PointsPerGame = 114.9, PointsAllowedPerGame = 112.3, HomeWins = 29, HomeLosses = 12, HomeWinPercentage = 0.707, AwayWins = 20, AwayLosses = 21, AwayWinPercentage = 0.488, Season = "2024-25" },
            new TeamStatsEntity { Id = 7, TeamName = "Philadelphia 76ers", Sport = "basketball_nba", GamesPlayed = 82, Wins = 47, Losses = 35, WinPercentage = 0.573, PointsPerGame = 112.4, PointsAllowedPerGame = 110.8, HomeWins = 28, HomeLosses = 13, HomeWinPercentage = 0.683, AwayWins = 19, AwayLosses = 22, AwayWinPercentage = 0.463, Season = "2024-25" },
            new TeamStatsEntity { Id = 8, TeamName = "Miami Heat", Sport = "basketball_nba", GamesPlayed = 82, Wins = 46, Losses = 36, WinPercentage = 0.561, PointsPerGame = 110.5, PointsAllowedPerGame = 109.2, HomeWins = 27, HomeLosses = 14, HomeWinPercentage = 0.659, AwayWins = 19, AwayLosses = 22, AwayWinPercentage = 0.463, Season = "2024-25" },
            new TeamStatsEntity { Id = 9, TeamName = "New York Knicks", Sport = "basketball_nba", GamesPlayed = 82, Wins = 50, Losses = 32, WinPercentage = 0.610, PointsPerGame = 113.1, PointsAllowedPerGame = 108.9, HomeWins = 30, HomeLosses = 11, HomeWinPercentage = 0.732, AwayWins = 20, AwayLosses = 21, AwayWinPercentage = 0.488, Season = "2024-25" },
            new TeamStatsEntity { Id = 10, TeamName = "Dallas Mavericks", Sport = "basketball_nba", GamesPlayed = 82, Wins = 50, Losses = 32, WinPercentage = 0.610, PointsPerGame = 117.5, PointsAllowedPerGame = 113.8, HomeWins = 31, HomeLosses = 10, HomeWinPercentage = 0.756, AwayWins = 19, AwayLosses = 22, AwayWinPercentage = 0.463, Season = "2024-25" }
        );
    }
}
