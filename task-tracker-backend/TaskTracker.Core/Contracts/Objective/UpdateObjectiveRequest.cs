using TaskTracker.Core.Enums.Objective;

namespace TaskTracker.Core.Contracts.Objective;

public record UpdateObjectiveRequest(
    string? Title,
    string? Description,
    ObjectiveStatus? Status,
    DateTime? DueDate,
    ObjectivePriority? Priority,
    Guid? AssigneeId
);