using Microsoft.AspNetCore.Http;
using System.Diagnostics;

namespace FinTrack.Api.Middlewares
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(
            RequestDelegate next,
            ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            try
            {
                _logger.LogInformation(
                    "Incoming Request: {Method} {Path}",
                    context.Request.Method,
                    context.Request.Path);

                await _next(context);

                stopwatch.Stop();

                _logger.LogInformation(
                    "Response Status Code: {StatusCode}",
                    context.Response.StatusCode);

                _logger.LogInformation(
                    "Request completed in {ElapsedMilliseconds} ms",
                    stopwatch.ElapsedMilliseconds);
            }
            catch (Exception ex)
            {
                stopwatch.Stop();

                _logger.LogError(ex,
                    "Request failed after {ElapsedMilliseconds} ms",
                    stopwatch.ElapsedMilliseconds);

                throw; // Better than throw ex;
            }
        }
    }
}