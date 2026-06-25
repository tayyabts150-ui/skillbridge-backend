using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Application.Common;
using SkillBridge.Application.DTOs.InstitutionProgram;
using SkillBridge.Application.Interfaces;
using SkillBridge.Domain.Enums;

namespace SkillBridge.Api.Controllers;

[ApiController]
[Route("api/institution-programs")]
public class InstitutionProgramsController : ControllerBase
{
    private readonly IInstitutionProgramService _service;

    public InstitutionProgramsController(IInstitutionProgramService service) => _service = service;

    /// <summary>Get all programs (public). Filter by type: HighSchool | University</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<InstitutionProgramDto>>), 200)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] InstitutionType? type = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _service.GetAllAsync(page, pageSize, type, cancellationToken);
        return Ok(ApiResponse<PagedResult<InstitutionProgramDto>>.Ok(result, "Institution programs retrieved successfully."));
    }

    /// <summary>Get a program by ID (public).</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<InstitutionProgramDto>), 200)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _service.GetByIdAsync(id, cancellationToken);
        return Ok(ApiResponse<InstitutionProgramDto>.Ok(result, "Institution program retrieved successfully."));
    }

    /// <summary>Create a new program (SuperAdmin only).</summary>
    [HttpPost]
    [Authorize(Roles = "SuperAdmin")]
    [ProducesResponseType(typeof(ApiResponse<InstitutionProgramDto>), 201)]
    public async Task<IActionResult> Create([FromBody] CreateInstitutionProgramRequest request, CancellationToken cancellationToken)
    {
        var result = await _service.CreateAsync(request, cancellationToken);
        return StatusCode(201, ApiResponse<InstitutionProgramDto>.Ok(result, "Institution program created successfully."));
    }

    /// <summary>Update a program (SuperAdmin only).</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "SuperAdmin")]
    [ProducesResponseType(typeof(ApiResponse<InstitutionProgramDto>), 200)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateInstitutionProgramRequest request, CancellationToken cancellationToken)
    {
        var result = await _service.UpdateAsync(id, request, cancellationToken);
        return Ok(ApiResponse<InstitutionProgramDto>.Ok(result, "Institution program updated successfully."));
    }

    /// <summary>Soft-delete a program (SuperAdmin only).</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "SuperAdmin")]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _service.DeleteAsync(id, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null!, "Institution program deleted successfully."));
    }
}
