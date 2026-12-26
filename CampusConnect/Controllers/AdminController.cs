using CampusConnect.Data;
using CampusConnect.Helpers;
using CampusConnect.Models;
using CampusConnect.Services;
using CampusConnect.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusConnect.Controllers;

[Authorize(Policy = AdminAuthorization.PolicyName)]
public class AdminController : Controller
{
    private readonly AppDbContext _db;
    private readonly IClaimWorkflowService _workflow;
    private readonly INotificationService _notify;
    private readonly IMatchingService _matching;

    public AdminController(AppDbContext db, IClaimWorkflowService workflow, INotificationService notify, IMatchingService matching)
    {
        _db = db;
        _workflow = workflow;
        _notify = notify;
        _matching = matching;
    }

    // ================= Dashboard =================
    public async Task<IActionResult> Index()
    {
        var vm = new AdminDashboardViewModel
        {
            TotalUsers = await _db.Users.CountAsync(),
            TotalItems = await _db.Items.CountAsync(),
            OpenItems = await _db.Items.CountAsync(i => i.Status != ItemStatus.Resolved && i.Status != ItemStatus.Pending && i.Status != ItemStatus.Rejected),
            ResolvedItems = await _db.Items.CountAsync(i => i.Status == ItemStatus.Resolved),
            PendingReviewReports = await _db.Items.CountAsync(i => i.Status == ItemStatus.Pending),
            PendingClaims = await _db.ItemClaims.CountAsync(c => c.Status == ClaimStatus.Pending),
            PendingAbuseReports = await _db.AbuseReports.CountAsync(r => r.Status == AbuseReportStatus.Pending),
            LostCount = await _db.Items.CountAsync(i => i.Type == ItemType.Lost),
            FoundCount = await _db.Items.CountAsync(i => i.Type == ItemType.Found)
        };

        // Chart 1: reports per category (LINQ GroupBy)
        var perCategory = await _db.Items.GroupBy(i => i.Category!.Name)
            .Select(g => new { Name = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count).ToListAsync();
        vm.CategoryLabels = perCategory.Select(x => x.Name).ToList();
        vm.CategoryCounts = perCategory.Select(x => x.Count).ToList();

        // Chart 2: reports per month for the last 6 months
        var firstMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-5);
        var dates = await _db.Items.Where(i => i.CreatedAt >= firstMonth).Select(i => i.CreatedAt).ToListAsync();
        for (var m = 0; m < 6; m++)
        {
            var start = firstMonth.AddMonths(m);
            vm.MonthLabels.Add(start.ToString("MMM yyyy"));
            vm.MonthCounts.Add(dates.Count(d => d.Year == start.Year && d.Month == start.Month));
        }

        vm.RecentClaims = await _db.ItemClaims.Include(c => c.Item).Include(c => c.Claimant)
            .OrderByDescending(c => c.CreatedAt).Take(5).ToListAsync();
        return View(vm);
    }

    // ================= Users =================
    public async Task<IActionResult> Users(string? q)
    {
        var query = _db.Users.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var t = q.Trim();
            query = query.Where(u => u.FullName.Contains(t) || u.Email.Contains(t) || u.StudentId.Contains(t));
        }
        ViewBag.Q = q;
        return View(await query.OrderBy(u => u.FullName).ToListAsync());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleUser(int id)
    {
        if (id == User.GetUserId())
        {
            TempData["Error"] = "You cannot deactivate your own account.";
            return RedirectToAction(nameof(Users));
        }
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();

        user.IsActive = !user.IsActive;
        await _db.SaveChangesAsync();
        TempData["Success"] = $"{user.FullName} is now {(user.IsActive ? "active" : "deactivated")}.";
        return RedirectToAction(nameof(Users));
    }

