using DafsidayWeather.Api.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace DafsidayWeather.Api.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
            catch (NotFoundException ex)
            {
                await WriteProblemAsync(context, StatusCodes.Status404NotFound, "Not Found", ex.Message);
            }
            catch (ExternalServiceException ex)
            {
                _logger.LogWarning(ex, "Weather provider error on {Path}", context.Request.Path);

                await WriteProblemAsync(context, StatusCodes.Status502BadGateway, "Bad Gateway", ex.Message);
            }
            catch (Exception ex)
            {
                // Detail error hanya masuk log, tidak dikirim ke client
                _logger.LogError(ex, "Unhandled exception on {Method} {Path}", context.Request.Method, context.Request.Path);

                await WriteProblemAsync(
                    context,
                    StatusCodes.Status500InternalServerError,
                    "Server Error",
                    "An unexpected error occurred.");
            }
        }

        private static async Task WriteProblemAsync(HttpContext context, int statusCode, string title, string detail)
        {
            if (context.Response.HasStarted)
            {
                return;
            }

            context.Response.StatusCode = statusCode;

            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail
            };

            await context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json");
        }
    }
}
