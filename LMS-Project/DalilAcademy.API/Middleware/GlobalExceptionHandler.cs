using DalilAcademy.Core.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace DalilAcademy.API.Middleware;

public class GlobalExceptionHandler(
    IProblemDetailsService problemDetails,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken ct)
    {
        var (status, title) = exception switch
        {
            ValidationException => (StatusCodes.Status400BadRequest, "Validation failed"),
            InvalidException => (StatusCodes.Status400BadRequest, "Invalid request"),
            PaymentFailedException => (StatusCodes.Status400BadRequest, "Payment failed"),
            NotFoundException => (StatusCodes.Status404NotFound, "Resource not found"),
            ConflictException => (StatusCodes.Status409Conflict, "Conflict"),
            System.Net.Http.HttpRequestException
                                   => (StatusCodes.Status503ServiceUnavailable, "Payment provider unavailable"),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred")
        };

        // 500s are logged and never leak details to the client
        if (status == StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Unhandled exception");
        else if (status == StatusCodes.Status503ServiceUnavailable)
            logger.LogWarning(exception, "Payment provider unreachable");

        context.Response.StatusCode = status;

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = exception switch
            {
                InvalidException or NotFoundException or ConflictException or PaymentFailedException
                    => exception.Message,
                System.Net.Http.HttpRequestException
                    => "The payment provider could not be reached. Please try again later.",
                _ => null
            }
        };

        if (exception is ValidationException ve)
        {
            problem.Extensions["errors"] = ve.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray());
        }

        return await problemDetails.TryWriteAsync(new()
        {
            HttpContext = context,
            ProblemDetails = problem,
            Exception = exception
        });
    }
}