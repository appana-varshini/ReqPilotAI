using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReqPilotAI.Application.Features.AIAnalysis.DTOs;
using ReqPilotAI.Application.Features.AIAnalysis.Interfaces;
using System.Security.Claims;

namespace ReqPilotAI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AIAnalysisController : ControllerBase
{
    private readonly IAIAnalysisService _aiAnalysisService;

    public AIAnalysisController(IAIAnalysisService aiAnalysisService)
    {
        _aiAnalysisService = aiAnalysisService;
    }

    [HttpPost("{requirementId}")]
    public async Task<ActionResult<AIAnalysisResponseDto>> AnalyzeRequirement(
        Guid requirementId)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        var result = await _aiAnalysisService.AnalyzeRequirementAsync(
            requirementId,
            userId);

        return Ok(result);
    }
}