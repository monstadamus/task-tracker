using TaskTracker.Core.Enums;
using TaskTracker.Core.Enums.Project;

namespace TaskTracker.Core.Contracts.Project;

public record GetProjectsRequest(string? Search, ProjectStatus? Status, string? SortBy, bool SortDescending = false);