using TaskTracker.Core.Enums;
using TaskTracker.Core.Enums.Project;

namespace TaskTracker.Core.Entities;

public class Project
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public ProjectStatus Status { get; set; }

    public Guid OwnerId { get; set; }
    public virtual User Owner { get; set; }
    public virtual ICollection<Objective> Objectives { get; set; } = new List<Objective>();

    public Project(string? name, string? description, Guid ownerId)
    {
        Name = name;
        Description = description;
        OwnerId = ownerId;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
}