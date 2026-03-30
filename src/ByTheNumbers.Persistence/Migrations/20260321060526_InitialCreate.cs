using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ByTheNumbers.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "betting_picks",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    sport = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    home_team = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    away_team = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    commence_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    recommended_pick = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    confidence_score = table.Column<double>(type: "double precision", nullable: false),
                    reasoning = table.Column<string>(type: "text", nullable: false),
                    factors = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_betting_picks", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "sport_events",
                columns: table => new
                {
                    external_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    sport = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    home_team = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    away_team = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    commence_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    odds_json = table.Column<string>(type: "text", nullable: false),
                    last_updated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sport_events", x => x.external_id);
                });

            migrationBuilder.CreateTable(
                name: "team_stats",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    team_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    sport = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    games_played = table.Column<int>(type: "integer", nullable: false),
                    wins = table.Column<int>(type: "integer", nullable: false),
                    losses = table.Column<int>(type: "integer", nullable: false),
                    win_percentage = table.Column<double>(type: "double precision", nullable: false),
                    points_per_game = table.Column<double>(type: "double precision", nullable: false),
                    points_allowed_per_game = table.Column<double>(type: "double precision", nullable: false),
                    season = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    last_updated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_team_stats", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    FirstName = table.Column<string>(type: "text", nullable: false),
                    LastName = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastLoginAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RefreshToken = table.Column<string>(type: "text", nullable: true),
                    RefreshTokenExpiryTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: true),
                    SecurityStamp = table.Column<string>(type: "text", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "user_pick_history",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    pick_id = table.Column<int>(type: "integer", nullable: false),
                    viewed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    result = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_pick_history", x => x.id);
                    table.ForeignKey(
                        name: "FK_user_pick_history_betting_picks_pick_id",
                        column: x => x.pick_id,
                        principalTable: "betting_picks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "role_claims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_role_claims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_role_claims_roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_claims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_claims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_user_claims_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_logins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    ProviderKey = table.Column<string>(type: "text", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_logins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_user_logins_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_roles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    RoleId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_roles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_user_roles_roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_user_roles_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_tokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_tokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_user_tokens_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "team_stats",
                columns: new[] { "id", "games_played", "last_updated", "losses", "points_allowed_per_game", "points_per_game", "season", "sport", "team_name", "win_percentage", "wins" },
                values: new object[,]
                {
                    { 1, 82, new DateTime(2026, 3, 21, 6, 5, 26, 434, DateTimeKind.Utc).AddTicks(4135), 25, 109.09999999999999, 117.2, "2024-25", "basketball_nba", "Boston Celtics", 0.69499999999999995, 57 },
                    { 2, 82, new DateTime(2026, 3, 21, 6, 5, 26, 434, DateTimeKind.Utc).AddTicks(4140), 35, 111.5, 113.8, "2024-25", "basketball_nba", "Los Angeles Lakers", 0.57299999999999995, 47 },
                    { 3, 82, new DateTime(2026, 3, 21, 6, 5, 26, 434, DateTimeKind.Utc).AddTicks(4142), 38, 114.0, 116.3, "2024-25", "basketball_nba", "Golden State Warriors", 0.53700000000000003, 44 },
                    { 4, 82, new DateTime(2026, 3, 21, 6, 5, 26, 434, DateTimeKind.Utc).AddTicks(4143), 31, 113.40000000000001, 118.09999999999999, "2024-25", "basketball_nba", "Milwaukee Bucks", 0.622, 51 },
                    { 5, 82, new DateTime(2026, 3, 21, 6, 5, 26, 434, DateTimeKind.Utc).AddTicks(4144), 29, 110.2, 115.7, "2024-25", "basketball_nba", "Denver Nuggets", 0.64600000000000002, 53 },
                    { 6, 82, new DateTime(2026, 3, 21, 6, 5, 26, 434, DateTimeKind.Utc).AddTicks(4146), 33, 112.3, 114.90000000000001, "2024-25", "basketball_nba", "Phoenix Suns", 0.59799999999999998, 49 },
                    { 7, 82, new DateTime(2026, 3, 21, 6, 5, 26, 434, DateTimeKind.Utc).AddTicks(4147), 35, 110.8, 112.40000000000001, "2024-25", "basketball_nba", "Philadelphia 76ers", 0.57299999999999995, 47 },
                    { 8, 82, new DateTime(2026, 3, 21, 6, 5, 26, 434, DateTimeKind.Utc).AddTicks(4149), 36, 109.2, 110.5, "2024-25", "basketball_nba", "Miami Heat", 0.56100000000000005, 46 },
                    { 9, 82, new DateTime(2026, 3, 21, 6, 5, 26, 434, DateTimeKind.Utc).AddTicks(4150), 32, 108.90000000000001, 113.09999999999999, "2024-25", "basketball_nba", "New York Knicks", 0.60999999999999999, 50 },
                    { 10, 82, new DateTime(2026, 3, 21, 6, 5, 26, 434, DateTimeKind.Utc).AddTicks(4151), 32, 113.8, 117.5, "2024-25", "basketball_nba", "Dallas Mavericks", 0.60999999999999999, 50 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_betting_picks_created_at",
                table: "betting_picks",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "IX_betting_picks_sport_commence_time",
                table: "betting_picks",
                columns: new[] { "sport", "commence_time" });

            migrationBuilder.CreateIndex(
                name: "IX_role_claims_RoleId",
                table: "role_claims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "roles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_sport_events_commence_time",
                table: "sport_events",
                column: "commence_time");

            migrationBuilder.CreateIndex(
                name: "IX_sport_events_sport",
                table: "sport_events",
                column: "sport");

            migrationBuilder.CreateIndex(
                name: "IX_team_stats_team_name_sport_season",
                table: "team_stats",
                columns: new[] { "team_name", "sport", "season" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_user_claims_UserId",
                table: "user_claims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_user_logins_UserId",
                table: "user_logins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_user_pick_history_pick_id",
                table: "user_pick_history",
                column: "pick_id");

            migrationBuilder.CreateIndex(
                name: "IX_user_roles_RoleId",
                table: "user_roles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "users",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_users_Email",
                table: "users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "users",
                column: "NormalizedUserName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "role_claims");

            migrationBuilder.DropTable(
                name: "sport_events");

            migrationBuilder.DropTable(
                name: "team_stats");

            migrationBuilder.DropTable(
                name: "user_claims");

            migrationBuilder.DropTable(
                name: "user_logins");

            migrationBuilder.DropTable(
                name: "user_pick_history");

            migrationBuilder.DropTable(
                name: "user_roles");

            migrationBuilder.DropTable(
                name: "user_tokens");

            migrationBuilder.DropTable(
                name: "betting_picks");

            migrationBuilder.DropTable(
                name: "roles");

            migrationBuilder.DropTable(
                name: "users");
        }
    }
}
