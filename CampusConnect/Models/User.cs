using System.ComponentModel.DataAnnotations;

namespace CampusConnect.Models;

public class User
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string FullName { get; set; } = "";

    [Required, StringLength(150)]
    public string Email { get; set; } = "";

    [Required, StringLength(30)]
    public string StudentId { get; set; } = "";

    [StringLength(20)]
    public string? Phone { get; set; }

    [StringLength(100)]
    public string? Department { get; set; }

    [Required]
    public string PasswordHash { get; set; } = "";

    [Required, StringLength(20)]
    public string Role { get; set; } = Roles.Student;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<Item> Items { get; set; } = new List<Item>();
    public ICollection<ItemClaim> Claims { get; set; } = new List<ItemClaim>();
    public ICollection<ItemClaim> ReviewedClaims { get; set; } = new List<ItemClaim>();
    public ICollection<ItemClaim> CompletedClaims { get; set; } = new List<ItemClaim>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    public ICollection<ItemAudit> ItemAudits { get; set; } = new List<ItemAudit>();
    public ICollection<AbuseReport> AbuseReports { get; set; } = new List<AbuseReport>();
    public ICollection<ItemMessage> SentMessages { get; set; } = new List<ItemMessage>();
    public ICollection<ItemMessage> ReceivedMessages { get; set; } = new List<ItemMessage>();
}
