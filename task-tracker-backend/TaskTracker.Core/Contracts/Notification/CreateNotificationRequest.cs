using TaskTracker.Core.Enums.Notification;

namespace TaskTracker.Core.Contracts.Notification;

public record CreateNotificationRequest(
    Guid UserId,
    string Title,
    string Message,
    NotificationType Type,
    string RelatedEntityType,
    Guid? RelatedEntityId
);