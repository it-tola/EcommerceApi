namespace Exceptions;

public abstract class AppExceptions(string message, int statusCode, object? details = null) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
    public object? Details { get; } = details;
}

public sealed class BadRequestException(string message, object? details = null)
    : AppExceptions(message, StatusCodes.Status400BadRequest, details);

public sealed class UnauthorizedException(string message = "Unauthorized", object? details = null)
    : AppExceptions(message, StatusCodes.Status401Unauthorized, details);

public sealed class ForbiddenException(string message = "Forbidden", object? details = null)
    : AppExceptions(message, StatusCodes.Status403Forbidden, details);

public sealed class NotFoundException(string message, object? details = null)
    : AppExceptions(message, StatusCodes.Status404NotFound, details);

public sealed class ConflictException(string message, object? details = null)
    : AppExceptions(message, StatusCodes.Status409Conflict, details);