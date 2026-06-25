using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Application.Common;
using SkillBridge.Application.DTOs.Preferences;
using SkillBridge.Application.Interfaces;

namespace SkillBridge.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PreferencesController : ControllerBase
{
    private readonly IPreferencesService _service;

    public PreferencesController(IPreferencesService service)
    {
        _service = service;
    }

    /// <summary>Retrieve user preferences.</summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(ApiResponse<UserPreferencesResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    public async Task<IActionResult> GetMyPreferences(CancellationToken token)
    {
        var result = await _service.GetMyPreferencesAsync(GetUserId(), token);
        return Ok(ApiResponse<UserPreferencesResponse>.Ok(result, "Preferences retrieved."));
    }

    /// <summary>Update user preferences.</summary>
    [HttpPut("me")]
    [ProducesResponseType(typeof(ApiResponse<UserPreferencesResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    public async Task<IActionResult> UpdateMyPreferences(
        [FromBody] UpdateUserPreferencesRequest request,
        CancellationToken token)
    {
        var result = await _service.UpdateMyPreferencesAsync(GetUserId(), request, token);
        return Ok(ApiResponse<UserPreferencesResponse>.Ok(result, "Preferences updated."));
    }

    private Guid GetUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException("User identity not found.");

        return Guid.Parse(sub);
    }
}
