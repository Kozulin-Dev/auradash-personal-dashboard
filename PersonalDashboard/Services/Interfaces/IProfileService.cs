using PersonalDashboard.Models.Dtos;

namespace PersonalDashboard.Services.Interfaces;

public interface IProfileService
{
    Task<UserProfileDto> GetProfileAsync(CancellationToken ct = default);
    Task<UserProfileDto> UpdateProfileAsync(UpdateProfileDto dto, CancellationToken ct = default);
}