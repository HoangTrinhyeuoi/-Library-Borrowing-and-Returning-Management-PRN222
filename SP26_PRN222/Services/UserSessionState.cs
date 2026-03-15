using GalleryBusiness.Entities;

namespace SP26_PRN222.Services;

public class UserSessionState
{
    public User? CurrentUser { get; private set; }
    public string SessionId { get; private set; } = string.Empty;

    public bool IsAuthenticated => CurrentUser is not null;

    public event Action? OnChange;

    public void Set(User user, string sessionId)
    {
        CurrentUser = user;
        SessionId = sessionId;
        OnChange?.Invoke();
    }

    public void Clear()
    {
        CurrentUser = null;
        SessionId = string.Empty;
        OnChange?.Invoke();
    }
}
