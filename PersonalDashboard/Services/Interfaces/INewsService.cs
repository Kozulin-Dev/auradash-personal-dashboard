using PersonalDashboard.Models.Dtos;

namespace PersonalDashboard.Services.Interfaces;

public interface INewsService
{
    Task<NewsFeedResponseDto> GetPersonalizedFeedAsync(bool forceRefresh = false, CancellationToken ct = default);
    Task<NewsFeedbackResultDto> RecordFeedbackAsync(NewsFeedbackDto dto, CancellationToken ct = default);
    Task<Dictionary<string, double>> ResetAdaptationAsync(CancellationToken ct = default);
}