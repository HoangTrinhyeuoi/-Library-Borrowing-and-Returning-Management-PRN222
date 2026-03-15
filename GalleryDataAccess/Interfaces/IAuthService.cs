using GalleryDataAccess.Models;

namespace GalleryDataAccess.Interfaces;

public interface IAuthService
{
    Task<LoginResult> LoginAsync(string email, string password);
    Task LogoutAsync(string sessionId);
}
