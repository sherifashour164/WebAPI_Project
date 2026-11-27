using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace WebAPI_Project.Filters
{
    /// <summary>
    /// Measures how long an MVC action takes and logs it.
    /// </summary>
    /// <remarks>
    /// Demonstrates wrapping the asynchronous action delegate. Opt in per endpoint with
    /// <c>[ServiceFilter(typeof(ActionTimingFilter))]</c>.
    /// </remarks>
    /// <param name="logger">Logger used for the duration message.</param>
    public class ActionTimingFilter(ILogger<ActionTimingFilter> logger) : IAsyncActionFilter
    {
        /// <summary>Runs the action inside a stopwatch and logs the elapsed time.</summary>
        /// <param name="context">The executing-action context.</param>
        /// <param name="next">The delegate that invokes the next filter or the action itself.</param>
        /// <returns>A task that completes when the action has finished.</returns>
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var stopwatch = Stopwatch.StartNew();

            try
            {
                await next();
            }
            finally
            {
                stopwatch.Stop();
                logger.LogInformation(
                    "MVC action {ActionName} took {ElapsedMilliseconds} ms",
                    context.ActionDescriptor.DisplayName,
                    stopwatch.Elapsed.TotalMilliseconds);
            }
        }
    }
}
