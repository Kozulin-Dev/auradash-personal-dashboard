namespace PersonalDashboard.Models.Entities;

public sealed class HabitLog
{
    public int Id { get; set; }

    public int HabitId { get; set; }
    public Habit Habit { get; set; } = null!;

    public DateOnly Date { get; set; }

    public bool IsCompleted { get; set; } = true;

    public DateTime CompletedAtUtc { get; set; } = DateTime.UtcNow;
}