using GalleryBusiness.Data;
using GalleryBusiness.Entities;
using GalleryRepositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GalleryRepositories.Implementations;

public class BorrowRecordRepository : IBorrowRecordRepository
{
    private readonly AppDbContext _context;

    public BorrowRecordRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<BorrowRecord>> GetAllWithDetailsAsync()
    {
        return _context.BorrowRecords
            .Include(x => x.User)
            .Include(x => x.Book)
            .OrderByDescending(x => x.BorrowDate)
            .ToListAsync();
    }

    public Task<List<BorrowRecord>> GetCurrentBorrowedByUserIdAsync(int userId)
    {
        return _context.BorrowRecords
            .Include(x => x.Book)
            .Where(x => x.UserId == userId && !x.Returned)
            .OrderByDescending(x => x.BorrowDate)
            .ToListAsync();
    }

    public Task<BorrowRecord?> GetByIdWithDetailsAsync(int id)
    {
        return _context.BorrowRecords
            .Include(x => x.User)
            .Include(x => x.Book)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public Task<bool> HasBorrowedBookBeforeAsync(int userId, int bookId)
    {
        return _context.BorrowRecords.AnyAsync(x => x.UserId == userId && x.BookId == bookId);
    }

    public async Task AddAsync(BorrowRecord record)
    {
        _context.BorrowRecords.Add(record);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(BorrowRecord record)
    {
        _context.BorrowRecords.Update(record);
        await _context.SaveChangesAsync();
    }
}
