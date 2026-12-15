
using System.Net;
using System.Text.Json;
using TodoPro.Api.Common.Responses;

namespace TodoPro.Api.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger)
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
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Unhandled exception occurred while processing {Path}",
                context.Request.Path
            );

            if (context.Response.HasStarted)
            {
                throw;
            }

            context.Response.Clear();
            context.Response.StatusCode =
                (int)HttpStatusCode.InternalServerError;

            context.Response.ContentType = "application/json";

            var response = new ApiResponse<object>
            {
                Status = false,
                Message = "An unexpected server error occurred.",
                Result = null
            };

            response.AddError(
                "INTERNAL_SERVER_ERROR",
                "Something went wrong. Please try again later."
            );

            response.Message = "An unexpected server error occurred.";

            await context.Response.WriteAsJsonAsync(response);
        }
    }
}
