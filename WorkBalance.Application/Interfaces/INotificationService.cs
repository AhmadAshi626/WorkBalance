using WorkBalance.Application.DTOs;

namespace WorkBalance.Application.Interfaces;

public interface INotificationService
{
    Task CreateNotificationAsync(int userId, string message);
    Task<List<NotificationDto>> GetUserNotificationsAsync(int userId);
    Task MarkAsReadAsync(int notificationId);
}
