using System.ComponentModel.DataAnnotations;

namespace PersonalDashboard.Models.Entities;

public sealed class NewsInteraction
{
    public int Id { get; set; }

    [Required]
    [MaxLength(2048)]
    public string ArticleUrl { get; set; } = string.Empty;

    [Required]
    [MaxLength(64)]
    public string ArticleHash { get; set; } = string.Empty;

    [MaxLength(300)]
    public string ArticleTitle { get; set; } = string.Empty;

    [Required]
    [MaxLength(60)]
    public string Category { get; set; } = string.Empty;

    public NewsFeedbackType FeedbackType { get; set; }

    public DateTime InteractedAtUtc { get; set; } = DateTime.UtcNow;
}