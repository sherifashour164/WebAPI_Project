using System.Diagnostics;

namespace WebAPI_Project.Middlewares
{
    /// <summary>
    /// Measures how long each HTTP request takes and logs the outcome.
    /// </summary>
    /// <remarks>
    /// Conventional middleware: constructed once with the next delegate and exposing
    /// <c>InvokeAsync</c>. Instances are long-lived, so constructor dependencies must be safe for
    /// that lifetime (a logger, not a scoped <c>DbContext</c>).
    /// </remarks>
    /// <param name="next">Delegate that invokes the next middleware in the pipeline.</param>
    /// <param name="logger">Logger used to record durations and failures.</param>
    public sealed class RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
    {
        /// <summary>Runs the pipeline inside a stopwatch and logs the elapsed time.</summary>
        /// <param name="context">The current HTTP context.</param>
        /// <returns>A task that completes when the request has been handled.</returns>
        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception? failure = null;

            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                failure = ex;
                throw;
            }
            finally
            {
                stopwatch.Stop();

                if (failure is null)
                {
                    logger.LogInformation(
                        "HTTP {Method} {Path} returned {StatusCode} in {ElapsedMilliseconds} ms",
                        context.Request.Method,
                        context.Request.Path,
                        context.Response.StatusCode,
                        stopwatch.Elapsed.TotalMilliseconds);
                }
                else
                {
                    logger.LogError(
                        failure,
                        "HTTP {Method} {Path} failed after {ElapsedMilliseconds} ms",
                        context.Request.Method,
                        context.Request.Path,
                        stopwatch.Elapsed.TotalMilliseconds);
                }
            }
        }
    }
}
