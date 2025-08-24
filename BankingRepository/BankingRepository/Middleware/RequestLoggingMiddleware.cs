namespace BankingRepository.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var startTime = DateTime.UtcNow;

        _logger.LogInformation("Handling request: {Method} {Path}",
            context.Request.Method, context.Request.Path);

        await _next(context);

        var elapsedTime = DateTime.UtcNow - startTime;
        _logger.LogInformation("Request completed: {Method} {Path} {StatusCode} in {ElapsedMilliseconds}ms",
            context.Request.Method, context.Request.Path, context.Response.StatusCode, elapsedTime.TotalMilliseconds);
    }
}