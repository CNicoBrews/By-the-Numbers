using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ByTheNumbers.Api.DTOs;
using ByTheNumbers.Api.Mapping;
using ByTheNumbers.Domain.Interfaces.Services;

namespace ByTheNumbers.Api.Controllers;

[Authorize]
[ApiController]
[Route("api")]
public class SportsController : ControllerBase
{
    private readonly IPicksService _picksService;
    private readonly ILogger<SportsController> _logger;

    public SportsController(IPicksService picksService, ILogger<SportsController> logger)
    {
        _picksService = picksService;
        _logger = logger;
    }

    /// <summary>
    /// Gets the list of available sports.
    /// </summary>
    [HttpGet("sports")]
    [ProducesResponseType(typeof(List<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSports()
    {
        _logger.LogInformation("GET /api/sports");
        var sports = await _picksService.GetSportsAsync();
        return Ok(sports);
    }

    /// <summary>
    /// Gets head-to-head odds for a specific sport.
    /// </summary>
    [HttpGet("sports/{sport}/odds")]
    [ProducesResponseType(typeof(List<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOdds(string sport)
    {
        _logger.LogInformation("GET /api/sports/{Sport}/odds", sport);
        var odds = await _picksService.GetOddsAsync(sport);
        return Ok(odds);
    }

    /// <summary>
    /// Gets computed betting picks for a specific sport.
    /// </summary>
    [HttpGet("sports/{sport}/picks")]
    [ProducesResponseType(typeof(List<BettingPickDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPicks(string sport)
    {
        _logger.LogInformation("GET /api/sports/{Sport}/picks", sport);
        var picks = await _picksService.GetPicksAsync(sport);
        var dtos = picks.Select(p => p.ToDto()).ToList();
        return Ok(dtos);
    }

    /// <summary>
    /// Gets historical betting picks for a specific sport from the database.
    /// </summary>
    [HttpGet("sports/{sport}/history")]
    [ProducesResponseType(typeof(List<BettingPickDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPickHistory(string sport, [FromQuery] int count = 20)
    {
        _logger.LogInformation("GET /api/sports/{Sport}/history?count={Count}", sport, count);
        var picks = await _picksService.GetPickHistoryAsync(sport, count);
        var dtos = picks.Select(p => p.ToDto()).ToList();
        return Ok(dtos);
    }

    /// <summary>
    /// Gets team statistics for a specific team.
    /// </summary>
    [HttpGet("stats/{teamName}")]
    [ProducesResponseType(typeof(TeamStatsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTeamStats(string teamName)
    {
        _logger.LogInformation("GET /api/stats/{TeamName}", teamName);
        var stats = await _picksService.GetTeamStatsAsync(teamName);

        if (stats == null)
        {
            return NotFound(new ErrorDto { Message = $"Team '{teamName}' not found." });
        }

        return Ok(stats.ToDto());
    }
}
