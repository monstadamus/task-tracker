using TaskTracker.Core.Contracts.Project;
using TaskTracker.Core.DTOs;
using TaskTracker.Core.Entities;
using Task = System.Threading.Tasks.Task;

namespace TaskTracker.Core.IServices;

public interface IProjectService
{
    Task<ProjectDto> CreateAsync(CreateProjectRequest request, Guid ownerId);
    Task<GetProjectsResponse> GetAllAsync(GetProjectsRequest request, Guid ownerId);
    Task DeleteAsync(Guid id, Guid ownerId);
    Task UpdateAsync(Guid id, UpdateProjectRequest request, Guid ownerId);
    Task<ProjectStatsResponse> GetStatsAsync(Guid ownerId);
    Task<ProjectDto> GetByIdAsync(Guid id, Guid ownerId);

}