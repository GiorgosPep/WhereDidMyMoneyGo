namespace WhereDidMyMoneyGo.Api.Core.Exceptions;

public class UnauthorizedException : AppException
{
    public UnauthorizedException(string message = "Απαιτείται σύνδεση.")
        : base(message, StatusCodes.Status401Unauthorized) { }
}