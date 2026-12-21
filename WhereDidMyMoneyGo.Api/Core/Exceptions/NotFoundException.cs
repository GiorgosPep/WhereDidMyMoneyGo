namespace WhereDidMyMoneyGo.Api.Core.Exceptions;

public class NotFoundException : AppException
{
    public NotFoundException(string resource, object key)
        : base($"Το αντικείμενο '{resource}' με Id '{key}' δε βρέθηκε.",
               StatusCodes.Status404NotFound)
    { }

    public NotFoundException(string message)
        : base(message, StatusCodes.Status404NotFound) { }
}