using TaskTracker.Core.Contracts.Project;
using TaskTracker.Core.DTOs;
using TaskTracker.Core.Entities;
using TaskTracker.Core.Enums;
using TaskTracker.Core.Enums.Project;
using TaskTracker.Core.IServices;
using TaskTracker.Core.Repositories;
using Task = System.Threading.Tasks.Task;

namespace TaskTracker.Core.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;
    private readonly IObjectiveRepository _objectiveRepository;
    private readonly INotificationService _notificationService;

    public ProjectService(IProjectRepository projectRepository,  IObjectiveRepository objectiveRepository, INotificationService notificationService)
    {
        _projectRepository = projectRepository;
        _objectiveRepository = objectiveRepository;
        _notificationService = notificationService;
    }

    public async Task<ProjectDto> CreateAsync(CreateProjectRequest request, Guid ownerId)
    {
        var project = new Project(request.Name, request.Description, ownerId);
        var createdProject = await _projectRepository.AddAsync(project);

        await _notificationService.NotifyProjectCreatedAsync(createdProject.Id, ownerId, createdProject.Name);
        
        return await MapToDto(createdProject);
        
        
    }
    
    public async Task<ProjectDto> GetByIdAsync(Guid id, Guid ownerId)
    {
        var project = await _projectRepository.GetByIdAsync(id, ownerId);
        if (project is null)
        {
            throw new KeyNotFoundException("Project not found");
        }
        return await MapToDto(project);
    }

    public async Task<GetProjectsResponse> GetAllAsync(GetProjectsRequest request, Guid ownerId)
    {
        var projects = await _projectRepository.GetAllAsync(ownerId, request.Search, request.Status);
    
        var sortedProjects = SortProjects(projects, request.SortBy, request.SortDescending);
    
        var projectDtos = new List<ProjectDto>();
        foreach (var project in sortedProjects)
        {
            projectDtos.Add(await MapToDto(project));
        }
        
        return new GetProjectsResponse(projectDtos);
    }

    public async Task DeleteAsync(Guid id, Guid ownerId)
    {
        var project = await _projectRepository.GetByIdAsync(id, ownerId);
        if (project is null)
        {
            throw new KeyNotFoundException("Project not found");
        }
        
        var projectName = project.Name;
        var projectId = project.Id;
    
        await _projectRepository.DeleteAsync(project);
        
        await _notificationService.NotifyProjectDeletedAsync(projectId, ownerId, projectName);
    }

    public async Task UpdateAsync(Guid id, UpdateProjectRequest request, Guid ownerId)
    {
        var project = await _projectRepository.GetByIdAsync(id, ownerId);
        if (project is null)
        {
            throw new KeyNotFoundException("Project not found");
        }
        project.Name = request.Name;
        project.Description = request.Description;
        project.Status = request.Status switch
        {
            "Active" => ProjectStatus.Active,
            "Completed" => ProjectStatus.Completed,
            "Inactive" => ProjectStatus.Inactive,
            _ => ProjectStatus.Active
        };
        project.UpdatedAt = DateTime.UtcNow;
        
        await _projectRepository.UpdateAsync(project);
        
        await _notificationService.NotifyProjectUpdatedAsync(project.Id, ownerId, project.Name);
    }
    
    private List<Project> SortProjects(List<Project> projects, string? sortBy, bool sortDescending)
    {
        if (string.IsNullOrEmpty(sortBy))
            return projects;

        return sortBy.ToLower() switch
        {
            "createdat" => sortDescending 
                ? projects.OrderByDescending(p => p.CreatedAt).ToList()
                : projects.OrderBy(p => p.CreatedAt).ToList(),
            "name" => sortDescending
                ? projects.OrderByDescending(p => p.Name).ToList()
                : projects.OrderBy(p => p.Name).ToList(),
            "status" => sortDescending
                ? projects.OrderByDescending(p => p.Status).ToList()
                : projects.OrderBy(p => p.Status).ToList(),
            _ => projects
        };
    }
    
    public async Task<ProjectStatsResponse> GetStatsAsync(Guid ownerId)
    {
        var projects = await _projectRepository.GetAllAsync(ownerId, null, null);
    
        return new ProjectStatsResponse(
            projects.Count,
            projects.Count(p => p.Status == ProjectStatus.Active),
            projects.Count(p => p.Status == ProjectStatus.Completed),
            projects.Count(p => p.Status == ProjectStatus.Inactive)
        );
    }
    
    private async Task<ProjectDto> MapToDto(Project project)
    {
        var objectivesCount = await _objectiveRepository.GetCountByProjectAsync(project.Id);
        
        return new ProjectDto(
            project.Id,
            project.Name,
            project.Description,
            project.CreatedAt,
            project.UpdatedAt,
            project.Status.ToString(),
            objectivesCount
            );
    }
}