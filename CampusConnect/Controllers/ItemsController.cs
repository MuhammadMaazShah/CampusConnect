using CampusConnect.Data;
using CampusConnect.Helpers;
using CampusConnect.Models;
using CampusConnect.Services;
using CampusConnect.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CampusConnect.Controllers;

[Authorize]
public class ItemsController : Controller
{
    private const int PageSize = 9;
    private const long MaxImageBytes = 10 * 1024 * 1024;  // 10 MB
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

    private readonly AppDbContext _db;
    private readonly IMatchingService _matching;
    private readonly INotificationService _notify;
    private readonly IWebHostEnvironment _env;

    public ItemsController(AppDbContext db, IMatchingService matching, INotificationService notify, IWebHostEnvironment env)
    {
        _db = db;
        _matching = matching;
        _notify = notify;
        _env = env;
    }

    // ---------- Search & filter (public) ----------
    [AllowAnonymous]
    public async Task<IActionResult> Index(ItemFilterViewModel f)
    {
        var query = _db.Items.Include(i => i.Category).Include(i => i.ReportedBy)
            .Where(i => i.Status != ItemStatus.Pending && i.Status != ItemStatus.Rejected);

        if (!string.IsNullOrWhiteSpace(f.Q))
        {
            var text = f.Q.Trim();
            query = query.Where(i => i.Title.Contains(text) || i.Description.Contains(text) ||
                                     i.Location.Contains(text) || i.Category!.Name.Contains(text));
        }
        if (f.Type.HasValue) query = query.Where(i => i.Type == f.Type.Value);
        if (f.CategoryId.HasValue) query = query.Where(i => i.CategoryId == f.CategoryId.Value);
        if (f.From.HasValue) query = query.Where(i => i.DateOccurred >= f.From.Value);
        if (f.To.HasValue) query = query.Where(i => i.DateOccurred <= f.To.Value);

        // No status chosen = show only active reports
        query = f.Status.HasValue
            ? query.Where(i => i.Status == f.Status.Value)
            : query.Where(i => i.Status != ItemStatus.Resolved);

        f.TotalCount = await query.CountAsync();
        f.TotalPages = Math.Max(1, (int)Math.Ceiling(f.TotalCount / (double)PageSize));
        if (f.Page < 1) f.Page = 1;
        if (f.Page > f.TotalPages) f.Page = f.TotalPages;

        query = f.Sort?.ToLowerInvariant() switch
        {
            "name" => query.OrderBy(i => i.Title),
            "location" => query.OrderBy(i => i.Location).ThenBy(i => i.Title),
            "oldest" => query.OrderBy(i => i.CreatedAt),
            "date" => query.OrderByDescending(i => i.DateOccurred).ThenByDescending(i => i.CreatedAt),
            _ => query.OrderByDescending(i => i.CreatedAt)
        };
        f.Items = await query.Skip((f.Page - 1) * PageSize).Take(PageSize).ToListAsync();
        f.Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
        return View(f);
    }

    // ---------- Details (public) ----------
    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var item = await _db.Items
            .Include(i => i.Category).Include(i => i.ReportedBy).Include(i => i.Claims)
            .FirstOrDefaultAsync(i => i.Id == id);
        if (item == null) return NotFound();

        var isOwner = User.Identity?.IsAuthenticated == true && item.ReportedById == User.GetUserId();
        var isAdmin = User.IsAdmin();
        if ((item.Status == ItemStatus.Pending || item.Status == ItemStatus.Rejected) && !isOwner && !isAdmin)
            return NotFound();

        var vm = new ItemDetailsViewModel { Item = item };
        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = User.GetUserId();
            vm.IsOwner = item.ReportedById == userId;
            vm.IsAdmin = User.IsAdmin();
            vm.HasPendingClaim = item.Claims.Any(c => c.ClaimantId == userId && c.Status == ClaimStatus.Pending);

