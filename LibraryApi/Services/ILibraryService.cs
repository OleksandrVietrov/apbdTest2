using LibraryApi.DTOs;

namespace LibraryApi.Services;

public interface ILibraryService
{
    Task<List<MemberDto>> GetMembersAsync(string? email);
    Task<ReturnResult> ReturnBorrowingAsync(int borrowingId, DateTime returnDate);
}

public enum ReturnResult
{
    Success,
    NotFound,
    AlreadyReturned,
    InvalidReturnDate
}
