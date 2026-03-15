using GalleryBusiness.Entities;
using GalleryBusiness.Security;
using Microsoft.EntityFrameworkCore;

namespace GalleryBusiness.Data;

public class AppDbContext : DbContext
{
    public const string AdminRole = "Admin";
    public const string StudentRole = "Student";

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<BorrowRecord> BorrowRecords => Set<BorrowRecord>();
    public DbSet<Session> Sessions => Set<Session>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.FullName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Password).HasMaxLength(255).IsRequired();
            entity.Property(x => x.Role).HasMaxLength(20).IsRequired();
            entity.Property(x => x.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasIndex(x => x.Email).IsUnique();
            entity.ToTable(t => t.HasCheckConstraint("CK_Users_Role", "Role IN ('Admin', 'Student')"));

            entity.HasData(
                new User
                {
                    Id = 1,
                    FullName = "System Admin",
                    Email = "admin@fpt.edu.vn",
                    Password = PasswordHasher.Hash("Admin@123"),
                    Role = AdminRole,
                    CreatedAt = new DateTime(2026, 3, 16, 0, 0, 0, DateTimeKind.Utc)
                },
                new User
                {
                    Id = 2,
                    FullName = "Default Student",
                    Email = "student@fpt.edu.vn",
                    Password = PasswordHasher.Hash("Student@123"),
                    Role = StudentRole,
                    CreatedAt = new DateTime(2026, 3, 16, 0, 0, 0, DateTimeKind.Utc)
                });
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Author).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Category).HasMaxLength(100).IsRequired();
            entity.Property(x => x.ISBN).HasMaxLength(20).IsRequired();
            entity.Property(x => x.Quantity).IsRequired();
            entity.Property(x => x.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasIndex(x => x.ISBN).IsUnique();
            entity.ToTable(t => t.HasCheckConstraint("CK_Books_Quantity", "Quantity >= 0"));

            entity.HasData(
                new Book
                {
                    Id = 1,
                    Title = "Clean Code",
                    Author = "Robert C. Martin",
                    Category = "Software Engineering",
                    ISBN = "9780132350884",
                    Quantity = 5,
                    CreatedAt = new DateTime(2026, 3, 16, 0, 0, 0, DateTimeKind.Utc)
                },
                new Book
                {
                    Id = 2,
                    Title = "Domain-Driven Design",
                    Author = "Eric Evans",
                    Category = "Software Architecture",
                    ISBN = "9780321125217",
                    Quantity = 3,
                    CreatedAt = new DateTime(2026, 3, 16, 0, 0, 0, DateTimeKind.Utc)
                });
        });

        modelBuilder.Entity<BorrowRecord>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.BorrowDate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(x => x.Returned).HasDefaultValue(false);
            entity.Property(x => x.ReturnDate);

            entity.HasOne(x => x.User)
                .WithMany(x => x.BorrowRecords)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Book)
                .WithMany(x => x.BorrowRecords)
                .HasForeignKey(x => x.BookId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Session>(entity =>
        {
            entity.HasKey(x => x.SessionId);
            entity.Property(x => x.SessionId).HasMaxLength(50);
            entity.Property(x => x.Role).HasMaxLength(20).IsRequired();
            entity.Property(x => x.ExpiresAt).IsRequired();
            entity.ToTable(t => t.HasCheckConstraint("CK_Sessions_Role", "Role IN ('Admin', 'Student')"));

            entity.HasOne(x => x.User)
                .WithMany(x => x.Sessions)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
