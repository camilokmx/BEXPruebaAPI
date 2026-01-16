using BEXPrueba.Application.Exceptions;
using FluentValidation;
using System.Net;
using System.Text.Json;

namespace BEXPrueba.API.Middleware
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlingMiddleware> _logger;

        public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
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
                _logger.LogError(ex, "An error occurred:  {Message}", ex.Message);
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var statusCode = HttpStatusCode.InternalServerError;
            var errorResponse = new ErrorResponse
            {
                Message = "An internal server error occurred",
                Details = exception.Message
            };

            switch (exception)
            {
                case ValidationException validationException:
                    statusCode = HttpStatusCode.BadRequest;
                    errorResponse.Message = "Validation failed";
                    errorResponse.Errors = validationException.Errors
                        .Select(e => new ValidationError
                        {
                            PropertyName = e.PropertyName,
                            ErrorMessage = e.ErrorMessage
                        })
                        .ToList();
                    break;

                case NotFoundException:
                    statusCode = HttpStatusCode.NotFound;
                    errorResponse.Message = exception.Message;
                    errorResponse.Details = null;
                    break;

                case BusinessRuleException:
                    statusCode = HttpStatusCode.BadRequest;
                    errorResponse.Message = exception.Message;
                    errorResponse.Details = null;
                    break;

                case ArgumentException:
                    statusCode = HttpStatusCode.BadRequest;
                    errorResponse.Message = exception.Message;
                    errorResponse.Details = null;
                    break;
            }

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            var json = JsonSerializer.Serialize(errorResponse, options);
            return context.Response.WriteAsync(json);
        }
    }


    /// <summary>
    /// Modelo de respuesta de error estándar
    /// </summary>
    public class ErrorResponse
    {
        public string Message { get; set; } = string.Empty;
        public string? Details { get; set; }
        public List<ValidationError>? Errors { get; set; }
    }

    public class ValidationError
    {
        public string PropertyName { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
    }
}
