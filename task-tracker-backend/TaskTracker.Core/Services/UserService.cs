using TaskTracker.Core.Contracts;
using TaskTracker.Core.Contracts.User;
using TaskTracker.Core.Entities;
using TaskTracker.Core.Enums;
using TaskTracker.Core.Enums.User;
using TaskTracker.Core.IServices;
using TaskTracker.Core.Repositories;

namespace TaskTracker.Core.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;
    private readonly IPasswordHasher _passwordHasher;

    public UserService(
        IUserRepository userRepository,
        IJwtService jwtService,
        IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
        _passwordHasher = passwordHasher;
    }
    
    
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        if (await _userRepository.EmailExistAsync(request.Email))
        {
            throw new ArgumentException("User with thus email already exists");
        }

        var user = new User
        {
            Email = request.Email,
            PasswordHash = _passwordHasher.HashPassword(request.Password),
            Name = request.Name,
            CreatedDate = DateTime.UtcNow,
            UpdatedDate = DateTime.UtcNow,
            Role = UserRoles.User
        };
        
        await _userRepository.AddAsync(user);
        
        var token = _jwtService.GenerateToken(user);
        return new AuthResponse(token, user.Id, user.Email, user.Name);
    }

    public async Task<AuthResponse> LoginAsync(AuthRequest request)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email);
    
        if (user is null || !_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid email or password");
        }

        var token = _jwtService.GenerateToken(user);
        return new AuthResponse(token, user.Id, user.Email, user.Name);
    }
}