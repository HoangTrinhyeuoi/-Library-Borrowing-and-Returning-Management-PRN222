using GalleryBusiness.Entities;
using GalleryDataAccess.Interfaces;
using GalleryDataAccess.Models;
using GalleryRepositories.Interfaces;

namespace GalleryDataAccess.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;

    public BookService(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public Task<List<Book>> GetAllAsync()
    {
        return _bookRepository.GetAllAsync();
    }

    public Task<List<Book>> SearchAsync(string? title, string? author, string? category)
    {
        return _bookRepository.SearchAsync(title, author, category);
    }

    public Task<Book?> GetByIdAsync(int id)
    {
        return _bookRepository.GetByIdAsync(id);
    }

    public async Task<OperationResult> AddAsync(Book book)
    {
        var validation = await ValidateBookAsync(book);
        if (!validation.IsSuccess)
        {
            return validation;
        }

        await _bookRepository.AddAsync(book);
        return OperationResult.Success("Book created successfully.");
    }

    public async Task<OperationResult> UpdateAsync(Book book)
    {
        var existing = await _bookRepository.GetByIdAsync(book.Id);
        if (existing is null)
        {
            return OperationResult.Failure("Book not found.");
        }

        var validation = await ValidateBookAsync(book, book.Id);
        if (!validation.IsSuccess)
        {
            return validation;
        }

        existing.Title = book.Title.Trim();
        existing.Author = book.Author.Trim();
        existing.Category = book.Category.Trim();
        existing.ISBN = book.ISBN.Trim();
        existing.Quantity = book.Quantity;

        await _bookRepository.UpdateAsync(existing);
        return OperationResult.Success("Book updated successfully.");
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        var existing = await _bookRepository.GetByIdAsync(id);
        if (existing is null)
        {
            return OperationResult.Failure("Book not found.");
        }

        await _bookRepository.DeleteAsync(existing);
        return OperationResult.Success("Book deleted successfully.");
    }

    private async Task<OperationResult> ValidateBookAsync(Book book, int? currentBookId = null)
    {
        if (string.IsNullOrWhiteSpace(book.Title))
        {
            return OperationResult.Failure("Book title cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(book.Author))
        {
            return OperationResult.Failure("Book author cannot be empty.");
        }

        if (book.Quantity < 0)
        {
            return OperationResult.Failure("Book quantity must be greater than or equal to 0.");
        }

        if (string.IsNullOrWhiteSpace(book.ISBN))
        {
            return OperationResult.Failure("ISBN is required.");
        }

        var existingIsbn = await _bookRepository.GetByIsbnAsync(book.ISBN.Trim());
        if (existingIsbn is not null && existingIsbn.Id != currentBookId)
        {
            return OperationResult.Failure("ISBN must be unique.");
        }

        book.Title = book.Title.Trim();
        book.Author = book.Author.Trim();
        book.Category = (book.Category ?? string.Empty).Trim();
        book.ISBN = book.ISBN.Trim();

        return OperationResult.Success();
    }
}
