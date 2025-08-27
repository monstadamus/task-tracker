using TaskTracker.Core.Enums.Project;

namespace TaskTracker.Core.DTOs;

public record ProjectMemberDto(
    Guid Id,
    Guid UserId,
    string UserName,
    string UserEmail,
    ProjectRole Role,
    DateTime JoinedAt
);