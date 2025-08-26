using TaskTracker.Core.Entities;

namespace TaskTracker.Core.Repositories;

public interface INotificationRepository
{
    Task<Notification?> GetByIdAsync(Guid id);
    Task<List<Notification>> GetByUserIdAsync(Guid userId, bool? unreadOnly = false);
    Task<Notification> AddAsync(Notification notification);
    Task UpdateAsync(Notification notification);
    Task MarkAsReadAsync(Guid notificationId);
    Task MarkAllAsReadAsync(Guid userId);
    Task<int> GetUnreadCountAsync(Guid userId);
    Task DeleteAsync(Notification notification);
}