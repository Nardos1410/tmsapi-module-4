using System.Diagnostics;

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
        // Generate correlation ID
        var correlationId = Guid.NewGuid().ToString("N")[..8];
        
        // Add header BEFORE calling next (while response hasn't started)
        context.Response.Headers["X-Correlation-Id"] = correlationId;
        
        var method = context.Request.Method;
        var path = context.Request.Path;
        
        // Log entry
        _logger.LogInformation("Request {Method} {Path} started with CorrelationId: {CorrelationId}", 
            method, path, correlationId);
        
        // Start timing
        var stopwatch = Stopwatch.StartNew();
        
        // Pass to next middleware
        await _next(context);
        
        // Stop timing
        stopwatch.Stop();
        
        // Log exit
        _logger.LogInformation("Request {Method} {Path} completed with StatusCode: {StatusCode}, ElapsedMs: {ElapsedMs}, CorrelationId: {CorrelationId}", 
            method, path, context.Response.StatusCode, stopwatch.ElapsedMilliseconds, correlationId);
    }
}