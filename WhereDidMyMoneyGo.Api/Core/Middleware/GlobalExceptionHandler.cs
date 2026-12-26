using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WhereDidMyMoneyGo.Api.Core.Exceptions;

namespace WhereDidMyMoneyGo.Api.Core.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        => _logger = logger;

    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken cancellationToken)
    {
        // Γνωστά AppExceptions: expected flow, logάρονται σε Warning.
        // Άγνωστα exceptions: πιθανό bug, logάρονται σε Error με stack trace.
        if (exception is AppException appEx)
        {
            _logger.LogWarning(
                "Handled {ExceptionType} at {Path}: {Message}",
                appEx.GetType().Name,
                context.Request.Path,
                appEx.Message);
        }
        else
        {
            _logger.LogError(
                exception,
                "Unhandled exception at {Path}",
                context.Request.Path);
        }

        ProblemDetails problem = exception switch
        {
            ValidationException ve => new ValidationProblemDetails(ve.Errors)
            {
                Title = "Αποτυχία επικύρωσης",
                Status = ve.StatusCode,
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1"
            },
            AppException ae => new ProblemDetails
            {
                Title = ae.GetType().Name.Replace("Exception", string.Empty),
                Detail = ae.Message,
                Status = ae.StatusCode
            },
            _ => new ProblemDetails
            {
                Title = "Εσωτερικό σφάλμα",
                Detail = "Προέκυψε απρόσμενο σφάλμα. Παρακαλώ δοκιμάστε ξανά.",
                Status = StatusCodes.Status500InternalServerError
            }
        };

        problem.Instance = context.Request.Path;

        context.Response.StatusCode = problem.Status ?? StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/problem+json";

        await context.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }
}