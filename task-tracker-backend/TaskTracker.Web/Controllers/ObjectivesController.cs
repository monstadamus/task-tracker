using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskTracker.Core.Contracts.Objective;
using TaskTracker.Core.Contracts.Project;
using TaskTracker.Core.Enums;
using TaskTracker.Core.Enums.Objective;
using TaskTracker.Core.IServices;

namespace TaskTracker.Web.Controllers;

[ApiController]
[Route("api/projects/{projectId:guid}/objectives")]
[Authorize]
public class ObjectivesController : ControllerBase
{
    private readonly IObjectiveService _objectiveService;

    public ObjectivesController(IObjectiveService objectiveService)
    {
        _objectiveService = objectiveService;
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
            var objectives = await _objectiveService.GetByProjectAsync(projectId, status);
            return Ok(objectives);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreateObjective(Guid projectId, [FromBody] CreateObjectiveRequest request)
    {
        try
        {
            var userId = GetUserId();
            var objective = await _objectiveService.CreateAsync(request, projectId, userId);
            return Ok(objective);
        }
        catch (Exception ex)
        {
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
            return BadRequest(new { message = ex.Message });
        }
    }
}