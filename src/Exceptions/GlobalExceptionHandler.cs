using CustomeResponse;
using Microsoft.AspNetCore.Diagnostics;

namespace Exceptions;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var appException = exception as AppExceptions;
        var statusCode = appException?.StatusCode ?? StatusCodes.Status500InternalServerError;
        var message = appException?.Message ?? "An unexpected error occurred.";
        var details = appException?.Details;

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception occurred: {Message}", exception.Message);
        }
        else
        {
            logger.LogWarning("Application exception ({StatusCode}): {Message}", statusCode, message);
        }

        var response = ErrorResponse<object>.Fail(message, statusCode, details);

        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(response, cancellationToken);

        return true;
    }
}