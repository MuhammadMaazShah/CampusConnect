using CampusConnect.Data;
using CampusConnect.Helpers;
using CampusConnect.Models;
using CampusConnect.Services;
using CampusConnect.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusConnect.Controllers;

/// <summary>Students claim FOUND items here. Admins review claims in AdminController.</summary>
[Authorize]
public class ClaimsController : Controller
{
    private readonly AppDbContext _db;
    private readonly INotificationService _notify;
    private readonly IClaimWorkflowService _workflow;

    public ClaimsController(AppDbContext db, INotificationService notify, IClaimWorkflowService workflow)
    {
        _db = db;
        _notify = notify;
        _workflow = workflow;
    }

    [HttpGet]
    public async Task<IActionResult> Create(int itemId)
    {
        var item = await _db.Items.FindAsync(itemId);
        if (item == null) return NotFound();

        var problem = await CheckCanClaimAsync(item);
        if (problem != null)
        {
            TempData["Error"] = problem;
            return RedirectToAction("Details", "Items", new { id = itemId });
        }

        return View(new ClaimFormViewModel
        {
            ItemId = item.Id, ItemTitle = item.Title, VerificationQuestion = item.VerificationQuestion
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ClaimFormViewModel vm)
    {
        var item = await _db.Items.FindAsync(vm.ItemId);
        if (item == null) return NotFound();

        var problem = await CheckCanClaimAsync(item);
        if (problem != null)
        {
            TempData["Error"] = problem;
            return RedirectToAction("Details", "Items", new { id = vm.ItemId });
        }

        vm.ItemTitle = item.Title;
        vm.VerificationQuestion = item.VerificationQuestion;
        if (!string.IsNullOrWhiteSpace(item.VerificationQuestion) && string.IsNullOrWhiteSpace(vm.VerificationAnswer))
            ModelState.AddModelError(nameof(vm.VerificationAnswer), "Please answer the verification question.");
        if (!ModelState.IsValid) return View(vm);

        var userId = User.GetUserId();
        _db.ItemClaims.Add(new ItemClaim
        {
            ItemId = item.Id,
            ClaimantId = userId,
            Message = vm.Message.Trim(),
            VerificationAnswer = vm.VerificationAnswer?.Trim()
        });
        _db.ItemAudits.Add(new ItemAudit
        {
            ItemId = item.Id, ItemTitle = item.Title, ActorId = userId,
            Action = "Claim submitted", Details = "An ownership claim was submitted for review."
        });
        item.Status = ItemStatus.ClaimPending;
        await _db.SaveChangesAsync();

        var who = User.Identity?.Name ?? "A student";
        await _notify.NotifyAsync(item.ReportedById, $"{who} submitted a claim for the item you found: '{item.Title}'.",
            Url.Action("Details", "Items", new { id = item.Id }));
        await _notify.NotifyAdminsAsync($"New claim waiting for review: '{item.Title}' by {who}.",
            Url.Action("Claims", "Admin"));

        TempData["Success"] = "Your claim was submitted. An admin will review it soon.";
        return RedirectToAction(nameof(MyClaims));
    }

    public async Task<IActionResult> MyClaims()
    {
        var userId = User.GetUserId();
        var claims = await _db.ItemClaims
            .Include(c => c.Item).ThenInclude(i => i!.Category)
            .Where(c => c.ClaimantId == userId)
            .OrderByDescending(c => c.CreatedAt).ToListAsync();
        return View(claims);
    }

    public async Task<IActionResult> Received()
    {
        var userId = User.GetUserId();
        var claims = await _db.ItemClaims
            .Include(c => c.Item).ThenInclude(i => i!.Category)
            .Include(c => c.Claimant)
            .Where(c => c.Item!.ReportedById == userId)
            .OrderBy(c => c.Status).ThenByDescending(c => c.CreatedAt).ToListAsync();
        return View(claims);
    }

    public async Task<IActionResult> Review(int id)
    {
        var claim = await _db.ItemClaims
            .Include(c => c.Item).ThenInclude(i => i!.ReportedBy)
            .Include(c => c.Item).ThenInclude(i => i!.Category)
            .Include(c => c.Claimant)
            .Include(c => c.ReviewedBy)
            .Include(c => c.CompletedBy)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (claim == null) return NotFound();
        if (claim.Item!.ReportedById != User.GetUserId() && !User.IsAdmin()) return Forbid();
        return View("~/Views/Admin/ReviewClaim.cshtml", claim);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Approve(int id, string? adminNote) => ReviewClaimAsync(id, true, adminNote);

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Reject(int id, string? adminNote) => ReviewClaimAsync(id, false, adminNote);

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(int id)
    {
        var claim = await _db.ItemClaims.Include(c => c.Item).FirstOrDefaultAsync(c => c.Id == id);
        if (claim == null) return NotFound();
        if (claim.Item!.ReportedById != User.GetUserId() && !User.IsAdmin()) return Forbid();

        var error = await _workflow.CompleteAsync(id, User.GetUserId());
        if (error != null) TempData["Error"] = error;
        else TempData["Success"] = "The return has been recorded.";
        return User.IsAdmin()
            ? RedirectToAction("Claims", "Admin")
            : RedirectToAction(nameof(Received));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var claim = await _db.ItemClaims.Include(c => c.Item).ThenInclude(i => i!.Claims)
            .FirstOrDefaultAsync(c => c.Id == id && c.ClaimantId == User.GetUserId());
        if (claim == null) return NotFound();

        if (claim.Status != ClaimStatus.Pending)
        {
            TempData["Error"] = "Only pending claims can be cancelled.";
            return RedirectToAction(nameof(MyClaims));
        }

        var item = claim.Item!;
        _db.ItemClaims.Remove(claim);

        // If nobody else is waiting, the item becomes Open again
        var otherPending = item.Claims.Any(c => c.Id != claim.Id && c.Status == ClaimStatus.Pending);
        if (!otherPending && item.Status == ItemStatus.ClaimPending) item.Status = ItemStatus.Open;

        await _db.SaveChangesAsync();
        TempData["Success"] = "Claim cancelled.";
        return RedirectToAction(nameof(MyClaims));
    }

    private async Task<IActionResult> ReviewClaimAsync(int id, bool approve, string? note)
    {
        var claim = await _db.ItemClaims.Include(c => c.Item).FirstOrDefaultAsync(c => c.Id == id);
        if (claim == null) return NotFound();
        if (claim.Item!.ReportedById != User.GetUserId() && !User.IsAdmin()) return Forbid();

        var error = await _workflow.ReviewAsync(id, User.GetUserId(), approve, note);
        if (error != null) TempData["Error"] = error;
        else TempData["Success"] = approve ? "Claim approved. Record the return after handoff." : "Claim rejected.";
        return User.IsAdmin()
            ? RedirectToAction("Claims", "Admin")
            : RedirectToAction(nameof(Received));
    }

    /// <summary>Returns an error message, or null if the current user may claim this item.</summary>
    private async Task<string?> CheckCanClaimAsync(Item item)
    {
        var userId = User.GetUserId();
        if (item.Type != ItemType.Found) return "Only found items can be claimed.";
        if (item.Status is ItemStatus.Pending or ItemStatus.Rejected)
            return "This report is not available for claims.";
        if (item.Status == ItemStatus.Resolved || item.Status == ItemStatus.ClaimApproved)
            return "This item is no longer available for claims.";
        if (item.ReportedById == userId) return "You cannot claim an item that you reported.";
        if (await _db.ItemClaims.AnyAsync(c => c.ItemId == item.Id && c.ClaimantId == userId && c.Status == ClaimStatus.Pending))
            return "You already have a pending claim for this item.";
        return null;
    }
}
