using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SafeDrive.Core.Exceptions;

namespace SafeDrive.Api.Middleware
{

    public class GlobalExceptionHandler(IProblemDetailsService problemDetails, ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync( HttpContext context, Exception exception, CancellationToken ct)
        {
            var (status, title) = exception switch
            {
                ValidationException => (StatusCodes.Status400BadRequest, "Validation failed"),
                AppExceptions.BadRequestException => (StatusCodes.Status400BadRequest, "Bad request"),   //409 => 400 in fail current pass
                InvalidFileException => (StatusCodes.Status400BadRequest, "Invalid file"),
                UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Unauthorized"),
                KeyNotFoundException => (StatusCodes.Status404NotFound, "Not found"),
                AppExceptions.ConflictException => (StatusCodes.Status409Conflict, "Conflict"),
                _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred"),
            };

            if (status == StatusCodes.Status500InternalServerError)
                logger.LogError(exception, "Unhandled exception");

            context.Response.StatusCode = status;

            var problem = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = exception is AppExceptions.ConflictException
                    or AppExceptions.BadRequestException
                    or InvalidFileException
                    or KeyNotFoundException
                    or UnauthorizedAccessException
                    ? exception.Message
                    : null
            };

            if (exception is ValidationException ve)
            {
                problem.Extensions["errors"] = ve.Errors
                    .Select(e => new { e.PropertyName, e.ErrorMessage });
            }

            return await problemDetails.TryWriteAsync(new()
            {
                HttpContext = context,
                ProblemDetails = problem,
                Exception = exception
            });
        }
    }
}