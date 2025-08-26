using TaskTracker.Core.Contracts.Notification;
using TaskTracker.Core.DTOs;

namespace TaskTracker.Core.IServices;

public interface INotificationService
{
    Task<NotificationDto> CreateNotificationAsync(CreateNotificationRequest request);
    Task<List<NotificationDto>> GetUserNotificationsAsync(Guid userId, bool? unreadOnly = false);
    Task MarkAsReadAsync(Guid notificationId, Guid userId);
    Task MarkAllAsReadAsync(Guid userId);
    Task<int> GetUnreadCountAsync(Guid userId);
    Task DeleteNotificationAsync(Guid notificationId, Guid userId);
    
    
    Task NotifyProjectCreatedAsync(Guid projectId, Guid ownerId, string projectName);
    Task NotifyProjectUpdatedAsync(Guid projectId, Guid ownerId, string projectName);
    Task NotifyObjectiveCreatedAsync(Guid objectiveId, Guid assigneeId, string objectiveTitle, Guid projectId);
    Task NotifyObjectiveStatusChangedAsync(Guid objectiveId, Guid assigneeId, string objectiveTitle, string newStatus);
    Task NotifyObjectiveAssignedAsync(Guid objectiveId, Guid assigneeId, string objectiveTitle);
    Task NotifyProjectDeletedAsync(Guid projectId, Guid ownerId, string projectName);
    Task NotifyObjectiveDeletedAsync(Guid objectiveId, Guid assigneeId, string objectiveTitle);
    Task NotifyCommentDeletedAsync(Guid commentId, Guid authorId, string commentPreview);
    Task NotifyObjectivePriorityChangedAsync(Guid objectiveId, Guid assigneeId, string objectiveTitle, string newPriority);
}