using System.ComponentModel.DataAnnotations;

namespace PersonalDashboard.Models.Dtos;

public sealed record AgeBreakdownDto(
    int Years,
    int Months,
    int Days,
    string Formatted);

public sealed record InterestCategoryDto(
    string Code,
    string DisplayName,
    string Icon,
    double DefaultWeight,
    bool IsSelected,
    double CurrentWeight);

public sealed record UserProfileDto(
    int Id,
    string DisplayName,
    DateOnly? BirthDate,
    AgeBreakdownDto? Age,
    string? ZodiacSign,
    string? ZodiacSymbol,
    string? ZodiacElement,
    List<string> Interests,
    Dictionary<string, double> CategoryWeights,
    List<InterestCategoryDto> AvailableCategories,
    DateTime UpdatedAtUtc);

public sealed class UpdateProfileDto : IValidatableObject
{
    [Required(ErrorMessage = "Имя пользователя обязательно.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Имя должно содержать от 1 до 100 символов.")]
    public string DisplayName { get; set; } = "Пользователь";

    public DateOnly? BirthDate { get; set; }

    public List<string> Interests { get; set; } = new();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (BirthDate.HasValue)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            if (BirthDate.Value > today)
            {
                yield return new ValidationResult(
                    "Дата рождения не может быть в будущем.",
                    [nameof(BirthDate)]);
            }

            if (BirthDate.Value < new DateOnly(1900, 1, 1))
            {
                yield return new ValidationResult(
                    "Дата рождения не может быть раньше 01.01.1900.",
                    [nameof(BirthDate)]);
            }
        }
    }
}