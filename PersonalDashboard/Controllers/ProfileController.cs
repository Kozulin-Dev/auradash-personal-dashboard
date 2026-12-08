using Microsoft.AspNetCore.Mvc;
using PersonalDashboard.Models.Dtos;
using PersonalDashboard.Services.Interfaces;

namespace PersonalDashboard.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProfileController : ControllerBase
{
    private readonly IProfileService _profileService;

    public ProfileController(IProfileService profileService)
    {
        _profileService = profileService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<UserProfileDto>> GetProfile(CancellationToken ct)
    {
        var profile = await _profileService.GetProfileAsync(ct);
        return Ok(profile);
    }

    [HttpPut]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UserProfileDto>> UpdateProfile(
        [FromBody] UpdateProfileDto dto,
        CancellationToken ct)
    {
        var updated = await _profileService.UpdateProfileAsync(dto, ct);
        return Ok(updated);
    }

    [HttpGet("categories")]
    [ProducesResponseType(typeof(List<InterestCategoryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<InterestCategoryDto>>> GetCategories(CancellationToken ct)
    {
        var profile = await _profileService.GetProfileAsync(ct);
        return Ok(profile.AvailableCategories);
    }
}