using System.Net;
using System.Text.Json;

namespace BugTrackingSystem.API.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;
        private readonly IWebHostEnvironment _environment;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger, IWebHostEnvironment environment)
        {
            _next = next;
            _logger = logger;
            _environment = environment;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred");
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            var response = exception switch
            {
                ArgumentException => CreateErrorResponse(context, HttpStatusCode.BadRequest, "Invalid argument provided", GetExceptionDetails(exception)),
                UnauthorizedAccessException => CreateErrorResponse(context, HttpStatusCode.Unauthorized, "Unauthorized access", "You are not authorized to perform this action"),
                KeyNotFoundException => CreateErrorResponse(context, HttpStatusCode.NotFound, "Resource not found", GetExceptionDetails(exception)),
                InvalidOperationException => CreateErrorResponse(context, HttpStatusCode.BadRequest, "Invalid operation", GetExceptionDetails(exception)),
                _ => CreateErrorResponse(context, HttpStatusCode.InternalServerError, "An internal server error occurred", "Something went wrong. Please try again later.")
            };

            await context.Response.WriteAsync(response);
        }

        private string GetExceptionDetails(Exception exception)
        {
            // Only expose exception details in development environment
            return _environment.IsDevelopment() ? exception.Message : "An error occurred while processing your request.";
        }

        private static string CreateErrorResponse(HttpContext context, HttpStatusCode statusCode, string message, string details)
        {
            context.Response.StatusCode = (int)statusCode;

            var errorResponse = new
            {
                status = statusCode,
                message = message,
                details = details,
                timestamp = DateTime.UtcNow,
                path = context.Request.Path
            };

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            return JsonSerializer.Serialize(errorResponse, options);
        }
    }
}
