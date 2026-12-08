using Microsoft.AspNetCore.Mvc;
using PersonalDashboard.Models.Dtos;
using PersonalDashboard.Services.Interfaces;

namespace PersonalDashboard.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class NewsController : ControllerBase
{
    private readonly INewsService _newsService;

    public NewsController(INewsService newsService)
    {
        _newsService = newsService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(NewsFeedResponseDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<NewsFeedResponseDto>> GetFeed(
        [FromQuery] bool forceRefresh = false,
        CancellationToken ct = default)
    {
        var feed = await _newsService.GetPersonalizedFeedAsync(forceRefresh, ct);
        return Ok(feed);
    }

    [HttpPost("feedback")]
    [ProducesResponseType(typeof(NewsFeedbackResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<NewsFeedbackResultDto>> RecordFeedback(
        [FromBody] NewsFeedbackDto dto,
        CancellationToken ct)
    {
        if (!Uri.TryCreate(dto.ArticleUrl?.Trim(), UriKind.Absolute, out var parsedUri) ||
            (parsedUri.Scheme != Uri.UriSchemeHttp && parsedUri.Scheme != Uri.UriSchemeHttps))
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Некорректный URL статьи",
                Detail = "Поле articleUrl должно содержать валидный HTTP/HTTPS адрес.",
                Status = StatusCodes.Status400BadRequest
            });
        }

        var result = await _newsService.RecordFeedbackAsync(dto, ct);
        return Ok(result);
    }

    [HttpPost("reset-adaptation")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ResetAdaptation(CancellationToken ct)
    {
        var resetWeights = await _newsService.ResetAdaptationAsync(ct);
        return Ok(new
        {
            message = "Веса рекомендаций сброшены к базовым настройкам интересов профиля.",
            weights = resetWeights
        });
    }
}