namespace TaskTracker.Core.Contracts.Project;

public sealed record CreateProjectRequest(string Name, string? Description);