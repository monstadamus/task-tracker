namespace TaskTracker.Core.DTOs;

public record ProjectDto(
    Guid Id, 
    string Name, 
    string Description, 
    DateTime CreatedAt, 
    DateTime UpdatedAt, 
    string Status,
    int ObjectivesCount = 0
    );