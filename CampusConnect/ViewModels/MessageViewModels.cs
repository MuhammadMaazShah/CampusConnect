using System.ComponentModel.DataAnnotations;
using CampusConnect.Models;

namespace CampusConnect.ViewModels;

public class ItemMessageFormViewModel
{
    public int ItemId { get; set; }
    public string ItemTitle { get; set; } = "";
    public int? ReplyToMessageId { get; set; }
    public int? RecipientId { get; set; }
    public string? RecipientName { get; set; }

    [Required, StringLength(2000, MinimumLength = 1)]
    [Display(Name = "Message")]
    public string Body { get; set; } = "";
}

public class MessageInboxViewModel
{
    public List<ItemMessage> Messages { get; set; } = new();
}
