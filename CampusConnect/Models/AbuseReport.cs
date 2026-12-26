using System.ComponentModel.DataAnnotations;

namespace CampusConnect.Models;

public class AbuseReport
{
    public int Id { get; set; }

    public int ItemId { get; set; }
    public Item? Item { get; set; }

    public int ReporterId { get; set; }
    public User? Reporter { get; set; }

    [Required, StringLength(1000, MinimumLength = 10)]
    public string Details { get; set; } = "";

    public AbuseReportStatus Status { get; set; } = AbuseReportStatus.Pending;

    public int? ReviewedById { get; set; }
    public User? ReviewedBy { get; set; }

    [StringLength(500)]
    public string? ReviewNote { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? ReviewedAt { get; set; }
}
