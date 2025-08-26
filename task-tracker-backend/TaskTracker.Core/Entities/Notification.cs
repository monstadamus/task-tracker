using TaskTracker.Core.Enums.Notification;

namespace TaskTracker.Core.Entities;

public class Notification
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationType Type { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public string RelatedEntityType { get; set; } = string.Empty; // "Project", "Objective"
    public Guid? RelatedEntityId { get; set; }
    
    public virtual User User { get; set; } = null!;
}