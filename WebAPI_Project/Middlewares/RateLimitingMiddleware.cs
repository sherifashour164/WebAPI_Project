using Microsoft.AspNetCore.Mvc;
using System.Collections.Concurrent;

namespace WebAPI_Project.Middlewares
{
    /// <summary>
    /// A deliberately small fixed-window rate limiter, keyed by client IP address.
    /// </summary>
    /// <remarks>
    /// Written by hand to show how middleware can short-circuit a request. For a real service use
    /// the built-in limiter (<c>AddRateLimiter</c> / <c>UseRateLimiter</c>) with a distributed store,
    /// because the counters here live in this process only.
    /// </remarks>
    /// <param name="next">Delegate that invokes the next middleware in the pipeline.</param>
    /// <param name="logger">Logger used when a client is throttled.</param>
    public sealed class RateLimitingMiddleware(RequestDelegate next, ILogger<RateLimitingMiddleware> logger)
    {
        private const int MaxRequestsPerWindow = 15;
        private static readonly TimeSpan Window = TimeSpan.FromSeconds(10);

        // One window per client key. Static because middleware instances are long-lived.
        private static readonly ConcurrentDictionary<string, WindowState> Windows = new();

        /// <summary>Counts the request and short-circuits with 429 once the client is over the limit.</summary>
        /// <param name="context">The current HTTP context.</param>
        /// <returns>A task that completes when the request has been handled.</returns>
        public async Task InvokeAsync(HttpContext context)
        {
            var key = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            var now = DateTimeOffset.UtcNow;

            SweepIfLarge(now);

            var state = Windows.AddOrUpdate(
                key,
                _ => new WindowState(now, 1),
                (_, existing) => now - existing.WindowStart >= Window
                    ? new WindowState(now, 1)
                    : existing with { Count = existing.Count + 1 });

            if (state.Count <= MaxRequestsPerWindow)
            {
                await next(context);
                return;
            }

            var retryAfterSeconds = Math.Max(
                1,
                (int)Math.Ceiling((state.WindowStart + Window - now).TotalSeconds));

            logger.LogWarning(
                "Rate limit exceeded for {ClientIp}: {Count} requests in the current window",
                key,
                state.Count);

            var problem = new ProblemDetails
            {
                Status = StatusCodes.Status429TooManyRequests,
                Title = "Too many requests.",
                Detail = $"At most {MaxRequestsPerWindow} requests are allowed every {Window.TotalSeconds:0} seconds.",
                Instance = context.Request.Path
            };
            problem.Extensions["traceId"] = context.TraceIdentifier;
            problem.Extensions["retryAfterSeconds"] = retryAfterSeconds;

            context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            context.Response.Headers["Retry-After"] = retryAfterSeconds.ToString();

            await context.Response.WriteAsJsonAsync(
                problem,
                options: null,
                contentType: "application/problem+json",
                cancellationToken: context.RequestAborted);
        }

        // Keeps the dictionary from growing forever on a long-running process.
        private static void SweepIfLarge(DateTimeOffset now)
        {
            if (Windows.Count <= 10_000)
                return;

            foreach (var entry in Windows)
            {
                if (now - entry.Value.WindowStart >= Window)
                    Windows.TryRemove(entry.Key, out _);
            }
        }

        private readonly record struct WindowState(DateTimeOffset WindowStart, int Count);
    }
}
