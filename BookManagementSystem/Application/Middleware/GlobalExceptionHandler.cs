using BookManagementSystem.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace BookManagementSystem.Application.Middleware
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;
        private readonly IHostEnvironment _environment;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger,
            IHostEnvironment environment)
        {
           _logger = logger;
           _environment = environment;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            _logger.LogError(exception, "An unhandled exception occurred");
            var problemDetails = new ProblemDetails
            {
                Status = GetStatusCodeForException(exception),
                Title = GetTitleForException(exception),
                Detail = GetDetailForException(exception),
                Instance = httpContext.Request.Path
            };

            if (_environment.IsDevelopment())
            {
                problemDetails.Extensions["StackTrace"] = exception.StackTrace;
            }

            httpContext.Response.StatusCode = problemDetails.Status.Value;
            httpContext.Response.ContentType = "application/problem+json";

            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
            return true;

        }

        private static int GetStatusCodeForException(Exception ex) => ex switch
        {
            NotFoundException => StatusCodes.Status404NotFound,
            BadRequestException => StatusCodes.Status400BadRequest,
            ConflictException => StatusCodes.Status409Conflict,
            DomainException => StatusCodes.Status400BadRequest,

            KeyNotFoundException => StatusCodes.Status404NotFound,
            BadHttpRequestException => StatusCodes.Status400BadRequest,
            UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
            ArgumentException => StatusCodes.Status400BadRequest,
            InvalidOperationException => StatusCodes.Status400BadRequest,

            _ => StatusCodes.Status500InternalServerError
        };

        private static string GetTitleForException(Exception ex) => ex switch
        {
            NotFoundException => "Resource Not Found",
            BadRequestException => "BadRequest",
            ConflictException => "Conflict",
            DomainException => "Invalid Business Rule",


            KeyNotFoundException => "Resource Not Found",
            BadHttpRequestException => "Bad Request",
            UnauthorizedAccessException => "UnAuthorized",
            ArgumentException => "Invalid Argument",
            InvalidOperationException => "Invalid Operation",

            _ => "Internal Server Error"
        };

        private string GetDetailForException(Exception ex)
        {
            if (!_environment.IsDevelopment() && GetStatusCodeForException(ex) == StatusCodes.Status500InternalServerError)
            {
                return "An unexpected error occurred. Please try again later.";
            }

            return ex.Message;
        }
    }
}
