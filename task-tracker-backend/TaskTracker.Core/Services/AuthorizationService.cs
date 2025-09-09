using TaskTracker.Core.Enums.Project;
using TaskTracker.Core.IServices;
using TaskTracker.Core.Repositories;

namespace TaskTracker.Core.Services;

public class AuthorizationService : IAuthorizationService
{
    private readonly IProjectMemberRepository _projectMemberRepository;

    public AuthorizationService(IProjectMemberRepository projectMemberRepository)
    {
        _projectMemberRepository = projectMemberRepository;
    }

    //TODO Один из методов избыточен, они выполняют одинаковую функцию
    public async Task<bool> CheckProjectAccess(Guid projectId, Guid userId, ProjectRole requiredRole)
    {
        var member = await _projectMemberRepository.GetByUserIdAsync(projectId, userId);
        
        if (member == null) return false;
        
        if (member.Role == ProjectRole.Owner) return true;
        
        return member.Role >= requiredRole;
    }

    public async Task EnsureProjectAccess(Guid projectId, Guid userId, ProjectRole requiredRole)
    {
        var hasAccess = await CheckProjectAccess(projectId, userId, requiredRole);
        if (!hasAccess)
        {
            throw new UnauthorizedAccessException("User does not have required permissions for this project.");
        }
    }
}