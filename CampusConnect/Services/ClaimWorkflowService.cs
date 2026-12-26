using System.Data;
using CampusConnect.Data;
using CampusConnect.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusConnect.Services;

public interface IClaimWorkflowService
{
    Task<string?> ReviewAsync(int claimId, int reviewerId, bool approve, string? note);
    Task<string?> CompleteAsync(int claimId, int confirmerId);
}

public class ClaimWorkflowService : IClaimWorkflowService
{
    private readonly AppDbContext _db;
    private readonly INotificationService _notify;

    public ClaimWorkflowService(AppDbContext db, INotificationService notify)
    {
        _db = db;
        _notify = notify;
    }

    public async Task<string?> ReviewAsync(int claimId, int reviewerId, bool approve, string? note)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var claim = await _db.ItemClaims
            .Include(c => c.Item).ThenInclude(i => i!.Claims)
            .FirstOrDefaultAsync(c => c.Id == claimId);
        if (claim == null) return "This claim no longer exists.";
        if (claim.Status != ClaimStatus.Pending) return "This claim was already reviewed.";

        var item = claim.Item!;
        if (item.Status == ItemStatus.Resolved || item.Status == ItemStatus.ClaimApproved)
            return "This item is no longer available for review.";

        var now = DateTime.Now;
        claim.Status = approve ? ClaimStatus.Approved : ClaimStatus.Rejected;
        claim.ReviewedById = reviewerId;
        claim.ReviewedAt = now;
        claim.AdminNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();

        if (approve)
        {
            item.Status = ItemStatus.ClaimApproved;
            foreach (var other in item.Claims.Where(c => c.Id != claim.Id && c.Status == ClaimStatus.Pending))
            {
                other.Status = ClaimStatus.Rejected;
                other.ReviewedById = reviewerId;
                other.ReviewedAt = now;
                other.AdminNote = "Another claim was approved.";
                await _notify.NotifyAsync(other.ClaimantId,
                    $"Your claim for '{item.Title}' was not approved.", "/Claims/MyClaims");
            }

            await _notify.NotifyAsync(claim.ClaimantId,
                $"Your claim for '{item.Title}' was approved. Coordinate the return with the finder using the secure contact form.",
                "/Claims/MyClaims");
            await _notify.NotifyAsync(item.ReportedById,
                $"You approved a claim for '{item.Title}'. Mark it returned after handoff.",
                $"/Items/Details/{item.Id}");
            AddAudit(item.Id, reviewerId, "Claim approved", $"Claim #{claim.Id} approved for return.");
        }
        else
        {
            if (!item.Claims.Any(c => c.Id != claim.Id && c.Status == ClaimStatus.Pending))
                item.Status = ItemStatus.Open;
            await _notify.NotifyAsync(claim.ClaimantId,
                $"Your claim for '{item.Title}' was rejected.", "/Claims/MyClaims");
            AddAudit(item.Id, reviewerId, "Claim rejected", $"Claim #{claim.Id} rejected.");
        }

        await _db.SaveChangesAsync();
        await transaction.CommitAsync();
        return null;
    }

    public async Task<string?> CompleteAsync(int claimId, int confirmerId)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var claim = await _db.ItemClaims.Include(c => c.Item)
            .FirstOrDefaultAsync(c => c.Id == claimId);
        if (claim == null) return "This claim no longer exists.";
        if (claim.Status != ClaimStatus.Approved)
            return "Only an approved claim can be marked returned.";

        var item = claim.Item!;
        claim.Status = ClaimStatus.Completed;
        claim.CompletedById = confirmerId;
        claim.CompletedAt = DateTime.Now;
        item.Status = ItemStatus.Resolved;

        AddAudit(item.Id, confirmerId, "Item returned", $"Approved claim #{claim.Id} completed; claimant #{claim.ClaimantId} received the item.");
        await _notify.NotifyAsync(claim.ClaimantId,
            $"The return of '{item.Title}' has been confirmed.", "/Claims/MyClaims");
        await _notify.NotifyAsync(item.ReportedById,
            $"The return of '{item.Title}' has been recorded. Thank you.", $"/Items/Details/{item.Id}");

        await _db.SaveChangesAsync();
        await transaction.CommitAsync();
        return null;
    }

    private void AddAudit(int itemId, int actorId, string action, string details)
    {
        _db.ItemAudits.Add(new ItemAudit
        {
            ItemId = itemId,
            ActorId = actorId,
            Action = action,
            Details = details
        });
    }
}
