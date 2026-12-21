namespace WhereDidMyMoneyGo.Api.Core.Exceptions;

/// <summary>
/// Base για όλα τα αναμενόμενα σφάλματα της εφαρμογής.
/// Το StatusCode μεταφράζεται σε HTTP status από τον GlobalExceptionHandler.
/// </summary>
public abstract class AppException : Exception
{
    public int StatusCode { get; }

    protected AppException(string message, int statusCode) : base(message)
        => StatusCode = statusCode;
}