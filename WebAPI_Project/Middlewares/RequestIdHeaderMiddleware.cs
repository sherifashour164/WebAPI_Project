namespace WebAPI_Project.Middlewares
{
    /// <summary>
    /// Adds the request's <see cref="HttpContext.TraceIdentifier"/> to the response as
    /// <c>X-Request-Id</c>, so a client can quote it when reporting a problem.
    /// </summary>
    /// <remarks>
    /// Implements <see cref="IMiddleware"/>, which means it is activated through DI for each
    /// request and can therefore take scoped services. Register the type in DI and add it with
    /// <c>app.UseMiddleware&lt;RequestIdHeaderMiddleware&gt;()</c>.
    /// </remarks>
    /// <param name="logger">Logger used for the debug message.</param>
    public sealed class RequestIdHeaderMiddleware(ILogger<RequestIdHeaderMiddleware> logger) : IMiddleware
    {
        /// <summary>Sets the header and continues the pipeline.</summary>
        /// <param name="context">The current HTTP context.</param>
        /// <param name="next">Delegate that invokes the next middleware in the pipeline.</param>
        /// <returns>A task that completes when the request has been handled.</returns>
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            var requestId = context.TraceIdentifier;

            context.Response.Headers["X-Request-Id"] = requestId;

            logger.LogDebug(
                "Assigned request ID {RequestId} to {Method} {Path}",
                requestId,
                context.Request.Method,
                context.Request.Path);

            await next(context);
        }
    }
}
