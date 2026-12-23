using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace OnlineStore.Api.Common;

/// <summary>
/// Перетворює доменні винятки на ProblemDetails: 400 ValidationProblem і 409 Conflict.
/// </summary>
public sealed class DomainExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        switch (exception)
        {
            case RequestValidationException validation:
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
                {
                    HttpContext = httpContext,
                    ProblemDetails = new ValidationProblemDetails(
                        new Dictionary<string, string[]>
                        {
                            [validation.Field] = [validation.Message]
                        })
                    {
                        Status = StatusCodes.Status400BadRequest
                    },
                    Exception = exception
                });

            case ConflictException conflict:
                httpContext.Response.StatusCode = StatusCodes.Status409Conflict;
                return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
                {
                    HttpContext = httpContext,
                    ProblemDetails = new ProblemDetails
                    {
                        Status = StatusCodes.Status409Conflict,
                        Title = "Conflict",
                        Detail = conflict.Message
                    },
                    Exception = exception
                });

            default:
                return false;
        }
    }
}
