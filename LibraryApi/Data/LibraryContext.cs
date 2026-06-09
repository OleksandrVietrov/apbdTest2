using LibraryApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Data;

public class LibraryContext : DbContext
{
    public LibraryContext(DbContextOptions<LibraryContext> options) : base(options)
    {
    }

    public DbSet<Member> Members { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Book> Books { get; set; }
    public DbSet<Borrowing> Borrowings { get; set; }
    public DbSet<Review> Reviews { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Review>()
            .HasKey(r => new { r.MemberId, r.BookId });

        modelBuilder.Entity<Member>().HasData(
            new Member { MemberId = 1, FirstName = "Anna", LastName = "Kowalska", Email = "anna@email.com", Phone = "123456789" },
            new Member { MemberId = 2, FirstName = "Jan", LastName = "Nowak", Email = "jan@email.com", Phone = "234567891" }
        );

        modelBuilder.Entity<Author>().HasData(
            new Author { AuthorId = 1, FirstName = "Adam", LastName = "Mickiewicz", Email = "adam@email.com", Country = "Poland", BirthYear = 1798 },
            new Author { AuthorId = 2, FirstName = "Jane", LastName = "Austen", Email = "jane@email.com", Country = "United Kingdom", BirthYear = 1775 },
            new Author { AuthorId = 3, FirstName = "Haruki", LastName = "Murakami", Email = "haruki@email.com", Country = "Japan", BirthYear = 1949 }
        );

        modelBuilder.Entity<Book>().HasData(
            new Book { BookId = 1, Title = "Pan Tadeusz", Isbn = "9781234567890", PublishedYear = 1834, AuthorId = 1 },
            new Book { BookId = 2, Title = "Pride and Prejudice", Isbn = "9789876543210", PublishedYear = 1813, AuthorId = 2 },
            new Book { BookId = 4, Title = "Norwegian Wood", Isbn = "9785566778899", PublishedYear = 1987, AuthorId = 3 }
        );

        modelBuilder.Entity<Borrowing>().HasData(
            new Borrowing { BorrowingId = 1, BookId = 1, MemberId = 1, BorrowDate = new DateTime(2026, 5, 1), ReturnDate = new DateTime(2026, 5, 15), Status = "Returned" },
            new Borrowing { BorrowingId = 2, BookId = 2, MemberId = 2, BorrowDate = new DateTime(2026, 5, 10), ReturnDate = null, Status = "Active" },
            new Borrowing { BorrowingId = 4, BookId = 4, MemberId = 1, BorrowDate = new DateTime(2026, 6, 1), ReturnDate = null, Status = "Active" }
        );
    }
}
