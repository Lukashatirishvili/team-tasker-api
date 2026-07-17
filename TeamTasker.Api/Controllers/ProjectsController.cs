using Microsoft.AspNetCore.Mvc;
using TeamTasker.Application.DTOs.Projects;
using TeamTasker.Application.Interfaces;

namespace TeamTasker.Api.Controllers;

[ApiController]
[Route("api/projects")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    [HttpPost]
    public async Task<ActionResult<ProjectResponse>> Create
        ([FromBody] CreateProjectRequest request, CancellationToken cancellationToken)
    {
        ProjectResponse project = await _projectService.CreateAsync(request, cancellationToken);

        return Created($"/api/projects/{project.Id}", project);
    }

    [HttpGet]
    public ActionResult<int> GetTemp()
    {
        int x = 5;
        
        return Ok(x);
    }
}