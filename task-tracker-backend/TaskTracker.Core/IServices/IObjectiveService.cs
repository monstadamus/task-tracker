using TaskTracker.Core.Contracts.Objective;
using TaskTracker.Core.Contracts.Project;
using TaskTracker.Core.DTOs;
using TaskTracker.Core.Enums;
using TaskTracker.Core.Enums.Objective;

namespace TaskTracker.Core.IServices;

public interface IObjectiveService
{
    Task<ObjectiveDto> CreateAsync(CreateObjectiveRequest request, Guid projectId, Guid reporterId);
    Task<List<ObjectiveDto>> GetByProjectAsync(Guid projectId, ObjectiveStatus? status);
    Task<ObjectiveDto> UpdateAsync(Guid objectiveId, UpdateObjectiveRequest request);
    Task DeleteAsync(Guid objectiveId);
    Task<ObjectiveDto> GetByIdAsync(Guid objectiveId);
}