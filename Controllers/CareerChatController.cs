using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillBridge.Application.DTOs.CareerChat;
using SkillBridge.Application.Interfaces;

namespace SkillBridge.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CareerChatController : ControllerBase
{
    private readonly ICareerChatService _service;

    public CareerChatController(ICareerChatService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Chat([FromBody] CareerChatRequestDto request, CancellationToken token)
    {
        var result = await _service.ReplyAsync(request, token);
        return Ok(result);
    }
}