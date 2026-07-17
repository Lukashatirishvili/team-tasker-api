using TeamTasker.Application.Interfaces;
using TeamTasker.Domain.Entities;
using TeamTasker.Infrastructure.Data;

namespace TeamTasker.Infrastructure.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly AppDbContext _context;

    public ProjectRepository(AppDbContext context)
    {
        _context = context;
    }
    
    public async Task AddAsync(Project project, CancellationToken cancellationToken = default)
    {
        await _context.Projects.AddAsync(project, cancellationToken);
    }
}