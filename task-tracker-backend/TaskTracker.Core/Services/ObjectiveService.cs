using Microsoft.Extensions.Logging;
using TaskTracker.Core.Contracts.Objective;
using TaskTracker.Core.DTOs;
using TaskTracker.Core.Enums.Objective;
using TaskTracker.Core.Enums.Project;
using TaskTracker.Core.IServices;
using TaskTracker.Core.Repositories;
using Microsoft.AspNetCore.Http; 

namespace TaskTracker.Core.Services;

public class ObjectiveService : IObjectiveService
{
    private readonly IObjectiveRepository _objectiveRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IUserRepository _userRepository;
    private readonly INotificationService _notificationService;
    private readonly IAuthorizationService _authorizationService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<ObjectiveService> _logger;

    public ObjectiveService(
        IObjectiveRepository objectiveRepository,
        IProjectRepository projectRepository,
        IUserRepository userRepository,
        INotificationService notificationService,
        IAuthorizationService authorizationService,
        IHttpContextAccessor httpContextAccessor,
        ILogger<ObjectiveService> logger)
    {
        _objectiveRepository = objectiveRepository;
        _projectRepository = projectRepository;
        _userRepository = userRepository;
        _notificationService = notificationService;
        _authorizationService = authorizationService;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }


    public async Task<ObjectiveDto> CreateAsync(CreateObjectiveRequest request, Guid projectId, Guid reporterId)
    {
        await _authorizationService.EnsureProjectAccess(projectId, reporterId, ProjectRole.Contributor);

        var project = await _projectRepository.GetByIdAsync(projectId);
        if (project == null)
            throw new KeyNotFoundException("Project not found");

        var assignee = await _userRepository.GetByIdAsync(request.AssigneeId);
        if (assignee == null)
            throw new KeyNotFoundException("Assignee not found");

        var isAssigneeInProject = await _authorizationService.CheckProjectAccess(projectId, request.AssigneeId, ProjectRole.Viewer);
        if (!isAssigneeInProject)
            throw new InvalidOperationException("Assignee must be a member of the project");

        var objective = new Objective
        {
            Title = request.Title,
            Description = request.Description,
            Status = ObjectiveStatus.ToDo,
            Priority = request.Priority,
            DueDate = request.DueDate,
            CreatedDate = DateTime.UtcNow,
            ProjectId = projectId,
            AssigneeId = request.AssigneeId,
            ReporterId = reporterId
        };

        var createdObjective = await _objectiveRepository.AddAsync(objective);
        
        await _notificationService.NotifyObjectiveCreatedAsync(
            createdObjective.Id, 
            request.AssigneeId, 
            request.Title,
            projectId
        );
        
        return MapToDto(createdObjective);
    }

    //TODO подумать как логику проверку доступа вынести на уровень мидлвары (авторизации)
    public async Task<List<ObjectiveDto>> GetByProjectAsync(Guid projectId, ObjectiveStatus? status)
    {
        try
        {
            var userId = GetCurrentUserId();
            await _authorizationService.EnsureProjectAccess(projectId, userId, ProjectRole.Viewer);

            var objectives = await _objectiveRepository.GetByProjectAsync(projectId, status);
            return objectives.Select(MapToDto).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetByProjectAsync for project {ProjectId}", projectId);
            throw;
        }
    }

