namespace TaskTracker.Core.Contracts.Project;

public record ProjectStatsResponse(
    int TotalProjects,
    int ActiveProjects,
    int CompletedProjects,
    int InactiveProjects
);