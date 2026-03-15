using GalleryBusiness.Data;
using GalleryBusiness.Entities;
using GalleryBusiness.Security;
using GalleryDataAccess.Interfaces;
using GalleryDataAccess.Models;
using GalleryRepositories.Interfaces;

namespace GalleryDataAccess.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly ISessionRepository _sessionRepository;

    public AuthService(IUserRepository userRepository, ISessionRepository sessionRepository)
    {
        _userRepository = userRepository;
        _sessionRepository = sessionRepository;
    }

    public async Task<LoginResult> LoginAsync(string email, string password)
    {
        await _sessionRepository.CleanupExpiredSessionsAsync();

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return new LoginResult { IsSuccess = false, Message = "Email and password are required." };
        }

        var user = await _userRepository.GetByEmailAsync(email.Trim());
        if (user is null || !PasswordHasher.Verify(password, user.Password))
        {
            return new LoginResult { IsSuccess = false, Message = "Invalid email or password." };
        }

        var sessionId = Guid.NewGuid().ToString("N");
        var session = new Session
        {
            SessionId = sessionId,
            UserId = user.Id,
            Role = user.Role,
            ExpiresAt = DateTime.UtcNow.AddHours(8)
        };

        await _sessionRepository.AddAsync(session);

        return new LoginResult
        {
            IsSuccess = true,
            Message = "Login successful.",
            User = user,
            SessionId = sessionId
        };
    }

    public Task LogoutAsync(string sessionId)
    {
        if (string.IsNullOrWhiteSpace(sessionId))
        {
            return Task.CompletedTask;
        }

        return _sessionRepository.DeleteBySessionIdAsync(sessionId);
    }
}