            if (vm.IsOwner || vm.IsAdmin)
            {
                vm.Matches = await _matching.FindMatchesAsync(item);
                vm.AuditHistory = await _db.ItemAudits.Include(a => a.Actor)
                    .Where(a => a.ItemId == item.Id)
                    .OrderByDescending(a => a.CreatedAt).Take(20).ToListAsync();
            }
        }
        return View(vm);
    }

    // ---------- Create ----------
    [HttpGet]
    public async Task<IActionResult> Create(ItemType type = ItemType.Lost)
    {
        var vm = new ItemFormViewModel { Type = type, DateOccurred = DateTime.Today };
        await LoadCategoriesAsync(vm);
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ItemFormViewModel vm)
    {
        ValidateImage(vm.ImageFile);
        ValidateVerification(vm);
        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(vm);
            return View(vm);
        }

        var item = new Item
        {
            Title = vm.Title.Trim(),
            Description = vm.Description.Trim(),
            Type = vm.Type,
            CategoryId = vm.CategoryId,
            Location = vm.Location.Trim(),
            DateOccurred = vm.DateOccurred.Date,
            ReportedById = User.GetUserId(),
            ImagePath = await SaveImageAsync(vm.ImageFile),
            VerificationQuestion = vm.Type == ItemType.Found ? vm.VerificationQuestion?.Trim() : null,
            VerificationAnswer = vm.Type == ItemType.Found ? vm.VerificationAnswer?.Trim() : null,
            Status = ItemStatus.Pending
        };
        _db.Items.Add(item);
        await _db.SaveChangesAsync();
        _db.ItemAudits.Add(new ItemAudit
        {
            ItemId = item.Id, ItemTitle = item.Title, ActorId = item.ReportedById,
            Action = "Report created", Details = $"{item.Type} report submitted."
        });
        await _db.SaveChangesAsync();

        await _notify.NotifyAdminsAsync($"A {item.Type.ToString().ToLowerInvariant()} report is waiting for review: '{item.Title}'.",
            Url.Action("Items", "Admin", new { status = ItemStatus.Pending }));

        TempData["Success"] = "Report submitted for administrator review.";
        return RedirectToAction(nameof(Details), new { id = item.Id });
    }

    // ---------- Edit ----------
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _db.Items.FindAsync(id);
        if (item == null) return NotFound();
        if (!CanManage(item)) return Forbid();

        var vm = new ItemFormViewModel
        {
            Id = item.Id, Title = item.Title, Description = item.Description, Type = item.Type,
            CategoryId = item.CategoryId, Location = item.Location, DateOccurred = item.DateOccurred,
            VerificationQuestion = item.VerificationQuestion, VerificationAnswer = item.VerificationAnswer,
            ExistingImagePath = item.ImagePath
        };
        await LoadCategoriesAsync(vm);
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ItemFormViewModel vm)
    {
        var item = await _db.Items.FindAsync(vm.Id);
        if (item == null) return NotFound();
        if (!CanManage(item)) return Forbid();

        vm.Type = item.Type;                      // the type cannot be changed
        vm.ExistingImagePath = item.ImagePath;
        ValidateImage(vm.ImageFile);
        ValidateVerification(vm);
        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(vm);
            return View(vm);
        }

        item.Title = vm.Title.Trim();
        item.Description = vm.Description.Trim();
        item.CategoryId = vm.CategoryId;
        item.Location = vm.Location.Trim();
        item.DateOccurred = vm.DateOccurred.Date;
        var resubmitted = item.Status == ItemStatus.Rejected;
        if (resubmitted) item.Status = ItemStatus.Pending;
        if (item.Type == ItemType.Found)
        {
            item.VerificationQuestion = vm.VerificationQuestion?.Trim();
            item.VerificationAnswer = vm.VerificationAnswer?.Trim();
        }

        var previousImagePath = item.ImagePath;
        if (vm.ImageFile != null && vm.ImageFile.Length > 0)
            item.ImagePath = await SaveImageAsync(vm.ImageFile);

        await _db.SaveChangesAsync();
        if (vm.ImageFile != null && vm.ImageFile.Length > 0) DeleteImage(previousImagePath);
        _db.ItemAudits.Add(new ItemAudit
        {
            ItemId = item.Id, ItemTitle = item.Title, ActorId = User.GetUserId(),
            Action = resubmitted ? "Report resubmitted" : "Report updated",
            Details = resubmitted ? "A rejected report was edited and resubmitted for review." : "Report details updated."
        });
        await _db.SaveChangesAsync();
        if (resubmitted)
            await _notify.NotifyAdminsAsync($"An edited {item.Type.ToString().ToLowerInvariant()} report is waiting for review: '{item.Title}'.",
                Url.Action("Items", "Admin", new { status = ItemStatus.Pending }));
        TempData["Success"] = resubmitted ? "Report resubmitted for administrator review." : "Report updated.";
        return RedirectToAction(nameof(Details), new { id = item.Id });
    }

    // ---------- Delete ----------
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.Items.FindAsync(id);
        if (item == null) return NotFound();
        if (!CanManage(item)) return Forbid();

        var imagePath = item.ImagePath;
        var itemTitle = item.Title;
        _db.Items.Remove(item);           // its claims are deleted automatically (cascade)
        await _db.SaveChangesAsync();
        _db.ItemAudits.Add(new ItemAudit
        {
            ItemTitle = itemTitle, ActorId = User.GetUserId(), Action = "Report deleted",
            Details = $"Report '{itemTitle}' was deleted."
        });
        await _db.SaveChangesAsync();
        DeleteImage(imagePath);

        TempData["Success"] = "Report deleted.";
        return User.IsAdmin()
            ? RedirectToAction("Items", "Admin")
            : RedirectToAction(nameof(MyItems));
    }

    [HttpGet]
    public async Task<IActionResult> Report(int id)
    {
        var item = await _db.Items.FindAsync(id);
        if (item == null) return NotFound();
        if (item.ReportedById == User.GetUserId() || item.Status == ItemStatus.Resolved ||
            item.Status == ItemStatus.Pending || item.Status == ItemStatus.Rejected) return Forbid();
        return View(new AbuseReportFormViewModel { ItemId = item.Id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Report(AbuseReportFormViewModel vm)
    {
        var item = await _db.Items.FindAsync(vm.ItemId);
        if (item == null) return NotFound();
        var reporterId = User.GetUserId();
        if (item.ReportedById == reporterId || item.Status == ItemStatus.Resolved ||
            item.Status == ItemStatus.Pending || item.Status == ItemStatus.Rejected) return Forbid();

        if (await _db.AbuseReports.AnyAsync(r => r.ItemId == item.Id && r.ReporterId == reporterId && r.Status == AbuseReportStatus.Pending))
            ModelState.AddModelError("", "You have already reported this item for review.");
        if (!ModelState.IsValid) return View(vm);

        _db.AbuseReports.Add(new AbuseReport
        {
            ItemId = item.Id, ReporterId = reporterId, Details = vm.Details.Trim()
        });
        _db.ItemAudits.Add(new ItemAudit
        {
            ItemId = item.Id, ItemTitle = item.Title, ActorId = reporterId,
            Action = "Content reported", Details = "A campus member reported this listing for moderation."
        });
        await _db.SaveChangesAsync();
        await _notify.NotifyAdminsAsync($"An item was reported for moderation: '{item.Title}'.", Url.Action("AbuseReports", "Admin"));
        TempData["Success"] = "Your report was sent to the administrators for review.";
        return RedirectToAction(nameof(Details), new { id = item.Id });
    }

    // ---------- My reports ----------
    public async Task<IActionResult> MyItems()
    {
        var userId = User.GetUserId();
        var items = await _db.Items.Include(i => i.Category).Include(i => i.Claims)
            .Where(i => i.ReportedById == userId)
            .OrderByDescending(i => i.CreatedAt).ToListAsync();
        return View(items);
    }

    // ---------- Mark as resolved (item recovered / returned) ----------
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Resolve(int id)
    {
        var item = await _db.Items.Include(i => i.Claims).FirstOrDefaultAsync(i => i.Id == id);
        if (item == null) return NotFound();
        if (!CanManage(item)) return Forbid();
        if (item.Status == ItemStatus.ClaimApproved)
        {
            TempData["Error"] = "An approved claim must be completed through the return workflow.";
            return RedirectToAction(nameof(Details), new { id });
        }

        item.Status = ItemStatus.Resolved;
        foreach (var claim in item.Claims.Where(c => c.Status == ClaimStatus.Pending))
        {
            claim.Status = ClaimStatus.Rejected;
            claim.AdminNote = "The reporter marked this item as resolved.";
            claim.ReviewedAt = DateTime.Now;
            await _notify.NotifyAsync(claim.ClaimantId, $"Your claim for '{item.Title}' was closed because the item is resolved.",
                Url.Action("MyClaims", "Claims"));
        }
        _db.ItemAudits.Add(new ItemAudit
        {
            ItemId = item.Id, ItemTitle = item.Title, ActorId = User.GetUserId(),
            Action = "Report closed", Details = "Reporter marked the report resolved."
        });
        await _db.SaveChangesAsync();

        TempData["Success"] = "Great! The report is now marked as resolved.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // ---------- helpers ----------
    private bool CanManage(Item item) => item.ReportedById == User.GetUserId() || User.IsAdmin();

    private async Task LoadCategoriesAsync(ItemFormViewModel vm)
    {
        vm.CategoryOptions = await _db.Categories.OrderBy(c => c.Name)
            .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
            .ToListAsync();
    }

    private void ValidateImage(IFormFile? file)
    {
        if (file == null || file.Length == 0) return;
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
            ModelState.AddModelError(nameof(ItemFormViewModel.ImageFile), "Only JPG, PNG, GIF or WEBP images are allowed.");
        else if (file.Length > MaxImageBytes)
            ModelState.AddModelError(nameof(ItemFormViewModel.ImageFile), "The image must be smaller than 10 MB.");
        else if (!HasImageSignature(file, ext))
            ModelState.AddModelError(nameof(ItemFormViewModel.ImageFile), "The uploaded file content is not a valid image.");
    }

    private static bool HasImageSignature(IFormFile file, string extension)
    {
        Span<byte> header = stackalloc byte[12];
        using var stream = file.OpenReadStream();
        var read = 0;
        while (read < header.Length)
        {
            var count = stream.Read(header[read..]);
            if (count == 0) break;
            read += count;
        }
        return extension switch
        {
            ".jpg" or ".jpeg" => read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
            ".png" => read >= 8 && header[..8].SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }),
            ".gif" => read >= 6 && (header[..6].SequenceEqual("GIF87a"u8) || header[..6].SequenceEqual("GIF89a"u8)),
            ".webp" => read >= 12 && header[..4].SequenceEqual("RIFF"u8) && header[8..12].SequenceEqual("WEBP"u8),
            _ => false
        };
    }

    private void ValidateVerification(ItemFormViewModel vm)
    {
        if (vm.Type == ItemType.Found &&
            !string.IsNullOrWhiteSpace(vm.VerificationQuestion) &&
            string.IsNullOrWhiteSpace(vm.VerificationAnswer))
        {
            ModelState.AddModelError(nameof(ItemFormViewModel.VerificationAnswer),
                "Please enter the correct answer to your verification question.");
        }
    }

    private async Task<string?> SaveImageAsync(IFormFile? file)
    {
        if (file == null || file.Length == 0) return null;

        var folder = Path.Combine(_env.WebRootPath, "uploads");
        Directory.CreateDirectory(folder);

        var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName).ToLowerInvariant();
        await using var stream = new FileStream(Path.Combine(folder, fileName), FileMode.CreateNew);
        await file.CopyToAsync(stream);
        return "/uploads/" + fileName;
    }

    private void DeleteImage(string? imagePath)
    {
        if (string.IsNullOrEmpty(imagePath)) return;
        var fileName = Path.GetFileName(imagePath);
        if (string.IsNullOrEmpty(fileName)) return;
        var fullPath = Path.Combine(_env.WebRootPath, "uploads", fileName);
        if (System.IO.File.Exists(fullPath)) System.IO.File.Delete(fullPath);
    }
}
