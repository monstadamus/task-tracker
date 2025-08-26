using TaskTracker.Core.Contracts.User;

namespace TaskTracker.Core.IServices;

public interface IUserService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(AuthRequest request);
}