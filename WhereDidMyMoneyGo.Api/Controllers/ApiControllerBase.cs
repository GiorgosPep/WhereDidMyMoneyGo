using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WhereDidMyMoneyGo.Api.Core.Exceptions;
using WhereDidMyMoneyGo.Api.Core.Security;

namespace WhereDidMyMoneyGo.Api.Controllers;

[ApiController]
[Authorize]
public abstract class ApiControllerBase : ControllerBase
{
    /// <summary>
    /// Το User Id έρχεται από το claim 'uid' του JWT. Κανείς δεν μπορεί
    /// να το πλαστογραφήσει γιατί το token είναι υπογεγραμμένο.
    /// </summary>
    protected int GetUserId()
    {
        var raw = User.FindFirst(AppClaimTypes.UserId)?.Value;

        if (!int.TryParse(raw, out var userId))
            throw new UnauthorizedException("Μη έγκυρο ή ληγμένο token.");

        return userId;
    }
}