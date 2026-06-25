using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Application.Common;
using SkillBridge.Application.DTOs.Jobs;
using SkillBridge.Application.Interfaces;

namespace SkillBridge.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class JobRecommendationsController : ControllerBase
{
    private readonly IJobRecommendationService _service;
    private readonly IUnitOfWork _uow;

    public JobRecommendationsController(IJobRecommendationService service, IUnitOfWork uow)
    {
        _service = service;
        _uow = uow;
    }

    [HttpGet("me")]
    [ProducesResponseType(typeof(ApiResponse<JobRecommendationResponseDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    public async Task<IActionResult> GetMyRecommendations([FromQuery] int top = 5, CancellationToken token = default)
    {
        var result = await _service.GetTopRecommendationsAsync(GetUserId(), top, token);
        return Ok(ApiResponse<JobRecommendationResponseDto>.Ok(result, "Recommendations fetched successfully."));
    }

    [HttpPost("{jobId:guid}/report-expired")]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    public async Task<IActionResult> ReportExpired(Guid jobId, CancellationToken token = default)
    {
        var userId = GetUserId();
        var job = await _uow.Jobs.FindOneAsync(x => x.Id == jobId && x.IsActive, token);
        if (job is null)
        {
            return NotFound(ApiResponse<object>.Fail("Job not found.", 404));
        }

        var alreadyReported = await _uow.JobUserFeedback.ExistsAsync(
            x => x.JobId == jobId && x.UserId == userId && x.FeedbackType == "Expired",
            token);

        if (!alreadyReported)
        {
            await _uow.JobUserFeedback.AddAsync(new Domain.Entities.JobUserFeedback
            {
                JobId = jobId,
                UserId = userId,
                FeedbackType = "Expired"
            }, token);

            job.UserReportsExpired += 1;
            if (job.UserReportsExpired >= 2)
            {
                job.IsActive = false;
                job.VerificationStatus = Domain.Enums.JobVerificationStatus.Expired;
            }

            _uow.Jobs.Update(job);
            await _uow.SaveChangesAsync(token);
        }

        return Ok(ApiResponse<object>.Ok(null!, "Job report received."));
    }

    private Guid GetUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException("User identity not found.");

        return Guid.Parse(sub);
    }
}
