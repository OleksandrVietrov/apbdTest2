using System.ComponentModel.DataAnnotations;

namespace LibraryApi.DTOs;

public class ReturnBorrowingDto
{
    [Required]
    public DateTime ReturnDate { get; set; }
}
