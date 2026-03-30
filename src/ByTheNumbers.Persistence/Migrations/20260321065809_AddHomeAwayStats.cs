using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ByTheNumbers.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddHomeAwayStats : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "away_losses",
                table: "team_stats",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "away_win_percentage",
                table: "team_stats",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "away_wins",
                table: "team_stats",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "home_losses",
                table: "team_stats",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "home_win_percentage",
                table: "team_stats",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "home_wins",
                table: "team_stats",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "team_stats",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "away_losses", "away_win_percentage", "away_wins", "home_losses", "home_win_percentage", "home_wins", "last_updated" },
                values: new object[] { 17, 0.58499999999999996, 24, 8, 0.80500000000000005, 33, new DateTime(2026, 3, 21, 6, 58, 8, 880, DateTimeKind.Utc).AddTicks(9881) });

            migrationBuilder.UpdateData(
                table: "team_stats",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "away_losses", "away_win_percentage", "away_wins", "home_losses", "home_win_percentage", "home_wins", "last_updated" },
                values: new object[] { 22, 0.46300000000000002, 19, 13, 0.68300000000000005, 28, new DateTime(2026, 3, 21, 6, 58, 8, 880, DateTimeKind.Utc).AddTicks(9887) });

            migrationBuilder.UpdateData(
                table: "team_stats",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "away_losses", "away_win_percentage", "away_wins", "home_losses", "home_win_percentage", "home_wins", "last_updated" },
                values: new object[] { 24, 0.41499999999999998, 17, 14, 0.65900000000000003, 27, new DateTime(2026, 3, 21, 6, 58, 8, 880, DateTimeKind.Utc).AddTicks(9890) });

            migrationBuilder.UpdateData(
                table: "team_stats",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "away_losses", "away_win_percentage", "away_wins", "home_losses", "home_win_percentage", "home_wins", "last_updated" },
                values: new object[] { 20, 0.51200000000000001, 21, 11, 0.73199999999999998, 30, new DateTime(2026, 3, 21, 6, 58, 8, 880, DateTimeKind.Utc).AddTicks(9892) });

            migrationBuilder.UpdateData(
                table: "team_stats",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "away_losses", "away_win_percentage", "away_wins", "home_losses", "home_win_percentage", "home_wins", "last_updated" },
                values: new object[] { 20, 0.51200000000000001, 21, 9, 0.78000000000000003, 32, new DateTime(2026, 3, 21, 6, 58, 8, 880, DateTimeKind.Utc).AddTicks(9894) });

            migrationBuilder.UpdateData(
                table: "team_stats",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "away_losses", "away_win_percentage", "away_wins", "home_losses", "home_win_percentage", "home_wins", "last_updated" },
                values: new object[] { 21, 0.48799999999999999, 20, 12, 0.70699999999999996, 29, new DateTime(2026, 3, 21, 6, 58, 8, 880, DateTimeKind.Utc).AddTicks(9896) });

            migrationBuilder.UpdateData(
                table: "team_stats",
                keyColumn: "id",
                keyValue: 7,
                columns: new[] { "away_losses", "away_win_percentage", "away_wins", "home_losses", "home_win_percentage", "home_wins", "last_updated" },
                values: new object[] { 22, 0.46300000000000002, 19, 13, 0.68300000000000005, 28, new DateTime(2026, 3, 21, 6, 58, 8, 880, DateTimeKind.Utc).AddTicks(9898) });

            migrationBuilder.UpdateData(
                table: "team_stats",
                keyColumn: "id",
                keyValue: 8,
                columns: new[] { "away_losses", "away_win_percentage", "away_wins", "home_losses", "home_win_percentage", "home_wins", "last_updated" },
                values: new object[] { 22, 0.46300000000000002, 19, 14, 0.65900000000000003, 27, new DateTime(2026, 3, 21, 6, 58, 8, 880, DateTimeKind.Utc).AddTicks(9900) });

            migrationBuilder.UpdateData(
                table: "team_stats",
                keyColumn: "id",
                keyValue: 9,
                columns: new[] { "away_losses", "away_win_percentage", "away_wins", "home_losses", "home_win_percentage", "home_wins", "last_updated" },
                values: new object[] { 21, 0.48799999999999999, 20, 11, 0.73199999999999998, 30, new DateTime(2026, 3, 21, 6, 58, 8, 880, DateTimeKind.Utc).AddTicks(9902) });

            migrationBuilder.UpdateData(
                table: "team_stats",
                keyColumn: "id",
                keyValue: 10,
                columns: new[] { "away_losses", "away_win_percentage", "away_wins", "home_losses", "home_win_percentage", "home_wins", "last_updated" },
                values: new object[] { 22, 0.46300000000000002, 19, 10, 0.75600000000000001, 31, new DateTime(2026, 3, 21, 6, 58, 8, 880, DateTimeKind.Utc).AddTicks(9904) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "away_losses",
                table: "team_stats");

            migrationBuilder.DropColumn(
                name: "away_win_percentage",
                table: "team_stats");

            migrationBuilder.DropColumn(
                name: "away_wins",
                table: "team_stats");

            migrationBuilder.DropColumn(
                name: "home_losses",
                table: "team_stats");

            migrationBuilder.DropColumn(
                name: "home_win_percentage",
                table: "team_stats");

            migrationBuilder.DropColumn(
                name: "home_wins",
                table: "team_stats");

            migrationBuilder.UpdateData(
                table: "team_stats",
                keyColumn: "id",
                keyValue: 1,
                column: "last_updated",
                value: new DateTime(2026, 3, 21, 6, 5, 26, 434, DateTimeKind.Utc).AddTicks(4135));

            migrationBuilder.UpdateData(
                table: "team_stats",
                keyColumn: "id",
                keyValue: 2,
                column: "last_updated",
                value: new DateTime(2026, 3, 21, 6, 5, 26, 434, DateTimeKind.Utc).AddTicks(4140));

            migrationBuilder.UpdateData(
                table: "team_stats",
                keyColumn: "id",
                keyValue: 3,
                column: "last_updated",
                value: new DateTime(2026, 3, 21, 6, 5, 26, 434, DateTimeKind.Utc).AddTicks(4142));

            migrationBuilder.UpdateData(
                table: "team_stats",
                keyColumn: "id",
                keyValue: 4,
                column: "last_updated",
                value: new DateTime(2026, 3, 21, 6, 5, 26, 434, DateTimeKind.Utc).AddTicks(4143));

            migrationBuilder.UpdateData(
                table: "team_stats",
                keyColumn: "id",
                keyValue: 5,
                column: "last_updated",
                value: new DateTime(2026, 3, 21, 6, 5, 26, 434, DateTimeKind.Utc).AddTicks(4144));

            migrationBuilder.UpdateData(
                table: "team_stats",
                keyColumn: "id",
                keyValue: 6,
                column: "last_updated",
                value: new DateTime(2026, 3, 21, 6, 5, 26, 434, DateTimeKind.Utc).AddTicks(4146));

            migrationBuilder.UpdateData(
                table: "team_stats",
                keyColumn: "id",
                keyValue: 7,
                column: "last_updated",
                value: new DateTime(2026, 3, 21, 6, 5, 26, 434, DateTimeKind.Utc).AddTicks(4147));

            migrationBuilder.UpdateData(
                table: "team_stats",
                keyColumn: "id",
                keyValue: 8,
                column: "last_updated",
                value: new DateTime(2026, 3, 21, 6, 5, 26, 434, DateTimeKind.Utc).AddTicks(4149));

            migrationBuilder.UpdateData(
                table: "team_stats",
                keyColumn: "id",
                keyValue: 9,
                column: "last_updated",
                value: new DateTime(2026, 3, 21, 6, 5, 26, 434, DateTimeKind.Utc).AddTicks(4150));

            migrationBuilder.UpdateData(
                table: "team_stats",
                keyColumn: "id",
                keyValue: 10,
                column: "last_updated",
                value: new DateTime(2026, 3, 21, 6, 5, 26, 434, DateTimeKind.Utc).AddTicks(4151));
        }
    }
}
