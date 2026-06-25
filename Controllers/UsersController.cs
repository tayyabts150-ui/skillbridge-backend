using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Application.Common;
using SkillBridge.Application.DTOs.Auth;
using SkillBridge.Application.DTOs.User;
using SkillBridge.Application.Interfaces;

namespace SkillBridge.Api.Controllers;

[Authorize(Roles = "SuperAdmin")]
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserManagementService _service;

    public UsersController(IUserManagementService service) => _service = service;

    /// <summary>Get all users with pagination (SuperAdmin only).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<UserDetailDto>>), 200)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await _service.GetAllUsersAsync(page, pageSize, cancellationToken);
        return Ok(ApiResponse<PagedResult<UserDetailDto>>.Ok(result, "Users retrieved successfully."));
    }

    /// <summary>Get a user by ID (SuperAdmin only).</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<UserDetailDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _service.GetUserByIdAsync(id, cancellationToken);
        return Ok(ApiResponse<UserDetailDto>.Ok(result, "User retrieved successfully."));
    }

    /// <summary>Create a Company or University managed user (SuperAdmin only).</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<UserDto>), 201)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    public async Task<IActionResult> CreateManagedUser([FromBody] CreateManagedUserRequest request, CancellationToken cancellationToken)
    {
        var result = await _service.CreateManagedUserAsync(request, cancellationToken);
        return StatusCode(201, ApiResponse<UserDto>.Ok(result, "Managed user created successfully."));
    }

    /// <summary>Activate or deactivate a user (SuperAdmin only).</summary>
    [HttpPut("{id:guid}/status")]
    [ProducesResponseType(typeof(ApiResponse<UserDetailDto>), 200)]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateUserStatusRequest request, CancellationToken cancellationToken)
    {
        var result = await _service.UpdateUserStatusAsync(id, request, cancellationToken);
        string msg = request.IsActive ? "User activated successfully." : "User deactivated successfully.";
        return Ok(ApiResponse<UserDetailDto>.Ok(result, msg));
    }

    /// <summary>Soft-delete a user (SuperAdmin only).</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _service.DeleteUserAsync(id, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null!, "User deleted successfully."));
    }
}
