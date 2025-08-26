using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskTracker.Core.Contracts.Project;
using TaskTracker.Core.IServices;

namespace TaskTracker.Web.Controllers;

[ApiController]
[Route("api/Projects")]
[Authorize]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    private Guid GetUserId()
    {
        if (HttpContext.Items.TryGetValue("UserId", out var userIdObj) && userIdObj is Guid userId)
        {
            return userId;
        }
        
        throw new UnauthorizedAccessException("User not authenticated. UserId not found in context.");
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProjectRequest request)
    {
        var ownerId = GetUserId();
        var projectDto = await _projectService.CreateAsync(request, ownerId);
        return Ok(projectDto);
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] GetProjectsRequest request)
    {
        var ownerId = GetUserId();
        var response = await _projectService.GetAllAsync(request, ownerId);
        return Ok(response);
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        try
        {
            var ownerId = GetUserId();
            var project = await _projectService.GetByIdAsync(id, ownerId);
            return Ok(project);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        try
        {
            var ownerId = GetUserId();
            var stats = await _projectService.GetStatsAsync(ownerId);
            return Ok(stats);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var ownerId = GetUserId();
        await _projectService.DeleteAsync(id, ownerId);
        return NoContent();
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProjectRequest request)
    {
        var ownerId = GetUserId();
        await _projectService.UpdateAsync(id, request, ownerId);
        return NoContent(); 
    }
}


