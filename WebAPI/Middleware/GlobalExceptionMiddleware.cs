using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;

namespace ElectiveCourses.WebApi.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Ресурс не найден");
                httpContext.Response.StatusCode = (int)HttpStatusCode.NotFound;
                httpContext.Response.ContentType = "application/json";
                var response = JsonSerializer.Serialize(new { message = ex.Message });
                await httpContext.Response.WriteAsync(response);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Попытка неавторизованного доступа");
                httpContext.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                httpContext.Response.ContentType = "application/json";
                var response = JsonSerializer.Serialize(new { message = ex.Message });
                await httpContext.Response.WriteAsync(response);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Некорректная операция");
                httpContext.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                httpContext.Response.ContentType = "application/json";
                var response = JsonSerializer.Serialize(new { message = ex.Message });
                await httpContext.Response.WriteAsync(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Внутренняя ошибка сервера");
                httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                httpContext.Response.ContentType = "application/json";
                var response = JsonSerializer.Serialize(new { message = "Произошла внутренняя ошибка сервера." });
                await httpContext.Response.WriteAsync(response);
            }
        }
    }
}