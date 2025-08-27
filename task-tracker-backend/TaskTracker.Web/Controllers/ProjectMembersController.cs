using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskTracker.Core.Contracts.ProjectMember;
using TaskTracker.Core.Enums.Project;
using TaskTracker.Core.IServices;
using IAuthorizationService = TaskTracker.Core.IServices.IAuthorizationService;

namespace TaskTracker.Web.Controllers;

[ApiController]
[Route("api/projects/{projectId:guid}/members")]
[Authorize]
public class ProjectMembersController : ControllerBase
{
    private readonly IProjectMemberService _projectMemberService;
    private readonly IAuthorizationService _authorizationService;
    private readonly ILogger<ProjectMembersController> _logger;

    public ProjectMembersController(
        IProjectMemberService projectMemberService,
        IAuthorizationService authorizationService,
        ILogger<ProjectMembersController> logger)
    {
        _projectMemberService = projectMemberService;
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
    public async Task<IActionResult> GetMembers(Guid projectId)
    {
        try
        {
            var userId = GetUserId();
            
            _logger.LogInformation("User {UserId} requested members of project {ProjectId}", userId, projectId);
            
            var members = await _projectMemberService.GetProjectMembersAsync(projectId);
            return Ok(members);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning("Unauthorized access attempt to project {ProjectId}: {Message}", projectId, ex.Message);
            return Forbid();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting members for project {ProjectId}", projectId);
            return StatusCode(500, new { message = "Internal server error" });
        }
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchMembers(Guid projectId, [FromQuery] string query)
    {
        try
        {
            var userId = GetUserId();
            
            _logger.LogInformation("User {UserId} searching members in project {ProjectId} with query: {Query}", 
                userId, projectId, query);
            
            var members = await _projectMemberService.SearchProjectMembersAsync(projectId, query);
            return Ok(members);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning("Unauthorized search attempt in project {ProjectId}: {Message}", projectId, ex.Message);
            return Forbid();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching members in project {ProjectId}", projectId);
            return StatusCode(500, new { message = "Internal server error" });
        }
    }

    [HttpPost("invite")]
    public async Task<IActionResult> InviteUser(Guid projectId, [FromBody] InviteUserRequest request)
    {
        try
        {
            var userId = GetUserId();
            
            _logger.LogInformation("User {UserId} inviting {Email} to project {ProjectId} with role {Role}", 
                userId, request.UserEmail, projectId, request.Role);
            
            await _projectMemberService.InviteUserByEmailAsync(projectId, request, userId);
            
            return Ok(new { message = "User invited successfully" });
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning("Unauthorized invite attempt to project {ProjectId}: {Message}", projectId, ex.Message);
            return Forbid();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Invite failed for project {ProjectId}: {Message}", projectId, ex.Message);
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning("Invalid invite request for project {ProjectId}: {Message}", projectId, ex.Message);
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Invite operation failed for project {ProjectId}: {Message}", projectId, ex.Message);
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inviting user to project {ProjectId}", projectId);
            return StatusCode(500, new { message = "Internal server error" });
        }
    }

    [HttpPost]
    public async Task<IActionResult> AddMember(Guid projectId, [FromBody] AddMemberRequest request)
    {
        try
        {
            var userId = GetUserId();
            
            _logger.LogInformation("User {UserId} adding member {MemberId} to project {ProjectId} with role {Role}", 
                userId, request.UserId, projectId, request.Role);
            
            if (!Enum.TryParse<ProjectRole>(request.Role, out var role))
            {
                return BadRequest(new { message = "Invalid role specified" });
            }

            var member = await _projectMemberService.AddMemberToProjectAsync(projectId, request.UserId, role);
            
            return CreatedAtAction(nameof(GetMember), new { projectId, memberId = member.Id }, member);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning("Unauthorized add member attempt to project {ProjectId}: {Message}", projectId, ex.Message);
            return Forbid();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Add member failed for project {ProjectId}: {Message}", projectId, ex.Message);
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Add member operation failed for project {ProjectId}: {Message}", projectId, ex.Message);
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding member to project {ProjectId}", projectId);
            return StatusCode(500, new { message = "Internal server error" });
        }
    }

    [HttpGet("{memberId:guid}")]
    public async Task<IActionResult> GetMember(Guid projectId, Guid memberId)
    {
        try
        {
            var userId = GetUserId();
            
            _logger.LogInformation("User {UserId} requesting member {MemberId} from project {ProjectId}", 
                userId, memberId, projectId);
            
            var members = await _projectMemberService.GetProjectMembersAsync(projectId);
            var member = members.FirstOrDefault(m => m.Id == memberId);
            
            if (member == null)
            {
                return NotFound(new { message = "Member not found" });
            }
            
            return Ok(member);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning("Unauthorized access to member {MemberId} in project {ProjectId}: {Message}", 
                memberId, projectId, ex.Message);
            return Forbid();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting member {MemberId} from project {ProjectId}", memberId, projectId);
            return StatusCode(500, new { message = "Internal server error" });
        }
    }

    [HttpPut("{memberId:guid}")]
    public async Task<IActionResult> UpdateMemberRole(Guid projectId, Guid memberId, [FromBody] UpdateMemberRoleRequest request)
    {
        try
        {
            var userId = GetUserId();
        
            _logger.LogInformation("User {UserId} updating role of member {MemberId} in project {ProjectId} to {Role}", 
                userId, memberId, projectId, request.Role);
        
            if (!Enum.TryParse<ProjectRole>(request.Role, out var role))
            {
                return BadRequest(new { message = "Invalid role specified" });
            }

            var updatedMember = await _projectMemberService.UpdateMemberRoleAsync(projectId, memberId, role);
        
            return Ok(updatedMember);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning("Unauthorized role update attempt for member {MemberId} in project {ProjectId}: {Message}", 
                memberId, projectId, ex.Message);
            return Forbid();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Role update failed for member {MemberId} in project {ProjectId}: {Message}", 
                memberId, projectId, ex.Message);
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Role update operation failed for member {MemberId} in project {ProjectId}: {Message}", 
                memberId, projectId, ex.Message);
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating role for member {MemberId} in project {ProjectId}", memberId, projectId);
            return StatusCode(500, new { message = "Internal server error" });
        }
    }

