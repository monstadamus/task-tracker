using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskTracker.Core.Contracts.Objective;
using TaskTracker.Core.Enums.Objective;
using TaskTracker.Core.Enums.Project;
using TaskTracker.Core.IServices;
using IAuthorizationService = TaskTracker.Core.IServices.IAuthorizationService;

namespace TaskTracker.Web.Controllers;

/*
 * TODO все ошибки в контроллерах по возможности вытянуть в exception filter
 * https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/filters?view=aspnetcore-9.0
 */

[ApiController]
[Route("api/projects/{projectId:guid}/objectives")]
[Authorize]
public class ObjectivesController : ControllerBase
{
    private readonly IObjectiveService _objectiveService;
    private readonly IAuthorizationService _authorizationService;
    private readonly ILogger<ObjectivesController> _logger;

    public ObjectivesController(
        IObjectiveService objectiveService,
        IAuthorizationService authorizationService,
        ILogger<ObjectivesController> logger)
    {
        _objectiveService = objectiveService;
        _authorizationService = authorizationService;
        _logger = logger;
    }

    private Guid GetUserId()
    {
        if (HttpContext.Items.TryGetValue("UserId", out var userIdObj) && userIdObj is Guid userId)
        {
            return userId;
        }
        throw new UnauthorizedAccessException("User not authenticated");
    }

    [HttpGet]
    public async Task<IActionResult> GetObjectives(Guid projectId, [FromQuery] ObjectiveStatus? status)
    {
        try
        {
            var userId = GetUserId();
            
            await _authorizationService.EnsureProjectAccess(projectId, userId, ProjectRole.Viewer);
            
            var objectives = await _objectiveService.GetByProjectAsync(projectId, status);
            return Ok(objectives);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning("Unauthorized access to project {ProjectId}: {Message}", projectId, ex.Message);
            return Forbid();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting objectives for project {ProjectId}", projectId);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreateObjective(Guid projectId, [FromBody] CreateObjectiveRequest request)
    {
        try
        {
            var userId = GetUserId();
            
            await _authorizationService.EnsureProjectAccess(projectId, userId, ProjectRole.Contributor);
            
            var objective = await _objectiveService.CreateAsync(request, projectId, userId);
            return Ok(objective);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning("Unauthorized create attempt in project {ProjectId}: {Message}", projectId, ex.Message);
            return Forbid();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating objective in project {ProjectId}", projectId);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{objectiveId:guid}")]
    public async Task<IActionResult> UpdateObjective(Guid objectiveId, [FromBody] UpdateObjectiveRequest request)
    {
        try
        {
            var objective = await _objectiveService.UpdateAsync(objectiveId, request);
            return Ok(objective);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating objective {ObjectiveId}", objectiveId);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{objectiveId:guid}")]
    public async Task<IActionResult> DeleteObjective(Guid objectiveId)
    {
        try
        {
            await _objectiveService.DeleteAsync(objectiveId);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting objective {ObjectiveId}", objectiveId);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{objectiveId:guid}")]
    public async Task<IActionResult> GetObjective(Guid objectiveId)
    {
        try
        {
            var objective = await _objectiveService.GetByIdAsync(objectiveId);
            return Ok(objective);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting objective {ObjectiveId}", objectiveId);
            return BadRequest(new { message = ex.Message });
        }
    }
}