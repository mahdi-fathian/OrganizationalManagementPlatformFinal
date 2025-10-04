using System.Security.Claims;
using System.Text.Json;
using CityInfoAPI.Data;
using CityInfoAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace CityInfoAPI.Middleware
{
    public class AuditLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<AuditLoggingMiddleware> _logger;
        private readonly IServiceProvider _serviceProvider;

        public AuditLoggingMiddleware(RequestDelegate next, ILogger<AuditLoggingMiddleware> logger, IServiceProvider serviceProvider)
        {
            _next = next;
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Only log API requests
            if (context.Request.Path.StartsWithSegments("/api") && !context.Request.Path.StartsWithSegments("/api/auth/login"))
            {
                await LogAuditAsync(context);
            }

            await _next(context);
        }

        private async Task LogAuditAsync(HttpContext context)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<CityInfoContext>();

                var userId = "Anonymous";
                var userName = "Anonymous";
                var roles = new List<string>();

                if (context.User.Identity?.IsAuthenticated == true)
                {
                    userId = context.User.FindFirst("user_id")?.Value ?? context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "Unknown";
                    userName = context.User.FindFirst(ClaimTypes.Name)?.Value ?? context.User.Identity.Name ?? "Unknown";
                    roles = context.User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
                }

                var auditLog = new AuditLog
                {
                    Action = GetActionFromMethod(context.Request.Method),
                    EntityName = GetEntityNameFromPath(context.Request.Path),
                    EntityId = ExtractEntityIdFromPath(context.Request.Path),
                    Description = $"{context.Request.Method} {context.Request.Path}",
                    UserId = userId,
                    UserName = userName,
                    IpAddress = GetClientIpAddress(context),
                    UserAgent = context.Request.Headers["User-Agent"].ToString(),
                    Module = GetModuleFromPath(context.Request.Path),
                    Controller = GetControllerFromPath(context.Request.Path),
                    ActionMethod = context.Request.Method,
                    IsSuccess = true,
                    CreatedAt = DateTime.UtcNow
                };

                // Log request body for POST/PUT requests
                if (context.Request.Method == "POST" || context.Request.Method == "PUT")
                {
                    context.Request.EnableBuffering();
                    using var reader = new StreamReader(context.Request.Body, leaveOpen: true);
                    var body = await reader.ReadToEndAsync();
                    context.Request.Body.Position = 0;

                    if (!string.IsNullOrEmpty(body) && body.Length < 1000)
                    {
                        auditLog.NewValues = body;
                    }
                }

                dbContext.AuditLogs.Add(auditLog);
                await dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to log audit information");
            }
        }

        private AuditAction GetActionFromMethod(string method)
        {
            return method switch
            {
                "GET" => AuditAction.View,
                "POST" => AuditAction.Create,
                "PUT" => AuditAction.Update,
                "PATCH" => AuditAction.Update,
                "DELETE" => AuditAction.Delete,
                _ => AuditAction.Other
            };
        }

        private string GetEntityNameFromPath(string path)
        {
            var segments = path.Trim('/').Split('/');
            if (segments.Length >= 2)
            {
                return segments[1].ToLower();
            }
            return "unknown";
        }

        private int? ExtractEntityIdFromPath(string path)
        {
            var segments = path.Trim('/').Split('/');
            if (segments.Length >= 3 && int.TryParse(segments[2], out var id))
            {
                return id;
            }
            return null;
        }

        private string GetModuleFromPath(string path)
        {
            var entityName = GetEntityNameFromPath(path);
            return entityName switch
            {
                "auth" => "Authentication",
                "users" => "User Management",
                "companies" => "Company Management",
                "products" => "Product Management",
                "orders" => "Order Management",
                "customers" => "Customer Management",
                "departments" => "Department Management",
                "cities" => "City Information",
                _ => "General"
            };
        }

        private string GetControllerFromPath(string path)
        {
            var segments = path.Trim('/').Split('/');
            return segments.Length >= 2 ? segments[1] : "unknown";
        }

        private string GetClientIpAddress(HttpContext context)
        {
            // Check for forwarded IP headers
            var forwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(forwardedFor))
            {
                return forwardedFor.Split(',').First().Trim();
            }

            var realIp = context.Request.Headers["X-Real-IP"].FirstOrDefault();
            if (!string.IsNullOrEmpty(realIp))
            {
                return realIp;
            }

            return context.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        }
    }
}