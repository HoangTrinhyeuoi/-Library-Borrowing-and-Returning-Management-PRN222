using GalleryBusiness.Entities;

namespace GalleryRepositories.Interfaces;

public interface IBorrowRecordRepository
{
    Task<List<BorrowRecord>> GetAllWithDetailsAsync();
    Task<List<BorrowRecord>> GetCurrentBorrowedByUserIdAsync(int userId);
    Task<BorrowRecord?> GetByIdWithDetailsAsync(int id);
    Task<bool> HasBorrowedBookBeforeAsync(int userId, int bookId);
    Task AddAsync(BorrowRecord record);
    Task UpdateAsync(BorrowRecord record);
}
