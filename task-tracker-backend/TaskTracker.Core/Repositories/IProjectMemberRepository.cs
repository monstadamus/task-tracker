using TaskTracker.Core.Entities;

namespace TaskTracker.Core.Repositories;

public interface IProjectMemberRepository
{
    Task<ProjectMember?> GetByIdAsync(Guid memberId);
    Task<ProjectMember?> GetByUserIdAsync(Guid projectId, Guid userId);
    Task<List<ProjectMember>> GetByProjectIdAsync(Guid projectId);
    Task<ProjectMember> AddAsync(ProjectMember projectMember);
    Task UpdateAsync(ProjectMember projectMember);
    Task DeleteAsync(ProjectMember projectMember);
    Task<bool> IsUserInProjectAsync(Guid projectId, Guid userId);
}