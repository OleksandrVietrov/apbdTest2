using System.ComponentModel.DataAnnotations;

namespace LibraryApi.Entities;

public class Book
{
    public int BookId { get; set; }

    [MaxLength(200)]
    public string Title { get; set; } = null!;

    [MaxLength(13)]
    public string Isbn { get; set; } = null!;

    public int PublishedYear { get; set; }

    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;

    public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
