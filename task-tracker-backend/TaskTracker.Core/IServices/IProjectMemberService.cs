using TaskTracker.Core.Contracts.ProjectMember;
using TaskTracker.Core.DTOs;
using TaskTracker.Core.Enums.Project;

namespace TaskTracker.Core.IServices;

public interface IProjectMemberService
{
    Task<ProjectMemberDto> AddMemberToProjectAsync(Guid projectId, Guid userId, ProjectRole role);
    Task<ProjectMemberDto> UpdateMemberRoleAsync(Guid projectId, Guid memberId, ProjectRole newRole);
    Task RemoveMemberFromProjectAsync(Guid projectId, Guid memberId);
    Task<List<ProjectMemberDto>> GetProjectMembersAsync(Guid projectId);
    Task<ProjectMemberDto?> GetProjectMemberAsync(Guid projectId, Guid userId);
    Task<bool> IsUserInProjectAsync(Guid projectId, Guid userId);
    Task<bool> HasPermissionAsync(Guid projectId, Guid userId, ProjectRole requiredRole);
    Task InviteUserByEmailAsync(Guid projectId, InviteUserRequest request, Guid inviterId);
    Task<List<ProjectMemberDto>> SearchProjectMembersAsync(Guid projectId, string searchTerm);
}