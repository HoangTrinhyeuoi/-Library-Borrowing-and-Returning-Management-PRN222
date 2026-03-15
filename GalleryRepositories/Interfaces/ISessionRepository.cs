using GalleryBusiness.Entities;

namespace GalleryRepositories.Interfaces;

public interface ISessionRepository
{
    Task AddAsync(Session session);
    Task<Session?> GetBySessionIdAsync(string sessionId);
    Task DeleteBySessionIdAsync(string sessionId);
    Task CleanupExpiredSessionsAsync();
}
