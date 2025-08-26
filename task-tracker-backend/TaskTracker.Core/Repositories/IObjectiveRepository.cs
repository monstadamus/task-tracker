using TaskTracker.Core.Entities;
using TaskTracker.Core.Enums;
using TaskTracker.Core.Enums.Objective;

namespace TaskTracker.Core.Repositories;

public interface IObjectiveRepository
{
    Task<Objective?> GetByIdAsync(Guid id);
    Task<List<Objective>> GetByProjectAsync(Guid projectId, ObjectiveStatus? status);
    Task<Objective> AddAsync(Objective objective);
    Task UpdateAsync(Objective objective);
    Task DeleteAsync(Objective objective);
    Task<int> GetCountByProjectAsync(Guid projectId);
}