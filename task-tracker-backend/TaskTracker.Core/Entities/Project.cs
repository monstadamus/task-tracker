using TaskTracker.Core.Enums.Project;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskTracker.Core.Entities;

public class Project
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public ProjectStatus Status { get; set; }

    public virtual ICollection<ProjectMember> Members { get; set; } = new List<ProjectMember>();
    public virtual ICollection<Objective> Objectives { get; set; } = new List<Objective>();

    public Project()
    {
    }

    public void Initialize(string name, string description, Guid ownerId)
    {
        Name = name;
        Description = description;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
        Status = ProjectStatus.Active;

        Members.Add(new ProjectMember
        {
            UserId = ownerId,
            Role = ProjectRole.Owner,
            JoinedAt = DateTime.UtcNow
        });
    }

    [NotMapped]
    public ProjectMember? Owner => Members.FirstOrDefault(m => m.Role == ProjectRole.Owner);
}