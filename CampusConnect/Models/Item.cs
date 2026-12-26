using System.ComponentModel.DataAnnotations;

namespace CampusConnect.Models;

/// <summary>A lost or found report.</summary>
public class Item
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = "";

    [Required, StringLength(1000)]
    public string Description { get; set; } = "";

    public ItemType Type { get; set; }

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    [Required, StringLength(150)]
    public string Location { get; set; } = "";

    /// <summary>Date the item was lost or found.</summary>
    public DateTime DateOccurred { get; set; }

    [StringLength(200)]
    public string? ImagePath { get; set; }

    public ItemStatus Status { get; set; } = ItemStatus.Pending;

    // Only for FOUND items: the finder asks a question only the real owner can answer.
    [StringLength(200)]
    public string? VerificationQuestion { get; set; }

    [StringLength(200)]
    public string? VerificationAnswer { get; set; }   // visible to the finder and admins only

    public int ReportedById { get; set; }
    public User? ReportedBy { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<ItemClaim> Claims { get; set; } = new List<ItemClaim>();
    public ICollection<ItemMessage> Messages { get; set; } = new List<ItemMessage>();
}
