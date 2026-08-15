using Microsoft.EntityFrameworkCore;
using ReqPilotAI.Application.Features.Projects.DTOs;
using ReqPilotAI.Application.Features.Projects.Interfaces;
using ReqPilotAI.Domain.Entities;
using ReqPilotAI.Infrastructure.Data;

namespace ReqPilotAI.Infrastructure.Services.Projects;

public class ProjectService : IProjectService
{
    private readonly ApplicationDbContext _context;

    public ProjectService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ProjectResponseDto> CreateProjectAsync(
        CreateProjectRequestDto request,
        Guid userId)
    {
        var project = new Project
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            UserId = userId
        };

        await _context.Projects.AddAsync(project);
        await _context.SaveChangesAsync();

        return new ProjectResponseDto
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            UserId = project.UserId,
            CreatedAt = project.CreatedAt
        };
    }

    public async Task<List<ProjectResponseDto>> GetProjectsAsync(
        Guid userId)
    {
        return await _context.Projects
            .Where(x => x.UserId == userId)
            .Select(x => new ProjectResponseDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                UserId = x.UserId,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();
    }
}