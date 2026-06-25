using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Application.Common;
using SkillBridge.Application.DTOs.Institution;
using SkillBridge.Application.Interfaces;
using SkillBridge.Domain.Enums;

namespace SkillBridge.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InstitutionsController : ControllerBase
{
    private readonly IInstitutionService _service;

    public InstitutionsController(IInstitutionService service) => _service = service;

    /// <summary>Get all institutions (public). Optionally filter by type: HighSchool | University | Both</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<InstitutionDto>>), 200)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] InstitutionType? type = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _service.GetAllAsync(page, pageSize, type, cancellationToken);
        return Ok(ApiResponse<PagedResult<InstitutionDto>>.Ok(result, "Institutions retrieved successfully."));
    }

    /// <summary>Get institution by ID (public).</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<InstitutionDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _service.GetByIdAsync(id, cancellationToken);
        return Ok(ApiResponse<InstitutionDto>.Ok(result, "Institution retrieved successfully."));
    }

    /// <summary>Create a new institution (SuperAdmin only).</summary>
    [HttpPost]
    [Authorize(Roles = "SuperAdmin")]
    [ProducesResponseType(typeof(ApiResponse<InstitutionDto>), 201)]
    public async Task<IActionResult> Create([FromBody] CreateInstitutionRequest request, CancellationToken cancellationToken)
    {
        var result = await _service.CreateAsync(request, cancellationToken);
        return StatusCode(201, ApiResponse<InstitutionDto>.Ok(result, "Institution created successfully."));
    }

    /// <summary>Update an institution (SuperAdmin only).</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "SuperAdmin")]
    [ProducesResponseType(typeof(ApiResponse<InstitutionDto>), 200)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateInstitutionRequest request, CancellationToken cancellationToken)
    {
        var result = await _service.UpdateAsync(id, request, cancellationToken);
        return Ok(ApiResponse<InstitutionDto>.Ok(result, "Institution updated successfully."));
    }

    /// <summary>Soft-delete an institution (SuperAdmin only).</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "SuperAdmin")]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _service.DeleteAsync(id, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null!, "Institution deleted successfully."));
    }
}
