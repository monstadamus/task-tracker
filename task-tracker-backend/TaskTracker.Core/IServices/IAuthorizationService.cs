using TaskTracker.Core.Enums.Project;

namespace TaskTracker.Core.IServices;

public interface IAuthorizationService
{
    Task<bool> CheckProjectAccess(Guid projectId, Guid userId, ProjectRole requiredRole);
    Task EnsureProjectAccess(Guid projectId, Guid userId, ProjectRole requiredRole);
}