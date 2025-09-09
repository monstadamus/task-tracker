using TaskTracker.Core.Contracts.Project;
using TaskTracker.Core.DTOs;
using TaskTracker.Core.Entities;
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
    private readonly IAuthorizationService _authorizationService;

    public ProjectService(
        IProjectRepository projectRepository,
        IObjectiveRepository objectiveRepository,
        INotificationService notificationService,
        IAuthorizationService authorizationService)
    {
        _projectRepository = projectRepository;
        _objectiveRepository = objectiveRepository;
        _notificationService = notificationService;
        _authorizationService = authorizationService;
    }

    public async Task<ProjectDto> CreateAsync(CreateProjectRequest request, Guid ownerId)
    {
        var project = new Project();
        project.Initialize(request.Name, request.Description ?? "", ownerId);
    
        var createdProject = await _projectRepository.AddAsync(project);

        await _notificationService.NotifyProjectCreatedAsync(
            createdProject.Id, 
            ownerId, 
            createdProject.Name ?? $"Project-{createdProject.Id}-{ownerId.ToString()}"
        );
    
        return await MapToDto(createdProject);
    }

    public async Task<ProjectDto> GetByIdAsync(Guid id, Guid userId)
    {
        // Проверяем доступ
        await _authorizationService.EnsureProjectAccess(id, userId, ProjectRole.Viewer);
        
        var project = await _projectRepository.GetByIdAsync(id);
        if (project is null)
            throw new KeyNotFoundException("Project not found");
            
        return await MapToDto(project);
    }

    public async Task<GetProjectsResponse> GetAllAsync(GetProjectsRequest request, Guid userId)
    {
        var userProjects = await _projectRepository.GetByUserIdAsync(userId);
        
        var filteredProjects = userProjects.AsQueryable();
        
        if (!string.IsNullOrEmpty(request.Search))
        {
            filteredProjects = filteredProjects.Where(p => 
                p.Name!.Contains(request.Search, StringComparison.CurrentCultureIgnoreCase));
        }

        if (request.Status.HasValue)
        {
            filteredProjects = filteredProjects.Where(p => p.Status == request.Status.Value);
        }

        var sortedProjects = SortProjects(filteredProjects.ToList(), request.SortBy, request.SortDescending);
    
        List<ProjectDto> projectDtos = [];
        foreach (var project in sortedProjects)
        {
            projectDtos.Add(await MapToDto(project));
        }
        
        return new GetProjectsResponse(projectDtos);
    }

    public async Task DeleteAsync(Guid id, Guid userId)
    {
        await _authorizationService.EnsureProjectAccess(id, userId, ProjectRole.Owner);
        
        var project = await _projectRepository.GetByIdAsync(id);
        if (project is null)
            throw new KeyNotFoundException("Project not found");
        
        var projectName = project.Name;
        var projectId = project.Id;
    
        await _projectRepository.DeleteAsync(project);
        
        await _notificationService.NotifyProjectDeletedAsync(projectId, userId, projectName);
    }

    public async Task UpdateAsync(Guid id, UpdateProjectRequest request, Guid userId)
    {
        await _authorizationService.EnsureProjectAccess(id, userId, ProjectRole.Admin);
        
        var project = await _projectRepository.GetByIdAsync(id);
        if (project is null)
            throw new KeyNotFoundException("Project not found");
            
        project.Name = request.Name ?? project.Name;
        project.Description = request.Description ?? project.Description;
        
        if (!string.IsNullOrEmpty(request.Status))
        {
            project.Status = request.Status switch
            {
                "Active" => ProjectStatus.Active,
                "Completed" => ProjectStatus.Completed,
                "Inactive" => ProjectStatus.Inactive,
                _ => project.Status
            };
        }
        
        project.UpdatedAt = DateTime.UtcNow;
        
        await _projectRepository.UpdateAsync(project);
        
        await _notificationService.NotifyProjectUpdatedAsync(project.Id, userId, project.Name);
    }
    
    public async Task<ProjectStatsResponse> GetStatsAsync(Guid userId)
    {
        var userProjects = await _projectRepository.GetByUserIdAsync(userId);
    
        return new ProjectStatsResponse(
            userProjects.Count,
            userProjects.Count(p => p.Status == ProjectStatus.Active),
            userProjects.Count(p => p.Status == ProjectStatus.Completed),
            userProjects.Count(p => p.Status == ProjectStatus.Inactive)
        );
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