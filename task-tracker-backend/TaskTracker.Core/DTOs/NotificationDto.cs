using TaskTracker.Core.Enums.Notification;

namespace TaskTracker.Core.DTOs;

public record NotificationDto(
    Guid Id,
    string Title,
    string Message,
    NotificationType Type,
    bool IsRead,
    DateTime CreatedAt,
    string RelatedEntityType,
    Guid? RelatedEntityId
);