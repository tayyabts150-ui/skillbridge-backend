using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Application.Common;
using SkillBridge.Application.DTOs.Jobs;
using SkillBridge.Application.Exceptions;
using SkillBridge.Application.Interfaces;
using SkillBridge.Domain.Entities;

namespace SkillBridge.Api.Controllers;

[ApiController]
[Route("api/external-job-sources")]
[Authorize(Roles = "SuperAdmin")]
public class ExternalJobSourcesController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly IJobIngestionService _ingestionService;

    public ExternalJobSourcesController(IUnitOfWork uow, IJobIngestionService ingestionService)
    {
        _uow = uow;
        _ingestionService = ingestionService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<JobSourceRegistryDto>>), 200)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var sources = await _uow.JobSourceRegistries.FindAsync(x => true, cancellationToken);
        var result = sources
            .OrderBy(x => x.Priority)
            .ThenBy(x => x.CompanyName)
            .Select(ToDto)
            .ToList();

        return Ok(ApiResponse<List<JobSourceRegistryDto>>.Ok(result, "External job sources retrieved successfully."));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<JobSourceRegistryDto>), 201)]
    public async Task<IActionResult> Create([FromBody] UpsertJobSourceRegistryRequest request, CancellationToken cancellationToken)
    {
        Validate(request);

        var exists = await _uow.JobSourceRegistries.ExistsAsync(
            x => x.SourceSystem == request.SourceSystem &&
                 x.SourceIdentifier == request.SourceIdentifier.Trim(),
            cancellationToken);

        if (exists)
        {
            throw new AppException("External job source already exists.", 409);
        }

        var source = new JobSourceRegistry
        {
            SourceSystem = request.SourceSystem,
            CompanyName = request.CompanyName.Trim(),
            SourceIdentifier = request.SourceIdentifier.Trim(),
            IsEnabled = request.IsEnabled,
            Priority = request.Priority,
            RegionHint = request.RegionHint,
            Notes = request.Notes
        };

        await _uow.JobSourceRegistries.AddAsync(source, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        return StatusCode(201, ApiResponse<JobSourceRegistryDto>.Ok(ToDto(source), "External job source created successfully."));
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<JobSourceRegistryDto>), 200)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpsertJobSourceRegistryRequest request, CancellationToken cancellationToken)
    {
        Validate(request);

        var source = await _uow.JobSourceRegistries.FindOneAsync(x => x.Id == id, cancellationToken)
            ?? throw new AppException("External job source not found.", 404);

        source.SourceSystem = request.SourceSystem;
        source.CompanyName = request.CompanyName.Trim();
        source.SourceIdentifier = request.SourceIdentifier.Trim();
        source.IsEnabled = request.IsEnabled;
        source.Priority = request.Priority;
        source.RegionHint = request.RegionHint;
        source.Notes = request.Notes;
        source.UpdatedAt = DateTime.UtcNow;

        _uow.JobSourceRegistries.Update(source);
        await _uow.SaveChangesAsync(cancellationToken);

        return Ok(ApiResponse<JobSourceRegistryDto>.Ok(ToDto(source), "External job source updated successfully."));
    }

    [HttpPost("ingestion/run")]
    [ProducesResponseType(typeof(ApiResponse<JobIngestionRunResponse>), 200)]
    public async Task<IActionResult> RunIngestion(CancellationToken cancellationToken)
    {
        var runId = await _ingestionService.RunAsync(cancellationToken);
        return Ok(ApiResponse<JobIngestionRunResponse>.Ok(new JobIngestionRunResponse(runId), "External job ingestion run completed."));
    }

    [HttpGet("ingestion/runs/{runId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<JobIngestionRunDetailDto>), 200)]
    public async Task<IActionResult> GetIngestionRun(Guid runId, CancellationToken cancellationToken)
    {
        var run = await _uow.JobIngestionRuns.FindOneAsync(x => x.Id == runId, cancellationToken)
            ?? throw new AppException("Ingestion run not found.", 404);
        var items = await _uow.JobIngestionRunItems.FindAsync(x => x.JobIngestionRunId == runId, cancellationToken);

        var result = new JobIngestionRunDetailDto(
            run.Id,
            run.Status,
            run.StartedAt,
            run.CompletedAt,
            run.RegistryEntryCount,
            run.InsertedCount,
            run.UpdatedCount,
            run.SkippedCount,
            run.DeactivatedCount,
            run.FailedCount,
            run.FailureSummary,
            items
                .OrderBy(x => x.StartedAt)
                .Select(x => new JobIngestionRunItemDto(
                    x.Id,
                    x.SourceSystem,
                    x.CompanyName,
                    x.SourceIdentifier,
                    x.Status,
                    x.FetchedCount,
                    x.InsertedCount,
                    x.UpdatedCount,
                    x.SkippedCount,
                    x.DeactivatedCount,
                    x.FailureMessage))
                .ToList());

        return Ok(ApiResponse<JobIngestionRunDetailDto>.Ok(result, "External job ingestion run retrieved successfully."));
    }

    private static void Validate(UpsertJobSourceRegistryRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.CompanyName))
        {
            throw new AppException("CompanyName is required.", 400);
        }

        if (string.IsNullOrWhiteSpace(request.SourceIdentifier))
        {
            throw new AppException("SourceIdentifier is required.", 400);
        }
    }

    private static JobSourceRegistryDto ToDto(JobSourceRegistry source)
    {
        return new JobSourceRegistryDto(
            source.Id,
            source.SourceSystem,
            source.CompanyName,
            source.SourceIdentifier,
            source.IsEnabled,
            source.Priority,
            source.RegionHint,
            source.Notes,
            source.LastSuccessfulFetchAt,
            source.LastFailureAt,
            source.ConsecutiveFailureCount,
            source.PauseUntilUtc);
    }
}
