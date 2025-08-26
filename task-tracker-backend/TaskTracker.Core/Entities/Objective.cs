using TaskTracker.Core.Entities;
using TaskTracker.Core.Enums;
using TaskTracker.Core.Enums.Objective;

public class Objective
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty; 
    public string? Description { get; set; }
    public ObjectiveStatus Status { get; set; } = ObjectiveStatus.ToDo;
    public ObjectivePriority Priority { get; set; } = ObjectivePriority.Medium; 
    public DateTime DueDate { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? ModifiedDate { get; set; }
    
    public Guid ProjectId { get; set; }
    public virtual Project Project { get; set; } = null!;
    public Guid AssigneeId { get; set; }
    public virtual User Assignee { get; set; } = null!;
    public Guid ReporterId { get; set; }
    public virtual User Reporter { get; set; } = null!;
}