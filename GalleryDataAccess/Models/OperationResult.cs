namespace GalleryDataAccess.Models;

public class OperationResult
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;

    public static OperationResult Success(string message = "Success")
    {
        return new OperationResult { IsSuccess = true, Message = message };
    }

    public static OperationResult Failure(string message)
    {
        return new OperationResult { IsSuccess = false, Message = message };
    }
}
