using Microsoft.EntityFrameworkCore;
using ReqPilotAI.Application.Features.Requirements.DTOs;
using ReqPilotAI.Application.Features.Requirements.Interfaces;
using ReqPilotAI.Domain.Entities;
using ReqPilotAI.Infrastructure.Data;

namespace ReqPilotAI.Infrastructure.Services.Requirements;

public class RequirementService : IRequirementService
{
    private readonly ApplicationDbContext _context;

    public RequirementService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<RequirementResponseDto> CreateRequirementAsync(
        CreateRequirementRequestDto request,
        Guid userId)
    {
        var project = await _context.Projects
            .FirstOrDefaultAsync(x =>
                x.Id == request.ProjectId &&
                x.UserId == userId);

        if (project == null)
        {
            throw new Exception("Project not found or access denied");
        }

        var requirement = new Requirement
        {
            Id = Guid.NewGuid(),
            ProjectId = request.ProjectId,
            Title = request.Title,
            Description = request.Description
        };

        await _context.Requirements.AddAsync(requirement);
        await _context.SaveChangesAsync();

        return new RequirementResponseDto
        {
            Id = requirement.Id,
            ProjectId = requirement.ProjectId,
            Title = requirement.Title,
            Description = requirement.Description,
            UserStories = requirement.UserStories,
            AcceptanceCriteria = requirement.AcceptanceCriteria,
            FunctionalRequirements = requirement.FunctionalRequirements,
            CreatedAt = requirement.CreatedAt
        };
    }

    public async Task<List<RequirementResponseDto>> GetRequirementsAsync(
        Guid projectId,
        Guid userId)
    {
        var projectExists = await _context.Projects
            .AnyAsync(x =>
                x.Id == projectId &&
                x.UserId == userId);

        if (!projectExists)
        {
            throw new Exception("Project not found or access denied");
        }

        return await _context.Requirements
            .Where(x => x.ProjectId == projectId)
            .Select(x => new RequirementResponseDto
            {
                Id = x.Id,
                ProjectId = x.ProjectId,
                Title = x.Title,
                Description = x.Description,
                UserStories = x.UserStories,
                AcceptanceCriteria = x.AcceptanceCriteria,
                FunctionalRequirements = x.FunctionalRequirements,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();
    }
}