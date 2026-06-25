using System.Collections.Generic;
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
public class SkillsController : ControllerBase
{
    private readonly IMasterDataService _service;

    public SkillsController(IMasterDataService service)
    {
        _service = service;
    }

    /// <summary>Retrieve all available skills.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<PreferenceOptionDto>>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    public async Task<IActionResult> Get(CancellationToken token)
    {
        var result = await _service.GetSkillsAsync(token);
        return Ok(ApiResponse<List<PreferenceOptionDto>>.Ok(result, "Fetched successfully."));
    }
}
