using GalleryBusiness.Entities;
using GalleryDataAccess.Models;

namespace GalleryDataAccess.Interfaces;

public interface IBorrowService
{
    Task<OperationResult> BorrowBookAsync(int userId, int bookId);
    Task<OperationResult> ReturnBookAsync(int userId, int borrowRecordId);
    Task<List<BorrowRecord>> GetCurrentBorrowedBooksAsync(int userId);
    Task<List<BorrowRecord>> GetBorrowStatusAsync();
}
