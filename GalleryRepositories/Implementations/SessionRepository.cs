using GalleryBusiness.Data;
using GalleryBusiness.Entities;
using GalleryRepositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GalleryRepositories.Implementations;

public class SessionRepository : ISessionRepository
{
    private readonly AppDbContext _context;

    public SessionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Session session)
    {
        _context.Sessions.Add(session);
        await _context.SaveChangesAsync();
    }

    public Task<Session?> GetBySessionIdAsync(string sessionId)
    {
        return _context.Sessions.FirstOrDefaultAsync(x => x.SessionId == sessionId);
    }

    public async Task DeleteBySessionIdAsync(string sessionId)
    {
        var session = await _context.Sessions.FirstOrDefaultAsync(x => x.SessionId == sessionId);
        if (session is null)
        {
            return;
        }

        _context.Sessions.Remove(session);
        await _context.SaveChangesAsync();
    }

    public async Task CleanupExpiredSessionsAsync()
    {
        var expired = await _context.Sessions
            .Where(x => x.ExpiresAt <= DateTime.UtcNow)
            .ToListAsync();

        if (expired.Count == 0)
        {
            return;
        }

        _context.Sessions.RemoveRange(expired);
        await _context.SaveChangesAsync();
    }
}
