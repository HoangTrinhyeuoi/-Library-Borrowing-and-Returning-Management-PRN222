using GalleryBusiness.Data;
using GalleryBusiness.Entities;
using GalleryRepositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GalleryRepositories.Implementations;

public class BookRepository : IBookRepository
{
    private readonly AppDbContext _context;

    public BookRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Book>> GetAllAsync()
    {
        return _context.Books.OrderByDescending(x => x.CreatedAt).ToListAsync();
    }

    public Task<Book?> GetByIdAsync(int id)
    {
        return _context.Books.FirstOrDefaultAsync(x => x.Id == id);
    }

    public Task<Book?> GetByIsbnAsync(string isbn)
    {
        return _context.Books.FirstOrDefaultAsync(x => x.ISBN == isbn);
    }

    public Task<List<Book>> SearchAsync(string? title, string? author, string? category)
    {
        var query = _context.Books.AsQueryable();

        if (!string.IsNullOrWhiteSpace(title))
        {
            query = query.Where(x => x.Title.Contains(title));
        }

        if (!string.IsNullOrWhiteSpace(author))
        {
            query = query.Where(x => x.Author.Contains(author));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(x => x.Category.Contains(category));
        }

        return query.OrderBy(x => x.Title).ToListAsync();
    }

    public async Task AddAsync(Book book)
    {
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Book book)
    {
        _context.Books.Update(book);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Book book)
    {
        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
    }
}
