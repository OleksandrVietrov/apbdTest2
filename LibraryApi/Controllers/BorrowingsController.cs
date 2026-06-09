using LibraryApi.DTOs;
using LibraryApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApi.Controllers;

[ApiController]
[Route("api/borrowings")]
public class BorrowingsController : ControllerBase
{
    private readonly ILibraryService _libraryService;

    public BorrowingsController(ILibraryService libraryService)
    {
        _libraryService = libraryService;
    }

    [HttpPut("{id}/return")]
    public async Task<IActionResult> ReturnBorrowing(int id, [FromBody] ReturnBorrowingDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _libraryService.ReturnBorrowingAsync(id, dto.ReturnDate);

        switch (result)
        {
            case ReturnResult.NotFound:
                return NotFound($"Borrowing with id {id} was not found.");
            case ReturnResult.AlreadyReturned:
                return BadRequest("This borrowing has already been returned.");
            case ReturnResult.InvalidReturnDate:
                return BadRequest("Return date cannot be earlier than the borrow date.");
            default:
                return Ok("Borrowing has been marked as returned.");
        }
    }
}
