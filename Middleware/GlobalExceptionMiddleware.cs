using GreenCarWash.Exceptions;
using System.Net;
using System.Text.Json;

namespace GreenCarWash.Middleware
{
    /// <summary>
    /// Catches all unhandled exceptions and maps them to appropriate HTTP responses.
    /// Registered in Program.cs pipeline.
    /// </summary>
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next   = next;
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
                _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            var (statusCode, title, errors) = ex switch
            {
                ValidationException ve   => (HttpStatusCode.BadRequest,            "Validation Error",            ve.Errors),
                NotFoundException        => (HttpStatusCode.NotFound,              "Not Found",                   new[] { ex.Message }),
                ConflictException        => (HttpStatusCode.Conflict,              "Conflict",                    new[] { ex.Message }),
                UnauthorizedException    => (HttpStatusCode.Unauthorized,          "Unauthorized",                new[] { ex.Message }),
                BusinessRuleException    => (HttpStatusCode.BadRequest,            "Business Rule Violation",     new[] { ex.Message }),
                _                        => (HttpStatusCode.InternalServerError,   "Internal Server Error",       new[] { "An unexpected error occurred." })
            };

            context.Response.ContentType = "application/json";
            context.Response.StatusCode  = (int)statusCode;

            var response = new
            {
                title,
                status = (int)statusCode,
                errors
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}
