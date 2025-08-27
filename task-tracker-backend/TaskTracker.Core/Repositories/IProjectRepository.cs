using TaskTracker.Core.Entities;
using TaskTracker.Core.Enums.Project;

namespace TaskTracker.Core.Repositories;

public interface IProjectRepository
{
    Task<Project?> GetByIdAsync(Guid id);
    Task<List<Project>> GetByUserIdAsync(Guid userId);
    Task<List<Project>> GetAllAsync(string? search, ProjectStatus? status);
    Task<Project> AddAsync(Project project);
    Task UpdateAsync(Project project);
    Task DeleteAsync(Project project);
    Task<int> GetObjectivesCountAsync(Guid projectId);
}