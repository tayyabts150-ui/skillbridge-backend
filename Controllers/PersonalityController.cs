using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Application.Common;
using SkillBridge.Application.DTOs.Personality;
using SkillBridge.Application.Interfaces;

namespace SkillBridge.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PersonalityController : ControllerBase
{
    private readonly IPersonalityService _service;

    public PersonalityController(IPersonalityService service)
    {
        _service = service;
    }

    /// <summary>Retrieve all active personality questionnaire questions.</summary>
    [HttpGet("questions")]
    [ProducesResponseType(typeof(ApiResponse<List<PersonalityQuestionDto>>), 200)]
    public async Task<IActionResult> GetQuestions(CancellationToken token)
    {
        var data = await _service.GetQuestionsAsync(token);
        return Ok(ApiResponse<List<PersonalityQuestionDto>>.Ok(data, "Questions fetched successfully."));
    }

    /// <summary>Submit a personality assessment.</summary>
    [HttpPost("submit")]
    [ProducesResponseType(typeof(ApiResponse<PersonalityResultDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    public async Task<IActionResult> SubmitAssessment(
        [FromBody] SubmitPersonalityRequestDto request,
        CancellationToken token)
    {
        Guid userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var result = await _service.SubmitAssessmentAsync(userId, request, token);
        return Ok(ApiResponse<PersonalityResultDto>.Ok(result, "Assessment submitted successfully."));
    }

    /// <summary>Retrieve the latest personality assessment result for the current user.</summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(ApiResponse<PersonalityResultDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    public async Task<IActionResult> GetMyLatestResult(CancellationToken token)
    {
        Guid userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var result = await _service.GetLatestResultAsync(userId, token);

        if (result == null)
        {
            return NotFound(ApiResponse<PersonalityResultDto>.Fail("Assessment not found.", 404));
        }

        return Ok(ApiResponse<PersonalityResultDto>.Ok(result, "Assessment fetched successfully."));
    }
}
