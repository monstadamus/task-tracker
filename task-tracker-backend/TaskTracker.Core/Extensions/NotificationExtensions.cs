using TaskTracker.Core.DTOs;
using TaskTracker.Core.Entities;

namespace TaskTracker.Core.Extensions;

public static class NotificationExtensions
{
    public static NotificationDto MapToDto(this Notification notification)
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