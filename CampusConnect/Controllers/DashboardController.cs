using CampusConnect.Data;
using CampusConnect.Helpers;
using CampusConnect.Models;
using CampusConnect.Services;
using CampusConnect.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusConnect.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly AppDbContext _db;
    private readonly IMatchingService _matching;

    public DashboardController(AppDbContext db, IMatchingService matching)
    {
        _db = db;
        _matching = matching;
    }

    public async Task<IActionResult> Index()
    {
        var userId = User.GetUserId();
        var mine = _db.Items.Where(i => i.ReportedById == userId);

        var vm = new DashboardViewModel
        {
            UserName = User.Identity?.Name ?? "",
            MyLost = await mine.CountAsync(i => i.Type == ItemType.Lost && i.Status != ItemStatus.Resolved),
            MyFound = await mine.CountAsync(i => i.Type == ItemType.Found && i.Status != ItemStatus.Resolved),
            MyResolved = await mine.CountAsync(i => i.Status == ItemStatus.Resolved),
            MyPendingClaims = await _db.ItemClaims.CountAsync(c => c.ClaimantId == userId && c.Status == ClaimStatus.Pending),
            CampusOpenItems = await _db.Items.CountAsync(i => i.Status != ItemStatus.Resolved && i.Status != ItemStatus.Pending && i.Status != ItemStatus.Rejected),
            RecentItems = await _db.Items.Include(i => i.Category)
                .Where(i => i.Status != ItemStatus.Resolved && i.Status != ItemStatus.Pending && i.Status != ItemStatus.Rejected)
                .OrderByDescending(i => i.CreatedAt).Take(6).ToListAsync()
        };

        // Best match for each of my open reports (max 4 reports checked)
        var myOpen = await mine.Where(i => i.Status != ItemStatus.Resolved)
            .OrderByDescending(i => i.CreatedAt).Take(4).ToListAsync();
        foreach (var item in myOpen)
        {
            var best = (await _matching.FindMatchesAsync(item, 50, 1)).FirstOrDefault();
            if (best != null) vm.Matches.Add(new MatchSummary { MyItem = item, Match = best });
        }

        return View(vm);
    }
}
