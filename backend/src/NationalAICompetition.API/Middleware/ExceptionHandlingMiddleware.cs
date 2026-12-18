using NationalAICompetition.Application.Common;

namespace NationalAICompetition.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (InvalidOperationException exception)
        {
            _logger.LogWarning(exception, "Request rejected");
            await WriteAsync(context, StatusCodes.Status400BadRequest, exception.Message);
        }
        catch (FileNotFoundException exception)
        {
            _logger.LogWarning(exception, "Stored file was not found");
            await WriteAsync(context, StatusCodes.Status404NotFound, "The requested file was not found.");
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unhandled exception");
            var message = _environment.IsDevelopment()
                ? exception.Message
                : "An unexpected error occurred.";
            await WriteAsync(context, StatusCodes.Status500InternalServerError, message);
        }
    }

    private static async Task WriteAsync(HttpContext context, int statusCode, string message)
    {
        if (context.Response.HasStarted)
            throw new InvalidOperationException("The response has already started.");

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(ApiResponse<object>.Fail(message));
    }
}
