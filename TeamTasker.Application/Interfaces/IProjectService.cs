using TeamTasker.Application.DTOs.Projects;

namespace TeamTasker.Application.Interfaces;

public interface IProjectService
{
    Task<ProjectResponse> CreateAsync(CreateProjectRequest request, CancellationToken cancellationToken = default);
}