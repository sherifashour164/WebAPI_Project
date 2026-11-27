using Microsoft.AspNetCore.Mvc;

namespace WebAPI_Project.Errors
{
    /// <summary>
    /// Builds the <see cref="ProblemDetails"/> payload used for unhandled exceptions.
    /// </summary>
    /// <remarks>
    /// Keeps the middleware and the MVC filter returning the same shape, while keeping
    /// implementation details out of production responses. Full exception data belongs in
    /// the server logs, not the API payload.
    /// </remarks>
    public static class ExceptionProblemDetailsFactory
    {
        /// <summary>
        /// Creates a 500 problem-details payload for the supplied exception.
        /// </summary>
        /// <param name="exception">The exception that was thrown.</param>
        /// <param name="context">The current HTTP context, used for the request path and trace identifier.</param>
        /// <param name="environment">The hosting environment, which decides how much detail is exposed.</param>
        /// <returns>A problem-details payload ready to be written to the response.</returns>
        public static ProblemDetails Create(Exception exception, HttpContext context, IHostEnvironment environment)
        {
            var problem = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "An unexpected error occurred.",
                Detail = environment.IsDevelopment() ? exception.Message : "Please try again later.",
                Instance = context.Request.Path
            };

            problem.Extensions["traceId"] = context.TraceIdentifier;
            return problem;
        }
    }
}
