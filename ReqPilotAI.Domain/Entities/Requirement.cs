using System;
using System.Collections.Generic;
using System.Text;

namespace ReqPilotAI.Domain.Entities;

public class Requirement
{
    public Guid Id { get; set; }

    public Guid ProjectId { get; set; }

    public Project? Project { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string UserStories { get; set; } = string.Empty;

    public string AcceptanceCriteria { get; set; } = string.Empty;

    public string FunctionalRequirements { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}