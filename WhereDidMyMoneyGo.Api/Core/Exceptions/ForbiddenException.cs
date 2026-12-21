namespace WhereDidMyMoneyGo.Api.Core.Exceptions;

public class ForbiddenException : AppException
{
    public ForbiddenException(string message = "Δεν έχετε δικαίωμα για αυτή την ενέργεια.")
        : base(message, StatusCodes.Status403Forbidden) { }
}