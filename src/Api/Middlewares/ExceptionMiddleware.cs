using System.Net;
using System.Text.Json;
using FluentValidation;
using Shared.Exceptions;

namespace Api.Middlewares;

public sealed class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(
        RequestDelegate next,
        ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            await HandleValidationExceptionAsync(context, ex);
        }
        catch (KeyNotFoundException ex)
        {
            context.Response.StatusCode = (int)HttpStatusCode.NotFound;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(new ErrorResponse(
                    context.Response.StatusCode,
                    ex.Message)));
        }
        catch (Exception ex)
        {
            await HandleGenericExceptionAsync(context, ex);
        }
    }

    private async Task HandleValidationExceptionAsync(
        HttpContext context,
        ValidationException exception)
    {
        context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
        context.Response.ContentType = "application/json";

        var errors = exception.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(
                g => g.Key,
                g => g.Select(e => e.ErrorMessage).ToArray());

        var response = new ValidationErrorResponse(
            context.Response.StatusCode,
            "Validation failed",
            errors);

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(response));
    }

    private async Task HandleGenericExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        _logger.LogError(exception, "Unhandled exception");

        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        context.Response.ContentType = "application/json";

        var response = new ErrorResponse(
            context.Response.StatusCode,
            "An unexpected error occurred");

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(response));
    }
}
