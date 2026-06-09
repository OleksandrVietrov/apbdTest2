namespace LibraryApi.DTOs;

public class MemberDto
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public List<BorrowingDto> Borrowings { get; set; } = new();
}

//////////////////////

public class BorrowingDto
{
    public int BorrowingId { get; set; }
    public BookDto Book { get; set; } = null!;
    public DateTime BorrowDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public string Status { get; set; } = null!;
}



public class BookDto
{
    public int BookId { get; set; }
    public string Title { get; set; } = null!;
    public string Isbn { get; set; } = null!;
    public int PublishedYear { get; set; }
    public AuthorDto Author { get; set; } = null!;
}

public class AuthorDto
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Country { get; set; } = null!;
}
