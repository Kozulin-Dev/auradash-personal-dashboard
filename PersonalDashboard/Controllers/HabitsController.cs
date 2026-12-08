using Microsoft.AspNetCore.Mvc;
using PersonalDashboard.Models.Dtos;
using PersonalDashboard.Services.Interfaces;

namespace PersonalDashboard.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class HabitsController : ControllerBase
{
    private readonly IHabitService _habitService;

    public HabitsController(IHabitService habitService)
    {
        _habitService = habitService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(HabitBoardDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<HabitBoardDto>> GetHabits(
        [FromQuery] DateOnly? date,
        CancellationToken ct)
    {
        var targetDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var board = await _habitService.GetHabitsForDateAsync(targetDate, ct);
        return Ok(board);
    }

    [HttpPost]
    [ProducesResponseType(typeof(HabitDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<HabitDto>> CreateHabit(
        [FromBody] CreateHabitDto dto,
        CancellationToken ct)
    {
        try
        {
            var created = await _habitService.CreateHabitAsync(dto, ct);
            var todayStr = DateOnly.FromDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd");
            return CreatedAtAction(nameof(GetHabits), new { date = todayStr }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Некорректные данные привычки",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteHabit(int id, CancellationToken ct)
    {
        bool deleted = await _habitService.DeactivateHabitAsync(id, ct);
        if (!deleted)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Привычка не найдена",
                Detail = $"Активная привычка с ID {id} не найдена.",
                Status = StatusCodes.Status404NotFound
            });
        }

        return NoContent();
    }

    [HttpPost("{id:int}/toggle")]
    [ProducesResponseType(typeof(HabitDayToggleResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<HabitDayToggleResultDto>> ToggleHabit(
        int id,
        [FromQuery] DateOnly? date,
        CancellationToken ct)
    {
        var targetDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow);

        try
        {
            var result = await _habitService.ToggleHabitCompletionAsync(id, targetDate, ct);
            if (result is null)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Привычка не найдена",
                    Detail = $"Активная привычка с ID {id} не найдена.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Операция недопустима для выбранной даты",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
    }

    [HttpGet("calendar-summary")]
    [ProducesResponseType(typeof(HabitMonthSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<HabitMonthSummaryDto>> GetCalendarSummary(
        [FromQuery] int? year,
        [FromQuery] int? month,
        CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        int targetYear = year ?? now.Year;
        int targetMonth = month ?? now.Month;

        if (targetYear is < 1900 or > 2100 || targetMonth is < 1 or > 12)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Некорректный период календаря",
                Detail = "Параметр year должен быть в диапазоне 1900..2100, а month — от 1 до 12.",
                Status = StatusCodes.Status400BadRequest
            });
        }

        var summary = await _habitService.GetMonthSummaryAsync(targetYear, targetMonth, ct);
        return Ok(summary);
    }
}