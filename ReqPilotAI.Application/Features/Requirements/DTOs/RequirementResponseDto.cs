using System;
using System.Collections.Generic;
using System.Text;

namespace ReqPilotAI.Application.Features.Requirements.DTOs;

public class RequirementResponseDto
{
    public Guid Id { get; set; }

    public Guid ProjectId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string UserStories { get; set; } = string.Empty;

    public string AcceptanceCriteria { get; set; } = string.Empty;

    public string FunctionalRequirements { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}