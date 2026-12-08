using Microsoft.EntityFrameworkCore;
using PersonalDashboard.Data;
using PersonalDashboard.Models.Dtos;
using PersonalDashboard.Models.Entities;
using PersonalDashboard.Services.Interfaces;

namespace PersonalDashboard.Services.Implementations;

public sealed class EntertainmentService : IEntertainmentService
{
    public const string DisclaimerText =
        "Только для развлечения. Гороскоп, карты Таро и бросок кубика носят исключительно игровой и рефлексивный характер.";

    private static readonly string[] HoroscopeThemes =
    [
        "Удачный день для фокусировки на ключевых задачах и наведения порядка в делах.",
        "Благоприятное время для диалога, обмена идеями и поиска союзников.",
        "Интуиция поможет обойти скрытые шероховатости — доверяйте первому спокойному выводу.",
        "Хороший момент закрыть старые мелкие задачи, которые давно откладывались.",
        "Энергия дня поддерживает обучение, эксперименты и нестандартный подход.",
        "Сохраняйте ровный темп: спокойная последовательность сегодня эффективнее спешки.",
        "Небольшая пауза в середине дня поможет увидеть более простое решение сложного вопроса."
    ];

    private static readonly string[] HoroscopeAdviceBySign =
    [
        "Звезды советуют не распыляться: выберите 1–2 приоритета и доведите их до результата.",
        "Обратите внимание на детали и не стесняйтесь задавать уточняющие вопросы.",
        "Позвольте себе немного творчества даже в рутинных процессах.",
        "Вечер лучше посвятить отдыху и восстановлению внутреннего баланса."
    ];

    private readonly AppDbContext _dbContext;

    public EntertainmentService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<EntertainmentDto> GetDailyEntertainmentAsync(DateOnly date, CancellationToken ct = default)
    {
        var profile = await _dbContext.UserProfiles.AsNoTracking().FirstOrDefaultAsync(x => x.Id == 1, ct);
        var entry = await EnsureDailyEntryAsync(date, profile?.ZodiacSign, ct);
        return await BuildDtoAsync(entry, ct);
    }

    public async Task<DrawTarotDto> DrawTarotAsync(DateOnly date, CancellationToken ct = default)
    {
        var profile = await _dbContext.UserProfiles.AsNoTracking().FirstOrDefaultAsync(x => x.Id == 1, ct);
        var entry = await EnsureDailyEntryAsync(date, profile?.ZodiacSign, ct);

        if (entry.IsTarotLocked && !string.IsNullOrWhiteSpace(entry.TarotCardName))
        {
            var existingDto = await BuildDtoAsync(entry, ct);
            return new DrawTarotDto(
                false,
                "Карта дня уже вытянута. Нажмите «Сбросить карту», если хотите выполнить ручной сброс.",
                true,
                existingDto.TarotCard);
        }

        var allCards = await _dbContext.TarotCards.AsNoTracking().ToListAsync(ct);
        if (allCards.Count == 0)
        {
            throw new InvalidOperationException("В базе данных отсутствуют карты Таро.");
        }

        var selectedCard = allCards[Random.Shared.Next(allCards.Count)];

        entry.TarotCardId = selectedCard.Id;
        entry.TarotCardName = selectedCard.Name;
        entry.TarotCardSymbol = selectedCard.Symbol;
        entry.TarotCardMeaning = selectedCard.Meaning;
        entry.TarotCardAdvice = selectedCard.Advice;
        entry.TarotDrawnAtUtc = DateTime.UtcNow;
        entry.IsTarotLocked = true;
        entry.TarotCard = selectedCard;

        await _dbContext.SaveChangesAsync(ct);

        var cardDto = new TarotCardDto(
            selectedCard.Id,
            selectedCard.ArcanaNumber,
            selectedCard.Name,
            selectedCard.Symbol,
            selectedCard.Keywords,
            selectedCard.Meaning,
            selectedCard.Advice,
            entry.TarotDrawnAtUtc);

        return new DrawTarotDto(
            true,
            $"Вытянута карта дня: {selectedCard.Name}",
            true,
            cardDto);
    }

    public async Task<EntertainmentDto> ResetTarotAsync(DateOnly date, CancellationToken ct = default)
    {
        var profile = await _dbContext.UserProfiles.AsNoTracking().FirstOrDefaultAsync(x => x.Id == 1, ct);
        var entry = await EnsureDailyEntryAsync(date, profile?.ZodiacSign, ct);

        entry.TarotCardId = null;
        entry.TarotCard = null;
        entry.TarotCardName = null;
        entry.TarotCardSymbol = null;
        entry.TarotCardMeaning = null;
        entry.TarotCardAdvice = null;
        entry.TarotDrawnAtUtc = null;
        entry.IsTarotLocked = false;
        entry.LastManualResetAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        return await BuildDtoAsync(entry, ct);
    }

