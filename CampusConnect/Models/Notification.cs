using System.ComponentModel.DataAnnotations;

namespace CampusConnect.Models;

public class Notification
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    [Required, StringLength(300)]
    public string Message { get; set; } = "";

    [StringLength(200)]
    public string? Url { get; set; }

    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
