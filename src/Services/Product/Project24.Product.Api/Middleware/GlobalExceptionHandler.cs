
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Project24.Product.Application.Common.Exceptions;
using Project24.Product.Domain.Exceptions;

namespace Project24.Product.Api.Middleware;

public sealed class GlobalExceptionHandler
    : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title) = exception switch
        {
            ProductNotFoundException =>
                (StatusCodes.Status404NotFound,
                 "Product not found"),

            DuplicateSkuException =>
                (StatusCodes.Status409Conflict,
                 "Duplicate SKU"),

            RequestValidationException =>
                (StatusCodes.Status400BadRequest,
                 "Request validation failed"),

            DomainException =>
                (StatusCodes.Status400BadRequest,
                 "Domain validation failed"),

            _ =>
                (StatusCodes.Status500InternalServerError,
                 "Internal server error")
        };

        if (statusCode >= 500)
        {
            _logger.LogError(
                exception,
                "Unexpected error. TraceId: {TraceId}",
                httpContext.TraceIdentifier);
        }
        else
        {
            _logger.LogWarning(
                "Request failed. StatusCode: {StatusCode}, TraceId: {TraceId}",
                statusCode,
                httpContext.TraceIdentifier);
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = statusCode >= 500
                ? "An unexpected error occurred."
                : exception.Message,
            Instance = httpContext.Request.Path.Value
        };

        problemDetails.Extensions["traceId"] =
            httpContext.TraceIdentifier;

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(
            problemDetails,
            options: null,
            contentType: "application/problem+json",
            cancellationToken: cancellationToken);

        return true;
    }
}
