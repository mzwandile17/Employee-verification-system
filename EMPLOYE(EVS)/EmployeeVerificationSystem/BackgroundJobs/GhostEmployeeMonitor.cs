
using EmployeeVerificationSystem.Core.Entities;
using EmployeeVerificationSystemApplicationLayer.Services;
using EmployeeVerificationSystemCore.Entities;
using EmployeeVerificationSystemCore.Interfaces;
using Google.Cloud.Firestore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

// ============================================================
// GhostEmployeeMonitor
// Background service that monitors employees who have not started
// their application. Flags them as Ghost after 30 days of inactivity
// and sends admin notifications.
// ============================================================
public class GhostEmployeeMonitor : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory; // Used to create DI scopes for services
    private readonly ILogger<GhostEmployeeMonitor> _logger; // Logs important info and errors

    // --- Production thresholds (in days) ---
    private readonly double WarningThresholdDays = 20; // Send a warning after 20 days of inactivity
    private readonly double GhostThresholdDays = 30;   // Flag as ghost after 30 days

    // ==============================
    // Constructor
    // ==============================
    public GhostEmployeeMonitor(IServiceScopeFactory scopeFactory, ILogger<GhostEmployeeMonitor> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    // ==============================
    // ExecuteAsync
    // Main background loop
    // ==============================
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Ghost Employee Monitor started (production mode).");

        while (!stoppingToken.IsCancellationRequested) // Loop until service is stopped
        {
            try
            {
                // Create a scoped provider to resolve scoped services
                using var scope = _scopeFactory.CreateScope();

                // Resolve necessary services
                var employeeService = scope.ServiceProvider.GetRequiredService<EmployeeService>();
                var notificationRepository = scope.ServiceProvider.GetRequiredService<INotificationRepository>();
                var applicationRepository = scope.ServiceProvider.GetRequiredService<IApplicationRepository>();

                // Get all employees from Firestore
                var employees = await employeeService.GetAllAsync();

                // Only process employees who have not started their application
                foreach (var emp in employees.Where(e => e.Status == EmployeeStatus.NotStarted))
                {
                    var lastUpdate = emp.LastSyncedAt.ToDateTime(); // Convert Firestore Timestamp to DateTime
                    var daysInactive = (DateTime.UtcNow - lastUpdate).TotalDays;

                    // --- Send warning if inactivity exceeds WarningThresholdDays ---
                    if (daysInactive >= WarningThresholdDays && daysInactive < GhostThresholdDays)
                    {
                        await notificationRepository.CreateAsync(new Notification
                        {
                            EmployeeId = emp.EmployeeId,
                            AdminId = "System",
                            Message = $"Your application has been inactive for {WarningThresholdDays} days. Please start soon or you'll be marked as Ghost after {GhostThresholdDays} days.",
                            Type = "NotStartedWarning",
                            CreatedAt = Timestamp.FromDateTime(DateTime.UtcNow)
                        });

                        _logger.LogInformation($"Warning sent to employee {emp.EmployeeId} (inactive {daysInactive:F1} days)");
                    }

                    // --- Flag as Ghost if inactivity exceeds GhostThresholdDays ---
                    if (daysInactive >= GhostThresholdDays)
                    {
                        emp.Status = EmployeeStatus.Ghost; // Update employee status
                        await employeeService.UpdateAsync(emp); // Save employee update

                        // Update all applications for this employee to Ghost
                        var applications = await applicationRepository.GetAllAsync();
                        var empApps = applications.Where(a => a.EmployeeId == emp.EmployeeId);

                        foreach (var app in empApps)
                        {
                            app.Status = EmployeeStatus.Ghost; // Set app status
                            await applicationRepository.UpdateAsync(app); // Save application update
                        }

                        // Notify admin/system
                        await notificationRepository.CreateAsync(new Notification
                        {
                            EmployeeId = emp.EmployeeId,
                            AdminId = "System",
                            Message = $"You have been flagged as Ghost after {GhostThresholdDays} days of inactivity.",
                            Type = "GhostFlagged",
                            CreatedAt = Timestamp.FromDateTime(DateTime.UtcNow)
                        });

                        _logger.LogInformation($"Employee {emp.EmployeeId} flagged as Ghost after {daysInactive:F1} days of inactivity.");
                    }
                }
            }
            catch (Exception ex)
            {
                // Log any unexpected errors
                _logger.LogError($"Error in GhostEmployeeMonitor: {ex.Message}");
            }

            // --- Wait 24 hours before checking again in production ---
            await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
        }
    }
}


/*using EmployeeVerificationSystem.Core.Entities;
using EmployeeVerificationSystemApplicationLayer.Services;
using EmployeeVerificationSystemCore.Entities;
using EmployeeVerificationSystemCore.Interfaces;
using Google.Cloud.Firestore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

public class GhostEmployeeMonitor : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<GhostEmployeeMonitor> _logger;

    private readonly double WarningThresholdMinutes = 1;
    private readonly double GhostThresholdMinutes = 2;

    public GhostEmployeeMonitor(IServiceScopeFactory scopeFactory, ILogger<GhostEmployeeMonitor> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Ghost Employee Monitor started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var employeeService = scope.ServiceProvider.GetRequiredService<EmployeeService>();
                var notificationRepository = scope.ServiceProvider.GetRequiredService<INotificationRepository>();
                var applicationRepository = scope.ServiceProvider.GetRequiredService<IApplicationRepository>();

                var employees = await employeeService.GetAllAsync();

                foreach (var emp in employees.Where(e => e.Status == EmployeeStatus.NotStarted))
                {
                    var lastUpdate = emp.LastSyncedAt.ToDateTime();
                    var minutesInactive = (DateTime.UtcNow - lastUpdate).TotalMinutes;

                    // --- Send Warning ---
                    if (minutesInactive >= WarningThresholdMinutes && minutesInactive < GhostThresholdMinutes)
                    {
                        await notificationRepository.CreateAsync(new Notification
                        {
                            EmployeeId = emp.EmployeeId,
                            AdminId = "System",
                            Message = "Your application has been inactive for 2 minutes. Please start soon or you'll be marked as Ghost after 3 minutes.",
                            Type = "NotStartedWarning",
                            CreatedAt = Timestamp.FromDateTime(DateTime.UtcNow)
                        });

                        _logger.LogInformation($"Warning sent to employee {emp.EmployeeId}");
                    }

                    // --- Flag as Ghost ---
                    if (minutesInactive >= GhostThresholdMinutes)
                    {
                        emp.Status = EmployeeStatus.Ghost;
                        await employeeService.UpdateAsync(emp);

                        // Update all applications for this employee
                        var applications = await applicationRepository.GetAllAsync();
                        var empApps = applications.Where(a => a.EmployeeId == emp.EmployeeId);

                        foreach (var app in empApps)
                        {
                            app.Status = EmployeeStatus.Ghost;
                            await applicationRepository.UpdateAsync(app);
                        }

                        await notificationRepository.CreateAsync(new Notification
                        {
                            EmployeeId = emp.EmployeeId,
                            AdminId = "System",
                            Message = "You have been flagged as Ghost after 3 minutes of inactivity.",
                            Type = "GhostFlagged",
                            CreatedAt = Timestamp.FromDateTime(DateTime.UtcNow)
                        });

                        _logger.LogInformation($"Employee {emp.EmployeeId} flagged as Ghost.");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in GhostEmployeeMonitor: {ex.Message}");
            }

            // Wait 1 minute before next check
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }
}

*/