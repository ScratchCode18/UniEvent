using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using UniEvent.Middleware;
using Xunit;

namespace UniEvent.Tests;

public class MiddlewareTests
{
    [Fact]
    public async Task RequestActivityMiddleware_ShouldExecuteBeforeNextDelegate()
    {
        var executionOrder = new List<string>();
        RequestDelegate next = ctx =>
        {
            executionOrder.Add("Controller");
            ctx.Response.StatusCode = StatusCodes.Status200OK;
            return Task.CompletedTask;
        };

        var middleware = new RequestActivityMiddleware(
            next,
            NullLogger<RequestActivityMiddleware>.Instance);

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Method = "GET";
        httpContext.Request.Path = "/";

        await middleware.InvokeAsync(httpContext);

        Assert.Single(executionOrder);
        Assert.Equal("Controller", executionOrder[0]);
        Assert.Equal(StatusCodes.Status200OK, httpContext.Response.StatusCode);
    }
}
