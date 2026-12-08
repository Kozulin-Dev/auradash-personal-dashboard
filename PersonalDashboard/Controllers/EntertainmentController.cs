using Microsoft.AspNetCore.Mvc;
using PersonalDashboard.Models.Dtos;
using PersonalDashboard.Services.Interfaces;

namespace PersonalDashboard.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class EntertainmentController : ControllerBase
{
    private readonly IEntertainmentService _entertainmentService;

    public EntertainmentController(IEntertainmentService entertainmentService)
    {
        _entertainmentService = entertainmentService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(EntertainmentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<EntertainmentDto>> GetDaily(
        [FromQuery] DateOnly? date,
        CancellationToken ct)
    {
        var targetDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var result = await _entertainmentService.GetDailyEntertainmentAsync(targetDate, ct);
        return Ok(result);
    }

    [HttpPost("tarot/draw")]
    [ProducesResponseType(typeof(DrawTarotDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DrawTarotDto>> DrawTarot(
        [FromQuery] DateOnly? date,
        CancellationToken ct)
    {
        var targetDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var result = await _entertainmentService.DrawTarotAsync(targetDate, ct);
        return Ok(result);
    }

    [HttpPost("tarot/reset")]
    [ProducesResponseType(typeof(EntertainmentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<EntertainmentDto>> ResetTarot(
        [FromQuery] DateOnly? date,
        CancellationToken ct)
    {
        var targetDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var result = await _entertainmentService.ResetTarotAsync(targetDate, ct);
        return Ok(result);
    }

    [HttpPost("dice/roll")]
    [ProducesResponseType(typeof(RollDiceDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RollDiceDto>> RollDice(
        [FromQuery] DateOnly? date,
        CancellationToken ct)
    {
        var targetDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var result = await _entertainmentService.RollDiceAsync(targetDate, ct);
        return Ok(result);
    }
}