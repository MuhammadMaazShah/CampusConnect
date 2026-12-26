using CampusConnect.Data;
using CampusConnect.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusConnect.Services;

public interface INotificationService
{
    Task NotifyAsync(int userId, string message, string? url = null);
    Task NotifyAdminsAsync(string message, string? url = null);
}

/// <summary>Creates in-app notifications (shown in the bell icon and the Notifications page).</summary>
public class NotificationService : INotificationService
{
    private readonly AppDbContext _db;

    public NotificationService(AppDbContext db) => _db = db;

    public async Task NotifyAsync(int userId, string message, string? url = null)
    {
        _db.Notifications.Add(new Notification
        {
            UserId = userId,
            Message = message.Length > 300 ? message[..300] : message,
            Url = url
        });
        await _db.SaveChangesAsync();
    }

    public async Task NotifyAdminsAsync(string message, string? url = null)
    {
        var adminIds = await _db.Users
            .Where(u => u.Role == Roles.Admin && u.IsActive && u.Email.ToLower() == Roles.AdminEmail)
            .Select(u => u.Id)
            .ToListAsync();

        foreach (var id in adminIds)
        {
            _db.Notifications.Add(new Notification
            {
                UserId = id,
                Message = message.Length > 300 ? message[..300] : message,
                Url = url
            });
        }
        await _db.SaveChangesAsync();
    }
}
