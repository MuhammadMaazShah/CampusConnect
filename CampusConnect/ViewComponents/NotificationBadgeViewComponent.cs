using CampusConnect.Data;
using CampusConnect.Helpers;
using CampusConnect.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusConnect.ViewComponents;

/// <summary>The bell icon in the top bar: unread counter + latest 5 notifications.</summary>
public class NotificationBadgeViewComponent : ViewComponent
{
    private readonly AppDbContext _db;

    public NotificationBadgeViewComponent(AppDbContext db) => _db = db;

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var vm = new NotificationDropdownViewModel();
        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = ((System.Security.Claims.ClaimsPrincipal)User).GetUserId();
            vm.Unread = await _db.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead);
            vm.Latest = await _db.Notifications.Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt).Take(5).ToListAsync();
        }
        return View(vm);
    }
}
