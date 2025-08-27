using TaskTracker.Core.Enums.Project;

namespace TaskTracker.Core.Entities;

public class ProjectMember
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public Guid UserId { get; set; }
    public ProjectRole Role { get; set; }
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    
    public virtual Project Project { get; set; }
    public virtual User User { get; set; }
}