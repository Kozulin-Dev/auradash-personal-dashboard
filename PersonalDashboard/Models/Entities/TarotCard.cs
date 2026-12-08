using System.ComponentModel.DataAnnotations;

namespace PersonalDashboard.Models.Entities;

public sealed class TarotCard
{
    public int Id { get; set; }

    public int ArcanaNumber { get; set; }

    [Required]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Symbol { get; set; } = "🃏";

    [Required]
    [MaxLength(250)]
    public string Keywords { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string Meaning { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Advice { get; set; } = string.Empty;
}