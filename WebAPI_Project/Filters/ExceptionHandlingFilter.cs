using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using WebAPI_Project.Errors;

namespace WebAPI_Project.Filters
{
    /// <summary>
    /// Turns an unhandled exception inside an MVC action into a 500 problem-details response.
    /// </summary>
    /// <remarks>
    /// The filter runs before the exception reaches the middleware, so MVC endpoints keep their
    /// action-scoped logging. The middleware stays as the fallback for anything outside MVC.
    /// Apply it once per controller with <c>[ServiceFilter(typeof(ExceptionHandlingFilter))]</c>.
    /// </remarks>
    /// <param name="logger">Logger used to record the failure.</param>
    /// <param name="environment">The hosting environment, which decides how much detail is exposed.</param>
    public class ExceptionHandlingFilter(ILogger<ExceptionHandlingFilter> logger, IHostEnvironment environment) : IExceptionFilter
    {
        /// <summary>Handles the exception and writes a problem-details result.</summary>
        /// <param name="context">The exception context for the running action.</param>
        public void OnException(ExceptionContext context)
        {
            if (context.ExceptionHandled)
                return;

            logger.LogError(
                context.Exception,
                "Unhandled exception in MVC action {ActionName} for request {TraceId}",
                context.ActionDescriptor.DisplayName,
                context.HttpContext.TraceIdentifier);

            var problem = ExceptionProblemDetailsFactory.Create(context.Exception, context.HttpContext, environment);

            var result = new ObjectResult(problem)
            {
                StatusCode = StatusCodes.Status500InternalServerError
            };
            result.ContentTypes.Add("application/problem+json");

            context.Result = result;
            context.ExceptionHandled = true;
        }
    }
}