    [HttpDelete("{memberId:guid}")]
    public async Task<IActionResult> RemoveMember(Guid projectId, Guid memberId)
    {
        try
        {
            var userId = GetUserId();
            
            _logger.LogInformation("User {UserId} removing member {MemberId} from project {ProjectId}", 
                userId, memberId, projectId);
            
            await _projectMemberService.RemoveMemberFromProjectAsync(projectId, memberId);
            
            return NoContent();
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning("Unauthorized remove attempt for member {MemberId} from project {ProjectId}: {Message}", 
                memberId, projectId, ex.Message);
            return Forbid();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning("Remove member failed for project {ProjectId}: {Message}", projectId, ex.Message);
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Remove member operation failed for project {ProjectId}: {Message}", projectId, ex.Message);
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing member {MemberId} from project {ProjectId}", memberId, projectId);
            return StatusCode(500, new { message = "Internal server error" });
        }
    }

    [HttpDelete("me")]
    public async Task<IActionResult> LeaveProject(Guid projectId)
    {
        try
        {
            var userId = GetUserId();
            
            _logger.LogInformation("User {UserId} leaving project {ProjectId}", userId, projectId);
            
            var members = await _projectMemberService.GetProjectMembersAsync(projectId);
            var currentMember = members.FirstOrDefault(m => m.UserId == userId);
            
            if (currentMember == null)
            {
                return NotFound(new { message = "You are not a member of this project" });
            }
            
            await _projectMemberService.RemoveMemberFromProjectAsync(projectId, currentMember.Id);
            
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Leave project failed for user {UserId} in project {ProjectId}: {Message}", 
                GetUserId(), projectId, ex.Message);
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error leaving project {ProjectId} by user {UserId}", projectId, GetUserId());
            return StatusCode(500, new { message = "Internal server error" });
        }
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUserMemberInfo(Guid projectId)
    {
        try
        {
            var userId = GetUserId();
            
            _logger.LogInformation("User {UserId} requesting their member info for project {ProjectId}", 
                userId, projectId);
            
            var memberInfo = await _projectMemberService.GetProjectMemberAsync(projectId, userId);
            
            if (memberInfo == null)
            {
                return NotFound(new { message = "You are not a member of this project" });
            }
            
            return Ok(memberInfo);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning("Unauthorized access to project {ProjectId}: {Message}", projectId, ex.Message);
            return Forbid();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting current user member info for project {ProjectId}", projectId);
            return StatusCode(500, new { message = "Internal server error" });
        }
    }

    [HttpGet("check-role")]
    public async Task<IActionResult> CheckUserRole(Guid projectId, [FromQuery] Guid userId, [FromQuery] string role)
    {
        try
        {
            var currentUserId = GetUserId();
            
            _logger.LogInformation("User {CurrentUserId} checking role {Role} for user {UserId} in project {ProjectId}", 
                currentUserId, role, userId, projectId);
            
            if (!Enum.TryParse<ProjectRole>(role, out var projectRole))
            {
                return BadRequest(new { message = "Invalid role specified" });
            }

            var hasPermission = await _projectMemberService.HasPermissionAsync(projectId, userId, projectRole);
            
            return Ok(new { hasPermission });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking role for user {UserId} in project {ProjectId}", userId, projectId);
            return StatusCode(500, new { message = "Internal server error" });
        }
    }
}
