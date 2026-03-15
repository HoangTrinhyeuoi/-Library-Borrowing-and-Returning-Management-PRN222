namespace GalleryBusiness.Entities;

public class BorrowRecord
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int BookId { get; set; }
    public DateTime BorrowDate { get; set; } = DateTime.UtcNow;
    public DateTime DueDate { get; set; } = DateTime.UtcNow.AddDays(14);
    public bool Returned { get; set; }
    public DateTime? ReturnDate { get; set; }

    public User? User { get; set; }
    public Book? Book { get; set; }
}
