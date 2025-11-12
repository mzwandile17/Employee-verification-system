using EmployeeVerificationSystem.Core.Entities;
using EmployeeVerificationSystemCore.Interfaces;
using Google.Cloud.Firestore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeVerificationSystemApplication.Services
{
    // =============================================================
    // NotificationService
    // =============================================================
    // Handles business logic for notifications:
    // - Sending notifications to employees
    // - Marking notifications as read
    // - Retrieving all or unread notifications
    // =============================================================
    public class NotificationService
    {
        private readonly INotificationRepository _notificationRepository; // Repository for notifications

        // =============================================================
        // Constructor
        // =============================================================
        // Injects INotificationRepository dependency
        // =============================================================
        public NotificationService(INotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository ?? throw new ArgumentNullException(nameof(notificationRepository));
        }

        // =============================================================
        // SendNotificationAsync
        // =============================================================
        // Sends a notification to a specific employee
        // =============================================================
        public async Task SendNotificationAsync(string employeeId, string adminId, string message, string type)
        {
            // Validate parameters
            if (string.IsNullOrEmpty(employeeId)) throw new ArgumentNullException(nameof(employeeId));
            if (string.IsNullOrEmpty(adminId)) throw new ArgumentNullException(nameof(adminId));
            if (string.IsNullOrEmpty(message)) throw new ArgumentNullException(nameof(message));
            if (string.IsNullOrEmpty(type)) throw new ArgumentNullException(nameof(type));

            // Build notification object
            var notification = new Notification
            {
                EmployeeId = employeeId,
                AdminId = adminId,
                Message = message,
                Type = type,
                CreatedAt = Timestamp.FromDateTime(DateTime.UtcNow),
                IsRead = false
            };

            // Save notification in repository
            await _notificationRepository.CreateAsync(notification);
        }

        // =============================================================
        // MarkAsReadAsync
        // =============================================================
        // Marks a specific notification as read
        // =============================================================
        public async Task MarkAsReadAsync(string notificationId)
        {
            // Fetch notification by ID
            var notification = await _notificationRepository.GetByIdAsync(notificationId);
            if (notification == null) throw new Exception("Notification not found");

            // Update status and save
            notification.IsRead = true;
            await _notificationRepository.UpdateAsync(notification);
        }

        // =============================================================
        // GetNotificationsForEmployeeAsync
        // =============================================================
        // Retrieves all notifications for a specific employee
        // =============================================================
        public async Task<List<Notification>> GetNotificationsForEmployeeAsync(string employeeId)
        {
            return await _notificationRepository.GetByEmployeeIdAsync(employeeId);
        }

        // =============================================================
        // GetUnreadNotificationsForEmployeeAsync
        // =============================================================
        // Retrieves only unread notifications for a specific employee
        // =============================================================
        public async Task<List<Notification>> GetUnreadNotificationsForEmployeeAsync(string employeeId)
        {
            return await _notificationRepository.GetUnreadByEmployeeIdAsync(employeeId);
        }
    }
}
