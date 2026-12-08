using System.ComponentModel.DataAnnotations;

namespace PersonalDashboard.Models.Dtos;

public sealed class CreateHabitDto
{
    [Required(ErrorMessage = "Название привычки обязательно.")]
    [StringLength(120, MinimumLength = 1, ErrorMessage = "Название должно быть от 1 до 120 символов.")]
    public string Title { get; set; } = string.Empty;

    [MaxLength(400, ErrorMessage = "Описание не должно превышать 400 символов.")]
    public string? Description { get; set; }

    [MaxLength(20)]
    public string Icon { get; set; } = "✨";

    [MaxLength(20)]
    public string Color { get; set; } = "#6366F1";
}

public sealed record HabitDto(
    int Id,
    string Title,
    string? Description,
    string Icon,
    string Color,
    DateTime CreatedAtUtc,
    bool IsActive,
    int CurrentStreak,
    int BestStreak,
    int TotalCompletions);

public sealed record HabitDayStatusDto(
    int HabitId,
    string Title,
    string? Description,
    string Icon,
    string Color,
    DateOnly Date,
    bool IsCompleted,
    DateTime? CompletedAtUtc,
    int CurrentStreak,
    int BestStreak);

public sealed record HabitBoardDto(
    DateOnly Date,
    int CompletedCount,
    int TotalCount,
    int CompletionPercent,
    List<HabitDayStatusDto> Habits);

public sealed record HabitDayToggleResultDto(
    int HabitId,
    DateOnly Date,
    bool IsCompleted,
    int CurrentStreak,
    int BestStreak);

public sealed record HabitDayProgressDto(
    DateOnly Date,
    int CompletedCount,
    int TotalActiveHabits);

public sealed record HabitMonthSummaryDto(
    int Year,
    int Month,
    List<HabitDayProgressDto> Days);