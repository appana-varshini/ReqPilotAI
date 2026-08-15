using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReqPilotAI.Application.Features.Requirements.DTOs;
using ReqPilotAI.Application.Features.Requirements.Interfaces;
using System.Security.Claims;

namespace ReqPilotAI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RequirementsController : ControllerBase
{
    private readonly IRequirementService _requirementService;

    public RequirementsController(IRequirementService requirementService)
    {
        _requirementService = requirementService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateRequirement(
        [FromBody] CreateRequirementRequestDto request)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        var result = await _requirementService.CreateRequirementAsync(
            request,
            userId);

        return Ok(result);
    }

    [HttpGet("project/{projectId:guid}")]
    public async Task<IActionResult> GetRequirements(Guid projectId)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        var result = await _requirementService.GetRequirementsAsync(
            projectId,
            userId);

        return Ok(result);
    }
}