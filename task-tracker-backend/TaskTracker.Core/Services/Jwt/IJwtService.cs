using TaskTracker.Core.Entities;

namespace TaskTracker.Core.IServices;

public interface IJwtService
{
    string GenerateToken(User user);
    Guid? ValidateToken(string token);
}