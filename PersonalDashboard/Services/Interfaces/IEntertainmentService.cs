using PersonalDashboard.Models.Dtos;

namespace PersonalDashboard.Services.Interfaces;

public interface IEntertainmentService
{
    Task<EntertainmentDto> GetDailyEntertainmentAsync(DateOnly date, CancellationToken ct = default);
    Task<DrawTarotDto> DrawTarotAsync(DateOnly date, CancellationToken ct = default);
    Task<EntertainmentDto> ResetTarotAsync(DateOnly date, CancellationToken ct = default);
    Task<RollDiceDto> RollDiceAsync(DateOnly date, CancellationToken ct = default);
}