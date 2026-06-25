using System;
using System.IO;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Application.Common;
using SkillBridge.Application.DTOs.Academic;
using SkillBridge.Application.Interfaces;

namespace SkillBridge.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AcademicController : ControllerBase
{
    private readonly IAcademicService _service;

    public AcademicController(IAcademicService service)
    {
        _service = service;
    }

    /// <summary>Create a new academic record for the current user.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<AcademicRecordDto>), 201)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    public async Task<IActionResult> Create(CreateAcademicRecordRequest request, CancellationToken token)
    {
        var result = await _service.CreateAsync(GetUserId(), request, token);
        return StatusCode(201, ApiResponse<AcademicRecordDto>.Ok(result, "Academic record created."));
    }

    /// <summary>Retrieve all academic records for the current user.</summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(ApiResponse<AcademicListResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    public async Task<IActionResult> GetMyRecords(CancellationToken token)
    {
        var result = await _service.GetMyAcademicsAsync(GetUserId(), token);
        return Ok(ApiResponse<AcademicListResponse>.Ok(result, "Academic records retrieved."));
    }

    /// <summary>Update an existing academic record.</summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponse<AcademicRecordDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    public async Task<IActionResult> Update(Guid id, UpdateAcademicRecordRequest request, CancellationToken token)
    {
        var result = await _service.UpdateAsync(GetUserId(), id, request, token);
        return Ok(ApiResponse<AcademicRecordDto>.Ok(result, "Academic record updated."));
    }

    /// <summary>Delete an academic record.</summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(ApiResponse<string>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken token)
    {
        await _service.DeleteAsync(GetUserId(), id, token);
        return Ok(ApiResponse<string>.Ok("Deleted", "Academic record deleted."));
    }

    /// <summary>Set an academic record as the primary record.</summary>
    [HttpPut("{id}/make-current")]
    [ProducesResponseType(typeof(ApiResponse<string>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    public async Task<IActionResult> MakePrimary(Guid id, CancellationToken token)
    {
        await _service.MakePrimaryAsync(GetUserId(), id, token);
        return Ok(ApiResponse<string>.Ok("Updated", "Primary academic updated."));
    }

    /// <summary>Upload a document for an academic record.</summary>
    [HttpPost("{id}/documents")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ApiResponse<AcademicDocumentDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    public async Task<IActionResult> AddDocument(
        [FromRoute] Guid id,
        [FromForm] AddAcademicDocumentRequest request,
        CancellationToken token)
    {
        var file = request.File;
        var safeFileName = Guid.NewGuid().ToString() +
                           Path.GetExtension(file.FileName);

        var fileUrl = "uploaded/path/" + safeFileName;

        var result = await _service.AddDocumentAsync(
            GetUserId(),
            id,
            file.FileName,
            fileUrl,
            token);

        return Ok(ApiResponse<AcademicDocumentDto>.Ok(result, "Document added."));
    }

    private Guid GetUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException("User identity not found.");
        return Guid.Parse(sub);
    }
}
