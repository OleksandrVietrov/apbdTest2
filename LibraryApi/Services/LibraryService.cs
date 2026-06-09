using LibraryApi.Data;
using LibraryApi.DTOs;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Services;

public class LibraryService : ILibraryService
{
    private readonly LibraryContext _context;

    public LibraryService(LibraryContext context)
    {
        _context = context;
    }

    public async Task<List<MemberDto>> GetMembersAsync(string? email)
    {
        var query = _context.Members.AsQueryable();

        if (!string.IsNullOrWhiteSpace(email))
        {
            query = query.Where(m => m.Email.Contains(email));
        }

        return await query
            .Select(m => new MemberDto
            {
                FirstName = m.FirstName,
                LastName = m.LastName,
                Email = m.Email,
                Phone = m.Phone,
                Borrowings = m.Borrowings.Select(b => new BorrowingDto
                {
                    BorrowingId = b.BorrowingId,
                    BorrowDate = b.BorrowDate,
                    ReturnDate = b.ReturnDate,
                    Status = b.Status,
                    Book = new BookDto
                    {
                        BookId = b.Book.BookId,
                        Title = b.Book.Title,
                        Isbn = b.Book.Isbn,
                        PublishedYear = b.Book.PublishedYear,
                        Author = new AuthorDto
                        {
                            FirstName = b.Book.Author.FirstName,
                            LastName = b.Book.Author.LastName,
                            Country = b.Book.Author.Country
                        }
                    }
                }).ToList()
            })
            .ToListAsync();
    }

    public async Task<ReturnResult> ReturnBorrowingAsync(int borrowingId, DateTime returnDate)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        var borrowing = await _context.Borrowings.FirstOrDefaultAsync(b => b.BorrowingId == borrowingId);

        if (borrowing == null)
        {
            return ReturnResult.NotFound;
        }

        if (borrowing.Status == "Returned")
        {
            return ReturnResult.AlreadyReturned;
        }

        if (returnDate < borrowing.BorrowDate)
        {
            return ReturnResult.InvalidReturnDate;
        }

        borrowing.ReturnDate = returnDate;
        borrowing.Status = "Returned";

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return ReturnResult.Success;
    }
}
