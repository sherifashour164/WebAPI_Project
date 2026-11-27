using Microsoft.AspNetCore.Mvc.Filters;

namespace WebAPI_Project.Filters
{
    /// <summary>
    /// Logs when an MVC action starts and when it finishes.
    /// </summary>
    /// <remarks>
    /// Demonstrates the synchronous <see cref="IActionFilter"/> hooks. Opt in per endpoint with
    /// <c>[ServiceFilter(typeof(ActionExecutionLoggingFilter))]</c>.
    /// </remarks>
    /// <param name="logger">Logger used for the before/after messages.</param>
    public class ActionExecutionLoggingFilter(ILogger<ActionExecutionLoggingFilter> logger) : IActionFilter
    {
        /// <summary>Runs before the action executes.</summary>
        /// <param name="context">The executing-action context.</param>
        public void OnActionExecuting(ActionExecutingContext context)
        {
            logger.LogInformation("Starting MVC action {ActionName}", context.ActionDescriptor.DisplayName);
        }

        /// <summary>Runs after the action has executed.</summary>
        /// <param name="context">The executed-action context, which carries any unhandled exception.</param>
        public void OnActionExecuted(ActionExecutedContext context)
        {
            var actionName = context.ActionDescriptor.DisplayName;

            if (context.Exception is not null && !context.ExceptionHandled)
            {
                logger.LogError(context.Exception, "MVC action {ActionName} failed", actionName);
                return;
            }

            logger.LogInformation("Finishing MVC action {ActionName}", actionName);
        }
    }
}
