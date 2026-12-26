using System.ComponentModel.DataAnnotations;

namespace CampusConnect.Models;

public class ItemMessage
{
    public int Id { get; set; }

    public int ItemId { get; set; }
    public Item? Item { get; set; }

    public int SenderId { get; set; }
    public User? Sender { get; set; }

    public int RecipientId { get; set; }
    public User? Recipient { get; set; }

    [Required, StringLength(2000, MinimumLength = 1)]
    public string Body { get; set; } = "";

    public bool IsRead { get; set; }
    public DateTime SentAt { get; set; } = DateTime.Now;
}
