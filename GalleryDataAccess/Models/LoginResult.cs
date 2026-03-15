using GalleryBusiness.Entities;

namespace GalleryDataAccess.Models;

public class LoginResult : OperationResult
{
    public User? User { get; set; }
    public string? SessionId { get; set; }
}
