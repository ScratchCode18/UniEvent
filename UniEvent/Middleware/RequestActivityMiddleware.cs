using System.Diagnostics;

namespace UniEvent.Middleware;

public class RequestActivityMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestActivityMiddleware> _logger;

    public RequestActivityMiddleware(
        RequestDelegate next,
        ILogger<RequestActivityMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var method = context.Request.Method;
        var path = context.Request.Path.Value ?? "/";
        var userName = context.User?.Identity?.IsAuthenticated == true
            ? context.User.Identity.Name
            : "Anonymous";

        _logger.LogInformation(
            "Handling {Method} {Path} for {User} before controller execution.",
            method,
            path,
            userName);

        context.Response.OnStarting(() =>
        {
            if (!context.Response.Headers.ContainsKey("X-UniEvent-Request-Time-Ms"))
            {
                context.Response.Headers["X-UniEvent-Request-Time-Ms"] =
                    stopwatch.ElapsedMilliseconds.ToString();
            }
            return Task.CompletedTask;
        });

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();
            _logger.LogInformation(
                "Completed {Method} {Path} with {StatusCode} in {ElapsedMs} ms.",
                method,
                path,
                context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds);
        }
    }
}
