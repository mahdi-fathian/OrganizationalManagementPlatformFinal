using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Serilog.Context;

namespace CityInfoAPI.Middleware
{
    public class RequestResponseLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestResponseLoggingMiddleware> _logger;

        public RequestResponseLoggingMiddleware(RequestDelegate next, ILogger<RequestResponseLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            // Log request
            _logger.LogInformation("HTTP {Method} {Path} started", context.Request.Method, context.Request.Path);

            // Log request body for non-GET requests
            if (context.Request.Method != "GET" && context.Request.ContentLength > 0)
            {
                context.Request.EnableBuffering();
                using var reader = new StreamReader(context.Request.Body, leaveOpen: true);
                var body = await reader.ReadToEndAsync();
                context.Request.Body.Position = 0;

                _logger.LogDebug("Request Body: {Body}", body.Length > 1000 ? body.Substring(0, 1000) + "..." : body);
            }

            // Capture response
            var originalResponseBody = context.Response.Body;
            using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            try
            {
                await _next(context);

                stopwatch.Stop();

                // Log response
                responseBody.Position = 0;
                var responseText = await new StreamReader(responseBody).ReadToEndAsync();
                responseBody.Position = 0;
                await responseBody.CopyToAsync(originalResponseBody);

                _logger.LogInformation("HTTP {Method} {Path} completed with {StatusCode} in {Elapsed}ms",
                    context.Request.Method, context.Request.Path, context.Response.StatusCode, stopwatch.ElapsedMilliseconds);

                // Log response body for errors or debugging
                if (context.Response.StatusCode >= 400 || _logger.IsEnabled(LogLevel.Debug))
                {
                    _logger.LogDebug("Response Body: {Response}", responseText.Length > 1000 ? responseText.Substring(0, 1000) + "..." : responseText);
                }
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "HTTP {Method} {Path} failed after {Elapsed}ms", context.Request.Method, context.Request.Path, stopwatch.ElapsedMilliseconds);
                throw;
            }
        }
    }
}