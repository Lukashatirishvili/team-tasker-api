using TeamTasker.Domain.Entities;

namespace TeamTasker.Application.Interfaces;

public interface IProjectRepository
{
    Task AddAsync(Project project, CancellationToken cancellationToken = default);
}