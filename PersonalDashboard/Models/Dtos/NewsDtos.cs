using System.ComponentModel.DataAnnotations;
using PersonalDashboard.Models.Entities;

namespace PersonalDashboard.Models.Dtos;

public sealed record NewsExplainDetailsDto(
    double CategoryWeight,
    int PercentDelta,
    bool IsExplicitInterest,
    int LikesCountInCategory,
    int DislikesCountInCategory,
    double FreshnessBonus);

public sealed record NewsItemDto(
    string ArticleHash,
    string Title,
    string Summary,
    string Url,
    string SourceName,
    string Category,
    string CategoryDisplayName,
    DateTime PublishedAtUtc,
    double RelevanceScore,
    string ExplainReason,
    NewsExplainDetailsDto ExplainDetails,
    NewsFeedbackType? UserFeedback);

public sealed record NewsFeedResponseDto(
    List<NewsItemDto> Items,
    bool IsDegraded,
    bool IsFromCache,
    string? StatusMessage,
    List<string> FailedSources,
    DateTime FetchedAtUtc,
    Dictionary<string, double> CategoryWeights);

public sealed class NewsFeedbackDto
{
    [Required(ErrorMessage = "URL статьи обязателен.")]
    [MaxLength(2048)]
    public string ArticleUrl { get; set; } = string.Empty;

    [MaxLength(300)]
    public string ArticleTitle { get; set; } = string.Empty;

    [Required(ErrorMessage = "Категория обязательна.")]
    [MaxLength(60)]
    public string Category { get; set; } = string.Empty;

    [Required]
    public NewsFeedbackType FeedbackType { get; set; }
}

public sealed record NewsFeedbackResultDto(
    string ArticleHash,
    string Category,
    NewsFeedbackType AppliedFeedback,
    double NewCategoryWeight,
    Dictionary<string, double> UpdatedWeights,
    string Message);