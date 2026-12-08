using System.ComponentModel.DataAnnotations;

namespace PersonalDashboard.Models.Entities;

public sealed class DailyEntertainment
{
    public int Id { get; set; }

    public DateOnly Date { get; set; }

    [MaxLength(500)]
    public string AffirmationText { get; set; } = string.Empty;

    [MaxLength(1500)]
    public string? HoroscopeText { get; set; }

    [MaxLength(50)]
    public string? ZodiacSignSnapshot { get; set; }

    public int? TarotCardId { get; set; }
    public TarotCard? TarotCard { get; set; }

    [MaxLength(120)]
    public string? TarotCardName { get; set; }

    [MaxLength(20)]
    public string? TarotCardSymbol { get; set; }

    [MaxLength(1000)]
    public string? TarotCardMeaning { get; set; }

    [MaxLength(500)]
    public string? TarotCardAdvice { get; set; }

    public DateTime? TarotDrawnAtUtc { get; set; }

    public bool IsTarotLocked { get; set; }

    public DateTime? LastManualResetAtUtc { get; set; }

    public int? DiceRollValue { get; set; }

    public DateTime? DiceRolledAtUtc { get; set; }
}