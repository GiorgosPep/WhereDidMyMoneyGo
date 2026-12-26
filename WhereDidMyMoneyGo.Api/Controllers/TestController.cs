using Microsoft.AspNetCore.Mvc;
using WhereDidMyMoneyGo.Api.Core.Exceptions;

namespace WhereDidMyMoneyGo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    [HttpGet("not-found")]
    public IActionResult TestNotFound()
        => throw new NotFoundException("Transaction", 42);

    [HttpGet("forbidden")]
    public IActionResult TestForbidden()
        => throw new ForbiddenException();

    [HttpGet("validation")]
    public IActionResult TestValidation()
        => throw new ValidationException("Email", "Το email δεν είναι έγκυρο.");

    [HttpGet("conflict")]
    public IActionResult TestConflict()
        => throw new ConflictException("Email already in use.");

    [HttpGet("unknown")]
    public IActionResult TestUnknown()
        => throw new InvalidOperationException("Κάτι απρόσμενο.");
}