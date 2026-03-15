namespace GalleryBusiness.Entities;

public class Session
{
    public string SessionId { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string Role { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }

    public User? User { get; set; }
}
