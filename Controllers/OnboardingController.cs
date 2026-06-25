using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Application.Common;
using SkillBridge.Application.DTOs.Onboarding;
using SkillBridge.Application.Interfaces;
using SkillBridge.Domain.Enums;

namespace SkillBridge.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class OnboardingController : ControllerBase
{
    private readonly IOnboardingService _onboardingService;

    public OnboardingController(IOnboardingService onboardingService)
        => _onboardingService = onboardingService;

    /// <summary>Get the onboarding status of the currently authenticated user.</summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(ApiResponse<OnboardingStatusDto>), 200)]
    public async Task<IActionResult> GetMyStatus(CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var result = await _onboardingService.GetOnboardingStatusAsync(userId, cancellationToken);
        return Ok(ApiResponse<OnboardingStatusDto>.Ok(result, "Onboarding status retrieved successfully."));
    }

    /// <summary>Complete onboarding for a High School Student.</summary>
    [HttpPost("hs-student")]
    [ProducesResponseType(typeof(ApiResponse<HSStudentProfileDto>), 201)]
    public async Task<IActionResult> OnboardHSStudent(
        [FromBody] HSStudentOnboardingRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var result = await _onboardingService.OnboardHSStudentAsync(userId, request, cancellationToken);
        return StatusCode(201, ApiResponse<HSStudentProfileDto>.Ok(result, "HS Student onboarding completed successfully."));
    }

    /// <summary>Complete onboarding for a University Student.</summary>
    [HttpPost("university-student")]
    [ProducesResponseType(typeof(ApiResponse<UniversityStudentProfileDto>), 201)]
    public async Task<IActionResult> OnboardUniversityStudent(
        [FromBody] UniversityStudentOnboardingRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var result = await _onboardingService.OnboardUniversityStudentAsync(userId, request, cancellationToken);
        return StatusCode(201, ApiResponse<UniversityStudentProfileDto>.Ok(result, "University Student onboarding completed successfully."));
    }

    /// <summary>Get available grade levels.</summary>
    [HttpGet("grade-levels")]
    [ProducesResponseType(typeof(ApiResponse<List<object>>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    public IActionResult GetGradeLevels()
    {
        var result = Enum.GetValues<GradeLevel>()
            .Select(level => new
            {
                name = level.ToString(),
                value = (int)level
            })
            .Cast<object>()
            .ToList();

        return Ok(ApiResponse<List<object>>.Ok(result, "Fetched successfully."));
    }

    // ── Helpers ───────────────────────────────────────────────────────────

    private Guid GetUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException("User identity not found.");
        return Guid.Parse(sub);
    }
}
