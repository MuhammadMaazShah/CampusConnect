using System.ComponentModel.DataAnnotations;

namespace CampusConnect.Models;

/// <summary>A student's request to claim a FOUND item as theirs.</summary>
public class ItemClaim
{
    public int Id { get; set; }

    public int ItemId { get; set; }
    public Item? Item { get; set; }

    public int ClaimantId { get; set; }
    public User? Claimant { get; set; }

    [Required, StringLength(1000)]
    public string Message { get; set; } = "";          // proof of ownership

    [StringLength(200)]
    public string? VerificationAnswer { get; set; }    // answer to the finder's question

    public ClaimStatus Status { get; set; } = ClaimStatus.Pending;

    [StringLength(500)]
    public string? AdminNote { get; set; }

    public int? ReviewedById { get; set; }
    public User? ReviewedBy { get; set; }

    public int? CompletedById { get; set; }
    public User? CompletedBy { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? ReviewedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}
