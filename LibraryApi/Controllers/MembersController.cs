using LibraryApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApi.Controllers;

[ApiController]
[Route("api/members")]
public class MembersController : ControllerBase
{
    private readonly ILibraryService _libraryService;

    public MembersController(ILibraryService libraryService)
    {
        _libraryService = libraryService;
    }


    
}

    