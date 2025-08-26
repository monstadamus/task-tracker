
using TaskTracker.Core.Contracts.Objective;
using TaskTracker.Core.Contracts.Project;
using TaskTracker.Core.DTOs;
using TaskTracker.Core.Entities;
using TaskTracker.Core.Enums;
using TaskTracker.Core.Enums.Objective;
using TaskTracker.Core.IServices;
using TaskTracker.Core.Repositories;

namespace TaskTracker.Core.Services;

public class ObjectiveService : IObjectiveService
{
    private readonly IObjectiveRepository _objectiveRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IUserRepository _userRepository;
    private readonly INotificationService _notificationService;

    public ObjectiveService(
        IObjectiveRepository objectiveRepository,
        IProjectRepository projectRepository,
        IUserRepository userRepository,
        INotificationService notificationService)
    {
        _objectiveRepository = objectiveRepository;
        _projectRepository = projectRepository;
        _userRepository = userRepository;
        _notificationService = notificationService;
    }

    public async Task<ObjectiveDto> CreateAsync(CreateObjectiveRequest request, Guid projectId, Guid reporterId)
    {
        var project = await _projectRepository.GetByIdAsync(projectId, reporterId);
        if (project == null)
            throw new KeyNotFoundException("Project not found");

        var assignee = await _userRepository.GetByIdAsync(request.AssigneeId);
        if (assignee == null)
            throw new KeyNotFoundException("Assignee not found");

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

    public async Task<List<ObjectiveDto>> GetByProjectAsync(Guid projectId, ObjectiveStatus? status)
    {
        var objectives = await _objectiveRepository.GetByProjectAsync(projectId, status);
        return objectives.Select(MapToDto).ToList();
    }

    public async Task<ObjectiveDto> UpdateAsync(Guid objectiveId, UpdateObjectiveRequest request)
    {
        var objective = await _objectiveRepository.GetByIdAsync(objectiveId);
        if (objective == null)
            throw new KeyNotFoundException("Objective not found");
        
        var oldStatus = objective.Status;
        var oldPriority = objective.Priority;
        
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

        if (request.AssigneeId.HasValue && request.AssigneeId.Value != objective.AssigneeId)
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
        
        var objectiveTitle = objective.Title;
        var assigneeId = objective.AssigneeId;
        var objectiveIdValue = objective.Id;

        await _objectiveRepository.DeleteAsync(objective);
        
        await _notificationService.NotifyObjectiveDeletedAsync(objectiveIdValue, assigneeId, objectiveTitle);
    }

    public async Task<ObjectiveDto> GetByIdAsync(Guid objectiveId)
    {
        var objective = await _objectiveRepository.GetByIdAsync(objectiveId);
        if (objective == null)
            throw new KeyNotFoundException("Objective not found");

        return MapToDto(objective);
    }

    private ObjectiveDto MapToDto(Objective objective)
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
    
    private string GetPriorityText(ObjectivePriority priority)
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
    
    private string GetStatusText(ObjectiveStatus status)
    {
        return status switch
        {
            ObjectiveStatus.ToDo => "К выполнению",
            ObjectiveStatus.InProgress => "В процессе", 
            ObjectiveStatus.Done => "Выполнено",
            _ => "К выполнению"
        };
    }
}

