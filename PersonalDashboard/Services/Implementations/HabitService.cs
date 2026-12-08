using Microsoft.EntityFrameworkCore;
using PersonalDashboard.Data;
using PersonalDashboard.Models.Dtos;
using PersonalDashboard.Models.Entities;
using PersonalDashboard.Services.Interfaces;

namespace PersonalDashboard.Services.Implementations;

public sealed class HabitService : IHabitService
{
    private readonly AppDbContext _dbContext;

    public HabitService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<HabitBoardDto> GetHabitsForDateAsync(DateOnly date, CancellationToken ct = default)
    {
        var activeHabits = await _dbContext.Habits
            .AsNoTracking()
            .Where(h => h.IsActive)
            .Include(h => h.Logs)
            .OrderBy(h => h.CreatedAtUtc)
            .ToListAsync(ct);

        var serverToday = DateOnly.FromDateTime(DateTime.Now);
        var items = new List<HabitDayStatusDto>(activeHabits.Count);

        foreach (var habit in activeHabits)
        {
            var dayLog = habit.Logs.FirstOrDefault(l => l.Date == date);
            bool isCompletedOnDate = dayLog is { IsCompleted: true };

            var completedDates = habit.Logs
                .Where(l => l.IsCompleted)
                .Select(l => l.Date)
                .ToHashSet();

            var (currentStreak, bestStreak) = CalculateStreaks(completedDates, date, serverToday);

            items.Add(new HabitDayStatusDto(
                habit.Id,
                habit.Title,
                habit.Description,
                habit.Icon,
                habit.Color,
                date,
                isCompletedOnDate,
                isCompletedOnDate ? dayLog!.CompletedAtUtc : null,
                currentStreak,
                bestStreak));
        }

        int totalCount = items.Count;
        int completedCount = items.Count(i => i.IsCompleted);
        int completionPercent = totalCount == 0
            ? 0
            : (int)Math.Round(completedCount * 100.0 / totalCount);

        return new HabitBoardDto(date, completedCount, totalCount, completionPercent, items);
    }

    public async Task<HabitMonthSummaryDto> GetMonthSummaryAsync(int year, int month, CancellationToken ct = default)
    {
        if (year is < 1900 or > 2100) throw new ArgumentOutOfRangeException(nameof(year));
        if (month is < 1 or > 12) throw new ArgumentOutOfRangeException(nameof(month));

        var startDate = new DateOnly(year, month, 1);
        var endDate = startDate.AddMonths(1).AddDays(-1);

        int activeHabitsCount = await _dbContext.Habits
            .AsNoTracking()
            .CountAsync(h => h.IsActive, ct);

        var logsInMonth = await _dbContext.HabitLogs
            .AsNoTracking()
            .Where(l => l.IsCompleted && l.Habit.IsActive && l.Date >= startDate && l.Date <= endDate)
            .GroupBy(l => l.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        var days = logsInMonth
            .OrderBy(x => x.Date)
            .Select(x => new HabitDayProgressDto(x.Date, x.Count, activeHabitsCount))
            .ToList();

        return new HabitMonthSummaryDto(year, month, days);
    }

    public async Task<HabitDto> CreateHabitAsync(CreateHabitDto dto, CancellationToken ct = default)
    {
        string cleanTitle = dto.Title.Trim();
        if (string.IsNullOrWhiteSpace(cleanTitle))
        {
            throw new ArgumentException("Название привычки не может состоять только из пробелов.", nameof(dto));
        }

        var habit = new Habit
        {
            Title = cleanTitle,
            Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
            Icon = string.IsNullOrWhiteSpace(dto.Icon) ? "✨" : dto.Icon.Trim(),
            Color = string.IsNullOrWhiteSpace(dto.Color) ? "#6366F1" : dto.Color.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            IsActive = true
        };

        _dbContext.Habits.Add(habit);
        await _dbContext.SaveChangesAsync(ct);

        return new HabitDto(
            habit.Id,
            habit.Title,
            habit.Description,
            habit.Icon,
            habit.Color,
            habit.CreatedAtUtc,
            habit.IsActive,
            0,
            0,
            0);
    }

    public async Task<bool> DeactivateHabitAsync(int habitId, CancellationToken ct = default)
    {
        var habit = await _dbContext.Habits.FirstOrDefaultAsync(h => h.Id == habitId && h.IsActive, ct);
        if (habit is null)
        {
            return false;
        }

        habit.IsActive = false;
        await _dbContext.SaveChangesAsync(ct);
        return true;
    }

    public async Task<HabitDayToggleResultDto?> ToggleHabitCompletionAsync(int habitId, DateOnly date, CancellationToken ct = default)
    {
        var serverToday = DateOnly.FromDateTime(DateTime.Now);
        if (date > serverToday.AddDays(1))
        {
            throw new InvalidOperationException("Нельзя отмечать выполнение привычки для будущих дат.");
        }

        var habit = await _dbContext.Habits
            .Include(h => h.Logs)
            .FirstOrDefaultAsync(h => h.Id == habitId && h.IsActive, ct);

        if (habit is null)
        {
            return null;
        }

        var existingLog = habit.Logs.FirstOrDefault(l => l.Date == date);
        bool newCompletedState;

        if (existingLog is null)
        {
            existingLog = new HabitLog
            {
                HabitId = habitId,
                Date = date,
                IsCompleted = true,
                CompletedAtUtc = DateTime.UtcNow
            };
            habit.Logs.Add(existingLog);
            newCompletedState = true;
        }
        else
        {
            existingLog.IsCompleted = !existingLog.IsCompleted;
            existingLog.CompletedAtUtc = DateTime.UtcNow;
            newCompletedState = existingLog.IsCompleted;
        }

        await _dbContext.SaveChangesAsync(ct);

        var completedDates = habit.Logs
            .Where(l => l.IsCompleted)
            .Select(l => l.Date)
            .ToHashSet();

        var (currentStreak, bestStreak) = CalculateStreaks(completedDates, date, serverToday);

        return new HabitDayToggleResultDto(
            habit.Id,
            date,
            newCompletedState,
            currentStreak,
            bestStreak);
    }

    private static (int CurrentStreak, int BestStreak) CalculateStreaks(
        HashSet<DateOnly> completedDates,
        DateOnly referenceDate,
        DateOnly serverToday)
    {
        if (completedDates.Count == 0)
        {
            return (0, 0);
        }

        // Текущий стрик отсчитывается от актуальной опорной даты: если сегодня ещё не отмечено,
        // серия не сгорает, если была отметка вчера.
        var anchor = completedDates.Contains(referenceDate) && referenceDate > serverToday
            ? referenceDate
            : serverToday;

        int currentStreak = 0;
        var cursor = completedDates.Contains(anchor) ? anchor : anchor.AddDays(-1);
        while (completedDates.Contains(cursor))
        {
            currentStreak++;
            cursor = cursor.AddDays(-1);
        }

        var sorted = completedDates.OrderBy(d => d).ToList();
        int bestStreak = 1;
        int running = 1;

        for (int i = 1; i < sorted.Count; i++)
        {
            if (sorted[i] == sorted[i - 1].AddDays(1))
            {
                running++;
                if (running > bestStreak) bestStreak = running;
            }
            else
            {
                running = 1;
            }
        }

        return (currentStreak, bestStreak);
    }
}