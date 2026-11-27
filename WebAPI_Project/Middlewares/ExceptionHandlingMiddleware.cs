using WebAPI_Project.Errors;

namespace WebAPI_Project.Middlewares
{
    /// <summary>
    /// The broad exception boundary: catches anything that escapes MVC, other middleware or
    /// non-MVC endpoints and rewrites it as a 500 problem-details response.
    /// </summary>
    /// <param name="next">Delegate that invokes the next middleware in the pipeline.</param>
    /// <param name="logger">Logger used to record the failure.</param>
    /// <param name="environment">The hosting environment, which decides how much detail is exposed.</param>
    public sealed class ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        /// <summary>Invokes the rest of the pipeline, catching anything that escapes it.</summary>
        /// <param name="context">The current HTTP context.</param>
        /// <returns>A task that completes when the request has been handled.</returns>
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                if (context.Response.HasStarted)
                {
                    logger.LogError(
                        ex,
                        "Request {TraceId} failed after the response started; the response cannot be replaced",
                        context.TraceIdentifier);
                    throw;
                }

                logger.LogError(
                    ex,
                    "Unhandled exception while processing request {TraceId}",
                    context.TraceIdentifier);

                context.Response.Clear();
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                context.Response.Headers["X-Request-Id"] = context.TraceIdentifier;

                var problem = ExceptionProblemDetailsFactory.Create(ex, context, environment);

                await context.Response.WriteAsJsonAsync(
                    problem,
                    options: null,
                    contentType: "application/problem+json",
                    cancellationToken: context.RequestAborted);
            }
        }
    }
}
