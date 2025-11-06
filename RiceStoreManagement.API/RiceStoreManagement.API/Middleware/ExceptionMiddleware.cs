using System.Net;
using System.Text.Json;

namespace RiceStoreManagement.API.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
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
                await HandleExceptionAsync(context, ex, _logger);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception ex, ILogger logger)
        {
            context.Response.ContentType = "application/json";

            var statusCode = (int)HttpStatusCode.InternalServerError;
            string message = "An unexpected error occurred.";

            // Handle custom AppException
            if (ex is RiceStoreManagement.API.Exceptions.AppException appEx)
            {
                statusCode = appEx.StatusCode;
                message = appEx.Message;
            }

            // Log error
            logger.LogError(ex, $" {message} | {ex.Message}");

            var response = new
            {
                StatusCode = statusCode,
                Message = message,
                Details = ex.Message
            };

            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}
