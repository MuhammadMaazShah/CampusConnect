using CampusConnect.Data;
using CampusConnect.Models;
using CampusConnect.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Xunit;

namespace CampusConnect.Tests;

public class ClaimWorkflowServiceTests
{
    [Fact]
    public async Task ApprovingClaimRejectsCompetingClaimsAndCompletingRecordsTheReturn()
    {
        await using var db = CreateContext();
        var (item, firstClaim, competingClaim, finder, claimant) = await SeedClaimsAsync(db);
        var service = new ClaimWorkflowService(db, new NotificationService(db));

        var reviewError = await service.ReviewAsync(firstClaim.Id, finder.Id, approve: true, "Proof verified.");

        Assert.Null(reviewError);
        Assert.Equal(ClaimStatus.Approved, firstClaim.Status);
        Assert.Equal(finder.Id, firstClaim.ReviewedById);
        Assert.Equal(ItemStatus.ClaimApproved, item.Status);
        var rejectedClaim = Assert.IsType<ItemClaim>(competingClaim);
        Assert.Equal(ClaimStatus.Rejected, rejectedClaim.Status);
        Assert.Equal(finder.Id, rejectedClaim.ReviewedById);
        Assert.Contains(await db.Notifications.ToListAsync(), n => n.UserId == claimant.Id && n.Message.Contains("approved"));

        var completionError = await service.CompleteAsync(firstClaim.Id, finder.Id);

        Assert.Null(completionError);
        Assert.Equal(ClaimStatus.Completed, firstClaim.Status);
        Assert.Equal(finder.Id, firstClaim.CompletedById);
        Assert.NotNull(firstClaim.CompletedAt);
        Assert.Equal(ItemStatus.Resolved, item.Status);
        Assert.Contains(await db.ItemAudits.ToListAsync(), a => a.ItemId == item.Id && a.Action == "Item returned");
    }

    [Fact]
    public async Task RejectingTheLastPendingClaimReopensTheItem()
    {
        await using var db = CreateContext();
        var (item, firstClaim, _, finder, _) = await SeedClaimsAsync(db, includeCompetingClaim: false);
        var service = new ClaimWorkflowService(db, new NotificationService(db));

        var error = await service.ReviewAsync(firstClaim.Id, finder.Id, approve: false, "Ownership proof did not match.");

        Assert.Null(error);
        Assert.Equal(ClaimStatus.Rejected, firstClaim.Status);
        Assert.Equal(ItemStatus.Open, item.Status);
        Assert.Equal(finder.Id, firstClaim.ReviewedById);
    }

    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(warnings => warnings.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        return new AppDbContext(options);
    }

    private static async Task<(Item Item, ItemClaim FirstClaim, ItemClaim? CompetingClaim, User Finder, User Claimant)> SeedClaimsAsync(
        AppDbContext db,
        bool includeCompetingClaim = true)
    {
        var finder = new User { FullName = "Finder", Email = "finder@example.invalid", StudentId = "F-1", PasswordHash = "hash" };
        var claimant = new User { FullName = "Claimant", Email = "claimant@example.invalid", StudentId = "C-1", PasswordHash = "hash" };
        var competingClaimant = new User { FullName = "Other claimant", Email = "other@example.invalid", StudentId = "C-2", PasswordHash = "hash" };
        var category = new Category { Name = "Electronics" };
        db.AddRange(finder, claimant, competingClaimant, category);
        await db.SaveChangesAsync();

        var item = new Item
        {
            Title = "Found phone",
            Description = "Phone found on campus.",
            Type = ItemType.Found,
            CategoryId = category.Id,
            Location = "Library",
            DateOccurred = DateTime.Today,
            ReportedById = finder.Id,
            Status = ItemStatus.ClaimPending
        };
        db.Items.Add(item);
        await db.SaveChangesAsync();

        var firstClaim = new ItemClaim
        {
            ItemId = item.Id,
            ClaimantId = claimant.Id,
            Message = "I can prove this is mine."
        };
        db.ItemClaims.Add(firstClaim);

        ItemClaim? competingClaim = null;
        if (includeCompetingClaim)
        {
            competingClaim = new ItemClaim
            {
                ItemId = item.Id,
                ClaimantId = competingClaimant.Id,
                Message = "I can prove this is mine too."
            };
            db.ItemClaims.Add(competingClaim);
        }

        await db.SaveChangesAsync();
        return (item, firstClaim, competingClaim, finder, claimant);
    }
}
