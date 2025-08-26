using TaskTracker.Core.DTOs;

namespace TaskTracker.Core.Contracts.Project;

public record GetProjectsResponse(List<ProjectDto> projects);