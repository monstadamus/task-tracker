namespace TaskTracker.Core.Contracts.ProjectMember;

public record AddMemberRequest(Guid UserId, string Role);