using System.ComponentModel.DataAnnotations;

namespace PersonalDashboard.Models.Entities;

public sealed class Affirmation
{
    public int Id { get; set; }

    [Required]
    [MaxLength(500)]
    public string Text { get; set; } = string.Empty;

    [Required]
    [MaxLength(60)]
    public string FocusArea { get; set; } = string.Empty;
}