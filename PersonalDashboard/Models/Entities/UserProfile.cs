using System.ComponentModel.DataAnnotations;

namespace PersonalDashboard.Models.Entities;

public sealed class UserProfile
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string DisplayName { get; set; } = "Пользователь";

    public DateOnly? BirthDate { get; set; }

    public int? AgeYears { get; set; }

    [MaxLength(50)]
    public string? ZodiacSign { get; set; }

    public List<string> Interests { get; set; } = new();

    public Dictionary<string, double> CategoryWeights { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}