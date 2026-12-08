using System.ComponentModel.DataAnnotations;

namespace PersonalDashboard.Models.Entities;

public sealed class Habit
{
    public int Id { get; set; }

    [Required]
    [MaxLength(120)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(400)]
    public string? Description { get; set; }

    [MaxLength(20)]
    public string Icon { get; set; } = "✨";

    [MaxLength(20)]
    public string Color { get; set; } = "#6366F1";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;

    public ICollection<HabitLog> Logs { get; set; } = new List<HabitLog>();
}