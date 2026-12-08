using Microsoft.EntityFrameworkCore;
using PersonalDashboard.Data;
using PersonalDashboard.Models.Dtos;
using PersonalDashboard.Models.Entities;
using PersonalDashboard.Services.Interfaces;

namespace PersonalDashboard.Services.Implementations;

public sealed class ProfileService : IProfileService
{
    public const double SelectedInterestBaseWeight = 1.4;
    public const double LikeDelta = 0.3;
    public const double DislikeDelta = 0.4;
    public const double MinWeight = 0.1;
    public const double MaxWeight = 5.0;

    private readonly AppDbContext _dbContext;

    public ProfileService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<UserProfileDto> GetProfileAsync(CancellationToken ct = default)
    {
        var profile = await EnsureProfileAsync(ct);
        var categories = await _dbContext.InterestCategories
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .ToListAsync(ct);

        var weightsChanged = EnsureDefaultWeightsPopulated(profile, categories);
        if (weightsChanged)
        {
            await _dbContext.SaveChangesAsync(ct);
        }

        return MapToDto(profile, categories);
    }

    public async Task<UserProfileDto> UpdateProfileAsync(UpdateProfileDto dto, CancellationToken ct = default)
    {
        var profile = await EnsureProfileAsync(ct);
        var categories = await _dbContext.InterestCategories
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .ToListAsync(ct);

        var validCodes = categories.ToDictionary(c => c.Code, c => c.Code, StringComparer.OrdinalIgnoreCase);

        var normalizedInterests = dto.Interests
            .Where(i => !string.IsNullOrWhiteSpace(i))
            .Select(i => i.Trim())
            .Where(validCodes.ContainsKey)
            .Select(i => validCodes[i])
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        profile.DisplayName = string.IsNullOrWhiteSpace(dto.DisplayName)
            ? "Пользователь"
            : dto.DisplayName.Trim();

        profile.BirthDate = dto.BirthDate;

        if (dto.BirthDate.HasValue)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            var age = CalculateExactAge(dto.BirthDate.Value, today);
            var zodiac = ResolveZodiacSign(dto.BirthDate.Value);
            profile.AgeYears = age.Years;
            profile.ZodiacSign = zodiac.Name;
        }
        else
        {
            profile.AgeYears = null;
            profile.ZodiacSign = null;
        }

        profile.Interests = normalizedInterests;

        // Пересчитываем веса с сохранением накопленного пользовательского фидбека из NewsInteractions
        var interactions = await _dbContext.NewsInteractions
            .AsNoTracking()
            .ToListAsync(ct);

        var updatedWeights = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        foreach (var category in categories)
        {
            bool isSelected = normalizedInterests.Contains(category.Code, StringComparer.OrdinalIgnoreCase);
            double baseWeight = isSelected ? SelectedInterestBaseWeight : category.DefaultWeight;

            int likes = interactions.Count(x =>
                x.Category.Equals(category.Code, StringComparison.OrdinalIgnoreCase) &&
                x.FeedbackType == NewsFeedbackType.Like);

            int dislikes = interactions.Count(x =>
                x.Category.Equals(category.Code, StringComparison.OrdinalIgnoreCase) &&
                x.FeedbackType == NewsFeedbackType.Dislike);

            double finalWeight = Math.Clamp(
                Math.Round(baseWeight + (likes * LikeDelta) - (dislikes * DislikeDelta), 2),
                MinWeight,
                MaxWeight);

            updatedWeights[category.Code] = finalWeight;
        }

