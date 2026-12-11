using System.Diagnostics;
using FluentValidation;
using TicketDesk.Domain.Exceptions;

namespace TicketDesk.Api.Middleware;

/// <summary>
/// Catches exceptions from the request pipeline and converts them into consistent JSON error responses.
/// </summary>
// Registered as the outermost middleware so it also catches failures thrown by downstream middleware.
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    /// <summary>
    /// Initializes a new instance of the ExceptionHandlingMiddleware class.
    /// </summary>
    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>
    /// Executes the next middleware and handles any exception it throws.
    /// </summary>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        // Prefer the ambient activity id so errors correlate with tracing; fall back to ASP.NET's id.
        var traceId = Activity.Current?.Id ?? context.TraceIdentifier;

        // Map exception types to the HTTP status code clients should receive.
        switch (ex)
        {
            case ValidationException validationException:
            {
                var errors = new Dictionary<string, string[]>();
                foreach (var group in validationException.Errors.GroupBy(e => e.PropertyName))
                {
                    // Command validators wrap payloads as "request.email" -> expose "email" to clients.
                    var field = group.Key.StartsWith("request.", StringComparison.OrdinalIgnoreCase)
                        ? group.Key["request.".Length..]
                        : group.Key;
                    errors[field] = group.Select(e => e.ErrorMessage).ToArray();
                }

                _logger.LogWarning("Validation failed for {Method} {Path}: {Errors}",
                    context.Request.Method, context.Request.Path, string.Join("; ", errors.SelectMany(e => e.Value)));

                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsJsonAsync(new
                {
                    message = "Validation failed.",
                    errors,
                    traceId
                });
                break;
            }

            case DomainException domainException:
                await WriteErrorAsync(context, StatusCodes.Status400BadRequest, domainException.Message, traceId, logWarning: true);
                break;

            case ConflictException conflictException:
                await WriteErrorAsync(context, StatusCodes.Status409Conflict, conflictException.Message, traceId, logWarning: true);
                break;

            case UnauthorizedAccessException unauthorizedException:
                await WriteErrorAsync(context, StatusCodes.Status401Unauthorized, unauthorizedException.Message, traceId, logWarning: true);
                break;

            case ForbiddenException forbiddenException:
                await WriteErrorAsync(context, StatusCodes.Status403Forbidden, forbiddenException.Message, traceId, logWarning: true);
                break;

            case KeyNotFoundException notFoundException:
                await WriteErrorAsync(context, StatusCodes.Status404NotFound, notFoundException.Message, traceId, logWarning: true);
                break;

            case InvalidOperationException invalidOperationException:
                await WriteErrorAsync(context, StatusCodes.Status400BadRequest, invalidOperationException.Message, traceId, logWarning: true);
                break;

            case ArgumentException argumentException:
                await WriteErrorAsync(context, StatusCodes.Status400BadRequest, argumentException.Message, traceId, logWarning: true);
                break;

            default:
                _logger.LogError(ex, "Unhandled exception for {Method} {Path} (TraceId: {TraceId})",
                    context.Request.Method, context.Request.Path, traceId);
                await WriteErrorAsync(context, StatusCodes.Status500InternalServerError,
                    "An unexpected error occurred.", traceId, logWarning: false);
                break;
        }
    }

    private async Task WriteErrorAsync(
        HttpContext context,
        int statusCode,
        string message,
        string traceId,
        bool logWarning)
    {
        if (logWarning)
            _logger.LogWarning("Request {Method} {Path} failed with {StatusCode}: {Message}",
                context.Request.Method, context.Request.Path, statusCode, message);

        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(new { message, traceId });
    }
}
