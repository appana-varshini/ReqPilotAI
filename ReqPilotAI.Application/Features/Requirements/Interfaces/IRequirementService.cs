using System;
using System.Collections.Generic;
using System.Text;

using ReqPilotAI.Application.Features.Requirements.DTOs;

namespace ReqPilotAI.Application.Features.Requirements.Interfaces;

public interface IRequirementService
{
    Task<RequirementResponseDto> CreateRequirementAsync(
        CreateRequirementRequestDto request,
        Guid userId);

    Task<List<RequirementResponseDto>> GetRequirementsAsync(
        Guid projectId,
        Guid userId);
}
