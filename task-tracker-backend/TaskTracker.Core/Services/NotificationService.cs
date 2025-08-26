using TaskTracker.Core.Contracts.Notification;
using TaskTracker.Core.DTOs;
using TaskTracker.Core.Entities;
using TaskTracker.Core.Enums;
using TaskTracker.Core.Enums.Notification;
using TaskTracker.Core.IServices;
using TaskTracker.Core.Repositories;

namespace TaskTracker.Core.Services;

public class NotificationService : INotificationService
{
    private readonly INotificationRepository _notificationRepository;
    private readonly IUserRepository _userRepository;

    public NotificationService(
        INotificationRepository notificationRepository,
        IUserRepository userRepository)
    {
        _notificationRepository = notificationRepository;
        _userRepository = userRepository;
    }

    public async Task<NotificationDto> CreateNotificationAsync(CreateNotificationRequest request)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId);
        if (user == null)
            throw new KeyNotFoundException("User not found");

        var notification = new Notification
        {
            UserId = request.UserId,
            Title = request.Title,
            Message = request.Message,
            Type = request.Type,
            IsRead = false,
            CreatedAt = DateTime.UtcNow,
            RelatedEntityType = request.RelatedEntityType,
            RelatedEntityId = request.RelatedEntityId
        };

        var createdNotification = await _notificationRepository.AddAsync(notification);
        return MapToDto(createdNotification);
    }

    public async Task<List<NotificationDto>> GetUserNotificationsAsync(Guid userId, bool? unreadOnly = false)
    {
        var notifications = await _notificationRepository.GetByUserIdAsync(userId, unreadOnly);
        return notifications.Select(MapToDto).ToList();
    }

    public async Task MarkAsReadAsync(Guid notificationId, Guid userId)
    {
        var notification = await _notificationRepository.GetByIdAsync(notificationId);
        if (notification == null || notification.UserId != userId)
            throw new UnauthorizedAccessException("Notification not found or access denied");

        await _notificationRepository.MarkAsReadAsync(notificationId);
    }

    public async Task MarkAllAsReadAsync(Guid userId)
    {
        await _notificationRepository.MarkAllAsReadAsync(userId);
    }

    public async Task<int> GetUnreadCountAsync(Guid userId)
    {
        return await _notificationRepository.GetUnreadCountAsync(userId);
    }

    public async Task DeleteNotificationAsync(Guid notificationId, Guid userId)
    {
        var notification = await _notificationRepository.GetByIdAsync(notificationId);
        if (notification == null || notification.UserId != userId)
            throw new UnauthorizedAccessException("Notification not found or access denied");

        await _notificationRepository.DeleteAsync(notification);
    }
    
    public async Task NotifyProjectCreatedAsync(Guid projectId, Guid ownerId, string projectName)
    {
        var request = new CreateNotificationRequest(
            ownerId,
            "Проект создан",
            $"Вы создали проект \"{projectName}\"",
            NotificationType.ProjectCreated,
            "Project",
            projectId
        );
        
        await CreateNotificationAsync(request);
    }

    public async Task NotifyProjectUpdatedAsync(Guid projectId, Guid ownerId, string projectName)
    {
        var request = new CreateNotificationRequest(
            ownerId,
            "Проект обновлен",
            $"Проект \"{projectName}\" был обновлен",
            NotificationType.ProjectUpdated,
            "Project",
            projectId
        );
        
        await CreateNotificationAsync(request);
    }

    public async Task NotifyObjectiveCreatedAsync(Guid objectiveId, Guid assigneeId, string objectiveTitle, Guid projectId)
    {
        var request = new CreateNotificationRequest(
            assigneeId,
            "Новая задача",
            $"Вам назначена задача \"{objectiveTitle}\"",
            NotificationType.ObjectiveCreated,
            "Objective",
            objectiveId
        );
        
        await CreateNotificationAsync(request);
    }

    public async Task NotifyObjectiveStatusChangedAsync(Guid objectiveId, Guid assigneeId, string objectiveTitle, string newStatus)
    {
        var request = new CreateNotificationRequest(
            assigneeId,
            "Статус задачи изменен",
            $"Статус задачи \"{objectiveTitle}\" изменен на \"{newStatus}\"",
            NotificationType.ObjectiveStatusChanged,
            "Objective",
            objectiveId
        );
        
        await CreateNotificationAsync(request);
    }

    public async Task NotifyObjectiveAssignedAsync(Guid objectiveId, Guid assigneeId, string objectiveTitle)
    {
        var request = new CreateNotificationRequest(
            assigneeId,
            "Задача назначена",
            $"Вам назначена задача \"{objectiveTitle}\"",
            NotificationType.ObjectiveAssigned,
            "Objective",
            objectiveId
        );
        
        await CreateNotificationAsync(request);
    }

    public async Task NotifyProjectDeletedAsync(Guid projectId, Guid ownerId, string projectName)
    {
        var request = new CreateNotificationRequest(
            ownerId,
            "Проект удален",
            $"Проект \"{projectName}\" был удален",
            NotificationType.ProjectDeleted,
            "Project",
            projectId
        );
        
        await CreateNotificationAsync(request);
    }

    public async Task NotifyObjectiveDeletedAsync(Guid objectiveId, Guid assigneeId, string objectiveTitle)
    {
        var request = new CreateNotificationRequest(
            assigneeId,
            "Задача удалена",
            $"Задача \"{objectiveTitle}\" была удалена",
            NotificationType.ObjectiveDeleted,
            "Objective",
            objectiveId
        );
        
        await CreateNotificationAsync(request);
    }

    public async Task NotifyCommentDeletedAsync(Guid commentId, Guid authorId, string commentPreview)
    {
        var preview = commentPreview.Length > 50 
            ? commentPreview.Substring(0, 50) + "..." 
            : commentPreview;
            
        var request = new CreateNotificationRequest(
            authorId,
            "Комментарий удален",
            $"Ваш комментарий \"{preview}\" был удален",
            NotificationType.CommentDeleted,
            "Comment",
            commentId
        );
        
        await CreateNotificationAsync(request);
    }
    
    public async Task NotifyObjectivePriorityChangedAsync(Guid objectiveId, Guid assigneeId, string objectiveTitle, string newPriority)
    {
        var request = new CreateNotificationRequest(
            assigneeId,
            "Приоритет задачи изменен",
            $"Приоритет задачи \"{objectiveTitle}\" изменен на \"{newPriority}\"",
            NotificationType.ObjectivePriorityChanged,
            "Objective",
            objectiveId
        );
    
        await CreateNotificationAsync(request);
    }

    private NotificationDto MapToDto(Notification notification)
    {
        return new NotificationDto(
            notification.Id,
            notification.Title,
            notification.Message,
            notification.Type,
            notification.IsRead,
            notification.CreatedAt,
            notification.RelatedEntityType,
            notification.RelatedEntityId
        );
    }
}