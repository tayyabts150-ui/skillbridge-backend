using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Application.Common;
using SkillBridge.Application.DTOs.Profile;
using SkillBridge.Application.Interfaces;

namespace SkillBridge.Api.Controllers;

[ApiController]
[Route("api/profile")]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly IUserProfileService _service;

    public ProfileController(IUserProfileService service) => _service = service;

    [HttpPost("personal")]
    [ProducesResponseType(typeof(ApiResponse<PersonalProfileDto>), 201)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 409)]
    public async Task<IActionResult> CreatePersonalProfile([FromBody] CreatePersonalProfileRequest request, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var result = await _service.CreateAsync(request, userId, cancellationToken);
        return StatusCode(201, ApiResponse<PersonalProfileDto>.Ok(result, "Personal profile created successfully."));
    }

    [HttpGet("personal")]
    [ProducesResponseType(typeof(ApiResponse<PersonalProfileDto?>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    public async Task<IActionResult> GetPersonalProfile(CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var result = await _service.GetMyAsync(userId, cancellationToken);
        return Ok(ApiResponse<PersonalProfileDto?>.Ok(result, "Personal profile retrieved successfully."));
    }

    [HttpPut("personal")]
    [ProducesResponseType(typeof(ApiResponse<PersonalProfileDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    public async Task<IActionResult> UpdatePersonalProfile([FromBody] UpdatePersonalProfileRequest request, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var result = await _service.UpdateAsync(request, userId, cancellationToken);
        return Ok(ApiResponse<PersonalProfileDto>.Ok(result, "Personal profile updated successfully."));
    }

    [HttpGet("me")]
    [ProducesResponseType(typeof(ApiResponse<MyProfileDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    public async Task<IActionResult> GetMyProfile(CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var result = await _service.GetMyProfileAsync(userId, cancellationToken);
        return Ok(ApiResponse<MyProfileDto>.Ok(result, "Profile retrieved successfully."));
    }

    [HttpPut("me")]
    [ProducesResponseType(typeof(ApiResponse<MyProfileDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateMyProfileRequest request, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var result = await _service.UpdateMyProfileAsync(userId, request, cancellationToken);
        return Ok(ApiResponse<MyProfileDto>.Ok(result, "Profile updated successfully."));
    }

    private Guid GetUserId()
    {
        return Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    }
}