    public async Task<ObjectiveDto> UpdateAsync(Guid objectiveId, UpdateObjectiveRequest request)
    {
        var objective = await _objectiveRepository.GetByIdAsync(objectiveId);
        if (objective == null)
            throw new KeyNotFoundException("Objective not found");
        
        var userId = GetCurrentUserId();
        await _authorizationService.EnsureProjectAccess(objective.ProjectId, userId, ProjectRole.Contributor);

        //TODO возможно стоит сделать утилиту для сравнения значений. Чтобы не городить эту логику здесь
        var oldStatus = objective.Status;
        var oldPriority = objective.Priority;
        var oldAssigneeId = objective.AssigneeId;
        
        if (!string.IsNullOrEmpty(request.Title))
            objective.Title = request.Title;

        if (request.Description != null)
            objective.Description = request.Description;

        if (request.Status.HasValue)
            objective.Status = request.Status.Value;

        if (request.Priority.HasValue)
            objective.Priority = request.Priority.Value;

        if (request.DueDate.HasValue)
            objective.DueDate = request.DueDate.Value;

        if (request.AssigneeId.HasValue)
        {
            var isNewAssigneeInProject = await _authorizationService.CheckProjectAccess(
                objective.ProjectId, request.AssigneeId.Value, ProjectRole.Viewer);
            
            if (!isNewAssigneeInProject)
                throw new InvalidOperationException("New assignee must be a member of the project");

            var assignee = await _userRepository.GetByIdAsync(request.AssigneeId.Value);
            if (assignee == null)
                throw new KeyNotFoundException("Assignee not found");
                
            objective.AssigneeId = request.AssigneeId.Value;
        }

        objective.ModifiedDate = DateTime.UtcNow;

        await _objectiveRepository.UpdateAsync(objective);
        
        if (request.Priority.HasValue && request.Priority.Value != oldPriority)
        {
            var priorityText = GetPriorityText(request.Priority.Value);
            await _notificationService.NotifyObjectivePriorityChangedAsync(
                objectiveId,
                objective.AssigneeId,
                objective.Title,
                priorityText
            );
        }
        
        if (request.Status.HasValue && request.Status.Value != oldStatus)
        {
            var statusText = GetStatusText(request.Status.Value);
            await _notificationService.NotifyObjectiveStatusChangedAsync(
                objectiveId,
                objective.AssigneeId,
                objective.Title,
                statusText
            );
        }

        if (request.AssigneeId.HasValue && request.AssigneeId.Value != oldAssigneeId)
        {
            await _notificationService.NotifyObjectiveAssignedAsync(
                objectiveId,
                request.AssigneeId.Value,
                objective.Title
            );
        }
        
        return MapToDto(objective);
    }

    public async Task DeleteAsync(Guid objectiveId)
    {
        var objective = await _objectiveRepository.GetByIdAsync(objectiveId);
        if (objective == null)
            throw new KeyNotFoundException("Objective not found");
        
        var userId = GetCurrentUserId();
        await _authorizationService.EnsureProjectAccess(objective.ProjectId, userId, ProjectRole.Contributor);

        //TODO сделать по аналогии с тайтлом
        var assigneeId = objective.AssigneeId;
        var objectiveIdValue = objective.Id;

        await _objectiveRepository.DeleteAsync(objective);
        
        await _notificationService.NotifyObjectiveDeletedAsync(objectiveIdValue, assigneeId, objective.Title);
    }

    public async Task<ObjectiveDto> GetByIdAsync(Guid objectiveId)
    {
        var objective = await _objectiveRepository.GetByIdAsync(objectiveId);
        if (objective == null)
            throw new KeyNotFoundException("Objective not found");

        var userId = GetCurrentUserId();
        await _authorizationService.EnsureProjectAccess(objective.ProjectId, userId, ProjectRole.Viewer);

        return MapToDto(objective);
    }

    //TODO в метод расширения лучше вынести
    private static ObjectiveDto MapToDto(Objective objective)
    {
        return new ObjectiveDto(
            objective.Id,
            objective.Title,
            objective.Description,
            objective.Status,
            objective.Priority,
            objective.DueDate,
            objective.CreatedDate,
            objective.ModifiedDate,
            objective.ProjectId,
            objective.AssigneeId,
            objective.Assignee?.Name ?? "Unknown",
            objective.ReporterId,
            objective.Reporter?.Name ?? "Unknown"
        );
    }
    
    private static string GetPriorityText(ObjectivePriority priority)
    {
        return priority switch
        {
            ObjectivePriority.Low => "Низкий",
            ObjectivePriority.Medium => "Средний",
            ObjectivePriority.High => "Высокий",
            ObjectivePriority.Critical => "Критический",
            _ => "Средний"
        };
    }
    
    private static string GetStatusText(ObjectiveStatus status)
    {
        return status switch
        {
            ObjectiveStatus.ToDo => "К выполнению",
            ObjectiveStatus.InProgress => "В процессе", 
            ObjectiveStatus.Done => "Выполнено",
            _ => "К выполнению"
        };
    }

    /*
     * TODO
     * Возможно стоит получать userId на уровень выше (controller/endpoint), а сюда его просто прокидывать?
     */
    private Guid GetCurrentUserId()
    {
        if (_httpContextAccessor.HttpContext?.Items.TryGetValue("UserId", out var userIdObj) == true && 
            userIdObj is Guid userId)
        {
            return userId;
        }
        
        _logger.LogError("Failed to get current user ID from HTTP context");
        throw new UnauthorizedAccessException("User not authenticated");
    }
}