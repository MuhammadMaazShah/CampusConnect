using CampusConnect.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusConnect.Data;

public static class AdminRoleSeeder
{
    public static async Task ReconcileAsync(AppDbContext db)
    {
        var users = await db.Users
            .Where(user => user.Role != Roles.Student || user.Email.ToLower() == Roles.AdminEmail)
            .ToListAsync();

        foreach (var user in users)
        {
            user.Role = string.Equals(user.Email, Roles.AdminEmail, StringComparison.OrdinalIgnoreCase)
                ? Roles.Admin
                : Roles.Student;
        }

        await db.SaveChangesAsync();
    }
}
