using System.ComponentModel.DataAnnotations;

namespace CampusConnect.Models;

public class ItemAudit
{
    public int Id { get; set; }

    public int? ItemId { get; set; }
    public Item? Item { get; set; }

    [StringLength(100)]
    public string? ItemTitle { get; set; }

    public int ActorId { get; set; }
    public User? Actor { get; set; }

    [Required, StringLength(100)]
    public string Action { get; set; } = "";

    [StringLength(1000)]
    public string? Details { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
