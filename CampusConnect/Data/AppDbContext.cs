using CampusConnect.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusConnect.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<ItemClaim> ItemClaims => Set<ItemClaim>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<ItemAudit> ItemAudits => Set<ItemAudit>();
    public DbSet<AbuseReport> AbuseReports => Set<AbuseReport>();
    public DbSet<ItemMessage> ItemMessages => Set<ItemMessage>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>().HasIndex(u => u.Email).IsUnique();
        b.Entity<User>().HasIndex(u => u.StudentId).IsUnique();
        b.Entity<Category>().HasIndex(c => c.Name).IsUnique();

        // Store enums as readable text in SQL Server
        b.Entity<Item>().Property(i => i.Type).HasConversion<string>().HasMaxLength(10);
        b.Entity<Item>().Property(i => i.Status).HasConversion<string>().HasMaxLength(20);
        b.Entity<ItemClaim>().Property(c => c.Status).HasConversion<string>().HasMaxLength(20);

        // Relationships (Restrict = do not delete automatically; avoids SQL Server cascade-path errors)
        b.Entity<Item>().HasOne(i => i.ReportedBy).WithMany(u => u.Items)
            .HasForeignKey(i => i.ReportedById).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Item>().HasOne(i => i.Category).WithMany(c => c.Items)
            .HasForeignKey(i => i.CategoryId).OnDelete(DeleteBehavior.Restrict);

        b.Entity<ItemClaim>().HasOne(c => c.Item).WithMany(i => i.Claims)
            .HasForeignKey(c => c.ItemId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<ItemClaim>().HasOne(c => c.Claimant).WithMany(u => u.Claims)
            .HasForeignKey(c => c.ClaimantId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<ItemClaim>().HasOne(c => c.ReviewedBy).WithMany(u => u.ReviewedClaims)
            .HasForeignKey(c => c.ReviewedById).OnDelete(DeleteBehavior.Restrict);
        b.Entity<ItemClaim>().HasOne(c => c.CompletedBy).WithMany(u => u.CompletedClaims)
            .HasForeignKey(c => c.CompletedById).OnDelete(DeleteBehavior.Restrict);
        b.Entity<ItemClaim>().HasIndex(c => c.ItemId).IsUnique()
            .HasFilter("[Status] = N'Approved'").HasDatabaseName("IX_ItemClaims_ItemId_Approved");

        b.Entity<ItemAudit>().HasOne(a => a.Item).WithMany().HasForeignKey(a => a.ItemId)
            .OnDelete(DeleteBehavior.SetNull);
        b.Entity<ItemAudit>().HasOne(a => a.Actor).WithMany(u => u.ItemAudits)
            .HasForeignKey(a => a.ActorId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<AbuseReport>().HasOne(r => r.Item).WithMany().HasForeignKey(r => r.ItemId)
            .OnDelete(DeleteBehavior.Cascade);
        b.Entity<AbuseReport>().HasOne(r => r.Reporter).WithMany(u => u.AbuseReports)
            .HasForeignKey(r => r.ReporterId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<AbuseReport>().HasOne(r => r.ReviewedBy).WithMany()
            .HasForeignKey(r => r.ReviewedById).OnDelete(DeleteBehavior.Restrict);
        b.Entity<AbuseReport>().Property(r => r.Status).HasConversion<string>().HasMaxLength(20);

        b.Entity<ItemMessage>().HasOne(m => m.Item).WithMany(i => i.Messages)
            .HasForeignKey(m => m.ItemId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<ItemMessage>().HasOne(m => m.Sender).WithMany(u => u.SentMessages)
            .HasForeignKey(m => m.SenderId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<ItemMessage>().HasOne(m => m.Recipient).WithMany(u => u.ReceivedMessages)
            .HasForeignKey(m => m.RecipientId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<ItemMessage>().HasIndex(m => new { m.ItemId, m.SentAt });

        b.Entity<Notification>().HasOne(n => n.User).WithMany(u => u.Notifications)
            .HasForeignKey(n => n.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}
