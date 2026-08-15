using ReqPilotAI.Application.Features.Projects.DTOs;

namespace ReqPilotAI.Application.Features.Projects.Interfaces;

public interface IProjectService
{
    Task<ProjectResponseDto> CreateProjectAsync(
        CreateProjectRequestDto request,
        Guid userId);

    Task<List<ProjectResponseDto>> GetProjectsAsync(
        Guid userId);
}