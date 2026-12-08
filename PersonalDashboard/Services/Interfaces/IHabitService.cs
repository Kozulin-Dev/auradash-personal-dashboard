using PersonalDashboard.Models.Dtos;

namespace PersonalDashboard.Services.Interfaces;

public interface IHabitService
{
    Task<HabitBoardDto> GetHabitsForDateAsync(DateOnly date, CancellationToken ct = default);
    Task<HabitMonthSummaryDto> GetMonthSummaryAsync(int year, int month, CancellationToken ct = default);
    Task<HabitDto> CreateHabitAsync(CreateHabitDto dto, CancellationToken ct = default);
    Task<bool> DeactivateHabitAsync(int habitId, CancellationToken ct = default);
    Task<HabitDayToggleResultDto?> ToggleHabitCompletionAsync(int habitId, DateOnly date, CancellationToken ct = default);
}