    // ================= Items =================
    public async Task<IActionResult> Items(string? q, ItemType? type, ItemStatus? status)
    {
        var query = _db.Items.Include(i => i.Category).Include(i => i.ReportedBy).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var t = q.Trim();
            query = query.Where(i => i.Title.Contains(t) || i.Location.Contains(t));
        }
        if (type.HasValue) query = query.Where(i => i.Type == type.Value);
        if (status.HasValue) query = query.Where(i => i.Status == status.Value);

        ViewBag.Q = q; ViewBag.Type = type; ViewBag.Status = status;
        return View(await query.OrderByDescending(i => i.CreatedAt).Take(200).ToListAsync());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> ApproveReport(int id) => ReviewReportAsync(id, approve: true);

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> RejectReport(int id) => ReviewReportAsync(id, approve: false);

    private async Task<IActionResult> ReviewReportAsync(int id, bool approve)
    {
        var item = await _db.Items.FindAsync(id);
        if (item == null) return NotFound();
        if (item.Status != ItemStatus.Pending)
        {
            TempData["Error"] = "This report was already reviewed.";
            return RedirectToAction(nameof(Items));
        }

        item.Status = approve ? ItemStatus.Open : ItemStatus.Rejected;
        _db.ItemAudits.Add(new ItemAudit
        {
            ItemId = item.Id,
            ItemTitle = item.Title,
            ActorId = User.GetUserId(),
            Action = approve ? "Report approved" : "Report rejected",
            Details = $"The {item.Type.ToString().ToLowerInvariant()} report was {(approve ? "approved" : "rejected")} by an administrator."
        });
        await _db.SaveChangesAsync();

        var result = approve ? "approved" : "rejected";
        await _notify.NotifyAsync(item.ReportedById,
            $"Your {item.Type.ToString().ToLowerInvariant()} report '{item.Title}' was {result}.",
            $"/Items/Details/{item.Id}");

        if (approve)
        {
            var matches = await _matching.FindMatchesAsync(item, 50, 3);
            foreach (var match in matches)
            {
                await _notify.NotifyAsync(item.ReportedById,
                    $"Possible match for your {item.Type.ToString().ToLowerInvariant()} item '{item.Title}': '{match.Item.Title}' ({match.Score}% match).",
                    $"/Items/Details/{item.Id}");
                await _notify.NotifyAsync(match.Item.ReportedById,
                    $"A new {item.Type.ToString().ToLowerInvariant()} report '{item.Title}' may match your item '{match.Item.Title}' ({match.Score}% match).",
                    $"/Items/Details/{match.Item.Id}");
            }
        }

        TempData["Success"] = $"Report {result}.";
        return RedirectToAction(nameof(Items));
    }

    // ================= Claims =================
    public async Task<IActionResult> Claims(ClaimStatus? status)
    {
        var query = _db.ItemClaims.Include(c => c.Item).Include(c => c.Claimant).AsQueryable();
        if (status.HasValue) query = query.Where(c => c.Status == status.Value);

        ViewBag.Status = status;
        return View(await query.OrderBy(c => c.Status).ThenByDescending(c => c.CreatedAt).ToListAsync());
    }

    public async Task<IActionResult> ReviewClaim(int id)
    {
        var claim = await _db.ItemClaims
            .Include(c => c.Item).ThenInclude(i => i!.ReportedBy)
            .Include(c => c.Item).ThenInclude(i => i!.Category)
            .Include(c => c.Claimant)
            .Include(c => c.ReviewedBy)
            .Include(c => c.CompletedBy)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (claim == null) return NotFound();
        return View(claim);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id, string? adminNote)
    {
        var error = await _workflow.ReviewAsync(id, User.GetUserId(), true, adminNote);
        TempData[error == null ? "Success" : "Error"] = error ?? "Claim approved. Record the return after handoff.";
        return RedirectToAction(nameof(Claims));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string? adminNote)
    {
        var error = await _workflow.ReviewAsync(id, User.GetUserId(), false, adminNote);
        TempData[error == null ? "Success" : "Error"] = error ?? "Claim rejected.";
        return RedirectToAction(nameof(Claims));
    }

