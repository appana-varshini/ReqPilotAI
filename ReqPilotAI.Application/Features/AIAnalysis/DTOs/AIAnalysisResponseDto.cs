using System;
using System.Collections.Generic;
using System.Text;

namespace ReqPilotAI.Application.Features.AIAnalysis.DTOs;

public class AIAnalysisResponseDto
{
    public Guid RequirementId { get; set; }

    public string UserStories { get; set; } = string.Empty;

    public string AcceptanceCriteria { get; set; } = string.Empty;

    public string FunctionalRequirements { get; set; } = string.Empty;
}
