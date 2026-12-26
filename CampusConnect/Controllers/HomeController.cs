using System.Diagnostics;
using CampusConnect.Data;
using CampusConnect.Models;
using CampusConnect.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusConnect.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;

    public HomeController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        // Logged-in users go straight to their dashboard
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Dashboard");

        var vm = new HomeViewModel
        {
            TotalItems = await _db.Items.CountAsync(),
            ResolvedItems = await _db.Items.CountAsync(i => i.Status == ItemStatus.Resolved),
            TotalUsers = await _db.Users.CountAsync(),
            LatestItems = await _db.Items.Include(i => i.Category)
                .Where(i => i.Status != ItemStatus.Resolved && i.Status != ItemStatus.Pending && i.Status != ItemStatus.Rejected)
                .OrderByDescending(i => i.CreatedAt).Take(6).ToListAsync()
        };
        return View(vm);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();
}
