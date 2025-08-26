using TaskTracker.Core.Enums.Objective;

namespace TaskTracker.Core.DTOs;

public record ObjectiveDto(
    Guid Id,
    string Title,
    string? Description,
    ObjectiveStatus Status,
    ObjectivePriority Priority,
    DateTime DueDate,
    DateTime CreatedDate,
    DateTime? ModifiedDate,
    Guid ProjectId,
    Guid AssigneeId,
    string AssigneeName,
    Guid ReporterId,
    string ReporterName
    
);