using EmployeeVerificationSystem.Core.Entities;
using EmployeeVerificationSystemCore.Entities;
using EmployeeVerificationSystemCore.Interfaces;
using Google.Cloud.Firestore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EmployeeVerificationSystemInfrastructure.Repositories
{
    // =============================================================
    // NotificationRepository
    // =============================================================
    // Implements INotificationRepository using Firestore.
    // Provides methods to create, update, and fetch notifications.
    // =============================================================
    public class NotificationRepository : INotificationRepository
    {
        // =============================================================
        // DEPENDENCY INJECTION
        // =============================================================
        private readonly FirestoreDb _firestoreDb;
        private const string CollectionName = "notifications";

        // =============================================================
        // Constructor
        // =============================================================
        public NotificationRepository(FirestoreProvider provider)
        {
            _firestoreDb = provider?.EvsDb
                ?? throw new ArgumentNullException(nameof(provider), "Firestore provider cannot be null.");
        }

        // =============================================================
        // GetByIdAsync
        // =============================================================
        // Retrieves a notification by its unique ID
        // =============================================================
        public async Task<Notification> GetByIdAsync(string notificationId)
        {
            if (string.IsNullOrEmpty(notificationId))
                throw new ArgumentNullException(nameof(notificationId));

            try
            {
                var docRef = _firestoreDb.Collection(CollectionName).Document(notificationId);
                var snapshot = await docRef.GetSnapshotAsync();

                if (!snapshot.Exists) return null;

                var notification = snapshot.ConvertTo<Notification>();
                notification.AdminId = snapshot.Id;
                return notification;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching notification {notificationId}: {ex.Message}", ex);
            }
        }

        // =============================================================
        // CreateAsync
        // =============================================================
        // Creates a new notification in Firestore
        // =============================================================
        public async Task CreateAsync(Notification notification)
        {
            if (notification == null)
                throw new ArgumentNullException(nameof(notification));

            try
            {
                var docRef = _firestoreDb.Collection(CollectionName).Document();
                notification.AdminId = docRef.Id;
                await docRef.SetAsync(notification);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating notification: {ex.Message}", ex);
            }
        }

        // =============================================================
        // UpdateAsync
        // =============================================================
        // Updates an existing notification (e.g., mark as read)
        // =============================================================
        public async Task UpdateAsync(Notification notification)
        {
            if (notification == null)
                throw new ArgumentNullException(nameof(notification));

            if (string.IsNullOrEmpty(notification.AdminId))
                throw new ArgumentException("Notification ID cannot be null or empty.");

            try
            {
                var docRef = _firestoreDb.Collection(CollectionName).Document(notification.AdminId);
                await docRef.SetAsync(notification, SetOptions.Overwrite);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating notification {notification.AdminId}: {ex.Message}", ex);
            }
        }

        // =============================================================
        // GetByEmployeeIdAsync
        // =============================================================
        // Retrieves all notifications for a specific employee
        // =============================================================
        public async Task<List<Notification>> GetByEmployeeIdAsync(string employeeId)
        {
            if (string.IsNullOrEmpty(employeeId))
                throw new ArgumentNullException(nameof(employeeId));

            try
            {
                var query = _firestoreDb.Collection(CollectionName)
                                        .WhereEqualTo("EmployeeId", employeeId);

                var snapshot = await query.GetSnapshotAsync();

                return snapshot.Documents.Select(doc =>
                {
                    var n = doc.ConvertTo<Notification>();
                    n.AdminId = doc.Id;
                    return n;
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching notifications for employee {employeeId}: {ex.Message}", ex);
            }
        }

        // =============================================================
        // GetUnreadByEmployeeIdAsync
        // =============================================================
        // Retrieves unread notifications for a specific employee
        // =============================================================
        public async Task<List<Notification>> GetUnreadByEmployeeIdAsync(string employeeId)
        {
            if (string.IsNullOrEmpty(employeeId))
                throw new ArgumentNullException(nameof(employeeId));

            try
            {
                var query = _firestoreDb.Collection(CollectionName)
                                        .WhereEqualTo("EmployeeId", employeeId)
                                        .WhereEqualTo("IsRead", false);

                var snapshot = await query.GetSnapshotAsync();

                return snapshot.Documents.Select(doc =>
                {
                    var n = doc.ConvertTo<Notification>();
                    n.AdminId = doc.Id;
                    return n;
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching unread notifications for employee {employeeId}: {ex.Message}", ex);
            }
        }
    }
}
