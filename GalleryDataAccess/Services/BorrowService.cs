using GalleryBusiness.Data;
using GalleryBusiness.Entities;
using GalleryDataAccess.Interfaces;
using GalleryDataAccess.Models;
using GalleryRepositories.Interfaces;

namespace GalleryDataAccess.Services;

public class BorrowService : IBorrowService
{
    private readonly IBookRepository _bookRepository;
    private readonly IUserRepository _userRepository;
    private readonly IBorrowRecordRepository _borrowRecordRepository;

    public BorrowService(
        IBookRepository bookRepository,
        IUserRepository userRepository,
        IBorrowRecordRepository borrowRecordRepository)
    {
        _bookRepository = bookRepository;
        _userRepository = userRepository;
        _borrowRecordRepository = borrowRecordRepository;
    }

    public async Task<OperationResult> BorrowBookAsync(int userId, int bookId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user is null)
        {
            return OperationResult.Failure("Student not found.");
        }

        if (user.Role != AppDbContext.StudentRole)
        {
            return OperationResult.Failure("Only students can borrow books.");
        }

        var book = await _bookRepository.GetByIdAsync(bookId);
        if (book is null)
        {
            return OperationResult.Failure("Book not found.");
        }

        if (book.Quantity <= 0)
        {
            return OperationResult.Failure("Book is not available in the library.");
        }

        var borrowedBefore = await _borrowRecordRepository.HasBorrowedBookBeforeAsync(userId, bookId);
        if (borrowedBefore)
        {
            return OperationResult.Failure("You have borrowed this book before.");
        }

        var now = DateTime.UtcNow;
        var record = new BorrowRecord
        {
            UserId = userId,
            BookId = bookId,
            BorrowDate = now,
            DueDate = now.AddDays(14),
            Returned = false,
            ReturnDate = null
        };

        book.Quantity -= 1;

        await _borrowRecordRepository.AddAsync(record);
        await _bookRepository.UpdateAsync(book);

        return OperationResult.Success("Borrow book successfully.");
    }

    public async Task<OperationResult> ReturnBookAsync(int userId, int borrowRecordId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user is null)
        {
            return OperationResult.Failure("Student not found.");
        }

        if (user.Role != AppDbContext.StudentRole)
        {
            return OperationResult.Failure("Only students can return books.");
        }

        var record = await _borrowRecordRepository.GetByIdWithDetailsAsync(borrowRecordId);
        if (record is null || record.UserId != userId)
        {
            return OperationResult.Failure("Borrow record not found.");
        }

        if (record.Returned)
        {
            return OperationResult.Failure("This book was already returned.");
        }

        var book = record.Book ?? await _bookRepository.GetByIdAsync(record.BookId);
        if (book is null)
        {
            return OperationResult.Failure("Book not found.");
        }

        record.Returned = true;
        record.ReturnDate = DateTime.UtcNow;
        book.Quantity += 1;

        await _borrowRecordRepository.UpdateAsync(record);
        await _bookRepository.UpdateAsync(book);

        return OperationResult.Success("Return book successfully.");
    }

    public Task<List<BorrowRecord>> GetCurrentBorrowedBooksAsync(int userId)
    {
        return _borrowRecordRepository.GetCurrentBorrowedByUserIdAsync(userId);
    }

    public Task<List<BorrowRecord>> GetBorrowStatusAsync()
    {
        return _borrowRecordRepository.GetAllWithDetailsAsync();
    }
}
