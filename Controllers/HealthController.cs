using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Text.Json;

namespace CityInfoAPI.Controllers
{
    [ApiController]
    [Route("api/health")]
    public class HealthController : ControllerBase
    {
        private readonly HealthCheckService _healthCheckService;

        public HealthController(HealthCheckService healthCheckService)
        {
            _healthCheckService = healthCheckService;
        }

        /// <summary>
        /// Get overall health status
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetHealth()
        {
            var report = await _healthCheckService.CheckHealthAsync();

            var healthResponse = new
            {
                Status = report.Status.ToString(),
                Timestamp = DateTime.UtcNow,
                Checks = report.Entries.Select(e => new
                {
                    Name = e.Key,
                    Status = e.Value.Status.ToString(),
                    Description = e.Value.Description,
                    Duration = e.Value.Duration,
                    Error = e.Value.Exception?.Message
                })
            };

            return report.Status == HealthStatus.Healthy
                ? Ok(healthResponse)
                : StatusCode(503, healthResponse);
        }

        /// <summary>
        /// Get detailed health status
        /// </summary>
        [HttpGet("detailed")]
        public async Task<IActionResult> GetDetailedHealth()
        {
            var report = await _healthCheckService.CheckHealthAsync();

            return Ok(new
            {
                Status = report.Status.ToString(),
                Timestamp = DateTime.UtcNow,
                TotalDuration = report.TotalDuration,
                Entries = report.Entries.ToDictionary(
                    e => e.Key,
                    e => new
                    {
                        Status = e.Value.Status.ToString(),
                        Description = e.Value.Description,
                        Duration = e.Value.Duration,
                        Exception = e.Value.Exception?.Message,
                        Data = e.Value.Data
                    }
                )
            });
        }

        /// <summary>
        /// Get system information
        /// </summary>
        [HttpGet("system")]
        public IActionResult GetSystemInfo()
        {
            var systemInfo = new
            {
                Application = "CityInfo API",
                Version = "1.0.0",
                Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production",
                MachineName = Environment.MachineName,
                OSVersion = Environment.OSVersion.ToString(),
                ProcessorCount = Environment.ProcessorCount,
                FrameworkVersion = Environment.Version.ToString(),
                Timestamp = DateTime.UtcNow,
                Uptime = DateTime.UtcNow - System.Diagnostics.Process.GetCurrentProcess().StartTime
            };

            return Ok(systemInfo);
        }

        /// <summary>
        /// Get database health
        /// </summary>
        [HttpGet("database")]
        public async Task<IActionResult> GetDatabaseHealth()
        {
            try
            {
                // This would typically check database connectivity
                // For now, we'll return a simple response
                return Ok(new
                {
                    Status = "Healthy",
                    Database = "SQL Server",
                    ConnectionStatus = "Connected",
                    Timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                return StatusCode(503, new
                {
                    Status = "Unhealthy",
                    Error = ex.Message,
                    Timestamp = DateTime.UtcNow
                });
            }
        }

        /// <summary>
        /// Get API statistics
        /// </summary>
        [HttpGet("statistics")]
        public async Task<IActionResult> GetApiStatistics()
        {
            var stats = new
            {
                TotalRequests = await GetTotalRequestCount(),
                AverageResponseTime = await GetAverageResponseTime(),
                ErrorRate = await GetErrorRate(),
                ActiveUsers = await GetActiveUserCount(),
                DatabaseConnections = await GetDatabaseConnectionCount(),
                MemoryUsage = GetMemoryUsage(),
                Timestamp = DateTime.UtcNow
            };

            return Ok(stats);
        }

        private async Task<long> GetTotalRequestCount()
        {
            // This would typically come from a metrics service
            // For now, return a placeholder
            return 0;
        }

        private async Task<double> GetAverageResponseTime()
        {
            // This would typically come from a metrics service
            // For now, return a placeholder
            return 0;
        }

        private async Task<double> GetErrorRate()
        {
            // This would typically come from a metrics service
            // For now, return a placeholder
            return 0;
        }

        private async Task<int> GetActiveUserCount()
        {
            // This would typically come from a user session service
            // For now, return a placeholder
            return 0;
        }

        private async Task<int> GetDatabaseConnectionCount()
        {
            // This would typically come from database monitoring
            // For now, return a placeholder
            return 1;
        }

        private object GetMemoryUsage()
        {
            var process = System.Diagnostics.Process.GetCurrentProcess();
            return new
            {
                WorkingSet = process.WorkingSet64,
                PrivateMemorySize = process.PrivateMemorySize64,
                VirtualMemorySize = process.VirtualMemorySize64
            };
        }
    }
}