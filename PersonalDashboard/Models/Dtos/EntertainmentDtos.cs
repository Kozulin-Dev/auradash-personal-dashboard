namespace PersonalDashboard.Models.Dtos;

public sealed record TarotCardDto(
    int? CardId,
    int? ArcanaNumber,
    string Name,
    string Symbol,
    string Keywords,
    string Meaning,
    string Advice,
    DateTime? DrawnAtUtc);

public sealed record EntertainmentDto(
    DateOnly Date,
    string Disclaimer,
    string AffirmationText,
    string AffirmationFocusArea,
    string? ZodiacSign,
    string HoroscopeText,
    TarotCardDto? TarotCard,
    bool IsTarotLocked,
    bool CanDrawTarot,
    DateTime? LastManualResetAtUtc,
    int? DiceRollValue,
    DateTime? DiceRolledAtUtc);

public sealed record DrawTarotDto(
    bool Success,
    string Message,
    bool IsTarotLocked,
    TarotCardDto? TarotCard);

public sealed record RollDiceDto(
    DateOnly Date,
    int Value,
    DateTime RolledAtUtc,
    string Interpretation);