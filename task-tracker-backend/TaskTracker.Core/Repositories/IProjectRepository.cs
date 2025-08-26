using TaskTracker.Core.Entities;
using TaskTracker.Core.Enums;
using TaskTracker.Core.Enums.Project;
using Task = System.Threading.Tasks.Task;

namespace TaskTracker.Core.Repositories;

public interface IProjectRepository
{
    Task<Project?> GetByIdAsync(Guid id, Guid ownerId);
    Task<List<Project>> GetAllAsync(Guid userId, string? search, ProjectStatus? status);
    Task<Project> AddAsync(Project project);
    Task UpdateAsync(Project project);
    Task DeleteAsync(Project project);
    Task<int> GetObjectivesCountAsync(Guid projectId);
    
}