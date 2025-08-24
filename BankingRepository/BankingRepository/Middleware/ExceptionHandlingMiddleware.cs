using System.Net;
using System.Text.Json;
using BankingRepository.Domain.Exceptions;
using BankingRepository.Models.Responses;
using FluentValidation;

namespace BankingRepository.Middleware;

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
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unexpected error occurred");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = exception switch
        {
            AccountNotFoundException ex => new ApiResponse<object>
            {
                Success = false,
                Message = ex.Message,
                Errors = [ex.Message]
            },
            InsufficientFundsException ex => new ApiResponse<object>
            {
                Success = false,
                Message = "Insufficient funds",
                Errors = [ex.Message]
            },
            InvalidTransactionException ex => new ApiResponse<object>
            {
                Success = false,
                Message = "Invalid transaction",
                Errors = [ex.Message]
            },
            ValidationException ex => new ApiResponse<object>
            {
                Success = false,
                Message = "Validation failed",
                Errors = ex.Errors.Select(e => e.ErrorMessage).ToList()
            },
            ArgumentException ex => new ApiResponse<object>
            {
                Success = false,
                Message = "Invalid argument",
                Errors = [ex.Message]
            },
            _ => new ApiResponse<object>
            {
                Success = false,
                Message = "An internal server error occurred",
                Errors = ["Please try again later"]
            }
        };

        context.Response.StatusCode = exception switch
        {
            AccountNotFoundException => (int)HttpStatusCode.NotFound,
            InsufficientFundsException => (int)HttpStatusCode.BadRequest,
            InvalidTransactionException => (int)HttpStatusCode.BadRequest,
            ValidationException => (int)HttpStatusCode.BadRequest,
            ArgumentException => (int)HttpStatusCode.BadRequest,
            _ => (int)HttpStatusCode.InternalServerError
        };

        var jsonResponse = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(jsonResponse);
    }
}