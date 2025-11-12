using EmployeeVerificationSystemApplicationLayer.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace EmployeeVerificationSystemWeb.BackgroundJobs
{
    // ============================================================
    // FirestoreCleanupJob
    // Background service to clean up Firestore collections periodically.
    // Key points:
    // - Runs continuously while the app is alive.
    // - Checks if cleanup is required before executing.
    // - Waits 24 hours between runs to prevent frequent operations.
    // - Logs info and errors for monitoring.
    // ============================================================
    public class FirestoreCleanupJob : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider; // Needed to create DI scopes
        private readonly ILogger<FirestoreCleanupJob> _logger; // Logs info and errors

        // ==============================
        // Constructor
        // ==============================
        public FirestoreCleanupJob(IServiceProvider serviceProvider, ILogger<FirestoreCleanupJob> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        // ==============================
        // ExecuteAsync
        // Main method that runs in the background
        // ==============================
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("FirestoreCleanupJob started.");

            while (!stoppingToken.IsCancellationRequested) // Run until the service is stopped
            {
                try
                {
                    // Create a scoped provider to resolve scoped services
                    using var scope = _serviceProvider.CreateScope();
                    var maintenanceService = scope.ServiceProvider.GetRequiredService<MaintenanceService>();

                    // Check if cleanup should run (based on your rules)
                    if (await maintenanceService.ShouldRunCleanupAsync())
                    {
                        await maintenanceService.ClearCollectionsAsync(); // Execute cleanup
                        _logger.LogInformation("Firestore cleanup completed successfully!");
                    }
                }
                catch (Exception ex)
                {
                    // Log any errors that occur during cleanup
                    _logger.LogError(ex, "Error during Firestore cleanup.");
                }

                // Wait 24 hours before the next cleanup check to reduce load
                await Task.Delay(TimeSpan.FromDays(1), stoppingToken);
            }
        }
    }
}