        profile.CategoryWeights = updatedWeights;
        profile.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        return MapToDto(profile, categories);
    }

    private async Task<UserProfile> EnsureProfileAsync(CancellationToken ct)
    {
        var profile = await _dbContext.UserProfiles.FirstOrDefaultAsync(x => x.Id == 1, ct);
        if (profile is not null)
        {
            return profile;
        }

        profile = new UserProfile
        {
            Id = 1,
            DisplayName = "Пользователь",
            Interests = new List<string>(),
            CategoryWeights = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase),
            UpdatedAtUtc = DateTime.UtcNow
        };

        _dbContext.UserProfiles.Add(profile);
        await _dbContext.SaveChangesAsync(ct);
        return profile;
    }

    private static bool EnsureDefaultWeightsPopulated(UserProfile profile, List<InterestCategory> categories)
    {
        bool changed = false;
        var weights = new Dictionary<string, double>(profile.CategoryWeights, StringComparer.OrdinalIgnoreCase);

        foreach (var category in categories)
        {
            if (!weights.ContainsKey(category.Code))
            {
                bool isSelected = profile.Interests.Contains(category.Code, StringComparer.OrdinalIgnoreCase);
                weights[category.Code] = isSelected ? SelectedInterestBaseWeight : category.DefaultWeight;
                changed = true;
            }
        }

        if (changed)
        {
            profile.CategoryWeights = weights;
            profile.UpdatedAtUtc = DateTime.UtcNow;
        }

        return changed;
    }

    private static UserProfileDto MapToDto(UserProfile profile, List<InterestCategory> categories)
    {
        AgeBreakdownDto? ageDto = null;
        ZodiacInfo? zodiacInfo = null;

        if (profile.BirthDate.HasValue)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            ageDto = CalculateExactAge(profile.BirthDate.Value, today);
            zodiacInfo = ResolveZodiacSign(profile.BirthDate.Value);
        }

        var availableCategories = categories.Select(c =>
        {
            bool isSelected = profile.Interests.Contains(c.Code, StringComparer.OrdinalIgnoreCase);
            double currentWeight = profile.CategoryWeights.TryGetValue(c.Code, out var w)
                ? w
                : (isSelected ? SelectedInterestBaseWeight : c.DefaultWeight);

            return new InterestCategoryDto(
                c.Code,
                c.DisplayName,
                c.Icon,
                c.DefaultWeight,
                isSelected,
                currentWeight);
        }).ToList();

        return new UserProfileDto(
            profile.Id,
            profile.DisplayName,
            profile.BirthDate,
            ageDto,
            zodiacInfo?.Name ?? profile.ZodiacSign,
            zodiacInfo?.Symbol,
            zodiacInfo?.Element,
            profile.Interests,
            new Dictionary<string, double>(profile.CategoryWeights, StringComparer.OrdinalIgnoreCase),
            availableCategories,
            profile.UpdatedAtUtc);
    }

    public static AgeBreakdownDto CalculateExactAge(DateOnly birthDate, DateOnly referenceDate)
    {
        if (birthDate > referenceDate)
        {
            return new AgeBreakdownDto(0, 0, 0, "0 лет 0 месяцев 0 дней");
        }

        int years = referenceDate.Year - birthDate.Year;
        if (birthDate.AddYears(years) > referenceDate)
        {
            years--;
        }

        var afterYears = birthDate.AddYears(years);

        int months = (referenceDate.Year - afterYears.Year) * 12 + (referenceDate.Month - afterYears.Month);
        if (afterYears.AddMonths(months) > referenceDate)
        {
            months--;
        }

        var afterMonths = afterYears.AddMonths(months);
        int days = referenceDate.DayNumber - afterMonths.DayNumber;

        string formatted = $"{years} {Pluralize(years, "год", "года", "лет")} " +
                           $"{months} {Pluralize(months, "месяц", "месяца", "месяцев")} " +
                           $"{days} {Pluralize(days, "день", "дня", "дней")}";

        return new AgeBreakdownDto(years, months, days, formatted);
    }

    public static ZodiacInfo ResolveZodiacSign(DateOnly birthDate)
    {
        int m = birthDate.Month;
        int d = birthDate.Day;

        return (m, d) switch
        {
            (12, >= 22) or (1, <= 19) => new ZodiacInfo("Козерог", "♑", "Земля"),
            (1, >= 20) or (2, <= 18) => new ZodiacInfo("Водолей", "♒", "Воздух"),
            (2, >= 19) or (3, <= 20) => new ZodiacInfo("Рыбы", "♓", "Вода"),
            (3, >= 21) or (4, <= 19) => new ZodiacInfo("Овен", "♈", "Огонь"),
            (4, >= 20) or (5, <= 20) => new ZodiacInfo("Телец", "♉", "Земля"),
            (5, >= 21) or (6, <= 20) => new ZodiacInfo("Близнецы", "♊", "Воздух"),
            (6, >= 21) or (7, <= 22) => new ZodiacInfo("Рак", "♋", "Вода"),
            (7, >= 23) or (8, <= 22) => new ZodiacInfo("Лев", "♌", "Огонь"),
            (8, >= 23) or (9, <= 22) => new ZodiacInfo("Дева", "♍", "Земля"),
            (9, >= 23) or (10, <= 22) => new ZodiacInfo("Весы", "♎", "Воздух"),
            (10, >= 23) or (11, <= 21) => new ZodiacInfo("Скорпион", "♏", "Вода"),
            _ => new ZodiacInfo("Стрелец", "♐", "Огонь")
        };
    }

    private static string Pluralize(int value, string one, string few, string many)
    {
        int n = Math.Abs(value) % 100;
        if (n is >= 11 and <= 19) return many;
        return (n % 10) switch
        {
            1 => one,
            >= 2 and <= 4 => few,
            _ => many
        };
    }

    public sealed record ZodiacInfo(string Name, string Symbol, string Element);
}