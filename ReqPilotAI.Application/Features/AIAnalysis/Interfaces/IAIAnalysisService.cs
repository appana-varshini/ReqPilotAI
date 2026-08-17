using ReqPilotAI.Application.Features.AIAnalysis.DTOs;

namespace ReqPilotAI.Application.Features.AIAnalysis.Interfaces;

public interface IAIAnalysisService
{
    Task<AIAnalysisResponseDto> AnalyzeRequirementAsync(
        Guid requirementId,
        Guid userId);
}