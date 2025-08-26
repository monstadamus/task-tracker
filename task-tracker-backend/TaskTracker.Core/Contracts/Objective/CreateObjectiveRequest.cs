using TaskTracker.Core.Enums.Objective;

namespace TaskTracker.Core.Contracts.Objective;
public record CreateObjectiveRequest(
    string Title,
    string? Description,
    ObjectivePriority Priority,
    DateTime DueDate,
    Guid AssigneeId
);