    public async Task<RollDiceDto> RollDiceAsync(DateOnly date, CancellationToken ct = default)
    {
        var profile = await _dbContext.UserProfiles.AsNoTracking().FirstOrDefaultAsync(x => x.Id == 1, ct);
        var entry = await EnsureDailyEntryAsync(date, profile?.ZodiacSign, ct);

        int value = Random.Shared.Next(1, 7);
        var rolledAt = DateTime.UtcNow;

        entry.DiceRollValue = value;
        entry.DiceRolledAtUtc = rolledAt;

        await _dbContext.SaveChangesAsync(ct);

        string interpretation = value switch
        {
            1 => "Выпала 1 — время сделать паузу и проверить базовые вещи.",
            2 => "Выпала 2 — стоит рассмотреть альтернативу или посоветоваться.",
            3 => "Выпала 3 — нейтральный баланс: действуйте осторожно, но уверенно.",
            4 => "Выпала 4 — устойчивый результат, фундамент надежен.",
            5 => "Выпала 5 — отличный импульс! Инициатива принесет плоды.",
            _ => "Выпала 6 — максимальная удача для смелого шага!"
        };

        return new RollDiceDto(date, value, rolledAt, interpretation);
    }

    private async Task<DailyEntertainment> EnsureDailyEntryAsync(
        DateOnly date,
        string? currentZodiacSign,
        CancellationToken ct)
    {
        var entry = await _dbContext.DailyEntertainments
            .Include(x => x.TarotCard)
            .FirstOrDefaultAsync(x => x.Date == date, ct);

        bool isNew = entry is null;
        bool modified = false;

        if (entry is null)
        {
            var affirmation = await PickDailyAffirmationAsync(date, ct);
            entry = new DailyEntertainment
            {
                Date = date,
                AffirmationText = affirmation.Text,
                IsTarotLocked = false
            };
            _dbContext.DailyEntertainments.Add(entry);
            modified = true;
        }
        else if (string.IsNullOrWhiteSpace(entry.AffirmationText))
        {
            var affirmation = await PickDailyAffirmationAsync(date, ct);
            entry.AffirmationText = affirmation.Text;
            modified = true;
        }

        // Обновляем гороскоп при первом запросе или если пользователь сменил дату рождения / знак зодиака
        if (!string.Equals(entry.ZodiacSignSnapshot, currentZodiacSign, StringComparison.Ordinal) ||
            string.IsNullOrWhiteSpace(entry.HoroscopeText))
        {
            entry.ZodiacSignSnapshot = currentZodiacSign;
            entry.HoroscopeText = BuildHoroscopeText(date, currentZodiacSign);
            modified = true;
        }

        if (isNew || modified)
        {
            await _dbContext.SaveChangesAsync(ct);
        }

        return entry;
    }

    private async Task<Affirmation> PickDailyAffirmationAsync(DateOnly date, CancellationToken ct)
    {
        var affirmations = await _dbContext.Affirmations
            .AsNoTracking()
            .OrderBy(a => a.Id)
            .ToListAsync(ct);

        if (affirmations.Count == 0)
        {
            return new Affirmation
            {
                Text = "Сегодня отличный день для осознанных шагов к вашим целям.",
                FocusArea = "Фокус"
            };
        }

        int index = Math.Abs(date.DayNumber) % affirmations.Count;
        return affirmations[index];
    }

    private async Task<EntertainmentDto> BuildDtoAsync(DailyEntertainment entry, CancellationToken ct)
    {
        var matchedAffirmation = await _dbContext.Affirmations
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Text == entry.AffirmationText, ct);

        TarotCardDto? tarotDto = null;
        if (!string.IsNullOrWhiteSpace(entry.TarotCardName))
        {
            tarotDto = new TarotCardDto(
                entry.TarotCardId,
                entry.TarotCard?.ArcanaNumber,
                entry.TarotCardName,
                entry.TarotCardSymbol ?? "🃏",
                entry.TarotCard?.Keywords ?? string.Empty,
                entry.TarotCardMeaning ?? string.Empty,
                entry.TarotCardAdvice ?? string.Empty,
                entry.TarotDrawnAtUtc);
        }

        return new EntertainmentDto(
            entry.Date,
            DisclaimerText,
            entry.AffirmationText,
            matchedAffirmation?.FocusArea ?? "Настрой дня",
            entry.ZodiacSignSnapshot,
            entry.HoroscopeText ?? BuildHoroscopeText(entry.Date, entry.ZodiacSignSnapshot),
            tarotDto,
            entry.IsTarotLocked,
            !entry.IsTarotLocked,
            entry.LastManualResetAtUtc,
            entry.DiceRollValue,
            entry.DiceRolledAtUtc);
    }

    private static string BuildHoroscopeText(DateOnly date, string? zodiacSign)
    {
        if (string.IsNullOrWhiteSpace(zodiacSign))
        {
            return "Укажите дату рождения в профиле, чтобы получать персональный гороскоп на каждый день (только для развлечения).";
        }

        int seed = Math.Abs(HashCode.Combine(date.DayNumber, zodiacSign));
        string theme = HoroscopeThemes[seed % HoroscopeThemes.Length];
        string advice = HoroscopeAdviceBySign[(seed / 7) % HoroscopeAdviceBySign.Length];

        return $"{zodiacSign} ({date:dd.MM}): {theme} {advice} [Только для развлечения]";
    }
}