    public async Task<IActionResult> AbuseReports(AbuseReportStatus? status)
    {
        var query = _db.AbuseReports.Include(r => r.Item).Include(r => r.Reporter).AsQueryable();
        if (status.HasValue) query = query.Where(r => r.Status == status.Value);
        ViewBag.Status = status;
        return View(await query.OrderBy(r => r.Status).ThenByDescending(r => r.CreatedAt).Take(200).ToListAsync());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ReviewAbuseReport(int id, AbuseReportStatus status, string? reviewNote)
    {
        if (status is not AbuseReportStatus.Reviewed and not AbuseReportStatus.Dismissed) return BadRequest();
        var report = await _db.AbuseReports.Include(r => r.Item).FirstOrDefaultAsync(r => r.Id == id);
        if (report == null) return NotFound();
        if (report.Status != AbuseReportStatus.Pending)
        {
            TempData["Error"] = "This report was already reviewed.";
            return RedirectToAction(nameof(AbuseReports));
        }

        report.Status = status;
        report.ReviewedById = User.GetUserId();
        report.ReviewedAt = DateTime.Now;
        report.ReviewNote = string.IsNullOrWhiteSpace(reviewNote) ? null : reviewNote.Trim();
        if (report.Item != null)
        {
            _db.ItemAudits.Add(new ItemAudit
            {
                ItemId = report.ItemId, ItemTitle = report.Item.Title, ActorId = User.GetUserId(),
                Action = "Moderation report reviewed", Details = $"Report #{report.Id} marked {status}."
            });
        }
        await _db.SaveChangesAsync();
        await _notify.NotifyAsync(report.ReporterId,
            $"Your content report was reviewed ({status}).", $"/Items/Details/{report.ItemId}");
        TempData["Success"] = "Moderation report updated.";
        return RedirectToAction(nameof(AbuseReports));
    }

    public async Task<IActionResult> Audit()
    {
        var entries = await _db.ItemAudits.Include(a => a.Actor).Include(a => a.Item)
            .OrderByDescending(a => a.CreatedAt).Take(200).ToListAsync();
        return View(entries);
    }

    // ================= Categories (full CRUD) =================
    public async Task<IActionResult> Categories()
    {
        var list = await _db.Categories.Include(c => c.Items).OrderBy(c => c.Name).ToListAsync();
        return View(list);
    }

    [HttpGet]
    public IActionResult CreateCategory() => View("CategoryForm", new Category { Icon = "bi-tag" });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory(Category model)
    {
        model.Id = 0;
        if (await _db.Categories.AnyAsync(c => c.Name == model.Name))
            ModelState.AddModelError(nameof(model.Name), "This category already exists.");
        if (!ModelState.IsValid) return View("CategoryForm", model);

        model.Name = model.Name.Trim();
        _db.Categories.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Category added.";
        return RedirectToAction(nameof(Categories));
    }

    [HttpGet]
    public async Task<IActionResult> EditCategory(int id)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category == null) return NotFound();
        return View("CategoryForm", category);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditCategory(Category model)
    {
        var category = await _db.Categories.FindAsync(model.Id);
        if (category == null) return NotFound();

        if (await _db.Categories.AnyAsync(c => c.Name == model.Name && c.Id != model.Id))
            ModelState.AddModelError(nameof(model.Name), "This category already exists.");
        if (!ModelState.IsValid) return View("CategoryForm", model);

        category.Name = model.Name.Trim();
        category.Icon = string.IsNullOrWhiteSpace(model.Icon) ? "bi-tag" : model.Icon.Trim();
        await _db.SaveChangesAsync();
        TempData["Success"] = "Category updated.";
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _db.Categories.Include(c => c.Items).FirstOrDefaultAsync(c => c.Id == id);
        if (category == null) return NotFound();

        if (category.Items.Any())
        {
            TempData["Error"] = "This category is used by reports and cannot be deleted.";
            return RedirectToAction(nameof(Categories));
        }
        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Category deleted.";
        return RedirectToAction(nameof(Categories));
    }
}
