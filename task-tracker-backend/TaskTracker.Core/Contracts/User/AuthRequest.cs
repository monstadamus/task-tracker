namespace TaskTracker.Core.Contracts.User;

public record AuthRequest(string Email, string Password);

public record AuthResponse(string Token, Guid UserId, string Email, string Name);

public record RegisterRequest(string Name, string Email, string Password);