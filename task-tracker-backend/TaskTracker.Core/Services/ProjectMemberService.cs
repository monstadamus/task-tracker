using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using TaskTracker.Core.Contracts.ProjectMember;
using TaskTracker.Core.DTOs;
using TaskTracker.Core.Entities;
using TaskTracker.Core.Enums.Project;
using TaskTracker.Core.IServices;
using TaskTracker.Core.Repositories;

namespace TaskTracker.Core.Services;

public class ProjectMemberService : IProjectMemberService
{
    private readonly IProjectMemberRepository _projectMemberRepository;
    private readonly IUserRepository _userRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly INotificationService _notificationService;
    private readonly IAuthorizationService _authorizationService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<ProjectMemberService> _logger;

    public ProjectMemberService(
        IProjectMemberRepository projectMemberRepository,
        IUserRepository userRepository,
        IProjectRepository projectRepository,
        INotificationService notificationService,
        IAuthorizationService authorizationService,
        IHttpContextAccessor httpContextAccessor,
        ILogger<ProjectMemberService> logger)
    {
        _projectMemberRepository = projectMemberRepository;
        _userRepository = userRepository;
        _projectRepository = projectRepository;
        _notificationService = notificationService;
        _authorizationService = authorizationService;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    private Guid GetCurrentUserId()
    {
        if (_httpContextAccessor.HttpContext?.Items.TryGetValue("UserId", out var userIdObj) == true && 
            userIdObj is Guid userId)
        {
            return userId;
        }
        
        _logger.LogError("Failed to get current user ID from HTTP context");
        throw new UnauthorizedAccessException("User not authenticated");
    }

    public async Task<ProjectMemberDto> AddMemberToProjectAsync(Guid projectId, Guid userId, ProjectRole role)
    {
        var currentUserId = GetCurrentUserId();
        await _authorizationService.EnsureProjectAccess(projectId, currentUserId, ProjectRole.Admin);

        var project = await _projectRepository.GetByIdAsync(projectId);
        if (project == null)
            throw new KeyNotFoundException("Project not found");

        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            throw new KeyNotFoundException("User not found");

        var existingMember = await _projectMemberRepository.GetByUserIdAsync(projectId, userId);
        if (existingMember != null)
            throw new InvalidOperationException("User is already a member of this project");

        var projectMember = new ProjectMember
        {
            ProjectId = projectId,
            UserId = userId,
            Role = role,
            JoinedAt = DateTime.UtcNow
        };

        var createdMember = await _projectMemberRepository.AddAsync(projectMember);
        
        await _notificationService.CreateNotificationAsync(new Contracts.Notification.CreateNotificationRequest(
            userId,
            "Вас добавили в проект",
            $"Вас добавили в проект \"{project.Name}\" с ролью {GetRoleDisplayName(role)}",
            Enums.Notification.NotificationType.Info,
            "Project",
            projectId
        ));

        return MapToDto(createdMember);
    }

    public async Task<ProjectMemberDto> UpdateMemberRoleAsync(Guid projectId, Guid memberId, ProjectRole newRole)
    {
        var currentUserId = GetCurrentUserId();
        await _authorizationService.EnsureProjectAccess(projectId, currentUserId, ProjectRole.Owner);

        var member = await _projectMemberRepository.GetByIdAsync(memberId);
        if (member == null || member.ProjectId != projectId)
            throw new KeyNotFoundException("Project member not found");

        if (member.Role == ProjectRole.Owner && newRole != ProjectRole.Owner)
        {
            var owners = await _projectMemberRepository.GetByProjectIdAsync(projectId);
            var ownerCount = owners.Count(m => m.Role == ProjectRole.Owner);
            
            if (ownerCount <= 1)
                throw new InvalidOperationException("Cannot change role of the only owner of the project");
        }

        var oldRole = member.Role;
        member.Role = newRole;

        await _projectMemberRepository.UpdateAsync(member);

        await _notificationService.CreateNotificationAsync(new Contracts.Notification.CreateNotificationRequest(
            member.UserId,
            "Изменена роль в проекте",
            $"Ваша роль в проекте \"{member.Project.Name}\" изменена с {GetRoleDisplayName(oldRole)} на {GetRoleDisplayName(newRole)}",
            Enums.Notification.NotificationType.Info,
            "Project",
            projectId
        ));

        return MapToDto(member);
    }

    public async Task RemoveMemberFromProjectAsync(Guid projectId, Guid memberId)
    {
        var member = await _projectMemberRepository.GetByIdAsync(memberId);
        if (member == null || member.ProjectId != projectId)
            throw new KeyNotFoundException("Project member not found");

        var currentUserId = GetCurrentUserId();

        if (member.UserId != currentUserId)
        {
            await _authorizationService.EnsureProjectAccess(projectId, currentUserId, ProjectRole.Owner);
        }

        if (member.Role == ProjectRole.Owner)
        {
            var owners = await _projectMemberRepository.GetByProjectIdAsync(projectId);
            var ownerCount = owners.Count(m => m.Role == ProjectRole.Owner);
            
            if (ownerCount <= 1)
                throw new InvalidOperationException("Cannot remove the only owner of the project");
        }

        await _projectMemberRepository.DeleteAsync(member);

        await _notificationService.CreateNotificationAsync(new Contracts.Notification.CreateNotificationRequest(
            member.UserId,
            "Удаление из проекта",
            $"Вас удалили из проекта \"{member.Project.Name}\"",
            Enums.Notification.NotificationType.Warning,
            "Project",
            projectId
        ));
    }

    public async Task<List<ProjectMemberDto>> GetProjectMembersAsync(Guid projectId)
    {
        var userId = GetCurrentUserId();
        await _authorizationService.EnsureProjectAccess(projectId, userId, ProjectRole.Viewer);

        var members = await _projectMemberRepository.GetByProjectIdAsync(projectId);
        return members.Select(MapToDto).ToList();
    }

    public async Task<ProjectMemberDto?> GetProjectMemberAsync(Guid projectId, Guid userId)
    {
        var currentUserId = GetCurrentUserId();
        await _authorizationService.EnsureProjectAccess(projectId, currentUserId, ProjectRole.Viewer);

        var member = await _projectMemberRepository.GetByUserIdAsync(projectId, userId);
        return member != null ? MapToDto(member) : null;
    }

    public async Task<bool> IsUserInProjectAsync(Guid projectId, Guid userId)
    {
        return await _projectMemberRepository.IsUserInProjectAsync(projectId, userId);
    }

    public async Task<bool> HasPermissionAsync(Guid projectId, Guid userId, ProjectRole requiredRole)
    {
        var member = await _projectMemberRepository.GetByUserIdAsync(projectId, userId);
        if (member == null) return false;

        if (member.Role == ProjectRole.Owner) return true;

        return member.Role >= requiredRole;
    }

    public async Task InviteUserByEmailAsync(Guid projectId, InviteUserRequest request, Guid inviterId)
    {
        var currentUserId = GetCurrentUserId();
        await _authorizationService.EnsureProjectAccess(projectId, currentUserId, ProjectRole.Admin);

        var project = await _projectRepository.GetByIdAsync(projectId);
        if (project == null)
            throw new KeyNotFoundException("Project not found");

        var user = await _userRepository.GetByEmailAsync(request.UserEmail);
        if (user == null)
            throw new KeyNotFoundException("User with this email not found");

        if (!Enum.TryParse<ProjectRole>(request.Role, out var role))
            throw new ArgumentException("Invalid role specified");

        await AddMemberToProjectAsync(projectId, user.Id, role);

        var inviter = await _userRepository.GetByIdAsync(inviterId);
        await _notificationService.CreateNotificationAsync(new Contracts.Notification.CreateNotificationRequest(
            inviterId,
            "Приглашение отправлено",
            $"Вы пригласили {user.Name} ({user.Email}) в проект \"{project.Name}\"",
            Enums.Notification.NotificationType.Success,
            "Project",
            projectId
        ));
    }

    public async Task<bool> IsUserProjectOwnerAsync(Guid projectId, Guid userId)
    {
        var member = await _projectMemberRepository.GetByUserIdAsync(projectId, userId);
        return member is { Role: ProjectRole.Owner };
    }

    public async Task<bool> IsUserProjectAdminAsync(Guid projectId, Guid userId)
    {
        var member = await _projectMemberRepository.GetByUserIdAsync(projectId, userId);
        return member is { Role: ProjectRole.Admin or ProjectRole.Owner };
    }

    public async Task<int> GetProjectMemberCountAsync(Guid projectId)
    {
        var members = await _projectMemberRepository.GetByProjectIdAsync(projectId);
        return members.Count;
    }

    public async Task<List<ProjectMemberDto>> SearchProjectMembersAsync(Guid projectId, string searchTerm)
    {
        var userId = GetCurrentUserId();
        await _authorizationService.EnsureProjectAccess(projectId, userId, ProjectRole.Viewer);

        var members = await _projectMemberRepository.GetByProjectIdAsync(projectId);
        
        if (string.IsNullOrEmpty(searchTerm))
            return members.Select(MapToDto).ToList();

        var searchTermLower = searchTerm.ToLower();
        return members
            .Where(m => m.User.Name.Contains(searchTermLower, StringComparison.CurrentCultureIgnoreCase) || 
                       m.User.Email.Contains(searchTermLower, StringComparison.CurrentCultureIgnoreCase))
            .Select(MapToDto)
            .ToList();
    }

    private static ProjectMemberDto MapToDto(ProjectMember member)
    {
        return new ProjectMemberDto(
            member.Id,
            member.UserId,
            member.User.Name,
            member.User.Email,
            member.Role,
            member.JoinedAt
        );
    }

    private static string GetRoleDisplayName(ProjectRole role)
    {
        return role switch
        {
            ProjectRole.Viewer => "Наблюдатель",
            ProjectRole.Contributor => "Участник",
            ProjectRole.Admin => "Администратор",
            ProjectRole.Owner => "Владелец",
            _ => role.ToString()
        };
    }
}