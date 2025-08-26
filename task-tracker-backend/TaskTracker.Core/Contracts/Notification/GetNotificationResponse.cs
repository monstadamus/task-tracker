using TaskTracker.Core.DTOs;

namespace TaskTracker.Core.Contracts.Notification;

public record GetNotificationsResponse(List<NotificationDto> Notifications);