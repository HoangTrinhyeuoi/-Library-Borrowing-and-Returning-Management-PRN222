using GalleryBusiness.Entities;
using GalleryDataAccess.Models;

namespace GalleryDataAccess.Interfaces;

public interface IBookService
{
    Task<List<Book>> GetAllAsync();
    Task<List<Book>> SearchAsync(string? title, string? author, string? category);
    Task<OperationResult> AddAsync(Book book);
    Task<OperationResult> UpdateAsync(Book book);
    Task<OperationResult> DeleteAsync(int id);
    Task<Book?> GetByIdAsync(int id);
}
